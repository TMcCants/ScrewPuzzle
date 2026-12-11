using System;
using System.Linq;
namespace ScrewPuzzle {
    internal sealed class WorkshopRecordPlayerRecipe {
        internal const string LevelId="music-room-001";
        internal readonly string[] Names={"Control Fascia","Vinyl Platter","Tonearm Mount","Dust Lid","Left Speaker","Right Speaker","Motor Drive","Amplifier","Tonearm Circuit","Rear Connections","Walnut Cabinet","Speed Deck"};
        internal readonly int[] Counts={9,12,6,12,9,9,12,9,6,9,18,9};
        internal readonly int[][] Colors;
        internal readonly int[] Orders;
        internal readonly int[] SolutionIndices;
        internal string[] FlatNames=>Names.SelectMany((name,f)=>Enumerable.Range(0,Counts[f]).Select(n=>name+" "+n)).ToArray();
        internal string[] Solution=>SolutionIndices.Select(i=>FlatNames[i]).ToArray();
        internal WorkshopRecordPlayerRecipe(){Colors=new[]{new[]{4,1,1,2,3,3,4,0,4},new[]{3,0,2,4,1,4,2,3,0,1,0,2},new[]{2,0,2,4,2,3},new[]{0,0,3,2,2,0,3,0,2,4,4,1},new[]{1,2,4,4,2,3,3,0,2},new[]{3,4,4,3,0,1,3,2,2},new[]{1,2,1,3,1,4,1,4,1,0,1,3},new[]{1,4,1,1,3,1,2,1,0},new[]{0,1,3,4,1,1},new[]{0,3,0,4,3,2,0,1,4},new[]{3,4,3,0,3,4,2,4,0,4,2,0,0,0,2,3,1,2},new[]{2,3,4,1,2,4,0,3,0}};Orders=new[]{1,4,1,1,1,3,0,2,4,4,4,0,3,2,4,3,3,4,2,4,2,0,3,4,1,3,0,2,0,1,2,3,2,1,0,0,2,3,1,0};SolutionIndices=new[]{1,0,2,6,8,114,18,39,53,91,109,3,4,5,7,69,71,73,77,72,74,75,21,70,24,22,113,116,12,14,41,42,117,119,10,26,112,118,23,25,111,49,50,87,9,16,44,45,48,51,92,94,98,115,11,15,81,100,102,20,40,43,17,19,78,80,54,85,76,13,62,64,36,57,60,68,88,66,46,52,58,47,55,84,86,90,59,61,63,56,89,99,93,95,97,103,107,110,65,67,79,96,101,104,105,106,27,30,31,35,108,29,33,82,83,38,28,32,37,34};}
    }
}
