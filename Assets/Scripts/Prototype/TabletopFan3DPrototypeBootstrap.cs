using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class TabletopFan3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.TabletopFan;
protected override string BoardTitle=>"TABLETOP FAN";
protected override string WinTitle=>"TABLETOP FAN CLEARED!";
protected override string BoardInstructions=>"Choose the front guard or rear motor cap\nUncover blades, rotor and motor winding\nPlan your colors and leave overflow space";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.7f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopTabletopFanRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopTabletopFanRecipe().SolutionIndices:new WorkshopTabletopFanRecipe().AlternateSolutionIndices;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)=>BuildTabletopFan(out toy,out screws,out plates);
}}
