using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public sealed class CountertopScale3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
protected override string BoardId=>ThreeDBoardProgress.CountertopScale;
protected override string BoardTitle=>"COUNTERTOP SCALE";
protected override string WinTitle=>"COUNTERTOP SCALE CLEARED!";
protected override string BoardInstructions=>"Choose the bowl or dial bezel\nUncover the spring and weighing mechanism\nPlan your colors and leave overflow space";
protected override float ModelVerticalOffset=>-180f;
protected override float MinimumViewHalfWidth=>Mathf.Max(3.3f,(Screen.width>Screen.height?5.7f:5.5f)*Screen.width/Mathf.Max(1,Screen.height));
protected override float ScrewVisualScale=>.44f;
protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopCountertopScaleRecipe().Orders,c=>(ScrewColorId)c);
protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopCountertopScaleRecipe().SolutionIndices:new WorkshopCountertopScaleRecipe().AlternateSolutionIndices;
private TextMesh[] labels;private Transform scaleRoot;
protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildCountertopScale(out toy,out screws,out plates);scaleRoot=toy;labels=toy.GetComponentsInChildren<TextMesh>();}
private void LateUpdate(){
 if(labels==null)return;var view=Camera.main;Physics.SyncTransforms();
 foreach(var label in labels)if(label!=null && label.font!=null){
  var renderer=label.GetComponent<Renderer>();renderer.sharedMaterial.mainTexture=label.font.material.mainTexture;
  renderer.enabled=WorkshopSurfaceTextVisibility.IsVisible(label.transform,view,scaleRoot);
 }
}
}}
