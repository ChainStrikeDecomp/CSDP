using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_CommonSort_Equip : MonoBehaviour
{
    private GameObject BJIJMCBILOF;
    private Menu[] NCMBIMIIGPK;
    private UILabel DBCMJGMILPN;
    private Action OOEDPDKLLFK;

    public struct Menu
    {
        public GameObject mGoBlock;
        public UILabel mLbName;
        public UIButton mBt;
        public GameDefine.EEQUIPMENT_SET_TYPE mType;
    }

    public void Init(Action NNKJNLIBJIB)
    {
        EEQUIPMENT_SET_TYPE EODEHPPLFGM;
        UIButton pUVar3;
        Transform pTVar5;
        UILabel pUVar6;
        GameObject pGVar7;
        Menu[] pUVar8;
        int[] array;
        Transform pTVar10;
        BoxCollider this_01;
        UIButton pUVar11;
        UserInfo this_02;
        string pSVar12;
        List<EventDelegate> pLVar14;
        UILabel this_03;
        int uVar15;
        Menu UStack_80;

        this.OOEDPDKLLFK = NNKJNLIBJIB;
        pUVar3 = this.GetComponent<UIButton>();
        pLVar14 = pUVar3.onClick;
        EventDelegate.Set(pLVar14, this.ClickSort);
        pTVar5 = pUVar3.transform;
        pTVar5 = pTVar5.Find("Label");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        this.DBCMJGMILPN = pUVar6;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("DropList");
        pGVar7 = pTVar5.gameObject;
        this.BJIJMCBILOF = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pUVar8 = new Menu[13];
        this.NCMBIMIIGPK = pUVar8;
        array = new int[13] { 0, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 };
        uVar15 = 0;
        while (true)
        {
            if ((this.NCMBIMIIGPK.Length) <= (uVar15))
            {
                pTVar5 = pUVar3.transform;
                pTVar5 = pTVar5.Find("Label");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                this.DBCMJGMILPN = pUVar6;
                this_02 = UserInfo.Instance;
                EODEHPPLFGM = this_02.LoadEquipSortType();
                UStack_80 = this.GetMenu(EODEHPPLFGM);
                pSVar12 = UStack_80.mLbName.text;
                pUVar6.text = pSVar12;
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("DropList/BackgroundBlack");
                pUVar3 = pTVar5.GetComponent<UIButton>();
                pLVar14 = pUVar3.onClick;
                EventDelegate.Set(pLVar14, this.ClickBlock);
                return;
            }
            pTVar5 = this.transform;
            pSVar12 = UtilityClass.StrFormat("DropList/Menu{0}", uVar15);
            pTVar5 = pTVar5.Find(pSVar12);
            var lVar13 = uVar15;
            var uVar2 = (EEQUIPMENT_SET_TYPE)array[lVar13];
            var eType = uVar2;
            pUVar8 = this.NCMBIMIIGPK;
            pUVar8[lVar13].mType = uVar2;
            pUVar8 = this.NCMBIMIIGPK;
            pTVar10 = pTVar5.Find("Label");
            pUVar6 = pTVar10.GetComponent<UILabel>();
            pUVar8[lVar13].mLbName = pUVar6;
            pUVar8 = this.NCMBIMIIGPK;
            var bVar1 = eType;
            pUVar6 = pUVar8[lVar13].mLbName;
            pSVar12 = UIUtilityClass.GetSetName(bVar1);
            pUVar6.text = pSVar12;
            pUVar8 = this.NCMBIMIIGPK;
            pTVar10 = pTVar5.Find("Block");
            pGVar7 = pTVar10.gameObject;
            pUVar8[lVar13].mGoBlock = pGVar7;
            pUVar8 = this.NCMBIMIIGPK;
            if ((pUVar8.Length) <= (uVar15))
            {
                break;
            }
            pGVar7 = pUVar8[lVar13].mGoBlock;
            this_01 = pGVar7.GetComponent<BoxCollider>();
            this_01.enabled = false;
            pUVar8 = this.NCMBIMIIGPK;
            pGVar7 = pUVar8[lVar13].mGoBlock;
            pTVar10 = pGVar7.transform;
            pTVar10 = pTVar10.Find("Label");
            pUVar6 = pTVar10.GetComponent<UILabel>();
            pUVar8 = this.NCMBIMIIGPK;
            this_03 = pUVar8[lVar13].mLbName;
            pSVar12 = this_03.text;
            pUVar6.text = pSVar12;
            pUVar8 = this.NCMBIMIIGPK;
            pUVar11 = pTVar5.GetComponent<UIButton>();
            pUVar8[lVar13].mBt = pUVar11;
            pUVar8 = this.NCMBIMIIGPK;
            pUVar11 = pUVar8[lVar13].mBt;
            pLVar14 = pUVar11.onClick;
            EventDelegate.Set(pLVar14, () => this.ClickMenu(eType));
            uVar15 = (uVar15) + (1);
        }
    }

    public void ClickBlock()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.BJIJMCBILOF;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void ClickSort()
    {
        EEQUIPMENT_SET_TYPE EODEHPPLFGM;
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
                EODEHPPLFGM = this_00.LoadEquipSortType();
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

    public Menu GetMenu(EEQUIPMENT_SET_TYPE EODEHPPLFGM)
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
            if ((pUVar4[uVar3].mType) == EODEHPPLFGM)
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

    public void ClickMenu(EEQUIPMENT_SET_TYPE EODEHPPLFGM)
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
        this_00.SaveEquipSortType(EODEHPPLFGM);
        this.OOEDPDKLLFK.Invoke();
        return;
    }
}