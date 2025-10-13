using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialExplainObject : MonoBehaviour
{
    public List<DataSet> mDatas;

    [Serializable]
    public struct DataSet
    {
        public UILabel mText;
        public string mDescriptionID;
    }

    public TutorialExplainObject()
    {
        mDatas = new();
    }

    public void Localization()
    {
        int iVar1;
        TableManager this_00;
        string LNENGBAHBKI;
        int index;
        List<DataSet> this_01;
        DataSet TVar2;
        DataSet TVar3;

        this_01 = this.mDatas;
        if ((this_01) != (null))
        {
            index = 0;
            while (true)
            {
                iVar1 = this_01.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                TVar2 = this.mDatas[index];
                this_00 = TableManager.Instance;
                TVar3 = this.mDatas[index];
                LNENGBAHBKI = this_00.GetDescription(TVar3.mDescriptionID);
                TVar2.mText.text = LNENGBAHBKI;
                this_01 = this.mDatas;
                index = (index) + (1);
            }
        }
        return;
    }

}