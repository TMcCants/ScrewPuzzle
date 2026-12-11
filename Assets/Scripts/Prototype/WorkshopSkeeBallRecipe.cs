using System;
using System.Linq;

namespace ScrewPuzzle
{
    internal sealed class WorkshopSkeeBallRecipe
    {
        internal const string LevelId = "vintage-arcade-003";
        internal readonly string[] Names = { "Front Apron", "Lane Deck", "Left Rail", "Right Rail", "Scoring Face", "Score Hood", "Return Cover", "Scoring Sensors", "Return Mechanism", "Rear Panel", "Cabinet Frame", "Power Unit" };
        internal readonly int[] Counts = { 9, 18, 12, 12, 15, 9, 12, 9, 9, 9, 12, 6 };
        internal readonly int[][] Colors;
        internal readonly int[] Orders;
        internal readonly int[] SolutionIndices;
        internal string[] Solution => SolutionIndices.Select(i => FlatNames[i]).ToArray();
        internal string[] FlatNames => Names.SelectMany((name, f) => Enumerable.Range(0, Counts[f]).Select(n => name + " " + n)).ToArray();
        internal WorkshopSkeeBallRecipe()
        {
            Colors = new[]{new[]{2,1,0,3,2,0,4,3,3},new[]{0,1,0,4,1,2,2,1,1,1,1,3,1,1,1,3,2,2},new[]{4,4,4,4,2,0,3,1,1,4,4,0},new[]{0,1,4,4,1,0,3,2,0,0,4,1},new[]{2,2,2,3,2,2,0,0,3,2,3,4,4,3,4},new[]{4,2,0,0,0,4,4,3,0},new[]{0,3,2,3,3,4,1,2,3,4,3,2},new[]{1,4,2,1,2,4,1,3,3},new[]{3,2,3,4,2,3,1,3,1},new[]{1,0,0,2,1,0,2,4,3},new[]{0,0,3,0,0,1,1,2,0,0,0,1},new[]{2,4,1,3,3,2}};
            Orders = new[]{3,2,3,2,3,2,0,4,1,0,0,0,4,1,4,4,1,1,0,1,0,3,2,0,1,2,4,1,3,2,3,4,2,2,0,2,4,3,0,3,3,1,1,4};
            SolutionIndices = new[]{4,7,8,3,0,33,31,45,46,73,67,108,113,111,116,121,5,1,2,6,98,97,29,27,34,38,35,32,39,47,44,48,74,37,36,30,50,40,43,28,41,49,42,69,70,68,72,71,17,19,13,10,21,11,16,18,22,23,9,110,96,20,24,26,25,14,107,106,117,109,105,125,15,118,122,123,66,12,51,63,60,54,59,64,55,56,52,61,85,83,62,65,81,80,53,82,86,77,126,128,119,58,57,75,91,84,92,89,88,78,79,76,100,131,103,101,95,94,130,129,102,104,90,93,87,115,114,124,99,112,127,120};
        }
    }
}
