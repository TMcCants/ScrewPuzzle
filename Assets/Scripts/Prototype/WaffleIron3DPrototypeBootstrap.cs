using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class WaffleIron3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.WaffleIron;
 protected override string BoardTitle=>"WAFFLE IRON";
 protected override string WinTitle=>"WAFFLE IRON CLEARED!";
 protected override string BoardInstructions=>"Explore the lid, plates and underside\nUncover the heating beds and rear hinge\nPlan your colors and leave overflow space";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(3.7f,(Screen.width>Screen.height?5.7f:5.5f)*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.44f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopWaffleIronRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopWaffleIronRecipe().SolutionIndices:new WorkshopWaffleIronRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildWaffleIron(out toy,out screws,out plates);
 }
}


