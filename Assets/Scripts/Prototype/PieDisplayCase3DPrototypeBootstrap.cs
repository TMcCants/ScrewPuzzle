using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class PieDisplayCase3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.PieDisplayCase;
protected override string BoardTitle=>"PIE DISPLAY CASE";
protected override string WinTitle=>"PIE DISPLAY CASE CLEARED!";
protected override string BoardInstructions=>"Choose the glass doors or rear service panel\nUncover pie trays, shelves and the drawer\nPlan your colors and leave overflow space";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopPieDisplayCaseRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopPieDisplayCaseRecipe().SolutionIndices:new WorkshopPieDisplayCaseRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildPieDisplayCase(out toy,out screws,out plates);
}}
