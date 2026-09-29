using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_CommonSort_Costume : MonoBehaviour
{
    private GameObject BJIJMCBILOF;
    private Menu[] NCMBIMIIGPK;
    private UILabel DBCMJGMILPN;
    private Action OOEDPDKLLFK;

    public enum eMENU
    {
        ALL = 0,
        TARGET = 1
    }

    public struct Menu
    {
        public GameObject mGoBlock;
        public UILabel mLbName;
        public UIButton mBt;
        public eMENU mType;
    }

    public void Init(Action NNKJNLIBJIB)
    {
        eMENU iVar1;
        eMENU UVar2;
        UIButton pUVar3;
        Transform pTVar5;
        UILabel pUVar6;
        GameObject pGVar7;
        Menu[] pUVar8;
        eMENU[] lVar9;
        Transform pTVar11;
        BoxCollider this_01;
        UIButton pUVar12;
        UserInfo this_02;
        string pSVar13;
        int uVar15;
        UILabel this_03;
        int lVar16;
        Menu UStack_80;

        this.OOEDPDKLLFK = NNKJNLIBJIB;
        pUVar3 = this.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, ClickSort);
        pTVar5 = pUVar3.transform;
        pTVar5 = pTVar5.Find("Label");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        this.DBCMJGMILPN = pUVar6;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("DropList");
        pGVar7 = pTVar5.gameObject;
        this.BJIJMCBILOF = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pUVar8 = new Menu[2];
        this.NCMBIMIIGPK = pUVar8;
        lVar9 = new eMENU[2];
        uVar15 = 0;
        lVar9[0] = eMENU.ALL;
        lVar9[1] = eMENU.TARGET;
        while (true)
        {
            if ((this.NCMBIMIIGPK.Length) <= (uVar15))
            {
                pTVar5 = pUVar3.transform;
                pTVar5 = pTVar5.Find("Label");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                this.DBCMJGMILPN = pUVar6;
                this_02 = UserInfo.Instance;
                UVar2 = this_02.LoadCostumeSortType();
                UStack_80 = this.GetMenu(UVar2);
                pSVar13 = UStack_80.mLbName.text;
                pUVar6.text = pSVar13;
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("DropList/BackgroundBlack");
                pUVar3 = pTVar5.GetComponent<UIButton>();
                EventDelegate.Set(pUVar3.onClick, ClickBlock);
                return;
            }
            pTVar5 = this.transform;
            pSVar13 = UtilityClass.StrFormat("DropList/Menu{0}", (uVar15 + 1).ToString());
            pTVar5 = pTVar5.Find(pSVar13);
            lVar16 = uVar15;
            iVar1 = lVar9[lVar16];
            pUVar8 = this.NCMBIMIIGPK;
            pUVar8[lVar16].mType = iVar1;
            pUVar8 = this.NCMBIMIIGPK;
            pTVar11 = pTVar5.Find("Label");
            pUVar6 = pTVar11.GetComponent<UILabel>();
            pUVar8[lVar16].mLbName = pUVar6;
            pUVar8 = this.NCMBIMIIGPK;
            UVar2 = iVar1;
            pUVar6 = pUVar8[lVar16].mLbName;
            pSVar13 = UIUtilityClass.GetCostumeSortName(UVar2);
            pUVar6.text = pSVar13;
            pUVar8 = this.NCMBIMIIGPK;
            pTVar11 = pTVar5.Find("Block");
            pGVar7 = pTVar11.gameObject;
            if ((pUVar8.Length) <= (uVar15))
            {
                break;
            }
            pUVar8[lVar16].mGoBlock = pGVar7;
            pUVar8 = this.NCMBIMIIGPK;
            pGVar7 = pUVar8[lVar16].mGoBlock;
            this_01 = pGVar7.GetComponent<BoxCollider>();
            this_01.enabled = false;
            pUVar8 = this.NCMBIMIIGPK;
            pGVar7 = pUVar8[lVar16].mGoBlock;
            pTVar11 = pGVar7.transform;
            pTVar11 = pTVar11.Find("Label");
            pUVar6 = pTVar11.GetComponent<UILabel>();
            pUVar8 = this.NCMBIMIIGPK;
            this_03 = pUVar8[lVar16].mLbName;
            pSVar13 = this_03.text;
            pUVar6.text = pSVar13;
            pUVar8 = this.NCMBIMIIGPK;
            pUVar12 = pTVar5.GetComponent<UIButton>();
            pUVar8[lVar16].mBt = pUVar12;
            pUVar8 = this.NCMBIMIIGPK;
            pUVar12 = pUVar8[lVar16].mBt;
            // iVar1;
            var tg = iVar1;
            var bt = pUVar12;
            EventDelegate.Set(bt.onClick, () =>
            {
                ClickMenu(tg);
                return;
            });
            uVar15 = (uVar15) + (1);
        }
    }

    public void ClickMenu(UI_CommonSort_Costume.eMENU EODEHPPLFGM)
    {
        string LNENGBAHBKI;
        UserInfo this_00;
        GameObject BGPFPBHEKJL;
        UILabel this_01;
        Menu UStack_50;

        BGPFPBHEKJL = this.BJIJMCBILOF;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_01 = this.DBCMJGMILPN;
        UStack_50 = this.GetMenu(EODEHPPLFGM);
        LNENGBAHBKI = UStack_50.mLbName.text;
        this_01.text = LNENGBAHBKI;
        this_00 = UserInfo.Instance;
        this_00.SaveCostumeSortType(EODEHPPLFGM);
        this.OOEDPDKLLFK.Invoke();
        return;
    }

    public Menu GetMenu(UI_CommonSort_Costume.eMENU EODEHPPLFGM)
    {
        int uVar3;
        Menu[] pUVar4;

        uVar3 = 0;
        while (true)
        {
            if ((this.NCMBIMIIGPK.Length) <= (uVar3))
            {
                return new();
            }
            pUVar4 = this.NCMBIMIIGPK;
            if ((pUVar4.Length) <= (uVar3))
            {
                break;
            }
            if ((pUVar4[uVar3].mType) == (EODEHPPLFGM))
            {
                pUVar4 = this.NCMBIMIIGPK;
                if ((uVar3) < (pUVar4.Length))
                {
                    return pUVar4[uVar3];
                }
            }
            uVar3 = (uVar3) + (1);
        }
        return new();
    }

    public void ClickSort()
    {
        eMENU EODEHPPLFGM;
        UserInfo this_00;
        GameObject pGVar2;
        Menu[] pUVar3;
        int uVar4;
        Menu UStack_60;

        pGVar2 = this.BJIJMCBILOF;
        UtilityClass.SetActiveSafe(pGVar2, true);
        uVar4 = 0;
        while (true)
        {
            if ((this.NCMBIMIIGPK.Length) <= (uVar4))
            {
                this_00 = UserInfo.Instance;
                EODEHPPLFGM = this_00.LoadCostumeSortType();
                UStack_60 = this.GetMenu(EODEHPPLFGM);
                UtilityClass.SetActiveSafe(UStack_60.mGoBlock, true);
                return;
            }
            pUVar3 = this.NCMBIMIIGPK;
            if ((pUVar3.Length) <= (uVar4))
            {
                break;
            }
            pGVar2 = pUVar3[uVar4].mGoBlock;
            UtilityClass.SetActiveSafe(pGVar2, false);
            uVar4 = (uVar4) + (1);
        }
    }

    public void ClickBlock()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.BJIJMCBILOF;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

}