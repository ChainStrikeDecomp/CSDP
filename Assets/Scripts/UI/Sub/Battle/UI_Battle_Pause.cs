using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Battle_Pause : BaseSubUI
{
    private GameObject HPFJAGBIOMK;
    private GameObject IOJPCJIFHJD;
    private UIToggle NPGIAPMPMKN;
    private UIToggle MIFLKBGPICL;
    private UIToggle EKMHHEMFBBM;

    public void OnEnable()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE IHNKCJCFOPN;
        GameObject pGVar2;
        TimeController this_00;
        BattlePartyManager this_01;
        Camera x;
        UIManager this_02;
        UICamera this_03;
        GameInfo this_04;
        GameInfo this_05;

        pGVar2 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this_00 = TimeController.Instance;
        this_00.NotifyGamePause(false);
        this_01 = BattlePartyManager.Instance;
        x = this_01.GetCurSkillCamera();
        bVar1 = x != null;
        if (bVar1)
        {
            this_02 = UIManager.Instance;
            this_03 = this_02.mUiCamera;
            pGVar2 = this_03.gameObject;
            pGVar2.SetActive(false);
        }
        this_04 = GameInfo.Instance;
        this_05 = GameInfo.Instance;
        IHNKCJCFOPN = this_05.GetAICustomizingTargetOptionTypeEnum();
        this_04.SetAICustomizingTargetOptionTypeEnum(IHNKCJCFOPN);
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
        TableManager this_01;
        string NIALLLEJJJA;
        CommonMessageBox this_02;

        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("battle0004");
        this_02 = CommonMessageBox.Instance;
        // INKMIGFKDBA
        this_02.ShowYesNo(NIALLLEJJJA, string.Empty, string.Empty, (HPKAGJKGDMC) =>
        {
            UI_Battle this_00;
            if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            INKMIGFKDBA.Invoke();
            this_00 = UI_Battle.Instance;
            this_00.TurnOff_RepeatBattle();
            return;
        });
        return;
    }


    public void ClickResume()
    {
        bool bVar1;
        GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE IHNKCJCFOPN;
        GameObject pGVar2;
        TimeController this_00;
        BattlePartyManager this_01;
        Camera x;
        UIManager this_02;
        UICamera this_03;
        GameInfo this_04;
        GameInfo this_05;

        pGVar2 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this_00 = TimeController.Instance;
        this_00.NotifyGamePause(false);
        this_01 = BattlePartyManager.Instance;
        x = this_01.GetCurSkillCamera();
        bVar1 = x != null;
        if (bVar1)
        {
            this_02 = UIManager.Instance;
            this_03 = this_02.mUiCamera;
            pGVar2 = this_03.gameObject;
            pGVar2.SetActive(false);
        }
        this_04 = GameInfo.Instance;
        this_05 = GameInfo.Instance;
        IHNKCJCFOPN = this_05.GetAICustomizingTargetOptionTypeEnum();
        this_04.SetAICustomizingTargetOptionTypeEnum(IHNKCJCFOPN);
        return;
    }

    public void InitAutoTarget()
    {
        bool bVar1;
        GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE GVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        GameObject this_00;
        GameInfo pGVar9;
        UIToggle pUVar10;
        UIButton pUVar11;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Label-Auto");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0059");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Label-Auto-Target");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0024");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Label-Auto");
        bVar1 = pTVar3 != null;
        if (bVar1)
        {
            this_00 = pTVar3.gameObject;
            bVar1 = this_00.activeSelf;
            if (bVar1)
            {
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Base/Box - Auto System/Label-Auto/Button_Enter_Auto");
                var pOVar7 = pTVar3.GetComponent<UIToggle>();
                EventDelegate.Set(pOVar7.onChange, () =>
                {
                    bool bVar1;
                    TableManager this_00;
                    GameInfo this_01;

                    this_00 = TableManager.Instance;
                    bVar1 = this_00.IsBlockedFunctionControl("option_auto");
                    if (!(bVar1))
                    {
                        this_01 = GameInfo.Instance;
                        bVar1 = pOVar7.value;
                        this_01.IsKeepAuto = bVar1;
                        return;
                    }
                    bVar1 = pOVar7.value;
                    if (bVar1)
                    {
                        pOVar7.value = false;
                        return;
                    }
                    return;
                });
                pGVar9 = GameInfo.Instance;
                bVar1 = pGVar9.IsKeepAuto;
                pOVar7.value = bVar1;
            }
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Auto On/Item1");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0025");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Auto On/Item2");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0026");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Auto On/Item3");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0027");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Auto On/Item1/Btn_Check");
        pUVar10 = pTVar3.GetComponent<UIToggle>();
        this.NPGIAPMPMKN = pUVar10;
        pGVar9 = GameInfo.Instance;
        GVar2 = pGVar9.GetAICustomizingTargetOptionTypeEnum();
        pUVar10.Set(GVar2 == (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.DEFAULT), true);
        pUVar11 = this.NPGIAPMPMKN.GetComponent<UIButton>();
        EventDelegate.Set(pUVar11.onClick, () =>
        {
            GameInfo this_00;

            this_00 = GameInfo.Instance;
            this_00.SetAICustomizingTargetOptionTypeEnum(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.DEFAULT);
            return;
        });
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Auto On/Item2/Btn_Check");
        pUVar10 = pTVar3.GetComponent<UIToggle>();
        this.MIFLKBGPICL = pUVar10;
        pGVar9 = GameInfo.Instance;
        GVar2 = pGVar9.GetAICustomizingTargetOptionTypeEnum();
        pUVar10.Set(GVar2 == (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.BOSS), true);
        pUVar11 = this.MIFLKBGPICL.GetComponent<UIButton>();
        EventDelegate.Set(pUVar11.onClick, () =>
        {
            GameInfo this_00;

            this_00 = GameInfo.Instance;
            this_00.SetAICustomizingTargetOptionTypeEnum(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.BOSS);
            return;
        });
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Box - Auto System/Auto On/Item3/Btn_Check");
        pUVar10 = pTVar3.GetComponent<UIToggle>();
        this.EKMHHEMFBBM = pUVar10;
        pGVar9 = GameInfo.Instance;
        GVar2 = pGVar9.GetAICustomizingTargetOptionTypeEnum();
        pUVar10.Set(GVar2 == (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.GIMMICK), true);
        pUVar11 = this.EKMHHEMFBBM.GetComponent<UIButton>();
        EventDelegate.Set(pUVar11.onClick, () =>
        {
            GameInfo this_00;

            this_00 = GameInfo.Instance;
            this_00.SetAICustomizingTargetOptionTypeEnum(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.GIMMICK);
            return;
        });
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