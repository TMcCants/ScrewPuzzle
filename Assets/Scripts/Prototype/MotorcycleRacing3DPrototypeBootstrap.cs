using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class MotorcycleRacing3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.MotorcycleRacing;
protected override string BoardTitle=>"MOTORCYCLE RACING CABINET";
protected override string WinTitle=>"MOTORCYCLE RACING CABINET CLEARED!";
protected override string BoardInstructions=>"Choose the tank cover or rear service panel\nUncover the chassis, engine and race screen\nPlan your colors before filling overflow";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopMotorcycleRacingRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopMotorcycleRacingRecipe().SolutionIndices:new WorkshopMotorcycleRacingRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildMotorcycleRacing(out toy,out screws,out plates);
}}
