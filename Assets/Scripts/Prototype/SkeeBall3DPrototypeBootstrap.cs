using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class SkeeBall3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        protected override string BoardId => ThreeDBoardProgress.SkeeBall;
        protected override string BoardTitle => "THE SKEE-BALL MACHINE";
        protected override string WinTitle => "SKEE-BALL CLEARED!";
        protected override string BoardInstructions => "Explore the lane, scoring rings and ball return\nUncover the mechanisms and plan the next colors\nDrag to turn and tilt • Zoom for a closer look";
        protected override float ModelVerticalOffset => -180f;
        // Leave the scoring header below the overflow row and its touch area.
        protected override float MinimumViewHalfWidth => Mathf.Max(3.25f, (Screen.width > Screen.height ? 5.7f : 5.1f) * Screen.width / Mathf.Max(1, Screen.height));
        protected override float ScrewVisualScale => .48f;
        protected override ScrewColorId[] TraySequence => Array.ConvertAll(new WorkshopSkeeBallRecipe().Orders, c => (ScrewColorId)c);
        protected override int[] ChallengeHintOrder => new WorkshopSkeeBallRecipe().SolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        { BuildSkeeBall(out toy, out screws, out plates); labels = toy.GetComponentsInChildren<TextMesh>(); }
        private void LateUpdate()
        {
            if (labels == null) return;
            foreach (var label in labels)
                if (label.font != null) label.GetComponent<Renderer>().sharedMaterial.mainTexture = label.font.material.mainTexture;
        }
    }
}
