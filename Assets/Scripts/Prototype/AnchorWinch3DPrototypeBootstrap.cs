using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class AnchorWinch3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.AnchorWinch;
 protected override string BoardTitle=>"ANCHOR WINCH";
 protected override string WinTitle=>"WINCH CLEARED!";
 protected override string BoardInstructions=>"Choose either drum to begin\nFree both drives before the coupling lock\nExplore the rear mounts and plan five colors";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(4.6f,6.4f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopAnchorWinchRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopAnchorWinchRecipe().SolutionIndices:new WorkshopAnchorWinchRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildAnchorWinch(out toy,out screws,out plates);
 }
}
