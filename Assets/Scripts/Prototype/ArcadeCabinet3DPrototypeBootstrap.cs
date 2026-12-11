using System;
namespace ScrewPuzzle
{
    public sealed class ArcadeCabinet3DPrototypeBootstrap:Radio3DPrototypeBootstrap
    {
        protected override string BoardId=>ThreeDBoardProgress.ArcadeCabinet;
        protected override string BoardTitle=>"THE ARCADE CABINET";
        protected override string WinTitle=>"ARCADE CABINET CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>UnityEngine.Mathf.Max(2.85f,5.4f*UnityEngine.Screen.width/UnityEngine.Mathf.Max(1,UnityEngine.Screen.height));
        protected override ScrewColorId[] TraySequence=>Array.ConvertAll(new WorkshopArcadeCabinetRecipe().Orders,c=>(ScrewColorId)c);
        private UnityEngine.TextMesh[] labels;
        protected override void BuildModel(out UnityEngine.Transform toy,out System.Collections.Generic.List<Radio3DScrew> screws,out Radio3DPlate[] plates){BuildArcadeCabinet(out toy,out screws,out plates);labels=toy.GetComponentsInChildren<UnityEngine.TextMesh>();}
        private void LateUpdate(){if(labels==null)return;foreach(var label in labels)if(label!=null && label.font!=null)label.GetComponent<UnityEngine.Renderer>().sharedMaterial.mainTexture=label.font.material.mainTexture;}
    }
}
