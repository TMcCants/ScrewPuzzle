using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public sealed partial class WorkshopHomeBootstrap
    {
        private Text accountStatus,cloudBackupStatus;
        private Button accountConnect,accountDisconnect,cloudBackupButton,accountBack,cloudRestoreButton;
        public void ShowAccount()
        {
            if(WorkshopPlatformFeatures.LocalOnlyBeta){ShowDeviceSaveInfo();return;}
            BeginPage("Account","GOOGLE ACCOUNT","Optional sign-in • Keep playing as a guest");
            accountStatus=Label("Account Status",page,"",new Vector2(0,135),new Vector2(780,210),30,Ink);
            accountStatus.supportRichText=false;
            cloudBackupStatus=Label("Account Backup Notice",page,"",new Vector2(0,-60),new Vector2(780,180),27,Ink);
            cloudBackupStatus.supportRichText=false;
            accountConnect=ButtonAt("Connect Google","Continue with Google",-280,()=>{_ = WorkshopAccountSession.Instance.Flow.ConnectAsync();},Teal);
            accountDisconnect=ButtonAt("Disconnect Google","SIGN OUT",-280,()=>{_ = WorkshopAccountSession.Instance.Flow.DisconnectAsync();},Teal);
            cloudBackupButton=ButtonAt("Create Initial Cloud Backup","SAVE NOW",-240,()=>{var session=WorkshopAccountSession.Instance;if(!session.Flow.IsBusy){if(session.Automatic!=null)session.RequestAutomaticSave(true);else _ = session.Cloud.CreateAsync();}},Teal);
            cloudBackupButton.GetComponent<RectTransform>().sizeDelta=new Vector2(760,80);
            cloudBackupButton.GetComponentInChildren<Text>().rectTransform.sizeDelta=new Vector2(720,76);
            cloudRestoreButton=ButtonAt("Open Cloud Restore","RESTORE PURCHASES & SAVED GAME",-340,OpenRecovery,Teal);
            cloudRestoreButton.GetComponentInChildren<Text>().fontSize=26;
            cloudRestoreButton.GetComponent<RectTransform>().sizeDelta=new Vector2(760,80);
            cloudRestoreButton.GetComponentInChildren<Text>().rectTransform.sizeDelta=new Vector2(720,76);
            accountBack=ButtonAt("Account Back","BACK TO PROFILE",-460,ShowProfile,new Color(.42f,.36f,.29f));
            var session=WorkshopAccountSession.Instance;
            if(session.Supported)_ = session.Flow.InitializeAsync();
            RefreshAccount();
        }
        private void RefreshAccount()
        {
            if(currentPage=="Cloud Restore"){RefreshCloudRestore();return;}
            if(currentPage!="Account" || accountStatus==null)return;
            var session=WorkshopAccountSession.Instance;var flow=session.Flow;
            string name=flow.Account?.DisplayName;
            if(name!=null){name=name.Replace("\n"," ").Replace("\r"," ");if(name.Length>60)name=name.Substring(0,60);}
            accountStatus.text=session.Supported?flow.Message+(flow.Account!=null && !string.IsNullOrEmpty(name)?"\n"+name:""):"Google sign-in is available in the Android test build.\nYou can keep playing here as a guest.";
            accountConnect.gameObject.SetActive(flow.Account==null);
            accountDisconnect.gameObject.SetActive(flow.Account!=null);
            cloudBackupButton.gameObject.SetActive(flow.Account!=null);
            cloudRestoreButton.gameObject.SetActive(flow.Account!=null);
            cloudBackupStatus.text=flow.Account==null?"Connect Google for automatic cloud saving.\nYour progress remains saved on this device.":session.Automatic!=null?session.Automatic.StatusFor(flow.Account.UserId):session.Cloud.StatusFor(flow.Account.UserId);
            accountDisconnect.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,-440);
            accountDisconnect.GetComponent<RectTransform>().sizeDelta=new Vector2(760,80);
            accountDisconnect.GetComponentInChildren<Text>().rectTransform.sizeDelta=new Vector2(720,76);
            accountBack.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,flow.Account==null?-460:-540);
            accountBack.GetComponent<RectTransform>().sizeDelta=new Vector2(760,80);
            accountBack.GetComponentInChildren<Text>().rectTransform.sizeDelta=new Vector2(720,76);
            bool ready=session.Supported && !WorkshopAccountSession.HasDeletionLock && !flow.IsBusy && !session.Cloud.IsBusy && !session.Restore.IsBusy && !session.Restore.NeedsRecovery && (session.Automatic==null || !session.Automatic.IsBusy);
            accountConnect.interactable=ready && !WorkshopBilling.PurchaseInProgress;
            accountDisconnect.interactable=ready && !WorkshopBilling.PurchaseInProgress;
            cloudBackupButton.interactable=ready;
            cloudRestoreButton.interactable=ready;
            accountBack.interactable=!session.Restore.NeedsRecovery;
        }
    }
}
