using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class Foosball3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.Foosball;
protected override string BoardTitle=>"FOOSBALL TABLE";
protected override string WinTitle=>"FOOSBALL TABLE CLEARED!";
protected override string BoardInstructions=>"Choose an end panel or side rail\nUncover rods, players and the pitch\nSave room for the colors coming next";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopFoosballRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopFoosballRecipe().SolutionIndices:new WorkshopFoosballRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildFoosball(out toy,out screws,out plates);
}}
