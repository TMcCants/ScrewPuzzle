using System;

namespace ScrewPuzzle
{
    /// <summary>Reward receipt and presentation dismissal are separate SDK events.</summary>
    public sealed class WorkshopRewardedAdSession
    {
        private Action<WorkshopAdResult> callback;
        public bool Earned {get;private set;}
        public bool Closed {get;private set;}
        public WorkshopRewardedAdSession(Action<WorkshopAdResult> result){callback=result;}
        public void Reward()
        {
            if(Closed || Earned)return;
            Earned=true;Report(WorkshopAdResult.Completed);
        }
        public void Close(bool failed=false)
        {
            if(Closed)return;Closed=true;
            if(!Earned)Report(failed?WorkshopAdResult.Failed:WorkshopAdResult.Cancelled);
        }
        private void Report(WorkshopAdResult result)
        {var notify=callback;callback=null;notify?.Invoke(result);}
    }
}
