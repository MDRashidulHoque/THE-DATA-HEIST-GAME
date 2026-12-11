using UnityEngine;
using TMPro;
public class StageTile : MonoBehaviour
{
    public StageMenu owner; public TMP_Text caption; public int index;
    public void Press(){owner.Pick(index,caption);}
}
