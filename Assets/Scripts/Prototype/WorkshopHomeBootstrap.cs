using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public sealed partial class WorkshopHomeBootstrap : MonoBehaviour
    {
        public static bool CategoriesOnArrival;
        private static bool splashShown;
        private RectTransform layout, page;
        private RawImage backdrop;
        private CanvasGroup splash;
        private RectTransform openingLayout;
        public const float SplashDuration = 1.5f;
        public const float OpeningRevealDuration = 1.2f;
        public bool IsStartupVisible => splash != null;
        private string currentPage;
        private Text musicLabel, soundLabel;
        private string profileDraft;
        private Sprite rounded;
        private Texture2D roundedTexture;
        private static readonly Color Ink = new Color(.25f,.20f,.15f);
        private static readonly Color Cream = new Color(.98f,.95f,.87f);
        private static readonly Color Teal = new Color(.13f,.37f,.34f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession() { splashShown=false; CategoriesOnArrival=false; }

        private void Awake()
        {
            if(!WorkshopRestoreCommit.BeginStartup())
            {
                ShowRestoreRecoveryBlock();return;
            }
            WorkshopAccountSession.NotifyRestoreRecoveryCompleted();
            WorkshopEconomy.Ensure();
            WorkshopBilling.Prepare();
            WorkshopAutomaticAds.Prepare();
            var camera = new GameObject("Home Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
            camera.backgroundColor = Color.black; camera.clearFlags=CameraClearFlags.SolidColor;
            var canvas = new GameObject("Home UI",typeof(Canvas),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            backdrop=new GameObject("Home Backdrop",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            backdrop.transform.SetParent(canvas.transform,false);
            backdrop.texture=Resources.Load<Texture2D>("Art/Workshop/Toy-Shop-Background");
            backdrop.raycastTarget=false;
            Stretch(backdrop.rectTransform);
            var wash=Box("Home Wash",canvas.transform,Vector2.zero,Vector2.zero,new Color(.25f,.18f,.12f,.32f));
            Stretch(wash.rectTransform);
            layout=new GameObject("Home Layout",typeof(RectTransform)).GetComponent<RectTransform>();
            layout.SetParent(canvas.transform,false); layout.sizeDelta=new Vector2(1080,1500);
            if(FindFirstObjectByType<EventSystem>()==null) new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            MakeRounded();
            if(CategoriesOnArrival) { CategoriesOnArrival=false; ShowCategories(); } else ShowHome();
            if(!splashShown) { splashShown=true; StartCoroutine(ShowSplash(canvas.transform)); }
            else WorkshopMusic.EnsurePlaying();
            RefreshLayout(Screen.safeArea);
            gameObject.AddComponent<WorkshopLivesPresentation>().Configure(layout);
            _ = WorkshopLives.Count;
            WorkshopRestoreCommit.FinishStartup();
            // Initialize optional sign-in on launch so persisted accounts save without visiting Settings.
            _ = WorkshopAccountSession.Instance;
            if(WorkshopAccountSession.Instance.Deletion?.BlocksGameplay==true)ShowAccountDeletion();
        }

        private IEnumerator ShowSplash(Transform canvas)
        {
            // Load the title artwork during the studio ident. The opening stays up
            // until preparation is complete, without inventing a loading percentage.
            var artwork=Resources.LoadAsync<Texture2D>("Art/Workshop/Opening-Toys-Realistic");
            var cover=Box("Lunyx Splash",canvas,Vector2.zero,Vector2.zero,Color.black);
            Stretch(cover.rectTransform); cover.sprite=null; cover.type=Image.Type.Simple; cover.raycastTarget=true;
            splash=cover.gameObject.AddComponent<CanvasGroup>();
            var controls=layout.gameObject.AddComponent<CanvasGroup>();
            controls.interactable=false; controls.blocksRaycasts=false;
            var logo=new GameObject("Lunyx Logo",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            logo.transform.SetParent(cover.transform,false);
            logo.texture=Resources.Load<Texture2D>("Art/Workshop/Lunyx-Logo"); logo.raycastTarget=false;
            var fit=logo.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio=4f/3f;
            var logoGroup=logo.gameObject.AddComponent<CanvasGroup>(); logoGroup.alpha=0;
            // The supplied logo is displayed intact with its original black background.
            float elapsed=0;
            yield return null; // Discard the first scene-loading frame before timing the visible logo.
            while(elapsed<SplashDuration)
            {
                if(Application.isFocused || Application.isBatchMode) elapsed+=Mathf.Min(Time.unscaledDeltaTime,.1f);
                logoGroup.alpha=Mathf.Clamp01(elapsed/.25f);
                if(elapsed>SplashDuration-.25f) logoGroup.alpha=Mathf.Clamp01((SplashDuration-elapsed)/.25f);
                yield return null;
            }
            logo.gameObject.SetActive(false);
            Destroy(logo.gameObject);
            cover.gameObject.name="Unscrew Wonders Opening";
            cover.color=new Color(.035f,.19f,.21f);
            openingLayout=new GameObject("Opening Layout",typeof(RectTransform)).GetComponent<RectTransform>();
            openingLayout.SetParent(cover.transform,false);
            openingLayout.sizeDelta=new Vector2(1080,1500);
            RefreshLayout(Screen.safeArea);
            Label("Opening Eyebrow",openingLayout,"LUNYX INTERACTIVE STUDIOS",new Vector2(0,610),new Vector2(900,60),26,new Color(.67f,.84f,.8f));
            var title=Label("Opening Title",openingLayout,"UNSCREW\nWONDERS",new Vector2(0,395),new Vector2(980,280),100,Cream);
            title.fontStyle=FontStyle.Bold;
            Label("Opening Tagline",openingLayout,"A little curiosity. A piece at a time.",new Vector2(0,180),new Vector2(960,75),32,new Color(1f,.79f,.43f));
            Box("Opening Shelf",openingLayout,new Vector2(0,-385),new Vector2(960,18),new Color(.82f,.57f,.29f));
            // Dedicated promotional artwork; playable board and shelf assets stay independent.
            var toyImage=OpeningToy("Opening Toy Artwork",new Vector2(0,-140),new Vector2(960,480));
            var status=Label("Opening Status",openingLayout,"Getting the Toy Shop ready…",new Vector2(0,-470),new Vector2(900,65),28,new Color(.67f,.84f,.8f));
            Label("Opening Footer",openingLayout,"TURN IT. MATCH IT. TAKE IT APART.",new Vector2(0,-620),new Vector2(960,65),25,Cream);
            elapsed=0;
            while(elapsed<OpeningRevealDuration || !artwork.isDone)
            {
                if(artwork.isDone)
                {
                    SetOpeningArt(toyImage,artwork.asset as Texture2D);
                    status.text="TOY SHOP";
                }
                if(Application.isFocused || Application.isBatchMode) elapsed+=Mathf.Min(Time.unscaledDeltaTime,.1f);
                yield return null;
            }
            // Compose the existing score while the opening still covers Home.
            WorkshopMusic.EnsurePlaying();
            elapsed=0;
            while(elapsed<.3f)
            {
                if(Application.isFocused || Application.isBatchMode) elapsed+=Mathf.Min(Time.unscaledDeltaTime,.1f);
                splash.alpha=1-Mathf.Clamp01(elapsed/.3f);
                yield return null;
            }
            openingLayout=null;
            Destroy(cover.gameObject); splash=null;
            controls.interactable=true; controls.blocksRaycasts=true;
            WorkshopMusic.EnsurePlaying();
        }

        private RawImage OpeningToy(string name,Vector2 position,Vector2 size)
        {
            var frame=new GameObject(name+" Frame",typeof(RectTransform)).GetComponent<RectTransform>();
            frame.SetParent(openingLayout,false);
            PrototypeLevelBuilder.SetRect(frame,Vector2.one*.5f,Vector2.one*.5f,position,size);
            var image=new GameObject(name,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(frame,false);
            image.color=Color.clear; image.raycastTarget=false;
            image.gameObject.AddComponent<AspectRatioFitter>().aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            return image;
        }

        private static void SetOpeningArt(RawImage image,Texture2D texture)
        {
            image.texture=texture;
            if(texture==null) return;
            image.color=Color.white;
            image.GetComponent<AspectRatioFitter>().aspectRatio=(float)texture.width/texture.height;
        }

        private void BeginPage(string name,string title,string subtitle)
        {
            currentPage=name; musicLabel=soundLabel=null;
            if(page!=null) { page.gameObject.SetActive(false); Destroy(page.gameObject); }
            page=new GameObject(name+" Page",typeof(RectTransform)).GetComponent<RectTransform>();
            page.SetParent(layout,false); page.sizeDelta=layout.sizeDelta;
            Box("Page Card",page,Vector2.zero,new Vector2(920,1300),Cream);
            Label("Studio",page,"LUNYX  INTERACTIVE STUDIOS",new Vector2(0,550),new Vector2(820,55),25,new Color(.49f,.35f,.16f));
            Label("Page Title",page,title,new Vector2(0,440),new Vector2(820,140),48,Ink);
            Label("Page Subtitle",page,subtitle,new Vector2(0,325),new Vector2(790,100),28,Ink);
        }
        public void ShowHome()
        {
            BeginPage("Home","PUZZLE COLLECTIONS",string.IsNullOrEmpty(WorkshopPlayerProfile.Nickname)
                ? "Welcome! Make a little time to play." : "Welcome back, "+WorkshopPlayerProfile.Nickname+"!");
            var greeting=page.Find("Page Subtitle").GetComponent<RectTransform>();
            greeting.anchoredPosition=new Vector2(65,325);greeting.sizeDelta=new Vector2(600,100);
            var avatar=ProfileIcon("Home Profile Icon",page,WorkshopProfileIcons.Selected,new Vector2(-330,325),new Vector2(128,128));
            avatar.raycastTarget=true;avatar.gameObject.AddComponent<Button>().onClick.AddListener(ShowProfile);
            ButtonAt("Home Play","PLAY",140,ShowCategories,Teal);
            var level=WorkshopLevelProgress.NextPlayable;
            bool pending=level!=null && WorkshopRunSave.HasRun(level.Id);
            var resume=ButtonAt("Home Continue",level==null?"ALL LEVELS COMPLETE":
                (pending?"RESUME":"PLAY")+"  •  "+WorkshopProgressionPaths.Label(level)+"  •  "+level.Name,0,
                WorkshopPlayerProfile.Continue,new Color(.62f,.37f,.18f));
            resume.interactable=level!=null;
            ButtonAt("Open Settings","SETTINGS",-160,ShowSettings,new Color(.32f,.38f,.39f));
            if(!WorkshopPlatformFeatures.LocalOnlyBeta)ButtonAt("Open Store","STORE",-300,ShowStore,Teal);
            Label("Home Coins",page,"COINS  "+WorkshopEconomy.Coins,new Vector2(0,WorkshopBonusShop.Enabled?-420:-330),new Vector2(780,65),28,Ink);
            Label("Home Note",page,WorkshopPlatformFeatures.LocalOnlyBeta?"IPHONE BETA\nProgress saves on this device.":"A little curiosity. A piece at a time.",new Vector2(0,WorkshopBonusShop.Enabled?-525:-490),new Vector2(780,90),27,Ink);
        }
        public void ShowCategories()
        {
            BeginPage("Categories","CHOOSE A COLLECTION","Swipe up to explore every collection.");
            int firstCollectionChild=page.childCount;
            CategoryArt("Toy Shop Category Art",WorkshopCollections.ToyShop,260);
            ButtonAt("Open Toy Shop","TOY SHOP  •  " + ThreeDBoardProgress.CollectionStatus,170,ThreeDBoardNavigation.OpenToyShop,Teal);
            CategoryArt("Retro Diner Category Art",WorkshopCollections.RetroDiner,65);
            ButtonAt("Open Retro Diner","RETRO DINER  •  "+(WorkshopCollections.IsUnlocked(WorkshopCollections.RetroDiner)?WorkshopCollections.Status(WorkshopCollections.RetroDiner)+(WorkshopProgressionPaths.HasNewDinerBoard?" • NEW":""):"COMPLETE LEVEL 12 TO UNLOCK"),-25,ThreeDBoardNavigation.OpenDiner,new Color(.67f,.24f,.18f)).GetComponentInChildren<Text>().fontSize=28;
            CategoryArt("Vintage Arcade Category Art",WorkshopCollections.VintageArcade,-130);
            ButtonAt("Open Vintage Arcade","VINTAGE ARCADE  •  "+(WorkshopCollections.IsUnlocked(WorkshopCollections.VintageArcade)?WorkshopCollections.Status(WorkshopCollections.VintageArcade)+(WorkshopProgressionPaths.HasNewArcadeBoard?" • NEW":""):"COMPLETE LEVEL 18 TO UNLOCK"),-220,ThreeDBoardNavigation.OpenArcade,new Color(.16f,.27f,.60f)).GetComponentInChildren<Text>().fontSize=28;
            CategoryArt("Music Room Category Art",WorkshopCollections.MusicRoom,-325);
            ButtonAt("Open Music Room","MUSIC ROOM  •  "+(WorkshopCollections.IsUnlocked(WorkshopCollections.MusicRoom)?WorkshopCollections.Status(WorkshopCollections.MusicRoom)+(WorkshopProgressionPaths.HasNewMusicBoard?" • NEW":""):"COMPLETE LEVEL 24 TO UNLOCK"),-415,ThreeDBoardNavigation.OpenMusicRoom,new Color(.30f,.20f,.11f)).GetComponentInChildren<Text>().fontSize=28;
            CategoryArt("Seaside Workshop Category Art",WorkshopCollections.SeasideWorkshop,-520);
            ButtonAt("Open Seaside Workshop","SEASIDE WORKSHOP  •  "+(WorkshopCollections.IsUnlocked(WorkshopCollections.SeasideWorkshop)?WorkshopCollections.Status(WorkshopCollections.SeasideWorkshop)+(WorkshopProgressionPaths.HasNewSeasideBoard?" • NEW":""):"COMPLETE LEVEL 30 TO UNLOCK"),-610,ThreeDBoardNavigation.OpenSeaside,new Color(.025f,.30f,.45f)).GetComponentInChildren<Text>().fontSize=28;
            ScrollCollections(firstCollectionChild);
            ButtonAt("Categories Home","BACK TO HOME",-570,ShowHome,new Color(.42f,.36f,.29f));
        }
        private void ScrollCollections(int firstChild)
        {
            var entries=new List<Transform>();for(int i=firstChild;i<page.childCount;i++)entries.Add(page.GetChild(i));
            var viewport=new GameObject("Collection List",typeof(RectTransform),typeof(Image),typeof(RectMask2D),typeof(ScrollRect)).GetComponent<RectTransform>();
            viewport.SetParent(page,false);PrototypeLevelBuilder.SetRect(viewport,Vector2.one*.5f,Vector2.one*.5f,new Vector2(0,-70),new Vector2(860,820));
            viewport.GetComponent<Image>().color=Color.clear;
            var content=new GameObject("Collection List Content",typeof(RectTransform)).GetComponent<RectTransform>();content.SetParent(viewport,false);
            content.anchorMin=content.anchorMax=new Vector2(.5f,1);content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(860,1040);content.anchoredPosition=Vector2.zero;
            foreach(var entry in entries)entry.SetParent(content,true);
            var scroll=viewport.GetComponent<ScrollRect>();scroll.viewport=viewport;scroll.content=content;scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=35;
        }
        private void CategoryArt(string name,string collection,float y)
        {
            var image=new GameObject(name,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(page,false);image.texture=Resources.Load<Texture2D>(WorkshopCollections.Background(collection));
            PrototypeLevelBuilder.SetRect(image.rectTransform,Vector2.one*.5f,Vector2.one*.5f,new Vector2(0,y),new Vector2(720,80));
            image.raycastTarget=false;
            if(image.texture!=null){float crop=(80f/720f)*image.texture.width/image.texture.height;float center=collection==WorkshopCollections.VintageArcade?.78f:.5f;image.uvRect=new Rect(0,Mathf.Clamp(center-crop*.5f,0,1-crop),1,crop);}
        }

        public void ShowSettings()
        {
            profileDraft=null;
            BeginPage("Settings","SETTINGS","Make yourself comfortable.");
            soundLabel=ButtonAt("Settings Sound","",140,()=> { FeedbackAudio.ToggleSound(); RefreshAudio(); },Teal).GetComponentInChildren<Text>();
            musicLabel=ButtonAt("Settings Music","",0,()=> { WorkshopMusic.Toggle(); RefreshAudio(); },Teal).GetComponentInChildren<Text>();
            ButtonAt("Open Profile","PLAYER PROFILE",-140,ShowProfile,new Color(.42f,.34f,.51f));
            ButtonAt("How To Play","HOW TO PLAY",-260,ShowGuide,new Color(.42f,.34f,.51f));
            var cloud=WorkshopPlatformFeatures.LocalOnlyBeta
                ?ButtonAt("Settings Device Save","SAVED GAME",-375,ShowDeviceSaveInfo,Teal)
                :ButtonAt("Settings Cloud Save","CLOUD SAVE",-375,ShowCloudSave,Teal);
            cloud.GetComponent<RectTransform>().sizeDelta=new Vector2(760,80);
            ButtonAt("Settings Home","BACK TO HOME",-490,ShowHome,new Color(.42f,.36f,.29f));
            var privacy=ButtonAt("Settings Privacy Policy","PRIVACY POLICY",-610,()=>Application.OpenURL("https://unscrew-wonders-deletion.web.app/privacy-policy/"),Teal);
            privacy.GetComponent<RectTransform>().sizeDelta=new Vector2(760,64);
            if(WorkshopAdSettings.Read().liveAdsEnabled)
            {
                var choices=ButtonAt("Settings Ad Privacy","AD PRIVACY CHOICES",-700,WorkshopAdPrivacy.ShowChoices,Teal);
                choices.GetComponent<RectTransform>().sizeDelta=new Vector2(760,64);
            }
            RefreshAudio();
        }
        private void ShowGuide()
        {
            BeginPage("Guide","HOW TO PLAY","Turn it. Match it. Take it apart.");
            Label("Guide Text",page,"Drag to turn and tilt. Explore every side.\n\nTap bright screws. Match three to clear a tray.\nOverflow starts with five holes.\nUse up to three drills: eight holes maximum.\nDrill before overflow fills.\nUnused tools stay with you between levels.\n\nRemove every screw to release its part.\nBlocked screws need another part removed first.\n\nEvery standard puzzle works with two free trays.\nReset View changes the angle.\nRestart resets this attempt, not unused tools.",
                new Vector2(0,-20),new Vector2(760,650),29,Ink);
            var guided=ButtonAt("Replay Guided Tutorial","PLAY GUIDED TUTORIAL",-410,WorkshopTutorial.ReplayFromSettings,Teal);
            guided.GetComponent<RectTransform>().sizeDelta=new Vector2(760,80);
            ButtonAt("Guide Settings","BACK TO SETTINGS",-520,ShowSettings,new Color(.42f,.36f,.29f));
        }
        public void ShowProfile()
        {
            BeginPage("Profile","YOUR PROFILE","");page.Find("Page Subtitle").gameObject.SetActive(false);
            ProfileIcon("Selected Profile Icon",page,WorkshopProfileIcons.Selected,new Vector2(-225,240),new Vector2(185,185));
            Label("Selected Icon Name",page,WorkshopProfileIcons.Selected.Name+" • "+WorkshopProfileFrames.Selected.Name,new Vector2(100,315),new Vector2(440,65),28,Ink);
            var choose=Box("Choose Profile Icon",page,new Vector2(100,235),new Vector2(440,80),Teal);choose.raycastTarget=true;
            Label("Choose Icon Label",choose.transform,"CHOOSE ICON",Vector2.zero,new Vector2(420,80),28,Cream);
            var chooseFrame=Box("Choose Profile Frame",page,new Vector2(100,135),new Vector2(440,80),Teal);chooseFrame.raycastTarget=true;
            Label("Choose Frame Label",chooseFrame.transform,"CHOOSE FRAME",Vector2.zero,new Vector2(420,80),28,Cream);
            var box=Box("Nickname Input",page,new Vector2(0,-10),new Vector2(760,110),Color.white);
            box.raycastTarget=true;
            var input=box.gameObject.AddComponent<InputField>();
            var text=Label("Nickname Text",box.transform,"",Vector2.zero,new Vector2(700,95),36,Ink);
            text.alignment=TextAnchor.MiddleLeft;
            var placeholder=Label("Nickname Placeholder",box.transform,"Your username",Vector2.zero,new Vector2(700,95),32,new Color(.5f,.48f,.43f));
            placeholder.alignment=TextAnchor.MiddleLeft;
            input.textComponent=text; input.placeholder=placeholder; input.characterLimit=20;
            input.lineType=InputField.LineType.SingleLine; input.text=profileDraft??WorkshopPlayerProfile.Nickname;
            choose.gameObject.AddComponent<Button>().onClick.AddListener(()=>{profileDraft=input.text;ShowIconPicker();});
            chooseFrame.gameObject.AddComponent<Button>().onClick.AddListener(()=>{profileDraft=input.text;ShowFramePicker();});
            Label("Local Profile Note",page,"Saved on this device only.\nYour username is optional.",new Vector2(0,-125),new Vector2(780,80),27,Ink);
            if(!WorkshopPlatformFeatures.LocalOnlyBeta)
            {
                var account=ButtonAt("Open Google Account","GOOGLE ACCOUNT",-225,()=>{profileDraft=input.text;ShowAccount();},Teal);
                account.GetComponent<RectTransform>().sizeDelta=new Vector2(760,72);
                account.GetComponentInChildren<Text>().rectTransform.sizeDelta=new Vector2(720,68);
            }
            ButtonAt("Save Nickname","SAVE",-350,()=> { WorkshopPlayerProfile.SaveName(input.text); ShowSettings(); },Teal);
            ButtonAt("Cancel Nickname","CANCEL",-490,ShowSettings,new Color(.42f,.36f,.29f));
        }
        public void ShowIconPicker()
        {
            BeginPage("Icons","CHOOSE YOUR ICON","Two starter icons are yours. Earn more by playing.");
            var detail=page.Find("Page Subtitle").GetComponent<Text>();
            detail.rectTransform.anchoredPosition=new Vector2(0,345);detail.rectTransform.sizeDelta=new Vector2(800,75);detail.fontSize=25;
            for(int index=0;index<WorkshopProfileIcons.All.Count;index++)
            {
                var icon=WorkshopProfileIcons.All[index];bool unlocked=WorkshopProfileIcons.IsUnlocked(icon),selected=WorkshopProfileIcons.Selected.Id==icon.Id;
                var position=new Vector2((index%3-1)*280,170-(index/3)*255);
                var card=Box("Icon Choice "+icon.Id,page,position,new Vector2(258,238),selected?Teal:new Color(.83f,.77f,.65f));card.raycastTarget=true;
                var face=Box("Icon Choice Face",card.transform,Vector2.zero,new Vector2(246,226),Cream);
                ProfileIcon("Icon Art "+icon.Id,face.transform,icon,new Vector2(0,38),new Vector2(210,130),unlocked?1:.45f);
                Label("Icon Name",face.transform,icon.Name,new Vector2(0,-42),new Vector2(238,42),23,Ink);
                Label("Icon State",face.transform,selected?"SELECTED":unlocked?"AVAILABLE":"LOCKED • "+WorkshopProfileIcons.Completed(icon.Collection)+"/"+icon.Required,
                    new Vector2(0,-87),new Vector2(238,45),21,selected?Teal:Ink);
                card.gameObject.AddComponent<Button>().onClick.AddListener(()=>
                {
                    if(WorkshopProfileIcons.Select(icon.Id))ShowIconPicker();
                    else detail.text=WorkshopProfileIcons.Requirement(icon);
                });
            }
            var back=ButtonAt("Icons Back","BACK TO PROFILE",-550,ShowProfile,Teal);
            back.GetComponent<RectTransform>().sizeDelta=new Vector2(760,88);
        }
        public void ShowFramePicker()
        {
            BeginPage("Frames","CHOOSE YOUR FRAME","Teal and gold are yours. Earn more colors by playing.");
            var detail=page.Find("Page Subtitle").GetComponent<Text>();
            detail.rectTransform.anchoredPosition=new Vector2(0,345);detail.rectTransform.sizeDelta=new Vector2(800,75);detail.fontSize=25;
            for(int index=0;index<WorkshopProfileFrames.All.Count;index++)
            {
                var frame=WorkshopProfileFrames.All[index];bool unlocked=WorkshopProfileFrames.IsUnlocked(frame),selected=WorkshopProfileFrames.Selected.Id==frame.Id;
                var position=new Vector2((index%3-1)*280,170-(index/3)*255);
                var card=Box("Frame Choice "+frame.Id,page,position,new Vector2(258,238),selected?Teal:new Color(.83f,.77f,.65f));card.raycastTarget=true;
                var face=Box("Frame Choice Face",card.transform,Vector2.zero,new Vector2(246,226),Cream);
                ProfileIcon("Frame Preview "+frame.Id,face.transform,WorkshopProfileIcons.Selected,new Vector2(0,38),new Vector2(210,130),unlocked?1:.45f,frame);
                Label("Frame Name",face.transform,frame.Name,new Vector2(0,-42),new Vector2(238,42),23,Ink);
                Label("Frame State",face.transform,selected?"SELECTED":unlocked?"AVAILABLE":"LOCKED • "+WorkshopProfileIcons.Completed(frame.Collection)+"/"+frame.Required,
                    new Vector2(0,-87),new Vector2(238,45),21,selected?Teal:Ink);
                card.gameObject.AddComponent<Button>().onClick.AddListener(()=>
                {
                    if(WorkshopProfileFrames.Select(frame.Id))ShowFramePicker();
                    else detail.text=WorkshopProfileFrames.Requirement(frame);
                });
            }
            var back=ButtonAt("Frames Back","BACK TO PROFILE",-550,ShowProfile,Teal);
            back.GetComponent<RectTransform>().sizeDelta=new Vector2(760,88);
        }
        private Image ProfileIcon(string name,Transform parent,WorkshopProfileIcon icon,Vector2 position,Vector2 size,float alpha=1,WorkshopProfileFrame style=null)
        {
            style=style??WorkshopProfileFrames.Selected;var color=style.Color;color.a=alpha;
            var frame=Box(name,parent,position,size,color);
            var shine=Color.Lerp(color,Color.white,.27f);shine.a=alpha;
            Box("Frame Highlight",frame.transform,Vector2.zero,size-new Vector2(5,5),shine);
            var inner=Box("Icon Background",frame.transform,Vector2.zero,size-new Vector2(18,18),new Color(.92f,.88f,.78f,alpha));
            var image=new GameObject("Profile Artwork",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();image.transform.SetParent(inner.transform,false);
            image.texture=Resources.Load<Texture2D>(icon.Artwork);image.raycastTarget=false;image.color=new Color(1,1,1,alpha);
            PrototypeLevelBuilder.SetRect(image.rectTransform,Vector2.one*.5f,Vector2.one*.5f,Vector2.zero,size-new Vector2(26,26));
            var fit=image.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio=image.texture==null?2:(float)image.texture.width/image.texture.height;
            return frame;
        }
        private void RefreshAudio()
        {
            if(soundLabel!=null) soundLabel.text="SOUND EFFECTS: "+(FeedbackAudio.IsSoundEnabled?"ON":"OFF");
            if(musicLabel!=null) musicLabel.text="MUSIC: "+(WorkshopMusic.IsEnabled?"ON":"OFF");
        }
        public void RefreshLayout(Rect safe)
        {
            layout.position=safe.center;
            layout.localScale=Vector3.one*Mathf.Min(safe.width/1080f,safe.height/1500f);
            if(openingLayout!=null)
            {
                openingLayout.position=safe.center;
                openingLayout.localScale=layout.localScale;
            }
            if(backdrop.texture!=null)
            {
                float screenAspect=(float)Screen.width/Mathf.Max(1,Screen.height);
                float artAspect=(float)backdrop.texture.width/backdrop.texture.height;
                backdrop.uvRect=screenAspect>artAspect
                    ? new Rect(0,(1-artAspect/screenAspect)*.5f,1,artAspect/screenAspect)
                    : new Rect((1-screenAspect/artAspect)*.5f,0,screenAspect/artAspect,1);
            }
        }
        private void Update()
        {
            if(WorkshopRestoreCommit.RecoveryBlocked){if(currentPage=="Cloud Restore")RefreshCloudRestore();return;}
            RefreshLayout(Screen.safeArea);
            RefreshAccount();
            RefreshCloudSave();
            RefreshBillingPages();
            var account=WorkshopAccountSession.Instance;
            if(account.Deletion?.BlocksGameplay==true && currentPage!="Account Deletion")ShowAccountDeletion();
            RefreshAccountDeletion();
            if(splash==null && !WorkshopAccountSession.HasDeletionLock && account.Flow.Account!=null && !account.Flow.IsBusy && !account.Restore.IsBusy && currentPage!="Cloud Restore" && account.Automatic!=null && !account.Automatic.IsBusy && WorkshopRestoreCommit.IsFresh() && account.Automatic.TakeContinueOffer())
            {ShowCloudRestore(true);}
            if(!Input.GetKeyDown(KeyCode.Escape)) return;
            if(account.Deletion?.BlocksGameplay==true || account.Deletion?.IsBusy==true)return;
            if(currentPage=="Account Deletion"){account.Deletion?.Cancel();ShowCloudSave();return;}
            if(WorkshopAccountSession.HasPendingRestoreRecovery)return;
            if(splash!=null) return;
            if(currentPage=="Cloud Restore"){WorkshopAccountSession.Instance.Restore.Cancel();ShowAccount();}
            else if(currentPage=="Icons" || currentPage=="Frames" || currentPage=="Account")ShowProfile();
            else if(currentPage=="Test Checkout")ShowBonusShop();
            else if(currentPage=="Guide" || currentPage=="Profile") ShowSettings();
            else if(currentPage!="Home") ShowHome();
        }
        private Button ButtonAt(string name,string caption,float y,UnityEngine.Events.UnityAction action,Color color)
        {
            var image=Box(name,page,new Vector2(0,y),new Vector2(760,106),color); image.raycastTarget=true;
            var button=image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(action);
            Label(name+" Label",image.transform,caption,Vector2.zero,new Vector2(720,96),31,Cream);
            return button;
        }
        private Image Box(string name,Transform parent,Vector2 position,Vector2 size,Color color)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Image)); obj.transform.SetParent(parent,false);
            var image=obj.GetComponent<Image>(); image.color=color; image.raycastTarget=false;
            image.sprite=rounded; if(rounded!=null) image.type=Image.Type.Sliced;
            PrototypeLevelBuilder.SetRect(image.rectTransform,Vector2.one*.5f,Vector2.one*.5f,position,size);
            return image;
        }
        private Text Label(string name,Transform parent,string value,Vector2 position,Vector2 size,int font,Color color)
        {
            var text=PrototypeLevelBuilder.CreateText(name,parent,value,font,TextAnchor.MiddleCenter,color);
            text.supportRichText=false; text.raycastTarget=false;
            PrototypeLevelBuilder.SetRect(text.rectTransform,Vector2.one*.5f,Vector2.one*.5f,position,size);
            return text;
        }
        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero;
        }
        private void MakeRounded()
        {
            roundedTexture=new Texture2D(64,64,TextureFormat.RGBA32,false);
            roundedTexture.wrapMode=TextureWrapMode.Clamp;
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            {
                var d=new Vector2(Mathf.Max(Mathf.Abs(x-31.5f)-16,0),Mathf.Max(Mathf.Abs(y-31.5f)-16,0));
                roundedTexture.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(15.5f-d.magnitude)));
            }
            roundedTexture.Apply();
            rounded=Sprite.Create(roundedTexture,new Rect(0,0,64,64),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(20,20,20,20));
        }
        private void OnDestroy() { if(rounded!=null)Destroy(rounded); if(roundedTexture!=null)Destroy(roundedTexture); }
    }
}



