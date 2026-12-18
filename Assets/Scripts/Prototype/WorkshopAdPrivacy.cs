using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public sealed class WorkshopAdPrivacy : MonoBehaviour
    {
        public const string AgeChoiceKey = "workshop.ads.ageChoice.v1";
        private static WorkshopAdPrivacy instance;
        private readonly ConcurrentQueue<Action> events = new ConcurrentQueue<Action>();
        private bool requesting, completed, privacyOpen;
        private GameObject question;
        public static bool AdultConfirmed => PlayerPrefs.GetInt(AgeChoiceKey, 0) == 2;
        public static bool CanRequestAds => instance != null && instance.completed && !instance.privacyOpen
            && AdultConfirmed && ConsentInformation.CanRequestAds();
        public static bool PrivacyOptionsRequired => AdultConfirmed
            && ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
        public static void Prepare()
        {
            if (Application.isBatchMode || Application.isEditor || !WorkshopAdSettings.Read().UsesLiveInventory) return;
            if (instance == null)
            {
                instance = new GameObject("Ad Privacy").AddComponent<WorkshopAdPrivacy>();
                DontDestroyOnLoad(instance.gameObject);
            }
            if (AdultConfirmed) instance.GatherConsent();
            else if (!PlayerPrefs.HasKey(AgeChoiceKey)) instance.ShowAgeQuestion();
        }
        private void Update() { while (events.TryDequeue(out var action)) action(); }
        private void GatherConsent()
        {
            if (requesting || completed) return;
            requesting = true;
            ConsentInformation.Update(new ConsentRequestParameters { TagForUnderAgeOfConsent = false }, error => events.Enqueue(() =>
            {
                if (error != null) { requesting = false; completed = true; return; }
                ConsentForm.LoadAndShowConsentFormIfRequired(formError => events.Enqueue(() =>
                { requesting = false; completed = true; }));
            }));
        }
        public static void ShowChoices()
        {
            if (instance == null) Prepare();
            if (instance == null || instance.privacyOpen || WorkshopGoogleRewardedAds.IsShowing) return;
            if (PrivacyOptionsRequired)
            {
                instance.privacyOpen = true;
                ConsentForm.ShowPrivacyOptionsForm(error => instance.events.Enqueue(() => instance.privacyOpen = false));
            }
            else if (!AdultConfirmed) instance.ShowAgeQuestion();
            else { instance.completed = false; instance.GatherConsent(); }
        }
        private void Choose(int choice)
        {
            PlayerPrefs.SetInt(AgeChoiceKey, choice); PlayerPrefs.Save();
            if(Application.isPlaying)Destroy(question);else DestroyImmediate(question);
            question = null;
            if (AdultConfirmed) GatherConsent();
        }
        private void ShowAgeQuestion()
        {
            if (question != null) return;
            question = new GameObject("Ad Age Question", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            question.transform.SetParent(transform, false);
            var canvas = question.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 32750;
            var scaler = question.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = .5f;
            var shade = new GameObject("Question Background", typeof(RectTransform), typeof(Image));
            shade.transform.SetParent(question.transform, false);
            var rect = shade.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            shade.GetComponent<Image>().color = new Color(.04f, .10f, .11f, .98f);
            Label("Age Question", "ARE YOU 18 OR OLDER?", 280, 44);
            Label("Age Explanation", "Your choice stays on this device.\nAds are available only to adults.\nYou can play either way.", 100, 32);
            Choice("Adult Choice", "18 OR OLDER", -100, 2);
            Choice("Younger Choice", "UNDER 18", -240, 1);
            Choice("Skip Age Choice", "PREFER NOT TO SAY", -380, 1);
        }
        private void Label(string name, string value, float y, int size)
        {
            var text = PrototypeLevelBuilder.CreateText(name, question.transform, value, size, TextAnchor.MiddleCenter, Color.white);
            PrototypeLevelBuilder.SetRect(text.rectTransform, Vector2.one * .5f, Vector2.one * .5f, new Vector2(0, y), new Vector2(940, 180));
        }
        private void Choice(string name, string value, float y, int choice)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button)); obj.transform.SetParent(question.transform, false);
            PrototypeLevelBuilder.SetRect(obj.GetComponent<RectTransform>(), Vector2.one * .5f, Vector2.one * .5f, new Vector2(0, y), new Vector2(850, 105));
            obj.GetComponent<Image>().color = new Color(.13f, .37f, .34f);
            var text = PrototypeLevelBuilder.CreateText(name + " Label", obj.transform, value, 34, TextAnchor.MiddleCenter, Color.white);
            text.raycastTarget = false;
            var rect = text.rectTransform; rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            obj.GetComponent<Button>().onClick.AddListener(() => Choose(choice));
        }
        private void OnDestroy() { if (instance == this) instance = null; }
    }
}
