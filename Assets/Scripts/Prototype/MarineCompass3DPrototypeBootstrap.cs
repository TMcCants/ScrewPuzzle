using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
 public sealed class MarineCompass3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
 protected override string BoardId=>ThreeDBoardProgress.MarineCompass;
 protected override string BoardTitle=>"MARINE COMPASS";
 protected override string WinTitle=>"COMPASS CLEARED!";
 protected override string BoardInstructions=>"Open the hood or rear service cover\nExplore the gimbals and side locking cradle\nFinish underneath and plan five colors";
 protected override float ModelVerticalOffset=>-180f;
 protected override float MinimumViewHalfWidth=>Mathf.Max(4.6f,6.4f*Screen.width/Mathf.Max(1,Screen.height));
 protected override float ScrewVisualScale=>.46f;
 protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopMarineCompassRecipe().Orders,c=>(ScrewColorId)c);
 protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopMarineCompassRecipe().SolutionIndices:new WorkshopMarineCompassRecipe().AlternateSolutionIndices;
 private TextMesh[] labels;
 protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildMarineCompass(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
 private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
 }
}
