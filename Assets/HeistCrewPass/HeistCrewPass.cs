using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(28000)]
public class HeistCrewPass : MonoBehaviour
{
    static HeistCrewPass instance;
    Canvas ui; RectTransform panel,health; TMP_Text amount;
    Sprite[] cards=new Sprite[7];
    float next; int last=int.MinValue;
    static Sprite LoadArt(string key){
        var t=Resources.Load<Texture2D>("CrewPassArt/"+key);
        return t?Sprite.Create(t,new Rect(0,0,t.width,t.height),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect):null;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){if(!instance)new GameObject("Heist Crew Pass",typeof(RectTransform)).AddComponent<HeistCrewPass>();}
    void Awake(){
        instance=this;DontDestroyOnLoad(gameObject);
        ui=gameObject.AddComponent<Canvas>();ui.renderMode=RenderMode.ScreenSpaceOverlay;ui.sortingOrder=32767;
        var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
        var image=new GameObject("Wallet",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(transform,false);image.sprite=LoadArt("Wallet");image.raycastTarget=false;
        panel=image.rectTransform;panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(0,1);panel.sizeDelta=new Vector2(250,44);
        amount=new GameObject("Digits",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        amount.transform.SetParent(panel,false);var r=amount.rectTransform;r.anchorMin=new Vector2(.34f,0);r.anchorMax=Vector2.one;r.offsetMin=Vector2.zero;r.offsetMax=new Vector2(-12,0);
        amount.alignment=TextAlignmentOptions.MidlineRight;amount.enableAutoSizing=true;amount.fontSizeMin=14;amount.fontSizeMax=29;amount.raycastTarget=false;
    }
    void LateUpdate(){
        if(Time.unscaledTime>=next){
            next=Time.unscaledTime+.3f;
            // Hide only old wallet graphics. Their scripts still handle the balance.
            foreach(var r in Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None)){
                if(r.name=="Corner HP")health=r;
                if(r.name=="Credit chip"||r.name=="Corner wallet"||r.name=="Balance plate"){
                    if(r.GetComponentInParent<Canvas>()==ui)continue;
                    var g=r.GetComponent<CanvasGroup>();if(!g)g=r.gameObject.AddComponent<CanvasGroup>();g.alpha=0;g.blocksRaycasts=false;
                }
            }
            if(SceneManager.GetActiveScene().name=="MainMenu")StyleCards();
        }
        var safe=Screen.safeArea;float scale=Mathf.Max(.01f,ui.scaleFactor);
        float top=safe.yMax;
        if(health && health.gameObject.activeInHierarchy){
            var corners=new Vector3[4];health.GetWorldCorners(corners);var c=health.GetComponentInParent<Canvas>();
            float y=RectTransformUtility.WorldToScreenPoint(c && c.renderMode!=RenderMode.ScreenSpaceOverlay?c.worldCamera:null,corners[0]).y;
            if(y>Screen.height*.6f)top=Mathf.Min(top,y);
        }else if(SceneManager.GetActiveScene().name!="MainMenu")top-=50*scale;
        panel.anchoredPosition=new Vector2(safe.xMin/scale+12,-(Screen.height-top)/scale-7);
        var wallet=EncoreEconomy.Active;if(wallet && !string.IsNullOrEmpty(wallet.walletKey)){
            int value=wallet.Balance;if(last!=value){last=value;amount.text="$"+value.ToString("N0");}
        }
    }
    void StyleCards(){
        foreach(var tile in Object.FindObjectsByType<StageTile>(FindObjectsSortMode.None)){
            int i=tile.index;if(i<0||i>6||tile.transform.Find("Crew artwork"))continue;
            if(!cards[i])cards[i]=LoadArt("Crew"+(i+1));if(!cards[i])continue;
            var image=new GameObject("Crew artwork",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(tile.transform,false);image.sprite=cards[i];image.preserveAspect=true;image.raycastTarget=false;
            var r=image.rectTransform;r.anchorMin=new Vector2(.015f,.18f);r.anchorMax=new Vector2(.985f,.995f);r.offsetMin=r.offsetMax=Vector2.zero;
            foreach(Transform child in tile.transform)if(child!=image.transform && child!=tile.caption.transform)child.gameObject.SetActive(false);
        }
    }
}
