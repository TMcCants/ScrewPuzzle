using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopDivingHelmetRecipe {
internal const string LevelId="seaside-workshop-004";
internal readonly string[] Names={"Front Window","Rear Service Cover","Breathing Chamber","Rear Valve Bed","Crown Shell","Left Window","Right Window","Neck Collar","Shoulder Plate","Air Inlet","Exhaust Valve","Breathing Mechanism","Rear Plumbing","Side Couplings","Collar Clamps"};
internal readonly int[] Counts={12,12,12,12,9,9,9,9,9,9,9,6,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopDivingHelmetRecipe(){Colors=new[]{new[]{3,4,1,4,1,0,4,2,1,4,3,1},new[]{4,1,0,4,1,4,3,1,4,1,3,2},new[]{3,4,3,0,3,1,3,2,1,2,4,0},new[]{3,0,3,1,3,4,3,2,4,2,0,1},new[]{0,3,1,0,2,2,4,3,4},new[]{0,3,2,0,3,1,0,3,4},new[]{2,1,4,2,3,0,1,3,0},new[]{1,0,4,1,4,1,0,4,2},new[]{0,4,0,0,1,3,2,2,2},new[]{2,4,2,1,0,4,2,1,2},new[]{3,4,1,0,2,2,1,3,3},new[]{2,1,0,3,1,4},new[]{2,0,3,1,0,4},new[]{0,3,0,4,0,2},new[]{0,2,2,3,4,2}};Orders=new[]{1,4,1,4,3,0,2,3,3,4,2,4,1,3,3,3,4,1,0,0,0,1,2,2,2,3,0,1,1,2,2,2,3,3,4,1,0,1,0,4,0,0,4,2,4};SolutionIndices=new[]{1,2,3,6,4,8,9,11,0,5,10,7,25,29,32,24,27,35,31,33,26,28,34,30,114,116,111,112,113,49,115,54,56,52,55,53,50,48,51,94,98,97,65,58,61,102,109,110,70,103,73,18,12,15,96,100,62,93,95,99,101,57,60,63,64,104,108,105,72,59,106,107,66,69,71,74,67,68,14,22,13,16,76,19,21,23,17,20,36,39,43,38,45,37,83,128,130,40,42,124,132,131,134,90,47,46,41,44,120,119,75,118,122,121,78,80,89,117,81,123,79,77,82,125,127,129,84,86,88,126,133,91,92,85,87};AlternateSolutionIndices=new[]{12,13,15,16,17,19,20,21,14,23,18,22,41,39,47,36,37,46,43,45,44,38,40,42,119,122,118,121,120,117,102,109,106,103,107,105,94,104,108,110,68,70,73,71,98,58,65,61,0,1,3,6,72,67,96,74,66,69,97,93,95,57,60,10,5,100,62,2,99,101,64,59,63,7,4,8,11,49,55,52,9,24,26,27,29,32,35,31,33,25,28,30,53,50,128,130,131,34,114,111,116,124,132,134,90,112,115,113,48,54,89,51,56,75,78,80,76,81,79,123,82,83,77,125,127,129,84,86,87,126,133,92,91,88,85};}
} }
