using System;
using UnityEngine;

public class UI_Goal_Ready_Story : BaseSubUI
{
    private Data[] DHCIFAOFEFL;
    private Data[] CFMPGJDHJFO;
    private UILabel AALLLKMGIGJ;
    private GameObject ODJLANBKOPJ;

    public struct Data
    {
        public UILabel mLbIng;
        public UILabel mLbClear;
        public UILabel mLbFail;
        public UISprite mSpRange;
        public GameObject mGo;
    }

    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void Init()
    {
        Data[] pUVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UISprite pUVar6;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        uint uVar10;
        uint uStack_68;
        uint uStack_64;

        pUVar1 = new Data[2];
        this.DHCIFAOFEFL = pUVar1;
        uVar10 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar10))
            {
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Rank");
                pGVar3 = pTVar2.gameObject;
                this.ODJLANBKOPJ = pGVar3;
                pUVar1 = new Data[2];
                this.CFMPGJDHJFO = pUVar1;
                uVar10 = 0;
                while (true)
                {
                    if ((pUVar1.Length) <= (uVar10))
                    {
                        pTVar2 = this.transform;
                        pTVar2 = pTVar2.Find("Parent/Grid/Goal/Label_Goal");
                        pUVar7 = pTVar2.GetComponent<UILabel>();
                        pTVar8 = TableManager.Instance;
                        pSVar9 = pTVar8.GetDescription("battleresult_0025");
                        pUVar7.text = pSVar9;
                        pTVar2 = this.transform;
                        pTVar2 = pTVar2.Find("Parent/Grid/Rank/Label_Rank");
                        pUVar7 = pTVar2.GetComponent<UILabel>();
                        this.AALLLKMGIGJ = pUVar7;
                        pTVar8 = TableManager.Instance;
                        pSVar9 = pTVar8.GetDescription("battleresult_0026");
                        pUVar7.text = pSVar9;
                        return;
                    }
                    pUVar1 = this.CFMPGJDHJFO;
                    pTVar2 = this.transform;
                    uStack_68 = uVar10;
                    pSVar9 = UtilityClass.StrFormat("Parent/Grid/Rank/Rank{0}", uStack_68.ToString());
                    pTVar2 = pTVar2.Find(pSVar9);
                    pGVar3 = pTVar2.gameObject;
                    pUVar1[uVar10].mGo = pGVar3;
                    pUVar1 = this.CFMPGJDHJFO;
                    pGVar3 = pUVar1[uVar10].mGo;
                    pTVar2 = pGVar3.transform;
                    pTVar2 = pTVar2.Find("Ing");
                    pUVar7 = pTVar2.GetComponent<UILabel>();
                    pUVar1[uVar10].mLbIng = pUVar7;
                    pUVar1 = this.CFMPGJDHJFO;
                    pGVar3 = pUVar1[uVar10].mGo;
                    pTVar2 = pGVar3.transform;
                    pTVar2 = pTVar2.Find("Clear");
                    pUVar7 = pTVar2.GetComponent<UILabel>();
                    pUVar1[uVar10].mLbClear = pUVar7;
                    pUVar1 = this.CFMPGJDHJFO;
                    pGVar3 = pUVar1[uVar10].mGo;
                    pTVar2 = pGVar3.transform;
                    pTVar2 = pTVar2.Find("Fail");
                    pUVar7 = pTVar2.GetComponent<UILabel>();
                    pUVar1[uVar10].mLbFail = pUVar7;
                    pUVar1 = this.CFMPGJDHJFO;
                    if ((pUVar1.Length) <= (uVar10))
                    {
                        break;
                    }
                    pGVar3 = pUVar1[uVar10].mGo;
                    pTVar2 = pGVar3.transform;
                    pTVar2 = pTVar2.Find("Range");
                    pUVar6 = pTVar2.GetComponent<UISprite>();
                    pUVar1[uVar10].mSpRange = pUVar6;
                    pUVar1 = this.CFMPGJDHJFO;
                    uVar10 = (uVar10) + (1);
                }
            }
            pUVar1 = this.DHCIFAOFEFL;
            pTVar2 = this.transform;
            uStack_64 = uVar10;
            pSVar9 = UtilityClass.StrFormat("Parent/Grid/Goal/Goal{0}", uStack_64.ToString());
            pTVar2 = pTVar2.Find(pSVar9);
            pGVar3 = pTVar2.gameObject;
            pUVar1[uVar10].mGo = pGVar3;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar10].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Ing");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar10].mLbIng = pUVar7;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar10].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Clear");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            if ((pUVar1.Length) <= (uVar10))
            {
                break;
            }
            pUVar1[uVar10].mLbClear = pUVar7;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar10].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Fail");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar10].mLbFail = pUVar7;
            pUVar1 = this.DHCIFAOFEFL;
            uVar10 = (uVar10) + (1);
        }
    }

    public void SetData(bool NOPIEHJJNJD, bool FHAPGMJDPJK)
    {
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;
        UITable[] pUVar1;
        Transform pTVar3;
        UIWidget this_02;
        UITable pUVar4;
        int uVar5;
        Vector3 value;

        if (!(NOPIEHJJNJD))
        {
            this_00 = DungeonClearMissionManager.Instance;
            this_00.Init();
            this_01 = DungeonRankMissionManager.Instance;
            this_01.Init();
        }
        this.SetGoal(NOPIEHJJNJD);
        this.SetRanks(NOPIEHJJNJD, FHAPGMJDPJK);
        pUVar1 = this.GetComponentsInChildren<UITable>();
        uVar5 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar5))
            {
                break;
            }
            pUVar4 = pUVar1[uVar5];
            pUVar4.Reposition();
            uVar5 = (uVar5) + (1);
        }
        if (!(NOPIEHJJNJD))
        {
            return;
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Parent");
        this_02 = pTVar3.GetComponent<UIWidget>();
        this_02.enabled = false;
        pTVar3 = this.transform;
        value = Vector3.zero;
        pTVar3.localPosition = value;
        return;
    }
}