using TMPro;
using UnityEngine;

public class XupingParkUIConfig : ScriptableObject{
    public TMP_FontAsset chineseFont;
    public Sprite axeIcon;
    public Sprite guardRoomKeyIcon;

    static XupingParkUIConfig instance;

    public static XupingParkUIConfig Instance
    {
        get
        {
            if (instance != null)
                return instance;

            instance = Resources.Load<XupingParkUIConfig>("XupingParkUIConfig");
            return instance;
        }
    }
}
