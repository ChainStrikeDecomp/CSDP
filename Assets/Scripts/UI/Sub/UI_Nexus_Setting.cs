using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

[CanBack]
public class UI_Nexus_Setting : BaseSubUI
{
    private UI_Nexus_Setting_Stat KGGHMJMPDAL;
    private UI_Nexus_Setting_Buff BINAEGOPHLO;
    private GameObject[] NJHLCLKBOHE;
    private UILabel JNOCGLGJCKH;
    private UILabel LJGPIBIDCMC;
    private UISprite ADPGKHJFOIO;
    private Dictionary<GameDefine.ECHAR_STAT_TYPE, UILabel> NMBLGHBCDMJ;
    private GameObject GDOECNAGGFK;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        UserInfo this_00;
        GameObject pGVar7;
        UI_Nexus_Setting_Stat this_01;
        UI_Nexus_Setting_Buff this_02;
        List<EventDelegate> pLVar10;
        NexusObj GStack_d0;
        NexusObj GStack_a0;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battle0060");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab1/Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0033");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab1/Checkmark/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0033");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab2/Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battle0052");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Btn_Tab2/Checkmark/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battle0052");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Exit");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, this.ClickClose);
        this_00 = UserInfo.Instance;
        GStack_a0 = this_00.mNexusObj;
        var uStack_70 = GStack_a0;
        this.InitNexusInfo();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp");
        pGVar7 = pTVar1.gameObject;
        this_01 = pGVar7.AddComponent<UI_Nexus_Setting_Stat>();
        this.KGGHMJMPDAL = this_01;
        this_01.InitStatGraph();
        this_01.InitStatButtons();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Buff");
        pGVar7 = pTVar1.gameObject;
        this_02 = pGVar7.AddComponent<UI_Nexus_Setting_Buff>();
        this.BINAEGOPHLO = this_02;
        this_02.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Tutorial");
        pGVar7 = pTVar1.gameObject;
        this.GDOECNAGGFK = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        GStack_d0 = uStack_70;
        this.Refresh(GStack_d0);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_guide");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x27740, false, null);
            return;
        });
        return;
    }

    public UI_Nexus_Setting()
    {
        GameObject[] pGVar1;
        Dictionary<ECHAR_STAT_TYPE, UILabel> this_00;

        pGVar1 = new GameObject[6];
        this.NJHLCLKBOHE = pGVar1;
        this_00 = new();
        this.NMBLGHBCDMJ = this_00;
        return;
    }

    public void ClickClose()
    {
        eMAIN_UI UVar2;
        UI_Pvp.eSTATE UVar3;
        UIManager pUVar4;
        UI_Pvp this_00;
        UI_Pvp_Defense this_01;

        pUVar4 = UIManager.Instance;
        pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Nexus_Setting);
        pUVar4 = UIManager.Instance;
        UVar2 = pUVar4.GetCurrentMainUiType();
        if ((UVar2) == (UIManager.eMAIN_UI.UI_Pvp))
        {
            pUVar4 = UIManager.Instance;
            this_00 = pUVar4.GetCurrentMainUI() as UI_Pvp;
            UVar3 = this_00.mCurState;
            if ((UVar3) == (UI_Pvp.eSTATE.DEFENSE))
            {
                pUVar4 = UIManager.Instance;
                this_01 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Pvp_Defense) as UI_Pvp_Defense;
                this_01.UpdateNexus();
            }
        }
        return;
    }

    public void InitNexusInfo()
    {
        GameObject pGVar1;
        Transform pTVar4;
        UISprite pUVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        UILabel pUVar12;
        Dictionary<ECHAR_STAT_TYPE, UILabel> pDVar13;
        int uVar14;
        GameObject[] pGVar15;
        int uStack_54;

        uVar14 = 0;
        while (true)
        {
            if ((this.NJHLCLKBOHE.Length) <= (uVar14))
            {
                break;
            }
            pGVar15 = this.NJHLCLKBOHE;
            pTVar4 = this.transform;
            uStack_54 = uVar14;
            pSVar8 = UtilityClass.StrFormat("Nexus/GradeGroup/Grade{0}", uStack_54);
            pTVar4 = pTVar4.Find(pSVar8);
            pGVar1 = pTVar4.gameObject;
            pGVar15[uVar14] = pGVar1;
            pGVar15 = this.NJHLCLKBOHE;
            UtilityClass.SetActiveSafe(pGVar15[uVar14], false);
            uVar14 = (uVar14) + (1);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Nexus/Portrait");
        pUVar5 = pTVar4.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Nexus/Label_Lv");
        pUVar6 = pTVar4.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar6;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Nexus/Label_Name");
        pUVar6 = pTVar4.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar6;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Label_Stat/Label_Category_Main");
        pUVar6 = pTVar4.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1001");
        pTVar7 = TableManager.Instance;
        pSVar9 = pTVar7.GetDescription("common1002");
        pTVar7 = TableManager.Instance;
        pSVar10 = pTVar7.GetDescription("common1003");
        pTVar7 = TableManager.Instance;
        pSVar11 = pTVar7.GetDescription("common1004");
        pSVar8 = UtilityClass.StrFormat_3("{0}\n{1}\n{2}\n{3}", pSVar8, pSVar9, pSVar10, pSVar11);
        pUVar6.text = pSVar8;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Label_Stat/Label_Category_Sub");
        pUVar6 = pTVar4.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1005");
        pTVar7 = TableManager.Instance;
        pSVar9 = pTVar7.GetDescription("common1006");
        pTVar7 = TableManager.Instance;
        pSVar10 = pTVar7.GetDescription("common1007");
        pTVar7 = TableManager.Instance;
        pSVar11 = pTVar7.GetDescription("common1008");
        pSVar8 = UtilityClass.StrFormat_3("{0}\n{1}\n{2}\n{3}", pSVar8, pSVar9, pSVar10, pSVar11);
        pUVar6.text = pSVar8;
        pDVar13 = this.NMBLGHBCDMJ;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Label_Stat/Label_Data_Attack");
        pUVar12 = pTVar4.GetComponent<UILabel>();
        pDVar13.Add(ECHAR_STAT_TYPE.ATTACK, pUVar12);
        pDVar13 = this.NMBLGHBCDMJ;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Label_Stat/Label_Data_Defence");
        pUVar12 = pTVar4.GetComponent<UILabel>();
        pDVar13.Add(ECHAR_STAT_TYPE.DEFENSE, pUVar12);
        pDVar13 = this.NMBLGHBCDMJ;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Label_Stat/Label_Data_Coop");
        pUVar12 = pTVar4.GetComponent<UILabel>();
        pDVar13.Add(ECHAR_STAT_TYPE.COOP_ATTACK, pUVar12);
        pDVar13 = this.NMBLGHBCDMJ;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Label_Stat/Label_Data_HP");
        if ((pTVar4) != (null))
        {
            pUVar12 = pTVar4.GetComponent<UILabel>();
            pDVar13.Add(ECHAR_STAT_TYPE.HP, pUVar12);
            pDVar13 = this.NMBLGHBCDMJ;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Label_Stat/Label_Data_Property");
            pUVar12 = pTVar4.GetComponent<UILabel>();
            pDVar13.Add(ECHAR_STAT_TYPE.CRITICAL_HIT, pUVar12);
            pDVar13 = this.NMBLGHBCDMJ;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Label_Stat/Label_Data_Damage");
            pUVar12 = pTVar4.GetComponent<UILabel>();
            pDVar13.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, pUVar12);
            pDVar13 = this.NMBLGHBCDMJ;
            pTVar4 = this.transform;
            if ((pTVar4) != (null))
            {
                pTVar4 = pTVar4.Find("Label_Stat/Label_Data_Hit");
                pUVar12 = pTVar4.GetComponent<UILabel>();
                pDVar13.Add(ECHAR_STAT_TYPE.SPELL_HIT, pUVar12);
                pDVar13 = this.NMBLGHBCDMJ;
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Label_Stat/Label_Data_Resistance");
                if ((pTVar4) != (null))
                {
                    pUVar12 = pTVar4.GetComponent<UILabel>();
                    if ((pDVar13) != (null))
                    {
                        pDVar13.Add(ECHAR_STAT_TYPE.SPELL_RESISTANCE, pUVar12);
                        return;
                    }
                }
            }
        }
    }

    public void Refresh(NexusObj MMHECMHAGNH)
    {
        UI_Nexus_Setting_Buff this_00;
        UI_Nexus_Setting_Stat this_01;
        NexusObj GStack_c0;
        NexusObj GStack_90;
        NexusObj GStack_60;

        GStack_c0 = MMHECMHAGNH;
        this.SetNexusInfo(GStack_c0);
        GStack_90 = MMHECMHAGNH;
        this_01 = this.KGGHMJMPDAL;
        GStack_60 = GStack_90;
        this_01.SetStatButtons(GStack_60);
        this_01.SetStatGraph(GStack_90);
        this_00 = this.BINAEGOPHLO;
        GStack_60 = MMHECMHAGNH;
        this_00.SetBuffGraph(GStack_60);
        GStack_90 = MMHECMHAGNH;
        this_00.SetBuffButtons(GStack_90);
        return;
    }

    public void SetNexusInfo(NexusObj MMHECMHAGNH)
    {
        Vector3 value;
        int iVar1;
        TableManager pTVar3;
        Transform this_00;
        string pSVar5;
        GameObject[] pGVar6;
        GameObject BGPFPBHEKJL;
        UILabel pUVar7;
        int uVar8;
        UISprite pUVar9;
        Vector3 VStack_1e0;
        CharacterTableStr GStack_118;

        pTVar3 = TableManager.Instance;
        var auStack_1d0 = pTVar3.GetCharacterTable(MMHECMHAGNH.mId);
        GStack_118 = auStack_1d0;
        if ((GStack_118.mGrade) != (0))
        {
            uVar8 = 0;
            do
            {
                pGVar6 = this.NJHLCLKBOHE;
                BGPFPBHEKJL = pGVar6[uVar8];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                uVar8 = (uVar8) + (1);
            } while ((uVar8) < (GStack_118.mGrade));
        }
        pTVar3 = TableManager.Instance;
        iVar1 = Inlined.FUN_01a25718(GStack_118);
        var auStack_1d0_00 = pTVar3.GetCharResourceTable(iVar1);
        pUVar9 = this.ADPGKHJFOIO;
        UIUtilityClass.SetSprite(auStack_1d0_00.mPortraitIngame, pUVar9);
        pUVar9 = this.ADPGKHJFOIO;
        pUVar9.MakePixelPerfect();
        this_00 = this.ADPGKHJFOIO.transform;
        VStack_1e0 = new(1.2f, 1.2f, 1.0f);
        value.z = VStack_1e0.z;
        value.x = VStack_1e0.x;
        value.y = VStack_1e0.y;
        this_00.localScale = value;
        var uVar2 = Inlined.FUN_01b27328(MMHECMHAGNH);
        pUVar7 = this.JNOCGLGJCKH;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("battleready0021");
        var uStack_54 = uVar2;
        pSVar5 = UtilityClass.StrFormat(pSVar5, uStack_54);
        pUVar7.text = pSVar5;
        this.LJGPIBIDCMC.text = GStack_118.mCharNameStr;
        pUVar7 = this.NMBLGHBCDMJ[ECHAR_STAT_TYPE.ATTACK];
        pTVar3 = TableManager.Instance;
        iVar1 = pTVar3.GetNexusAttack(GStack_118.mGrade, MMHECMHAGNH.mAttack_level);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.ATTACK, iVar1);
        pUVar7.text = pSVar5;
        pUVar7 = this.NMBLGHBCDMJ[ECHAR_STAT_TYPE.DEFENSE];
        pTVar3 = TableManager.Instance;
        iVar1 = pTVar3.GetNexusDefense(GStack_118.mGrade, MMHECMHAGNH.mDefense_level);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.DEFENSE, iVar1);
        pUVar7.text = pSVar5;
        pUVar7 = this.NMBLGHBCDMJ[ECHAR_STAT_TYPE.COOP_ATTACK];
        pSVar5 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.COOP_ATTACK, 0);
        pUVar7.text = pSVar5;
        pUVar7 = this.NMBLGHBCDMJ[ECHAR_STAT_TYPE.HP];
        pTVar3 = TableManager.Instance;
        iVar1 = pTVar3.GetNexusHP(GStack_118.mGrade, MMHECMHAGNH.mHp_level);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.HP, iVar1);
        pUVar7.text = pSVar5;
        pUVar7 = this.NMBLGHBCDMJ[ECHAR_STAT_TYPE.CRITICAL_HIT];
        pTVar3 = TableManager.Instance;
        iVar1 = pTVar3.GetNexusCriticalRate(GStack_118.mGrade, MMHECMHAGNH.mCritical_rate_level);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.CRITICAL_HIT, iVar1);
        pUVar7.text = pSVar5;
        pUVar7 = this.NMBLGHBCDMJ[ECHAR_STAT_TYPE.CRITICAL_DAMAGE];
        pTVar3 = TableManager.Instance;
        iVar1 = pTVar3.GetNexusCriticalDamageRate(GStack_118.mGrade, MMHECMHAGNH.mCritical_damage_rate_level);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, iVar1);
        pUVar7.text = pSVar5;
        pUVar7 = this.NMBLGHBCDMJ[ECHAR_STAT_TYPE.SPELL_HIT];
        pSVar5 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.SPELL_HIT, 0);
        pUVar7.text = pSVar5;
        pUVar7 = this.NMBLGHBCDMJ[ECHAR_STAT_TYPE.SPELL_RESISTANCE];
        pTVar3 = TableManager.Instance;
        iVar1 = pTVar3.GetNexusSpellResistanceRate(GStack_118.mGrade, MMHECMHAGNH.mSpell_resistance_rate_level);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.SPELL_RESISTANCE, iVar1);
        pUVar7.text = pSVar5;
        return;
    }

    public void PlayVFXTutorial(bool PDDAFEAEAKA)
    {
        int iVar1;
        bool bVar2;
        string n;
        Transform pTVar3;
        TweenScale this_00;
        TweenAlpha this_01;
        GameObject BGPFPBHEKJL;
        Object x;
        int iVar4;
        float fVar5;
        int iStack_74;

        BGPFPBHEKJL = this.GDOECNAGGFK;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, PDDAFEAEAKA);
        x = this.GDOECNAGGFK;
        bVar2 = x != null;
        if ((bVar2) && (PDDAFEAEAKA))
        {
            iVar4 = 0;
            do
            {
                iVar1 = (iVar4) + (1);
                iStack_74 = iVar1;
                n = UtilityClass.StrFormat("Brim_{0}", iStack_74);
                pTVar3 = this.GDOECNAGGFK.transform;
                pTVar3 = pTVar3.Find(n);
                this_00 = pTVar3.GetComponent<TweenScale>();
                pTVar3 = this.GDOECNAGGFK.transform;
                pTVar3 = pTVar3.Find(n);
                this_01 = pTVar3.GetComponent<TweenAlpha>();
                fVar5 = ((iVar4) * (0.3f)) + (0.1f);
                this_00.duration = 0.35f;
                this_00.delay = fVar5;
                this_00.ignoreTimeScale = true;
                this_00.ResetToBeginning();
                this_00.PlayForward();
                this_01.duration = 0.35f;
                this_01.delay = fVar5;
                this_01.ignoreTimeScale = true;
                this_01.ResetToBeginning();
                this_01.PlayForward();
                iVar4 = iVar1;
            } while ((iVar1) != (6));
        }
        return;
    }
}