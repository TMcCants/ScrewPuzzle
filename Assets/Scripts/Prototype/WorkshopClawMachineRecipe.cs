using System.Linq;

namespace ScrewPuzzle
{
    internal sealed class WorkshopClawMachineRecipe
    {
        internal const string LevelId = "vintage-arcade-005";
        internal readonly string[] Names = { "Control Console", "Front Glass Frame", "Left Glass Frame", "Right Glass Frame", "Prize Marquee", "Prize Chute", "Gantry Rail", "Claw Carriage", "Prize Platform", "Rear Service Panel", "Power Supply", "Cabinet Base", "Motor Controller" };
        internal readonly int[] Counts = { 9, 15, 12, 12, 9, 9, 12, 12, 15, 12, 9, 12, 6 };
        internal readonly int[][] Colors;
        internal readonly int[] Orders;
        internal readonly int[] SolutionIndices;
        internal string[] FlatNames => Names.SelectMany((name, f) => Enumerable.Range(0, Counts[f]).Select(n => name + " " + n)).ToArray();
        internal string[] Solution => SolutionIndices.Select(i => FlatNames[i]).ToArray();
        internal WorkshopClawMachineRecipe()
        {
            Colors = new[]{new[]{1,3,4,3,0,0,0,4,2},new[]{0,4,4,1,4,2,3,2,2,1,4,3,3,3,3},new[]{4,1,2,3,2,0,2,4,0,3,2,4},new[]{2,1,3,1,4,1,2,0,0,1,3,1},new[]{4,3,4,4,0,1,2,4,1},new[]{0,3,0,1,2,4,2,2,4},new[]{2,0,2,3,3,1,3,0,1,0,0,4},new[]{3,3,0,4,0,0,4,1,2,4,4,2},new[]{2,0,2,0,0,1,1,3,4,1,3,4,1,1,3},new[]{4,1,3,4,0,2,1,1,1,4,2,4},new[]{3,1,3,3,0,3,0,2,0},new[]{1,2,1,2,3,2,2,2,1,4,2,1},new[]{2,1,4,0,0,4}};
            Orders = new[]{0,3,0,3,0,3,4,1,2,3,4,2,3,1,4,1,2,2,1,4,2,2,4,2,1,1,4,0,2,1,4,0,3,1,1,3,4,2,1,4,2,0,0,4,0,0,3,3};
            SolutionIndices = new[]{3,4,5,6,1,49,52,130,109,107,15,9,27,29,38,43,2,7,8,0,59,62,60,58,64,63,53,65,50,55,61,54,133,20,23,57,22,56,128,134,51,48,135,137,126,113,129,131,127,136,132,115,112,111,106,108,105,116,110,14,17,21,16,28,33,26,114,10,13,34,30,36,18,12,25,39,45,37,19,11,24,32,44,42,46,41,47,138,139,31,35,40,142,141,68,75,74,72,70,71,69,118,102,95,79,78,119,143,140,77,66,124,90,96,99,76,67,73,85,87,84,81,86,89,92,82,83,80,88,101,98,121,125,123,94,91,93,120,117,122,97,103,104,100};
        }
    }
}
