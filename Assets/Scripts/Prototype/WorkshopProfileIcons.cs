using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class WorkshopProfileIcon
    {
        public readonly string Id,Name,Artwork,Collection;
        public readonly int Required;
        public WorkshopProfileIcon(string id,string name,string artwork,string collection=null,int required=0)
        {Id=id;Name=name;Artwork="Art/ProfileIcons/"+artwork;Collection=collection;Required=required;}
    }

    public static class WorkshopProfileIcons
    {
        public const string SelectionKey="ScrewPuzzle.Player.Icon.v1";
        private static readonly WorkshopProfileIcon[] icons={
            new WorkshopProfileIcon("starter-radio","Radio","Radio"),
            new WorkshopProfileIcon("starter-car","Race Car","Car"),
            new WorkshopProfileIcon("toy-explorer","Toy Explorer","Robot",WorkshopCollections.ToyShop,1),
            new WorkshopProfileIcon("toy-collector","Toy Collector","Gumball",WorkshopCollections.ToyShop,6),
            new WorkshopProfileIcon("toy-master","Toy Master","Carousel",WorkshopCollections.ToyShop,12),
            new WorkshopProfileIcon("diner-explorer","Diner Explorer","Toaster",WorkshopCollections.RetroDiner,1),
            new WorkshopProfileIcon("diner-regular","Diner Regular","CoffeeMachine",WorkshopCollections.RetroDiner,3),
            new WorkshopProfileIcon("diner-master","Diner Master","SodaFountain",WorkshopCollections.RetroDiner,6),
            new WorkshopProfileIcon("arcade-explorer","Arcade Explorer","Pinball",WorkshopCollections.VintageArcade,1)
        };
        public static IReadOnlyList<WorkshopProfileIcon> All {get;}=Array.AsReadOnly(icons);
        public static WorkshopProfileIcon Find(string id)=>Array.Find(icons,i=>i.Id==id);
        public static int Completed(string collection)
        {
            int count=0;foreach(var level in WorkshopCollections.Levels(collection))
                if(WorkshopLevelProgress.IsCompleted(level.Id))count++;
            return count;
        }
        public static bool IsUnlocked(WorkshopProfileIcon icon)=>icon!=null && (icon.Required==0 || Completed(icon.Collection)>=icon.Required);
        public static WorkshopProfileIcon Selected
        {
            get{var icon=Find(PlayerPrefs.GetString(SelectionKey,icons[0].Id));return IsUnlocked(icon)?icon:icons[0];}
        }
        public static bool Select(string id)
        {
            var icon=Find(id);if(!IsUnlocked(icon))return false;
            PlayerPrefs.SetString(SelectionKey,icon.Id);PlayerPrefs.Save();return true;
        }
        public static string Requirement(WorkshopProfileIcon icon)
        {
            if(icon.Required==0)return "Available from the start.";
            int count=Completed(icon.Collection);
            return "Complete "+icon.Required+" "+WorkshopCollections.Name(icon.Collection)+" "+(icon.Required==1?"level":"levels")+" • "+Mathf.Min(count,icon.Required)+"/"+icon.Required;
        }
    }
}
