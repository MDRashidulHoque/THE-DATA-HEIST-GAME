using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LiveWalletChip : MonoBehaviour
{
    public string savedKey;
    TextMeshProUGUI display;
    TMP_Text source;
    float next;
    void Start()
    {
        var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32000;
        var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        var box=new GameObject("Balance plate",typeof(RectTransform),typeof(Image));box.transform.SetParent(transform,false);
        var bg=box.GetComponent<Image>();bg.color=new Color(.045f,.06f,.13f,.98f);bg.raycastTarget=false;
        var r=bg.rectTransform;r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(12,-61);r.sizeDelta=new Vector2(235,45);
        display=new GameObject("Credit readout",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        display.transform.SetParent(r,false);var t=display.rectTransform;t.anchorMin=Vector2.zero;t.anchorMax=Vector2.one;t.offsetMin=new Vector2(12,1);t.offsetMax=new Vector2(-5,-1);
        display.raycastTarget=false;display.fontSize=24;display.color=new Color(1,.83f,.37f);display.alignment=TextAlignmentOptions.MidlineLeft;
    }
    void LateUpdate(){
        if(Time.unscaledTime<next)return;next=Time.unscaledTime+.12f;
        if(!source || string.IsNullOrWhiteSpace(source.text)){
            foreach(var label in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
                if(label==display || !label.GetComponentInParent<Canvas>(true) || label.GetComponentInParent<Button>(true))continue;
                string key=(label.name+" "+label.text).ToLowerInvariant();
                if(!(key.Contains("money")||key.Contains("balance")||key.Contains("wallet")||key.Contains("$")))continue;
                if(System.Text.RegularExpressions.Regex.IsMatch(label.text??"",@"\d")){source=label;break;}
            }
        }
        if(!string.IsNullOrEmpty(savedKey) && PlayerPrefs.HasKey(savedKey))display.text="MONEY  $"+PlayerPrefs.GetInt(savedKey);
        else if(source)display.text=source.text;
        else display.text="MONEY  —";
    }
}
