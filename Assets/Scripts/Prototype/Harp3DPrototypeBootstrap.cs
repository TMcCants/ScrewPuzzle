using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class Harp3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.Harp;
 protected override string BoardTitle=>"HARP";
 protected override string WinTitle=>"HARP CLEARED!";
 protected override string BoardInstructions=>"Choose the pillar or curved neck opening\nRelease strings and uncover the hidden action\nSwitch between assemblies to protect overflow";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,5.9f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopHarpRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopHarpRecipe().SolutionIndices:new WorkshopHarpRecipe().AlternateSolutionIndices;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildHarp(out toy,out screws,out plates);
 }
}
