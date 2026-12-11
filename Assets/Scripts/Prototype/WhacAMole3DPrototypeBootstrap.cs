using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class WhacAMole3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.WhacAMole;
protected override string BoardTitle=>"WHAC-A-MOLE";
protected override string WinTitle=>"WHAC-A-MOLE CLEARED!";
protected override string BoardInstructions=>"Choose the front or rear service door\nUncover the mole tray, cams and cabinet\nKeep space for your next tray colors";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(WorkshopWhac150Layout.UsesLayout(LayoutSeed)?new WorkshopWhac150Recipe().Orders:new WorkshopWhacAMoleRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>WorkshopWhac150Layout.UsesLayout(LayoutSeed)?(LayoutSeed%2==0?new WorkshopWhac150Recipe().SolutionIndices:new WorkshopWhac150Recipe().AlternateSolutionIndices):(LayoutSeed%2==0?new WorkshopWhacAMoleRecipe().SolutionIndices:new WorkshopWhacAMoleRecipe().AlternateSolutionIndices);
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){if(WorkshopWhac150Layout.UsesLayout(LayoutSeed))BuildWhac150(out toy,out screws,out plates);else BuildWhacAMole(out toy,out screws,out plates);}
}}
