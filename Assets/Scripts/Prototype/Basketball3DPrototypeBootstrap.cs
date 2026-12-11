using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class Basketball3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        protected override string BoardId => ThreeDBoardProgress.Basketball;
        protected override string BoardTitle => "TABLETOP BASKETBALL";
        protected override string WinTitle => "BASKETBALL CLEARED!";
        protected override string BoardInstructions => "Explore the launcher, hoop and court guards\nUncover the ball return, spring drive and scoring sensor\nPlan your colors and keep overflow space";
        protected override float ModelVerticalOffset => -180f;
        // Keep the backboard below the overflow row and its touch area.
        protected override float MinimumViewHalfWidth => Mathf.Max(3.2f, (Screen.width > Screen.height ? 5.6f : 5.2f) * Screen.width / Mathf.Max(1, Screen.height));
        protected override float ScrewVisualScale => .48f;
        protected override ScrewColorId[] TraySequence => Array.ConvertAll(new WorkshopBasketballRecipe().Orders, c => (ScrewColorId)c);
        protected override int[] ChallengeHintOrder => new WorkshopBasketballRecipe().SolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        { BuildBasketball(out toy, out screws, out plates); labels = toy.GetComponentsInChildren<TextMesh>(); }
        private void LateUpdate()
        {
            if (labels == null) return;
            foreach (var label in labels)
                if (label.font != null) label.GetComponent<Renderer>().sharedMaterial.mainTexture = label.font.material.mainTexture;
        }
    }
}
