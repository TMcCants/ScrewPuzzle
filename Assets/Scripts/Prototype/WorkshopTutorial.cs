using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    /// <summary>First Radio coaching driven by real rotation, screw removal and tray matching.</summary>
    public sealed class WorkshopTutorial : MonoBehaviour
    {
        public const string PreferenceKey="ScrewPuzzle.Workshop3D.Tutorial.v1";
        public static bool HasFinished=>PlayerPrefs.GetInt(PreferenceKey,0)==1;
        private static bool replayRequested;
        public int Step {get;private set;}
        public bool IsActive {get;private set;}
        public Radio3DScrew Target {get;private set;}
        private Radio3DPuzzle puzzle;
        private Radio3DInteraction interaction;
        private Radio3DScrew[] screws;
        private RectTransform layout;
        private GameObject card;
        private Text heading,body;
        private Button play;
        private Image ring;
        private Texture2D ringTexture;
        private Sprite ringSprite;
        private int removedAtStart,clearedAtStart;
        private float rotation,nextTargetCheck;

        public static void ReplayFromSettings()
        {
            replayRequested=true;
            // Open the Radio's saved attempt; never reset progression, inventory or that attempt.
            if(!ThreeDBoardNavigation.OpenLevel("toy-shop-001"))replayRequested=false;
        }
        public void Configure(RectTransform parent,Text unused,Radio3DPuzzle board,Radio3DInteraction input,Radio3DScrew[] targets,bool firstBoard)
        {
            if(!firstBoard)return;
            layout=parent;puzzle=board;interaction=input;screws=targets;
            card=Box("Guided Tutorial",layout,new Vector2(0,365),new Vector2(960,220),new Color(1f,.82f,.36f)).gameObject;
            var shadow=card.AddComponent<Shadow>();shadow.effectColor=new Color(0,0,0,.65f);shadow.effectDistance=new Vector2(0,-10);
            Box("Tutorial Dark Backing",card.transform,Vector2.zero,new Vector2(952,212),new Color(.045f,.14f,.15f));
            heading=TextAt("Tutorial Heading",card.transform,"",new Vector2(-65,66),new Vector2(760,48),32);
            heading.color=new Color(1f,.86f,.47f);
            body=TextAt("Tutorial Instructions",card.transform,"",new Vector2(0,-3),new Vector2(890,90),30);
            var skip=Box("Skip Tutorial",card.transform,new Vector2(390,70),new Vector2(130,62),new Color(.18f,.40f,.38f));
            skip.gameObject.AddComponent<Button>().onClick.AddListener(Finish);
            TextAt("Skip Label",skip.transform,"SKIP",Vector2.zero,new Vector2(125,55),24).color=Color.white;
            var go=Box("Tutorial Play",card.transform,new Vector2(0,-72),new Vector2(340,58),new Color(1f,.82f,.36f));
            play=go.gameObject.AddComponent<Button>();play.onClick.AddListener(Finish);
            TextAt("Play Label",go.transform,"LET'S PLAY",Vector2.zero,new Vector2(330,54),26).color=new Color(.06f,.15f,.16f);
            ringTexture=new Texture2D(64,64,TextureFormat.RGBA32,false);
            for(int y=0;y<64;y++)for(int x=0;x<64;x++){
                float distance=Vector2.Distance(new Vector2(x,y),Vector2.one*31.5f);
                ringTexture.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(3-Mathf.Abs(distance-26))));
            }
            ringTexture.Apply();ringSprite=Sprite.Create(ringTexture,new Rect(0,0,64,64),Vector2.one*.5f);
            ring=Box("Tutorial Screw Highlight",layout,Vector2.zero,new Vector2(100,100),new Color(1,.87f,.30f));ring.sprite=ringSprite;
            interaction.Rotated+=OnRotated;puzzle.Restarted+=RestartLesson;puzzle.AttemptRestored+=RestartLesson;puzzle.Completed+=Finish;
            IsActive=replayRequested || !HasFinished;replayRequested=false;RestartLesson();Refresh();
        }
        private static Image Box(string name,Transform parent,Vector2 position,Vector2 size,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);
            var image=go.GetComponent<Image>();image.color=color;image.raycastTarget=false;
            PrototypeLevelBuilder.SetRect(image.rectTransform,Vector2.one*.5f,Vector2.one*.5f,position,size);
            // Only action buttons consume taps; the panel leaves rotation available.
            if(name=="Skip Tutorial" || name=="Tutorial Play")image.raycastTarget=true;
            return image;
        }
        private static Text TextAt(string name,Transform parent,string value,Vector2 position,Vector2 size,int font)
        {
            var text=PrototypeLevelBuilder.CreateText(name,parent,value,font,TextAnchor.MiddleCenter,new Color(1f,.97f,.88f));text.raycastTarget=false;
            PrototypeLevelBuilder.SetRect(text.rectTransform,Vector2.one*.5f,Vector2.one*.5f,position,size);return text;
        }
        private void OnRotated(float degrees)
        {
            if(!IsActive || Step!=0)return;
            rotation+=Mathf.Abs(degrees);if(rotation>=20){Step=1;Refresh();}
        }
        private void Update()
        {
            if(!IsActive || puzzle==null || puzzle.IsBusy)return;
            if(Step==1 && puzzle.RemovedCount>removedAtStart){Step=2;Refresh();}
            if(Step==2 && puzzle.ClearedCount>=clearedAtStart+3){Step=3;Refresh();}
        }
        private void LateUpdate()
        {
            if(ring==null)return;
            bool visible=IsActive && (Step==1 || Step==2) && puzzle.CanInteract;
            if(visible && Time.unscaledTime>=nextTargetCheck){
                nextTargetCheck=Time.unscaledTime+.2f;Target=null;
                foreach(var screw in screws){
                    if(screw==null || screw.IsRemoved || !screw.IsAccessible || !puzzle.HasMatchingTray(screw.ColorId))continue;
                    var point=interaction.View.WorldToScreenPoint(screw.transform.position);
                    if(point.z>0 && interaction.PickScrew(point)==screw){Target=screw;break;}
                }
            }
            visible=visible && Target!=null && !Target.IsRemoved;
            if(visible)visible=interaction.PickScrew(interaction.View.WorldToScreenPoint(Target.transform.position))==Target;
            ring.gameObject.SetActive(visible);if(!visible)return;
            var canvas=layout.GetComponentInParent<Canvas>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(layout,interaction.View.WorldToScreenPoint(Target.transform.position),canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,out var local);
            ring.rectTransform.anchoredPosition=local;ring.rectTransform.localScale=Vector3.one*(1+.08f*Mathf.Sin(Time.unscaledTime*6));
        }
        private void RestartLesson()
        {
            if(!IsActive)return;
            rotation=0;Step=0;removedAtStart=puzzle.RemovedCount;clearedAtStart=puzzle.ClearedCount;Target=null;Refresh();
        }
        private void Finish()
        {
            if(!IsActive)return;
            PlayerPrefs.SetInt(PreferenceKey,1);PlayerPrefs.Save();IsActive=false;Target=null;Refresh();
        }
        private void Refresh()
        {
            if(card==null)return;card.SetActive(IsActive);ring.gameObject.SetActive(false);play.gameObject.SetActive(IsActive && Step==3);
            if(!IsActive)return;
            heading.text=Step==0?"1 / 4  •  TURN THE RADIO":Step==1?"2 / 4  •  TAP A BRIGHT SCREW":Step==2?"3 / 4  •  MATCH THREE":"4 / 4  •  YOU'RE READY!";
            body.text=Step==0?"Drag left or right to turn the radio.\nYou can also drag up and down to look underneath.":Step==1?"Tap a highlighted screw that matches an open tray.\nTurn the radio if you need to find one.":Step==2?"Collect three screws of the same color to clear a tray.\nOther colors wait in the holding rack.":"Clear every screw to take the radio apart.\nRemoving panels reveals screws hidden inside.";
            body.rectTransform.anchoredPosition=new Vector2(0,Step==3?8:-3);body.rectTransform.sizeDelta=new Vector2(890,Step==3?70:90);
        }
        private void OnDestroy()
        {
            if(interaction!=null)interaction.Rotated-=OnRotated;
            if(puzzle!=null){puzzle.Restarted-=RestartLesson;puzzle.AttemptRestored-=RestartLesson;puzzle.Completed-=Finish;}
            if(card!=null)Destroy(card);if(ring!=null)Destroy(ring.gameObject);if(ringSprite!=null)Destroy(ringSprite);if(ringTexture!=null)Destroy(ringTexture);
        }
    }
}
