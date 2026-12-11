using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public sealed class WorkshopBoosterHud : MonoBehaviour
    {
        private Radio3DPuzzle puzzle;
        private Radio3DInteraction input;
        private RectTransform layout;
        private WorkshopLevel level;
        private GameObject modal,freeChoice;
        private Text body,heading,acceptText,declineText,coins,adText;
        private Button accept,free,ad;
        private readonly Button[] buttons=new Button[3];
        private readonly Text[] stock=new Text[3];
        private bool purchaseOpen,pendingAd,bound,wasRescue,trayRequest;
        private int requestedTray;
        private string sessionAttempt,sessionId;
        private WorkshopBooster requested;
        private WorkshopBonusJournal.Purchase recoveryPending;
        public bool IsDialogOpen=>modal!=null && modal.activeSelf;
        public void Configure(RectTransform parent,Radio3DPuzzle board,Radio3DInteraction interaction,WorkshopLevel info)
        {
            layout=parent;puzzle=board;input=interaction;level=info;puzzle.BoostersEnabled=true;
            // A player explicitly chooses to end the attempt; an unavailable ad never loses a life.
            puzzle.CanOfferRescue=()=>true;puzzle.Restarted+=OnRestart;puzzle.AttemptRestored+=BindAttempt;
            var controls=new GameObject("Booster Controls",typeof(RectTransform)).GetComponent<RectTransform>();controls.SetParent(layout,false);
            PrototypeLevelBuilder.SetRect(controls,Vector2.one*.5f,Vector2.one*.5f,Vector2.zero,new Vector2(1080,1920));
            controls.SetSiblingIndex(layout.Find("Completion Overlay").GetSiblingIndex());
            bool compact=GetComponent<WorkshopToyFocusedHud>()!=null;
            if(!compact){Move("Boards",-400);Move("Restart",400);}
            for(int i=0;i<3;i++)
            {
                var kind=(WorkshopBooster)i;var image=Box(kind+" Booster",controls,new Vector2((i-1)*(compact?180:170),compact?-860:-861),new Vector2(147,compact?125:92),new Color(.13f,.30f,.32f,.96f));
                buttons[i]=image.gameObject.AddComponent<Button>();buttons[i].onClick.AddListener(()=>Use(kind));
                var glyph=new GameObject(kind+" Symbol",typeof(RectTransform)).GetComponent<RectTransform>();glyph.SetParent(image.transform,false);
                PrototypeLevelBuilder.SetRect(glyph,Vector2.one*.5f,Vector2.one*.5f,new Vector2(0,compact?15:12),Vector2.one*80);
                glyph.localScale=Vector3.one*(compact?1:.75f);DrawGlyph(glyph,kind);
                stock[i]=TextAt(kind+" Stock",image.transform,"",new Vector2(0,compact?-39:-29),new Vector2(150,35),22);
            }
            if(compact)coins=TextAt("Board Coins",controls,"",new Vector2(0,-770),new Vector2(500,38),25);
            modal=Box("Booster Dialog",layout,Vector2.zero,new Vector2(12000,12000),new Color(.02f,.04f,.06f,.90f)).gameObject;
            var card=Box("Booster Card",modal.transform,Vector2.zero,new Vector2(880,1000),new Color(.12f,.22f,.25f));
            heading=TextAt("Booster Title",card.transform,"",new Vector2(0,410),new Vector2(800,80),42);
            body=TextAt("Booster Explanation",card.transform,"",new Vector2(0,235),new Vector2(780,240),29);
            free=Choice("Use Free Bonus","Free Bonus Label",20,out _);freeChoice=free.gameObject;
            free.GetComponentInChildren<Text>().text="USE OWNED TOOL";free.onClick.AddListener(()=>Confirm(0));
            accept=Choice("Use Booster","Use Booster Label",-95,out acceptText);accept.onClick.AddListener(()=>Confirm(1));
            ad=Choice("Watch Bonus Ad","Watch Bonus Ad Label",-210,out adText);ad.onClick.AddListener(WatchAd);
            var cancel=Choice("Cancel Booster","Cancel Booster Label",-365,out declineText);
            cancel.GetComponent<Image>().color=new Color(.46f,.29f,.17f);cancel.onClick.AddListener(()=>ClosePurchase());
            modal.SetActive(false);gameObject.AddComponent<WorkshopMotionFeedback>().Configure(layout,puzzle);
            void Move(string name,float x)
            {
                var rect=(RectTransform)layout.Find(name);rect.anchoredPosition=new Vector2(x,-861);rect.sizeDelta=new Vector2(175,92);
                var label=rect.GetComponentInChildren<Text>();label.fontSize=24;label.rectTransform.sizeDelta=new Vector2(170,85);
            }
            Button Choice(string name,string label,float y,out Text caption)
            {
                var image=Box(name,card.transform,new Vector2(0,y),new Vector2(740,90),new Color(.14f,.43f,.35f));
                caption=TextAt(label,image.transform,"",Vector2.zero,new Vector2(720,85),28);return image.gameObject.AddComponent<Button>();
            }
        }
        public void BindAttempt()
        {
            bound=true;
            if(puzzle.State!=Radio3DPuzzle.PuzzleState.Playing && puzzle.State!=Radio3DPuzzle.PuzzleState.Rescue)return;
            WorkshopAttemptBonuses.Begin(level.Id,puzzle.AttemptId);
            if(WorkshopEconomy.GrantAttemptGift(level.Id,puzzle.AttemptId,out string gift))puzzle.BoosterMessage(gift);
            recoveryPending=WorkshopBonusJournal.Recover(level.Id,puzzle.AttemptId);
            // Also saves a zero-move attempt so its free offers survive leaving and resuming.
            if(Stock(WorkshopBooster.Broom)>0 || Stock(WorkshopBooster.Magnet)>0 || Stock(WorkshopBooster.Drill)>0 || recoveryPending!=null)puzzle.PersistAttempt();
        }
        private void OnRestart()
        {purchaseOpen=pendingAd=wasRescue=false;recoveryPending=null;sessionId=null;modal.SetActive(false);if(bound && !puzzle.RestoringPendingAttempt)BindAttempt();}
        private int Stock(WorkshopBooster kind)=>WorkshopAttemptBonuses.Stock(level.Id,puzzle.AttemptId,kind);
        private int Price=>trayRequest?WorkshopEconomy.TrayPrice(puzzle.BonusTraysOpen):WorkshopEconomy.Price(requested);
        private bool CanUse(WorkshopBooster kind)=>kind==WorkshopBooster.Broom?puzzle.CanSweep:kind==WorkshopBooster.Magnet?puzzle.CanMagnet:puzzle.CanDrill;
        private bool Eligible=>trayRequest?puzzle.CanUnlockBonusTray(requestedTray):CanUse(requested);
        private void Open(WorkshopBooster kind,bool tray,int index=0)
        {
            if(pendingAd)return;input.CancelPointer();GetComponent<WorkshopHint>()?.Dismiss();
            WorkshopGoogleRewardedAds.Prepare();
            requested=kind;trayRequest=tray;requestedTray=index;sessionAttempt=puzzle.AttemptId;sessionId=System.Guid.NewGuid().ToString("N");purchaseOpen=true;
            modal.SetActive(true);modal.transform.SetAsLastSibling();
        }
        public void OpenTray(int index){if(puzzle.CanUnlockBonusTray(index))Open(WorkshopBooster.Broom,true,index);}
        private void Use(WorkshopBooster kind)
        {
            if(pendingAd || !CanUse(kind))return;
            if(Stock(kind)>0){Apply(kind,false,0,null);return;}
            Open(kind,false);
        }
        private bool Apply(WorkshopBooster kind,bool tray,int payment,string receipt)
        {
            input.CancelPointer();GetComponent<WorkshopHint>()?.Dismiss();
            puzzle.PersistAttempt();
            string transaction=System.Guid.NewGuid().ToString("N");int price=payment==1?Price:0;
            System.Func<string,bool> pay=token=>
            {
                WorkshopBonusJournal.Prepare(level.Id,new WorkshopBonusJournal.Purchase{attempt=puzzle.AttemptId,transaction=transaction,receipt=receipt,product=tray?10+requestedTray:(int)kind,payment=payment,price=price,actionIndex=puzzle.ActionCount,inventory=!tray});
                if(payment==1)return WorkshopEconomy.SpendCoins(price,transaction,true);
                if(payment==2)
                {
                    if(tray)return true;
                    if(!WorkshopEconomy.GrantTools(kind,1,receipt))return false;
                }
                return WorkshopAttemptBonuses.Consume(level.Id,puzzle.AttemptId,kind,transaction,false);
            };
            bool success=tray?puzzle.TryUnlockBonusTray(requestedTray,pay):kind==WorkshopBooster.Broom?puzzle.TrySweep(pay):kind==WorkshopBooster.Magnet?puzzle.TryMagnet(pay):puzzle.TryDrill(pay);
            if(success)WorkshopBonusJournal.Clear(level.Id);
            else recoveryPending=WorkshopBonusJournal.Recover(level.Id,puzzle.AttemptId);
            return success;
        }
        private void Confirm(int payment)
        {
            if(pendingAd || !purchaseOpen || sessionAttempt!=puzzle.AttemptId || !Eligible)return;
            if(Apply(requested,trayRequest,payment,null)){purchaseOpen=false;modal.SetActive(false);}
        }
        private void WatchAd()
        {
            if(pendingAd || !purchaseOpen || !Eligible || !WorkshopRewardedAds.IsAvailable)return;
            sessionId=System.Guid.NewGuid().ToString("N");string request=sessionId,attempt=puzzle.AttemptId;bool rewardTray=trayRequest;var rewardKind=requested;pendingAd=true;puzzle.PersistAttempt();
            WorkshopRewardedAds.Show(trayRequest?"extra-tray":requested.ToString().ToLowerInvariant(),request,result=>
            {
                // Earned tools belong to the player, even if the board was closed/retried.
                if(result==WorkshopAdResult.Completed && !rewardTray)WorkshopEconomy.GrantTools(rewardKind,1,"ad:"+request);
                if(this==null || puzzle==null || request!=sessionId || attempt!=puzzle.AttemptId)return;
                pendingAd=false;
                if(puzzle.State==Radio3DPuzzle.PuzzleState.Won || puzzle.State==Radio3DPuzzle.PuzzleState.Lost)return;
                if(result==WorkshopAdResult.Completed)
                {
                    string receipt="ad:"+request;
                    if(Eligible && Apply(requested,trayRequest,2,receipt)){purchaseOpen=false;modal.SetActive(false);}
                    else
                    {
                        if(rewardTray)
                        {
                            WorkshopBonusJournal.Prepare(level.Id,new WorkshopBonusJournal.Purchase{attempt=attempt,transaction=request,receipt=receipt,product=10+requestedTray,payment=2,actionIndex=puzzle.ActionCount});
                            recoveryPending=WorkshopBonusJournal.Recover(level.Id,attempt);
                        }
                        puzzle.BoosterMessage(rewardTray?"Earned tray will activate when available on this attempt.":"Earned tool saved to your inventory.");
                    }
                }
                else puzzle.BoosterMessage("Ad not completed. Nothing was spent.");
            });
        }
        public bool ClosePurchase()
        {
            if(pendingAd)return true;
            if(!purchaseOpen && puzzle.State!=Radio3DPuzzle.PuzzleState.Rescue)return false;
            purchaseOpen=false;sessionId=null;modal.SetActive(false);
            if(puzzle.State==Radio3DPuzzle.PuzzleState.Rescue)puzzle.DeclineRescue();return true;
        }
        private void LateUpdate()
        {
            if(puzzle==null)return;if(coins!=null)coins.text="COINS  "+WorkshopEconomy.Coins;
            if(recoveryPending!=null && !pendingAd && recoveryPending.attempt==puzzle.AttemptId && (puzzle.State==Radio3DPuzzle.PuzzleState.Playing || puzzle.State==Radio3DPuzzle.PuzzleState.Rescue))
            {
                var reward=recoveryPending;bool tray=reward.product>=12;var kind=tray?WorkshopBooster.Broom:(WorkshopBooster)reward.product;
                if(tray && puzzle.Trays[reward.product-10].IsOpen){WorkshopBonusJournal.Clear(level.Id);recoveryPending=null;}
                else if(tray?puzzle.CanUnlockBonusTray(reward.product-10):CanUse(kind))
                {recoveryPending=null;requestedTray=reward.product-10;Apply(kind,tray,tray?2:0,reward.receipt);}
            }
            for(int i=0;i<3;i++)
            {
                var kind=(WorkshopBooster)i;stock[i].text=Stock(kind).ToString();
                buttons[i].interactable=!pendingAd && CanUse(kind);
            }
            bool rescue=puzzle.State==Radio3DPuzzle.PuzzleState.Rescue;
            if(rescue && !wasRescue)Open(WorkshopBooster.Broom,false);wasRescue=rescue;
            if(puzzle.State==Radio3DPuzzle.PuzzleState.Won || puzzle.State==Radio3DPuzzle.PuzzleState.Lost){purchaseOpen=pendingAd=false;sessionId=null;}
            modal.SetActive(rescue || purchaseOpen);if(!modal.activeSelf)return;modal.transform.SetAsLastSibling();
            heading.text=rescue?"OVERFLOW IS FULL":trayRequest?"EXTRA SCREW TRAY":requested.ToString().ToUpperInvariant();
            body.text=(rescue?"Sweep the overflow rack to continue.":trayRequest?"Open one extra screw tray.":requested==WorkshopBooster.Broom?"Clear the overflow rack.":requested==WorkshopBooster.Magnet?"Complete one random active tray.":"Add one overflow hole. "+puzzle.CurrentRackCapacity+" / "+Radio3DPuzzle.MaxRackCapacity+" holes.\nUse before overflow fills.")+(trayRequest?"\n\nOne tray • This attempt only":"\n\nUses 1 tool • Unused tools stay with you")+"\nCoins: "+WorkshopEconomy.Coins;
            bool valid=Eligible && sessionAttempt==puzzle.AttemptId;
            freeChoice.SetActive(!trayRequest && Stock(requested)>0);free.interactable=!pendingAd && valid;
            acceptText.text=Price+" COINS • "+(trayRequest?"OPEN":"USE NOW");accept.interactable=!pendingAd && valid && WorkshopEconomy.Coins>=Price;
            adText.text=pendingAd?"AD IN PROGRESS":WorkshopRewardedAds.IsAvailable?(trayRequest?"WATCH AD • OPEN 1 TRAY":"WATCH AD • 1 USE"):(WorkshopRewardedAds.Provider as WorkshopGoogleRewardedAds)?.Status??"AD UNAVAILABLE";ad.interactable=!pendingAd && valid && WorkshopRewardedAds.IsAvailable;
            declineText.text=rescue?"END ATTEMPT":"NOT NOW";
        }
        private void OnDestroy(){if(puzzle!=null){puzzle.Restarted-=OnRestart;puzzle.AttemptRestored-=BindAttempt;}}
        private static Image Box(string name,Transform parent,Vector2 position,Vector2 size,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);var image=go.GetComponent<Image>();image.color=color;
            PrototypeLevelBuilder.SetRect(image.rectTransform,Vector2.one*.5f,Vector2.one*.5f,position,size);return image;
        }
        internal static void DrawGlyph(Transform parent,WorkshopBooster kind)
        {
            if(kind==WorkshopBooster.Broom)
            {
                Shape("Handle",new Vector2(3,12),new Vector2(8,49),new Color(.65f,.36f,.13f),-23);
                Shape("Bristles",new Vector2(-6,-19),new Vector2(47,24),new Color(1,.78f,.24f));
                for(int i=0;i<5;i++)Shape("Bristle Line",new Vector2(-24+i*9,-22),new Vector2(2,18),new Color(.73f,.40f,.10f));
                Shape("Binding",new Vector2(-6,-6),new Vector2(31,8),new Color(.90f,.28f,.16f));
            }
            else if(kind==WorkshopBooster.Magnet)
            {
                for(int i=0;i<=24;i++)
                {
                    float degrees=180+i*180f/24,angle=degrees*Mathf.Deg2Rad;
                    Shape("Magnet Arc",new Vector2(Mathf.Cos(angle)*21,Mathf.Sin(angle)*21+3),new Vector2(7,12),new Color(.94f,.24f,.21f),degrees-90);
                }
                foreach(float x in new[]{-21f,21f})Shape("Magnet Tip",new Vector2(x,13),new Vector2(12,16),new Color(.96f,.97f,1));
            }
            else
            {
                Shape("Drill Grip",new Vector2(-8,-14),new Vector2(14,31),new Color(.14f,.23f,.29f),-12);
                Shape("Drill Battery",new Vector2(-7,-30),new Vector2(25,9),new Color(.10f,.18f,.23f));
                Shape("Drill Body",new Vector2(-5,10),new Vector2(42,26),new Color(.14f,.59f,.88f));
                Shape("Drill Stripe",new Vector2(-13,12),new Vector2(5,21),new Color(1,.78f,.24f));
                Shape("Drill Chuck",new Vector2(20,10),new Vector2(9,17),new Color(.68f,.75f,.78f));
                Shape("Drill Bit",new Vector2(33,10),new Vector2(20,5),new Color(.94f,.96f,1));
                for(int i=0;i<4;i++)Shape("Bit Groove",new Vector2(27+i*4,10),new Vector2(2,8),new Color(.34f,.44f,.52f),-30);
            }
            void Shape(string name,Vector2 p,Vector2 size,Color color,float rotation=0)
            {var image=Box(name,parent,p,size,color);image.raycastTarget=false;image.transform.localRotation=Quaternion.Euler(0,0,rotation);}
        }
        private static Text TextAt(string name,Transform parent,string value,Vector2 position,Vector2 size,int font)
        {
            var text=PrototypeLevelBuilder.CreateText(name,parent,value,font,TextAnchor.MiddleCenter,new Color(1,.94f,.82f));text.raycastTarget=false;
            PrototypeLevelBuilder.SetRect(text.rectTransform,Vector2.one*.5f,Vector2.one*.5f,position,size);return text;
        }
    }
}
