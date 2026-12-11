using UnityEngine;
using TMPro;
public class HeistArcadeTile : MonoBehaviour
{
    public EncoreMenu owner; public TMP_Text caption; public int index;
    public void Press(){owner.Pick(index,caption);}
}
