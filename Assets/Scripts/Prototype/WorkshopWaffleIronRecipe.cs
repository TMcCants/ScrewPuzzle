using System.Linq;
namespace ScrewPuzzle { internal sealed class WorkshopWaffleIronRecipe {
internal const string LevelId="retro-diner-007";
internal readonly string[] Names={"Upper Shell","Control Panel","Upper Waffle Plate","Lower Waffle Plate","Upper Heating Bed","Lower Heating Bed","Lower Housing","Rear Hinge","Handle","Feet"};
internal readonly int[] Counts={12,9,12,9,9,9,9,9,6,6};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopWaffleIronRecipe(){Colors=new[]{new[]{3,1,3,4,4,4,2,3,0,3,4,2},new[]{4,0,2,1,2,4,3,4,3},new[]{2,3,4,2,3,1,2,0,2,0,1,4},new[]{3,4,0,2,1,3,0,4,1},new[]{4,0,2,0,1,4,4,1,0},new[]{1,1,0,4,1,1,3,0,2},new[]{2,4,2,0,4,3,3,2,0},new[]{0,3,1,1,2,3,2,3,4},new[]{0,3,1,2,1,0},new[]{1,2,3,0,0,1}};Orders=new[]{3,4,3,4,2,0,1,2,4,0,0,1,3,2,4,4,2,3,2,1,1,1,1,3,0,3,4,0,0,2};SolutionIndices=new[]{0,2,7,3,4,9,5,10,1,6,8,11,22,25,21,28,30,23,26,31,24,27,29,32,42,48,43,50,45,47,46,49,44,15,18,20,13,14,12,16,33,17,19,35,34,36,37,38,58,59,57,81,79,78,83,80,73,75,77,61,82,41,40,39,51,55,56,52,71,72,60,70,74,76,54,53,69,65,86,84,89,64,63,62,67,87,88,85,68,66};AlternateSolutionIndices=new[]{12,18,17,19,20,13,14,16,15,33,38,34,57,3,0,36,35,37,58,59,1,6,4,5,10,11,8,2,7,9,23,28,30,21,50,26,31,49,24,27,32,22,29,25,48,43,45,42,44,47,46,81,79,78,83,80,77,73,75,60,82,40,41,39,51,55,56,52,53,71,70,74,72,76,54,69,65,63,86,84,89,61,64,62,67,87,88,85,68,66};}
} }
