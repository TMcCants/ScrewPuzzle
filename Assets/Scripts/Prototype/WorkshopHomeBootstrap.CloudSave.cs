using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public sealed partial class WorkshopHomeBootstrap
    {
        private Text cloudSaveStatus;
        private Button cloudSaveNow;
        public void ShowDeviceSaveInfo()
        {
            BeginPage("Device Save","YOUR SAVED GAME","Keep exploring at your own pace.");
            Label("Device Save Notice",page,"Your progress saves automatically on this device.\n\nThis iPhone beta does not include sign-in, cloud saves or purchases.\n\nProgress does not transfer between devices.\nDeleting the app can remove your saved game.",new Vector2(0,30),new Vector2(790,400),29,Ink);
            ButtonAt("Device Save Back","BACK TO SETTINGS",-420,ShowSettings,Teal);
        }
        public void ShowCloudSave()
        {
            if(WorkshopPlatformFeatures.LocalOnlyBeta){ShowDeviceSaveInfo();return;}
            BeginPage("Cloud Save","CLOUD SAVE","Sign in to keep your saved game with your account.");
            cloudSaveStatus=Label("Cloud Save Status",page,"",new Vector2(0,110),new Vector2(790,260),29,Ink);cloudSaveStatus.supportRichText=false;
            cloudSaveNow=ButtonAt("Cloud Save Now","SAVE NOW",-130,()=>WorkshopAccountSession.Instance.RequestAutomaticSave(true),Teal);
            ButtonAt("Cloud Save Account","GOOGLE ACCOUNT",-260,ShowAccount,Teal);
            var recovery=ButtonAt("Cloud Save Recovery","RESTORE PURCHASES & SAVED GAME",-390,ShowRecoveryHub,new Color(.42f,.36f,.29f));
            recovery.GetComponentInChildren<Text>().fontSize=26;
            var delete=ButtonAt("Open Account Deletion","REQUEST ACCOUNT DELETION",-485,ShowAccountDeletion,new Color(.59f,.17f,.13f));delete.GetComponent<RectTransform>().sizeDelta=new Vector2(760,70);delete.GetComponentInChildren<Text>().fontSize=26;
            var back=ButtonAt("Cloud Save Back","BACK TO SETTINGS",-585,ShowSettings,new Color(.42f,.36f,.29f));back.GetComponent<RectTransform>().sizeDelta=new Vector2(760,70);
            RefreshCloudSave();
        }
        private void RefreshCloudSave()
        {
            if(currentPage!="Cloud Save" || cloudSaveStatus==null)return;
            var session=WorkshopAccountSession.Instance;
            cloudSaveStatus.text=session.Automatic==null?"Sign in on the Android test build to enable cloud saving.":session.Automatic.StatusFor(session.Flow.Account?.UserId);
            cloudSaveNow.interactable=session.Supported && !WorkshopAccountSession.HasDeletionLock && session.Flow.Account!=null && !session.Flow.IsBusy && !session.Cloud.IsBusy && !session.Restore.IsBusy && !session.Restore.NeedsRecovery && session.Automatic!=null && !session.Automatic.IsBusy;
        }
        private void OpenRecovery()
        {
            if(WorkshopAccountSession.Instance.Automatic==null)ShowCloudRestore();else ShowRecoveryHub();
        }
        public void ShowRecoveryHub()
        {
            if(WorkshopPlatformFeatures.LocalOnlyBeta){ShowDeviceSaveInfo();return;}
            BeginPage("Recovery Hub","RESTORE & CONTINUE","Purchases and saved games are recovered separately.");
            Label("Saved Game Recovery Help",page,"Continue your saved game from its last cloud save.\nYour existing device progress stays protected.",new Vector2(0,125),new Vector2(790,190),29,Ink);
            ButtonAt("Recovery Continue Game","CONTINUE SAVED GAME",-80,()=>ShowCloudRestore(true),Teal);
            Label("Purchase Recovery Status",page,"Restore Remove Ads using the same Google Play account.\nConsumable tools continue with your saved game.",new Vector2(0,-250),new Vector2(790,150),27,Ink);
            ButtonAt("Recovery Restore Purchases","RESTORE PURCHASES",-390,()=>{WorkshopBilling.Instance.RestorePurchases();ShowRemoveAds();},Teal);
            ButtonAt("Recovery Back","BACK TO CLOUD SAVE",-510,ShowCloudSave,new Color(.42f,.36f,.29f));
        }
    }
}
