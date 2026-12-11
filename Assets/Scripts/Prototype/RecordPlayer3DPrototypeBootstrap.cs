using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class RecordPlayer3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.RecordPlayer;
        protected override string BoardTitle=>"RECORD PLAYER";
        protected override string WinTitle=>"RECORD PLAYER CLEARED!";
        protected override string BoardInstructions=>"Explore the platter, speakers and tonearm\nUncover the motor, amplifier and wiring\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.25f,(Screen.width>Screen.height?5.5f:4.1f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.48f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopRecordPlayerRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>new WorkshopRecordPlayerRecipe().SolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildRecordPlayer(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
