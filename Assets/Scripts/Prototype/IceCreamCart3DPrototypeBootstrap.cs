using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class IceCreamCart3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.IceCreamCart;
protected override string BoardTitle=>"ICE CREAM CART";
protected override string WinTitle=>"ICE CREAM CART CLEARED!";
protected override string BoardInstructions=>"Choose either freezer lid or the service hatch\nUncover tubs, cold liner and compressor\nPlan your colors and leave overflow space";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopIceCreamCartRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopIceCreamCartRecipe().SolutionIndices:new WorkshopIceCreamCartRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildIceCreamCart(out toy,out screws,out plates);
}}
