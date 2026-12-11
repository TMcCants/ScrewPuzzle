using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public class WorkshopAdvancedLevelTests : WorkshopRunTestIsolation
    {
        private sealed class State
        {
            public ulong mask;public int next=2,peak;
            public int[] colors,counts=new int[2];
            public List<int> rack=new List<int>();
            public State Copy()=>new State{mask=mask,next=next,peak=peak,colors=(int[])colors.Clone(),counts=(int[])counts.Clone(),rack=new List<int>(rack)};
        }
        private static void Fill(State s,int tray,WorkshopChallengeLayout layout)
        {
            if(++s.counts[tray]!=3)return;
            s.counts[tray]=0;s.colors[tray]=s.next<layout.Trays.Length?(int)layout.Trays[s.next++]:-1;
        }
        private static bool Take(State s,int index,WorkshopChallengeLayout layout,int capacity)
        {
            if((s.mask&(1UL<<index))!=0)return false;
            foreach(int p in layout.CoversForScrew(index))if((s.mask&(7UL<<(p*3)))!=(7UL<<(p*3)))return false;
            int color=layout.Colors[index],tray=System.Array.IndexOf(s.colors,color);
            if(tray<0)s.rack.Add(color);else Fill(s,tray,layout);
            bool moved;
            do
            {
                moved=false;
                for(int i=0;i<s.rack.Count;i++)
                {tray=System.Array.IndexOf(s.colors,s.rack[i]);if(tray<0)continue;s.rack.RemoveAt(i);Fill(s,tray,layout);moved=true;break;}
            }while(moved);
            s.mask|=1UL<<index;s.peak=Mathf.Max(s.peak,s.rack.Count);
            return s.rack.Count<=capacity;
        }
        private static bool Solve(State s,WorkshopChallengeLayout layout,int capacity,HashSet<string> seen)
        {
            if(s.mask==(1UL<<layout.Colors.Length)-1)return s.rack.Count==0 && s.counts.All(c=>c==0);
            string key=s.mask+":"+s.next+":"+string.Join(",",s.colors)+":"+string.Join(",",s.counts)+":"+string.Join(",",s.rack.OrderBy(c=>c));
            if(!seen.Add(key))return false;
            for(int group=0;group<layout.Dependencies.Length;group++)
            {
                var colors=new HashSet<string>();
                for(int j=0;j<3;j++)
                {
                    int i=group*3+j;
                    if((s.mask&(1UL<<i))!=0 || !colors.Add(layout.Colors[i]+":"+string.Join(",",layout.CoversForScrew(i))))continue;
                    var next=s.Copy();if(Take(next,i,layout,capacity) && Solve(next,layout,capacity,seen))return true;
                }
            }
            return false;
        }
        [TestCase(13)][TestCase(14)][TestCase(15)][TestCase(16)][TestCase(17)][TestCase(18)][TestCase(19)][TestCase(20)][TestCase(21)][TestCase(22)][TestCase(23)][TestCase(24)][TestCase(25)]
        public void AdvancedPuzzle_RequiresPlanningAndHasATwoTraySolution(int number)
        {
            var layout=WorkshopChallengeLayout.ForLevel(number);
            var start=new State{colors=layout.Trays.Take(2).Select(c=>(int)c).ToArray()};
            Assert.That(Solve(start,layout,layout.RequiredRackSpaces-1,new HashSet<string>()),Is.False,"The rack demand must be necessary, not an inefficient solution.");
            var route=start.Copy();
            foreach(int i in layout.Solution)Assert.That(Take(route,i,layout,4),Is.True,"Level "+number+" move "+i);
            Assert.That(route.mask,Is.EqualTo((1UL<<layout.Colors.Length)-1));
            Assert.That(route.peak,Is.EqualTo(layout.RequiredRackSpaces));
            Assert.That(route.rack,Is.Empty);CollectionAssert.AreEqual(new[]{0,0},route.counts);
        }
        [Test]public void CorrectedOrder_IgnoresRetiredRepeats_AndPreservesJackSaves()
        {
            LevelTestPreferences.Fresh();
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,13);
            for(int i=0;i<6;i++)PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(WorkshopLevels.All[i].Id),1);
            for(int number=7;number<=12;number++)
            {
                string id="toy-shop-"+number.ToString("000");
                PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(id),1);
                WorkshopRunSave.Write(id,"retired-layout",new[]{0},0,"retired-attempt");
            }
            PlayerPrefs.SetString(WorkshopLevels.SelectedKey,"toy-shop-007");
            Assert.That(WorkshopLevels.All.Count,Is.EqualTo(20));
            Assert.That(WorkshopLevels.All.Select(level=>level.BoardId).Distinct().Count(),Is.EqualTo(20));
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(6));
            Assert.That(WorkshopLevelProgress.ContinueLevel,Is.Null);
            Assert.That(WorkshopLevelProgress.NextPlayable.Id,Is.EqualTo("toy-shop-013"));
            Assert.That(WorkshopLevels.ResolveForBoard(ThreeDBoardProgress.Radio).Number,Is.EqualTo(1));
            Assert.That(WorkshopRunSave.Read("toy-shop-007").attemptId,Is.EqualTo("retired-attempt"),"Old data is retained without entering the active sequence.");
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-013"),Is.False);
            WorkshopRunSave.Write("toy-shop-013","jack-layout",new[]{2,0},0,"jack-attempt");
            Assert.That(WorkshopLevelProgress.ContinueLevel.Number,Is.EqualTo(7));
            Assert.That(WorkshopRunSave.Read("toy-shop-013").attemptId,Is.EqualTo("jack-attempt"));
            WorkshopRunSave.Clear("toy-shop-013");WorkshopLevelProgress.Complete("toy-shop-013");
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(7));
            Assert.That(WorkshopLevelProgress.NextPlayable.Id,Is.EqualTo("toy-shop-014"));
        }
    }
}

