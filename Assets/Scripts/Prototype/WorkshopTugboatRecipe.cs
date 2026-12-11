using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopTugboatRecipe {
internal const string LevelId="seaside-workshop-005";
internal readonly string[] Names={"Wheelhouse Roof","Engine Hatch","Wheelhouse Interior","Engine Room","Wheelhouse Walls","Funnel","Hull","Working Deck","Tow Winch","Bow Fenders","Rudder","Cabin Wiring","Engine Wiring","Propeller","Deck Fittings"};
internal readonly int[] Counts={12,12,12,12,9,9,9,9,9,9,9,6,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopTugboatRecipe(){Colors=new[]{new[]{2,1,2,1,4,0,3,4,2,1,2,1},new[]{2,1,1,2,4,3,0,4,2,1,1,2},new[]{4,1,2,4,3,0,0,3,4,1,2,4},new[]{4,4,0,3,1,2,2,1,3,0,4,4},new[]{0,1,3,0,2,1,0,1,3},new[]{4,4,1,1,4,2,3,1,3},new[]{3,4,3,2,3,3,1,2,0},new[]{1,3,4,0,0,2,2,0,0},new[]{0,2,4,4,1,0,0,1,4},new[]{1,3,3,1,0,2,4,3,2},new[]{3,4,0,4,3,3,4,2,3},new[]{3,2,0,0,1,4},new[]{0,4,2,2,3,0},new[]{3,1,0,2,1,0},new[]{4,3,0,2,0,3}};Orders=new[]{1,2,1,2,4,0,3,4,4,0,3,3,3,2,2,1,0,3,4,4,2,1,0,4,4,0,0,2,3,2,0,4,1,1,3,1,2,0,1,2,3,4,3,0,1};SolutionIndices=new[]{0,2,1,8,3,9,10,11,5,6,4,7,26,25,34,24,29,30,28,31,27,32,33,35,116,113,114,111,112,115,48,50,56,53,55,57,63,65,16,17,52,51,62,12,15,20,54,59,60,64,18,13,130,134,94,19,86,87,92,129,99,23,85,132,14,21,22,39,44,38,45,84,36,37,46,47,95,89,90,131,133,97,103,105,41,42,98,100,102,106,101,109,104,125,126,108,128,77,78,40,43,121,118,119,117,120,122,88,91,49,58,61,107,110,93,96,83,127,123,124,80,81,76,79,73,69,75,82,66,68,70,71,67,72,74};AlternateSolutionIndices=new[]{12,15,13,20,14,21,23,22,17,16,19,18,41,40,42,36,38,45,39,44,37,46,47,43,118,117,122,119,120,121,103,104,102,106,107,110,105,109,125,94,95,100,126,127,128,98,101,93,96,97,99,66,68,70,71,67,74,69,72,4,0,2,1,3,5,7,6,8,10,9,48,57,86,87,92,129,77,51,54,84,89,90,131,11,24,27,26,28,34,31,29,30,32,25,52,62,35,33,113,115,116,111,112,114,50,53,55,56,59,60,63,65,64,85,88,132,91,49,58,133,83,61,130,134,108,123,124,73,76,78,80,81,75,79,82};}
} }
