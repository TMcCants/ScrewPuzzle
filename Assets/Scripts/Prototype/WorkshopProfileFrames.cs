using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class WorkshopProfileFrame
    {
        public readonly string Id,Name,Collection;
        public readonly int Required;
        public readonly Color Color;
        public WorkshopProfileFrame(string id,string name,Color color,string collection=null,int required=0)
        {Id=id;Name=name;Color=color;Collection=collection;Required=required;}
    }
    public static class WorkshopProfileFrames
    {
        public const string SelectionKey="ScrewPuzzle.Player.Frame.v1";
        private static readonly WorkshopProfileFrame[] frames={
            new WorkshopProfileFrame("starter-teal","Teal",new Color(.14f,.44f,.41f)),
            new WorkshopProfileFrame("starter-gold","Gold",new Color(.84f,.61f,.20f)),
            new WorkshopProfileFrame("toy-coral","Coral",new Color(.91f,.38f,.29f),WorkshopCollections.ToyShop,1),
            new WorkshopProfileFrame("toy-violet","Violet",new Color(.56f,.32f,.74f),WorkshopCollections.ToyShop,6),
            new WorkshopProfileFrame("toy-silver","Silver",new Color(.57f,.65f,.72f),WorkshopCollections.ToyShop,12),
            new WorkshopProfileFrame("diner-mint","Mint",new Color(.29f,.70f,.54f),WorkshopCollections.RetroDiner,1),
            new WorkshopProfileFrame("diner-cherry","Cherry",new Color(.72f,.13f,.22f),WorkshopCollections.RetroDiner,3),
            new WorkshopProfileFrame("diner-ivory","Ivory",new Color(.84f,.78f,.62f),WorkshopCollections.RetroDiner,6),
            new WorkshopProfileFrame("arcade-cobalt","Cobalt",new Color(.18f,.36f,.77f),WorkshopCollections.VintageArcade,1)
        };
        public static IReadOnlyList<WorkshopProfileFrame> All {get;}=Array.AsReadOnly(frames);
        public static WorkshopProfileFrame Find(string id)=>Array.Find(frames,f=>f.Id==id);
        public static bool IsUnlocked(WorkshopProfileFrame frame)=>frame!=null && (frame.Required==0 || WorkshopProfileIcons.Completed(frame.Collection)>=frame.Required);
        public static WorkshopProfileFrame Selected
        {get{var frame=Find(PlayerPrefs.GetString(SelectionKey,frames[0].Id));return IsUnlocked(frame)?frame:frames[0];}}
        public static bool Select(string id)
        {
            var frame=Find(id);if(!IsUnlocked(frame))return false;
            PlayerPrefs.SetString(SelectionKey,frame.Id);PlayerPrefs.Save();return true;
        }
        public static string Requirement(WorkshopProfileFrame frame)
        {
            if(frame.Required==0)return "Available from the start.";
            return "Complete "+frame.Required+" "+WorkshopCollections.Name(frame.Collection)+" "+(frame.Required==1?"level":"levels")+" • "+Mathf.Min(WorkshopProfileIcons.Completed(frame.Collection),frame.Required)+"/"+frame.Required;
        }
    }
}
