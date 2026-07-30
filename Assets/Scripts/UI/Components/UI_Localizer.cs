using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Localizer : MonoBehaviour
{
    public List<Info> mLocalizeInfos;

    [Serializable]
    public class Info
    {
        public UILabel mLabel;
        public string mKey;
    }

    public UI_Localizer()
    {
        mLocalizeInfos = new();
    }

    public void Awake()
    {
        int iVar1;
        Info pDVar2;
        string LNENGBAHBKI;
        int index;
        UILabel this_00;

        index = 0;
        while (true)
        {
            iVar1 = this.mLocalizeInfos.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            pDVar2 = this.mLocalizeInfos[index];
            if ((pDVar2) == (null))
            {
                break;
            }
            this_00 = pDVar2.mLabel;
            pDVar2 = this.mLocalizeInfos[index];
            LNENGBAHBKI = Helper.GetDescription(pDVar2.mKey);
            this_00.text = LNENGBAHBKI;
            index = (index) + (1);
        }
    }
}