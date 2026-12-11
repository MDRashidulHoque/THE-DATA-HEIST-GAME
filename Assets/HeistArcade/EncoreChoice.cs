using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class EncoreChoice : MonoBehaviour
{
    public const string Key="Heist.Encore.Johnny";
    const string Owned="Heist.Encore.JohnnyOwned";
    public TMP_Text price;
    public GameObject shopPanel,menuPanel;
    void OnEnable(){Refresh(); LayoutShop(); if(Application.isPlaying)EncoreCast.Cards(this);}
    void LayoutShop(){
        if(!shopPanel)return;
        var header=shopPanel.transform.Find("Encore shop header") as RectTransform;
        var row=transform as RectTransform;
        if(header){
            header.SetAsFirstSibling();header.anchorMin=Vector2.zero;header.anchorMax=Vector2.one;
            header.offsetMin=header.offsetMax=Vector2.zero;
            var im=header.GetComponent<UnityEngine.UI.Image>();if(im){im.raycastTarget=false;im.preserveAspect=false;im.color=new Color(.68f,.68f,.78f,1);}
        }
        row.SetAsLastSibling();row.anchorMin=new Vector2(.015f,.135f);row.anchorMax=new Vector2(.985f,.87f);
        row.offsetMin=row.offsetMax=Vector2.zero;
    }
    void Refresh(){if(price)price.text=EncoreCast.Caption(0);}
    public void Back(){if(menuPanel)menuPanel.SetActive(true);if(shopPanel)shopPanel.SetActive(false);}
    public void Original(){PlayerPrefs.SetInt(Key,0);PlayerPrefs.Save();}
    public void Johnny(){EncoreCast.Choose(0,price);}
}
