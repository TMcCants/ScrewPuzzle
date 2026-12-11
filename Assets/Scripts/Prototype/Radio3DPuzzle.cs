using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class Radio3DPuzzle : MonoBehaviour
    {
        public enum PuzzleState { Playing, Won, Lost, Rescue }
        public sealed class Tray
        {
            public bool IsOpen;
            public bool HasColor;
            public ScrewColorId Color;
            public int Count;
            public int SweptCount;
        }
        public const int Capacity = 3;
        public const int RackCapacity = 5;
        public const int MaxRackCapacity = 8;
        public int CurrentRackCapacity {get;private set;}=RackCapacity;
        private readonly List<ScrewColorId> rack = new List<ScrewColorId>();
        public IReadOnlyList<ScrewColorId> Rack => rack;
        public System.Func<int, Vector3> RackScreenPosition;
        public readonly Tray[] Trays = { new Tray(), new Tray(), new Tray(), new Tray() };
        public PuzzleState State { get; private set; }
        public bool IsBusy { get; private set; }
        public int RemovedCount { get; private set; }
        public int ClearedCount { get; private set; }
        public int HeldCount { get { return RemovedCount - ClearedCount; } }
        public string Message { get; private set; }
        public bool CanInteract { get { return State == PuzzleState.Playing && !IsBusy && WorkshopLives.Count > 0; } }
        public bool HasQueuedTrays => jobs.Count > 0;
        public bool BoostersEnabled {get;set;}
        public System.Func<bool> CanOfferRescue;
        public string AttemptId=>attemptId;
        public string ProgressId=>resumeBoard;
        public int ActionCount=>savedActions.Count;
        public int BonusTraysOpen=>(Trays[2].IsOpen?1:0)+(Trays[3].IsOpen?1:0);
        public bool CanUnlockBonusTray(int index)=>CanInteract && index>=2 && index<Trays.Length && !Trays[index].IsOpen && jobs.Count>0;
        public int CoinReward {get;set;}
        public event System.Action<WorkshopBooster,int> BoosterUsed;
        public event System.Action<int,int> ScrewArrived;
        private const int SweepAction=-100,DrillAction=-101,MagnetAction=-1000;
        private readonly int[] sweptCredits=new int[5];
        private bool restoringRun;
        public bool CanSweep=>BoostersEnabled && !IsBusy && rack.Count>0 && (State==PuzzleState.Playing || State==PuzzleState.Rescue);
        public bool CanDrill=>BoostersEnabled && CanInteract && rack.Count<CurrentRackCapacity && CurrentRackCapacity<MaxRackCapacity;
        public System.Func<int, int, Vector3> HoleScreenPosition;
        public event System.Action Completed;
        public event System.Action Restarted;
        public event System.Action AttemptRestored;
        public bool RestoringPendingAttempt {get;private set;}
        public event System.Action Failed;
        private readonly Queue<ScrewColorId> jobs = new Queue<ScrewColorId>();
        private Camera view;
        private Radio3DScrew[] screws;
        private Radio3DPlate[] plates;
        private Radio3DFeedback feedback;
        private ScrewColorId[] traySequence;
        private string resumeBoard;
        private int layoutSeed;
        public int LayoutSeed=>layoutSeed;
        private string attemptId;
        private readonly List<int> savedActions = new List<int>();
        public string ColorLayoutSignature { get; set; } = "";
        private string SaveSignature => ColorLayoutSignature + string.Join("|", System.Array.ConvertAll(screws, s => s.SaveSignature)) + "/" +
            string.Join("|", System.Array.ConvertAll(plates, p => p.SaveSignature)) + "/" + string.Join(",", traySequence);

        public void EnableResume(string boardId, int seed = 0)
        {
            resumeBoard = boardId;
            layoutSeed = seed;
            var run = WorkshopRunSave.Read(boardId);
            if (run == null) return;
            if (WorkshopLives.Count == 0) return;
            if (!string.IsNullOrEmpty(run.attemptId)) attemptId = run.attemptId;
            if (run.signature != SaveSignature || run.actions == null || run.actions.Length > screws.Length * 3 + 6)
            { Restart(); return; }
            bool legacyNine=System.Array.FindAll(run.actions,a=>a==DrillAction).Length>MaxRackCapacity-RackCapacity;
            if(legacyNine)
            {
                string backup="ScrewPuzzle.Run.BeforeEightHoles."+resumeBoard+":"+attemptId;
                if(!PlayerPrefs.HasKey(backup)){PlayerPrefs.SetString(backup,JsonUtility.ToJson(run));PlayerPrefs.Save();}
            }
            restoringRun=true;
            try
            {
                for(int n=0;n<run.actions.Length;n++)
                {
                    int action=run.actions[n];
                    if(legacyNine && action==DrillAction && CurrentRackCapacity==MaxRackCapacity)
                    {ReturnLegacyTool(run,n,WorkshopBooster.Drill);continue;}
                    if (!RestoreAction(action))
                    {
                        if(!legacyNine){Restart();return;}
                        // Keep the valid checkpoint instead of erasing the board. Return any
                        // effects beyond it, and give a sweep if the old ninth hole was in use.
                        int opened=BonusTraysOpen;
                        for(int k=n;k<run.actions.Length;k++)
                        {
                            int pending=run.actions[k];
                            if(pending==DrillAction)ReturnLegacyTool(run,k,WorkshopBooster.Drill);
                            else if(pending==SweepAction)ReturnLegacyTool(run,k,WorkshopBooster.Broom);
                            else if(pending<=MagnetAction && pending>MagnetAction-Trays.Length)ReturnLegacyTool(run,k,WorkshopBooster.Magnet);
                            else if(pending==-3 || pending==-4)WorkshopEconomy.CreditOnce(WorkshopEconomy.TrayPrice(opened++),"eight-hole-tray:"+attemptId+":"+k);
                        }
                        if(State==PuzzleState.Rescue)WorkshopEconomy.GrantTools(WorkshopBooster.Broom,1,"eight-hole-rescue:"+attemptId);
                        Message="Eight-hole limit applied. Your earlier checkpoint is saved; unused effects were returned.";
                        break;
                    }
                    if (State == PuzzleState.Lost) return;
                    savedActions.Add(action);
                }
            }
            finally{restoringRun=false;}
            if(legacyNine)PersistAttempt();
            if(State==PuzzleState.Rescue && (CanOfferRescue==null || !CanOfferRescue())){Lose();return;}
            CheckVictory();
        }
        private void ReturnLegacyTool(WorkshopRunSave.Run run,int index,WorkshopBooster kind)
        {WorkshopEconomy.GrantTools(kind,1,"eight-hole-return:"+run.attemptId+":"+index);}

        private bool RestoreAction(int action)
        {
            if(action==SweepAction){if(!CanSweep)return false;ApplySweep();return true;}
            if(action==DrillAction){if(!CanDrill)return false;CurrentRackCapacity++;return true;}
            if(action<=MagnetAction && action>MagnetAction-Trays.Length)
            {int target=MagnetAction-action;if(!BoostersEnabled || State!=PuzzleState.Playing || !CanMagnetTray(target))return false;ApplyMagnet(target);foreach(var p in plates)p.RestoreReleasedState();return true;}
            if (action < 0)
            {
                int tray = -action - 1;
                if (tray < 2 || tray >= Trays.Length || Trays[tray].IsOpen || jobs.Count == 0) return false;
                Trays[tray].IsOpen = true; AssignNext(Trays[tray]); DrainRack(); return true;
            }
            if (action >= screws.Length || State!=PuzzleState.Playing) return false;
            var screw = screws[action];
            if (screw.IsRemoved || !screw.IsAccessible) return false;
            int index = MatchingTray(screw.ColorId);
            if (index < 0 && rack.Count >= CurrentRackCapacity) return false;
            screw.Detach(); screw.gameObject.SetActive(false); RemovedCount++;
            StoreScrew(screw.ColorId, index);
            foreach (var plate in plates) plate.RestoreReleasedState();
            return true;
        }

        private void SaveAction(int action)
        {
            savedActions.Add(action);
            if (resumeBoard != null)WorkshopRunSave.Write(resumeBoard, SaveSignature, savedActions.ToArray(), layoutSeed, attemptId);
            else PlayerPrefs.Save();
            // Persist the action before certifying payment. A crash between these writes
            // is recovered from the run itself; an unapplied use is returned to inventory.
            WorkshopBonusJournal.ConfirmAction(resumeBoard,attemptId,savedActions.Count-1,action);
        }
        public void PersistAttempt()
        {
            if(resumeBoard!=null && (State==PuzzleState.Playing || State==PuzzleState.Rescue))
                WorkshopRunSave.Write(resumeBoard,SaveSignature,savedActions.ToArray(),layoutSeed,attemptId);
        }
        public int TotalPlateCount { get { return plates.Length; } }
        public int ReleasedPlateCount
        {
            get
            {
                int count = 0;
                foreach (Radio3DPlate plate in plates) if (plate.IsReleased) count++;
                return count;
            }
        }

        public void Configure(Camera camera, Radio3DScrew[] targets, Radio3DPlate[] panels, ScrewColorId[] sequence = null)
        {
            view = camera;
            screws = targets;
            plates = panels;
            traySequence = sequence == null ? new[] { ScrewColorId.Red, ScrewColorId.Blue, ScrewColorId.Yellow, ScrewColorId.Red, ScrewColorId.Blue } : (ScrewColorId[])sequence.Clone();
            feedback = gameObject.AddComponent<Radio3DFeedback>();
            Restart();
        }

        private void AssignNext(Tray tray)
        {
            do
            {
                tray.Count=tray.SweptCount=0;tray.HasColor=jobs.Count>0;
                if(!tray.HasColor)return;
                tray.Color=jobs.Dequeue();int credit=Mathf.Min(Capacity,sweptCredits[(int)tray.Color]);
                sweptCredits[(int)tray.Color]-=credit;tray.Count=tray.SweptCount=credit;
            }while(tray.Count==Capacity);
        }

        private int MatchingTray(ScrewColorId color) => System.Array.FindIndex(Trays,
            t => t.IsOpen && t.HasColor && t.Color == color && t.Count < Capacity);

        public bool CanAccept(ScrewColorId color) => State == PuzzleState.Playing && WorkshopLives.Count > 0 &&
            (MatchingTray(color) >= 0 || rack.Count < CurrentRackCapacity);
        public bool HasMatchingTray(ScrewColorId color) => MatchingTray(color) >= 0;

        private void FillTray(int index)
        {
            var tray = Trays[index];
            tray.Count++;
            if (tray.Count == Capacity) { ClearedCount += Capacity-tray.SweptCount; AssignNext(tray); }
        }

        private void StoreScrew(ScrewColorId color, int tray)
        {
            if (tray < 0) rack.Add(color); else FillTray(tray);
            DrainRack();
            if (rack.Count >= CurrentRackCapacity)
            {
                if(BoostersEnabled && (restoringRun || (CanOfferRescue!=null && CanOfferRescue())))
                {State=PuzzleState.Rescue;Message="Overflow is full. Sweep to continue, or end this attempt.";}
                else Lose();
            }
        }

        private void Lose()
        {
            if (State != PuzzleState.Playing && State!=PuzzleState.Rescue) return;
            State = PuzzleState.Lost;
            IsBusy = false;
            Message = "Game Over! The holding rack is full.";
            WorkshopLives.RecordLoss(attemptId, resumeBoard);
            savedActions.Clear();
            EndAttemptBonuses();
            Failed?.Invoke();
        }
        public void DeclineRescue(){if(State==PuzzleState.Rescue)Lose();}
        internal void BoosterMessage(string text){Message=text;}
        public bool TryDrill(System.Func<string,bool> pay)
        {
            if(!CanDrill || pay==null || !pay(attemptId+":"+savedActions.Count))return false;
            SaveAction(DrillAction);CurrentRackCapacity++;Message="One overflow hole added. "+CurrentRackCapacity+" / "+MaxRackCapacity+" holes.";
            feedback.PlayBooster(WorkshopBooster.Drill);BoosterUsed?.Invoke(WorkshopBooster.Drill,CurrentRackCapacity-1);return true;
        }
        public bool TrySweep(System.Func<string,bool> pay)
        {
            if(!CanSweep || pay==null || !pay(attemptId+":"+savedActions.Count))return false;
            SaveAction(SweepAction);ApplySweep();Message="Overflow swept clear.";
            feedback.PlayBooster(WorkshopBooster.Broom);BoosterUsed?.Invoke(WorkshopBooster.Broom,-1);CheckVictory();return true;
        }
        private void ApplySweep()
        {
            foreach(var color in rack){sweptCredits[(int)color]++;ClearedCount++;}rack.Clear();
            foreach(var tray in Trays)
            {
                if(!tray.IsOpen || !tray.HasColor)continue;
                int n=Mathf.Min(Capacity-tray.Count,sweptCredits[(int)tray.Color]);
                sweptCredits[(int)tray.Color]-=n;tray.Count+=n;tray.SweptCount+=n;
                if(tray.Count==Capacity){ClearedCount+=Capacity-tray.SweptCount;AssignNext(tray);}
            }
            State=PuzzleState.Playing;
        }
        private bool CanMagnetTray(int index)
        {
            if(index<0 || index>=Trays.Length)return false;var tray=Trays[index];if(!tray.IsOpen || !tray.HasColor)return false;
            int available=0;foreach(var color in rack)if(color==tray.Color)available++;
            foreach(var screw in screws)if(!screw.IsRemoved && screw.ColorId==tray.Color)available++;
            return available>=Capacity-tray.Count;
        }
        public bool CanMagnet
        {get{if(!BoostersEnabled || !CanInteract)return false;for(int i=0;i<Trays.Length;i++)if(CanMagnetTray(i))return true;return false;}}
        public bool TryMagnet(System.Func<string,bool> pay)
        {
            if(!CanMagnet || pay==null)return false;var eligible=new List<int>();
            for(int i=0;i<Trays.Length;i++)if(CanMagnetTray(i))eligible.Add(i);
            int target=eligible[Random.Range(0,eligible.Count)];
            if(!pay(attemptId+":"+savedActions.Count))return false;
            SaveAction(MagnetAction-target);IsBusy=true;ApplyMagnet(target);
            feedback.PlayBooster(WorkshopBooster.Magnet);BoosterUsed?.Invoke(WorkshopBooster.Magnet,target);
            Message="Magnet completed a random tray.";StartCoroutine(FinishMagnet());return true;
        }
        private void ApplyMagnet(int index)
        {
            var color=Trays[index].Color;int needed=Capacity-Trays[index].Count;
            for(int n=0;n<needed;n++)
            {
                int held=rack.FindIndex(c=>c==color);
                if(held>=0)rack.RemoveAt(held);
                else
                {
                    var screw=System.Array.Find(screws,s=>!s.IsRemoved && s.ColorId==color);
                    screw.Detach();screw.gameObject.SetActive(false);RemovedCount++;
                }
                FillTray(index);
            }
            DrainRack();
        }
        private IEnumerator FinishMagnet()
        {
            feedback.PlayArrival();foreach(var plate in plates)yield return plate.ReleaseIfReady(feedback.PlayRelease);
            CheckVictory();IsBusy=false;
        }
        private void CheckVictory()
        {
            if (State != PuzzleState.Playing || screws.Length == 0 || RemovedCount != screws.Length
                || ReleasedPlateCount != plates.Length || rack.Count >= CurrentRackCapacity) return;

            // All physical screws were removed without filling overflow. Settle any
            // stranded order tail so a dismantled toy cannot leave the player stuck.
            // Rescue and Lost attempts must still use their existing loss rules.
            ClearedCount = RemovedCount;
            rack.Clear(); jobs.Clear(); System.Array.Clear(sweptCredits, 0, sweptCredits.Length);
            foreach (var tray in Trays) { tray.Count = tray.SweptCount = 0; tray.HasColor = false; }
            State = PuzzleState.Won;
            EndAttemptBonuses();
            Completed?.Invoke();
            if (resumeBoard != null) WorkshopRunSave.Clear(resumeBoard);
        }

        // Each transfer may reveal a new order. Restart the scan so chains cannot strand a match.
        private void DrainRack()
        {
            bool moved;
            do
            {
                moved = false;
                for (int i = 0; i < rack.Count; i++)
                {
                    int tray = MatchingTray(rack[i]);
                    if (tray < 0) continue;
                    rack.RemoveAt(i); FillTray(tray); moved = true; break;
                }
            } while (moved);
        }

        public bool TryUnlockBonusTray(int index,System.Func<string,bool> pay)
        {
            if(!CanUnlockBonusTray(index) || pay==null || !pay(attemptId+":"+savedActions.Count))return false;
            return UnlockTestTray(index);
        }
        internal bool UnlockTestTray(int index)
        {
            if (!CanInteract || index < 2 || index >= Trays.Length || Trays[index].IsOpen) return false;
            if (jobs.Count == 0) { Message = "No more trays needed for this board."; return false; }
            Trays[index].IsOpen = true;
            AssignNext(Trays[index]);
            DrainRack();
            SaveAction(-index - 1);
            Message = "Test tray opened. No ad or payment was used.";
            return true;
        }

        public bool TryAdd(Radio3DScrew screw)
        {
            if (!CanInteract || screw == null || screw.IsRemoved) return false;
            if (!screw.IsAccessible)
            {
                Message = screw.LockReason;
                if (GetComponent<Radio3DInteraction>()?.DullBlockedFeedback==true) feedback.PlayBlocked();
                return false;
            }
            int index = MatchingTray(screw.ColorId);
            if (index < 0 && rack.Count >= CurrentRackCapacity)
            {
                Message = "Holding rack full. Match an open tray to free space.";
                return false;
            }
            IsBusy = true;
            Message = index < 0 ? "Stored screws move automatically when their color tray opens." : "";
            screw.Detach();
            RemovedCount++;
            SaveAction(System.Array.IndexOf(screws, screw));
            StartCoroutine(Resolve(screw, index));
            return true;
        }

        private IEnumerator Resolve(Radio3DScrew screw, int index)
        {
            Tray tray = index >= 0 ? Trays[index] : null;
            Vector3 start = screw.transform.position;
            Quaternion rotation = screw.transform.rotation;
            Vector3 normal = rotation * Vector3.up;
            feedback.PlayUnscrew();
            // Rotate around the screw's own shaft, including screws on the side and rear faces.
            for (float elapsed = 0; elapsed < 0.36f; elapsed += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, elapsed / 0.36f);
                screw.transform.position = start + normal * (0.25f * t);
                screw.transform.rotation = rotation * Quaternion.AngleAxis(-540f * t, Vector3.up);
                yield return null;
            }
            screw.transform.position = start + normal * 0.25f;
            screw.transform.rotation = rotation * Quaternion.AngleAxis(-540f, Vector3.up);
            start = screw.transform.position;
            rotation = screw.transform.rotation;
            Quaternion facing = Quaternion.FromToRotation(Vector3.up, -view.transform.forward);
            Vector3 flightScale = screw.transform.localScale;
            for (float elapsed = 0; elapsed < 0.28f; elapsed += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0, 1, elapsed / 0.28f);
                Vector3 screen = tray == null
                    ? (RackScreenPosition != null ? RackScreenPosition(rack.Count) : new Vector3(Screen.width / 2f, Screen.height / 3f))
                    : (HoleScreenPosition != null ? HoleScreenPosition(index, tray.Count) : new Vector3(Screen.width / 2f, Screen.height / 4f));
                screen.z = 5f;
                // A small camera-facing arc keeps the travelling screw readable above the toy.
                screw.transform.position = Vector3.Lerp(start, view.ScreenToWorldPoint(screen), t)
                    + view.transform.up * (.18f * Mathf.Sin(Mathf.PI * t));
                screw.transform.rotation = Quaternion.Slerp(rotation, facing, t);
                screw.transform.localScale = Vector3.Lerp(flightScale, Vector3.one * 0.4f, t);
                yield return null;
            }
            screw.gameObject.SetActive(false);
            feedback.PlayArrival();
            ScrewArrived?.Invoke(index,index<0?rack.Count:tray.Count);
            StoreScrew(screw.ColorId, index);
            if (State == PuzzleState.Lost) yield break;
            foreach (Radio3DPlate plate in plates) yield return plate.ReleaseIfReady(feedback.PlayRelease);
            CheckVictory();
            IsBusy = false;
        }

        public void Restart()
        {
            CurrentRackCapacity=RackCapacity;
            if (WorkshopLives.Count == 0)
            {
                StopAllCoroutines();
                if (feedback != null) feedback.Stop();
                State = PuzzleState.Lost;
                IsBusy = false;
                Message = "Out of lives. A life returns every 15 minutes.";
                return;
            }
            EndAttemptBonuses();
            attemptId = System.Guid.NewGuid().ToString("N");
            savedActions.Clear();
            rack.Clear();
            System.Array.Clear(sweptCredits,0,sweptCredits.Length);CoinReward=0;
            if (resumeBoard != null) WorkshopRunSave.Clear(resumeBoard);
            StopAllCoroutines();
            if (feedback != null) feedback.Stop();
            jobs.Clear();
            foreach (ScrewColorId color in traySequence) jobs.Enqueue(color);
            for (int i = 0; i < Trays.Length; i++)
            {
                Trays[i].IsOpen = i < 2;
                Trays[i].HasColor = false;
                Trays[i].Count = 0;
                if (Trays[i].IsOpen) AssignNext(Trays[i]);
            }
            foreach (Radio3DScrew screw in screws) screw.Restore();
            foreach (Radio3DPlate plate in plates) plate.Restore();
            RemovedCount = ClearedCount = 0;
            Message = "";
            State = PuzzleState.Playing;
            IsBusy = false;
            Restarted?.Invoke();
        }

        private void EndAttemptBonuses()
        {WorkshopAttemptBonuses.End(resumeBoard,attemptId);WorkshopBonusJournal.ExpireUnused(resumeBoard,attemptId);}
        public bool Retry()
        {
            if (WorkshopLives.Count == 0) return false;
            // A board opened with no lives may still have an unfinished, non-failed
            // run. Restore it after refill instead of discarding that progress.
            var pending = State == PuzzleState.Lost && rack.Count < CurrentRackCapacity && resumeBoard != null
                ? WorkshopRunSave.Read(resumeBoard) : null;
            RestoringPendingAttempt=pending!=null;
            try
            {
                Restart();
                if (pending != null)
                {
                    WorkshopRunSave.Write(resumeBoard,pending.signature,pending.actions,pending.layoutSeed,pending.attemptId);
                    EnableResume(resumeBoard,pending.layoutSeed);
                }
            }
            finally{RestoringPendingAttempt=false;}
            if(pending!=null)AttemptRestored?.Invoke();
            return State == PuzzleState.Playing;
        }

        private void OnDestroy()
        {
            if (screws != null)
                foreach (Radio3DScrew screw in screws)
                    if (screw != null && screw.IsRemoved) Destroy(screw.gameObject);
        }
    }
}
