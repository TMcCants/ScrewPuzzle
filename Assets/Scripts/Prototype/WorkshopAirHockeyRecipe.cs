using System.Linq;

namespace ScrewPuzzle
{
    internal sealed class WorkshopAirHockeyRecipe
    {
        internal const string LevelId = "vintage-arcade-004";
        internal readonly string[] Names = { "Near Goal Apron", "Score Bridge", "Left Rail", "Right Rail", "Playing Surface", "Near Puck Return", "Far Puck Return", "Air Blower", "Air Chamber", "Power Unit", "Service Base", "Cabinet Shell" };
        internal readonly int[] Counts = { 9, 9, 12, 12, 24, 9, 9, 12, 12, 9, 12, 9 };
        internal readonly int[][] Colors;
        internal readonly int[] Orders;
        internal readonly int[] SolutionIndices;
        internal string[] FlatNames => Names.SelectMany((name, f) => Enumerable.Range(0, Counts[f]).Select(n => name + " " + n)).ToArray();
        internal string[] Solution => SolutionIndices.Select(i => FlatNames[i]).ToArray();
        internal WorkshopAirHockeyRecipe()
        {
            Colors = new[]{new[]{0,4,3,3,1,1,2,4,1},new[]{2,1,4,4,2,2,3,3,0},new[]{2,0,0,4,1,0,0,2,2,0,3,0},new[]{3,3,4,3,2,2,0,2,1,3,0,3},new[]{1,0,3,1,3,1,4,0,4,4,1,4,3,0,0,2,4,2,3,1,3,4,1,3},new[]{1,4,1,2,0,2,1,4,3},new[]{0,1,4,0,0,4,0,3,3},new[]{3,4,1,4,2,3,0,4,2,2,3,4},new[]{1,4,3,4,1,2,4,2,2,2,1,3},new[]{3,1,1,0,4,4,1,2,1},new[]{2,3,0,0,0,4,3,1,2,0,3,2},new[]{1,0,2,3,3,2,0,4,1}};
            Orders = new[]{1,4,1,4,1,4,0,3,0,3,3,1,2,1,2,3,2,1,0,2,2,3,4,3,3,4,0,3,2,0,1,0,2,0,2,4,3,1,0,4,3,0,4,1,2,4};
            SolutionIndices = new[]{7,5,4,8,1,21,22,32,38,11,12,10,129,136,124,122,2,6,0,3,68,67,27,19,23,20,28,29,31,41,30,66,39,33,15,26,25,137,18,24,64,34,37,60,54,46,35,42,52,13,9,40,36,61,47,45,57,59,14,134,131,117,65,44,62,63,53,48,16,133,132,123,127,118,51,50,58,43,55,49,56,106,103,101,107,104,98,17,75,96,100,76,135,130,108,105,121,120,126,125,128,119,102,97,99,74,71,69,82,83,72,116,114,70,81,78,73,77,80,115,79,111,89,84,112,113,109,110,94,87,86,93,88,90,85,92,95,91};
        }
    }
}
