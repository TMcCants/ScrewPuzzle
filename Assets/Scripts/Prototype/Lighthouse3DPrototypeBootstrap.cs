using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class Lighthouse3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.Lighthouse;
        protected override string BoardTitle=>"LIGHTHOUSE";
        protected override string WinTitle=>"LIGHTHOUSE CLEARED!";
        protected override string BoardInstructions=>"Choose the lantern cap or cottage roof\nExplore the beacon, tower and mechanisms\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?6.1f:6.0f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.44f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopLighthouseRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopLighthouseRecipe().SolutionIndices:new WorkshopLighthouseRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildLighthouse(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
