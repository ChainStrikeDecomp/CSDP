using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_SlotExpand_Type2 : MonoBehaviour
{
    private UILabel HEGLAGFNBGC;
    private UILabel DHHJFGIOJEC;
    private UILabel GFMDDLDONNG;
    private UILabel PMMGHCAMOFN;
    private int NHPLKDHBPPO;
    private UI_Char_SlotExpand.eSTATE LLADDCOAGMM;
    private GameDefine.EGAME_GOODS_TYPE MIEMIHOHCDJ;
    private readonly float[] LOKNGFMCCKK;

    public void Init(UI_Char_SlotExpand LKBLDNIFNCF, UI_Char_SlotExpand.eSTATE DJGCFHHJPLL, EGAME_GOODS_TYPE MKIHBKGJBNC)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager this_00;
        string LNENGBAHBKI;
        UIButton pUVar3;
        List<EventDelegate> GKMEFHBPPKM;

        this.LLADDCOAGMM = DJGCFHHJPLL;
        this.MIEMIHOHCDJ = MKIHBKGJBNC;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("common0003");
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base_Moonstone_Btn_x");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Contents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HEGLAGFNBGC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("SubContents/Label_SubContents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.DHHJFGIOJEC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Counter/Label_Counter");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base_Moonstone_Button_Yes/Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar2;
        this.InitArrowButton();
        this.InitConfirm();
        return;
    }

    public UI_Char_SlotExpand_Type2()
    {
        float[] array;

        // there are 2 other possibilities for this array, revisit later?
        array = new float[] { 0.5f, 0.5f, 0.5f, 0.3f, 0.1f };
        this.LOKNGFMCCKK = array;
        return;
    }

    public void InitArrowButton()
    {
        Transform pTVar1;
        UIEventTrigger pUVar2;
        UIEventTrigger pUVar3;
        List<EventDelegate> pLVar5;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Counter/Btn_Left");
        pUVar2 = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Counter/Btn_Right");
        pUVar3 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar5 = pUVar2.onPress;
        EventDelegate.Set(pLVar5, () =>
        {
            IEnumerator routine;
            routine = this.StartAdd(false);
            this.StartCoroutine(routine);
            return;
        });
        pLVar5 = pUVar2.onRelease;
        EventDelegate.Set(pLVar5, this.StopAllCoroutines);
        pLVar5 = pUVar3.onPress;
        EventDelegate.Set(pLVar5, () =>
        {
            IEnumerator routine;
            routine = this.StartAdd(true);
            this.StartCoroutine(routine);
            return;
        });
        pLVar5 = pUVar3.onRelease;
        EventDelegate.Set(pLVar5, this.StopAllCoroutines);
        if ((pUVar3) != (null))
        {
            EventDelegate.Execute(pUVar3.onPress);
            EventDelegate.Execute(pUVar3.onRelease);
            return;
        }
    }

    public void InitConfirm()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UISprite this_01;
        string ppSVar3;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base_Moonstone_Button_Yes");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            int iVar1;
            int OIBALPNOHPD;
            bool bVar4;
            int iVar5;
            int iVar6;
            NetworkManager pAVar7;

            var bVar2 = this.MIEMIHOHCDJ;
            iVar1 = this.NHPLKDHBPPO;
            iVar5 = this.GetPriceValue();
            iVar6 = this.GetAddValue();
            OIBALPNOHPD = 0;
            if ((iVar6) != (0))
            {
                OIBALPNOHPD = ((iVar5) * (iVar1)) / (iVar6);
            }
            bVar4 = UIUtilityClass.IsEnoughGoods(bVar2, OIBALPNOHPD);
            if (!(bVar4))
            {
                bVar2 = this.MIEMIHOHCDJ;
                UIUtilityClass.ShowNotEnoughGoodsPopup(bVar2, null, null);
                return;
            }
            switch (this.LLADDCOAGMM)
            {
                case UI_Char_SlotExpand.eSTATE.CHAR:
                    pAVar7 = NetworkManager.Instance;
                    iVar1 = this.NHPLKDHBPPO;
                    bVar2 = this.MIEMIHOHCDJ;
                    iVar6 = this.GetAddValue();
                    iVar5 = 0;
                    if ((iVar6) != (0))
                    {
                        iVar5 = (iVar1) / (iVar6);
                    }
                    var this_00 = new HttpData_SetCharSlotExtend(bVar2, iVar5);
                    pAVar7.SendPacket<HttpData_SetCharSlotExtend>(this_00, (KPKFOPLHEJN) =>
                    {
                        int iVar2;
                        UserInfo this_00;
                        UIManager pUVar3;
                        UI_Char this_01;
                        CommonMessageBox this_02;
                        TableManager this_03;
                        string pSVar5;
                        int iStack_44;

                        this_00 = UserInfo.Instance;
                        iVar2 = this.GetCurSlot();
                        this_00.SetCharMaxNum((this.NHPLKDHBPPO) + (iVar2));
                        pUVar3 = UIManager.Instance;
                        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand);
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.GetCurrentMainUI() as UI_Char;
                        this_01.Refresh_1();
                        this_02 = CommonMessageBox.Instance;
                        this_03 = TableManager.Instance;
                        pSVar5 = this_03.GetDescription("guardianmanage_0226");
                        iVar2 = this.GetCurSlot();
                        iStack_44 = this.GetCurSlot();
                        pSVar5 = UtilityClass.StrFormat_1(pSVar5, (iVar2) - (this.NHPLKDHBPPO), iStack_44);
                        this_02.ShowOk(pSVar5, string.Empty, string.Empty, null);
                        return;
                    }, true);
                    break;
                case UI_Char_SlotExpand.eSTATE.EQUIP:
                    pAVar7 = NetworkManager.Instance;
                    iVar1 = this.NHPLKDHBPPO;
                    iVar6 = this.GetAddValue();
                    bVar2 = this.MIEMIHOHCDJ;
                    iVar5 = 0;
                    if ((iVar6) != (0))
                    {
                        iVar5 = (iVar1) / (iVar6);
                    }
                    var this_01 = new HttpData_SetEquipmentSlotExtend(iVar5, bVar2);
                    pAVar7.SendPacket<HttpData_SetEquipmentSlotExtend>(this_01, (KPKFOPLHEJN) =>
                    {
                        int iVar2;
                        UserInfo this_00;
                        UIManager pUVar3;
                        UI_Char this_01;
                        CommonMessageBox this_02;
                        TableManager this_03;
                        string pSVar5;
                        int iStack_44;

                        this_00 = UserInfo.Instance;
                        iVar2 = this.GetCurSlot();
                        this_00.SetEquipMaxNum((this.NHPLKDHBPPO) + (iVar2));
                        pUVar3 = UIManager.Instance;
                        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand);
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.GetCurrentMainUI() as UI_Char;
                        this_01.Refresh_1();
                        this_02 = CommonMessageBox.Instance;
                        this_03 = TableManager.Instance;
                        pSVar5 = this_03.GetDescription("guardianmanage_0510");
                        iVar2 = this.GetCurSlot();
                        iStack_44 = this.GetCurSlot();
                        pSVar5 = UtilityClass.StrFormat_1(pSVar5, (iVar2) - (this.NHPLKDHBPPO), iStack_44);
                        this_02.ShowOk(pSVar5, string.Empty, string.Empty, null);
                        return;
                    }, true);
                    break;
                case UI_Char_SlotExpand.eSTATE.RELIC:
                    pAVar7 = NetworkManager.Instance;
                    iVar1 = this.NHPLKDHBPPO;
                    iVar6 = this.GetAddValue();
                    bVar2 = this.MIEMIHOHCDJ;
                    iVar5 = 0;
                    if ((iVar6) != (0))
                    {
                        iVar5 = (iVar1) / (iVar6);
                    }
                    var this_02 = new HttpData_SetRelicSlotExtend(iVar5, bVar2);
                    pAVar7.SendPacket<HttpData_SetRelicSlotExtend>(this_02, (KPKFOPLHEJN) =>
                    {
                        int iVar2;
                        UserInfo this_00;
                        UIManager pUVar3;
                        UI_Char this_01;
                        CommonMessageBox this_02;
                        TableManager this_03;
                        string pSVar5;
                        int iStack_44;

                        this_00 = UserInfo.Instance;
                        iVar2 = this.GetCurSlot();
                        this_00.SetRelicMaxNum((this.NHPLKDHBPPO) + (iVar2));
                        pUVar3 = UIManager.Instance;
                        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand);
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.GetCurrentMainUI() as UI_Char;
                        this_01.Refresh_1();
                        this_02 = CommonMessageBox.Instance;
                        this_03 = TableManager.Instance;
                        pSVar5 = this_03.GetDescription("guardianmanage_0511");
                        iVar2 = this.GetCurSlot();
                        iStack_44 = this.GetCurSlot();
                        pSVar5 = UtilityClass.StrFormat_1(pSVar5, (iVar2) - (this.NHPLKDHBPPO), iStack_44);
                        this_02.ShowOk(pSVar5, string.Empty, string.Empty, null);
                        return;
                    }, true);
                    break;
                case UI_Char_SlotExpand.eSTATE.COSTUME:
                    pAVar7 = NetworkManager.Instance;
                    iVar1 = this.NHPLKDHBPPO;
                    iVar6 = this.GetAddValue();
                    bVar2 = this.MIEMIHOHCDJ;
                    iVar5 = 0;
                    if ((iVar6) != (0))
                    {
                        iVar5 = (iVar1) / (iVar6);
                    }
                    var this_03 = new HttpData_SetCostumeSlotExtend(iVar5, bVar2);
                    pAVar7.SendPacket<HttpData_SetCostumeSlotExtend>(this_03, (KPKFOPLHEJN) =>
                    {
                        int iVar2;
                        UserInfo this_00;
                        UIManager pUVar3;
                        UI_Char this_01;
                        CommonMessageBox this_02;
                        TableManager this_03;
                        string pSVar5;
                        int iStack_44;

                        this_00 = UserInfo.Instance;
                        iVar2 = this.GetCurSlot();
                        this_00.SetCostumeMaxNum((this.NHPLKDHBPPO) + (iVar2));
                        pUVar3 = UIManager.Instance;
                        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand);
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.GetCurrentMainUI() as UI_Char;
                        this_01.RefreshCostume(false);
                        this_02 = CommonMessageBox.Instance;
                        this_03 = TableManager.Instance;
                        pSVar5 = this_03.GetDescription("guardianmanage_0609");
                        iVar2 = this.GetCurSlot();
                        iStack_44 = this.GetCurSlot();
                        pSVar5 = UtilityClass.StrFormat_1(pSVar5, (iVar2) - (this.NHPLKDHBPPO), iStack_44);
                        this_02.ShowOk(pSVar5, string.Empty, string.Empty, null);
                        return;
                    }, true);
                    break;
                default:
                    return;
            }
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base_Moonstone_Button_Yes/Label_Cost/Icon");
        this_01 = pTVar1.GetComponent<UISprite>();
        if ((this.MIEMIHOHCDJ) == EGAME_GOODS_TYPE.ELYON)
        {
            ppSVar3 = "ui_common_good_13";
        }
        else
        {
            if ((this.MIEMIHOHCDJ) != EGAME_GOODS_TYPE.GOLD)
            {
                return;
            }
            ppSVar3 = "ui_common_good_12";
        }
        this_01.spriteName = ppSVar3;
        return;
    }

    public int GetAddValue()
    {
        TableManager this_00;
        int NBFKAKBLABM;
        EGAME_GOODS_TYPE OMFLOJFMKNO;
        GameTableDataStr GVar1;

        switch (this.LLADDCOAGMM)
        {
            case UI_Char_SlotExpand.eSTATE.CHAR:
                this_00 = TableManager.Instance;
                OMFLOJFMKNO = this.MIEMIHOHCDJ;
                NBFKAKBLABM = 0x49447;
                break;
            case UI_Char_SlotExpand.eSTATE.EQUIP:
                this_00 = TableManager.Instance;
                OMFLOJFMKNO = this.MIEMIHOHCDJ;
                NBFKAKBLABM = 0x49644;
                break;
            case UI_Char_SlotExpand.eSTATE.RELIC:
                this_00 = TableManager.Instance;
                OMFLOJFMKNO = this.MIEMIHOHCDJ;
                NBFKAKBLABM = 0x49646;
                break;
            case UI_Char_SlotExpand.eSTATE.COSTUME:
                this_00 = TableManager.Instance;
                OMFLOJFMKNO = this.MIEMIHOHCDJ;
                NBFKAKBLABM = 0x49649;
                break;
            default:
                return 0;
        }
        GVar1 = this_00.GetGameInfo(NBFKAKBLABM, (int)OMFLOJFMKNO);
        return GVar1.mValue01;
    }

    public int GetPriceValue()
    {
        TableManager this_00;
        int NBFKAKBLABM;
        EGAME_GOODS_TYPE OMFLOJFMKNO;
        GameTableDataStr GVar1;

        switch (this.LLADDCOAGMM)
        {
            case UI_Char_SlotExpand.eSTATE.CHAR:
                this_00 = TableManager.Instance;
                OMFLOJFMKNO = this.MIEMIHOHCDJ;
                NBFKAKBLABM = 0x49447;
                break;
            case UI_Char_SlotExpand.eSTATE.EQUIP:
                this_00 = TableManager.Instance;
                OMFLOJFMKNO = this.MIEMIHOHCDJ;
                NBFKAKBLABM = 0x49644;
                break;
            case UI_Char_SlotExpand.eSTATE.RELIC:
                this_00 = TableManager.Instance;
                OMFLOJFMKNO = this.MIEMIHOHCDJ;
                NBFKAKBLABM = 0x49646;
                break;
            case UI_Char_SlotExpand.eSTATE.COSTUME:
                this_00 = TableManager.Instance;
                OMFLOJFMKNO = this.MIEMIHOHCDJ;
                NBFKAKBLABM = 0x49649;
                break;
            default:
                return 0;
        }
        GVar1 = this_00.GetGameInfo(NBFKAKBLABM, (int)OMFLOJFMKNO);
        return GVar1.mValue02;
    }

    public IEnumerator StartAdd(bool plus)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        int iVar3;
        WaitForSeconds this_00;
        UI_Char_SlotExpand_Type2 this_01;
        float[] pSVar5;
        float seconds;

        int MMAPCKCHCNC = 0;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (0))
            {
                DKPPOLODFOJ = -(1);
                MMAPCKCHCNC = 0;
                if ((plus) == (false))
                {
                    iVar1 = this_01.NHPLKDHBPPO;
                    iVar2 = this_01.GetAddValue();
                    iVar1 = (iVar1) - (iVar2);
                    this_01.NHPLKDHBPPO = iVar1;
                    if ((0) < (iVar1))
                    {
                        this_01.SetNum();
                        this_01.SetText();
                        this_01.SetPrice();
                        pSVar5 = this_01.LOKNGFMCCKK;
                        if ((MMAPCKCHCNC) < (pSVar5.Length))
                        {
                            seconds = pSVar5[MMAPCKCHCNC];
                            this_00 = new(seconds);
                            HNDLHAEMIJF = this_00;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        continue;
                    }
                    if ((MMAPCKCHCNC) == (0))
                    {
                        iVar2 = this_01.GetMaxNum();
                    }
                    else
                    {
                        iVar2 = this_01.GetAddValue();
                    }
                    this_01.NHPLKDHBPPO = iVar2;
                }
                else
                {
                    iVar2 = this_01.GetCurSlot();
                    iVar1 = this_01.NHPLKDHBPPO;
                    iVar3 = this_01.GetMaxValue();
                    if (((iVar1) + (iVar2)) < (iVar3))
                    {
                        iVar1 = this_01.NHPLKDHBPPO;
                        iVar2 = this_01.GetAddValue();
                        this_01.NHPLKDHBPPO = (iVar1) + (iVar2);
                        this_01.SetNum();
                        this_01.SetText();
                        this_01.SetPrice();
                        pSVar5 = this_01.LOKNGFMCCKK;
                        if ((MMAPCKCHCNC) < (pSVar5.Length))
                        {
                            seconds = pSVar5[MMAPCKCHCNC];
                            this_00 = new(seconds);
                            HNDLHAEMIJF = this_00;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        continue;
                    }
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (1))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                if ((MMAPCKCHCNC) < ((this_01.LOKNGFMCCKK.Length) + (-(1))))
                {
                    MMAPCKCHCNC = (MMAPCKCHCNC) + (1);
                }
                if ((plus) != (false))
                {
                    iVar2 = this_01.GetCurSlot();
                    iVar1 = this_01.NHPLKDHBPPO;
                    iVar3 = this_01.GetMaxValue();
                    if (((iVar1) + (iVar2)) < (iVar3))
                    {
                        iVar1 = this_01.NHPLKDHBPPO;
                        iVar2 = this_01.GetAddValue();
                        this_01.NHPLKDHBPPO = (iVar1) + (iVar2);
                        this_01.SetNum();
                        this_01.SetText();
                        this_01.SetPrice();
                        pSVar5 = this_01.LOKNGFMCCKK;
                        if ((MMAPCKCHCNC) < (pSVar5.Length))
                        {
                            seconds = pSVar5[MMAPCKCHCNC];
                            this_00 = new(seconds);
                            HNDLHAEMIJF = this_00;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        continue;
                    }
                }
                else
                {
                LAB_01c7ddec:
                    iVar1 = this_01.NHPLKDHBPPO;
                    iVar2 = this_01.GetAddValue();
                    iVar1 = (iVar1) - (iVar2);
                    this_01.NHPLKDHBPPO = iVar1;
                    if ((0) < (iVar1))
                    {
                        this_01.SetNum();
                        this_01.SetText();
                        this_01.SetPrice();
                        pSVar5 = this_01.LOKNGFMCCKK;
                        if ((MMAPCKCHCNC) < (pSVar5.Length))
                        {
                            seconds = pSVar5[MMAPCKCHCNC];
                            this_00 = new(seconds);
                            HNDLHAEMIJF = this_00;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        continue;
                    }
                    if ((MMAPCKCHCNC) == (0))
                    {
                        iVar2 = this_01.GetMaxNum();
                    }
                    else
                    {
                        iVar2 = this_01.GetAddValue();
                    }
                    this_01.NHPLKDHBPPO = iVar2;
                }
            }
            this_01.StopAllCoroutines();
            this_01.SetNum();
            this_01.SetText();
            this_01.SetPrice();
            pSVar5 = this_01.LOKNGFMCCKK;
            if ((MMAPCKCHCNC) < (pSVar5.Length))
            {
                seconds = pSVar5[MMAPCKCHCNC];
                this_00 = new(seconds);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }

    public int GetCurSlot()
    {
        UserInfo pUVar1;
        UserInfoObj GStack_e8;

        var slot = 0;

        switch (this.LLADDCOAGMM)
        {
            case UI_Char_SlotExpand.eSTATE.CHAR:
                pUVar1 = UserInfo.Instance;
                GStack_e8 = pUVar1.UserInfoObj;
                slot = GStack_e8.mCharSlotNum;
                break;
            case UI_Char_SlotExpand.eSTATE.EQUIP:
                pUVar1 = UserInfo.Instance;
                GStack_e8 = pUVar1.UserInfoObj;
                slot = GStack_e8.mEquipmentSlotNum;
                break;
            case UI_Char_SlotExpand.eSTATE.RELIC:
                pUVar1 = UserInfo.Instance;
                GStack_e8 = pUVar1.UserInfoObj;
                slot = GStack_e8.mRelicSlotNum;
                break;
            case UI_Char_SlotExpand.eSTATE.COSTUME:
                pUVar1 = UserInfo.Instance;
                GStack_e8 = pUVar1.UserInfoObj;
                slot = GStack_e8.mCostumeSlotNum;
                break;
            default:
                break;
        }
        return slot;
    }

    public int GetMaxNum()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        UserInfo pUVar5;
        int iVar6;

        iVar2 = this.GetCurSlot();
        iVar3 = this.GetMaxValue();
        iVar6 = (iVar3) - (iVar2);
        iVar2 = this.GetPriceValue();
        iVar3 = this.GetAddValue();
        iVar1 = 0;
        if ((iVar3) != (0))
        {
            iVar1 = ((iVar2) * (iVar6)) / (iVar3);
        }
        pUVar5 = UserInfo.Instance;
        iVar2 = pUVar5.GetGoodsCount(this.MIEMIHOHCDJ);
        if ((iVar2) < (iVar1))
        {
            pUVar5 = UserInfo.Instance;
            iVar2 = pUVar5.GetGoodsCount(this.MIEMIHOHCDJ);
            iVar3 = this.GetPriceValue();
            iVar4 = this.GetAddValue();
            iVar6 = 0;
            if ((iVar3) != (0))
            {
                iVar6 = (iVar2) / (iVar3);
            }
            iVar6 = (iVar6) * (iVar4);
        }
        if ((iVar6) != (0))
        {
            return iVar6;
        }
        iVar2 = this.GetAddValue();
        return iVar2;
    }

    public int GetMaxValue()
    {
        TableManager this_00;
        int NBFKAKBLABM;
        GameTableDataStr GVar1;

        switch (this.LLADDCOAGMM)
        {
            case UI_Char_SlotExpand.eSTATE.CHAR:
                this_00 = TableManager.Instance;
                NBFKAKBLABM = 0x49446;
                break;
            case UI_Char_SlotExpand.eSTATE.EQUIP:
                this_00 = TableManager.Instance;
                NBFKAKBLABM = 0x49642;
                break;
            case UI_Char_SlotExpand.eSTATE.RELIC:
                this_00 = TableManager.Instance;
                NBFKAKBLABM = 0x49643;
                break;
            case UI_Char_SlotExpand.eSTATE.COSTUME:
                this_00 = TableManager.Instance;
                NBFKAKBLABM = 0x49648;
                break;
            default:
                return 0;
        }
        GVar1 = this_00.GetGameInfo(NBFKAKBLABM, 0);
        return GVar1.mValue01;
    }

    public void SetNum()
    {
        string LNENGBAHBKI;
        UILabel this_00;
        this_00 = this.GFMDDLDONNG;
        LNENGBAHBKI = Inlined.FUN_024e6208(this.NHPLKDHBPPO, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetPrice()
    {
        string ppSVar1;
        int iVar2;
        int OIBALPNOHPD;
        bool bVar4;
        int iVar5;
        int iVar6;
        string IPJKHGDPJFJ;
        UILabel this_00;
        string pSVar7;
        int iStack_34;

        iStack_34 = 0;
        var bVar3 = this.MIEMIHOHCDJ;
        iVar2 = this.NHPLKDHBPPO;
        iVar5 = this.GetPriceValue();
        iVar6 = this.GetAddValue();
        OIBALPNOHPD = 0;
        if ((iVar6) != (0))
        {
            OIBALPNOHPD = ((iVar5) * (iVar2)) / (iVar6);
        }
        bVar4 = UIUtilityClass.IsEnoughGoods(bVar3, OIBALPNOHPD);
        this_00 = this.PMMGHCAMOFN;
        iVar2 = this.NHPLKDHBPPO;
        ppSVar1 = "[ffffff]{0}[-]";
        if (!(bVar4))
        {
            ppSVar1 = "[ff0000]{0}[-]";
        }
        pSVar7 = ppSVar1;
        iVar5 = this.GetPriceValue();
        iVar6 = this.GetAddValue();
        iStack_34 = 0;
        if ((iVar6) != (0))
        {
            iStack_34 = ((iVar5) * (iVar2)) / (iVar6);
        }
        IPJKHGDPJFJ = Inlined.FUN_024e6208(iStack_34, "N0");
        pSVar7 = UtilityClass.StrFormat(pSVar7, IPJKHGDPJFJ);
        this_00.text = pSVar7;
        return;
    }

    public void SetText()
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar3;
        string ppSVar6;
        UILabel pUVar7;
        int iStack_4c;
        int iStack_48;
        int iStack_44;

        switch (this.LLADDCOAGMM)
        {
            case UI_Char_SlotExpand.eSTATE.CHAR:
                pUVar7 = this.HEGLAGFNBGC;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0017");
                iStack_44 = this.NHPLKDHBPPO;
                pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_44);
                pUVar7.text = pSVar3;
                pUVar7 = this.DHHJFGIOJEC;
                pTVar2 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0267";
                break;
            case UI_Char_SlotExpand.eSTATE.EQUIP:
                pUVar7 = this.HEGLAGFNBGC;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0508");
                iStack_44 = this.NHPLKDHBPPO;
                pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_44);
                pUVar7.text = pSVar3;
                pUVar7 = this.DHHJFGIOJEC;
                pTVar2 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0506";
                break;
            case UI_Char_SlotExpand.eSTATE.RELIC:
                pUVar7 = this.HEGLAGFNBGC;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0509");
                iStack_44 = this.NHPLKDHBPPO;
                pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_44);
                pUVar7.text = pSVar3;
                pUVar7 = this.DHHJFGIOJEC;
                pTVar2 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0507";
                break;
            case UI_Char_SlotExpand.eSTATE.COSTUME:
                pUVar7 = this.HEGLAGFNBGC;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0606");
                iStack_44 = this.NHPLKDHBPPO;
                pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_44);
                pUVar7.text = pSVar3;
                pUVar7 = this.DHHJFGIOJEC;
                pTVar2 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0607";
                break;
            default:
                return;
        }
        var pMVar5 = ppSVar6;
        pSVar3 = pTVar2.GetDescription(pMVar5);
        iVar1 = this.GetCurSlot();
        iStack_48 = (this.NHPLKDHBPPO) + (iVar1);
        iStack_4c = this.GetMaxValue();
        pSVar3 = UtilityClass.StrFormat_1(pSVar3, iStack_48, iStack_4c);
        pUVar7.text = pSVar3;
        return;
    }
}