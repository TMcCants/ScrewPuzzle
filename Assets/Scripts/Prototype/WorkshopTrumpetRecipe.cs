using System.Linq;
namespace ScrewPuzzle {
 internal sealed class WorkshopTrumpetRecipe {
 internal const string LevelId="music-room-008";
 internal readonly string[] Names={"Pearl Valve Buttons","Upper Valve Casings","Silver Mouthpiece","Leadpipe","Main Tuning Slide","Flared Bell","Lower Valve Block","Valve Slides","Bell Return Bow","Piston Bank","Water Key","Bell Brace"};
 internal readonly int[] Counts={9,9,6,9,9,15,15,15,9,15,6,9};
 internal readonly int[][] Colors;
 internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
 internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
 internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
 internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
 internal WorkshopTrumpetRecipe(){Colors=new[]{new[]{2,4,1,1,0,3,0,3,1},new[]{1,0,3,0,3,2,3,2,0},new[]{4,0,2,3,2,0},new[]{1,2,0,1,4,3,0,1,3},new[]{4,0,4,3,4,4,4,0,1},new[]{4,1,2,2,3,1,4,1,1,1,4,2,4,4,4},new[]{4,0,3,1,2,2,4,0,3,2,3,1,2,3,1},new[]{3,2,4,3,0,2,0,1,2,3,3,0,1,2,3},new[]{1,2,3,1,0,3,1,3,1},new[]{4,3,1,2,0,4,0,1,3,0,1,3,2,1,0},new[]{1,4,2,2,0,3},new[]{4,3,2,4,0,4,0,2,4}};Orders=new[]{1,3,1,3,0,4,2,0,3,0,1,1,4,0,1,3,1,0,4,0,3,4,2,1,0,3,2,3,2,4,3,4,4,0,3,2,2,2,2,1,4,1};SolutionIndices=new[]{2,5,3,8,7,1,0,4,6,24,29,32,27,31,26,28,25,30,21,18,20,19,23,22,11,13,15,10,12,17,9,14,16,36,41,33,43,35,37,34,40,38,47,49,50,51,68,60,59,58,65,79,72,64,76,84,78,39,42,44,71,46,67,70,48,52,54,45,53,55,111,87,90,91,121,123,75,81,82,56,62,69,86,89,92,61,57,63,66,100,102,97,107,104,96,101,105,110,98,108,103,112,74,117,116,94,118,99,109,106,115,113,114,73,77,83,85,80,88,93,95,119,124,120,122,125};AlternateSolutionIndices=new[]{24,29,27,32,31,26,30,28,25,2,5,3,8,4,7,1,0,6,33,36,34,40,35,11,41,37,38,13,14,10,15,12,17,39,9,21,60,16,19,23,20,22,58,71,68,111,67,70,59,79,84,43,64,76,78,18,57,61,47,49,50,65,72,75,63,112,74,62,69,66,98,109,100,102,103,105,97,104,107,110,96,101,108,116,81,82,99,106,115,113,114,83,86,73,42,48,52,54,55,56,46,92,91,121,117,94,89,118,77,80,85,44,45,53,51,88,87,90,119,124,93,95,120,122,125,123};}
} }
