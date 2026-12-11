using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopSailboatRecipe {
internal const string LevelId="seaside-workshop-001";
internal readonly string[] Names={"Cabin Roof","Foredeck Hatch","Cabin Interior","Hatch Well","Main Sail","Jib Sail","Mast and Boom","Cockpit","Hull","Keel","Rudder","Cabin Wiring","Bilge Pump","Deck Fittings","Rigging"};
internal readonly int[] Counts={12,12,12,12,9,9,9,9,9,9,9,6,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopSailboatRecipe(){Colors=new[]{new[]{4,3,2,0,0,1,4,4,4,3,0,0},new[]{4,0,0,4,3,1,2,3,0,4,4,0},new[]{0,3,3,4,1,2,2,1,3,4,0,3},new[]{3,0,1,2,3,4,0,3,1,2,4,3},new[]{4,3,2,0,4,1,2,0,4},new[]{4,2,3,1,3,0,4,2,1},new[]{2,1,0,2,1,2,1,2,4},new[]{0,1,2,4,3,1,3,0,2},new[]{3,3,3,2,1,0,2,0,1},new[]{1,4,2,1,3,0,1,3,1},new[]{4,2,0,3,0,4,3,2,0},new[]{0,1,0,4,2,0},new[]{1,2,3,1,4,2},new[]{1,4,2,1,4,3},new[]{2,4,2,1,1,3}};Orders=new[]{0,4,0,4,3,1,2,3,4,2,0,2,4,1,4,2,1,3,0,2,1,0,3,1,3,1,2,1,4,1,3,4,2,3,2,0,3,4,3,1,0,2,0,0,4};SolutionIndices=new[]{3,0,4,6,10,11,7,8,1,2,9,5,24,27,34,25,28,31,29,30,26,32,35,33,114,111,113,116,48,52,50,54,51,55,56,53,66,69,74,73,67,12,70,72,15,21,22,18,17,58,64,13,14,60,16,19,59,20,23,39,45,38,129,44,41,65,36,40,43,37,46,42,131,47,119,117,120,61,132,122,133,103,109,88,92,93,57,62,63,96,99,101,134,105,108,130,49,121,71,118,87,68,112,84,85,115,90,95,102,104,107,86,97,100,106,110,94,79,81,76,80,123,126,89,91,98,77,83,125,75,82,78,127,124,128};AlternateSolutionIndices=new[]{12,15,13,14,21,20,22,23,16,18,19,17,41,37,42,36,46,39,45,40,43,47,38,44,122,117,120,119,57,58,63,64,62,59,130,129,131,104,103,102,107,106,60,61,65,0,109,6,2,7,8,132,133,134,118,121,110,105,108,3,4,5,50,54,53,71,10,11,51,1,9,28,31,25,67,24,27,29,70,72,88,30,26,66,92,93,96,33,34,32,99,101,80,35,114,111,113,48,52,69,73,87,49,84,85,90,95,77,116,55,56,86,97,100,74,68,112,94,76,79,81,123,126,115,91,89,98,83,125,75,82,78,128,127,124};}
} }
