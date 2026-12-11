using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public static class EncoreCast
{
    public static readonly string[] Names={"Sexy Bravo","Neon Cena","Doraeneon","Jhon Burke"};
    public static readonly string[] Shots={"Heart","Chain","Shock","Bottle"};
    public static readonly int[] Prices={30000,25000,25000,20000};
    static Dictionary<string,Sprite> sprites=new Dictionary<string,Sprite>();
    public static Sprite Art(string name){
        return Picture("EncoreCast/"+name);
    }
    public static Sprite Picture(string name){
        if(sprites.ContainsKey(name))return sprites[name];
        var tex=Resources.Load<Texture2D>(name);if(!tex)return null;
        var s=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),100);sprites[name]=s;return s;
    }
    public static bool Free(){
#if UNITY_EDITOR || HEIST_OWNER
        return true;
#else
        return false;
#endif
    }
    static string Owned(int id){return id==0?"Heist.Encore.JohnnyOwned":"Encore.Owned."+id;}
    public static string Caption(int id){return Free()||PlayerPrefs.GetInt(Owned(id))==1?"PLAY":"UNLOCK  $"+Prices[id].ToString("N0");}
    public static void Choose(int id,TMP_Text label){
        if(!Free() && PlayerPrefs.GetInt(Owned(id))!=1){
            var w=EncoreEconomy.Active;
            if(!w || string.IsNullOrWhiteSpace(w.walletKey)){if(label)label.text="WALLET NOT LINKED";return;}
            if(w.Balance<Prices[id]){if(label)label.text="NEED $"+(Prices[id]-w.Balance).ToString("N0");return;}
            PlayerPrefs.SetInt(w.walletKey,w.Balance-Prices[id]);PlayerPrefs.SetInt(Owned(id),1);PlayerPrefs.Save();
            if(label)label.text="PLAY";return;
        }
        PlayerPrefs.SetInt("Encore.Cast",id);PlayerPrefs.SetInt(EncoreChoice.Key,1);PlayerPrefs.Save();
        Time.timeScale=1;SceneManager.LoadScene("Game");
    }
    public static void Cards(EncoreChoice sel){
        var row=sel.transform;var roster=row.GetComponent<EncoreRoster>();if(roster)roster.enabled=false;
        for(int id=1;id<4;id++){
            var t=row.Find(Names[id]);if(t)continue;
            var im=Image(row,Names[id],Art("Card"+id));var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;
            var txt=Label(im.transform,Caption(id),.0f,.12f);
            var pick=im.gameObject.AddComponent<EncoreCardAction>();pick.id=id;pick.label=txt;b.onClick.AddListener(pick.Act);
        }
        var john=row.Find("Johnny Bravo card");if(john){var im=john.GetComponent<Image>();if(im)im.sprite=Art("Card0");}
        for(int i=0;i<row.childCount;i++){
            var r=(RectTransform)row.GetChild(i);int col=i%4,line=i/4;int lines=(row.childCount+3)/4;
            r.anchorMin=new Vector2((col+.02f)/4,1-(line+1f)/lines+.01f);r.anchorMax=new Vector2((col+.98f)/4,1-line/(float)lines-.01f);r.offsetMin=r.offsetMax=Vector2.zero;
        }
    }
    public static Image Image(Transform p,string name,Sprite s){
        var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(p,false);
        var im=go.GetComponent<Image>();im.sprite=s;im.preserveAspect=true;return im;
    }
    public static TMP_Text Label(Transform p,string msg,float low,float high){
        var text=new GameObject("Caption",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(p,false);var r=text.rectTransform;r.anchorMin=new Vector2(0,low);r.anchorMax=new Vector2(1,high);r.offsetMin=r.offsetMax=Vector2.zero;
        text.enableAutoSizing=true;text.fontSizeMin=8;text.fontSizeMax=26;text.alignment=TextAlignmentOptions.Center;text.text=msg;text.raycastTarget=false;return text;
    }
}
