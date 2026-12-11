using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class MusicBox3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.MusicBox;
 protected override string BoardTitle=>"MUSIC BOX";
 protected override string WinTitle=>"MUSIC BOX CLEARED!";
 protected override string BoardInstructions=>"Choose the lid or front cabinet opening\nUncover the pinned cylinder, comb and winding train\nPlan across both mechanisms to release the clockwork bed";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(5.0f,5.9f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopMusicBoxRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopMusicBoxRecipe().SolutionIndices:new WorkshopMusicBoxRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildMusicBox(out toy,out screws,out plates);
 }
}
