using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class GrandPiano3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.GrandPiano;
        protected override string BoardTitle=>"GRAND PIANO";
        protected override string WinTitle=>"GRAND PIANO CLEARED!";
        protected override string BoardInstructions=>"Choose the lid or fallboard opening\nExplore strings, action, pedals and underside\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.8f,(Screen.width>Screen.height?5.9f:5.9f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.46f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopGrandPianoRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopGrandPianoRecipe().SolutionIndices:new WorkshopGrandPianoRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildGrandPiano(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
