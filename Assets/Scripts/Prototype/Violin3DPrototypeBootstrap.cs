using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class Violin3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.Violin;
 protected override string BoardTitle=>"VIOLIN";
 protected override string WinTitle=>"VIOLIN CLEARED!";
 protected override string BoardInstructions=>"Release strings and ebony fittings\nExplore the spruce belly and maple back\nReveal the bass bar and soundpost";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,5.9f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopViolinRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>new WorkshopViolinRecipe().SolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildViolin(out toy,out screws,out plates);
 }
}
