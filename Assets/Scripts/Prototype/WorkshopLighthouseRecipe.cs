using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopLighthouseRecipe {
internal const string LevelId="seaside-workshop-002";
internal readonly string[] Names={"Lantern Cap","Cottage Roof","Beacon Assembly","Cottage Interior","Lantern Frame","Upper Tower","Lower Tower","Balcony","Cottage Walls","Foundation","Entry Steps","Beacon Wiring","Cottage Mechanism","Fog Horn","Power Cabinet"};
internal readonly int[] Counts={12,12,12,12,9,9,9,9,9,9,9,6,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopLighthouseRecipe(){Colors=new[]{new[]{4,2,1,4,2,4,0,4,2,3,3,2},new[]{4,2,1,2,3,2,3,4,0,4,2,4},new[]{3,1,3,2,3,0,3,4,0,4,1,2},new[]{2,0,3,3,3,1,2,4,0,4,3,1},new[]{0,4,3,0,0,2,2,0,3},new[]{2,3,0,0,4,1,4,1,4},new[]{4,2,1,0,0,2,4,1,3},new[]{1,4,1,0,4,1,2,1,0},new[]{1,1,2,1,0,4,1,2,0},new[]{3,2,3,0,3,4,3,2,0},new[]{1,3,0,0,2,4,3,1,1},new[]{4,0,3,4,2,3},new[]{4,2,0,2,0,1},new[]{2,0,3,3,1,1},new[]{1,3,4,1,0,1}};Orders=new[]{2,4,2,4,3,0,1,3,4,1,3,0,2,4,2,4,3,2,2,0,0,0,4,3,2,1,2,4,1,0,0,1,4,4,0,3,1,0,3,3,1,2,1,3,1};SolutionIndices=new[]{1,4,0,3,8,5,11,7,9,10,6,2,31,33,24,29,27,32,25,34,26,28,35,30,111,114,113,115,116,112,75,77,76,80,78,83,81,82,79,50,53,54,49,52,55,48,61,63,65,57,13,56,58,12,16,15,17,22,51,59,60,62,64,20,19,86,88,92,21,23,18,14,36,38,42,39,37,43,41,91,106,123,45,44,89,47,40,46,119,118,120,121,117,122,70,104,84,85,87,90,71,66,72,107,105,133,131,124,74,68,73,102,108,103,96,101,98,109,110,130,125,126,93,129,132,134,69,127,128,67,94,100,95,97,99};AlternateSolutionIndices=new[]{13,12,19,15,21,17,22,23,16,14,18,20,36,43,42,38,37,45,41,47,39,40,44,46,117,122,118,119,120,121,84,89,85,66,88,86,92,91,87,90,72,74,107,103,0,71,73,106,9,3,10,5,7,1,4,8,11,81,50,56,70,68,104,105,6,78,83,52,53,76,79,49,55,57,58,130,125,102,2,27,35,31,33,25,61,29,32,24,26,34,59,60,133,123,124,28,30,115,75,111,114,63,65,131,98,112,94,113,116,77,80,82,109,48,51,108,110,54,62,126,93,64,129,132,134,69,96,101,127,128,67,95,97,99,100};}
} }
