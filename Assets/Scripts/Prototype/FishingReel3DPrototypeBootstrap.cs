using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class FishingReel3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.FishingReel;
 protected override string BoardTitle=>"FISHING REEL";
 protected override string WinTitle=>"REEL CLEARED!";
 protected override string BoardInstructions=>"Choose the spool or crank housing\nUncover the gears before releasing the body\nPlan five colors and keep overflow available";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(4.3f,6.4f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopFishingReelRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopFishingReelRecipe().SolutionIndices:new WorkshopFishingReelRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildFishingReel(out toy,out screws,out plates);
 }
}
