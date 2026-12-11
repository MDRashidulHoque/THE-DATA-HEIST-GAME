using UnityEngine;
using UnityEngine.UI;
[ExecuteAlways]
public class EncoreRoster : MonoBehaviour
{
    int last=-1;
    void LateUpdate(){
        int n=transform.childCount;if(n<1 || n==last)return;last=n;
        for(int i=0;i<n;i++){
            var t=transform.GetChild(i) as RectTransform;if(!t)continue;
            t.anchorMin=new Vector2((i+.025f)/n,0);t.anchorMax=new Vector2((i+.975f)/n,1);
            t.offsetMin=t.offsetMax=Vector2.zero;
        }
    }
}
