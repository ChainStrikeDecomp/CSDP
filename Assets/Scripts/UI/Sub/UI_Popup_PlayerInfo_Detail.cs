using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_PlayerInfo_Detail : BaseSubUI
{
    private Transform CJLBMPLCAEL;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private readonly int IPDBPLBPLCO;

    public UI_Popup_PlayerInfo_Detail()
    {
        IPDBPLBPLCO = 1;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.OnClickClose();
        return;
    }

    public void OnClickClose()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }

    public void Init(CharacterObj EANLOPNHBIE, List<EquipmentObj> JKPIFMEIOFG, CharEquipmentObj HFIKGAKHIAM)
    {
        TableManager pTVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UILabel this_01;
        string LNENGBAHBKI;
        int iVar4;
        CharEquipmentObj GStack_4e0;
        EquipmentCostumeStr pIStack_3c8;
        CharacterObj GStack_3a0;
        EquipmentCostumeStr pIStack_1f8;
        CharacterTableStr auStack_1d0;
        CharacterTableStr GStack_118;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        iVar4 = this.FHKHNNOKAMK.mID;
        pTVar1 = TableManager.Instance;
        GStack_118 = pTVar1.GetCharacterTable(iVar4);
        this.NGGAIBLPEGG = GStack_118;
        iVar4 = this.FHKHNNOKAMK.mLevel;
        auStack_1d0 = GStack_118;
        pIStack_1f8 = Inlined.FUN_01a25344(EANLOPNHBIE);
        this.InitCharacterInfo(auStack_1d0, iVar4, pIStack_1f8);
        GStack_3a0 = this.FHKHNNOKAMK;
        this.InitStat(GStack_3a0, JKPIFMEIOFG);
        iVar4 = 0xb8;
        pIStack_3c8 = Inlined.FUN_01a25344(EANLOPNHBIE);
        this.InitSkill(this.NGGAIBLPEGG, iVar4, pIStack_3c8);
        GStack_4e0 = HFIKGAKHIAM;
        this.InitInstalledSlots(JKPIFMEIOFG, GStack_4e0);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Exit");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, () =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title");
        this_01 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        LNENGBAHBKI = pTVar1.GetDescription("collection_txt_0003");
        this_01.text = LNENGBAHBKI;
        return;
    }

    public void InitInstalledSlots(List<EquipmentObj> JKPIFMEIOFG, CharEquipmentObj HFIKGAKHIAM)
    {
        CharacterObj pGVar1;
        int iVar2;
        int iVar3;
        Dictionary<EEQUIPMENT_SLOT, UI_Char_Equip_InstalledSlot> this_00;
        Transform pTVar4;
        string n;
        GameObject pGVar5;
        UI_Char_Equip_InstalledSlot pUVar6;
        TableManager this_01;
        UI_Char_Equip_InstalledSlot this_02;
        UI_Char_Equip_InstalledSlot this_03;
        CharacterObj EANLOPNHBIE;
        EquipmentObj DKEENLDPPDI;
        bool GNBOKKOFMPI;
        int iVar7;
        int uVar8;
        EquipmentObj GStack_850;
        CharacterObj GStack_808;
        EquipmentObj GStack_748;
        CharacterObj GStack_700;
        CharacterObj GStack_5f8;
        CharacterObj GStack_4f0;
        CharacterTableStr GStack_430;
        EquipmentObj GStack_378;
        CharacterObj GStack_330;
        EquipmentObj GStack_270;
        CharacterObj GStack_1e0;

        this_00 = new();
        pGVar1 = this.FHKHNNOKAMK;
        uVar8 = 2;
        EEQUIPMENT_SLOT key = EEQUIPMENT_SLOT.WEAPON;
        do
        {
            pTVar4 = this.transform;
            n = UtilityClass.StrFormat("Equip/Btn_Slot{0}", (uVar8) - (1));
            pTVar4 = pTVar4.Find(n);
            pGVar5 = pTVar4.gameObject;
            pUVar6 = pGVar5.AddComponent<UI_Char_Equip_InstalledSlot>();
            pUVar6.Init(key, UI_Char_Equip_InstalledSlot.eTYPE.SHOW_INFO, ERELIC_SLOT.NONE);
            var aGStack_120 = pGVar1;
            GStack_1e0 = aGStack_120;
            pUVar6.SetData(GStack_1e0, new());
            this_00.Add(key, pUVar6);
            key = (key) + (1);
            uVar8 = (int)key;
        } while ((uVar8) < (8));
        iVar7 = 0;
        while (true)
        {
            iVar3 = JKPIFMEIOFG.Count;
            if ((iVar3) <= (iVar7))
            {
                break;
            }
            var aGStack_120 = JKPIFMEIOFG[iVar7];
            if ((aGStack_120.mSlot) != EEQUIPMENT_SLOT.SET_STONE)
            {
                var GStack_430_00 = JKPIFMEIOFG[iVar7];
                pUVar6 = this_00[GStack_430_00.mSlot];
                GStack_270 = JKPIFMEIOFG[iVar7];
                GStack_330 = pGVar1;
                GStack_378 = GStack_270;
                pUVar6.SetData(GStack_330, GStack_378);
            }
            iVar7 = (iVar7) + (1);
        }
        this_01 = TableManager.Instance;
        GStack_430 = this_01.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Equip/Btn_Slot7");
        pGVar5 = pTVar4.gameObject;
        pUVar6 = pGVar5.AddComponent<UI_Char_Equip_InstalledSlot>();
        pUVar6.Init(EEQUIPMENT_SLOT.SET_STONE, UI_Char_Equip_InstalledSlot.eTYPE.SHOW_INFO, ERELIC_SLOT._1);
        GStack_4f0 = pGVar1;
        pUVar6.SetData(GStack_4f0, new());
        if ((GStack_430.mGrade) < (6))
        {
            GNBOKKOFMPI = true;
        }
        else
        {
            GNBOKKOFMPI = (this.FHKHNNOKAMK.mEnchant_level) < (5);
        }
        pUVar6.SetLock(GNBOKKOFMPI);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Equip/Btn_Slot8");
        pGVar5 = pTVar4.gameObject;
        this_02 = pGVar5.AddComponent<UI_Char_Equip_InstalledSlot>();
        this_02.Init(EEQUIPMENT_SLOT.SET_STONE, UI_Char_Equip_InstalledSlot.eTYPE.SHOW_INFO, ERELIC_SLOT._2);
        GStack_5f8 = pGVar1;
        this_02.SetData(GStack_5f8, new());
        this_02.SetLock((GStack_430.mTranscendence) == (0));
        iVar7 = 0;
        do
        {
            iVar3 = JKPIFMEIOFG.Count;
            if ((iVar3) <= (iVar7))
            {
                return;
            }
            iVar2 = HFIKGAKHIAM.mEquipmentAwaken_1;
            var aGStack_120 = JKPIFMEIOFG[iVar7];
            if ((iVar2) == (aGStack_120.mUID))
            {
                GStack_700 = pGVar1;
                GStack_748 = JKPIFMEIOFG[iVar7];
                EANLOPNHBIE = GStack_700;
                DKEENLDPPDI = GStack_748;
                this_03 = pUVar6;
                this_03.SetData(EANLOPNHBIE, DKEENLDPPDI);
            }
            else
            {
                iVar2 = HFIKGAKHIAM.mEquipmentAwaken_2;
                aGStack_120 = JKPIFMEIOFG[iVar7];
                if ((iVar2) == (aGStack_120.mUID))
                {
                    GStack_808 = pGVar1;
                    GStack_850 = JKPIFMEIOFG[iVar7];
                    EANLOPNHBIE = GStack_808;
                    DKEENLDPPDI = GStack_850;
                    this_03 = this_02;
                    this_03.SetData(EANLOPNHBIE, DKEENLDPPDI);
                }
            }
            iVar7 = (iVar7) + (1);
        } while (true);
    }

    public void InitSkill(CharacterTableStr HPFPEOIINDC, int LHKPECKFEBM, EquipmentCostumeStr CDFDNGMFLDD)
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIGrid this_01;
        UI_Char_InfoSkill[] GDOBMJEAJEM;
        string pSVar5;
        UI_Char_InfoSkill pUVar6;
        UI_Char_InfoSkill pHVar11;
        int uVar13;
        Vector3 VVar15;

        var auStack_138 = HPFPEOIINDC;
        var charTable = auStack_138;
        var uStack_160 = CDFDNGMFLDD;
        var costume = uStack_160;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("ToolTipPosition_Skill");
        this.CJLBMPLCAEL = pTVar2;
        if (((charTable.mLegendType == (0)) || ((this.NGGAIBLPEGG.mIsAwaken) == (false))) || ((this.NGGAIBLPEGG.mMaterial_type) != (0)))
        {
            pTVar2 = this.LOOBBJGDEEF.Find("UI_Popup_PlayerInfo_Detail_Btn_Change");
            pGVar3 = pTVar2.gameObject;
            pGVar3.SetActive(false);
            pTVar2 = this.LOOBBJGDEEF.Find("Skills2");
            pGVar3 = pTVar2.gameObject;
            pGVar3.SetActive(false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Skills");
            this_01 = pTVar2.GetComponent<UIGrid>();
            pGVar3 = this_01.gameObject;
            pGVar3.SetActive(true);
            GDOBMJEAJEM = new UI_Char_InfoSkill[5];
            uVar13 = 0;
            while (true)
            {
                if ((GDOBMJEAJEM.Length) <= (uVar13))
                {
                    break;
                }
                pTVar2 = this.transform;
                pSVar5 = UtilityClass.StrFormat("Skills/Skill{0}", uVar13);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                pUVar6 = pGVar3.AddComponent<UI_Char_InfoSkill>();
                var lVar7 = uVar13;
                uVar13 = (uVar13) + (1);
                GDOBMJEAJEM[lVar7] = pUVar6;
            }
            auStack_138 = charTable;
            var pOStack_240 = costume;
            var GStack_218 = auStack_138;
            this.SetNormalSkill(GDOBMJEAJEM, GStack_218, pOStack_240);
            pTVar2 = this_01.transform;
            Vector3 uStack_160_00 = new(0.8f, 0.8f, 0.8f);
            VVar15 = uStack_160_00;
            pTVar2.localScale = VVar15;
            var iVar12 = GDOBMJEAJEM.Length;
            if ((0) < (iVar12))
            {
                uVar13 = 0;
                do
                {
                    pGVar3 = GDOBMJEAJEM[uVar13].gameObject;
                    bVar1 = pGVar3.activeSelf;
                    if (!(bVar1))
                    {
                        pTVar2 = this_01.transform;
                        VVar15 = Vector3.one;
                        pTVar2.localScale = VVar15;
                        break;
                    }
                    iVar12 = GDOBMJEAJEM.Length;
                    uVar13 = (uVar13) + (1);
                } while ((uVar13) < (iVar12));
            }
            this_01.Reposition();
        }
        else
        {
            pTVar2 = this.LOOBBJGDEEF.Find("Skills");
            pGVar3 = pTVar2.gameObject;
            pGVar3.SetActive(false);
            pTVar2 = this.LOOBBJGDEEF.Find("Skills2");
            var pOVar9 = pTVar2.GetComponent<UIGrid>();
            var grid = pOVar9;
            pGVar3 = pOVar9.gameObject;
            pGVar3.SetActive(true);
            var pMVar10 = new UI_Char_InfoSkill[5];
            var skills = pMVar10;
            uVar13 = 0;
            while (true)
            {
                if (pMVar10.Length <= (uVar13))
                {
                    break;
                }
                pTVar2 = this.transform;
                pSVar5 = UtilityClass.StrFormat("Skills2/Skill{0}", uVar13);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                pHVar11 = pGVar3.AddComponent<UI_Char_InfoSkill>();
                skills[uVar13] = pHVar11;
                uVar13 = (uVar13) + (1);
            }
            pTVar2 = this.LOOBBJGDEEF.Find("UI_Popup_PlayerInfo_Detail_Btn_Change");
            var pOVar9_00 = pTVar2.GetComponent<UIToggle>();
            var tg = pOVar9_00;
            pGVar3 = pOVar9_00.gameObject;
            pGVar3.SetActive(true);
            tg.value = false;
            var GKMEFHBPPKM = tg.onChange;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar1;
                UIGrid pUVar2;
                UI_Char_InfoSkill[] GDOBMJEAJEM;

                bVar1 = tg.value;
                GDOBMJEAJEM = skills;
                if (bVar1)
                {
                    var auStack_f8 = charTable;
                    var uStack_120 = costume;
                    var GStack_1d8 = auStack_f8;
                    var auStack_200 = uStack_120;
                    this.SetChainSkill(GDOBMJEAJEM, GStack_1d8, auStack_200);
                }
                else
                {
                    var auStack_f8 = charTable;
                    var uStack_120 = costume;
                    var GStack_2b8 = auStack_f8;
                    var auStack_2e0 = uStack_120;
                    this.SetNormalSkill(GDOBMJEAJEM, GStack_2b8, auStack_2e0);
                }
                pUVar2 = grid;
                pUVar2.Reposition();
                return;
            });
        }
        return;
    }

    public void InitStat(CharacterObj EANLOPNHBIE, List<EquipmentObj> JKPIFMEIOFG)
    {
        int ODIBFCIBNMM;
        int KDOKMHPKKFB;
        ECHARACTER_STAT_TYPE FMDDJCAMENP;
        int GEKMACMCMKK;
        int iVar1;
        int iVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UserInfo this_00;
        ObscuredInt value;
        int iStack_1fc;
        CharacterObj GStack_1e0;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Category_Main_1");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1001");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Category_Main_2");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1002");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Category_Main_3");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1003");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Category_Main_4");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1004");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Category_Sub_1");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1005");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Category_Sub_2");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1006");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Category_Sub_3");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1007");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Category_Sub_4");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common1008");
        pUVar4.text = pSVar6;
        iVar1 = EANLOPNHBIE.mID;
        iVar2 = EANLOPNHBIE.mLevel;
        ODIBFCIBNMM = EANLOPNHBIE.mEnchant_level;
        this_00 = UserInfo.Instance;
        var auStack_120 = EANLOPNHBIE;
        GStack_1e0 = auStack_120;
        FMDDJCAMENP = this_00.GetCollectionEffectStat(GStack_1e0);
        GEKMACMCMKK = EANLOPNHBIE.mDirectionList.Count;
        var auStack_208 = Inlined.FUN_01a25344(EANLOPNHBIE);
        KDOKMHPKKFB = EANLOPNHBIE.mUltimate_transcendence_level;
        var auStack_2d0 = auStack_208;
        var auStack_2a8 = UtilityClass.GetStat_Total(iVar1, iVar2, ODIBFCIBNMM, JKPIFMEIOFG, FMDDJCAMENP, GEKMACMCMKK, auStack_2d0, KDOKMHPKKFB);
        var auStack_370 = UtilityClass.GetStat_Set(EANLOPNHBIE.mID, EANLOPNHBIE.mLevel, EANLOPNHBIE.mEnchant_level, JKPIFMEIOFG, EANLOPNHBIE.mUltimate_transcendence_level);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Data_Attack");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        iVar1 = auStack_2a8.mAttackValue;
        iVar2 = auStack_370.mAttackValue;
        pSVar6 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.ATTACK, (iVar2) + (iVar1));
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Data_Defence");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        iVar1 = auStack_2a8.mDefenseValue;
        iVar2 = auStack_370.mDefenseValue;
        pSVar6 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.DEFENSE, (iVar2) + (iVar1));
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Data_Coop");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        iVar1 = auStack_2a8.mCoopAttackValue;
        iVar2 = auStack_370.mCoopAttackValue;
        pSVar6 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.COOP_ATTACK, (iVar2) + (iVar1));
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Data_HP");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        iVar1 = auStack_2a8.mHPValue;
        iVar2 = auStack_370.mHPValue;
        pSVar6 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.HP, (iVar2) + (iVar1));
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Data_Property");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        iVar1 = auStack_2a8.mCriticalRate;
        iVar2 = auStack_370.mCriticalRate;
        iVar1 = Mathf.Min((iVar2) + (iVar1), 100);
        pSVar6 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.CRITICAL_HIT, iVar1);
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Data_Damage");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        iVar1 = auStack_2a8.mCriticalDamageRate;
        iVar2 = auStack_370.mCriticalDamageRate;
        pSVar6 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, (iVar2) + (iVar1));
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Data_Hit");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        iVar1 = auStack_2a8.mSpellHitRate;
        iVar2 = auStack_370.mSpellHitRate;
        pSVar6 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.SPELL_HIT, (iVar2) + (iVar1));
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Stat/Label_Data_Resistance");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        iVar1 = auStack_2a8.mSpellResistanceRate;
        iVar2 = auStack_370.mSpellResistanceRate;
        pSVar6 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.SPELL_RESISTANCE, (iVar2) + (iVar1));
        pUVar4.text = pSVar6;
        return;
    }

    public void InitCharacterInfo(CharacterTableStr HPFPEOIINDC, int IJFCHKBNFIN, EquipmentCostumeStr CDFDNGMFLDD)
    {
        bool bVar2;
        Vector3 value;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UISprite pUVar9;
        GameObject BGPFPBHEKJL;
        int iVar10;
        Vector3 VStack_120;
        EquipmentCostumeStr GStack_110;

        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Name");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pUVar5.text = HPFPEOIINDC.mCharNameStr;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Lv");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0027");
        pSVar7 = UtilityClass.StrFormat(pSVar7, IJFCHKBNFIN);
        pUVar5.text = pSVar7;
        var bVar1 = HPFPEOIINDC.mGrade;
        bVar2 = HPFPEOIINDC.mIsAwaken;
        pTVar4 = this.transform;
        iVar10 = 0;
        do
        {
            pSVar7 = string.Concat("Character/GradeGroup/Grade", iVar10);
            pTVar4 = pTVar4.Find(pSVar7);
            pUVar9 = pTVar4.GetComponent<UISprite>();
            if ((HPFPEOIINDC.mLegendType) == (0))
            {
                pSVar7 = UIUtilityClass.GetSpriteName_Grade((bVar2) != (false));
            }
            else
            {
                pSVar7 = UIUtilityClass.GetSpriteName_GradeLegend((bVar2) != (false));
            }
            pUVar9.spriteName = pSVar7;
            BGPFPBHEKJL = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar10) < (bVar1));
            iVar10 = (iVar10) + (1);
            pTVar4 = this.transform;
        } while ((iVar10) != (6));
        pTVar4 = pTVar4.Find("Character/Portrait");
        pUVar9 = pTVar4.GetComponent<UISprite>();
        pSVar7 = UIUtilityClass.GetSpriteName_Frame(EPARTY_TYPE.USER);
        pUVar9.spriteName = pSVar7;
        pTVar6 = TableManager.Instance;
        OMFLOJFMKNO = pTVar6.GetAttackRangeType(HPFPEOIINDC.mAttackRangeTableID);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Moverange");
        pUVar9 = pTVar4.GetComponent<UISprite>();
        pSVar7 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
        pUVar9.spriteName = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Portrait");
        pUVar9 = pTVar4.GetComponent<UISprite>();
        GStack_110 = CDFDNGMFLDD;
        CharRscTableStr aiStack_e8 = new();
        Inlined.FUN_01a25648(ref aiStack_e8, HPFPEOIINDC, GStack_110);
        UIUtilityClass.SetSprite(aiStack_e8.mPortraitSprite, pUVar9);
        if ((pUVar9) != (null))
        {
            pUVar9.MakePixelPerfect();
            pTVar4 = pUVar9.transform;
            VStack_120 = new(1.2f, 1.2f, 1.0f);
            value.z = VStack_120.z;
            value.x = VStack_120.x;
            value.y = VStack_120.y;
            pTVar4.localScale = value;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Character/Label_Value");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pSVar7 = UIUtilityClass.GetCharStatType(HPFPEOIINDC.mCharacterStatType);
            pUVar5.text = pSVar7;
            return;
        }
    }

    public void SetNormalSkill(UI_Char_InfoSkill[] GDOBMJEAJEM, CharacterTableStr HPFPEOIINDC, EquipmentCostumeStr CDFDNGMFLDD)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        TableManager pTVar6;
        GameObject pGVar8;
        int uVar9;
        int uVar10;
        int[] pIVar11;
        UI_Char_InfoSkill pUVar12;
        SkillInfoInCharacterTableStr GVar13;

        uVar10 = 0;
        while (true)
        {
            if ((GDOBMJEAJEM.Length) <= (uVar10))
            {
                break;
            }
            pGVar8 = GDOBMJEAJEM[uVar10].gameObject;
            pGVar8.SetActive(false);
            uVar10 = (uVar10) + (1);
        }
        iVar3 = 0;
        while (true)
        {
            iVar2 = HPFPEOIINDC.mSkillInfoList.Count;
            if ((iVar2) <= (iVar3))
            {
                break;
            }
            GVar13 = HPFPEOIINDC.mSkillInfoList[iVar3];
            if ((GVar13.mNaturalTypeEnum) == ESKILL_NATURAL_TYPE.LEADER_SKILL)
            {
                pTVar6 = TableManager.Instance;
                iVar2 = Inlined.FUN_01a257f8(HPFPEOIINDC);
                var auStack_1a0 = pTVar6.GetSkillTable(iVar2);
                var auStack_c8 = auStack_1a0;
                pUVar12 = GDOBMJEAJEM[0];
                var uStack_210 = auStack_c8;
                var GStack_2a8 = uStack_210;
                iVar2 = this.FHKHNNOKAMK.mSkill_leader_level;
                var uStack_240 = CDFDNGMFLDD;
                var uStack_2d0 = uStack_240;
                pUVar12.SetData(GStack_2a8, iVar2, this.ShowSkillInfo, true, uStack_2d0, false);
                pGVar8 = GDOBMJEAJEM[0].gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
            }
            iVar3 = (iVar3) + (1);
        }
        iVar3 = Inlined.FUN_01a258dc(HPFPEOIINDC);
        if ((0) < (iVar3))
        {
            uVar9 = 0;
            uVar10 = 1;
            do
            {
                pIVar11 = this.FHKHNNOKAMK.mSkillLevels;
                iVar2 = pIVar11[uVar9];
                pTVar6 = TableManager.Instance;
                iVar3 = Inlined.FUN_01a259a0(HPFPEOIINDC, uVar9, out _);
                var auStack_1a0 = pTVar6.GetSkillTable(iVar3);
                bVar1 = auStack_1a0.mIsHideSkill;
                var uStack_d8 = auStack_1a0;
                if ((bVar1) == (false))
                {
                    pUVar12 = GDOBMJEAJEM[uVar10];
                    var uStack_240 = uStack_d8;
                    var uStack_210 = CDFDNGMFLDD;
                    var auStack_338 = uStack_240;
                    var auStack_360 = uStack_210;
                    pUVar12.SetData(auStack_338, iVar2, this.ShowSkillInfo, true, auStack_360, false);
                    pUVar12 = GDOBMJEAJEM[uVar10];
                    pGVar8 = pUVar12.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    uVar10 = (uVar10) + (1);
                }
                iVar4 = Inlined.FUN_01a258dc(HPFPEOIINDC);
                iVar3 = (uVar9) + (2);
                uVar9 = (uVar9) + (1);
            } while ((iVar3) <= (iVar4));
        }
        return;
    }

    public void ShowSkillInfo()
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartShowSKillInfo();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public IEnumerator StartShowSKillInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar3;
        int ABHFMFJJJKM;
        UIManager this_00;
        UI_Popup_Skill_Tooltip pUVar4;
        UI_Char_InfoSkill this_02;
        Transform this_03;
        UI_Char_InfoSkill y;
        UI_Popup_PlayerInfo_Detail pUVar7;
        Vector3 value;
        SkillTableStr GStack_2b0;
        CharacterTableStr GStack_248;
        SkillTableStr GStack_190;

        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;
        UI_Char_InfoSkill OGABLPCPKMI = null;

        while (true)
        {
            pUVar7 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                pUVar4 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                if ((pUVar4) == (null))
                {
                    IOMKFNNJCEB = null;
                }
                IOMKFNNJCEB = pUVar4;
                pUVar4.Init();
                OGABLPCPKMI = null;
            }
            var this_01 = Inlined.FUN_0161ee04(UICamera.lastHit);
            this_02 = this_01.GetComponent<UI_Char_InfoSkill>();
            bVar3 = this_02 != null;
            if (bVar3)
            {
                y = OGABLPCPKMI;
                bVar3 = this_02 != y;
                if (bVar3)
                {
                    pUVar4 = IOMKFNNJCEB;
                    var auStack_128 = pUVar7.NGGAIBLPEGG;
                    var sVar2 = pUVar7.NGGAIBLPEGG.mAttackRangeTableID;
                    GStack_190 = this_02.mTableSkill;
                    ABHFMFJJJKM = this_02.mSkillLevel;
                    GStack_248 = auStack_128;
                    GStack_2b0 = GStack_190;
                    pUVar4.SetData_1(GStack_248, sVar2, GStack_2b0, ABHFMFJJJKM);
                    this_03 = IOMKFNNJCEB.transform;
                    value = pUVar7.CJLBMPLCAEL.position;
                    this_03.position = value;
                    OGABLPCPKMI = this_02;
                }
            }
            bVar3 = this_02 == null;
            if (!(bVar3))
            {
                bVar3 = UtilityClass.GetMouseButtonUp();
                if (!(bVar3))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((IOMKFNNJCEB) != (null))
            {
                IOMKFNNJCEB.FadeOut();
                yield break;
            }
        }
    }

    public void SetChainSkill(UI_Char_InfoSkill[] GDOBMJEAJEM, CharacterTableStr HPFPEOIINDC, EquipmentCostumeStr CDFDNGMFLDD)
    {
        int uVar1;
        bool bVar2;
        int iVar3;
        TableManager this_00;
        GameObject pGVar5;
        int uVar6;
        UI_Char_InfoSkill pUVar7;

        uVar6 = 0;
        while (true)
        {
            uVar1 = GDOBMJEAJEM.Length;
            if ((uVar1) <= (uVar6))
            {
                break;
            }
            pGVar5 = GDOBMJEAJEM[uVar6].gameObject;
            pGVar5.SetActive(false);
            uVar6 = (uVar6) + (1);
        }
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                var auStack_2a8 = HPFPEOIINDC;
                var GStack_180 = auStack_2a8;
                iVar3 = UIUtilityClass.GetChainSkillId(GStack_180, uVar6);
                if ((iVar3) == (0))
                {
                    pGVar5 = GDOBMJEAJEM[uVar6].gameObject;
                    bVar2 = false;
                }
                else
                {
                    this_00 = TableManager.Instance;
                    var GStack_1e8 = this_00.GetSkillTable(iVar3);
                    var auStack_c8 = GStack_1e8;
                    var GStack_368 = this.FHKHNNOKAMK;
                    iVar3 = UIUtilityClass.GetChainSkillLv(GStack_368, uVar6);
                    if ((iVar3) == (0))
                    {
                        iVar3 = 1;
                    }
                    var GStack_428 = this.FHKHNNOKAMK;
                    bVar2 = UIUtilityClass.IsOpenedChainSkill(GStack_428, uVar6);
                    pUVar7 = GDOBMJEAJEM[uVar6];
                    GStack_1e8 = auStack_c8;
                    var uStack_450 = CDFDNGMFLDD;
                    var GStack_4b8 = GStack_1e8;
                    var auStack_4e0 = uStack_450;
                    pUVar7.SetData(GStack_4b8, iVar3, this.ShowSkillInfo, true, auStack_4e0, !bVar2);
                    pUVar7 = GDOBMJEAJEM[uVar6];
                    pGVar5 = pUVar7.gameObject;
                    bVar2 = true;
                }
                pGVar5.SetActive(bVar2);
                uVar6 = (uVar6) + (1);
            } while ((uVar6) < (GDOBMJEAJEM.Length));
        }
        return;
    }
}