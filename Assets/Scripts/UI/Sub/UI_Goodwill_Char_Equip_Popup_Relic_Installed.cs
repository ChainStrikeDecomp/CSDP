using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Goodwill_Char_Equip_Popup_Relic_Installed : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private Stat[] OGELHBGPHBJ;
    private UILabel DFFDBODADIH;
    private UILabel HMGMLAPEKHK;
    private UILabel HJBHIBKKOOE;
    private GameObject OAHILCLEDDO;
    private UILabel JCJEDEBOFAH;
    private UI_PortraitInfo_Relic PGEGLPOPJAN;
    private UIButton KKDAMIHBJKI;

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UIButton pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        Stat[] pUVar8;
        GameObject pGVar10;
        UI_PortraitInfo_Relic this_00;
        List<EventDelegate> pLVar11;
        int uVar12;
        int iStack_64;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_x");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar11 = pUVar2.onClick;
        EventDelegate.Set(pLVar11, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Enchant");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.KKDAMIHBJKI = pUVar4;
        pLVar11 = pUVar4.onClick;
        EventDelegate.Set(pLVar11, this.ClickEnchant);
        pTVar1 = this.KKDAMIHBJKI.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0202");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Clear");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar11 = pUVar2.onClick;
        EventDelegate.Set(pLVar11, this.ClickUninstall);
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0067");
        pUVar5.text = pSVar7;
        pUVar8 = new Stat[4];
        this.OGELHBGPHBJ = pUVar8;
        uVar12 = 0;
        while (true)
        {
            if ((pUVar8.Length) <= (uVar12))
            {
                break;
            }
            pUVar8 = this.OGELHBGPHBJ;
            pTVar1 = this.transform;
            iStack_64 = (uVar12) + (1);
            pSVar7 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", iStack_64);
            pTVar1 = pTVar1.Find(pSVar7);
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar8[uVar12].mLbName = pUVar5;
            pUVar8 = this.OGELHBGPHBJ;
            pUVar5 = pUVar8[uVar12].mLbName;
            pTVar1 = pUVar5.transform;
            pTVar1 = pTVar1.Find("Label_data");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar8[uVar12].mLbValue = pUVar5;
            pUVar8 = this.OGELHBGPHBJ;
            uVar12 = (uVar12) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Set Effect/Label_Set");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.DFFDBODADIH = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Trans/Label_data_Complete");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.HJBHIBKKOOE = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Trans/Label_Trans");
        pGVar10 = pTVar1.gameObject;
        this.OAHILCLEDDO = pGVar10;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Trans/Label_Trans");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("equipment07");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Trans/Label_Trans/Label_data");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.JCJEDEBOFAH = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Item");
        pGVar10 = pTVar1.gameObject;
        this_00 = pGVar10.AddComponent<UI_PortraitInfo_Relic>();
        this.PGEGLPOPJAN = this_00;
        this_00.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar5;
        return;
    }

    public void OnDisable()
    {
        UIManager this_00;
        UI_Goodwill_Char_Equip this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip) as UI_Goodwill_Char_Equip;
        this_01.SetNonSelecting();
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Relic_Installed);
        return;
    }

    public void ClickEnchant()
    {
        UIManager this_00;
        UI_Char_Equip_Relic_Trans this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Relic_Trans) as UI_Char_Equip_Relic_Trans;
        var auStack_70 = this.IADMJNAMAEE;
        var GStack_b8 = auStack_70;
        this_01.SetData(GStack_b8);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, EquipmentObj DKEENLDPPDI, GameDefine.ERELIC_SLOT MKGNKPBIJKC)
    {
        EquipmentObj GStack_68;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this.IADMJNAMAEE = DKEENLDPPDI;
        GStack_68 = DKEENLDPPDI;
        this.SetStats(GStack_68);
        return;
    }

    public void ClickUninstall()
    {
        int iVar1;
        UserInfo pUVar2;
        EquipmentObj[] pGVar3;
        TableManager pTVar4;
        string pSVar5;
        CommonMessageBox pCVar6;
        bool uVar9;
        GmsHotTimeEventObj GStack_e8;
        EquipmentGradeTable GStack_c8;

        pUVar2 = UserInfo.Instance;
        iVar1 = pUVar2.GetMaxRelicCount();
        pUVar2 = UserInfo.Instance;
        pGVar3 = pUVar2.GetUnInstalledEquips(EEQUIPMENT_SET_TYPE.NONE, EEQUIPMENT_SLOT.NONE);
        if ((iVar1) < ((pGVar3.Length) + (1)))
        {
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("guardianmanage_0133");
            pCVar6 = CommonMessageBox.Instance;
            pCVar6.ShowOk(pSVar5, string.Empty, string.Empty, null);
        }
        else
        {
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("guardianmanage_0244");
            pTVar4 = TableManager.Instance;
            GStack_c8 = pTVar4.GetEquipmentGrade(this.IADMJNAMAEE.mGrade, this.IADMJNAMAEE.mEnchantLevel);
            var nCost = GStack_c8.mRelease_price;
            pUVar2 = UserInfo.Instance;
            GStack_e8 = pUVar2.GetGmsHotTimeEvent(ChapterType.None, GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
            var lStack_80 = GStack_e8;
            uVar9 = lStack_80.Equals(new GmsHotTimeEventObj());
            if (!uVar9)
            {
                nCost = 0;
            }
            pCVar6 = CommonMessageBox.Instance;
            pSVar5 = UtilityClass.StrFormat(pSVar5, nCost);
            pCVar6.ShowYesNo(pSVar5, string.Empty, string.Empty, (HPKAGJKGDMC) =>
            {
                int LHKPECKFEBM;
                int iVar1;
                UserInfo this_00;
                NetworkManager this_01;
                HttpData_SetCharEquipmentUninstall this_02;

                if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = UserInfo.Instance;
                iVar1 = this_00.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                if ((iVar1) < (nCost))
                {
                    UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                    return;
                }
                this_01 = NetworkManager.Instance;
                iVar1 = this.IADMJNAMAEE.mUID;
                LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                this_02 = new(LHKPECKFEBM, iVar1);
                this_01.SendPacket<HttpData_SetCharEquipmentUninstall>(this_02, this.ReceiveUninstall, true);
                return;
            });
        }
        return;
    }

    public void SetStats(EquipmentObj DKEENLDPPDI)
    {
        int iVar1;
        TableManager pTVar3;
        string pSVar4;
        GameObject pGVar6;
        UI_PortraitInfo_Relic this_00;
        UILabel pUVar7;
        Stat[] pUVar8;
        long lVar10;
        EEQUIPMENT_STAT_TYPE[] pGVar11;
        int uVar12;
        int[] pIVar13;
        int uVar14;
        string local_160;
        EquipmentMainStr GStack_118;
        int local_ac;
        EquipmentObj GStack_a8;

        this_00 = this.PGEGLPOPJAN;
        GStack_a8 = DKEENLDPPDI;
        this_00.SetData(GStack_a8, false);
        pTVar3 = TableManager.Instance;
        var auStack_1a0 = pTVar3.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pUVar7 = this.HMGMLAPEKHK;
        pTVar3 = TableManager.Instance;
        local_ac = (int)auStack_1a0.mSetType;
        pSVar4 = UtilityClass.StrFormat("equipment_name_3{0:D2}00", local_ac);
        pSVar4 = pTVar3.GetDescription(pSVar4);
        pUVar7.text = pSVar4;
        uVar12 = 0;
        do
        {
            pUVar8 = this.OGELHBGPHBJ;
            var pCVar9 = pUVar8[uVar12].mLbName;
            pGVar6 = pCVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar8 = this.OGELHBGPHBJ;
            pCVar9 = pUVar8[uVar12].mLbValue;
            pGVar6 = pCVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar12 = (uVar12) + (1);
        } while ((uVar12) != (4));
        uVar14 = 0;
        while (true)
        {
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) <= (uVar14))
            {
                pTVar3 = TableManager.Instance;
                GStack_118 = pTVar3.GetEquipmentMainTable(DKEENLDPPDI.mID);
                pUVar7 = this.DFFDBODADIH;
                pSVar4 = UIUtilityClass.GetDescription_EquipSetEffect_Full(GStack_118.mSetType);
                pUVar7.text = pSVar4;
                pGVar6 = this.OAHILCLEDDO;
                iVar1 = DKEENLDPPDI.mEnchantLevel;
                UtilityClass.SetActiveSafe(pGVar6, (iVar1) != (3));
                pGVar6 = this.HJBHIBKKOOE.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, (DKEENLDPPDI.mEnchantLevel) == (3));
                pTVar3 = TableManager.Instance;
                var auStack_1a0_00 = pTVar3.GetSkillTableLevelData(GStack_118.mSkill_id, 1);
                this.HJBHIBKKOOE.text = auStack_1a0_00.mDescriptionStr;
                this.JCJEDEBOFAH.text = auStack_1a0_00.mDescriptionStr;
                return;
            }
            pUVar8 = this.OGELHBGPHBJ;
            lVar10 = uVar14;
            pUVar7 = pUVar8[lVar10].mLbName;
            pGVar6 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar8 = this.OGELHBGPHBJ;
            pUVar7 = pUVar8[lVar10].mLbValue;
            pGVar6 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar8 = this.OGELHBGPHBJ;
            if ((pUVar8.Length) <= (uVar14))
            {
                break;
            }
            pGVar11 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar7 = pUVar8[lVar10].mLbName;
            var bVar2 = pGVar11[lVar10];
            pSVar4 = UIUtilityClass.GetDescription_StatName(bVar2);
            pUVar7.text = pSVar4;
            pUVar8 = this.OGELHBGPHBJ;
            pGVar11 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar7 = pUVar8[lVar10].mLbValue;
            pIVar13 = DKEENLDPPDI.mSub_opt_value_list;
            pSVar4 = UIUtilityClass.GetDescription_StatValue_1(pGVar11[lVar10], pIVar13[lVar10]);
            pUVar7.text = pSVar4;
            uVar14 = (uVar14) + (1);
        }
    }

    public void ReceiveUninstall(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserInfo pUVar2;
        Dictionary<string, object> GDCDAPAAKAG_00;
        UIManager pUVar3;
        UI_Goodwill_Char this_00;
        CharEquipmentObj GStack_1e0;

        var uStack_60 = this.IADMJNAMAEE;
        pUVar2 = UserInfo.Instance;
        var auStack_160 = uStack_60;
        auStack_160.mUse_char_uid = 0;
        pUVar2.UpdateEquipment_1(auStack_160);
        GDCDAPAAKAG_00 = GDCDAPAAKAG["char_equipment"] as Dictionary<string, object>;
        var GStack_188 = ServerObjectParser.ParseCharEquipmentObj(GDCDAPAAKAG_00);
        var uStack_c0 = GStack_188;
        pUVar2 = UserInfo.Instance;
        GStack_1e0 = uStack_c0;
        pUVar2.UpdateCharEquip(GStack_1e0);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetCurrentMainUI() as UI_Goodwill_Char;
        this_00.Refresh();
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Relic_Installed);
            return;
        }
    }
}