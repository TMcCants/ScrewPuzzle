using System.Linq;
namespace ScrewPuzzle {
    internal sealed class WorkshopGuitarRecipe {
        internal const string LevelId="music-room-002";
        internal readonly string[] Names={"Cream Pickguard","Chrome Bridge","Maple Neck","Tuning Headstock","Rear Controls Cover","Spring Cover","Pickup Wiring","Control Circuit","Tremolo Drive","Output Jack","Sunburst Body","Jack Circuit"};
        internal readonly int[] Counts={9,6,12,6,9,9,12,9,12,6,30,6};
        internal readonly int[][] Colors;
        internal readonly int[] Orders;
        internal readonly int[] SolutionIndices;
        internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
        internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
        internal WorkshopGuitarRecipe(){Colors=new[]{new[]{2,1,0,0,3,1,1,1,1},new[]{2,2,0,4,1,3},new[]{4,1,0,3,1,2,2,0,4,4,0,3},new[]{1,4,0,2,4,1},new[]{4,2,0,4,4,3,0,2,1},new[]{2,1,0,4,4,0,4,2,3},new[]{3,1,2,4,4,3,0,3,3,1,3,0},new[]{0,2,3,3,4,1,2,0,3},new[]{3,1,0,1,4,3,3,4,2,2,3,3},new[]{2,4,0,1,4,2},new[]{0,3,1,0,2,3,2,0,2,2,1,3,4,1,4,1,3,1,0,4,2,1,2,0,0,1,3,4,1,3},new[]{3,1,4,0,2,3}};Orders=new[]{3,0,3,3,3,4,2,4,0,1,2,0,2,2,1,0,3,2,1,2,1,4,4,4,4,1,2,0,3,1,0,1,0,1,3,0,1,4,3,2,3,4};SolutionIndices=new[]{14,11,2,3,4,38,50,91,106,119,18,12,9,13,10,77,33,36,0,37,45,46,35,39,44,1,5,34,40,42,47,86,90,49,84,89,94,96,98,6,7,8,51,56,58,62,57,59,61,74,53,72,52,60,41,64,69,68,43,73,54,55,67,48,76,79,80,81,85,88,102,104,109,99,75,87,122,121,63,70,123,65,66,71,124,92,100,110,103,93,97,108,105,107,111,113,112,115,118,114,29,78,82,83,27,32,16,17,22,19,117,28,31,120,125,101,30,20,21,116,95,26,15,23,24,25};}
    }
}
