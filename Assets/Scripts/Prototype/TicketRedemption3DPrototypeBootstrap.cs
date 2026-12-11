using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class TicketRedemption3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.TicketRedemption;
protected override string BoardTitle=>"TICKET REDEMPTION COUNTER";
protected override string WinTitle=>"TICKET REDEMPTION COUNTER CLEARED!";
protected override string BoardInstructions=>"Open either display door or the rear service door\nUncover the prize shelves and ticket mechanism\nPlan your colors before filling overflow";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?6.2f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopTicketRedemptionRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopTicketRedemptionRecipe().SolutionIndices:new WorkshopTicketRedemptionRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildTicketRedemption(out toy,out screws,out plates);
}}
