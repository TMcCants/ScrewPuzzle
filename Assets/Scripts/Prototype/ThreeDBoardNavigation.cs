using UnityEngine.SceneManagement;

namespace ScrewPuzzle
{
    public static class ThreeDBoardNavigation
    {
        public const string Home = "Assets/Scenes/Workshop_Home.unity";
        public static void OpenHome() { WorkshopHomeBootstrap.CategoriesOnArrival=false; Open(Home); }
        public static void OpenCategories() { WorkshopHomeBootstrap.CategoriesOnArrival=true; Open(Home); }
        public const string Selector = "Assets/Scenes/Experiment_3DBoardSelect.unity";
        public const string DinerSelector = "Assets/Scenes/RetroDiner_BoardSelect.unity";
        public const string Toaster = "Assets/Scenes/RetroDiner_Toaster3D.unity";
        public const string MilkshakeMixer = "Assets/Scenes/RetroDiner_MilkshakeMixer3D.unity";
        public const string CoffeeMachine = "Assets/Scenes/RetroDiner_CoffeeMachine3D.unity";
        public const string CashRegister = "Assets/Scenes/RetroDiner_CashRegister3D.unity";
        public const string Jukebox = "Assets/Scenes/RetroDiner_Jukebox3D.unity";
        public const string TicketRedemption = "Assets/Scenes/VintageArcade_TicketRedemption3D.unity";
        public const string PrizeWheel = "Assets/Scenes/VintageArcade_PrizeWheel3D.unity";
        public const string Foosball = "Assets/Scenes/VintageArcade_Foosball3D.unity";
        public const string MotorcycleRacing = "Assets/Scenes/VintageArcade_MotorcycleRacing3D.unity";
        public const string DanceArcade = "Assets/Scenes/VintageArcade_DanceArcade3D.unity";
        public const string WhacAMole = "Assets/Scenes/VintageArcade_WhacAMole3D.unity";
        public const string DinerBooth = "Assets/Scenes/RetroDiner_DinerBooth3D.unity";
        public const string IceCreamCart = "Assets/Scenes/RetroDiner_IceCreamCart3D.unity";
        public const string PieDisplayCase = "Assets/Scenes/RetroDiner_PieDisplayCase3D.unity";
        public const string TabletopFan = "Assets/Scenes/RetroDiner_TabletopFan3D.unity";
        public const string CountertopScale = "Assets/Scenes/RetroDiner_CountertopScale3D.unity";
        public const string WaffleIron = "Assets/Scenes/RetroDiner_WaffleIron3D.unity";
        public const string SodaFountain = "Assets/Scenes/RetroDiner_SodaFountain3D.unity";
        public const string SeasideSelector = "Assets/Scenes/SeasideWorkshop_BoardSelect.unity";
        public const string TreasureChest = "Assets/Scenes/SeasideWorkshop_TreasureChest3D.unity";
        public const string Tugboat = "Assets/Scenes/SeasideWorkshop_Tugboat3D.unity";
        public const string DivingHelmet = "Assets/Scenes/SeasideWorkshop_DivingHelmet3D.unity";
        public const string Submarine = "Assets/Scenes/SeasideWorkshop_Submarine3D.unity";
        public const string Lighthouse = "Assets/Scenes/SeasideWorkshop_Lighthouse3D.unity";
        public const string Sailboat = "Assets/Scenes/SeasideWorkshop_Sailboat3D.unity";
        public static void OpenSeaside() { Open(SeasideSelector); }
        public const string MusicSelector = "Assets/Scenes/MusicRoom_BoardSelect.unity";
        public const string DocksideCrane = "Assets/Scenes/Seaside_DocksideCrane3D.unity";
        public const string OutboardMotor = "Assets/Scenes/Seaside_OutboardMotor3D.unity";
        public const string MarineCompass = "Assets/Scenes/Seaside_MarineCompass3D.unity";
        public const string AnchorWinch = "Assets/Scenes/Seaside_AnchorWinch3D.unity";
        public const string ShipsWheel = "Assets/Scenes/Seaside_ShipsWheel3D.unity";
        public const string FishingReel = "Assets/Scenes/Seaside_FishingReel3D.unity";
        public const string ReelRecorder = "Assets/Scenes/MusicRoom_ReelRecorder3D.unity";
        public const string MusicBox = "Assets/Scenes/MusicRoom_MusicBox3D.unity";
        public const string Clarinet = "Assets/Scenes/MusicRoom_Clarinet3D.unity";
        public const string Harp = "Assets/Scenes/MusicRoom_Harp3D.unity";
        public const string Trumpet = "Assets/Scenes/MusicRoom_Trumpet3D.unity";
        public const string Violin = "Assets/Scenes/MusicRoom_Violin3D.unity";
        public const string GrandPiano = "Assets/Scenes/MusicRoom_GrandPiano3D.unity";
        public const string Saxophone = "Assets/Scenes/MusicRoom_Saxophone3D.unity";
        public const string Accordion = "Assets/Scenes/MusicRoom_Accordion3D.unity";
        public const string DrumKit = "Assets/Scenes/MusicRoom_DrumKit3D.unity";
        public const string ElectricGuitar = "Assets/Scenes/MusicRoom_ElectricGuitar3D.unity";
        public const string RecordPlayer = "Assets/Scenes/MusicRoom_RecordPlayer3D.unity";
        public const string ArcadeSelector = "Assets/Scenes/VintageArcade_BoardSelect.unity";
        public const string Pinball = "Assets/Scenes/VintageArcade_Pinball3D.unity";
        public const string Basketball = "Assets/Scenes/VintageArcade_Basketball3D.unity";
        public const string ClawMachine = "Assets/Scenes/VintageArcade_ClawMachine3D.unity";
        public const string AirHockey = "Assets/Scenes/VintageArcade_AirHockey3D.unity";
        public const string SkeeBall = "Assets/Scenes/VintageArcade_SkeeBall3D.unity";
        public const string ArcadeCabinet = "Assets/Scenes/VintageArcade_ArcadeCabinet3D.unity";
        public const string Radio = "Assets/Scenes/Experiment_Radio3D.unity";
        public const string ToyCar = "Assets/Scenes/Experiment_ToyCar3D.unity";

        public const string ToyPlane = "Assets/Scenes/Experiment_ToyPlane3D.unity";
        public const string Gumball = "Assets/Scenes/Experiment_Gumball3D.unity";
        public const string JackInTheBox = "Assets/Scenes/Experiment_JackInTheBox3D.unity";
        public const string Telephone = "Assets/Scenes/Experiment_Telephone3D.unity";
        public const string WindUpDuck = "Assets/Scenes/Experiment_WindUpDuck3D.unity";
        public const string FerrisWheel = "Assets/Scenes/Experiment_FerrisWheel3D.unity";
        public const string ToyRocket = "Assets/Scenes/Experiment_ToyRocket3D.unity";
        public const string Carousel = "Assets/Scenes/Experiment_Carousel3D.unity";
        public static void OpenGumball() { OpenLevel(WorkshopLevels.ResolveForBoard(ThreeDBoardProgress.Gumball).Id); }
        public static void OpenToyPlane() { OpenLevel(WorkshopLevels.ResolveForBoard(ThreeDBoardProgress.ToyPlane).Id); }
        public const string ToyTrain = "Assets/Scenes/Experiment_ToyTrain3D.unity";
        public static void OpenToyTrain() { OpenLevel(WorkshopLevels.ResolveForBoard(ThreeDBoardProgress.ToyTrain).Id); }
        public const string ToyRobot = "Assets/Scenes/Experiment_ToyRobot3D.unity";
        public static void OpenToyRobot() { OpenLevel(WorkshopLevels.ResolveForBoard(ThreeDBoardProgress.ToyRobot).Id); }
        public static void OpenSelector() { Open(WorkshopCollections.Selector(WorkshopCollections.ForScene(SceneManager.GetActiveScene().path))); }
        public static void OpenToyShop() { Open(Selector); }
        public static void OpenDiner() { Open(DinerSelector); }
        public static void OpenMusicRoom() { Open(MusicSelector); }
        public static void OpenArcade() { Open(ArcadeSelector); }
        public static void OpenRadio() { OpenLevel(WorkshopLevels.ResolveForBoard(ThreeDBoardProgress.Radio).Id); }
        public static void OpenToyCar() { OpenLevel(WorkshopLevels.ResolveForBoard(ThreeDBoardProgress.ToyCar).Id); }
        public static bool OpenLevel(string id)
        {
            var level=WorkshopLevels.Find(id);
            if(level==null || !WorkshopLevelProgress.IsUnlocked(id))return false;
            UnityEngine.PlayerPrefs.SetString(WorkshopLevels.SelectedKey,level.Id);
            UnityEngine.PlayerPrefs.Save();
            Open(level.Scene);return true;
        }
        public static string NextScene(string boardId)
        {
            return WorkshopLevels.Next(boardId)?.Scene ?? WorkshopCollections.Selector(WorkshopLevels.Find(WorkshopLevels.Identity(boardId))?.CollectionId);
        }
        public static void Replay(string board)
        {
            var level=WorkshopLevels.Find(WorkshopLevels.Identity(board));
            if(level==null || !WorkshopLevelProgress.IsUnlocked(level.Id))return;
            WorkshopRunSave.Clear(level.Id);
            OpenLevel(level.Id);
        }
        public static void OpenNext(string boardId)
        {
            var next=WorkshopLevels.Next(boardId);
            if(next==null)OpenSelector();else OpenLevel(next.Id);
        }

        public static string[] BuildScenes(string first)
        {
            var all = new[] { Home, Selector, Radio, ToyCar, ToyRobot, ToyTrain, ToyPlane, Gumball, JackInTheBox, Telephone, WindUpDuck, FerrisWheel, ToyRocket, Carousel, DinerSelector, Toaster, MilkshakeMixer, CoffeeMachine, CashRegister, Jukebox, SodaFountain, ArcadeSelector, Pinball, ArcadeCabinet, SkeeBall, AirHockey, ClawMachine, Basketball, MusicSelector, RecordPlayer, ElectricGuitar, DrumKit, Accordion, Saxophone, GrandPiano, SeasideSelector, Sailboat, Lighthouse, Submarine, DivingHelmet, Tugboat, TreasureChest, WaffleIron, CountertopScale, TabletopFan, PieDisplayCase, IceCreamCart, DinerBooth, WhacAMole, DanceArcade, MotorcycleRacing, Foosball, PrizeWheel, TicketRedemption, Violin, Trumpet, Harp, Clarinet, MusicBox, ReelRecorder, FishingReel, ShipsWheel, AnchorWinch, MarineCompass, OutboardMotor, DocksideCrane, WorkshopExperiments.Scene };
            var scenes = new System.Collections.Generic.List<string>();
            scenes.Add(System.Array.IndexOf(all, first) >= 0 ? first : Home);
            foreach (string scene in all) if (scene != scenes[0]) scenes.Add(scene);
            return scenes.ToArray();
        }

        private static void Open(string path)
        {
            // Experiment scenes deliberately remain outside the production game's build list.
#if UNITY_EDITOR
            if (!UnityEngine.Application.CanStreamedLevelBeLoaded(path))
            {
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
                return;
            }
#endif
            SceneManager.LoadScene(path, LoadSceneMode.Single);
        }
    }
}



