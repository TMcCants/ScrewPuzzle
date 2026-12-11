using System;using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {
    public sealed class Accordion3DPrototypeBootstrap:Radio3DPrototypeBootstrap {
        protected override string BoardId=>ThreeDBoardProgress.Accordion;
        protected override string BoardTitle=>"ACCORDION";
        protected override string WinTitle=>"ACCORDION CLEARED!";
        protected override string BoardInstructions=>"Choose which end to open first\nExplore reeds, valves and both sides of the bellows\nPlan your colors and leave overflow space";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.65f,(Screen.width>Screen.height?5.6f:5.8f)*Screen.width/Mathf.Max(1,Screen.height));
        protected override float ScrewVisualScale=>.48f;
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopAccordionRecipe().Orders,c=>(ScrewColorId)c);
        protected override int[] ChallengeHintOrder=>LayoutSeed%2==0?new WorkshopAccordionRecipe().SolutionIndices:new WorkshopAccordionRecipe().AlternateSolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildAccordion(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label.font!=null)label.GetComponent<Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
