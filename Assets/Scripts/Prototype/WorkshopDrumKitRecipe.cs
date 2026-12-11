using System.Linq;
namespace ScrewPuzzle {
    internal sealed class WorkshopDrumKitRecipe {
        internal const string LevelId="music-room-003";
        internal readonly string[] Names={"Snare Head","Rack Tom Head","Floor Tom Head","Bass Front Head","Bass Rear Head","Bass Shell","Snare Shell","Rack Tom Shell","Floor Tom Shell","Hi Hat Stand","Crash Stand","Kick Pedal","Snare Strainer","Tom Tension","Pedal Spring"};
        internal readonly int[] Counts={9,9,12,12,12,15,9,9,12,6,6,9,6,6,3};
        internal readonly int[][] Colors;
        internal readonly int[] Orders;
        internal readonly int[] SolutionIndices;
        internal readonly int[] AlternateSolutionIndices;
        internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
        internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
        internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
        internal WorkshopDrumKitRecipe(){Colors=new[]{new[]{2,1,4,0,1,3,2,1,4},new[]{2,0,2,1,4,1,3,1,4},new[]{3,2,3,0,4,3,4,0,1,2,4,1},new[]{3,0,4,2,3,1,0,4,1,0,1,4},new[]{1,3,0,3,0,1,2,3,0,3,2,3},new[]{3,2,3,0,0,3,1,2,1,2,4,2,2,2,0},new[]{3,4,1,0,2,3,4,2,1},new[]{0,0,1,3,2,2,0,1,4},new[]{4,2,4,0,2,3,0,1,4,2,1,3},new[]{0,4,3,1,3,4},new[]{4,0,3,0,1,4},new[]{0,4,3,1,0,4,0,4,3},new[]{3,0,2,4,1,2},new[]{0,4,1,3,2,2},new[]{2,4,1}};Orders=new[]{2,1,2,2,2,4,3,3,0,1,4,3,1,2,4,0,4,1,4,0,1,4,1,3,2,1,0,4,0,3,3,4,0,2,1,0,3,0,4,2,3,1,2,3,0};SolutionIndices=new[]{1,4,0,7,6,9,11,27,33,52,88,2,3,8,5,73,70,74,76,69,15,101,103,72,10,71,77,12,75,123,122,125,120,13,124,14,16,107,20,17,82,83,86,100,121,78,79,104,105,110,80,85,102,22,24,28,84,99,106,109,26,29,112,116,118,114,35,38,81,130,129,131,23,128,40,42,126,108,21,127,19,32,37,25,111,115,18,113,119,30,34,43,41,87,89,117,132,31,36,134,48,47,94,39,44,46,45,49,51,50,61,57,58,133,64,63,65,96,95,53,54,66,60,62,59,67,97,56,92,98,68,90,93,91,55};AlternateSolutionIndices=new[]{12,14,16,9,11,0,6,27,52,33,88,15,13,10,17,82,83,86,81,5,69,107,101,78,79,85,80,1,2,8,70,103,20,23,4,7,71,84,130,131,91,127,105,110,126,3,75,73,76,128,77,109,100,104,72,106,108,102,22,24,26,28,29,112,116,118,129,74,124,120,122,125,19,114,42,121,99,21,123,47,35,32,37,25,111,115,18,113,119,43,45,49,38,117,133,44,46,132,48,41,87,134,40,94,50,31,36,51,53,30,39,57,66,68,67,95,96,89,34,61,54,64,60,56,63,65,62,97,59,92,98,58,93,90,55};}
    }
}
