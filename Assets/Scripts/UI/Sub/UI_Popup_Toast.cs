using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;

public class UI_Popup_Toast : BaseSubUI
{
    private UILabel FDPJLGOHLJE;
    private TweenAlpha CJFHKOCHLFA;
    private Queue<string> AHLGCEMOEDD;
    private bool _HGKOLFNOMHD_k__BackingField;

    public override void Awake()
    {
        Transform this_00;
        UILabel this_01;
        TweenAlpha pTVar1;
        GameObject BGPFPBHEKJL;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        this_00 = this.LOOBBJGDEEF.Find("MessageBox/Label_Contents");
        this_01 = this_00.GetComponent<UILabel>();
        this.FDPJLGOHLJE = this_01;
        pTVar1 = this_01.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar1;
        GKMEFHBPPKM = pTVar1.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, this.OnFinished);
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.AHLGCEMOEDD.Clear();
        this.FDPJLGOHLJE.text = String.Empty;
        this._HGKOLFNOMHD_k__BackingField = false;
        return;
    }

    public void Show(string ANHFBLBMMPK)
    {
        this.AHLGCEMOEDD.Enqueue(ANHFBLBMMPK);
        if (((this._HGKOLFNOMHD_k__BackingField) == (false)) && !this.Print())
        {
            this.Close();
            return;
        }
        return;
    }

    public UI_Popup_Toast()
    {
        Queue<string> this_00;

        this_00 = new();
        this.AHLGCEMOEDD = this_00;
        return;
    }

    public void OnFinished()
    {
        bool bVar1;

        this._HGKOLFNOMHD_k__BackingField = false;
        bVar1 = this.Print();
        if (bVar1)
        {
            return;
        }
        this.Close();
        return;
    }

    public bool Print()
    {
        bool bVar1;
        int iVar2;
        string value;
        UILabel x;

        iVar2 = this.AHLGCEMOEDD.Count;
        if ((0) < (iVar2))
        {
            value = this.AHLGCEMOEDD.Dequeue();
            bVar1 = string.IsNullOrEmpty(value);
            if (!(bVar1))
            {
                x = this.FDPJLGOHLJE;
                bVar1 = x != null;
                if (bVar1)
                {
                    this.FDPJLGOHLJE.text = value;
                    if ((this.CJFHKOCHLFA) != (null))
                    {
                        this.CJFHKOCHLFA.ResetToBeginning();
                        if ((this.CJFHKOCHLFA) != (null))
                        {
                            this.CJFHKOCHLFA.PlayForward();
                            this._HGKOLFNOMHD_k__BackingField = true;
                            return true;
                        }
                    }
                }
            }
        }
        return false;
    }

    public void Close()
    {
        UIManager this_00;

        this.StopAllCoroutines();
        this.AHLGCEMOEDD.Clear();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Toast);
        return;
    }

}