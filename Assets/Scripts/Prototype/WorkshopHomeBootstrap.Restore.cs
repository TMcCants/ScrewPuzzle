using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public sealed partial class WorkshopHomeBootstrap
    {
        private Text restoreStatus;
        private Button restoreCheck,restoreConfirm,restoreCancel,restoreBack,restoreRestart;
        public void ShowCloudRestore(bool continueSavedGame=false)
        {
            if(WorkshopBilling.PurchaseInProgress)return;
            var session=WorkshopAccountSession.Instance;
            if(WorkshopAccountSession.HasDeletionLock || session.Flow.IsBusy || session.Cloud.IsBusy || session.Restore.NeedsRecovery || session.Automatic!=null && session.Automatic.IsBusy)return;
            BeginPage("Cloud Restore",continueSavedGame?"CONTINUE YOUR SAVED GAME":"RESTORE YOUR PROGRESS","Review your last cloud save before continuing.");
            restoreStatus=Label("Restore Review",page,"",new Vector2(0,75),new Vector2(790,350),28,Ink);
            restoreStatus.supportRichText=false;
            restoreCheck=ButtonAt("Check Cloud Backup","CHECK BACKUP",-180,()=>{_ = WorkshopAccountSession.Instance.Restore.CheckAsync();},Teal);
            restoreConfirm=ButtonAt("Confirm Cloud Restore","CONTINUE SAVED GAME",-180,()=>{
                var restore=WorkshopAccountSession.Instance.Restore;restore.Confirm();
                if(restore.Restored){profileDraft=null;SceneManager.LoadScene(ThreeDBoardNavigation.Home);}
            },Teal);
            restoreCancel=ButtonAt("Cancel Cloud Restore","KEEP THIS DEVICE",-320,()=>{WorkshopAccountSession.Instance.Restore.Cancel();ShowAccount();},new Color(.42f,.36f,.29f));
            restoreBack=ButtonAt("Restore Back","BACK TO ACCOUNT",-460,()=>{WorkshopAccountSession.Instance.Restore.Cancel();ShowAccount();},new Color(.42f,.36f,.29f));
            restoreRestart=ButtonAt("Restore Restart","RESTART TO FINISH RESTORE",-180,()=>SceneManager.LoadScene(ThreeDBoardNavigation.Home),Teal);
            RefreshCloudRestore();
            if(continueSavedGame)_ = session.Restore.CheckAsync();
        }
        private void RefreshCloudRestore()
        {
            if(restoreStatus==null)return;
            var session=WorkshopAccountSession.Instance;var restore=session.Restore;
            restoreStatus.text=restore.StatusFor(session.Flow.Account?.UserId);
            restoreCheck.gameObject.SetActive(!restore.CanConfirm && !restore.NeedsRecovery);
            restoreConfirm.gameObject.SetActive(restore.CanConfirm);
            restoreCancel.gameObject.SetActive(restore.CanConfirm);
            restoreRestart.gameObject.SetActive(restore.NeedsRecovery);
            restoreCheck.interactable=session.Supported && session.Flow.Account!=null && !restore.IsBusy && !session.Flow.IsBusy && !session.Cloud.IsBusy;
            restoreConfirm.interactable=session.Supported && !session.Flow.IsBusy && !session.Cloud.IsBusy;
            restoreBack.interactable=!restore.NeedsRecovery;
        }
        private void ShowRestoreRecoveryBlock()
        {
            currentPage="Restore Recovery";
            var canvas=new GameObject("Restore Recovery UI",typeof(Canvas),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scale=canvas.gameObject.AddComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(540,960);scale.matchWidthOrHeight=.5f;
            if(FindFirstObjectByType<EventSystem>()==null)new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            var background=new GameObject("Recovery Background",typeof(RectTransform),typeof(Image));background.transform.SetParent(canvas.transform,false);
            Stretch(background.GetComponent<RectTransform>());background.GetComponent<Image>().color=Cream;
            var text=new GameObject("Recovery Message",typeof(RectTransform),typeof(Text));text.transform.SetParent(canvas.transform,false);
            var label=text.GetComponent<Text>();label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.fontSize=24;label.color=Ink;label.alignment=TextAnchor.MiddleCenter;
            label.text="Your restore needs to finish before playing.\n\nYour safety copy is protected. Tap RETRY to finish. If this continues, keep this installation and contact support.";
            text.GetComponent<RectTransform>().sizeDelta=new Vector2(460,390);text.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,80);
            var retry=new GameObject("Retry Restore Recovery",typeof(RectTransform),typeof(Image),typeof(Button));retry.transform.SetParent(canvas.transform,false);
            retry.GetComponent<RectTransform>().sizeDelta=new Vector2(420,80);retry.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,-190);retry.GetComponent<Image>().color=Teal;
            var caption=Instantiate(text,retry.transform);caption.name="Retry Label";caption.GetComponent<RectTransform>().anchoredPosition=Vector2.zero;caption.GetComponent<RectTransform>().sizeDelta=new Vector2(400,70);caption.GetComponent<Text>().text="RETRY";caption.GetComponent<Text>().color=Cream;
            retry.GetComponent<Button>().onClick.AddListener(()=>SceneManager.LoadScene(ThreeDBoardNavigation.Home));
        }
    }
}
