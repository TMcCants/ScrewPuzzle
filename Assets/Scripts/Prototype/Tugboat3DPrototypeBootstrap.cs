using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class Tugboat3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.Tugboat;
        protected override string BoardTitle=>"TUGBOAT";
        protected override string WinTitle=>"TUGBOAT CLEARED!";
        protected override string BoardInstructions=>"Choose the wheelhouse roof or engine hatch\nExplore winch, fenders, rudder and propeller\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.55f,(Screen.width>Screen.height?6.1f:6.0f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.44f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopTugboatRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopTugboatRecipe().SolutionIndices:new WorkshopTugboatRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildTugboat(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
