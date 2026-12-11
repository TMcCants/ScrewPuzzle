using UnityEngine;
namespace ScrewPuzzle
{
    public static class WorkshopExperiments
    {
        public const string Scene="Assets/Scenes/VintageArcade_ChallengeLab3D.unity";
        public static readonly WorkshopLevel Challenge=new WorkshopLevel("prototype-five-colors-001",0,"challenge-lab",Scene,"Challenge Lab","Challenge Lab","Art/Workshop/Shelf-ChallengeLab",new Color(.48f,.22f,.70f),26,WorkshopCollections.VintageArcade);
        public static bool IsExperiment(string id)=>id==Challenge.Id || id==Challenge.BoardId;
    }
}
