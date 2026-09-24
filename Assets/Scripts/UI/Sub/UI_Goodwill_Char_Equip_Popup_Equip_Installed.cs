using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Goodwill_Char_Equip_Popup_Equip_Installed : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private UILabel LJGPIBIDCMC;
    private UILabel PDEIGAGHPCD;
    private UISprite[] MCAHEPGLOOO;
    private Stat OAPEAJOILNP;
    private Stat JOFOCJNDPNI;
    private Stat[] OGELHBGPHBJ;
    private UILabel DFFDBODADIH;
    private UISprite ADPGKHJFOIO;
    private UISprite NMFAEEKEJML;
    private UISprite ELBIEHFFNCN;
    private UIButton KKDAMIHBJKI;
    private UIButton PBDKICCAIKE;
    private GameObject FGJMAIIAEPM;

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
        GameObject pGVar6;
        UISprite[] pUVar7;
        Stat[] pUVar9;
        string pSVar11;
        UISprite pUVar13;
        List<EventDelegate> pLVar14;
        int uVar15;
        int iStack_68;
        int uStack_64;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_x");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar14 = pUVar2.onClick;
        EventDelegate.Set(pLVar14, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Enchant");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.KKDAMIHBJKI = pUVar4;
        pLVar14 = pUVar4.onClick;
        EventDelegate.Set(pLVar14, this.ClickEnchant);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Awaken");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.PBDKICCAIKE = pUVar4;
        pLVar14 = pUVar4.onClick;
        EventDelegate.Set(pLVar14, this.ClickAwaken);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Clear");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar14 = pUVar2.onClick;
        EventDelegate.Set(pLVar14, this.ClickUninstall);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        if ((pTVar1) != (null))
        {
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar5;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Base/Title/Label_Enchant");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this.PDEIGAGHPCD = pUVar5;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Base/Title/Icon_WorldBoss");
            pGVar6 = pTVar1.gameObject;
            this.FGJMAIIAEPM = pGVar6;
            pUVar7 = new UISprite[6];
            this.MCAHEPGLOOO = pUVar7;
            uVar15 = 0;
            while (true)
            {
                if ((pUVar7.Length) <= (uVar15))
                {
                    break;
                }
                pUVar7 = this.MCAHEPGLOOO;
                pTVar1 = this.transform;
                uStack_64 = uVar15;
                pSVar11 = UtilityClass.StrFormat("Base/Group_Data/GradeGroup/Grade{0}", uStack_64);
                pTVar1 = pTVar1.Find(pSVar11);
                pUVar13 = pTVar1.GetComponent<UISprite>();
                pUVar7[uVar15] = pUVar13;
                pUVar7 = this.MCAHEPGLOOO;
                uVar15 = (uVar15) + (1);
            }
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Main/Label_stat1");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this.OAPEAJOILNP.mLbName = pUVar5;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Main/Label_stat1/Label_data");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this.OAPEAJOILNP.mLbValue = pUVar5;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Main/Label_stat2");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this.JOFOCJNDPNI.mLbName = pUVar5;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Main/Label_stat2/Label_data");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this.JOFOCJNDPNI.mLbValue = pUVar5;
            pUVar9 = new Stat[4];
            this.OGELHBGPHBJ = pUVar9;
            uVar15 = 0;
            while (true)
            {
                if ((pUVar9.Length) <= (uVar15))
                {
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Base/Group_Data/Set Effect/Label_Set");
                    pUVar5 = pTVar1.GetComponent<UILabel>();
                    this.DFFDBODADIH = pUVar5;
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Base/Item/Item");
                    pUVar13 = pTVar1.GetComponent<UISprite>();
                    this.ADPGKHJFOIO = pUVar13;
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Base/Item/Background");
                    pUVar13 = pTVar1.GetComponent<UISprite>();
                    this.NMFAEEKEJML = pUVar13;
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Base/Item/SetIcon");
                    if ((pTVar1) != (null))
                    {
                        pUVar13 = pTVar1.GetComponent<UISprite>();
                        this.ELBIEHFFNCN = pUVar13;
                        return;
                    }
                }
                pUVar9 = this.OGELHBGPHBJ;
                pTVar1 = this.transform;
                iStack_68 = (uVar15) + (1);
                pSVar11 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", iStack_68);
                pTVar1 = pTVar1.Find(pSVar11);
                pUVar5 = pTVar1.GetComponent<UILabel>();
                pUVar9[uVar15].mLbName = pUVar5;
                pUVar9 = this.OGELHBGPHBJ;
                pUVar5 = pUVar9[uVar15].mLbName;
                pTVar1 = pUVar5.transform;
                if ((pTVar1) == (null))
                {
                    break;
                }
                pTVar1 = pTVar1.Find("Label_data");
                pUVar5 = pTVar1.GetComponent<UILabel>();
                pUVar9[uVar15].mLbValue = pUVar5;
                pUVar9 = this.OGELHBGPHBJ;
                uVar15 = (uVar15) + (1);
            }
        }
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

    public void ClickAwaken()
    {
        UIManager this_00;
        UI_Char_Equip_Awaken this_01;
        EquipmentObj GStack_b8;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken) as UI_Char_Equip_Awaken;
        var auStack_70 = this.IADMJNAMAEE;
        GStack_b8 = auStack_70;
        this_01.SetData(GStack_b8);
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Equip_Installed);
        return;
    }

    public void ClickEnchant()
    {
        UIManager this_00;
        UI_Char_Equip_Enchant this_01;
        EquipmentObj GStack_b8;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Enchant) as UI_Char_Equip_Enchant;
        var auStack_70 = this.IADMJNAMAEE;
        GStack_b8 = auStack_70;
        this_01.SetData(GStack_b8);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, EquipmentObj DKEENLDPPDI)
    {
        this.FHKHNNOKAMK = EANLOPNHBIE;
        this.IADMJNAMAEE = DKEENLDPPDI;
        this.SetEquipIcon();
        this.SetName();
        this.SetInfo();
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

        pUVar2 = UserInfo.Instance;
        iVar1 = pUVar2.GetMaxEquipCount();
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
            pSVar5 = pTVar4.GetDescription("guardianmanage_0072");
            pTVar4 = TableManager.Instance;
            var GStack_c8 = pTVar4.GetEquipmentGrade(this.IADMJNAMAEE.mGrade, this.IADMJNAMAEE.mEnchantLevel);
            var nCost = GStack_c8.mRelease_price;
            pUVar2 = UserInfo.Instance;
            var GStack_e8 = pUVar2.GetGmsHotTimeEvent(ChapterType.None, GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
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

    public void SetEquipIcon()
    {
        TableManager this_00;
        string LNENGBAHBKI;
        UISprite pUVar1;
        int[] pIVar2;
        EquipmentMainStr GStack_a8;

        this_00 = TableManager.Instance;
        GStack_a8 = this_00.GetEquipmentMainTable(this.IADMJNAMAEE.mID);
        pUVar1 = this.ELBIEHFFNCN;
        UIUtilityClass.SetSprite_EquipSetOption(pUVar1, GStack_a8.mSetType);
        pIVar2 = this.IADMJNAMAEE.mSub_opt_value_list;
        pUVar1 = this.NMFAEEKEJML;
        LNENGBAHBKI = UIUtilityClass.GetSpriteName_EquipBackground(pIVar2.Length);
        pUVar1.spriteName = LNENGBAHBKI;
        UIUtilityClass.SetCommonRsc(this.ADPGKHJFOIO, GStack_a8.mResource);
        this.FGJMAIIAEPM.SetActive((GStack_a8.mIsWorldBoss) != (false));
        return;
    }

    public void SetInfo()
    {
        int iVar1;
        GameObject pGVar6;
        string pSVar7;
        TableManager this_00;
        UISprite[] pUVar8;
        UISprite this_01;
        UILabel pUVar9;
        Stat[] pUVar10;
        EEQUIPMENT_STAT_TYPE[] pGVar12;
        int uVar13;
        int lVar14;
        int uVar15;
        int[] pIVar16;
        EquipmentMainStr GStack_b8;
        uVar13 = 0;
        while (true)
        {
            if ((this.MCAHEPGLOOO.Length) <= (uVar13))
            {
                break;
            }
            pUVar8 = this.MCAHEPGLOOO;
            pGVar6 = pUVar8[uVar13].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar13 = (uVar13) + (1);
        }
        if (((this.IADMJNAMAEE.mSlot) != EEQUIPMENT_SLOT.SET_STONE) && ((0) < (this.IADMJNAMAEE.mGrade)))
        {
            uVar13 = 0;
            do
            {
                if ((uVar13) < (this.MCAHEPGLOOO.Length))
                {
                    pUVar8 = this.MCAHEPGLOOO;
                    pGVar6 = pUVar8[uVar13].gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, true);
                    pUVar8 = this.MCAHEPGLOOO;
                    this_01 = pUVar8[uVar13];
                    iVar1 = this.IADMJNAMAEE.mEnchantLevel;
                    pSVar7 = UIUtilityClass.GetSpriteName_Grade((iVar1) == (0x10));
                    this_01.spriteName = pSVar7;
                }
                uVar13 = (uVar13) + (1);
            } while ((uVar13) < (this.IADMJNAMAEE.mGrade));
        }
        pUVar9 = this.OAPEAJOILNP.mLbName;
        var bVar2 = this.IADMJNAMAEE.mMain_opt_type;
        pSVar7 = UIUtilityClass.GetDescription_StatName(bVar2);
        pUVar9.text = pSVar7;
        pUVar9 = this.OAPEAJOILNP.mLbValue;
        pSVar7 = UIUtilityClass.GetDescription_StatValue_1(this.IADMJNAMAEE.mMain_opt_type, this.IADMJNAMAEE.mMain_opt_value);
        pUVar9.text = pSVar7;
        pUVar9 = this.JOFOCJNDPNI.mLbName;
        var uVar3 = this.IADMJNAMAEE.mPrefix_opt_type;
        pGVar6 = pUVar9.gameObject;
        if ((uVar3) == (0))
        {
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar9 = this.JOFOCJNDPNI.mLbValue;
            pGVar6 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar9 = this.JOFOCJNDPNI.mLbValue;
            pGVar6 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar9 = this.JOFOCJNDPNI.mLbName;
            bVar2 = this.IADMJNAMAEE.mPrefix_opt_type;
            pSVar7 = UIUtilityClass.GetDescription_StatName(bVar2);
            pUVar9.text = pSVar7;
            pUVar9 = this.JOFOCJNDPNI.mLbValue;
            pSVar7 = UIUtilityClass.GetDescription_StatValue_1(this.IADMJNAMAEE.mPrefix_opt_type, this.IADMJNAMAEE.mPrefix_opt_value);
            pUVar9.text = pSVar7;
        }
        uVar15 = 0;
        do
        {
            pUVar10 = this.OGELHBGPHBJ;
            var pCVar11 = pUVar10[uVar15].mLbName;
            pGVar6 = pCVar11.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar10 = this.OGELHBGPHBJ;
            pCVar11 = pUVar10[uVar15].mLbValue;
            pGVar6 = pCVar11.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar15 = (uVar15) + (1);
        } while ((uVar15) != (4));
        uVar13 = 0;
        while (true)
        {
            pGVar12 = this.IADMJNAMAEE.mSub_opt_type_list;
            if ((pGVar12.Length) <= (uVar13))
            {
                this_00 = TableManager.Instance;
                GStack_b8 = this_00.GetEquipmentMainTable(this.IADMJNAMAEE.mID);
                pUVar9 = this.DFFDBODADIH;
                pSVar7 = UIUtilityClass.GetDescription_EquipSetEffect_Full(GStack_b8.mSetType);
                pUVar9.text = pSVar7;
                return;
            }
            pUVar10 = this.OGELHBGPHBJ;
            lVar14 = uVar13;
            pUVar9 = pUVar10[lVar14].mLbName;
            pGVar6 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar10 = this.OGELHBGPHBJ;
            pUVar9 = pUVar10[lVar14].mLbValue;
            pGVar6 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar10 = this.OGELHBGPHBJ;
            pGVar12 = this.IADMJNAMAEE.mSub_opt_type_list;
            pUVar9 = pUVar10[lVar14].mLbName;
            bVar2 = pGVar12[lVar14];
            pSVar7 = UIUtilityClass.GetDescription_StatName(bVar2);
            pUVar9.text = pSVar7;
            pUVar10 = this.OGELHBGPHBJ;
            pGVar12 = this.IADMJNAMAEE.mSub_opt_type_list;
            pUVar9 = pUVar10[lVar14].mLbValue;
            pIVar16 = this.IADMJNAMAEE.mSub_opt_value_list;
            if ((pIVar16.Length) <= (uVar13))
            {
                break;
            }
            pSVar7 = UIUtilityClass.GetDescription_StatValue_1(pGVar12[lVar14], pIVar16[lVar14]);
            pUVar9.text = pSVar7;
            uVar13 = (uVar13) + (1);
        }
    }

    public void SetName()
    {
        string pSVar1;
        UILabel pUVar2;
        EEQUIPMENT_STAT_TYPE[] pGVar3;
        EquipmentObj GStack_118;
        EquipmentObj GStack_d0;
        int local_34;

        pUVar2 = this.PDEIGAGHPCD;
        if ((this.IADMJNAMAEE.mEnchantLevel) == (0))
        {
            pSVar1 = string.Empty;
        }
        else
        {
            var auStack_88_00 = this.IADMJNAMAEE;
            GStack_d0 = auStack_88_00;
            local_34 = UIUtilityClass.GetEquipEnchant(GStack_d0);
            pSVar1 = UtilityClass.StrFormat("+{0}", local_34);
        }
        pUVar2.text = pSVar1;
        pUVar2 = this.LJGPIBIDCMC;
        var auStack_88 = this.IADMJNAMAEE;
        GStack_118 = auStack_88;
        pSVar1 = UIUtilityClass.GetEquipName(GStack_118);
        if ((pUVar2) != (null))
        {
            pUVar2.text = pSVar1;
            pUVar2 = this.LJGPIBIDCMC;
            var this_00 = pUVar2.text;
            pGVar3 = this.IADMJNAMAEE.mSub_opt_type_list;
            if ((pGVar3) != (null))
            {
                pSVar1 = this.GetQuality(pGVar3.Length);
                pSVar1 = UtilityClass.StrFormat_1("{0}-{1}", this_00, pSVar1);
                if ((pUVar2) != (null))
                {
                    pUVar2.text = pSVar1;
                    return;
                }
            }
        }
    }

    public string GetQuality(int BONFCMBAJPH)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        switch (BONFCMBAJPH)
        {
            case 0:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0001";
                break;
            case 1:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0002";
                break;
            case 2:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0003";
                break;
            case 3:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0004";
                break;
            case 4:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0005";
                break;
            default:
                return string.Empty;
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public void ReceiveUninstall(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserInfo pUVar2;
        Dictionary<string, object> GDCDAPAAKAG_00;
        UIManager pUVar3;
        UI_Char this_00;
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
        this_00 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_00.Refresh_1();
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Equip_Installed);
            return;
        }
    }
}