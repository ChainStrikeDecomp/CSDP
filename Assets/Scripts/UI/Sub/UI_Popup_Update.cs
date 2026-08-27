using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Popup_Update : BaseSubUI
{
    private UILabel NABCJEJFPPM;
    private Action MLGGBJFANOP;
    private UIScrollView MGKGMGMHJGP;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        string pSVar3;
        TableManager pTVar4;
        string IBCMBJBAJOD;
        UIButton pUVar5;
        UIScrollView pUVar6;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Popup_Update_Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pSVar3 = UPVersionInfo.AppVersion;
        pTVar4 = TableManager.Instance;
        IBCMBJBAJOD = pTVar4.GetDescription("update_title");
        pSVar3 = UtilityClass.StrFormat("{0} {1}", pSVar3, IBCMBJBAJOD);
        pUVar2.text = pSVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Popup_Update_Button_Ok/Label_No");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar3 = pTVar4.GetDescription("common0001");
        pSVar3 = UtilityClass.StrFormat("{0}", pSVar3);
        pUVar2.text = pSVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Popup_Update_Button_Ok");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Scrollview/UI_Popup_Update_Label_Contents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.NABCJEJFPPM = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Scrollview");
        pUVar6 = pTVar1.GetComponent<UIScrollView>();
        this.MGKGMGMHJGP = pUVar6;
        return;
    }


    public void Init(string OEFKFMBJIHA, Action NPKCGFEGPMJ)
    {
        int HHHAAPFAKPI;
        TableManager pTVar1;
        IEnumerator routine;
        UILabel this_00;

        this.MLGGBJFANOP = NPKCGFEGPMJ;
        pTVar1 = TableManager.Instance;
        HHHAAPFAKPI = pTVar1.GetUpdateIdxByDesId(OEFKFMBJIHA);
        LocalPlayerData.SetData_3(LocalPlayerData.Type.UPDATE_IDX, HHHAAPFAKPI);
        this_00 = this.NABCJEJFPPM;
        pTVar1 = TableManager.Instance;
        this_00.text = pTVar1.GetDescription(OEFKFMBJIHA);
        routine = this.SetScrollViewPos();
        this.StartCoroutine(routine);
        return;
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Update);
        if ((this.MLGGBJFANOP) != (null))
        {
            this.MLGGBJFANOP.Invoke();
            return;
        }
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Update);
        if ((this.MLGGBJFANOP) != (null))
        {
            this.MLGGBJFANOP.Invoke();
            return;
        }
        return;
    }

    public IEnumerator SetScrollViewPos()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UIScrollView this_00;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = this.MGKGMGMHJGP;
                this_00.ResetPosition();
                bVar1 = false;
            }
            else if (DKPPOLODFOJ == 0)
            {
                bVar1 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }

    }
}