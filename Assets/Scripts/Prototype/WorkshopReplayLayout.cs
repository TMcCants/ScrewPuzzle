using UnityEngine;

namespace ScrewPuzzle
{
    // Relabel both screws and trays together: the original solution remains valid.
    // Keep these mappings stable because unfinished games persist the variant.
    public static class WorkshopReplayLayout
    {
        private static readonly int[,] Colors = { {0,1,2}, {0,2,1}, {1,0,2}, {1,2,0}, {2,0,1}, {2,1,0} };
        // Keep saved three-color variant meanings; green and purple stay stable.
        public static ScrewColorId Map(ScrewColorId color, int variant) => (int)color>=3 ? color : (ScrewColorId)Colors[Mathf.Clamp(variant,0,5),(int)color];
        public static int Select(string board)
        {
            if(WorkshopLevels.Identity(board)==WorkshopCarReplay.LevelId)return WorkshopCarReplay.Select();
            if(WorkshopLevels.Identity(board)==WorkshopWhac150Layout.LevelId)return WorkshopWhac150Layout.Select();
            if(WorkshopLevels.Identity(board)==WorkshopRobot60Layout.LevelId)return WorkshopRobot84Layout.Select();
            var run=WorkshopRunSave.Read(board);
            if(run!=null) return Mathf.Clamp(run.layoutSeed,0,5);
            if(!ThreeDBoardProgress.IsCompleted(board)) return 0;
            string key="ScrewPuzzle.ReplayVariant.v1."+WorkshopLevels.Identity(board);
            int previous=PlayerPrefs.GetInt(key,0);
            int next=(previous+Random.Range(1,6))%6;
            PlayerPrefs.SetInt(key,next);
            PlayerPrefs.Save();
            return next;
        }
    }
}
