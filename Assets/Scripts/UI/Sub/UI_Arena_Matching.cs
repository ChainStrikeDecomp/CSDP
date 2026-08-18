using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Arena_Matching : BaseSubUI
{
    private GameObject CDGNLNPENGI;
    private GameObject PFPGCHDHDIG;
    private UILabel EKMMLKCPCAP;
    private UILabel FMPFOCIBLPI;
    private UILabel FODNBHBJJFG;
    private eSTATE HPHHJMEHFMP;
    private float EFFPDHHFLCE;

    public enum eSTATE
    {
        NONE = 0,
        FINDING = 1,
        FINDED = 2,
        FRIENDSHIP_WAITING = 3,
        FRIENDSHIP_CONNECTED = 4
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIButton this_00;
        Callback this_01;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Ing");
        pGVar2 = pTVar1.gameObject;
        this.CDGNLNPENGI = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Match");
        pGVar2 = pTVar1.gameObject;
        this.PFPGCHDHDIG = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Ing/Label_Ing");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.EKMMLKCPCAP = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("arena_0086");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Ing/Label_Text");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.FMPFOCIBLPI = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("arena_0032");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Match/Label_Match");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.FODNBHBJJFG = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("arena_0087");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Ing/Btn_Cancel");
        this_00 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = this_00.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickCancel);
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("Label_No");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0008");
        pUVar3.text = pSVar5;
        return;
    }

    public void ClickCancel()
    {
        throw new NotImplementedException();
    }

    public void Update()
    {
        TableManager pTVar1;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        float fVar3;
        float fVar4;
        GameTableDataStr GVar5;

        if ((this.HPHHJMEHFMP) == eSTATE.FRIENDSHIP_WAITING)
        {
            fVar4 = this.EFFPDHHFLCE;
            fVar3 = Time.deltaTime;
            fVar4 = (fVar4) + (fVar3);
            this.EFFPDHHFLCE = fVar4;
            pTVar1 = TableManager.Instance;
            GVar5 = pTVar1.GetGameInfo(0x927e0, 0);
            if (((GVar5.mValue01) + (1.0)) < (fVar4))
            {
                this.ClickCancel();
                this_00 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                NIALLLEJJJA = pTVar1.GetDescription("arena_0088");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                return;
            }
        }
        return;
    }

    internal eSTATE GetState()
    {
        return HPHHJMEHFMP;
    }
}