using UnityEngine;
namespace ScrewPuzzle {public static class WorkshopWhac150Layout {
public const string LevelId="vintage-arcade-007",Signature="whac150-v1/";
public static bool UsesLayout(int seed)=>seed<=-4300&&seed>=-4305;
public static int PaletteVariant(int seed)=>-seed-4300;
public static int Select(){var run=WorkshopRunSave.Read(LevelId);if(run!=null)return UsesLayout(run.layoutSeed)?run.layoutSeed:Mathf.Clamp(run.layoutSeed,0,5);if(!WorkshopLevelProgress.IsCompleted(LevelId))return -4300;const string key="ScrewPuzzle.Whac150.Palette.v1";int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -4300-next;}
}}
