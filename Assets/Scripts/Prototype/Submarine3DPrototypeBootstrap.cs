using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class Submarine3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.Submarine;
        protected override string BoardTitle=>"SUBMARINE";
        protected override string WinTitle=>"SUBMARINE CLEARED!";
        protected override string BoardInstructions=>"Choose the forward or engine hatch\nExplore ballast, fins and hidden machinery\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.9f,(Screen.width>Screen.height?6.1f:6.0f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.44f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopSubmarineRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopSubmarineRecipe().SolutionIndices:new WorkshopSubmarineRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildSubmarine(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
