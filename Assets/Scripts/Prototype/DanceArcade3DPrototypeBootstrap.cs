using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class DanceArcade3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.DanceArcade;
protected override string BoardTitle=>"DANCE ARCADE MACHINE";
protected override string WinTitle=>"DANCE ARCADE MACHINE CLEARED!";
protected override string BoardInstructions=>"Choose either dance platform or the screen frame\nUncover sensors, speakers and service panels\nKeep space for your next tray colors";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopDanceArcadeRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopDanceArcadeRecipe().SolutionIndices:new WorkshopDanceArcadeRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildDanceArcade(out toy,out screws,out plates);
}}
