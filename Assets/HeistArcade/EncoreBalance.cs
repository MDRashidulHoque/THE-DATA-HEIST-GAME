using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class EncoreBalance : MonoBehaviour
{
    RectTransform plate;TextMeshProUGUI digits;RectTransform hp;Canvas overlay;
    float next;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listen(){SceneManager.sceneLoaded-=Enter;SceneManager.sceneLoaded+=Enter;}
    static void Enter(Scene scene,LoadSceneMode mode){
        if(scene.name!="Game" && scene.name!="Level2" && scene.name!="Level3" && scene.name!="Level4" && scene.name!="MainMenu")return;
        if(!EncoreEconomy.Active || string.IsNullOrWhiteSpace(EncoreEconomy.Active.walletKey))return;
        var go=new GameObject("Encore Credits",typeof(RectTransform));SceneManager.MoveGameObjectToScene(go,scene);go.AddComponent<EncoreBalance>();
    }
    void Awake(){
        overlay=gameObject.AddComponent<Canvas>();overlay.renderMode=RenderMode.ScreenSpaceOverlay;overlay.sortingOrder=32767;
        var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
        var bg=new GameObject("Credit chip",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        bg.transform.SetParent(transform,false);bg.color=new Color(.055f,.055f,.14f,.98f);bg.raycastTarget=false;
        plate=bg.rectTransform;plate.anchorMin=plate.anchorMax=plate.pivot=new Vector2(0,1);plate.sizeDelta=new Vector2(245,42);
        digits=new GameObject("Readout",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        digits.transform.SetParent(plate,false);var r=digits.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(10,0);r.offsetMax=new Vector2(-6,0);
        digits.alignment=TextAlignmentOptions.MidlineLeft;digits.fontSize=30;digits.enableAutoSizing=true;digits.fontSizeMin=20;digits.fontSizeMax=30;digits.color=new Color(1,.86f,.42f);digits.raycastTarget=false;
    }
    void LateUpdate(){
        if(Time.unscaledTime>=next){
            next=Time.unscaledTime+1;
            foreach(var r in Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None)){
                if(r.name=="Corner HP")hp=r;
                if(r.name=="Corner wallet" || r.name=="Balance plate"){
                    var group=r.GetComponent<CanvasGroup>();if(!group)group=r.gameObject.AddComponent<CanvasGroup>();group.alpha=0;
                }
            }
        }
        float y=gameObject.scene.name=="MainMenu"?12:58;
        if(hp && hp.gameObject.activeInHierarchy){
            var corners=new Vector3[4];hp.GetWorldCorners(corners);var c=hp.GetComponentInParent<Canvas>();
            float bottom=RectTransformUtility.WorldToScreenPoint(c && c.renderMode!=RenderMode.ScreenSpaceOverlay?c.worldCamera:null,corners[0]).y;
            y=Mathf.Clamp((Screen.height-bottom)/overlay.scaleFactor+4,8,180);
        }
        plate.anchoredPosition=new Vector2(12,-y);digits.text="MONEY  $"+EncoreEconomy.Active.Balance.ToString("N0");
    }
}
