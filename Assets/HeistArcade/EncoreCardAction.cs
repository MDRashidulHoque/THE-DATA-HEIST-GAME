using UnityEngine;
using TMPro;
public class EncoreCardAction:MonoBehaviour{
    public int id; public TMP_Text label;
    public void Act(){EncoreCast.Choose(id,label);}
    void OnEnable(){if(label)label.text=EncoreCast.Caption(id);}
}
