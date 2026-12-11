using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopGrandPianoRecipe {
internal const string LevelId="music-room-006";
internal readonly string[] Names={"Grand Lid","Fallboard","Harp Frame","Key Action","Rim Case","Keyboard","Bass Strings","Treble Strings","Hammer Rail","Pedal Lyre","Front Legs","Rear Leg","Damper Rail","Pedal Trapwork","Soundboard"};
internal readonly int[] Counts={12,12,12,12,12,12,9,9,9,9,9,9,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopGrandPianoRecipe(){Colors=new[]{new[]{2,3,4,2,3,2,3,1,0,3,2,4},new[]{2,3,2,3,4,1,0,2,3,2,3,4},new[]{4,2,0,0,4,3,2,3,4,1,4,1},new[]{1,2,4,1,4,0,3,0,3,4,2,4},new[]{0,2,0,1,0,1,4,4,3,4,0,2},new[]{0,2,0,4,2,1,4,1,3,1,0,4},new[]{2,1,0,3,2,1,2,3,1},new[]{4,1,0,3,2,3,0,1,3},new[]{3,3,1,0,0,3,1,1,2},new[]{0,4,1,1,2,0,0,4,1},new[]{2,3,1,1,3,0,0,3,4},new[]{4,0,2,2,3,0,3,0,1},new[]{0,2,4,3,1,0},new[]{2,3,4,0,1,1},new[]{1,0,1,4,3,4}};Orders=new[]{2,3,2,3,4,0,1,4,1,2,4,0,3,1,2,3,0,0,2,1,4,1,3,4,4,0,3,0,2,1,0,2,4,4,1,2,3,0,1,1,0,3,0,3,2,1,4,3};SolutionIndices=new[]{1,4,0,6,3,5,10,9,8,7,2,11,25,30,24,29,26,27,33,35,28,32,31,34,72,76,78,73,77,80,74,75,79,83,87,86,82,88,81,85,89,84,143,141,138,142,139,140,49,59,48,50,52,58,51,53,57,113,116,108,109,112,110,114,119,117,111,115,125,120,121,118,122,16,23,63,123,124,13,18,12,14,19,17,60,15,20,22,21,55,36,39,38,40,37,43,46,41,45,47,42,66,62,65,67,69,61,64,71,103,44,93,94,96,95,70,97,98,101,100,102,106,99,104,105,68,54,56,92,107,90,91,126,131,127,129,130,132,128,136,135,134,133,137};AlternateSolutionIndices=new[]{12,13,14,19,15,20,21,22,18,16,17,23,37,42,44,38,41,46,36,39,40,45,47,65,60,61,67,64,69,63,66,71,62,70,68,103,99,101,102,107,104,105,100,106,132,133,0,1,4,3,135,134,136,8,6,9,5,10,48,50,137,7,2,11,43,96,97,98,95,93,29,31,94,24,28,32,34,33,26,27,25,35,30,75,74,72,73,77,79,76,78,80,84,83,87,85,81,82,88,86,139,54,55,57,89,141,143,142,138,140,52,49,58,59,51,53,108,56,92,90,91,126,130,131,128,127,129,113,114,109,112,116,110,111,119,118,122,120,115,125,117,121,123,124};}
} }
