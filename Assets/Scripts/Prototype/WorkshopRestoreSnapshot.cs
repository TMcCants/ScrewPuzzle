using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Google.MiniJSON;
using UnityEngine;

namespace ScrewPuzzle
{
    // Parse into an allowlisted, typed snapshot; never restore arbitrary PlayerPrefs keys.
    public sealed class WorkshopRestoreSnapshot
    {
        public readonly WorkshopLocalSaveBackup.Snapshot Save;
        public readonly int Coins,Brooms,Magnets,Drills,Completed;
        private WorkshopRestoreSnapshot(WorkshopLocalSaveBackup.Snapshot save,Dictionary<string,object> wallet)
        {
            Save=save;Coins=(int)Integer(wallet,"coins");Brooms=(int)Integer(wallet,"brooms");
            Magnets=(int)Integer(wallet,"magnets");Drills=(int)Integer(wallet,"drills");
            Completed=WorkshopLevels.All.Count(level=>save.entries.Any(e=>e.key==WorkshopLevelProgress.CompletionKey(level.Id) && e.number==1));
        }
        public static WorkshopRestoreSnapshot Parse(string payload)
        {
            if(string.IsNullOrEmpty(payload) || Encoding.UTF8.GetByteCount(payload)>WorkshopInitialCloudBackup.MaximumPayloadBytes)throw new IOException("Invalid save size.");
            var root=Object(payload);Require(root.Count==3 && Integer(root,"version")==1);
            Require(root.TryGetValue("createdUtc",out var date) && date is string && DateTime.TryParseExact((string)date,"O",CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind,out _));
            Require(root.TryGetValue("entries",out var list) && list is List<object>);
            var keys=WorkshopLocalSaveBackup.KnownKeys();var seen=new HashSet<string>();
            var save=new WorkshopLocalSaveBackup.Snapshot {createdUtc=(string)date};
            foreach(var value in (List<object>)list)
            {
                var row=value as Dictionary<string,object>;Require(row!=null && row.Count==4);
                Require(row.TryGetValue("key",out var key) && key is string && keys.ContainsKey((string)key) && seen.Add((string)key));
                Require(row.TryGetValue("isInteger",out var type) && type is bool && (bool)type==keys[(string)key]);
                long number=Integer(row,"number");Require(number>=0 && number<=int.MaxValue);
                Require(row.TryGetValue("text",out var text) && (text==null || text is string));
                var entry=new WorkshopLocalSaveBackup.Entry {key=(string)key,isInteger=(bool)type,number=(int)number,text=text as string};
                if(entry.isInteger)
                {
                    Require(string.IsNullOrEmpty(entry.text));
                    if(entry.key.Contains(".Completed.") || entry.key==WorkshopLevelProgress.MigrationKey || entry.key==WorkshopLevelProgress.UniqueToysKey || entry.key==WorkshopTestCoins.InitialGrantKey || entry.key==WorkshopMusic.PreferenceKey || entry.key==WorkshopTutorial.PreferenceKey || entry.key=="SoundEnabled")Require(number<=1);
                }
                else
                {
                    Require(entry.text!=null && number==0);
                    if(IsStructured(entry.key))ValidateStructured(entry.key,entry.text);
                }
                save.entries.Add(entry);
            }
            var economy=save.entries.SingleOrDefault(e=>e.key==WorkshopEconomy.Key);Require(economy!=null);
            var wallet=Object(economy.text);
            foreach(string name in new[]{"coins","brooms","magnets","drills"}){long amount=Integer(wallet,name);Require(amount>=0 && amount<=int.MaxValue);}
            // Old inventory migrations must never grant tools a second time on another device.
            Require(Integer(wallet,"bonusPolicy")==2);
            foreach(string name in new[]{"levels","wins","gifts","uses","drillGifts","replayVariations"})
                Require(wallet.TryGetValue(name,out var receipts) && receipts is List<object> && ((List<object>)receipts).All(v=>v is string));
            save.entries=save.entries.OrderBy(e=>e.key,StringComparer.Ordinal).ToList();
            return new WorkshopRestoreSnapshot(save,wallet);
        }
        private static bool IsStructured(string key)=>key==WorkshopEconomy.Key || key==WorkshopEconomy.LegacyBackupKey || key==WorkshopEconomy.InventoryBackupKey || key==WorkshopLives.Key || key==WorkshopProgressionPaths.Key || key==WorkshopCarReplay.SelectionKey || key==WorkshopBonusShop.Key || key.Contains(".Run.") || key.Contains(".BonusAttempt.") || key.Contains(".BonusPurchase.");
        private static void ValidateStructured(string key,string text)
        {
            var data=Object(text);
            if(key==WorkshopProgressionPaths.Key)
                Require(Integer(data,"version")==2 && data.TryGetValue("unlocked",out var ids) && ids is List<object> && ((List<object>)ids).All(id=>id is string && WorkshopLevels.Find((string)id)!=null));
            if(key.Contains(".Run."))
            {
                Require(Integer(data,"version")==1 && data.TryGetValue("signature",out var signature) && signature is string && !string.IsNullOrEmpty((string)signature));
                Require(data.TryGetValue("actions",out var actions) && actions is List<object> && ((List<object>)actions).Count<=10000 && ((List<object>)actions).All(a=>a is long && (long)a>=int.MinValue && (long)a<=int.MaxValue));
            }
            if(key==WorkshopLives.Key)Require(Integer(data,"count")>=0 && Integer(data,"count")<=WorkshopLives.MaxLives && Integer(data,"nextLifeUtc")>=0);
        }
        internal static string Fingerprint(WorkshopLocalSaveBackup.Snapshot save)
        {
            var stable=new WorkshopLocalSaveBackup.Snapshot {createdUtc="",entries=save.entries.Where(e=>IsGameplayKey(e.key)).OrderBy(e=>e.key,StringComparer.Ordinal).ToList()};
            return WorkshopInitialCloudBackup.Digest(JsonUtility.ToJson(stable));
        }
        internal static bool IsGameplayKey(string key)=>key!=WorkshopPlayerProfile.NameKey && key!=WorkshopProfileIcons.SelectionKey && key!=WorkshopProfileFrames.SelectionKey && key!=WorkshopLevels.SelectedKey && key!=WorkshopPlayerProfile.LastBoardKey && key!=WorkshopMusic.PreferenceKey && key!=WorkshopTutorial.PreferenceKey && key!="SoundEnabled";
        private static Dictionary<string,object> Object(string json)
        {
            JsonSyntax.Validate(json);
            var result=Json.Deserialize(json) as Dictionary<string,object>;Require(result!=null);return result;
        }
        private static long Integer(Dictionary<string,object> data,string name)
        {Require(data!=null && data.TryGetValue(name,out var value) && value is long);return (long)data[name];}
        private static void Require(bool condition){if(!condition)throw new IOException("Unsupported or damaged backup. Local progress was not replaced.");}

        // MiniJSON is lenient about trailing input. Reject malformed/duplicate JSON before decoding.
        private sealed class JsonSyntax
        {
            private readonly string text;private int at;
            private JsonSyntax(string text){this.text=text??"";}
            internal static void Validate(string text){var reader=new JsonSyntax(text);reader.Value(0);reader.Space();Require(reader.at==reader.text.Length);}
            private void Space(){while(at<text.Length && (text[at]==' ' || text[at]=='\r' || text[at]=='\n' || text[at]=='\t'))at++;}
            private char Next(){Require(at<text.Length);return text[at++];}
            private void Value(int depth)
            {
                Require(depth<32);Space();Require(at<text.Length);char c=text[at];
                if(c=='{' || c=='[')
                {
                    at++;bool obj=c=='{';char end=obj?'}':']';var names=new HashSet<string>();Space();
                    if(at<text.Length && text[at]==end){at++;return;}
                    while(true)
                    {
                        if(obj){Space();int start=at;String();string name=Json.Deserialize(text.Substring(start,at-start)) as string;Require(name!=null && names.Add(name));Space();Require(Next()==':');}
                        Value(depth+1);Space();char next=Next();if(next==end)return;Require(next==',');
                    }
                }
                if(c=='"'){String();return;}
                foreach(string word in new[]{"true","false","null"})if(at+word.Length<=text.Length && text.Substring(at,word.Length)==word){at+=word.Length;return;}
                int begin=at;if(c=='-')at++;Require(at<text.Length);
                if(text[at]=='0')at++;else{Require(text[at]>='1' && text[at]<='9');while(at<text.Length && char.IsDigit(text[at]) && text[at]<128)at++;}
                if(at<text.Length && text[at]=='.'){at++;Digits();}
                if(at<text.Length && (text[at]=='e' || text[at]=='E')){at++;if(at<text.Length && (text[at]=='+' || text[at]=='-'))at++;Digits();}
                Require(at>begin);
            }
            private void Digits(){int start=at;while(at<text.Length && text[at]>='0' && text[at]<='9')at++;Require(at>start);}
            private void String()
            {
                Require(Next()=='"');while(true){char c=Next();if(c=='"')return;Require(c>=32);if(c!='\\')continue;c=Next();if(c=='u'){for(int i=0;i<4;i++)Require(Uri.IsHexDigit(Next()));}else Require("\"\\/bfnrt".IndexOf(c)>=0);}
            }
        }
    }
}
