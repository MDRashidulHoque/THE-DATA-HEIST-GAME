using UnityEngine;
public class EncoreEconomy : ScriptableObject
{
    public string walletKey;
    static EncoreEconomy wallet;
    public static EncoreEconomy Active {get{if(!wallet){wallet=Resources.Load<EncoreEconomy>("Encore/Economy");if(!wallet){wallet=CreateInstance<EncoreEconomy>();wallet.walletKey="HeistMoneyBalance";}}return wallet;}}
    public int Balance {get{return PlayerPrefs.GetInt(walletKey,0);}}
    public void Credit(int value){PlayerPrefs.SetInt(walletKey,Balance+value);PlayerPrefs.Save();}
}
