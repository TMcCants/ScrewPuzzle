using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class Guitar3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.ElectricGuitar;
        protected override string BoardTitle=>"ELECTRIC GUITAR";
        protected override string WinTitle=>"GUITAR CLEARED!";
        protected override string BoardInstructions=>"Explore both sides of the guitar\nUncover the pickups, controls and tremolo springs\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.0f,(Screen.width>Screen.height?6.3f:5.85f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.48f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopGuitarRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>new WorkshopGuitarRecipe().SolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildGuitar(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
