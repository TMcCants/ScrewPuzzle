using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public sealed partial class WorkshopHomeBootstrap
    {
        private Text deletionStatus;
        private InputField deletionConfirmation;
        private Button deletionConfirm,deletionRetry,deletionCancel,deletionDone,deletionSignIn;
        public void ShowAccountDeletion()
        {
            if(WorkshopBilling.PurchaseInProgress)return;
            var session=WorkshopAccountSession.Instance;
            if(session.Deletion==null)return;
            if(!session.Deletion.BlocksGameplay && !session.Deletion.Reviewing && (!session.Deletion.Submitted || session.Flow.Account!=null))session.Deletion.Review();
            BeginPage("Account Deletion","ACCOUNT DELETION","A request for your game account—not your Google account.");
            deletionStatus=Label("Deletion Request Explanation",page,"",new Vector2(0,95),new Vector2(790,380),28,Ink);deletionStatus.supportRichText=false;
            var field=Box("Deletion Confirmation",page,new Vector2(0,-170),new Vector2(760,75),Color.white);field.raycastTarget=true;
            deletionConfirmation=field.gameObject.AddComponent<InputField>();
            var text=Label("Deletion Confirmation Text",field.transform,"",Vector2.zero,new Vector2(710,70),30,Ink);text.alignment=TextAnchor.MiddleCenter;
            deletionConfirmation.textComponent=text;deletionConfirmation.characterLimit=6;
            var placeholder=Label("Deletion Confirmation Placeholder",field.transform,"Type DELETE",Vector2.zero,new Vector2(710,70),28,new Color(.5f,.45f,.4f));deletionConfirmation.placeholder=placeholder;
            deletionConfirm=ButtonAt("Confirm Account Deletion Request","REQUEST DELETION",-275,()=>{_ = session.Deletion.ConfirmAsync(deletionConfirmation.text);},new Color(.59f,.17f,.13f));
            deletionRetry=ButtonAt("Retry Account Deletion Request","RETRY REQUEST",-275,()=>{_ = session.Deletion.RetryAsync();},Teal);
            deletionSignIn=ButtonAt("Deletion Sign In","CONFIRM GOOGLE ACCOUNT",-275,()=>{_ = session.Flow.ConnectAsync();},Teal);
            deletionCancel=ButtonAt("Cancel Account Deletion","KEEP MY ACCOUNT",-405,()=>{session.Deletion.Cancel();ShowCloudSave();},Teal);
            deletionDone=ButtonAt("Account Deletion Done","RETURN TO START",-275,()=>{profileDraft=null;SceneManager.LoadScene(ThreeDBoardNavigation.Home);},Teal);
            var support=ButtonAt("Account Deletion Support","EMAIL SUPPORT",-535,()=>Application.OpenURL("mailto:info@lunyxinteractivestudios.com?subject=Unscrew%20Wonders%20account%20deletion"),new Color(.42f,.36f,.29f));
            foreach(var button in new[]{deletionConfirm,deletionRetry,deletionSignIn,deletionCancel,deletionDone,support}){button.GetComponent<RectTransform>().sizeDelta=new Vector2(760,80);button.GetComponentInChildren<Text>().rectTransform.sizeDelta=new Vector2(720,76);}
            RefreshAccountDeletion();
        }
        private void RefreshAccountDeletion()
        {
            if(currentPage!="Account Deletion" || deletionStatus==null)return;
            var session=WorkshopAccountSession.Instance;var deletion=session.Deletion;if(deletion==null)return;
            deletionStatus.text=deletion.Message;
            deletionConfirmation.gameObject.SetActive(deletion.Reviewing && !deletion.BlocksGameplay);
            deletionConfirm.gameObject.SetActive(deletion.Reviewing && !deletion.BlocksGameplay);
            deletionConfirm.interactable=session.Supported && deletion.CanConfirm && deletionConfirmation.text=="DELETE";
            deletionConfirmation.interactable=!deletion.IsBusy;
            bool needsSignIn=deletion.NeedsIdentity && session.Flow.Account==null;
            deletionRetry.gameObject.SetActive(deletion.BlocksGameplay && !needsSignIn);
            deletionRetry.interactable=session.Supported && !deletion.IsBusy && !session.Flow.IsBusy && !session.Cloud.IsBusy && !session.Restore.IsBusy && (session.Automatic==null || !session.Automatic.IsBusy);
            deletionSignIn.gameObject.SetActive(needsSignIn && !deletion.Submitted);
            deletionSignIn.interactable=session.Supported && !session.Flow.IsBusy && !deletion.IsBusy;
            deletionCancel.gameObject.SetActive(deletion.CanCancel && !deletion.Submitted);
            deletionCancel.interactable=deletion.CanCancel;
            deletionDone.gameObject.SetActive(deletion.Submitted);
        }
    }
}
