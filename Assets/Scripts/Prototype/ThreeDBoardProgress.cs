using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Device-local completion records, separate from production puzzle progress.</summary>
    public static class ThreeDBoardProgress
    {
        public const string ToyPlane = "toy-plane";
        public const string JackInTheBox = "jack-in-the-box";
        public const string Telephone = "toy-telephone";
        public const string WindUpDuck = "wind-up-duck";
        public const string FerrisWheel = "toy-ferris-wheel";
        public const string ToyRocket = "wind-up-rocket";
        public const string Carousel = "wind-up-carousel";
        public const string Toaster = "retro-toaster";
        public const string MilkshakeMixer = "milkshake-mixer";
        public const string CoffeeMachine = "coffee-machine";
        public const string CashRegister = "cash-register";
        public const string Jukebox = "jukebox";
        public const string TicketRedemption = "ticket-redemption-counter";
        public const string PrizeWheel = "prize-wheel";
        public const string Foosball = "foosball-table";
        public const string MotorcycleRacing = "motorcycle-racing-cabinet";
        public const string DanceArcade = "dance-arcade-machine";
        public const string WhacAMole = "whac-a-mole";
        public const string DinerBooth = "diner-booth";
        public const string IceCreamCart = "ice-cream-cart";
        public const string PieDisplayCase = "pie-display-case";
        public const string TabletopFan = "tabletop-fan";
        public const string CountertopScale = "countertop-scale";
        public const string WaffleIron = "waffle-iron";
        public const string SodaFountain = "soda-fountain";
        public const string Pinball = "pinball";
        public const string TreasureChest = "treasure-chest";
        public const string Tugboat = "tugboat";
        public const string DivingHelmet = "diving-helmet";
        public const string Submarine = "submarine";
        public const string Lighthouse = "lighthouse";
        public const string Sailboat = "sailboat";
        public const string DocksideCrane = "dockside-crane";
        public const string OutboardMotor = "outboard-motor";
        public const string MarineCompass = "marine-compass";
        public const string AnchorWinch = "anchor-winch";
        public const string ShipsWheel = "ships-wheel";
        public const string FishingReel = "fishing-reel";
        public const string ReelRecorder = "reel-to-reel-recorder";
        public const string MusicBox = "music-box";
        public const string Clarinet = "clarinet";
        public const string Harp = "harp";
        public const string Trumpet = "trumpet";
        public const string Violin = "violin";
        public const string GrandPiano = "grand-piano";
        public const string Saxophone = "saxophone";
        public const string Accordion = "accordion";
        public const string DrumKit = "drum-kit";
        public const string ElectricGuitar = "electric-guitar";
        public const string RecordPlayer = "record-player";
        public const string Basketball = "tabletop-basketball";
        public const string ClawMachine = "claw-machine";
        public const string AirHockey = "air-hockey";
        public const string SkeeBall = "skee-ball";
        public const string ArcadeCabinet = "arcade-cabinet";
        public const string Gumball = "gumball";
        public const string ToyTrain = "toy-train";
        public const string ToyRobot = "toy-robot";
        public const string Radio = "radio";
        public const string ToyCar = "toy-car";
        public static string Key(string board) { WorkshopLevelProgress.EnsureMigrated(); return WorkshopLevelProgress.CompletionKey(board); }
        public static bool IsCompleted(string board) => WorkshopLevelProgress.IsCompleted(board);
        public static int CompletedCount
        {
            get
            {
                return WorkshopLevelProgress.CompletedCount;
            }
        }
        public static string CollectionStatus => WorkshopCollections.Status(WorkshopCollections.ToyShop);
        public static string Status(string board) => WorkshopRunSave.HasRun(board)
            ? (IsCompleted(board) ? "REPLAY IN PROGRESS" : "IN PROGRESS")
            : IsCompleted(board) ? "COMPLETED" : "NEW";

        public static void MarkCompleted(string board)
        {
            WorkshopLevelProgress.Complete(board);
        }
    }
}




