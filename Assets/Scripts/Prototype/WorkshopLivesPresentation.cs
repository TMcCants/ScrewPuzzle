using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    /// <summary>Shared lives badge and a terminal loss/out-of-lives screen.</summary>
    public sealed class WorkshopLivesPresentation : MonoBehaviour
    {
        private RectTransform layout, badge, overlay;
        private Radio3DPuzzle puzzle;
        private Text badgeText, title, explanation, retryText;
        private Button retry;
        private readonly Vector3[] corners = new Vector3[4];

        public void Configure(RectTransform parent, Radio3DPuzzle board = null)
        {
            layout = parent;
            puzzle = board;
            badge = Box("Lives Badge", layout, Vector2.zero, new Vector2(600, 42), new Color(.09f,.30f,.28f,.96f)).rectTransform;
            badge.GetComponent<Image>().raycastTarget = false;
            badgeText = Label("Lives Count", badge, "", 24, Vector2.zero, new Vector2(590, 40), Color.white);
            if (puzzle == null) { LateUpdate(); return; }
            overlay = Box("Game Over Overlay", layout, Vector2.zero, new Vector2(1080,1920), new Color(.02f,.03f,.03f,.88f)).rectTransform;
            var card = Box("Game Over Card", overlay, Vector2.zero, new Vector2(900,700), new Color(.98f,.94f,.85f)).rectTransform;
            title = Label("Game Over Title", card, "GAME OVER", 58, new Vector2(0,235), new Vector2(820,100), new Color(.55f,.15f,.10f));
            explanation = Label("Game Over Explanation", card, "", 30, new Vector2(0,65), new Vector2(800,190), new Color(.22f,.20f,.15f));
            var retryImage = Box("Retry Puzzle", card, new Vector2(0,-110), new Vector2(700,90), new Color(.10f,.40f,.35f));
            retry = retryImage.gameObject.AddComponent<Button>();
            retryText = Label("Retry Label", retryImage.transform, "TRY AGAIN", 30, Vector2.zero, new Vector2(680,85), Color.white);
            retry.onClick.AddListener(() =>
            {
                if (WorkshopLives.Count > 0)
                {
                    GetComponent<Radio3DInteraction>().ResetView();
                    puzzle.Retry();
                }
            });
            var shop = Box("Game Over Shop", card, new Vector2(0,-230), new Vector2(700,90), new Color(.46f,.29f,.17f));
            shop.gameObject.AddComponent<Button>().onClick.AddListener(ThreeDBoardNavigation.OpenSelector);
            Label("Shop Label", shop.transform, "BACK TO SHOP", 30, Vector2.zero, new Vector2(680,85), Color.white);
            puzzle.Failed += OnFailed;
            overlay.gameObject.SetActive(false);
            LateUpdate();
        }

        private static string Countdown(int seconds) => (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        private void OnFailed() { FeedbackAudio.PlayLoss(); LateUpdate(); }

        private void LateUpdate()
        {
            if (layout == null) return;
            int lives = WorkshopLives.Count;
            string remaining = Countdown(WorkshopLives.SecondsUntilNextLife);
            badge.SetAsLastSibling();
            badge.anchoredPosition = new Vector2(0, layout.rect.height * .5f - 35);
            badgeText.text = "LIVES " + lives + " / " + WorkshopLives.MaxLives + (lives < WorkshopLives.MaxLives ? "   •   NEXT " + remaining : "");
            if (puzzle == null) return;
            bool visible = puzzle.State == Radio3DPuzzle.PuzzleState.Lost || (lives == 0 && puzzle.State == Radio3DPuzzle.PuzzleState.Playing);
            overlay.gameObject.SetActive(visible);
            if (!visible) return;
            overlay.SetAsLastSibling();
            bool full = puzzle.Rack.Count >= puzzle.CurrentRackCapacity;
            title.text = full ? "GAME OVER" : "OUT OF LIVES";
            explanation.text = (full ? "The holding rack is full.\n" : "") + "Lives: " + lives + " / " + WorkshopLives.MaxLives + "\n" +
                (lives == 0 ? "Next life in " + remaining + "." : "Try a different order next time.") + "\nOne life returns every 15 minutes.";
            retry.interactable = lives > 0;
            retryText.text = lives > 0 ? "TRY AGAIN" : "NEXT LIFE IN " + remaining;
            var canvas = layout.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
            canvas.GetWorldCorners(corners);
            Vector2 extent = Vector2.zero;
            foreach (var corner in corners)
            {
                Vector3 point = overlay.InverseTransformPoint(corner);
                extent = Vector2.Max(extent, new Vector2(Mathf.Abs(point.x),Mathf.Abs(point.y)));
            }
            overlay.sizeDelta = extent * 2;
        }

        private static Image Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
        {
            var obj = new GameObject(name,typeof(RectTransform),typeof(Image));
            obj.transform.SetParent(parent,false);
            PrototypeLevelBuilder.SetRect(obj.GetComponent<RectTransform>(),Vector2.one*.5f,Vector2.one*.5f,position,size);
            var image = obj.GetComponent<Image>(); image.color = color; return image;
        }
        private static Text Label(string name, Transform parent, string value, int size, Vector2 position, Vector2 extent, Color color)
        {
            var text = PrototypeLevelBuilder.CreateText(name,parent,value,size,TextAnchor.MiddleCenter,color);
            PrototypeLevelBuilder.SetRect(text.rectTransform,Vector2.one*.5f,Vector2.one*.5f,position,extent);
            text.raycastTarget = false; return text;
        }
        private void OnDestroy() { if (puzzle != null) puzzle.Failed -= OnFailed; }
    }
}
