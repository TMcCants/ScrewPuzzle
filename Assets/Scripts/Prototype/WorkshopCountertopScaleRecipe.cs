using System.Linq;
namespace ScrewPuzzle {internal sealed class WorkshopCountertopScaleRecipe {
internal const string LevelId="retro-diner-008";
internal readonly string[] Names={"Dial Bezel","Weighing Bowl","Dial Face","Weigh Platform","Spring Bed","Front Enamel Shell","Rear Service Cover","Mechanism Chassis","Left Side Panel","Right Side Panel","Base and Feet"};
internal readonly int[] Counts={12,12,9,9,9,9,9,9,9,9,9};
internal readonly int[][] Colors;
internal readonly int[] Orders,SolutionIndices,AlternateSolutionIndices;
internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();internal string[] AlternateSolution=>AlternateSolutionIndices.Select(i=>FlatNames[i]).ToArray();
internal WorkshopCountertopScaleRecipe(){Colors=new[]{new[]{2,4,1,3,2,1,0,2,1,4,2,1},new[]{0,1,2,1,4,2,1,2,4,1,2,3},new[]{3,1,2,4,1,2,0,3,0},new[]{1,0,2,0,1,4,3,2,3},new[]{4,2,4,3,0,2,0,2,1},new[]{0,3,4,3,4,4,4,2,4},new[]{3,1,2,2,3,3,3,4,0},new[]{0,1,4,4,0,0,3,4,1},new[]{3,1,3,0,4,0,3,1,3},new[]{0,1,0,3,4,3,0,2,0},new[]{2,4,2,0,3,1,1,0,4}};Orders=new[]{1,2,1,2,4,0,3,4,1,3,0,4,0,2,4,3,1,0,1,3,0,4,1,0,3,3,4,2,2,2,0,1,4,2,3};SolutionIndices=new[]{0,4,7,2,5,8,10,11,1,9,3,6,26,25,29,27,30,32,31,24,28,53,56,55,54,52,58,57,59,51,13,23,15,18,16,12,14,17,21,68,20,19,22,38,34,36,35,67,39,41,60,33,37,40,46,48,81,50,61,79,45,64,65,83,87,89,42,44,82,85,88,93,95,99,101,66,78,80,84,86,90,91,103,43,47,49,62,63,71,69,76,77,70,73,74,72,75,94,92,97,104,96,102,100,98};AlternateSolutionIndices=new[]{13,14,17,19,15,18,21,22,16,12,23,20,33,37,38,34,36,39,41,35,40,42,50,44,43,47,45,46,2,1,49,5,48,3,6,9,0,31,30,32,53,56,4,7,8,51,54,57,59,60,64,11,10,25,27,28,61,68,79,24,52,65,81,83,87,55,67,82,85,89,88,93,95,101,66,78,80,84,86,90,91,97,99,103,26,29,58,62,63,69,71,77,73,70,74,72,76,75,94,92,104,96,98,100,102};}
} }
