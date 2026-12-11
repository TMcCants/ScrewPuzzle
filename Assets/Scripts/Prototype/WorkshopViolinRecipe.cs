using System.Linq;
namespace ScrewPuzzle {
 internal sealed class WorkshopViolinRecipe {
 internal const string LevelId="music-room-007";
 internal readonly string[] Names={"String Frame","Chin Rest","Tailpiece","Fingerboard","Bridge","Spruce Belly","Maple Back","Rib Garland","Neck","Pegbox Scroll","Bass Bar","Soundpost Bed"};
 internal readonly int[] Counts=Enumerable.Repeat(9,12).ToArray();
 internal readonly int[][] Colors=new int[12][];
 internal readonly int[] Orders,SolutionIndices;
 internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
 internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
 internal WorkshopViolinRecipe(){var orders=new System.Collections.Generic.List<int>();for(int f=0;f<12;f++){int a=f%5,b=(f+2)%5,c=(f+4)%5;Colors[f]=new[]{c,a,b,c,b,a,c,a,b};orders.AddRange(new[]{a,b,c});}Orders=orders.ToArray();SolutionIndices=Enumerable.Range(0,108).ToArray();}
 }
}
