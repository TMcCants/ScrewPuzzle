using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class ShipsWheel3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.ShipsWheel;
 protected override string BoardTitle=>"SHIP’S WHEEL";
 protected override string WinTitle=>"WHEEL CLEARED!";
 protected override string BoardInstructions=>"Start at the front hub or rear service cover\nExplore both faces of the steering mechanism\nPlan five colors and keep overflow available";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(4.6f,6.4f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopShipsWheelRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopShipsWheelRecipe().SolutionIndices:new WorkshopShipsWheelRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildShipsWheel(out toy,out screws,out plates);
 }
}
