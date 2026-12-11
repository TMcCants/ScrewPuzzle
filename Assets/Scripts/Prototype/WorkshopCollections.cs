using System.Collections.Generic;

namespace ScrewPuzzle
{
    public static class WorkshopCollections
    {
        public const string SeasideWorkshop="seaside-workshop";
        public const string ToyShop="toy-shop",RetroDiner="retro-diner",VintageArcade="vintage-arcade",MusicRoom="music-room";
        public static IEnumerable<WorkshopLevel> Levels(string id)
        {foreach(var level in WorkshopLevels.All)if(level.CollectionId==id)yield return level;}
        public static string Name(string id)=>id==SeasideWorkshop?"Seaside Workshop":id==MusicRoom?"Music Room":id==VintageArcade?"Vintage Arcade":id==RetroDiner?"Retro Diner":"Toy Shop";
        public static string Background(string id)=>id==SeasideWorkshop?"Art/Workshop/Seaside-Workshop-Background":id==MusicRoom?"Art/Workshop/Music-Shop-Background":id==VintageArcade?"Art/Workshop/Vintage-Arcade-Background":id==RetroDiner?"Art/Workshop/Retro-Diner-Background":"Art/Workshop/Toy-Shop-Background";
        public static string Status(string id)
        {
            int total=0,completed=0;
            foreach(var level in Levels(id)){total++;if(WorkshopLevelProgress.IsCompleted(level.Id))completed++;}
            return completed+" OF "+total+(total==1?" LEVEL COMPLETE":" LEVELS COMPLETE");
        }
        public static bool IsUnlocked(string id)
        {foreach(var level in Levels(id))if(WorkshopLevelProgress.IsUnlocked(level.Id))return true;return false;}
        public static string ForScene(string scene)
        {
            if(scene==ThreeDBoardNavigation.SeasideSelector)return SeasideWorkshop;
            if(scene==ThreeDBoardNavigation.MusicSelector)return MusicRoom;
            if(scene==ThreeDBoardNavigation.DinerSelector)return RetroDiner;
            if(scene==ThreeDBoardNavigation.ArcadeSelector || scene==WorkshopExperiments.Scene)return VintageArcade;
            foreach(var level in WorkshopLevels.All)if(level.Scene==scene)return level.CollectionId;
            return ToyShop;
        }
        public static string Selector(string id)=>id==SeasideWorkshop?ThreeDBoardNavigation.SeasideSelector:id==MusicRoom?ThreeDBoardNavigation.MusicSelector:id==VintageArcade?ThreeDBoardNavigation.ArcadeSelector:id==RetroDiner?ThreeDBoardNavigation.DinerSelector:ThreeDBoardNavigation.Selector;
        public static bool IsDinerScene(string scene)=>ForScene(scene)==RetroDiner;
        public static bool IsArcadeScene(string scene)=>ForScene(scene)==VintageArcade;
    }
}
