using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

[DefaultExecutionOrder(19000)]
public class StageMenu : MonoBehaviour
{
    Transform canvas;
    GameObject page;
    Button[] originals=new Button[3];
    TMP_Text volume;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listen(){SceneManager.sceneLoaded-=Enter;SceneManager.sceneLoaded+=Enter;}
    static void Enter(Scene s,LoadSceneMode m){
        AudioListener.volume=PlayerPrefs.GetFloat("Volume",1);
        if(s.name=="MainMenu")new GameObject("Heist Arcade Menu").AddComponent<StageMenu>();
    }
    void Start(){
        var buttons=Object.FindObjectsByType<Button>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        Button shop=null,options=null;
        foreach(var b in buttons){
            if(b.gameObject.scene!=gameObject.scene)continue;
            string k=b.name.ToLowerInvariant().Replace(" ","");
            if(k=="shopbutton"||k=="shop")shop=b;
            if(k=="optionsbutton"||k=="options"||k=="optionbutton")options=b;
            string key=k+" "+(b.image && b.image.sprite?b.image.sprite.name.ToLowerInvariant():"");
            if(key.Contains("ninja"))originals[1]=b;
            else if(key.Contains("swag")||key.Contains("gangster")||k=="swa")originals[2]=b;
            else if(key.Contains("datarunner")||key.Contains("data runner")||key.Contains("hacker"))originals[0]=b;
            if(k=="fieldguide")b.gameObject.SetActive(false);
        }
        var cv=shop?shop.GetComponentInParent<Canvas>(true):Object.FindFirstObjectByType<Canvas>();
        if(!cv)return;canvas=cv.rootCanvas.transform;
        foreach(var r in cv.GetComponentsInChildren<RectTransform>(true)){
            string k=r.name.ToLowerInvariant().Replace(" ","");
            if(k=="fieldguide"||k=="shoppanel"||k=="optionspanel")r.gameObject.SetActive(false);
        }
        if(shop)Wire(shop,Shop);else Btn(canvas,"SHOP",.03f,.20f,.19f,.28f,Shop);
        if(options)Wire(options,Options);else Btn(canvas,"OPTIONS",.03f,.10f,.19f,.18f,Options);
    }
    static void Wire(Button b,UnityAction fn){b.onClick=new Button.ButtonClickedEvent();b.onClick.AddListener(fn);}
    static void Fit(RectTransform r,float x,float y,float X,float Y){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(X,Y);r.offsetMin=r.offsetMax=Vector2.zero;}
    static Image Img(Transform parent,string name,Sprite sprite,float x,float y,float X,float Y){
        var im=EncoreCast.Image(parent,name,sprite);Fit(im.rectTransform,x,y,X,Y);return im;
    }
    static TMP_Text TextAt(Transform p,string text,float x,float y,float X,float Y){
        var t=EncoreCast.Label(p,text,y,Y);Fit(t.rectTransform,x,y,X,Y);return t;
    }
    static Button Btn(Transform p,string text,float x,float y,float X,float Y,UnityAction action){
        var im=Img(p,text,null,x,y,X,Y);im.color=new Color(.04f,.08f,.17f,.97f);
        var t=TextAt(im.transform,text,0,.02f,1,.98f);t.color=new Color(.5f,1,1);
        string key=text=="−"?"Minus":text=="+"?"Plus":text=="BACK"?"Back":null;
        if(key!=null){var icon=Img(im.transform,"Button art",StageArt.Get(key),0,0,1,1);icon.raycastTarget=false;if(icon.sprite)t.enabled=false;else icon.enabled=false;}
        var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;if(action!=null)b.onClick.AddListener(action);return b;
    }
    void Close(){if(page){page.SetActive(false);Destroy(page);}page=null;}
    void Page(string title){
        Close();var bg=Img(canvas,title,StageArt.Get(title=="CHARACTER SHOP"?"Shop":"Options"),0,0,1,1);
        bg.preserveAspect=false;page=bg.gameObject;bg.transform.SetAsLastSibling();
        var shade=Img(bg.transform,"Tint",null,0,0,1,1);shade.color=new Color(.013f,.019f,.065f,.15f);shade.raycastTarget=false;
        if(title=="HOW TO PLAY")TextAt(page.transform,title,.23f,.79f,.77f,.87f);
    }
    void Shop(){
        Page("CHARACTER SHOP");
        string[] names={"Data Runner","Ninja Boy","Swag Girl","Sexy Bravo","Neon Cena","Doraeneon","Jhon Burke"};
        for(int i=0;i<7;i++){
            int col=i<4?i:i-4;float x=(i<4?.045f:.16f)+col*.23f,y=i<4?.51f:.13f;
            var tile=Img(page.transform,names[i],null,x,y,x+.215f,y+.35f);tile.color=new Color(.045f,.06f,.12f,.91f);
            string[] pictures={"RunnerCard","NinjaCard","GirlCard","Card0","Cena","Dora","Card3"};
            string[] powers={"DOUBLE JUMP","NINJA STAR","BLASTER","HEART KISS","CHAIN THROW","ELECTRIC SHOCK","COLA BOTTLE"};
            var edge=Img(tile.transform,"Neon edge",null,0,.97f,1,1);edge.color=i%2==0?Color.cyan:Color.magenta;edge.raycastTarget=false;
            var pic=Img(tile.transform,"Portrait",StageArt.Get(pictures[i]),.015f,.30f,.985f,.965f);pic.raycastTarget=false;
            TextAt(tile.transform,powers[i],.01f,.17f,.99f,.30f).color=Color.cyan;
            string state=i<3?"SELECT":EncoreCast.Caption(i-3);
            var label=TextAt(tile.transform,names[i]+"  |  "+state,.015f,.01f,.985f,.17f);
            var button=tile.gameObject.AddComponent<Button>();button.targetGraphic=tile;
            var item=tile.gameObject.AddComponent<StageTile>();item.index=i;item.owner=this;item.caption=label;button.onClick.AddListener(item.Press);
        }
        Btn(page.transform,"BACK",.04f,.025f,.19f,.10f,Close);
    }
    public void Pick(int i,TMP_Text label){
        if(i>=3){if(!Application.CanStreamedLevelBeLoaded("Game")){label.text="Game scene missing from build";return;}
            EncoreCast.Choose(i-3,label);return;}
        if(!originals[i]){label.text="Original card not found";return;}
        PlayerPrefs.SetInt(EncoreChoice.Key,0);PlayerPrefs.Save();originals[i].onClick.Invoke();
    }
    void Options(){
        Page("OPTIONS");TextAt(page.transform,"MASTER VOLUME",.32f,.48f,.68f,.58f);
        Btn(page.transform,"−",.27f,.36f,.39f,.48f,Down);Btn(page.transform,"+",.61f,.36f,.73f,.48f,Up);
        volume=TextAt(page.transform,"",.40f,.36f,.60f,.48f);Show();
        Btn(page.transform,"HOW TO PLAY",.30f,.17f,.70f,.30f,Guide);Btn(page.transform,"BACK",.04f,.035f,.20f,.13f,Close);
    }
    void Guide(){Page("HOW TO PLAY");var art=Img(page.transform,"Field guide poster",StageArt.Get("Guide"),.06f,.16f,.94f,.86f);art.raycastTarget=false;Btn(page.transform,"BACK TO OPTIONS",.04f,.035f,.32f,.13f,Options);}
    void Down(){Set(-.1f);}void Up(){Set(.1f);}
    void Set(float step){AudioListener.volume=Mathf.Clamp01(AudioListener.volume+step);PlayerPrefs.SetFloat("Volume",AudioListener.volume);PlayerPrefs.Save();Show();}
    void Show(){volume.text=Mathf.RoundToInt(AudioListener.volume*100)+"%";}
}
