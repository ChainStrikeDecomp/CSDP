using System.Collections.Generic;
using System;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_CommonSort_Character : MonoBehaviour
{
    private Menu[] NCMBIMIIGPK;
    private GameObject AEIKNLPACNK;
    private UILabel DBCMJGMILPN;
    private UIToggle IBHDDMDEHPJ;
    private readonly string[] CLNJPJNNHIG;
    private GameDefine.ECHARACTER_MATERIAL_TYPE IJJNPDEFMJL;
    private BoxCollider JPGCKEKDIGK;

    public struct Menu
    {
        public GameObject mGoBlock;
        public UILabel mLbName;
        public UIButton mBt;
    }

    public void Init(Action<ESORT_ORDER, ESORT_DIRECTION> AOECAPGFPOM, GameDefine.ECHARACTER_MATERIAL_TYPE ENGAEFPEJKL, string IJGHJCFLALK)
    {
        bool bVar1;
        Transform pTVar2;
        BoxCollider pUVar3;
        Menu[] pUVar4;
        string pSVar5;
        Transform pTVar6;
        BoxCollider this_02;
        TableManager this_03;
        UIButton pUVar8;
        GameObject pGVar9;
        UILabel pUVar11;
        UIToggle this_04;
        UILabel this_05;
        string[] pSVar14;
        int uVar15;
        int local_64;

        this.IJJNPDEFMJL = ENGAEFPEJKL;
        pTVar2 = this.transform;
        pUVar3 = pTVar2.GetComponent<BoxCollider>();
        this.JPGCKEKDIGK = pUVar3;
        pUVar4 = new Menu[CLNJPJNNHIG.Length];
        this.NCMBIMIIGPK = pUVar4;
        uVar15 = 0;
        while (true)
        {
            if ((pUVar4.Length) <= (uVar15))
            {
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("DropList");
                pGVar9 = pTVar2.gameObject;
                this.AEIKNLPACNK = pGVar9;
                UtilityClass.SetActiveSafe(pGVar9, false);
                pTVar2 = this.AEIKNLPACNK.transform;
                pTVar2 = pTVar2.Find("BackgroundBlack");
                var pUVar3_butt = pTVar2.GetComponent<UIButton>();
                EventDelegate.Set(pUVar3_butt.onClick, () =>
                {
                    GameObject BGPFPBHEKJL;

                    BGPFPBHEKJL = this.AEIKNLPACNK;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                    return;
                });
                pUVar3_butt = this.GetComponent<UIButton>();
                EventDelegate.Set(pUVar3_butt.onClick, ClickSort);
                pTVar2 = pUVar3_butt.transform;
                pTVar2 = pTVar2.Find("Label");
                if ((pTVar2) != (null))
                {
                    pUVar11 = pTVar2.GetComponent<UILabel>();
                    this.DBCMJGMILPN = pUVar11;
                    bVar1 = string.IsNullOrEmpty(IJGHJCFLALK);
                    pTVar2 = this.transform;
                    if (bVar1)
                    {
                        IJGHJCFLALK = "Button_Arrow";
                    }
                    pTVar2 = pTVar2.Find(IJGHJCFLALK);
                    this_04 = pTVar2.GetComponent<UIToggle>();
                    this.IBHDDMDEHPJ = this_04;
                    pTVar2 = this_04.transform;
                    if ((pTVar2) != (null))
                    {
                        var pOVar12 = pTVar2.Find("Arrow");
                        if ((this.IBHDDMDEHPJ) != (null))
                        {
                            EventDelegate.Set(this.IBHDDMDEHPJ.onChange, () =>
                            {
                                bool LONICKFDBFN;

                                LONICKFDBFN = this.IBHDDMDEHPJ.value;
                                this.ClickUpDown(LONICKFDBFN, pOVar12, AOECAPGFPOM);
                                return;
                            });
                            this.OnEnable();
                            return;
                        }
                    }
                }
            }
            local_64 = uVar15;
            pSVar5 = UtilityClass.StrFormat("DropList/Menu{0}", local_64.ToString());
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find(pSVar5);
            pUVar4 = this.NCMBIMIIGPK;
            pTVar6 = pTVar2.Find("Block");
            pGVar9 = pTVar6.gameObject;
            pUVar4[uVar15].mGoBlock = pGVar9;
            pUVar4 = this.NCMBIMIIGPK;
            pGVar9 = pUVar4[uVar15].mGoBlock;
            this_02 = pGVar9.GetComponent<BoxCollider>();
            this_02.enabled = false;
            pUVar4 = this.NCMBIMIIGPK;
            pTVar6 = pTVar2.Find("Label");
            pUVar11 = pTVar6.GetComponent<UILabel>();
            pUVar4[uVar15].mLbName = pUVar11;
            pUVar4 = this.NCMBIMIIGPK;
            pUVar11 = pUVar4[uVar15].mLbName;
            this_03 = TableManager.Instance;
            pSVar14 = this.CLNJPJNNHIG;
            pSVar5 = this_03.GetDescription(pSVar14[uVar15]);
            pUVar11.text = pSVar5;
            pUVar4 = this.NCMBIMIIGPK;
            pGVar9 = pUVar4[uVar15].mGoBlock;
            pTVar6 = pGVar9.transform;
            pTVar6 = pTVar6.Find("Label");
            pUVar11 = pTVar6.GetComponent<UILabel>();
            pUVar4 = this.NCMBIMIIGPK;
            this_05 = pUVar4[uVar15].mLbName;
            pSVar5 = this_05.text;
            pUVar11.text = pSVar5;
            pUVar4 = this.NCMBIMIIGPK;
            if ((pTVar2) == (null))
            {
                break;
            }
            pUVar8 = pTVar2.GetComponent<UIButton>();
            pUVar4[uVar15].mBt = pUVar8;
            pUVar4 = this.NCMBIMIIGPK;
            pUVar8 = pUVar4[uVar15].mBt;
            var targetId = uVar15;
            EventDelegate.Set(pUVar8.onClick, () =>
            {
                ClickMenu(targetId, AOECAPGFPOM);
            });
            pUVar4 = this.NCMBIMIIGPK;
            uVar15 = (uVar15) + (1);
        }
    }

    public void ClickMenu(int FGNBLEPEEJI, Action<ESORT_ORDER, ESORT_DIRECTION> AOECAPGFPOM)
    {
        string LNENGBAHBKI;
        UserInfo pUVar2;
        GameObject BGPFPBHEKJL;
        UILabel this_00;
        Menu[] pUVar3;
        UILabel this_01;

        BGPFPBHEKJL = this.AEIKNLPACNK;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pUVar3 = this.NCMBIMIIGPK;
        this_00 = this.DBCMJGMILPN;
        this_01 = pUVar3[FGNBLEPEEJI].mLbName;
        LNENGBAHBKI = this_01.text;
        this_00.text = LNENGBAHBKI;
        pUVar2 = UserInfo.Instance;
        pUVar2.SaveSortOrder((ESORT_ORDER) FGNBLEPEEJI, this.IJJNPDEFMJL);
        pUVar2 = UserInfo.Instance;
        var arg2 = pUVar2.LoadSortDirection(this.IJJNPDEFMJL);
        AOECAPGFPOM.Invoke((ESORT_ORDER) FGNBLEPEEJI, arg2);
        return;
    }

    public void OnEnable()
    {
        bool bVar1;
        GameDefine.ESORT_ORDER GVar2;
        GameDefine.ESORT_DIRECTION GVar3;
        UserInfo pUVar4;
        string LNENGBAHBKI;
        UILabel pUVar6;
        UIToggle pUVar7;
        UILabel this_00;
        Menu[] pUVar8;

        pUVar6 = this.DBCMJGMILPN;
        bVar1 = pUVar6 != null;
        if (bVar1)
        {
            pUVar6 = this.DBCMJGMILPN;
            pUVar8 = this.NCMBIMIIGPK;
            pUVar4 = UserInfo.Instance;
            GVar2 = pUVar4.LoadSortOrder(this.IJJNPDEFMJL);
            this_00 = pUVar8[(int) GVar2].mLbName;
            LNENGBAHBKI = this_00.text;
            pUVar6.text = LNENGBAHBKI;
        }
        pUVar7 = this.IBHDDMDEHPJ;
        bVar1 = pUVar7 != null;
        if (bVar1)
        {
            pUVar7 = this.IBHDDMDEHPJ;
            pUVar4 = UserInfo.Instance;
            GVar3 = pUVar4.LoadSortDirection(this.IJJNPDEFMJL);
            pUVar7.value = GVar3 == ESORT_DIRECTION.DECREASE;
            return;
        }
        return;
    }


    public UI_CommonSort_Character()
    {
        string[] pSVar1;

        pSVar1 = new string[7];
        pSVar1[0] = "common2002";
        pSVar1[1] = "common2003";
        pSVar1[2] = "common2006";
        pSVar1[3] = "common2007";
        pSVar1[4] = "common2010";
        pSVar1[5] = "common2001";
        pSVar1[6] = "common2023";
        this.CLNJPJNNHIG = pSVar1;
        return;
    }

    public void ClickSort()
    {
        GameDefine.ESORT_ORDER GVar1;
        UserInfo this_00;
        GameObject pGVar3;
        Menu[] pUVar4;
        uint uVar5;

        pGVar3 = this.AEIKNLPACNK;
        UtilityClass.SetActiveSafe(pGVar3, true);
        uVar5 = 0;
        while (true)
        {
            if ((this.NCMBIMIIGPK.Length) <= (uVar5))
            {
                break;
            }
            pUVar4 = this.NCMBIMIIGPK;
            pGVar3 = pUVar4[uVar5].mGoBlock;
            UtilityClass.SetActiveSafe(pGVar3, false);
            uVar5 = (uVar5) + (1);
        }
        this_00 = UserInfo.Instance;
        GVar1 = this_00.LoadSortOrder(this.IJJNPDEFMJL);
        pUVar4 = this.NCMBIMIIGPK;
        pGVar3 = pUVar4[(int)GVar1].mGoBlock;
        UtilityClass.SetActiveSafe(pGVar3, true);
        return;
    }

    public void ClickUpDown(bool LONICKFDBFN, Transform CJKPFBMOONP, Action<ESORT_ORDER, ESORT_DIRECTION> AOECAPGFPOM)
    {
        ESORT_ORDER arg1;
        UserInfo pUVar1;
        Vector3 VVar5;
        Vector3 VStack_80;

        pUVar1 = UserInfo.Instance;
        pUVar1.SaveSortDirection(LONICKFDBFN ? ESORT_DIRECTION.DECREASE : ESORT_DIRECTION.INCREASE, this.IJJNPDEFMJL);
        if (LONICKFDBFN)
        {
            VStack_80 = new(0, 0, 180);
        }
        else
        {
            VStack_80 = Vector3.zero;
        }
        VVar5 = VStack_80;
        CJKPFBMOONP.localEulerAngles = VVar5;
        pUVar1 = UserInfo.Instance;
        if ((pUVar1) != (null))
        {
            arg1 = pUVar1.LoadSortOrder(this.IJJNPDEFMJL);
            if ((AOECAPGFPOM) != (null))
            {
                AOECAPGFPOM.Invoke(arg1, !LONICKFDBFN ? ESORT_DIRECTION.INCREASE : ESORT_DIRECTION.DECREASE);
                return;
            }
        }
    }

    public void ColliderOnOff(bool DBFBEFLONCI)
    {
        this.JPGCKEKDIGK.enabled = DBFBEFLONCI;
        return;
    }
}