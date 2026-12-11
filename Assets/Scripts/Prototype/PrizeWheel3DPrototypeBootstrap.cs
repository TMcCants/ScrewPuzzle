using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class PrizeWheel3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.PrizeWheel;
protected override string BoardTitle=>"PRIZE WHEEL";
protected override string WinTitle=>"PRIZE WHEEL CLEARED!";
protected override string BoardInstructions=>"Open the prize console or rear service door\nUncover the wheel, hub and spindle\nPlan the next colors before filling overflow";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?7.0f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopPrizeWheelRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopPrizeWheelRecipe().SolutionIndices:new WorkshopPrizeWheelRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildPrizeWheel(out toy,out screws,out plates);
}}
