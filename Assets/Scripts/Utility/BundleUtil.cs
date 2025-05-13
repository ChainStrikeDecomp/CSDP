using UnityEngine;

public class BundleUtil
{
    public static AssetBundle LoadFromFile(string BDNEBCDDBPH)
    {
        AssetBundle pAVar1;
        pAVar1 = AssetBundle.LoadFromFile(BDNEBCDDBPH);
        return pAVar1;
    }


    public static T LoadAsset<T>(AssetBundle IOLJJHHGEAJ, string IBNNNEKJJJF)
        where T : UnityEngine.Object
    {
        T pOVar1;
        pOVar1 = IOLJJHHGEAJ.LoadAsset<T>(IBNNNEKJJJF);
        return pOVar1;
    }

}