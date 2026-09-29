using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Collection_Effect_State_Popup : BaseSubUI
{
    private GameDefine.EEQUIPMENT_STAT_TYPE KPFCPIPBCCO;
    private GameDefine.EEQUIPMENT_STAT_TYPE IFPOBHEFLKK;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.EquipmentCostumeStr NAJMBBMFFAI;
    private List<GameObject> PGMLIMNMOIP;
    private List<GameObject> NFMFFANMDLL;
    private eTYPE IJJNPDEFMJL;

    public enum eTYPE
    {
        NONE = 0,
        CHAR = 1,
        COSTUME_USE = 2,
        COSTUME_SELECT = 3
    }

    public override void Awake()
    {
        List<GameObject> pLVar1;
        Transform pTVar2;
        GameObject pDVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIButton pUVar9;
        List<EventDelegate> pLVar11;

        base.Awake();
        pLVar1 = new();
        this.PGMLIMNMOIP = pLVar1;
        pLVar1 = new();
        this.NFMFFANMDLL = pLVar1;
        this.PGMLIMNMOIP.Add(null);
        this.PGMLIMNMOIP.Add(null);
        pLVar1 = this.PGMLIMNMOIP;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_ATK/Active");
        pDVar3 = pTVar2.gameObject;
        pLVar1.Add(pDVar3);
        this.PGMLIMNMOIP.Add(null);
        pLVar1 = this.PGMLIMNMOIP;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_DEF/Active");
        pDVar3 = pTVar2.gameObject;
        pLVar1.Add(pDVar3);
        this.PGMLIMNMOIP.Add(null);
        pLVar1 = this.PGMLIMNMOIP;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_HP/Active");
        pDVar3 = pTVar2.gameObject;
        pLVar1.Add(pDVar3);
        this.PGMLIMNMOIP.Add(null);
        pLVar1 = this.PGMLIMNMOIP;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_Pincer_ATK/Active");
        pDVar3 = pTVar2.gameObject;
        pLVar1.Add(pDVar3);
        this.NFMFFANMDLL.Add(null);
        this.NFMFFANMDLL.Add(null);
        pLVar1 = this.NFMFFANMDLL;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_ATK/Disable");
        pDVar3 = pTVar2.gameObject;
        pLVar1.Add(pDVar3);
        this.NFMFFANMDLL.Add(null);
        pLVar1 = this.NFMFFANMDLL;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_DEF/Disable");
        pDVar3 = pTVar2.gameObject;
        pLVar1.Add(pDVar3);
        this.NFMFFANMDLL.Add(null);
        pLVar1 = this.NFMFFANMDLL;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_HP/Disable");
        pDVar3 = pTVar2.gameObject;
        pLVar1.Add(pDVar3);
        this.NFMFFANMDLL.Add(null);
        pLVar1 = this.NFMFFANMDLL;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_Pincer_ATK/Disable");
        pDVar3 = pTVar2.gameObject;
        pLVar1.Add(pDVar3);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title/Label_Title");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("collection_set_13");
        pUVar4.text = pSVar6;
        pDVar3 = this.PGMLIMNMOIP[6];
        pTVar2 = pDVar3.transform;
        pTVar2 = pTVar2.Find("Label_HP");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1004");
        pUVar4.text = pSVar6;
        pDVar3 = this.NFMFFANMDLL[6];
        pTVar2 = pDVar3.transform;
        pTVar2 = pTVar2.Find("Label_HP");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1004");
        pUVar4.text = pSVar6;
        pDVar3 = this.PGMLIMNMOIP[2];
        pTVar2 = pDVar3.transform;
        pTVar2 = pTVar2.Find("Label_ATK");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1001");
        pUVar4.text = pSVar6;
        pDVar3 = this.NFMFFANMDLL[2];
        pTVar2 = pDVar3.transform;
        pTVar2 = pTVar2.Find("Label_ATK");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1001");
        pUVar4.text = pSVar6;
        pDVar3 = this.PGMLIMNMOIP[4];
        pTVar2 = pDVar3.transform;
        pTVar2 = pTVar2.Find("Label_DEF");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1002");
        pUVar4.text = pSVar6;
        pDVar3 = this.NFMFFANMDLL[4];
        pTVar2 = pDVar3.transform;
        pTVar2 = pTVar2.Find("Label_DEF");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1002");
        pUVar4.text = pSVar6;
        pDVar3 = this.PGMLIMNMOIP[8];
        pTVar2 = pDVar3.transform;
        pTVar2 = pTVar2.Find("Label_Pincer_ATK");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1003");
        pUVar4.text = pSVar6;
        pDVar3 = this.NFMFFANMDLL[8];
        pTVar2 = pDVar3.transform;
        pTVar2 = pTVar2.Find("Label_Pincer_ATK");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1003");
        pUVar4.text = pSVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_ATK/Active/Toggle_Btn");
        var pOVar7 = pTVar2.GetComponent<UIToggle>();
        var tgATK = pOVar7;
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            bVar1 = tgATK.value;
            if (bVar1)
            {
                this.IFPOBHEFLKK = EEQUIPMENT_STAT_TYPE.ATTACK_RATE;
            }
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_DEF/Active/Toggle_Btn");
        pOVar7 = pTVar2.GetComponent<UIToggle>();
        var tgDEF = pOVar7;
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            bVar1 = tgDEF.value;
            if (bVar1)
            {
                this.IFPOBHEFLKK = EEQUIPMENT_STAT_TYPE.DEFENSE_RATE;
            }
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_Pincer_ATK/Active/Toggle_Btn");
        pOVar7 = pTVar2.GetComponent<UIToggle>();
        var tgPincerATK = pOVar7;
        pLVar11 = pOVar7.onChange;
        EventDelegate.Add(pLVar11, () =>
        {
            bool bVar1;
            bVar1 = tgPincerATK.value;
            if (bVar1)
            {
                this.IFPOBHEFLKK = EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE;
            }
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/List_HP/Active/Toggle_Btn");
        pOVar7 = pTVar2.GetComponent<UIToggle>();
        var tgHP = pOVar7;
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            bVar1 = tgHP.value;
            if (bVar1)
            {
                this.IFPOBHEFLKK = EEQUIPMENT_STAT_TYPE.HP_RATE;
            }
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Collection_Effect_State_Popup_Ok_Btn");
        pUVar9 = pTVar2.GetComponent<UIButton>();
        pLVar11 = pUVar9.onClick;
        EventDelegate.Add(pLVar11, () => this.ClickOk());
        pTVar2 = pUVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0001");
        pUVar4.text = pSVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Collection_Effect_State_Popup_Cancel_Btn");
        pUVar9 = pTVar2.GetComponent<UIButton>();
        pLVar11 = pUVar9.onClick;
        EventDelegate.Add(pLVar11, () => this.ClickCancel());
        pTVar2 = pUVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0008");
        pUVar4.text = pSVar6;
        return;
    }

    public void ClickCancel()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_State_Popup);
        return;
    }

    public void ClickOk()
    {
        UIManager this_00;
        CommonMessageBox pCVar2;
        TableManager pTVar3;
        string pSVar4;
        string pSVar5;
        string pSVar6;
        GameTableDataStr GStack_50;

        if ((this.KPFCPIPBCCO) == (this.IFPOBHEFLKK))
        {
            this_00 = UIManager.Instance;
            if ((this_00) != (null))
            {
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_State_Popup);
                return;
            }
        }
        if ((this.IJJNPDEFMJL) == eTYPE.CHAR)
        {
            if ((this.FHKHNNOKAMK.mCharacterStatType) == (0))
            {
                pCVar2 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("collection_set_12");
                pSVar5 = String.Empty;
                pTVar3 = TableManager.Instance;
                pSVar6 = pTVar3.GetDescription("common0003");
                pCVar2.ShowYesNo(pSVar4, pSVar5, pSVar6, (HAIGDEJKPGC) =>
                {
                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                    {
                        this.SendSetChangeCharRangeStat();
                        return;
                    }
                    return;
                });
                return;
            }
            pCVar2 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("collection_set_11");
            pTVar3 = TableManager.Instance;
            GStack_50 = pTVar3.GetGameInfo(0x4969d, 0);
            pSVar5 = Inlined.FUN_024e61d4(GStack_50.mValue01);
            pTVar3 = TableManager.Instance;
            pSVar6 = pTVar3.GetDescription("common0003");
            pCVar2.ShowYesNo_UseIcon(GameDefine.EGAME_GOODS_TYPE.ELYON, pSVar4, pSVar5, pSVar6, (IHDIMAPMCNH) =>
            {
                bool bVar1;
                TableManager this_00;
                GameTableDataStr GVar3;

                if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = TableManager.Instance;
                GVar3 = this_00.GetGameInfo(0x4969d, 0);
                bVar1 = UIUtilityClass.IsEnoughGoods(GameDefine.EGAME_GOODS_TYPE.ELYON, GVar3.mValue01);
                if (bVar1)
                {
                    this.SendSetChangeCharRangeStat();
                    return;
                }
                UIUtilityClass.ShowNotEnoughGoodsPopup(GameDefine.EGAME_GOODS_TYPE.ELYON, null, null);
                return;
            });
            return;
        }
        else
        {
            if (this.IJJNPDEFMJL != eTYPE.COSTUME_USE && this.IJJNPDEFMJL != eTYPE.COSTUME_SELECT)
            {
                return;
            }
            if ((this.NAJMBBMFFAI.mChangeCount) == (0))
            {
                pCVar2 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("collection_set_12");
                pSVar5 = String.Empty;
                pTVar3 = TableManager.Instance;
                pSVar6 = pTVar3.GetDescription("common0003");
                pCVar2.ShowYesNo(pSVar4, pSVar5, pSVar6, (HAIGDEJKPGC) =>
                {
                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                    {
                        this.SendSetChangeCostumeRangeStat();
                        return;
                    }
                    return;
                });
                return;
            }
            pCVar2 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("collection_set_11");
            pTVar3 = TableManager.Instance;
            GStack_50 = pTVar3.GetGameInfo(0x4969e, 0);
            pSVar5 = Inlined.FUN_024e61d4(GStack_50.mValue01);
            pTVar3 = TableManager.Instance;
            pSVar6 = pTVar3.GetDescription("common0003");
            pCVar2.ShowYesNo_UseIcon(GameDefine.EGAME_GOODS_TYPE.ELYON, pSVar4, pSVar5, pSVar6, (IHDIMAPMCNH) =>
            {
                bool bVar1;
                TableManager this_00;
                GameTableDataStr GVar3;

                if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = TableManager.Instance;
                GVar3 = this_00.GetGameInfo(0x4969e, 0);
                bVar1 = UIUtilityClass.IsEnoughGoods(GameDefine.EGAME_GOODS_TYPE.ELYON, GVar3.mValue01);
                if (bVar1)
                {
                    this.SendSetChangeCostumeRangeStat();
                    return;
                }
                UIUtilityClass.ShowNotEnoughGoodsPopup(GameDefine.EGAME_GOODS_TYPE.ELYON, null, null);
                return;
            });
            return;
        }
    }

    public void SetCharObj(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        ECHARACTER_STAT_TYPE ECICHKBBKHD;
        GameDefine.EEQUIPMENT_STAT_TYPE GVar2;
        int iVar3;
        UserInfo this_00;
        GameObject pDVar4;
        GameObject pGVar5;
        int index;
        CharacterObj GStack_1d0;

        this.IJJNPDEFMJL = eTYPE.CHAR;
        this.FHKHNNOKAMK = EANLOPNHBIE;
        this_00 = UserInfo.Instance;
        var auStack_110 = this.FHKHNNOKAMK;
        GStack_1d0 = auStack_110;
        ECICHKBBKHD = this_00.GetCollectionEffectStat(GStack_1d0);
        GVar2 = Helper.GetEquipmentStatType(ECICHKBBKHD);
        this.KPFCPIPBCCO = GVar2;
        this.IFPOBHEFLKK = GVar2;
        index = 0;
        while (true)
        {
            iVar3 = this.NFMFFANMDLL.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            pDVar4 = this.NFMFFANMDLL[index];
            bVar1 = pDVar4 != null;
            if (bVar1)
            {
                pDVar4 = this.NFMFFANMDLL[index];
                pDVar4.SetActive(false);
            }
            index = (index) + (1);
        }
        pDVar4 = this.PGMLIMNMOIP[(int)this.IFPOBHEFLKK];
        pGVar5 = pDVar4.gameObject;
        pGVar5.SetActive(false);
        pDVar4 = this.NFMFFANMDLL[(int)this.IFPOBHEFLKK];
        pGVar5 = pDVar4.gameObject;
        pGVar5.SetActive(true);
        return;
    }

    public void SendSetChangeCharRangeStat()
    {
        int IGABIDDCIDL;
        NetworkManager this_00;
        HttpData_SetChangeCharRangeStat this_01;
        GameDefine.ECHARACTER_STAT_TYPE HFEFCPNKIIN;

        // originally HFEFCPNKIIN was EEQUIPMENT_STAT_TYPE.
        // the conversion doesn't make any sense, it was assigning very random values to this field.
        // i strongly suspect the source used ECHARACTER_STAT_TYPE instead.
        if (IFPOBHEFLKK == EEQUIPMENT_STAT_TYPE.ATTACK_RATE)
        {
            HFEFCPNKIIN = ECHARACTER_STAT_TYPE.ATTACK;
        }
        else if (IFPOBHEFLKK == EEQUIPMENT_STAT_TYPE.DEFENSE_RATE)
        {
            HFEFCPNKIIN = ECHARACTER_STAT_TYPE.DEFENSE;
        }
        else if (IFPOBHEFLKK == EEQUIPMENT_STAT_TYPE.HP_RATE)
        {
            HFEFCPNKIIN = ECHARACTER_STAT_TYPE.HP;
        }
        else if (IFPOBHEFLKK == EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE)
        {
            HFEFCPNKIIN = ECHARACTER_STAT_TYPE.SUPPORT;
        }
        else
        {
            HFEFCPNKIIN = ECHARACTER_STAT_TYPE.ATTACK;
        }
        this_00 = NetworkManager.Instance;
        IGABIDDCIDL = this.FHKHNNOKAMK.mUID;
        this_01 = new(IGABIDDCIDL, (EEQUIPMENT_STAT_TYPE) HFEFCPNKIIN);
        this_00.SendPacket<HttpData_SetChangeCharRangeStat>(this_01, (LEKKKKHNMBI) =>
        {
            UserInfo this_00;
            Dictionary<string, object> DGHADNOFDPD;
            UIManager pUVar2;
            UI_Collection_Effect_Popup_Cha pBVar3;
            UI_Char this_01;
            CharacterObj GStack_400;
            CharacterObj GStack_280;

            this_00 = UserInfo.Instance;
            DGHADNOFDPD = LEKKKKHNMBI["char_obj"] as Dictionary<string, object>;
            GStack_280 = this_00.UpdateCharacter(DGHADNOFDPD);
            var auStack_1c0 = GStack_280;
            pUVar2 = UIManager.Instance;
            pBVar3 = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup_Cha) as UI_Collection_Effect_Popup_Cha;
            var auStack_340 = auStack_1c0;
            var auStack_100 = auStack_340;
            pBVar3.CollectionEffectSetting(auStack_100);
            pUVar2 = UIManager.Instance;
            this_01 = pUVar2.GetCurrentMainUI() as UI_Char;
            auStack_100 = auStack_1c0;
            GStack_400 = auStack_100;
            this_01.Refresh(GStack_400, false);
            this.ClickCancel();
            return;
        }, true);
        return;
    }

    public void SendSetChangeCostumeRangeStat()
    {
        int HDFGLLPJDHI;
        NetworkManager this_00;
        HttpData_SetChangeCostumeStatType this_01;

        this_00 = NetworkManager.Instance;
        HDFGLLPJDHI = this.NAJMBBMFFAI.mUID;
        var bVar1 = this.IFPOBHEFLKK;
        this_01 = new(HDFGLLPJDHI, bVar1);
        this_00.SendPacket<HttpData_SetChangeCostumeStatType>(this_01, (GDCDAPAAKAG) =>
        {
            bool bVar2;
            UserInfo pUVar3;
            Dictionary<string, object> NJHDLAAILAP;
            UIManager pUVar4;
            UI_Char this_00;
            UI_Costume_Char_Popup_Select x;
            UI_Costume_Char_Popup_Use x_00;
            EquipmentCostumeStr GStack_a8;

            pUVar3 = UserInfo.Instance;
            NJHDLAAILAP = GDCDAPAAKAG["costume_obj"] as Dictionary<string, object>;
            pUVar3.UpdateCostume(NJHDLAAILAP, true);
            pUVar4 = UIManager.Instance;
            this_00 = pUVar4.GetCurrentMainUI() as UI_Char;
            this_00.RefreshCostume(false);
            if ((this.IJJNPDEFMJL) == eTYPE.COSTUME_SELECT)
            {
                pUVar4 = UIManager.Instance;
                x = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select) as UI_Costume_Char_Popup_Select;
                bVar2 = x != null;
                if (bVar2)
                {
                    pUVar3 = UserInfo.Instance;
                    GStack_a8 = pUVar3.GetCostumeStr(this.NAJMBBMFFAI.mUID);
                    x.SetCostumeData(GStack_a8);
                }
            }
            else
            {
                if ((this.IJJNPDEFMJL) != eTYPE.COSTUME_USE)
                {
                    this.ClickCancel();
                    return;
                }
                pUVar4 = UIManager.Instance;
                x_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Use) as UI_Costume_Char_Popup_Use;
                bVar2 = x_00 != null;
                if (bVar2)
                {
                    pUVar3 = UserInfo.Instance;
                    GStack_a8 = pUVar3.GetCostumeStr(this.NAJMBBMFFAI.mUID);
                    x_00.SetCostumeData(GStack_a8);
                }
            }
            this.ClickCancel();
            return;
        }, true);
        return;
    }

    public void SetCostumeObj(EquipmentCostumeStr NJHDLAAILAP, UI_Collection_Effect_State_Popup.eTYPE EODEHPPLFGM)
    {
        bool bVar8;
        int iVar9;
        GameObject pDVar10;
        GameObject pGVar11;
        int index;

        this.IJJNPDEFMJL = EODEHPPLFGM;
        this.NAJMBBMFFAI = NJHDLAAILAP;
        var uVar1 = NJHDLAAILAP.mMainOptionType;
        this.KPFCPIPBCCO = uVar1;
        this.IFPOBHEFLKK = uVar1;
        index = 0;
        while (true)
        {
            iVar9 = this.NFMFFANMDLL.Count;
            if ((iVar9) <= (index))
            {
                break;
            }
            pDVar10 = this.NFMFFANMDLL[index];
            bVar8 = pDVar10 != null;
            if (bVar8)
            {
                pDVar10 = this.NFMFFANMDLL[index];
                pDVar10.SetActive(false);
            }
            index = (index) + (1);
        }
        pDVar10 = this.PGMLIMNMOIP[(int)this.IFPOBHEFLKK];
        bVar8 = pDVar10 != null;
        if (!(bVar8))
        {
            return;
        }
        pDVar10 = this.PGMLIMNMOIP[(int)this.IFPOBHEFLKK];
        pGVar11 = pDVar10.gameObject;
        pGVar11.SetActive(false);
        pDVar10 = this.NFMFFANMDLL[(int)this.IFPOBHEFLKK];
        pGVar11 = pDVar10.gameObject;
        pGVar11.SetActive(true);
        return;
    }
}