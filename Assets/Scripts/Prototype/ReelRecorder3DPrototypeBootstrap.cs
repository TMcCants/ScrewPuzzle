using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class ReelRecorder3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.ReelRecorder;
 protected override string BoardTitle=>"REEL-TO-REEL";
 protected override string WinTitle=>"RECORDER CLEARED!";
 protected override string BoardInstructions=>"Choose either reel opening\nUncover both drive chains to release the tape transport\nPlan five colors and keep overflow available";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(4.3f,6.4f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopReelRecorderRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopReelRecorderRecipe().SolutionIndices:new WorkshopReelRecorderRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildReelRecorder(out toy,out screws,out plates);
 }
}
