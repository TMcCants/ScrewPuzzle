using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class DrumKit3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.DrumKit;
        protected override string BoardTitle=>"DRUM KIT";
        protected override string WinTitle=>"DRUM KIT CLEARED!";
        protected override string BoardInstructions=>"Choose a drum and explore its inner mounts\nCheck the rear bass head, cymbals and kick pedal\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(4.2f,(Screen.width>Screen.height?5.8f:5.8f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.48f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopDrumKitRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopDrumKitRecipe().SolutionIndices:new WorkshopDrumKitRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildDrumKit(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
