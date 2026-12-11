using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopAccordionRecipe {
internal const string LevelId="music-room-004";
internal readonly string[] Names={"Treble Grille","Bass Grille","Piano Keyboard","Bass Buttons","Treble Shell","Bass Shell","Front Bellows","Rear Bellows","Treble Reeds","Bass Reeds","Treble Valves","Bass Valves","Bellows Frame","Air Valve"};
internal readonly int[] Counts={12,12,12,12,12,12,9,9,9,9,6,6,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopAccordionRecipe(){Colors=new[]{new[]{1,0,3,3,4,0,4,3,0,0,2,3},new[]{0,3,4,4,1,3,0,3,0,3,0,2},new[]{1,0,0,1,1,0,4,1,1,4,3,2},new[]{2,2,0,1,2,2,0,1,2,2,4,0},new[]{1,3,2,4,2,1,2,4,3,3,4,3},new[]{1,0,2,1,3,2,2,4,1,3,4,1},new[]{0,4,1,0,4,0,2,4,0},new[]{3,4,1,4,3,4,0,1,2},new[]{2,1,3,0,4,3,0,1,2},new[]{1,0,3,2,3,0,4,2,1},new[]{3,1,4,3,2,4},new[]{3,4,1,3,4,2},new[]{2,1,3,0,1,2},new[]{3,0,2,0,2,1}};Orders=new[]{0,3,0,3,4,1,2,3,1,1,1,4,4,3,3,0,3,2,4,0,4,2,0,1,2,4,2,2,0,1,4,3,1,0,4,2,2,1,0,3,2,0,3,1};SolutionIndices=new[]{1,5,2,3,8,7,11,9,4,10,6,0,92,95,93,94,91,97,90,96,98,108,109,111,110,112,113,74,72,24,27,28,31,32,34,73,76,79,78,75,30,49,48,56,53,57,77,80,122,120,59,13,121,125,124,33,51,55,123,25,35,58,14,15,26,29,50,52,54,12,17,19,21,23,16,18,20,22,102,106,105,101,82,89,84,99,107,100,103,104,119,116,115,118,86,114,117,83,88,87,36,37,81,85,131,128,130,127,40,41,44,45,39,43,46,70,71,129,126,38,42,47,62,65,67,61,64,69,60,63,66,68};AlternateSolutionIndices=new[]{13,12,18,20,17,22,19,21,14,15,23,16,101,100,103,105,99,107,102,106,104,114,117,116,115,119,118,81,83,88,89,39,43,71,82,84,86,85,87,131,46,126,128,69,2,3,0,7,127,129,130,11,74,38,36,37,70,4,6,42,47,40,73,76,79,41,44,45,61,64,1,5,60,63,68,67,62,65,66,34,10,8,9,90,93,91,94,97,96,92,95,98,110,113,109,108,112,111,24,27,28,72,75,77,30,33,51,78,80,120,125,122,35,121,124,31,123,25,26,29,32,49,50,55,52,54,56,57,59,48,58,53};}
} }
