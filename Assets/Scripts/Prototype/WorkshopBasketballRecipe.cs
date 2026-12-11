using System.Linq;

namespace ScrewPuzzle
{
    internal sealed class WorkshopBasketballRecipe
    {
        internal const string LevelId = "vintage-arcade-006";
        internal readonly string[] Names = { "Front Launcher", "Left Court Guard", "Right Court Guard", "Court Deck", "Backboard", "Hoop Assembly", "Ball Return", "Scoring Sensor", "Spring Drive", "Rear Panel", "Power Board", "Cabinet Frame", "Score Header" };
        internal readonly int[] Counts = { 9, 12, 12, 18, 12, 3, 12, 9, 12, 12, 9, 21, 9 };
        internal readonly int[][] Colors;
        internal readonly int[] Orders;
        internal readonly int[] SolutionIndices;
        internal string[] FlatNames => Names.SelectMany((name, f) => Enumerable.Range(0, Counts[f]).Select(n => name + " " + n)).ToArray();
        internal string[] Solution => SolutionIndices.Select(i => FlatNames[i]).ToArray();
        internal WorkshopBasketballRecipe()
        {
            Colors = new[]{new[]{0,1,1,4,1,4,2,3,2},new[]{0,2,0,1,4,3,4,4,0,3,0,4},new[]{3,3,1,3,4,3,0,2,0,0,3,3},new[]{4,1,2,2,4,3,3,0,1,2,2,1,2,2,2,1,1,3},new[]{2,0,0,3,3,3,4,4,1,0,3,4},new[]{3,0,4},new[]{1,2,1,2,2,2,1,0,1,1,4,4},new[]{1,2,1,2,4,1,0,1,2},new[]{1,2,1,0,2,3,1,1,2,1,2,2},new[]{0,3,0,0,3,0,0,0,1,4,4,4},new[]{2,1,0,3,4,2,1,1,2},new[]{2,4,4,4,4,0,1,2,3,0,4,4,3,3,4,4,3,3,4,3,0},new[]{3,0,4,2,0,3,0,0,3}};
            Orders = new[]{1,2,1,2,1,2,4,0,0,0,0,1,3,3,2,4,3,4,4,3,4,3,3,2,4,2,0,3,0,1,3,4,1,0,2,4,2,0,0,1,4,2,2,1,3,3,1,4,1,0};
            SolutionIndices = new[]{8,2,1,6,4,12,10,28,23,144,59,51,107,127,120,126,5,3,7,0,66,67,19,13,17,9,11,30,29,27,147,142,145,68,148,18,14,21,26,31,16,20,15,49,45,41,24,22,32,25,36,33,35,37,38,39,50,143,58,57,149,146,141,56,55,61,43,42,47,62,65,108,46,109,110,123,40,53,60,54,63,100,52,64,105,34,48,44,70,71,77,76,103,82,72,74,75,73,101,106,69,79,81,128,130,133,86,124,131,99,104,102,84,140,129,83,85,78,134,122,121,116,95,91,98,97,88,80,89,93,139,136,137,132,114,92,96,94,87,138,135,115,125,112,117,118,113,111,119,90};
        }
    }
}
