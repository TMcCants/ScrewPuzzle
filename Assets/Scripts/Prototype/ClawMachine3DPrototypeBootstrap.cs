using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class ClawMachine3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        protected override string BoardId => ThreeDBoardProgress.ClawMachine;
        protected override string BoardTitle => "THE CLAW MACHINE";
        protected override string WinTitle => "CLAW MACHINE CLEARED!";
        protected override string BoardInstructions => "Explore the console, glass frames and rear panel\nUncover the prize chute, gantry and claw carriage\nPlan the next colors and keep overflow space";
        protected override float ModelVerticalOffset => -180f;
        protected override float MinimumViewHalfWidth => Mathf.Max(2.9f, 5.0f * Screen.width / Mathf.Max(1, Screen.height));
        protected override float ScrewVisualScale => .48f;
        protected override ScrewColorId[] TraySequence => Array.ConvertAll(new WorkshopClawMachineRecipe().Orders, c => (ScrewColorId)c);
        protected override int[] ChallengeHintOrder => new WorkshopClawMachineRecipe().SolutionIndices;
        private TextMesh[] labels;
        protected override void BuildModel(out Transform toy, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        { BuildClawMachine(out toy, out screws, out plates); labels = toy.GetComponentsInChildren<TextMesh>(); }
        private void LateUpdate()
        {
            if (labels == null) return;
            foreach (var label in labels)
                if (label.font != null) label.GetComponent<Renderer>().sharedMaterial.mainTexture = label.font.material.mainTexture;
        }
    }
}
