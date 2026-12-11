using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class Saxophone3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.Saxophone;
        protected override string BoardTitle=>"SAXOPHONE";
        protected override string WinTitle=>"SAXOPHONE CLEARED!";
        protected override string BoardInstructions=>"Choose an upper or lower key opening\nExplore the bell, bow and octave mechanism\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.55f,(Screen.width>Screen.height?5.8f:6.3f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.40f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopSaxophoneRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopSaxophoneRecipe().SolutionIndices:new WorkshopSaxophoneRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildSaxophone(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
