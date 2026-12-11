using System;

namespace ScrewPuzzle
{
    public enum WorkshopAdResult { Completed,Cancelled,Failed,Unavailable }
    public interface IWorkshopRewardedAdProvider
    {
        bool IsAvailable {get;}
        void Show(string placement,string requestId,Action<WorkshopAdResult> completed);
    }
    /// <summary>Provider callbacks must run on the Unity main thread and represent earned reward, not simply closing an ad.</summary>
    public static class WorkshopRewardedAds
    {
        public static IWorkshopRewardedAdProvider Provider {get;set;}
        public static bool IsAvailable=>Provider!=null && Provider.IsAvailable;
        public static void Show(string placement,string requestId,Action<WorkshopAdResult> result)
        {
            if(!IsAvailable){result(WorkshopAdResult.Unavailable);return;}
            bool finished=false;
            Action<WorkshopAdResult> once=value=>{if(finished)return;finished=true;result(value);};
            try{Provider.Show(placement,requestId,once);}catch(Exception){if(finished)throw;once(WorkshopAdResult.Failed);}
        }
    }
}

