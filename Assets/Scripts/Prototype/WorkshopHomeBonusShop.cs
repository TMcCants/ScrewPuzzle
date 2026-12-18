using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace ScrewPuzzle
{
 public sealed partial class WorkshopHomeBootstrap
 {
  private Text billingStatus;
  private readonly Dictionary<string,Button> storeButtons=new Dictionary<string,Button>();
  public void ShowBonusShop()=>ShowStore();
  public void ShowRemoveAds()=>ShowStore();
  public void ShowStore()
  {
   if(WorkshopPlatformFeatures.LocalOnlyBeta){ShowDeviceSaveInfo();return;}
   BeginPage("Store","STORE","A little help for your next discovery.");storeButtons.Clear();
   page.Find("Page Card").GetComponent<RectTransform>().sizeDelta=new Vector2(920,1460);
   page.Find("Studio").GetComponent<RectTransform>().anchoredPosition=new Vector2(0,670);
   page.Find("Page Title").GetComponent<RectTransform>().anchoredPosition=new Vector2(0,590);
   page.Find("Page Subtitle").GetComponent<RectTransform>().anchoredPosition=new Vector2(0,510);
   var bundle=Box("Bonus Bundle Card",page,new Vector2(0,310),new Vector2(820,280),new Color(.94f,.88f,.74f));
   Label("Bundle Heading",bundle.transform,"BONUS BUNDLE",new Vector2(0,100),new Vector2(760,45),31,Ink);
   for(int i=0;i<3;i++){ToolArt(bundle.transform,i,new Vector2((i-1)*210,28),85);Label("Bundle Quantity "+i,bundle.transform,"5 "+ToolName(i),new Vector2((i-1)*210,-35),new Vector2(205,36),23,Ink);}
   StoreBuy(WorkshopBilling.BundleId,"Buy Bonus Bundle",bundle.transform,new Vector2(0,-96),new Vector2(680,58));
   Label("Tool Packs Heading",page,"TOOL PACKS",new Vector2(0,125),new Vector2(780,50),31,Ink);
   string[] ids={WorkshopBilling.BroomsId,WorkshopBilling.MagnetsId,WorkshopBilling.DrillsId};
   for(int i=0;i<3;i++){
    var card=Box("Tool Pack Card "+i,page,new Vector2((i-1)*280,-55),new Vector2(260,270),new Color(.95f,.91f,.82f));
    ToolArt(card.transform,i,new Vector2(0,44),110);
    Label("Tool Pack Quantity "+i,card.transform,"3 "+ToolName(i),new Vector2(0,-35),new Vector2(240,45),26,Ink);
    StoreBuy(ids[i],"Buy "+ToolName(i),card.transform,new Vector2(0,-96),new Vector2(220,58));
   }
   var ads=Box("Remove Ads Card",page,new Vector2(0,-305),new Vector2(820,185),new Color(.94f,.88f,.74f));
   Label("Remove Ads Heading",ads.transform,"REMOVE AUTOMATIC ADS",new Vector2(-130,48),new Vector2(500,48),29,Ink);
   Label("Remove Ads Help",ads.transform,"One purchase. Uninterrupted play.\nOptional bonus ads remain available.",new Vector2(-130,-20),new Vector2(500,85),23,Ink);
   StoreBuy(WorkshopBilling.RemoveAdsId,"Buy Remove Ads",ads.transform,new Vector2(270,0),new Vector2(225,70));
   var restore=ButtonAt("Store Restore","RESTORE PURCHASES",-455,()=>WorkshopBilling.Instance?.RestorePurchases(),Teal);
   restore.GetComponent<RectTransform>().sizeDelta=new Vector2(760,65);
   billingStatus=Label("Store Status",page,"",new Vector2(0,-540),new Vector2(790,80),21,Ink);
   var retry=ButtonAt("Store Retry","RETRY STORE",-610,()=>WorkshopBilling.Instance?.Retry(),Teal);retry.GetComponent<RectTransform>().sizeDelta=new Vector2(350,48);retry.GetComponentInChildren<Text>().fontSize=22;
   var back=ButtonAt("Store Home","BACK TO HOME",-680,ShowHome,new Color(.42f,.36f,.29f));back.GetComponent<RectTransform>().sizeDelta=new Vector2(760,62);
   RefreshBillingPages();
  }
  private static string ToolName(int i)=>i==0?"BROOMS":i==1?"MAGNETS":"DRILLS";
  private void ToolArt(Transform parent,int index,Vector2 position,float size)
  {
   var art=new GameObject("Store Tool Art "+index,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();art.transform.SetParent(parent,false);
   art.rectTransform.anchoredPosition=position;art.rectTransform.sizeDelta=Vector2.one*size;art.texture=Resources.Load<Texture2D>("Art/Store/Tool-Atlas-Cutout");art.uvRect=new Rect(index/3f,0,1f/3f,1);art.raycastTarget=false;
  }
  private void StoreBuy(string id,string name,Transform parent,Vector2 position,Vector2 size)
  {
   var image=Box(name,parent,position,size,Teal);image.raycastTarget=true;
   var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;button.onClick.AddListener(()=>WorkshopBilling.Instance?.Buy(id));
   Label(name+" Price",image.transform,"Loading…",Vector2.zero,size-new Vector2(10,6),27,Cream);storeButtons[id]=button;
  }
  private void RefreshBillingPages()
  {
   if(currentPage!="Store" || billingStatus==null)return;
   var store=WorkshopBilling.Instance;
   foreach(var row in storeButtons){bool owned=row.Key==WorkshopBilling.RemoveAdsId && WorkshopMonetizationState.AutomaticAdsRemoved;bool adsOff=row.Key==WorkshopBilling.RemoveAdsId && WorkshopAdSettings.Read().UsesLiveInventory && !WorkshopAdPrivacy.AdultConfirmed;row.Value.GetComponentInChildren<Text>().text=owned?"PURCHASED":adsOff?"ADS ARE OFF":store?.Price(row.Key)??"Unavailable";row.Value.interactable=!owned && !adsOff && store?.CanBuy(row.Key)==true;}
   billingStatus.text=store?.Status??"Purchases are available in the Google Play build.";
  }
 }
}
