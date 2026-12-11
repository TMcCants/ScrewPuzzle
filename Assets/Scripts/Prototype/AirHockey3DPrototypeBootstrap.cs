using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class AirHockey3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        protected override string BoardId => ThreeDBoardProgress.AirHockey;
        protected override string BoardTitle => "THE AIR HOCKEY TABLE";
        protected override string WinTitle => "AIR HOCKEY CLEARED!";
        protected override string BoardInstructions => "Explore both goals, rails and underneath the table\nUncover the returns, air chamber and blower\nPlan the next colors and leave overflow space";
        protected override float ModelVerticalOffset => -180f;
        protected override float MinimumViewHalfWidth => Mathf.Max(3.1f, 5.3f * Screen.width / Mathf.Max(1, Screen.height));
        protected override float ScrewVisualScale => .48f;
        protected override ScrewColorId[] TraySequence => Array.ConvertAll(new WorkshopAirHockeyRecipe().Orders, c => (ScrewColorId)c);
        protected override int[] ChallengeHintOrder => new WorkshopAirHockeyRecipe().SolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        { BuildAirHockey(out toy, out screws, out plates); labels = toy.GetComponentsInChildren<TextMesh>(); }
        private void LateUpdate()
        {
            if (labels == null) return;
            foreach (var label in labels)
                if (label.font != null) label.GetComponent<Renderer>().sharedMaterial.mainTexture = label.font.material.mainTexture;
        }
    }
}
