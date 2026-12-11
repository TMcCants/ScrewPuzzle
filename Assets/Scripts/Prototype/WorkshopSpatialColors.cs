using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    // Versioned assignments: never alter v1 after release; saved attempts depend on it.
    public static class WorkshopSpatialColors
    {
        public const string Signature = "spatial-colors-v1/";
        [Serializable] public sealed class Entry
        {
            public string key,id;
            public int level,seed;
            public string[] names,solution;
            public int[] colors,orders;
        }
        [Serializable] sealed class Catalog { public Entry[] entries; }
        static Catalog catalog;
        public static Entry Find(string id,int seed)
        {
            if(catalog==null) catalog=JsonUtility.FromJson<Catalog>(Resources.Load<TextAsset>("WorkshopSpatialColors.v1").text);
            string key=id+(id==WorkshopCarReplay.LevelId?"@"+seed:"");
            foreach(var entry in catalog.entries) if(entry.key==key &&
                (entry.level==1 || entry.level==2 || Math.Abs(seed-entry.seed)<=5)) return entry;
            return null;
        }
        public static Entry ForAttempt(string id,int seed)
        {
            var run=WorkshopRunSave.Read(id);
            if(run!=null && !run.signature.StartsWith(Signature,StringComparison.Ordinal)) return null;
            var entry=Find(id,seed);
            if(entry==null && run!=null) throw new InvalidOperationException("Saved color layout is unavailable: "+id);
            return entry;
        }
        public static ScrewColorId Color(Entry entry,int color,int seed) =>
            WorkshopReplayLayout.Map((ScrewColorId)color,entry.level==2?0:Mathf.Clamp(Math.Abs(seed)%100,0,5));
        public static ScrewColorId[] Orders(Entry entry,int seed) => Array.ConvertAll(entry.orders,c=>Color(entry,c,seed));
        public static void Apply(Entry entry,List<Radio3DScrew> screws,int seed,Material[] palette)
        {
            if(screws.Count!=entry.names.Length) throw new InvalidOperationException("Color layout head count changed: "+entry.id);
            var heads=new Dictionary<string,Radio3DScrew>();
            foreach(var screw in screws) heads.Add(screw.name,screw);
            for(int i=0;i<entry.names.Length;i++)
            {
                if(!heads.TryGetValue(entry.names[i],out var head)) throw new InvalidOperationException("Color layout head missing: "+entry.names[i]);
                var color=Color(entry,entry.colors[i],seed);head.Recolor(color,palette[(int)color]);
            }
        }
    }
}
