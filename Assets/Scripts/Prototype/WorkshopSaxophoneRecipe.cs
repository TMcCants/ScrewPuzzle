using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopSaxophoneRecipe {
internal const string LevelId="music-room-005";
internal readonly string[] Names={"Upper Key Cups","Lower Key Cups","Upper Key Bank","Lower Key Bank","Bell","Body","Neck","Bow","Upper Linkage","Lower Linkage","Octave Saddle","Bell Brace","Palm Keys","Bow Spring"};
internal readonly int[] Counts={9,9,12,12,12,12,9,9,9,9,6,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopSaxophoneRecipe(){Colors=new[]{new[]{1,3,2,4,0,1,2,1,4},new[]{4,1,3,1,4,2,0,2,1},new[]{4,3,0,1,2,4,1,4,3,1,4,0},new[]{4,4,3,1,1,2,4,0,0,4,3,1},new[]{1,3,1,2,2,0,4,0,4,1,2,3},new[]{0,3,1,2,3,1,0,4,3,2,0,2},new[]{0,3,2,1,4,2,0,3,4},new[]{0,4,2,0,4,3,4,2,0},new[]{1,2,4,3,4,1,2,1,0},new[]{3,3,4,1,4,0,3,1,3},new[]{3,1,0,0,2,3},new[]{4,3,2,0,1,1},new[]{0,2,3,4,2,0},new[]{4,0,3,2,1,2}};Orders=new[]{1,4,1,4,2,0,3,4,1,1,0,2,0,0,3,2,2,4,3,1,3,4,3,2,2,0,1,4,1,4,2,3,0,4,0,4,1,3,3,0,1,2};SolutionIndices=new[]{3,8,0,5,7,4,1,2,6,21,18,23,24,27,25,28,20,29,19,26,22,86,84,89,91,88,92,85,87,90,48,47,42,44,51,45,49,43,50,46,111,66,72,54,60,53,52,110,113,109,112,68,71,57,108,70,67,73,69,74,102,104,107,106,103,105,55,61,58,62,63,116,65,56,59,115,118,117,64,114,119,9,13,14,10,12,17,15,11,16,30,31,36,35,39,32,40,37,33,34,41,38,95,97,77,98,93,76,79,75,94,99,101,96,80,81,78,83,82,120,100,121,124,123,122,125};AlternateSolutionIndices=new[]{10,12,9,17,13,11,15,14,16,33,34,30,31,36,41,35,37,38,32,40,39,76,79,81,75,77,80,78,96,42,44,83,82,123,121,124,122,125,120,100,98,47,49,51,93,95,94,99,45,46,52,111,68,66,97,101,43,53,48,50,112,110,109,108,113,69,67,73,71,70,72,74,102,106,107,2,104,105,103,0,5,3,6,7,1,8,4,21,22,24,18,23,19,57,65,63,20,29,25,28,26,27,85,86,92,88,84,87,54,61,64,89,90,91,55,58,62,56,59,116,60,114,117,115,118,119};}
} }
