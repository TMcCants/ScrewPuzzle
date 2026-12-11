using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class DinerBooth3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.DinerBooth;
protected override string BoardTitle=>"DINER BOOTH";
protected override string WinTitle=>"DINER BOOTH CLEARED!";
protected override string BoardInstructions=>"Choose either seat cushion or the tabletop\nUncover frames, backs and table supports\nPlan your colors and leave overflow space";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopDinerBoothRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopDinerBoothRecipe().SolutionIndices:new WorkshopDinerBoothRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildDinerBooth(out toy,out screws,out plates);
}}
