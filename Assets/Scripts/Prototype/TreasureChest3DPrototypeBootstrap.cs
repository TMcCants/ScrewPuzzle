using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class TreasureChest3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.TreasureChest;
        protected override string BoardTitle=>"TREASURE CHEST";
        protected override string WinTitle=>"TREASURE CHEST CLEARED!";
        protected override string BoardInstructions=>"Choose the lid or front lock plate\nExplore compartments, hinges and hidden mechanisms\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.2f,(Screen.width>Screen.height?6.1f:5.65f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.44f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopTreasureChestRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopTreasureChestRecipe().SolutionIndices:new WorkshopTreasureChestRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildTreasureChest(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
