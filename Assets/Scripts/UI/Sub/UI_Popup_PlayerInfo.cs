using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_PlayerInfo : BaseSubUI
{
    private Transform CJLBMPLCAEL;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private int EPBJHNPBKAB;

    public void Init(int EEMBMICGNJJ, int OMAHPJCPLCM, bool JCKAKNACCCE, CharacterObj EANLOPNHBIE)
    {
        int ODIBFCIBNMM;
        int KDOKMHPKKFB;
        TableManager pTVar1;
        Transform pTVar2;
        UILabel this_00;
        CharacterTableStr GStack_3e0;
        BattlePawnStatStr GStack_328;
        BattlePawnStatStr GStack_288;
        CharacterTableStr GStack_1c0;
        CharacterTableStr GStack_108;

        pTVar1 = TableManager.Instance;
        GStack_108 = pTVar1.GetCharacterTable(EEMBMICGNJJ);
        this.NGGAIBLPEGG = GStack_108;
        this.FHKHNNOKAMK = EANLOPNHBIE;
        GStack_1c0 = GStack_108;
        this.InitCharacterInfo(GStack_1c0, OMAHPJCPLCM, JCKAKNACCCE, new());
        ODIBFCIBNMM = this.FHKHNNOKAMK.mEnchant_level;
        KDOKMHPKKFB = this.FHKHNNOKAMK.mUltimate_transcendence_level;
        GStack_288 = UtilityClass.GetStat_Normal(EEMBMICGNJJ, OMAHPJCPLCM, ODIBFCIBNMM, KDOKMHPKKFB);
        GStack_328 = GStack_288;
        this.InitStat(GStack_328);
        GStack_3e0 = this.NGGAIBLPEGG;
        this.InitSkill(GStack_3e0, new());
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title");
        this_00 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        this_00.text = pTVar1.GetDescription("battleready0020");
        this.InitCommon();
        return;
    }

    public void Start()
    {
        Vector3 value;
        bool bVar1;
        TableManager this_00;
        ChatManager this_01;
        Transform pTVar2;
        Vector3 VStack_30;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("chat_auto_close_disable");
        if (bVar1)
        {
            this_01 = ChatManager.Instance;
            bVar1 = this_01.IsActive();
            if (bVar1)
            {
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Background");
                VStack_30 = new(0, 0, -2);
                value.z = VStack_30.z;
                value.x = VStack_30.x;
                value.y = VStack_30.y;
                pTVar2.localPosition = value;
            }
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.OnClickClose();
        return;
    }

    public void InitCharacterInfo(CharacterTableStr HPFPEOIINDC, int IJFCHKBNFIN, bool JCKAKNACCCE, EquipmentCostumeStr CDFDNGMFLDD)
    {
        bool bVar1;
        byte bVar2;
        Vector3 value;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        Transform pTVar4;
        UILabel pUVar5;
        UILabel this_00;
        TableManager pTVar6;
        UISprite pUVar7;
        GameObject pGVar8;
        string pSVar9;
        int iVar11;
        Vector3 other;
        Vector3 VStack_120;
        EquipmentCostumeStr GStack_110;

        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Name");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pUVar5.text = HPFPEOIINDC.mCharNameStr;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Lv");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Lv_Reward");
        this_00 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        OMFLOJFMKNO = pTVar6.GetAttackRangeType(HPFPEOIINDC.mAttackRangeTableID);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Moverange");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        if (JCKAKNACCCE)
        {
            pGVar8 = pUVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pGVar8 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pTVar6 = TableManager.Instance;
            pSVar9 = pTVar6.GetDescription("common0027");
            pSVar9 = UtilityClass.StrFormat(pSVar9, IJFCHKBNFIN);
            this_00.text = pSVar9;
            pGVar8 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
        }
        else
        {
            pGVar8 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pGVar8 = pUVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pTVar6 = TableManager.Instance;
            pSVar9 = pTVar6.GetDescription("common0027");
            pSVar9 = UtilityClass.StrFormat(pSVar9, IJFCHKBNFIN);
            pUVar5.text = pSVar9;
            pGVar8 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pSVar9 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
            pUVar7.spriteName = pSVar9;
        }
        bVar1 = HPFPEOIINDC.mIsAwaken;
        pTVar4 = this.transform;
        iVar11 = 0;
        do
        {
            pSVar9 = string.Concat("Character/GradeGroup/Grade", iVar11);
            pTVar4 = pTVar4.Find(pSVar9);
            pUVar7 = pTVar4.GetComponent<UISprite>();
            if ((HPFPEOIINDC.mLegendType) == (0))
            {
                pSVar9 = UIUtilityClass.GetSpriteName_Grade((bVar1) != (false));
            }
            else
            {
                pSVar9 = UIUtilityClass.GetSpriteName_GradeLegend((bVar1) != (false));
            }
            pUVar7.spriteName = pSVar9;
            pGVar8 = pUVar7.gameObject;
            bVar2 = HPFPEOIINDC.mGrade;
            UtilityClass.SetActiveSafe(pGVar8, (iVar11) < (bVar2));
            iVar11 = (iVar11) + (1);
            pTVar4 = this.transform;
        } while ((iVar11) != (6));
        pTVar4 = pTVar4.Find("Character/Portrait");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        pSVar9 = UIUtilityClass.GetSpriteName_Frame(GameDefine.EPARTY_TYPE.USER);
        pUVar7.spriteName = pSVar9;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Portrait");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        GStack_110 = CDFDNGMFLDD;
        CharRscTableStr aiStack_e8 = new();
        Inlined.FUN_01a25648(ref aiStack_e8, HPFPEOIINDC, GStack_110);
        UIUtilityClass.SetSprite(aiStack_e8.mPortraitIngame, pUVar7);
        pUVar7.MakePixelPerfect();
        pTVar4 = pUVar7.transform;
        other.z = 1.0f;
        other.x = 1.2f;
        other.y = 1.2f;
        VStack_120 = new(other.x, other.y, other.z);
        value.z = VStack_120.z;
        value.x = VStack_120.x;
        value.y = VStack_120.y;
        pTVar4.localScale = value;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Value");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar9 = UIUtilityClass.GetCharStatType(HPFPEOIINDC.mCharacterStatType);
        pUVar5.text = pSVar9;
        return;
    }

    public void InitCommon()
    {
        int iVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UIPanel this_01;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Exit");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, UI_Popup_PlayerInfo__InitCommon_b__6_0);
        pTVar2 = this.transform;
        this_01 = pTVar2.GetComponent<UIPanel>();
        iVar1 = this_01.depth;
        this.EPBJHNPBKAB = iVar1;
        return;
    }

    public void InitSkill(CharacterTableStr HPFPEOIINDC, EquipmentCostumeStr CDFDNGMFLDD)
    {
        Vector3 value;
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIGrid this_01;
        UI_Char_InfoSkill[] GDOBMJEAJEM;
        string pSVar5;
        UI_Char_InfoSkill pUVar6;
        long lVar7;
        UI_Char_InfoSkill pHVar11;
        uint uVar13;
        UI_Char_InfoSkill[] plVar14;
        Vector3 VVar15;
        CharacterTableStr GStack_218;

        var auStack_138 = HPFPEOIINDC;
        var uStack_160 = CDFDNGMFLDD;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("ToolTipPosition_Skill");
        this.CJLBMPLCAEL = pTVar2;
        if ((auStack_138.mLegendType == (0)) || ((this.NGGAIBLPEGG.mIsAwaken) == (false)) || ((this.NGGAIBLPEGG.mMaterial_type) != (0)))
        {
            pTVar2 = this.LOOBBJGDEEF.Find("UI_Popup_PlayerInfo_Btn_Change");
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
                lVar7 = uVar13;
                uVar13 = (uVar13) + (1);
                GDOBMJEAJEM[lVar7] = pUVar6;
            }
            GStack_218 = auStack_138;
            this.SetNormalSkill(GDOBMJEAJEM, GStack_218, uStack_160);
            pTVar2 = this_01.transform;
            var uStack_160_1 = new Vector3(0.8f, 0.8f, 0.8f);
            value.z = uStack_160_1.z;
            value.x = uStack_160_1.x;
            value.y = uStack_160_1.y;
            pTVar2.localScale = value;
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
            pGVar3 = pOVar9.gameObject;
            pGVar3.SetActive(true);
            var pMVar10 = new UI_Char_InfoSkill[5];
            uVar13 = 0;
            while (true)
            {
                if (pMVar10.Length <= (uVar13))
                {
                    break;
                }
                plVar14 = pMVar10;
                pTVar2 = this.LOOBBJGDEEF;
                pSVar5 = UtilityClass.StrFormat("Skills2/Skill{0}", uVar13);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                pHVar11 = pGVar3.AddComponent<UI_Char_InfoSkill>();
                plVar14[uVar13] = pHVar11;
                uVar13 = (uVar13) + (1);
            }
            pTVar2 = this.LOOBBJGDEEF.Find("UI_Popup_PlayerInfo_Btn_Change");
            var pOVar9_1 = pTVar2.GetComponent<UIToggle>();
            pGVar3 = pOVar9_1.gameObject;
            pGVar3.SetActive(true);
            EventDelegate.Set(pOVar9_1.onChange, UI_Popup_PlayerInfo_c_DisplayClass8_1__InitSkill_b__0);
        }
        return;
    }

    public void InitStat(BattlePawnStatStr NAKKKPLLKGM)
    {
        ObscuredInt value;
        int iVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Category_Attack");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common1001");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Category_Defence");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common1002");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Category_Coop");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common1003");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Category_HP");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common1004");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Data_Attack");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        value = NAKKKPLLKGM.mAttackValue;
        iVar1 = (value);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE.ATTACK, iVar1);
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Data_Defence");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        iVar1 = (NAKKKPLLKGM.mDefenseValue);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE.DEFENSE, iVar1);
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Data_Coop");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        iVar1 = (NAKKKPLLKGM.mCoopAttackValue);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE.COOP_ATTACK, iVar1);
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Data_HP");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        iVar1 = (NAKKKPLLKGM.mHPValue);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE.HP, iVar1);
        pUVar3.text = pSVar5;
        return;
    }

    public void OnClickClose()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }
}