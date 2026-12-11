using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopTreasureChestRecipe {
internal const string LevelId="seaside-workshop-006";
internal readonly string[] Names={"Arched Lid","Front Lock Plate","Upper Compartment","Lock Chamber","Front Panel","Rear Panel","Left Panel","Right Panel","Base","Left Handle","Right Handle","Hidden Compartment","Lock Mechanism","Hinges","Feet"};
internal readonly int[] Counts={12,12,12,12,9,9,9,9,9,9,9,6,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopTreasureChestRecipe(){Colors=new[]{new[]{2,4,3,4,0,2,4,3,3,4,3,1},new[]{3,4,2,3,2,0,1,4,4,3,3,4},new[]{3,0,3,0,2,4,2,1,1,2,4,2},new[]{4,2,2,3,1,0,0,1,2,3,4,2},new[]{4,1,0,0,4,1,1,0,2},new[]{0,3,4,4,0,1,1,4,0},new[]{0,3,2,4,3,1,3,2,4},new[]{2,1,3,1,4,2,2,3,0},new[]{3,1,2,0,2,1,1,0,2},new[]{4,0,1,4,3,1,4,2,1},new[]{4,1,0,3,2,0,3,2,0},new[]{0,1,4,4,2,0},new[]{1,4,3,3,3,0},new[]{2,1,0,1,1,3},new[]{2,0,0,3,0,1}};Orders=new[]{3,4,3,4,2,0,1,2,4,2,2,2,3,4,0,2,3,1,2,1,1,0,1,3,3,0,0,4,0,4,3,1,0,1,1,3,3,0,2,1,4,4,2,4,0};SolutionIndices=new[]{2,7,1,8,3,10,6,9,0,5,4,11,24,29,34,28,25,27,31,32,30,33,35,26,113,115,114,111,112,116,13,14,16,19,123,100,68,12,15,21,20,23,17,22,18,37,38,44,39,47,45,40,36,41,42,46,73,106,109,43,117,124,126,127,62,122,121,118,95,98,101,119,120,128,125,58,97,57,65,61,59,94,66,60,64,63,104,107,110,93,96,99,72,67,70,71,69,103,75,83,80,78,50,49,53,51,105,108,77,82,54,132,134,85,55,130,131,81,56,129,89,84,74,102,76,79,48,52,133,88,86,92,87,90,91};AlternateSolutionIndices=new[]{12,15,13,21,19,22,20,23,18,14,17,16,36,46,37,41,42,40,43,38,44,39,45,47,118,119,122,120,117,48,52,56,100,68,73,106,109,49,50,97,93,96,99,51,55,53,75,80,81,72,105,108,54,95,94,0,5,123,98,101,71,67,69,103,66,70,74,78,11,124,104,102,77,82,2,7,107,110,83,79,4,125,76,1,3,57,61,129,130,8,10,6,9,28,30,24,25,27,31,32,29,26,126,127,62,131,33,128,58,63,132,134,85,65,133,84,87,35,34,115,112,121,113,114,111,116,59,60,90,88,86,92,64,89,91};}
} }
