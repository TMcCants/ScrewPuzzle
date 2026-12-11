using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public sealed class WorkshopCompletion : MonoBehaviour
    {
        private Radio3DPuzzle puzzle;
        private GameObject overlay;
        private RectTransform card;
        private readonly RectTransform[] confetti = new RectTransform[24];
        private readonly Vector3[] corners = new Vector3[4];
        private float elapsed;
        private WorkshopLevel level;
        private UnityEngine.UI.Text progressCaption;
        private bool automaticAdDue;
        private void Leave(System.Action next){bool due=automaticAdDue;automaticAdDue=false;WorkshopAutomaticAds.Transition(due,next);}
        public bool IsVisible => overlay != null && overlay.activeSelf;

        public void Configure(RectTransform layout, Radio3DPuzzle board, string boardId, string title, System.Action replay)
        {
            puzzle = board;
            level=WorkshopLevels.Find(WorkshopLevels.Identity(boardId));
            overlay = Box("Completion Overlay", layout, Vector2.zero, new Vector2(1080, 1920), new Color(0.04f, 0.03f, 0.02f, 0.85f)).gameObject;
            card = Box("Completion Card", overlay.transform, Vector2.zero, new Vector2(900, 780), new Color(0.98f, 0.94f, 0.84f)).rectTransform;
            Text(card, level==null?"WELL DONE!":level.Number==0?"PROTOTYPE COMPLETE":WorkshopProgressionPaths.Label(level)+" COMPLETE", 58, 275, new Color(0.15f, 0.4f, 0.34f));
            Text(card, title, 38, 175, new Color(0.3f, 0.2f, 0.12f));
            progressCaption=Text(card, "Every screw sorted. Every layer discovered.", 28, 95, new Color(0.3f, 0.2f, 0.12f));
            bool finalLevel=WorkshopLevels.Next(boardId)==null;
            string collection=WorkshopLevels.Find(WorkshopLevels.Identity(boardId))?.CollectionId ?? WorkshopCollections.ToyShop;
            AddButton("Next Toy", finalLevel?"BACK TO "+WorkshopCollections.Name(collection).ToUpperInvariant():"NEXT LEVEL  →", -30, new Color(0.1f, 0.4f, 0.36f), () => Leave(()=>ThreeDBoardNavigation.OpenNext(boardId)));
            AddButton("Back to Shop", finalLevel?"HOME":"BACK TO SHOP", -150, new Color(0.55f, 0.32f, 0.17f), () => Leave(()=>{ if(finalLevel)ThreeDBoardNavigation.OpenHome();else ThreeDBoardNavigation.OpenSelector(); }));
            AddButton("Replay Toy", "REPLAY LEVEL", -270, new Color(0.37f, 0.36f, 0.32f), () => Leave(()=>{ replay(); overlay.SetActive(false); }));
            for (int i = 0; i < confetti.Length; i++)
            {
                Color color = i % 3 == 0 ? new Color(1f, 0.72f, 0.18f) : i % 3 == 1 ? new Color(0.9f, 0.3f, 0.2f) : new Color(0.15f, 0.7f, 0.62f);
                var piece = Box("Confetti", overlay.transform, Vector2.zero, new Vector2(14, 25), color);
                piece.raycastTarget = false;
                confetti[i] = piece.rectTransform;
            }
            overlay.SetActive(false);
            puzzle.Completed += Show;
            puzzle.Restarted += Hide;
        }

        private void Hide() { overlay.SetActive(false); }

        private void Show()
        {
            if(level!=null && level.Number!=0)automaticAdDue=WorkshopMonetizationState.RecordCompletion(level.Id+":"+puzzle.AttemptId);
            elapsed = 0;
            if(level!=null && level.Number==0)progressCaption.text="Prototype saved. Replay to try another route.";
            else if(level!=null)progressCaption.text=WorkshopLevelProgress.CompletedCount==WorkshopLevels.All.Count
                ? "ALL "+WorkshopLevels.All.Count+" LEVELS COMPLETE!"
                : WorkshopLevels.Next(level.Id)==null?"Your level progress is saved.":"Your progress is saved. The next level is unlocked.";
            if(puzzle.CoinReward>0)progressCaption.text+="\n+"+puzzle.CoinReward+" COINS";
            if(level!=null && level.Id==WorkshopCarReplay.LevelId && WorkshopCarReplay.IsVariant(puzzle.LayoutSeed))
                progressCaption.text="REPLAY "+WorkshopCarReplay.Number(puzzle.LayoutSeed)+" • "+WorkshopCarReplay.CompletedCount+"/3 SOLVED\n"+
                    (puzzle.CoinReward>0?"+"+puzzle.CoinReward+" COINS • ":"")+(puzzle.CoinReward==8?"NEW VARIATION CLEAR":"REPLAY CLEAR");
            overlay.SetActive(true);
            card.localScale = Vector3.one * 0.85f;
            foreach (var piece in confetti) piece.gameObject.SetActive(true);
            Animate();
            GetComponent<Radio3DFeedback>().PlayCompletion();
        }

        private void LateUpdate()
        {
            if (!IsVisible) return;
            if (puzzle.State != Radio3DPuzzle.PuzzleState.Won) { overlay.SetActive(false); return; }
            elapsed += Time.unscaledDeltaTime;
            Animate();
        }

        private void Animate()
        {
            var backdrop = overlay.GetComponent<RectTransform>();
            var canvas = overlay.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
            // Cover the full canvas even when the safe-area layout is a narrow portrait column.
            canvas.GetWorldCorners(corners);
            Vector2 extent = Vector2.zero;
            foreach (var corner in corners)
            {
                Vector3 point = backdrop.InverseTransformPoint(corner);
                extent = Vector2.Max(extent, new Vector2(Mathf.Abs(point.x), Mathf.Abs(point.y)));
            }
            backdrop.sizeDelta = extent * 2f;
            card.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, Mathf.SmoothStep(0, 1, elapsed / 0.3f));
            for (int i = 0; i < confetti.Length; i++)
            {
                confetti[i].gameObject.SetActive(elapsed < 2.5f);
                confetti[i].anchoredPosition = new Vector2(-490 + (i * 137 % 980), 680 - elapsed * (360 + i % 5 * 45));
                confetti[i].localRotation = Quaternion.Euler(0, 0, i * 31 + elapsed * (i % 2 == 0 ? 160 : -160));
            }
        }

        private void AddButton(string name, string caption, float y, Color color, UnityEngine.Events.UnityAction action)
        {
            var image = Box(name, card, new Vector2(0, y), new Vector2(680, 92), color);
            image.gameObject.AddComponent<Button>().onClick.AddListener(action);
            Text(image.transform, caption, 34, 0, new Color(1f, 0.97f, 0.88f));
        }
        private static Image Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(parent, false);
            PrototypeLevelBuilder.SetRect(obj.GetComponent<RectTransform>(), Vector2.one * 0.5f, Vector2.one * 0.5f, position, size);
            var image = obj.GetComponent<Image>(); image.color = color; return image;
        }
        private static UnityEngine.UI.Text Text(Transform parent, string caption, int size, float y, Color color)
        {
            var text = PrototypeLevelBuilder.CreateText("Label", parent, caption, size, TextAnchor.MiddleCenter, color);
            text.raycastTarget = false;
            PrototypeLevelBuilder.SetRect(text.rectTransform, Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(0, y), new Vector2(850, 90));
            return text;
        }
        private void OnDestroy()
        {
            if (puzzle == null) return;
            puzzle.Completed -= Show;
            puzzle.Restarted -= Hide;
        }
    }
}

