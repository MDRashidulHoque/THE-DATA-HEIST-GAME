using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CornerHud : MonoBehaviour
{
    public Sprite healthPlate, moneyPlate;
    void Start(){Invoke(nameof(Arrange),.15f);}
    public int Arrange()
    {
        int found=0;
        foreach(var canvas in GetComponentsInScene<Canvas>()){
            if(!canvas.isRootCanvas || canvas.renderMode==RenderMode.WorldSpace)continue;
            var texts=canvas.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach(var label in texts){
                string key=(label.name+" "+label.text).ToLowerInvariant();
                bool hp=key.Contains("health") || key.StartsWith("hp ");
                if(!hp && !key.Contains("money") && !key.Contains("balance") && !key.Contains("wallet") && !key.Contains("$"))continue;
                if(label.GetComponentInParent<Button>(true))continue;
                var rt=label.rectTransform;
                var parent=rt.parent as RectTransform;
                // Retire only known generated plates or a small dedicated counter backing.
                if(parent && parent!=canvas.transform && !parent.name.StartsWith("Corner ") && parent.GetComponent<Image>() &&
                   parent.GetComponentsInChildren<TextMeshProUGUI>(true).Length==1 &&
                   parent.GetComponentsInChildren<Button>(true).Length==0 &&
                   parent.rect.width<550 && parent.rect.height<150)
                    parent.GetComponent<Image>().enabled=false;
                string title=hp?"Corner HP":"Corner wallet";
                var box=canvas.transform.Find(title) as RectTransform;
                if(!box){
                    box=(RectTransform)new GameObject(title,typeof(RectTransform),typeof(Image)).transform;
                    box.SetParent(canvas.transform,false);
                }
                box.SetAsLastSibling();
                box.anchorMin=box.anchorMax=box.pivot=new Vector2(0,1);
                box.anchoredPosition=new Vector2(12,hp?-12:-61);box.sizeDelta=new Vector2(228,45);
                var image=box.GetComponent<Image>();image.sprite=hp?healthPlate:moneyPlate;image.raycastTarget=false;
                rt.SetParent(box,false);rt.localScale=Vector3.one;rt.localRotation=Quaternion.identity;
                rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=new Vector2(14,3);rt.offsetMax=new Vector2(-10,-3);
                label.alignment=TextAlignmentOptions.MidlineLeft;label.enableAutoSizing=true;label.fontSizeMin=12;label.fontSizeMax=25;label.raycastTarget=false;
                found++;
            }
            foreach(var img in canvas.GetComponentsInChildren<Image>(true))
                if(img.name=="Campaign HUD plate" || img.name=="HUD plate")img.enabled=false;
        }
        return found;
    }
    T[] GetComponentsInScene<T>() where T:Component {
        var list=new System.Collections.Generic.List<T>();
        foreach(var root in gameObject.scene.GetRootGameObjects())list.AddRange(root.GetComponentsInChildren<T>(true));
        return list.ToArray();
    }
}
