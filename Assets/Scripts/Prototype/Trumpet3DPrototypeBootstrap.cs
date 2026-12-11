using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class Trumpet3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.Trumpet;
 protected override string BoardTitle=>"TRUMPET";
 protected override string WinTitle=>"TRUMPET CLEARED!";
 protected override string BoardInstructions=>"Choose the valve caps or leadpipe opening\nUncover pistons, slides and the bell bow\nPlan all five colors and protect your overflow";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,5.9f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopTrumpetRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopTrumpetRecipe().SolutionIndices:new WorkshopTrumpetRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildTrumpet(out toy,out screws,out plates);
 }
}
