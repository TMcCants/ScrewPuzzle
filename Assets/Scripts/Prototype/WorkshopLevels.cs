using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class WorkshopLevel
    {
        public readonly string Id, BoardId, Scene, Name, CardName, Artwork;
        public readonly int Number, ChallengeNumber;
        public readonly string CollectionId;
        public readonly Color Accent;
        public WorkshopLevel(string id,int number,string board,string scene,string name,string cardName,string artwork,Color accent,int challengeNumber=0,string collectionId="toy-shop")
        { Id=id;Number=number;BoardId=board;Scene=scene;Name=name;CardName=cardName;Artwork=artwork;Accent=accent;ChallengeNumber=challengeNumber;CollectionId=collectionId; }
    }

    /// <summary>Stable level identity is separate from the toy/scene used to build it.</summary>
    public static class WorkshopLevels
    {
        public const string SelectedKey="ScrewPuzzle.Levels.Selected.v1";
        private static readonly WorkshopLevel[] entries={
            new WorkshopLevel("toy-shop-001",1,ThreeDBoardProgress.Radio,ThreeDBoardNavigation.Radio,"Radio","Radio","Art/Workshop/Shelf-Radio",new Color(.57f,.32f,.15f)),
            new WorkshopLevel("toy-shop-002",2,ThreeDBoardProgress.ToyCar,ThreeDBoardNavigation.ToyCar,"Race Car","Toy Car","Art/Workshop/Shelf-Car",new Color(.70f,.19f,.12f)),
            new WorkshopLevel("toy-shop-003",3,ThreeDBoardProgress.ToyRobot,ThreeDBoardNavigation.ToyRobot,"Toy Robot","Toy Robot","Art/Workshop/Shelf-Robot",new Color(.49f,.34f,.66f)),
            new WorkshopLevel("toy-shop-004",4,ThreeDBoardProgress.ToyTrain,ThreeDBoardNavigation.ToyTrain,"Toy Train","Toy Train","Art/Workshop/Shelf-Train",new Color(.18f,.40f,.24f)),
            new WorkshopLevel("toy-shop-005",5,ThreeDBoardProgress.ToyPlane,ThreeDBoardNavigation.ToyPlane,"Toy Airplane","Toy Airplane","Art/Workshop/Shelf-Plane",new Color(.24f,.47f,.82f)),
            new WorkshopLevel("toy-shop-006",6,ThreeDBoardProgress.Gumball,ThreeDBoardNavigation.Gumball,"Gumball Machine","Gumball Machine","Art/Workshop/Shelf-Gumball",new Color(.75f,.12f,.22f)),
            new WorkshopLevel("toy-shop-013",7,ThreeDBoardProgress.JackInTheBox,ThreeDBoardNavigation.JackInTheBox,"Jack-in-the-Box","Jack-in-the-Box","Art/Workshop/Shelf-JackInTheBox",new Color(.14f,.44f,.64f),13),
            new WorkshopLevel("toy-shop-014",8,ThreeDBoardProgress.Telephone,ThreeDBoardNavigation.Telephone,"Toy Telephone","Toy Telephone","Art/Workshop/Shelf-Telephone",new Color(.78f,.25f,.20f),14),
            new WorkshopLevel("toy-shop-015",9,ThreeDBoardProgress.WindUpDuck,ThreeDBoardNavigation.WindUpDuck,"Wind-up Duck","Wind-up Duck","Art/Workshop/Shelf-WindUpDuck",new Color(.86f,.49f,.10f),15),
            new WorkshopLevel("toy-shop-016",10,ThreeDBoardProgress.FerrisWheel,ThreeDBoardNavigation.FerrisWheel,"Toy Ferris Wheel","Toy Ferris Wheel","Art/Workshop/Shelf-FerrisWheel",new Color(.10f,.48f,.48f),16),
            new WorkshopLevel("toy-shop-017",11,ThreeDBoardProgress.ToyRocket,ThreeDBoardNavigation.ToyRocket,"Wind-up Rocket","Wind-up Rocket","Art/Workshop/Shelf-ToyRocket",new Color(.80f,.28f,.18f),17),
            new WorkshopLevel("toy-shop-018",12,ThreeDBoardProgress.Carousel,ThreeDBoardNavigation.Carousel,"Wind-up Carousel","Wind-up Carousel","Art/Workshop/Shelf-Carousel",new Color(.12f,.48f,.43f),18),
            new WorkshopLevel("retro-diner-001",13,ThreeDBoardProgress.Toaster,ThreeDBoardNavigation.Toaster,"Retro Toaster","Retro Toaster","Art/Workshop/Shelf-Toaster",new Color(.79f,.24f,.19f),19,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-002",14,ThreeDBoardProgress.MilkshakeMixer,ThreeDBoardNavigation.MilkshakeMixer,"Milkshake Mixer","Milkshake Mixer","Art/Workshop/Shelf-MilkshakeMixer",new Color(.12f,.56f,.48f),20,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-003",15,ThreeDBoardProgress.CoffeeMachine,ThreeDBoardNavigation.CoffeeMachine,"Coffee Machine","Coffee Machine","Art/Workshop/Shelf-CoffeeMachine",new Color(.72f,.24f,.19f),21,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-004",16,ThreeDBoardProgress.CashRegister,ThreeDBoardNavigation.CashRegister,"Cash Register","Cash Register","Art/Workshop/Shelf-CashRegister",new Color(.10f,.46f,.43f),22,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-005",17,ThreeDBoardProgress.Jukebox,ThreeDBoardNavigation.Jukebox,"Retro Jukebox","Retro Jukebox","Art/Workshop/Shelf-Jukebox",new Color(.36f,.12f,.32f),23,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-006",18,ThreeDBoardProgress.SodaFountain,ThreeDBoardNavigation.SodaFountain,"Soda Fountain","Soda Fountain","Art/Workshop/Shelf-SodaFountain",new Color(.66f,.025f,.065f),24,WorkshopCollections.RetroDiner),
            new WorkshopLevel("vintage-arcade-001",19,ThreeDBoardProgress.Pinball,ThreeDBoardNavigation.Pinball,"Pinball Machine","Pinball Machine","Art/Workshop/Shelf-Pinball",new Color(.12f,.30f,.65f),25,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-002",20,ThreeDBoardProgress.ArcadeCabinet,ThreeDBoardNavigation.ArcadeCabinet,"Arcade Cabinet","Arcade Cabinet","Art/Workshop/Shelf-ArcadeCabinet",new Color(.28f,.08f,.26f),27,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-003",21,ThreeDBoardProgress.SkeeBall,ThreeDBoardNavigation.SkeeBall,"Skee-Ball","Skee-Ball","Art/Workshop/Shelf-SkeeBall",new Color(.67f,.30f,.12f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-004",22,ThreeDBoardProgress.AirHockey,ThreeDBoardNavigation.AirHockey,"Air Hockey","Air Hockey","Art/Workshop/Shelf-AirHockey",new Color(.93f,.24f,.095f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-005",23,ThreeDBoardProgress.ClawMachine,ThreeDBoardNavigation.ClawMachine,"Claw Machine","Claw Machine","Art/Workshop/Shelf-ClawMachine",new Color(.68f,.055f,.26f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-006",24,ThreeDBoardProgress.Basketball,ThreeDBoardNavigation.Basketball,"Tabletop Basketball","Tabletop Basketball","Art/Workshop/Shelf-Basketball",new Color(.055f,.19f,.58f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("music-room-001",25,ThreeDBoardProgress.RecordPlayer,ThreeDBoardNavigation.RecordPlayer,"Record Player","Record Player","Art/Workshop/Shelf-RecordPlayer",new Color(.035f,.32f,.30f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-002",26,ThreeDBoardProgress.ElectricGuitar,ThreeDBoardNavigation.ElectricGuitar,"Electric Guitar","Electric Guitar","Art/Workshop/Shelf-Guitar",new Color(.65f,.20f,.035f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-003",27,ThreeDBoardProgress.DrumKit,ThreeDBoardNavigation.DrumKit,"Drum Kit","Drum Kit","Art/Workshop/Shelf-DrumKit",new Color(.66f,.025f,.055f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-004",28,ThreeDBoardProgress.Accordion,ThreeDBoardNavigation.Accordion,"Accordion","Accordion","Art/Workshop/Shelf-Accordion",new Color(.025f,.48f,.49f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-005",29,ThreeDBoardProgress.Saxophone,ThreeDBoardNavigation.Saxophone,"Saxophone","Saxophone","Art/Workshop/Shelf-Saxophone",new Color(.88f,.57f,.135f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-006",30,ThreeDBoardProgress.GrandPiano,ThreeDBoardNavigation.GrandPiano,"Grand Piano","Grand Piano","Art/Workshop/Shelf-GrandPiano",new Color(.15f,.17f,.20f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("seaside-workshop-001",31,ThreeDBoardProgress.Sailboat,ThreeDBoardNavigation.Sailboat,"Sailboat","Sailboat","Art/Workshop/Shelf-Sailboat",new Color(.025f,.30f,.45f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-002",32,ThreeDBoardProgress.Lighthouse,ThreeDBoardNavigation.Lighthouse,"Lighthouse","Lighthouse","Art/Workshop/Shelf-Lighthouse",new Color(.68f,.055f,.035f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-003",33,ThreeDBoardProgress.Submarine,ThreeDBoardNavigation.Submarine,"Submarine","Submarine","Art/Workshop/Shelf-Submarine",new Color(.025f,.43f,.44f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-004",34,ThreeDBoardProgress.DivingHelmet,ThreeDBoardNavigation.DivingHelmet,"Diving Helmet","Diving Helmet","Art/Workshop/Shelf-DivingHelmet",new Color(.59f,.25f,.13f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-005",35,ThreeDBoardProgress.Tugboat,ThreeDBoardNavigation.Tugboat,"Tugboat","Tugboat","Art/Workshop/Shelf-Tugboat",new Color(.69f,.045f,.035f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-006",36,ThreeDBoardProgress.TreasureChest,ThreeDBoardNavigation.TreasureChest,"Treasure Chest","Treasure Chest","Art/Workshop/Shelf-TreasureChest",new Color(.025f,.49f,.49f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("retro-diner-007",37,ThreeDBoardProgress.WaffleIron,ThreeDBoardNavigation.WaffleIron,"Waffle Iron","Waffle Iron","Art/Workshop/Shelf-WaffleIron",new Color(.88f,.66f,.20f),0,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-008",38,ThreeDBoardProgress.CountertopScale,ThreeDBoardNavigation.CountertopScale,"Countertop Scale","Countertop Scale","Art/Workshop/Shelf-CountertopScale",new Color(.21f,.63f,.51f),0,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-009",39,ThreeDBoardProgress.TabletopFan,ThreeDBoardNavigation.TabletopFan,"Tabletop Fan","Tabletop Fan","Art/Workshop/Shelf-TabletopFan",new Color(.84f,.25f,.18f),0,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-010",40,ThreeDBoardProgress.PieDisplayCase,ThreeDBoardNavigation.PieDisplayCase,"Pie Display Case","Pie Display Case","Art/Workshop/Shelf-PieDisplayCase",new Color(.39f,.15f,.22f),0,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-011",41,ThreeDBoardProgress.IceCreamCart,ThreeDBoardNavigation.IceCreamCart,"Ice Cream Cart","Ice Cream Cart","Art/Workshop/Shelf-IceCreamCart",new Color(.10f,.66f,.63f),0,WorkshopCollections.RetroDiner),
            new WorkshopLevel("retro-diner-012",42,ThreeDBoardProgress.DinerBooth,ThreeDBoardNavigation.DinerBooth,"Diner Booth","Diner Booth","Art/Workshop/Shelf-DinerBooth",new Color(.53f,.10f,.16f),0,WorkshopCollections.RetroDiner),
            new WorkshopLevel("vintage-arcade-007",43,ThreeDBoardProgress.WhacAMole,ThreeDBoardNavigation.WhacAMole,"Whac-A-Mole","Whac-A-Mole","Art/Workshop/Shelf-WhacAMole",new Color(.47f,.18f,.57f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-008",44,ThreeDBoardProgress.DanceArcade,ThreeDBoardNavigation.DanceArcade,"Dance Arcade Machine","Dance Arcade Machine","Art/Workshop/Shelf-DanceArcade",new Color(.10f,.40f,.86f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-009",45,ThreeDBoardProgress.MotorcycleRacing,ThreeDBoardNavigation.MotorcycleRacing,"Motorcycle Racing Cabinet","Motorcycle Racing Cabinet","Art/Workshop/Shelf-MotorcycleRacing",new Color(.80f,.065f,.055f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-010",46,ThreeDBoardProgress.Foosball,ThreeDBoardNavigation.Foosball,"Foosball Table","Foosball Table","Art/Workshop/Shelf-Foosball",new Color(.10f,.48f,.32f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-011",47,ThreeDBoardProgress.PrizeWheel,ThreeDBoardNavigation.PrizeWheel,"Prize Wheel","Prize Wheel","Art/Workshop/Shelf-PrizeWheel",new Color(.52f,.15f,.48f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("vintage-arcade-012",48,ThreeDBoardProgress.TicketRedemption,ThreeDBoardNavigation.TicketRedemption,"Ticket Redemption Counter","Ticket Redemption Counter","Art/Workshop/Shelf-TicketRedemption",new Color(.08f,.31f,.55f),0,WorkshopCollections.VintageArcade),
            new WorkshopLevel("music-room-007",49,ThreeDBoardProgress.Violin,ThreeDBoardNavigation.Violin,"Violin","Violin","Art/Workshop/Shelf-Violin",new Color(.65f,.25f,.06f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-008",50,ThreeDBoardProgress.Trumpet,ThreeDBoardNavigation.Trumpet,"Trumpet","Trumpet","Art/Workshop/Shelf-Trumpet",new Color(.85f,.54f,.12f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-009",51,ThreeDBoardProgress.Harp,ThreeDBoardNavigation.Harp,"Concert Harp","Concert Harp","Art/Workshop/Shelf-Harp",new Color(.71f,.38f,.12f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-010",52,ThreeDBoardProgress.Clarinet,ThreeDBoardNavigation.Clarinet,"Clarinet","Clarinet","Art/Workshop/Shelf-Clarinet",new Color(.19f,.25f,.30f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-011",53,ThreeDBoardProgress.MusicBox,ThreeDBoardNavigation.MusicBox,"Music Box","Music Box","Art/Workshop/Shelf-MusicBox",new Color(.57f,.24f,.08f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("music-room-012",54,ThreeDBoardProgress.ReelRecorder,ThreeDBoardNavigation.ReelRecorder,"Reel-to-Reel","Reel-to-Reel Recorder","Art/Workshop/Shelf-ReelRecorder",new Color(.25f,.32f,.36f),0,WorkshopCollections.MusicRoom),
            new WorkshopLevel("seaside-workshop-007",55,ThreeDBoardProgress.FishingReel,ThreeDBoardNavigation.FishingReel,"Fishing Reel","Fishing Reel","Art/Workshop/Shelf-FishingReel",new Color(.10f,.48f,.43f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-008",56,ThreeDBoardProgress.ShipsWheel,ThreeDBoardNavigation.ShipsWheel,"Ship’s Wheel","Ship’s Wheel","Art/Workshop/Shelf-ShipsWheel",new Color(.55f,.28f,.09f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-009",57,ThreeDBoardProgress.AnchorWinch,ThreeDBoardNavigation.AnchorWinch,"Anchor Winch","Anchor Winch","Art/Workshop/Shelf-AnchorWinch",new Color(.12f,.30f,.40f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-010",58,ThreeDBoardProgress.MarineCompass,ThreeDBoardNavigation.MarineCompass,"Compass","Marine Compass","Art/Workshop/Shelf-MarineCompass",new Color(.62f,.45f,.18f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-011",59,ThreeDBoardProgress.OutboardMotor,ThreeDBoardNavigation.OutboardMotor,"Motor","Outboard Motor","Art/Workshop/Shelf-OutboardMotor",new Color(.55f,.10f,.06f),0,WorkshopCollections.SeasideWorkshop),
            new WorkshopLevel("seaside-workshop-012",60,ThreeDBoardProgress.DocksideCrane,ThreeDBoardNavigation.DocksideCrane,"Crane","Dockside Crane","Art/Workshop/Shelf-DocksideCrane",new Color(.78f,.48f,.07f),0,WorkshopCollections.SeasideWorkshop)
        };
        public static IReadOnlyList<WorkshopLevel> All { get; }=Array.AsReadOnly(entries);
        public static WorkshopLevel Find(string id)=>Array.Find(entries,level=>level.Id==id) ?? (id==WorkshopExperiments.Challenge.Id?WorkshopExperiments.Challenge:null);
        public static WorkshopLevel ForBoard(string board)=>Array.Find(entries,level=>level.BoardId==board) ?? (board==WorkshopExperiments.Challenge.BoardId?WorkshopExperiments.Challenge:null);
        public static WorkshopLevel ResolveForBoard(string board)
        {
            var selected=Find(PlayerPrefs.GetString(SelectedKey,""));
            return selected!=null && selected.BoardId==board?selected:ForBoard(board);
        }
        public static string Identity(string levelOrBoard)=>Find(levelOrBoard)?.Id ?? ResolveForBoard(levelOrBoard)?.Id ?? levelOrBoard;
        public static WorkshopLevel Next(string levelOrBoard)
        {
            var level=Find(Identity(levelOrBoard));
            if(level?.Id=="seaside-workshop-006")return Find("seaside-workshop-007");
            if(level?.Id=="seaside-workshop-007")return Find("seaside-workshop-008");
            if(level?.Id=="seaside-workshop-008")return Find("seaside-workshop-009");
            if(level?.Id=="seaside-workshop-009")return Find("seaside-workshop-010");
            if(level?.Id=="seaside-workshop-010")return Find("seaside-workshop-011");
            if(level?.Id=="seaside-workshop-011")return Find("seaside-workshop-012");
            if(level?.Id=="seaside-workshop-012")return null;
            if(level?.Id=="music-room-006")return Find("music-room-007");
            if(level?.Id=="music-room-007")return Find("music-room-008");
            if(level?.Id=="music-room-008")return Find("music-room-009");
            if(level?.Id=="music-room-009")return Find("music-room-010");
            if(level?.Id=="music-room-010")return Find("music-room-011");
            if(level?.Id=="music-room-011")return Find("music-room-012");
            if(level?.Id=="music-room-012")return null;
            if(level?.Id=="retro-diner-006")return Find("retro-diner-007");
            if(level?.Id=="retro-diner-007")return Find("retro-diner-008");
            if(level?.Id=="retro-diner-008")return Find("retro-diner-009");
            if(level?.Id=="retro-diner-009")return Find("retro-diner-010");
            if(level?.Id=="retro-diner-010")return Find("retro-diner-011");
            if(level?.Id=="retro-diner-011")return Find("retro-diner-012");
            if(level?.Id=="vintage-arcade-006")return Find("vintage-arcade-007");
            if(level?.Id=="vintage-arcade-007")return Find("vintage-arcade-008");
            if(level?.Id=="vintage-arcade-008")return Find("vintage-arcade-009");
            if(level?.Id=="vintage-arcade-009")return Find("vintage-arcade-010");
            if(level?.Id=="vintage-arcade-010")return Find("vintage-arcade-011");
            if(level?.Id=="vintage-arcade-011")return Find("vintage-arcade-012");
            if(level?.Id=="vintage-arcade-012" || level?.Id=="retro-diner-012")return null;
            int index=level==null?-1:Array.IndexOf(entries,level);
            return index>=0 && index+1<entries.Length?entries[index+1]:null;
        }
    }
}

