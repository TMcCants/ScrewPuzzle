using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    // Shared toy-focused presentation, opted into one board at a time.
    public sealed class WorkshopToyFocusedHud : MonoBehaviour
    {
        private GameObject settings;
        public void Configure(RectTransform layout,Radio3DPuzzle puzzle,Radio3DInteraction input,Slider zoom,Text status,WorkshopLevel level)
        {
            GetComponent<WorkshopTrayPresentation>().UseCompactLayout();
            layout.Find("Lives Badge").gameObject.SetActive(false);
            layout.Find("Boards").gameObject.SetActive(false);
            layout.Find("Collapsible Help").gameObject.SetActive(false);
            status.rectTransform.anchoredPosition=new Vector2(0,90);
            status.rectTransform.sizeDelta=new Vector2(910,100);status.fontSize=25;
            if(level.Number>=3 && level.Number<=60)
            {
                var backing=Box("Compact Status Backing",layout,Vector2.zero,new Vector2(970,90),new Color(.08f,.16f,.19f,.65f));
                backing.raycastTarget=false;backing.rectTransform.anchorMin=status.rectTransform.anchorMin;backing.rectTransform.anchorMax=status.rectTransform.anchorMax;
                backing.rectTransform.anchoredPosition=status.rectTransform.anchoredPosition;backing.transform.SetSiblingIndex(status.transform.GetSiblingIndex());
            }
            var rail=(RectTransform)layout.Find("Zoom Bar");
            rail.anchoredPosition=new Vector2(-480,-660);rail.sizeDelta=new Vector2(78,430);
            rail.GetComponent<Image>().color=new Color(.08f,.16f,.19f,.6f);
            rail.Find("Label").gameObject.SetActive(false);
            var track=(RectTransform)zoom.transform;track.anchoredPosition=new Vector2(0,-22);track.sizeDelta=new Vector2(76,280);
            var line=(RectTransform)track.Find("Rail");line.sizeDelta=new Vector2(8,270);
            var area=(RectTransform)track.Find("Handle Area");area.sizeDelta=new Vector2(76,250);
            zoom.direction=Slider.Direction.BottomToTop;
            zoom.handleRect.sizeDelta=new Vector2(-12,58);
            var fit=(RectTransform)rail.Find("Fit Toy");fit.anchoredPosition=new Vector2(0,177);fit.sizeDelta=new Vector2(76,76);
            var fitText=fit.GetComponentInChildren<Text>();fitText.text="↺";fitText.fontSize=44;fitText.rectTransform.sizeDelta=new Vector2(74,74);
            fit.GetComponent<Button>().onClick.AddListener(input.ResetView);
            var hint=(RectTransform)layout.Find("Hint");hint.anchoredPosition=new Vector2(310,860);hint.sizeDelta=new Vector2(100,88);
            var hintText=hint.GetComponentInChildren<Text>();hintText.text="?";hintText.fontSize=40;hintText.rectTransform.sizeDelta=new Vector2(98,86);
            ButtonAt("Back Home","‹",layout,new Vector2(-460,860),new Vector2(96,88),()=>ThreeDBoardNavigation.OpenHome());
            if(level.Number>0)Box("Compact Title Backing",layout,new Vector2(-90,860),new Vector2(560,80),new Color(.08f,.16f,.19f,.82f)).raycastTarget=false;
            var title=PrototypeLevelBuilder.CreateText("Compact Level Title",layout,level.Number==0?"CHALLENGE LAB":WorkshopProgressionPaths.Label(level)+" • "+level.Name.ToUpperInvariant(),30,TextAnchor.MiddleLeft,new Color(1,.94f,.80f));
            title.raycastTarget=false;PrototypeLevelBuilder.SetRect(title.rectTransform,Vector2.one*.5f,Vector2.one*.5f,new Vector2(-90,860),new Vector2(560,80));
            var turnTip=PrototypeLevelBuilder.CreateText("Turn Toy Tip",layout,"DRAG TO TURN • EXPLORE EVERY SIDE",24,TextAnchor.MiddleCenter,new Color(1,.94f,.80f));
            if(level.CollectionId==WorkshopCollections.SeasideWorkshop)
            {seasideText=true;anchorWinchText=level.Id=="seaside-workshop-009";compactTitle=title;compactStatus=status;coaching=turnTip;RefreshSeasideText();}
            if((level.Number>=3 && level.Number<=24 || WorkshopProgressionPaths.IsDinerExpansion(level)) || (level.CollectionId==WorkshopCollections.MusicRoom || level.CollectionId==WorkshopCollections.SeasideWorkshop))
            {var shadow=turnTip.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(0,0,0,.9f);shadow.effectDistance=new Vector2(1.5f,-1.5f);}
            // Keep tall instruments and arcade cabinets clear, between trays and overflow.
            float turnTipY=WorkshopProgressionPaths.IsDinerExpansion(level)?610:level.CollectionId==WorkshopCollections.VintageArcade || level.CollectionId==WorkshopCollections.MusicRoom || level.CollectionId==WorkshopCollections.SeasideWorkshop?610:430;
            turnTip.raycastTarget=false;PrototypeLevelBuilder.SetRect(turnTip.rectTransform,Vector2.one*.5f,Vector2.one*.5f,new Vector2(0,turnTipY),new Vector2(900,50));
            var tutorial=GetComponent<WorkshopTutorial>();
            input.Rotated+=degrees=>{if(degrees>0 && turnTip!=null && (level.Number==0 || tutorial==null || !tutorial.IsActive))turnTip.gameObject.SetActive(false);};
            if(level.Number>0){coaching=turnTip;lesson=tutorial;}
            var shade=Box("Play Settings",layout,Vector2.zero,new Vector2(12000,12000),new Color(.02f,.04f,.06f,.88f));settings=shade.gameObject;
            var card=Box("Settings Card",shade.transform,Vector2.zero,new Vector2(820,820),new Color(.12f,.22f,.25f));
            var caption=PrototypeLevelBuilder.CreateText("Settings Title",card.transform,"SETTINGS",42,TextAnchor.MiddleCenter,Color.white);
            caption.raycastTarget=false;PrototypeLevelBuilder.SetRect(caption.rectTransform,Vector2.one*.5f,Vector2.one*.5f,new Vector2(0,315),new Vector2(740,80));
            Move("Sound",200);Move("Music",75);Move("Restart",-50);Move("Help",-175);
            ButtonAt("Close Settings","BACK TO PLAY",card.transform,new Vector2(0,-310),new Vector2(650,90),()=>settings.SetActive(false));
            settings.SetActive(false);
            ButtonAt("Open Play Settings","⚙",layout,new Vector2(455,860),new Vector2(100,88),()=>{input.CancelPointer();settings.SetActive(true);settings.transform.SetAsLastSibling();});
            var finish=layout.Find("Completion Overlay/Completion Card/Next Toy");
            if(finish!=null && level.Number==0){var button=finish.GetComponent<Button>();button.onClick.RemoveAllListeners();button.onClick.AddListener(ThreeDBoardNavigation.OpenHome);finish.GetComponentInChildren<Text>().text="BACK TO HOME";}
            layout.Find("Completion Overlay/Completion Card/Back to Shop").gameObject.SetActive(false);
            // The loss screen keeps its retry controls but exits to the landing page.
            var exit=layout.Find("Game Over Overlay/Game Over Card/Game Over Shop");
            if(exit!=null){var button=exit.GetComponent<Button>();button.onClick.RemoveAllListeners();button.onClick.AddListener(ThreeDBoardNavigation.OpenHome);exit.GetComponentInChildren<Text>().text="BACK TO HOME";}

            void Move(string name,float y)
            {
                var item=(RectTransform)layout.Find(name);item.SetParent(card.transform,false);item.anchoredPosition=new Vector2(0,y);item.sizeDelta=new Vector2(650,90);
                var label=item.GetComponentInChildren<Text>();label.rectTransform.sizeDelta=new Vector2(640,86);
                if(name=="Help"){label.text="HOW TO PLAY";item.GetComponent<Button>().onClick.AddListener(()=>settings.SetActive(false));}
                if(name=="Restart")item.GetComponent<Button>().onClick.AddListener(()=>settings.SetActive(false));
            }
        }
        private Text coaching;
        private Text compactTitle,compactStatus;
        private bool seasideText;
        private bool anchorWinchText;
        private WorkshopTutorial lesson;
        private void RefreshSeasideText()
        {
            if(!seasideText)return;
            bool landscape=Screen.width>Screen.height;
            if(compactTitle!=null)compactTitle.fontSize=anchorWinchText?(landscape?29:28):(landscape?32:30);
            if(compactStatus!=null)compactStatus.fontSize=landscape?28:25;
            if(coaching!=null)coaching.fontSize=landscape?30:24;
        }
        private void LateUpdate()
        {
            RefreshSeasideText();
            if(coaching==null || lesson==null || !lesson.IsActive)return;
            coaching.gameObject.SetActive(false);
        }
        public void Back(){if(settings!=null && settings.activeSelf)settings.SetActive(false);else ThreeDBoardNavigation.OpenHome();}
        private static Image Box(string name,Transform parent,Vector2 position,Vector2 size,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);
            var image=go.GetComponent<Image>();image.color=color;
            PrototypeLevelBuilder.SetRect(image.rectTransform,Vector2.one*.5f,Vector2.one*.5f,position,size);return image;
        }
        private static void ButtonAt(string name,string caption,Transform parent,Vector2 position,Vector2 size,UnityEngine.Events.UnityAction action)
        {
            var image=Box(name,parent,position,size,new Color(.13f,.30f,.32f));image.gameObject.AddComponent<Button>().onClick.AddListener(action);
            var text=PrototypeLevelBuilder.CreateText(name+" Label",image.transform,caption,32,TextAnchor.MiddleCenter,new Color(1,.94f,.8f));text.raycastTarget=false;
            PrototypeLevelBuilder.SetRect(text.rectTransform,Vector2.one*.5f,Vector2.one*.5f,Vector2.zero,size);
        }
    }
}












