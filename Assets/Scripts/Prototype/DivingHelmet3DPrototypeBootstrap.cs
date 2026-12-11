using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class DivingHelmet3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.DivingHelmet;
        protected override string BoardTitle=>"DIVING HELMET";
        protected override string WinTitle=>"DIVING HELMET CLEARED!";
        protected override string BoardInstructions=>"Choose the front window or rear cover\nExplore air valves, collar and inner mechanisms\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.4f,(Screen.width>Screen.height?6.1f:5.65f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.44f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopDivingHelmetRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopDivingHelmetRecipe().SolutionIndices:new WorkshopDivingHelmetRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildDivingHelmet(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
