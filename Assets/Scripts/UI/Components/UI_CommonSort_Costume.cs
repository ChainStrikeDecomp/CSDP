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
            EventDelegate.Set(pUVar12.onClick, () =>
            {
                ClickMenu(iVar1);
                return;
            });
            uVar15 = (uVar15) + (1);
        }
    }

    private void ClickMenu(eMENU EODEHPPLFGM)
    {
        throw new NotImplementedException();
    }

    private Menu GetMenu(eMENU EODEHPPLFGM)
    {
        throw new NotImplementedException();
    }

    public void ClickSort()
    {
        throw new NotImplementedException();
    }

    public void ClickBlock()
    {
        throw new NotImplementedException();
    }
}