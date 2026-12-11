using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class Clarinet3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.Clarinet;
 protected override string BoardTitle=>"CLARINET";
 protected override string WinTitle=>"CLARINET CLEARED!";
 protected override string BoardInstructions=>"Choose the upper or lower key opening\nTurn the clarinet to release the ebony bore\nUncover the shared register action and springs";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,5.9f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopClarinetRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopClarinetRecipe().SolutionIndices:new WorkshopClarinetRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildClarinet(out toy,out screws,out plates);
 }
}
