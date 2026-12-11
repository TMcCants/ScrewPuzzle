using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopSubmarineRecipe {
internal const string LevelId="seaside-workshop-003";
internal readonly string[] Names={"Forward Hatch","Engine Hatch","Forward Interior","Engine Room","Conning Tower","Periscope","Bow Hull","Stern Hull","Port Ballast","Starboard Ballast","Tail Fins","Navigation Wiring","Engine Wiring","Propeller","Dive Planes"};
internal readonly int[] Counts={12,12,12,12,9,9,9,9,9,9,9,6,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopSubmarineRecipe(){Colors=new[]{new[]{0,3,3,0,4,1,2,4,0,3,3,0},new[]{0,3,3,0,4,1,2,4,3,0,0,3},new[]{4,1,0,4,2,3,3,2,4,0,1,4},new[]{4,1,0,4,2,3,3,2,4,1,0,4},new[]{2,3,4,3,1,4,3,1,0},new[]{2,2,1,1,0,1,3,1,0},new[]{4,1,2,1,0,3,2,2,2},new[]{1,2,3,4,1,2,2,0,1},new[]{2,1,2,3,3,4,1,1,0},new[]{1,3,4,4,1,3,4,1,2},new[]{2,3,1,3,0,4,0,2,0},new[]{0,1,0,0,3,4},new[]{2,0,4,4,3,2},new[]{0,2,1,4,2,4},new[]{1,2,0,2,3,4}};Orders=new[]{0,3,0,3,4,1,2,4,1,2,2,2,3,4,1,4,2,1,4,1,0,4,2,2,0,0,3,0,3,4,0,1,2,1,4,0,3,3,3,2,3,4,0,1,1};SolutionIndices=new[]{1,0,3,2,9,8,10,11,4,5,6,7,26,33,24,25,34,28,31,27,29,32,35,30,112,111,115,116,113,52,48,55,18,84,86,101,68,114,49,54,50,53,56,60,62,64,16,19,89,73,74,130,17,85,90,95,96,99,91,93,97,51,57,58,61,63,66,134,76,78,80,102,124,65,59,12,15,21,13,22,14,20,23,38,40,46,36,39,44,43,41,37,45,92,70,131,42,47,117,122,121,127,100,67,69,119,120,118,87,82,108,88,94,98,71,72,132,133,129,77,81,75,79,83,103,109,105,106,107,110,123,104,126,125,128};AlternateSolutionIndices=new[]{12,13,14,15,21,20,23,22,18,16,19,17,38,41,46,36,37,45,40,42,39,44,47,43,117,122,119,121,120,118,93,97,100,101,76,80,102,94,98,95,96,99,75,81,79,83,78,77,82,109,106,124,127,104,125,6,5,107,126,128,52,48,105,110,103,4,7,55,50,60,84,86,68,108,123,0,3,8,11,1,2,9,10,26,33,24,27,32,28,31,25,34,29,56,61,65,35,30,112,73,74,72,62,64,85,116,111,53,113,114,115,54,49,51,63,57,58,59,87,88,92,89,90,71,133,91,66,130,134,70,67,131,69,129,132};}
} }
