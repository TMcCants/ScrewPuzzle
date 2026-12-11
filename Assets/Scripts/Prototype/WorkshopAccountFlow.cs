using System;
using System.Threading;
using System.Threading.Tasks;

namespace ScrewPuzzle
{
    public sealed class WorkshopAccountIdentity
    {
        public readonly string UserId,DisplayName;
        public WorkshopAccountIdentity(string userId,string displayName){UserId=userId;DisplayName=displayName;}
    }
    public interface IWorkshopGoogleIdentity
    {
        Task<string> GetIdTokenAsync(CancellationToken cancellation);
        Task ClearSessionAsync();
    }
    public interface IWorkshopAccountAuthentication
    {
        Task InitializeAsync();
        WorkshopAccountIdentity Current {get;}
        Task<WorkshopAccountIdentity> SignInAsync(string idToken);
        void SignOut();
    }
    // No gameplay writes or cloud reads belong in the sign-in flow.
    public sealed class WorkshopAccountFlow
    {
        private readonly IWorkshopGoogleIdentity google;
        private readonly IWorkshopAccountAuthentication authentication;
        private readonly Action protectLocalSave;
        public bool IsBusy {get;private set;}
        public bool IsReady {get;private set;}
        public WorkshopAccountIdentity Account {get;private set;}
        public string Message {get;private set;}="Your progress is saved on this device.";
        public WorkshopAccountFlow(IWorkshopGoogleIdentity google,IWorkshopAccountAuthentication authentication,Action protectLocalSave)
        {this.google=google;this.authentication=authentication;this.protectLocalSave=protectLocalSave;}
        public async Task InitializeAsync()
        {
            if(IsReady || IsBusy)return;
            IsBusy=true;
            try {await authentication.InitializeAsync();Account=authentication.Current;IsReady=true;Message=Account==null?"Your progress is saved on this device.":"Google account connected.";}
            catch {Message="Google sign-in is unavailable right now. You can keep playing.";}
            finally {IsBusy=false;}
        }
        public async Task ConnectAsync(CancellationToken cancellation=default(CancellationToken))
        {
            if(IsBusy || Account!=null)return;
            IsBusy=true;Message="Preparing Google sign-in…";
            try
            {
                // If the local disk cannot be protected, do not begin an account operation.
                protectLocalSave();
                if(!IsReady){await authentication.InitializeAsync();IsReady=true;}
                cancellation.ThrowIfCancellationRequested();
                string token=await google.GetIdTokenAsync(cancellation);
                cancellation.ThrowIfCancellationRequested();
                if(string.IsNullOrEmpty(token))throw new InvalidOperationException("No credential.");
                Message="Connecting your Google account…";
                Account=await authentication.SignInAsync(token);
                if(Account==null || string.IsNullOrEmpty(Account.UserId))throw new InvalidOperationException("No account.");
                Message="Google account connected. Your local progress is unchanged.";
            }
            catch(OperationCanceledException){Message="Sign-in cancelled. You can keep playing.";}
            catch {Account=IsReady?authentication.Current:null;Message="Could not connect Google. Your local progress is unchanged. Please try again.";}
            finally {IsBusy=false;}
        }
        public async Task DisconnectAsync()
        {
            if(IsBusy || !IsReady)return;
            IsBusy=true;
            try {authentication.SignOut();Account=null;await google.ClearSessionAsync();Message="Signed out. Your progress remains on this device.";}
            catch {Account=authentication.Current;Message=Account==null?"Signed out. Your progress remains on this device.":"Could not sign out. Please try again.";}
            finally {IsBusy=false;}
        }
    }
}
