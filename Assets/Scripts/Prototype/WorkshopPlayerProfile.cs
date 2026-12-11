using UnityEngine;

namespace ScrewPuzzle
{
    public static class WorkshopPlayerProfile
    {
        public const string NameKey = "ScrewPuzzle.Player.Nickname.v1";
        public const string LastBoardKey = WorkshopLevelProgress.LastLevelKey;
        public static readonly string[] Boards = { ThreeDBoardProgress.Radio, ThreeDBoardProgress.ToyCar,
            ThreeDBoardProgress.ToyRobot, ThreeDBoardProgress.ToyTrain, ThreeDBoardProgress.ToyPlane, ThreeDBoardProgress.Gumball };
        public static string Nickname => PlayerPrefs.GetString(NameKey, "");
        public static void SaveName(string value)
        {
            value = (value ?? "").Trim();
            var clean = new System.Text.StringBuilder();
            foreach (char c in value) if (!char.IsControl(c)) clean.Append(c);
            value = clean.ToString();
            var elements = new System.Globalization.StringInfo(value);
            if (elements.LengthInTextElements > 20) value = elements.SubstringByTextElements(0, 20);
            PlayerPrefs.SetString(NameKey, value); PlayerPrefs.Save();
        }
        public static string ContinueBoard
        {
            get
            {
                return WorkshopLevelProgress.ContinueLevel?.BoardId;
            }
        }
        public static string BoardName(string id)
        {
            if (id == ThreeDBoardProgress.Radio) return "Radio";
            if (id == ThreeDBoardProgress.ToyCar) return "Race Car";
            if (id == ThreeDBoardProgress.ToyRobot) return "Toy Robot";
            if (id == ThreeDBoardProgress.ToyTrain) return "Toy Train";
            if (id == ThreeDBoardProgress.Gumball) return "Gumball Machine";
            return "Toy Airplane";
        }
        public static void Continue()
        {
            var level=WorkshopLevelProgress.NextPlayable;
            if(level!=null)ThreeDBoardNavigation.OpenLevel(level.Id);
        }
    }
}
