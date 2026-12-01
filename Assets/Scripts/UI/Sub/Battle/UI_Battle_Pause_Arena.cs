using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Battle_Pause_Arena : BaseSubUI
{
    private GameObject HPFJAGBIOMK;
    private GameObject IOJPCJIFHJD;
    private UIToggle NPGIAPMPMKN;
    private UIToggle MIFLKBGPICL;

    public void OnEnable()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }

    public override void CustomBackFunction()
    {
        GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE IHNKCJCFOPN;
        GameObject BGPFPBHEKJL;
        TimeController this_00;
        GameInfo this_01;
        GameInfo this_02;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = TimeController.Instance;
        this_00.NotifyGamePause(false);
        this_01 = GameInfo.Instance;
        this_02 = GameInfo.Instance;
        IHNKCJCFOPN = this_02.GetAICustomizingTargetOptionTypeEnum();
        this_01.SetAICustomizingTargetOptionTypeEnum(IHNKCJCFOPN);
        return;
    }

    public void Init(Action INKMIGFKDBA)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        UIButton pUVar4;
        string pSVar6;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Label -Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        var method_00 = pTVar3.GetDescription("battle0065");
        pUVar2.text = method_00;
        this.InitAutoTarget();
        this.InitGraphic();
        this.InitSound();
        this.InitSkillDirection();
        this.InitBossDirection();
        this.InitSaveMode();
        this.InitVibration();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Button_Stop");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        // INKMIGFKDBA
        EventDelegate.Set(pUVar4.onClick, () => ClickStop(INKMIGFKDBA));
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Button_Stop/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar6 = pTVar3.GetDescription("battle0012");
        pUVar2.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Button_Resume");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, ClickResume);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Button_Resume/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar6 = pTVar3.GetDescription("battle0011");
        pUVar2.text = pSVar6;
        return;
    }

    public void ClickStop(Action INKMIGFKDBA)
    {
        bool bVar1;
        int iVar2;
        GameInfo pGVar3;
        BattlePartyManager this_01;
        CommonMessageBox pCVar4;
        TableManager pTVar5;
        string pSVar6;
        string AHFAENKFOJE;
        RealTimePvPManager this_02;
        BattleRule this_03;
        GuildWarManager pAVar8;
        string ppSVar10;
        StageStr GStack_148;
        
        var callback_stop = INKMIGFKDBA;
        pGVar3 = GameInfo.Instance;
        GStack_148 = pGVar3.CurrentStage;
        if ((GStack_148.mStage_type) == ESTAGE_TYPE.WORLD_BOSS)
        {
            this_01 = BattlePartyManager.Instance;
            iVar2 = this_01.GetGuildBossAccrueDamage();
            if ((iVar2) < (1))
            {
                pCVar4 = CommonMessageBox.Instance;
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("worldboss041");
                pTVar5 = TableManager.Instance;
                AHFAENKFOJE = pTVar5.GetDescription("common0003");
                pCVar4.ShowYesNo_1(pSVar6, string.Empty, AHFAENKFOJE, "common0011", "common0012", (UI_MessageBox.Action HPKAGJKGDMC) =>
                {
                    this.InGameStop(HPKAGJKGDMC, callback_stop);
                    return;
                });
                return;
            }
        }
        pGVar3 = GameInfo.Instance;
        GStack_148 = pGVar3.CurrentStage;
        if ((GStack_148.mStage_type) == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("worldboss_attack_0030");
            pTVar5 = TableManager.Instance;
            AHFAENKFOJE = pTVar5.GetDescription("common0003");
            pCVar4.ShowYesNo_1(pSVar6, string.Empty, AHFAENKFOJE, "common0011", "common0012", (UI_MessageBox.Action HPKAGJKGDMC) =>
            {
                this.InGameStop(HPKAGJKGDMC, callback_stop);
                return;
            });
            return;
        }
        pGVar3 = GameInfo.Instance;
        GStack_148 = pGVar3.CurrentStage;
        if ((GStack_148.mStage_type) == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_02 = RealTimePvPManager.Instance;
            bVar1 = this_02.GetFriendShipBattle();
            if (!(bVar1))
            {
                this_03 = BattleRule.Instance;
                iVar2 = this_03.GetUserCurrentSpendTurnCount();
                if ((iVar2) < (5))
                {
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("arena_0203");
                    pSVar6 = UtilityClass.StrFormat(pSVar6, 5);
                    pCVar4 = CommonMessageBox.Instance;
                    if ((pCVar4) != (null))
                    {
                        pCVar4.ShowOk(pSVar6, string.Empty, string.Empty, null);
                        return;
                    }
                }
            }
        }
        pTVar5 = TableManager.Instance;
        pTVar5.GetDescription("battle0004");
        pAVar8 = GuildWarManager.Instance;
        if (pAVar8.mPractice == false)
        {
            pGVar3 = GameInfo.Instance;
            GStack_148 = pGVar3.CurrentStage;
            if ((GStack_148.mStage_type) == ESTAGE_TYPE.GUILD_WAR_BOSS)
            {
                pTVar5 = TableManager.Instance;
                ppSVar10 = "guild_default_106";
                pSVar6 = pTVar5.GetDescription(ppSVar10);
                pCVar4 = CommonMessageBox.Instance;
                pCVar4.ShowYesNo(pSVar6, string.Empty, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
                {
                    this.InGameStop(HPKAGJKGDMC, callback_stop);
                    return;
                });
                return;
            }
        }
        pTVar5 = TableManager.Instance;
        ppSVar10 = "battle0004";
        pSVar6 = pTVar5.GetDescription(ppSVar10);
        pCVar4 = CommonMessageBox.Instance;
        pCVar4.ShowYesNo(pSVar6, string.Empty, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
        {
            this.InGameStop(HPKAGJKGDMC, callback_stop);
            return;
        });
        return;
    }

    public void InGameStop(UI_MessageBox.Action HPKAGJKGDMC, Action INKMIGFKDBA)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        GameInfo pGVar2;
        UI_Battle this_00;

        if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
        {
            INKMIGFKDBA.Invoke();
            pGVar2 = GameInfo.Instance;
            GVar1 = pGVar2.GetStageType();
            if (GVar1 == ESTAGE_TYPE.PVP_STAGE)
            {
                pGVar2 = GameInfo.Instance;
                pGVar2.SetStopPvpSeriesBattle();
                this_00 = UI_Battle.Instance;
                this_00.SetActive_RepeatBattle(false);
                return;
            }
        }
        return;
    }

    public void ClickResume()
    {
        GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE IHNKCJCFOPN;
        GameObject BGPFPBHEKJL;
        TimeController this_00;
        GameInfo this_01;
        GameInfo this_02;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = TimeController.Instance;
        this_00.NotifyGamePause(false);
        this_01 = GameInfo.Instance;
        this_02 = GameInfo.Instance;
        IHNKCJCFOPN = this_02.GetAICustomizingTargetOptionTypeEnum();
        this_01.SetAICustomizingTargetOptionTypeEnum(IHNKCJCFOPN);
        return;
    }

    public void InitAutoTarget()
    {
        bool bVar2;
        GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE GVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        GameInfo pGVar8;
        UIToggle pUVar9;
        UIButton pUVar10;
        UPCrashReport this_00;
        string ppSVar11;
        int iStack_17c;
        ChapterStr GStack_178;
        int iStack_ec;
        ChapterStr GStack_e8;

        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Box - Auto System/Label-Auto");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("battle0024");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Box - Auto System/Auto On/Item1");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("battle0025");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Box - Auto System/Auto On/Item2");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pGVar8 = GameInfo.Instance;
        GStack_e8 = pGVar8.CurrentChapter;
        if (GStack_e8.mType < ChapterType.Max)
        {
            pTVar6 = TableManager.Instance;
            ppSVar11 = "battle0027";
        }
        else
        {
            pTVar6 = TableManager.Instance;
            ppSVar11 = "battle0028";
        }
        pSVar7 = pTVar6.GetDescription(ppSVar11);
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Box - Auto System/Auto On/Item1/Btn_Check");
        pUVar9 = pTVar4.GetComponent<UIToggle>();
        this.NPGIAPMPMKN = pUVar9;
        pGVar8 = GameInfo.Instance;
        GVar3 = pGVar8.GetAICustomizingTargetOptionTypeEnum();
        pUVar9.Set(GVar3 == (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.DEFAULT), true);
        pUVar10 = this.NPGIAPMPMKN.GetComponent<UIButton>();
        EventDelegate.Set(pUVar10.onClick, () =>
        {
            GameInfo this_00;

            this_00 = GameInfo.Instance;
            this_00.SetAICustomizingTargetOptionTypeEnum(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.DEFAULT);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Box - Auto System/Auto On/Item2/Btn_Check");
        pUVar9 = pTVar4.GetComponent<UIToggle>();
        this.MIFLKBGPICL = pUVar9;
        pGVar8 = GameInfo.Instance;
        GStack_e8 = pGVar8.CurrentChapter;
        pUVar9 = this.MIFLKBGPICL;
        if (GStack_e8.mType == ChapterType.GuildWarStone || GStack_e8.mType == ChapterType.GuildWarGod)
        {
            pGVar8 = GameInfo.Instance;
            GVar3 = pGVar8.GetAICustomizingTargetOptionTypeEnum();
            pUVar9.Set(GVar3 == (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.GIMMICK), true);
            pUVar10 = this.MIFLKBGPICL.GetComponent<UIButton>();
            EventDelegate.Set(pUVar10.onClick, () =>
            {
                GameInfo this_00;

                this_00 = GameInfo.Instance;
                this_00.SetAICustomizingTargetOptionTypeEnum(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.GIMMICK);
                return;
            });
            bVar2 = this.NPGIAPMPMKN.value;
            if (!(bVar2))
            {
                bVar2 = this.MIFLKBGPICL.value;
                if (!(bVar2))
                {
                    this.NPGIAPMPMKN.Set(true, true);
                    pGVar8 = GameInfo.Instance;
                    pGVar8.SetAICustomizingTargetOptionTypeEnum(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.DEFAULT);
                    this_00 = UPCrashReport.Instance;
                    pGVar8 = GameInfo.Instance;
                    GStack_e8 = pGVar8.CurrentChapter;
                    iStack_ec = GStack_e8.mID;
                    pGVar8 = GameInfo.Instance;
                    GStack_178 = pGVar8.CurrentChapter;
                    iStack_17c = GStack_178.mSaveBattleOption;
                    pSVar7 = UtilityClass.StrFormat("InitAutoTarget : chapter id {0} chapter saveBattleOption", iStack_ec.ToString(), iStack_17c.ToString());
                    this_00.RequestCrashReport(pSVar7);
                }
            }
        }
        else
        {
            pGVar8 = GameInfo.Instance;
            GVar3 = pGVar8.GetAICustomizingTargetOptionTypeEnum();
            pUVar9.Set(GVar3 == (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.NEXUS), true);
            pUVar10 = this.MIFLKBGPICL.GetComponent<UIButton>();
            EventDelegate.Set(pUVar10.onClick, () =>
            {
                GameInfo this_00;

                this_00 = GameInfo.Instance;
                this_00.SetAICustomizingTargetOptionTypeEnum(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.NEXUS);
                return;
            });
        }
        return;
    }

    public void InitBossDirection()
    {
        bool IINBFAGPPKF;
        Transform pTVar1;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameInfo this_03;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Box - GraphicOption/Label-BossEffect");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("game_option_104");
        this_01.text = LNENGBAHBKI;
        pTVar1 = this_01.transform;
        pTVar1 = pTVar1.Find("Button_OnOff");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        this_03 = GameInfo.Instance;
        IINBFAGPPKF = this_03.IsBossDirection;
        pOVar2.Set(IINBFAGPPKF, true);
        EventDelegate.Add(pOVar2.onChange, () =>
        {
            bool bVar1;
            TableManager this_00;
            GameInfo this_01;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("option_bossDirection");
            if (!(bVar1))
            {
                this_01 = GameInfo.Instance;
                bVar1 = pOVar2.value;
                this_01.IsBossDirection = bVar1;
                return;
            }
            bVar1 = pOVar2.value;
            if (bVar1)
            {
                return;
            }
            pOVar2.value = true;
            return;
        });
        return;
    }

    public void InitGraphic()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Box - GraphicOption/Label-GraphicOption");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("game_option_078");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("UI_Battle_Pause_Btn_Graphic_Option");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2.onClick, ClickGraphicOption);
        return;
    }

    public void InitSaveMode()
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        GameInfo pGVar8;
        GameObject BGPFPBHEKJL;
        UIEventTrigger pUVar9;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box - GraphicOption/Label-Saving_Mode");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_027");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box - GraphicOption/Label-Saving_Mode/Button_OnOff");
        var pOVar6 = pTVar2.GetComponent<UIToggle>();
        EventDelegate.Add(pOVar6.onChange, () =>
        {
            bool bVar1;
            TableManager this_00;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("option_SaveMode");
            if (bVar1)
            {
                bVar1 = pOVar6.value;
                if (!(bVar1))
                {
                    return;
                }
                pOVar6.value = false;
            }
            bVar1 = pOVar6.value;
            ChangeSaveMode(bVar1);
            return;
        });
        pGVar8 = GameInfo.Instance;
        bVar1 = pGVar8.IsSavingMode;
        pOVar6.value = bVar1;
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("option_SaveMode");
        if (bVar1)
        {
            bVar1 = pOVar6.value;
            if (bVar1)
            {
                pOVar6.value = false;
                pGVar8 = GameInfo.Instance;
                pGVar8.IsSavingMode = false;
            }
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box - GraphicOption/Label-Saving_Mode/Icon_Guide/ToolTip/Description");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_029");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box - GraphicOption/Label-Saving_Mode/Icon_Guide/ToolTip");
        BGPFPBHEKJL = pTVar2.gameObject;
        this.HPFJAGBIOMK = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box - GraphicOption/Label-Saving_Mode/Icon_Guide/Btn_Help");
        pUVar9 = pTVar2.GetComponent<UIEventTrigger>();
        EventDelegate.Add(pUVar9.onPress, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = HPFJAGBIOMK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        EventDelegate.Add(pUVar9.onRelease, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = HPFJAGBIOMK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        });
        return;
    }

    public void ChangeSaveMode(bool DEHMJKJNEFK)
    {
        bool bVar1;
        TableManager this_00;
        GameInfo this_01;
        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_SaveMode");
        this_01 = GameInfo.Instance;
        this_01.IsSavingMode = (!(bVar1)) && (DEHMJKJNEFK);
        return;
    }


    public void InitSkillDirection()
    {
        bool IINBFAGPPKF;
        Transform pTVar1;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameInfo this_03;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Box - GraphicOption/Label-SkillEffect");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("battle0057");
        this_01.text = LNENGBAHBKI;
        pTVar1 = this_01.transform;
        pTVar1 = pTVar1.Find("Button_OnOff");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        this_03 = GameInfo.Instance;
        IINBFAGPPKF = this_03.IsSkillDirection;
        pOVar2.Set(IINBFAGPPKF, true);
        EventDelegate.Add(pOVar2.onChange, () =>
        {
            bool bVar1;
            TableManager this_00;
            GameInfo this_01;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("option_skillDirection");
            if (!(bVar1))
            {
                this_01 = GameInfo.Instance;
                bVar1 = pOVar2.value;
                this_01.IsSkillDirection = bVar1;
                return;
            }
            bVar1 = pOVar2.value;
            if (bVar1)
            {
                pOVar2.value = false;
                return;
            }
            return;
        });
        return;
    }

    public void InitSound()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Box - GraphicOption/Label-SoundOption");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("game_option_077");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("UI_Battle_Pause_Btn_Sound_Option");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2.onClick, ClickSoundOption);
        return;
    }

    public void InitVibration()
    {
        bool bVar1;
        Transform pTVar2;
        GameInfo pGVar4;
        TableManager pTVar5;
        UILabel this_02;
        string LNENGBAHBKI;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box - GraphicOption/Label-Finish_Battle_Alarm/Button_OnOff");
        var pOVar3 = pTVar2.GetComponent<UIToggle>();
        EventDelegate.Add(pOVar3.onChange, () =>
        {
            bool bVar1;
            TableManager this_00;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("option_Vibration");
            if (bVar1)
            {
                bVar1 = pOVar3.value;
                if (!(bVar1))
                {
                    return;
                }
                pOVar3.value = false;
            }
            bVar1 = pOVar3.value;
            ChangeVibration(bVar1);
            return;
        });
        pGVar4 = GameInfo.Instance;
        bVar1 = pGVar4.IsVibration;
        pOVar3.value = bVar1;
        pTVar5 = TableManager.Instance;
        bVar1 = pTVar5.IsBlockedFunctionControl("option_Vibration");
        if (bVar1)
        {
            bVar1 = pOVar3.value;
            if (bVar1)
            {
                pOVar3.value = false;
                pGVar4 = GameInfo.Instance;
                pGVar4.IsVibration = false;
            }
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box - GraphicOption/Label-Finish_Battle_Alarm");
        this_02 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        LNENGBAHBKI = pTVar5.GetDescription("game_option_028");
        this_02.text = LNENGBAHBKI;
        return;
    }

    public void ChangeVibration(bool KCNMMMDJOCG)
    {
        bool bVar1;
        TableManager this_00;
        GameInfo this_01;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_Vibration");
        this_01 = GameInfo.Instance;
        this_01.IsVibration = (!(bVar1)) && (KCNMMMDJOCG);
        return;
    }


    public void ClickGraphicOption()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Graphic_Option_Popup);
        return;
    }

    public void ClickSoundOption()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Sound_Option_Popup);
        return;
    }

}