using System;
using System.Collections.Generic;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_SystemMenu : BaseSubUI
{
    private GameObject AKMLOEOPCDL;
    private GameObject EEDKDANJIDP;
    private GameObject MDBFHLKFFMM;
    private GameObject PBNBKHNJGII;
    private UIButton AGODIEJBACK;
    private UIButton LBHJLHLMICH;
    private UIToggle JPMECNOLCEP;
    private Action KJJOLEAOKCD;
    private GameObject NELPNOHAGDB;

    public void OnApplicationPause(bool PHFCNFINDBI)
    {
        bool bVar2;
        UPTutorialManager this_00;
        UIManager pUVar3;
        BaseSubUI x;
        string pSVar4;
        ChatManager this_01;
        bool auStack_34;

        auStack_34 = PHFCNFINDBI;
        if (!(PHFCNFINDBI))
        {
            return;
        }
        bVar2 = this.LBHJLHLMICH.isActiveAndEnabled;
        if (!(bVar2))
        {
            return;
        }
        bVar2 = this.MDBFHLKFFMM.activeInHierarchy;
        if (bVar2)
        {
            return;
        }
        this_00 = UPTutorialManager.Instance;
        bVar2 = this_00.IsRunning;
        if (bVar2)
        {
            return;
        }
        bVar2 = Flag.IsOpenning;
        if (bVar2)
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Battle_Pause) as UI_Battle_Pause;
        bVar2 = x != null;
        if (bVar2)
        {
            bVar2 = x.isActiveAndEnabled;
            if (bVar2)
            {
                return;
            }
        }
        pSVar4 = auStack_34 ? "True" : "False";
        pSVar4 = string.Concat("Pause (OnApplicationPause) : ", pSVar4);
        LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Community_Info_Popup);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo);
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Relic);
            pUVar3 = UIManager.Instance;
            if ((pUVar3) != (null))
            {
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
                this_01 = ChatManager.Instance;
                if ((this_01) != (null))
                {
                    this_01.CloseMainUI();
                    ClickPause(this.KJJOLEAOKCD);
                    return;
                }
            }
        }
    }

    public void ClickPause(Action CLMJEMIFADL)
    {
        BattlePartyManager pBVar1;
        BattleParty pBVar2;
        pBVar1 = BattlePartyManager.Instance;
        pBVar2 = pBVar1.GetUserParty();
        if ((pBVar2) != (null))
        {
            pBVar1 = BattlePartyManager.Instance;
            pBVar2 = pBVar1.GetUserParty();
            pBVar2.ResetClickForClickSystemMenu();
        }
        if ((CLMJEMIFADL) != (null))
        {
            CLMJEMIFADL.Invoke();
            return;
        }
        return;
    }

    public void ClickAuto(bool AMFGANDCBNN)
    {
        UIToggle this_00;
        this_00 = this.JPMECNOLCEP;
        this_00.value = AMFGANDCBNN;
        ClickAuto_1(this.JPMECNOLCEP);
        return;
    }

    public void ClickAuto_1(UIToggle GAMBDAIAECF)
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        BattlePartyManager pBVar4;
        BattleParty pBVar5;
        UI_Battle pUVar6;
        GameInfo pGVar7;
        TableManager pTVar8;
        string NIALLLEJJJA;
        CommonMessageBox pCVar9;
        GameTableDataStr GVar11;
        StageStr GStack_158;

        pBVar4 = BattlePartyManager.Instance;
        pBVar5 = pBVar4.GetUserParty();
        if ((pBVar5) != (null))
        {
            pBVar4 = BattlePartyManager.Instance;
            pBVar5 = pBVar4.GetUserParty();
            pBVar5.ResetClickForClickSystemMenu();
        }
        pUVar6 = UI_Battle.Instance;
        pUVar6.OffPlayerInfo();
        pUVar6 = UI_Battle.Instance;
        pUVar6.OffEnemyInfo();
        pGVar7 = GameInfo.Instance;
        pTVar8 = TableManager.Instance;
        GVar11 = pTVar8.GetGameInfo(0x927d1, 0);
        bVar2 = pGVar7.IsClearedStage(GVar11.mValue01, true);
        if (!(bVar2))
        {
            pGVar7 = GameInfo.Instance;
            GStack_158 = pGVar7.CurrentStage;
            if ((GStack_158.mStage_type) != ESTAGE_TYPE.PVP_STAGE)
            {
                pGVar7 = GameInfo.Instance;
                GStack_158 = pGVar7.CurrentStage;
                if ((GStack_158.mStage_type) != ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    pGVar7 = GameInfo.Instance;
                    GStack_158 = pGVar7.CurrentStage;
                    if ((GStack_158.mStage_type) != ESTAGE_TYPE.GUILD_WAR_STONE)
                    {
                        pGVar7 = GameInfo.Instance;
                        GStack_158 = pGVar7.CurrentStage;
                        if ((GStack_158.mStage_type) != ESTAGE_TYPE.GUILD_WAR_BOSS)
                        {
                            pTVar8 = TableManager.Instance;
                            NIALLLEJJJA = pTVar8.GetDescription("battle0016");
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9 = pCVar9.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                            pCVar9 = pCVar9.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                            pCVar9.SetPopupID(CommonMessageBox.MessageBoxID.Battle_001);
                            GAMBDAIAECF.value = false;
                            pGVar7 = GameInfo.Instance;
                            bVar2 = GAMBDAIAECF.value;
                            pGVar7.SetAutoBattleLocal(bVar2);
                            pGVar7 = GameInfo.Instance;
                            GVar3 = pGVar7.GetStageType();
                            if (GVar3 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                            {
                                pUVar6 = UI_Battle.Instance;
                                bVar2 = GAMBDAIAECF.value;
                                pUVar6.ShowIsAuto(bVar2);
                            }
                            else
                            {
                                bVar2 = GAMBDAIAECF.value;
                                if (bVar2)
                                {
                                    pGVar7 = GameInfo.Instance;
                                    pGVar7.SetScreenSleepTime_Never();
                                }
                                else
                                {
                                    pGVar7 = GameInfo.Instance;
                                    pGVar7.RollbackScreenSleepTime();
                                }
                            }
                            bVar2 = GAMBDAIAECF.value;
                            if (bVar2)
                            {
                                pUVar6 = UI_Battle.Instance;
                                pUVar6.OffTargetMark();
                            }
                            pUVar6 = UI_Battle.Instance;
                            pUVar6.DeactiveRevivalUI();
                            return;
                        }
                    }
                }
            }
        }
        bVar2 = GAMBDAIAECF.value;
        if (bVar2)
        {
            pBVar4 = BattlePartyManager.Instance;
            pBVar4.ChangeUserPartyControl(BattleController.EControlType.AI);
        }
        else
        {
            pBVar4 = BattlePartyManager.Instance;
            pBVar4.ChangeUserPartyControl(BattleController.EControlType.PLAYER);
            pUVar6 = UI_Battle.Instance;
            pUVar6.TurnOff_RepeatBattle();
        }
        pGVar7 = GameInfo.Instance;
        bVar2 = GAMBDAIAECF.value;
        pGVar7.SetAutoBattleLocal(bVar2);
        pGVar7 = GameInfo.Instance;
        GVar3 = pGVar7.GetStageType();
        if (GVar3 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            pUVar6 = UI_Battle.Instance;
            bVar2 = GAMBDAIAECF.value;
            pUVar6.ShowIsAuto(bVar2);
        }
        else
        {
            bVar2 = GAMBDAIAECF.value;
            if (bVar2)
            {
                pGVar7 = GameInfo.Instance;
                pGVar7.SetScreenSleepTime_Never();
            }
            else
            {
                pGVar7 = GameInfo.Instance;
                pGVar7.RollbackScreenSleepTime();
            }
        }
        bVar2 = GAMBDAIAECF.value;
        if (bVar2)
        {
            pUVar6 = UI_Battle.Instance;
            pUVar6.OffTargetMark();
        }
        pUVar6 = UI_Battle.Instance;
        pUVar6.DeactiveRevivalUI();
        return;
    }

    public void Init(Action PDKJMAFIFCE)
    {
        Vector3 b;
        bool bVar2;
        GameDefine.EGAME_SPEED GHCINLAPGAK;
        GameDefine.ESTAGE_TYPE GVar3;
        Transform pTVar4;
        UIButton pUVar5;
        UIToggle this_01;
        GameInfo pGVar6;
        GameObject pGVar7;
        UIToggle pUVar9;
        TimeController this_02;
        UIButton pUVar10;
        UIManager this_03;
        UI_ChatBar this_04;
        GameInfo this_05;
        ChatManager this_06;
        List<EventDelegate> pLVar12;
        Vector3 VVar16;
        DungeonStageObj GStack_1b0;
        StageStr GStack_178;

        this.KJJOLEAOKCD = PDKJMAFIFCE;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Button/Button_Auto");
        pUVar5 = pTVar4.GetComponent<UIButton>();
        pTVar4 = pUVar5.transform;
        this_01 = pTVar4.GetComponent<UIToggle>();
        this.JPMECNOLCEP = this_01;
        pGVar6 = GameInfo.Instance;
        bVar2 = pGVar6.IsAutoBattle;
        this_01.value = bVar2;
        pTVar4 = pUVar5.transform;
        pTVar4 = pTVar4.Find("Dimd");
        pGVar7 = pTVar4.gameObject;
        this.AKMLOEOPCDL = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        EventDelegate.Set(pUVar5.onClick, () =>
        {
            bool bVar1;

            bVar1 = Flag.IsOpenning;
            if (bVar1)
            {
                return;
            }
            ClickAuto_1(this.JPMECNOLCEP);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Button/Button_Speed");
        pUVar5 = pTVar4.GetComponent<UIButton>();
        pTVar4 = pUVar5.transform;
        pUVar9 = pTVar4.GetComponent<UIToggle>();
        GHCINLAPGAK = (EGAME_SPEED)LocalPlayerData.GetInt(LocalPlayerData.Type.GAME_SPEED_TYPE);
        pUVar9.value = GHCINLAPGAK != EGAME_SPEED.GAME_SPEED_NORMAL;
        this_02 = TimeController.Instance;
        this_02.NotifyChangeGameSpeedFromUI(GHCINLAPGAK);
        var speed_toggle = pUVar9;
        EventDelegate.Set(pUVar5.onClick, () =>
        {
            bool EFAKPPHOECD;

            EFAKPPHOECD = speed_toggle.value;
            ClickSpeed(EFAKPPHOECD);
            return;
        });
        pTVar4 = pUVar5.transform;
        pTVar4 = pTVar4.Find("Dimd");
        pGVar7 = pTVar4.gameObject;
        this.EEDKDANJIDP = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pGVar7 = pUVar5.gameObject;
        pGVar6 = GameInfo.Instance;
        GVar3 = pGVar6.GetStageType();
        UtilityClass.SetActiveSafe(pGVar7, GVar3 != ESTAGE_TYPE.REALTIME_PVP_STAGE);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Button/Button_Pause");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        this.LBHJLHLMICH = pUVar10;
        pLVar12 = pUVar10.onClick;
        EventDelegate.Set(pUVar10.onClick, () =>
        {
            bool bVar1;

            bVar1 = Flag.IsOpenning;
            if (bVar1)
            {
                return;
            }
            ClickPause(this.KJJOLEAOKCD);
        });
        pTVar4 = this.LBHJLHLMICH.transform;
        pTVar4 = pTVar4.Find("Dimd");
        pGVar7 = pTVar4.gameObject;
        this.MDBFHLKFFMM = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Chat");
        pGVar7 = pTVar4.gameObject;
        this.PBNBKHNJGII = pGVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Chat/Btn_Chat");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        this.AGODIEJBACK = pUVar10;
        pLVar12 = pUVar10.onClick;
        EventDelegate.Set(pUVar10.onClick, () =>
        {
            GameInfo this_00;
            ChatManager this_01;
            StageStr GStack_118;

            this_00 = GameInfo.Instance;
            GStack_118 = this_00.CurrentStage;
            if ((GStack_118.mID) != (100))
            {
                this_01 = ChatManager.Instance;
                this_01.OpenMainUI();
            }
            return;
        });
        pTVar4 = this.AGODIEJBACK.transform;
        pTVar4 = pTVar4.Find("Background/Badge");
        pGVar7 = pTVar4.gameObject;
        this.NELPNOHAGDB = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        this_03 = UIManager.Instance;
        this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar4 = this.AGODIEJBACK.transform;
        this_04.InitBattle(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Button/Button_Help");
        pUVar5 = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickHelp);
        pGVar7 = pUVar5.gameObject;
        bVar2 = Flag.IsOpenning;
        pGVar7.SetActive(!bVar2);
        pGVar6 = GameInfo.Instance;
        GStack_178 = pGVar6.CurrentStage;
        if ((0) < (GStack_178.mStage_s_rank_reward))
        {
            pGVar6 = GameInfo.Instance;
            this_05 = GameInfo.Instance;
            GStack_178 = this_05.CurrentStage;
            GStack_1b0 = pGVar6.GetStageInProgress(GStack_178.mID);
            if ((GStack_1b0.mRank) != BattleRank.S)
            {
                this_06 = ChatManager.Instance;
                if ((this_06) != (null))
                {
                    this_06.SubscribeWhisper(this.NELPNOHAGDB);
                }
                return;
            }
        }
        pTVar4 = pUVar5.transform;
        VVar16 = pTVar4.localPosition;
        b = new(0, 54, 0);
        VVar16 += b;
        pTVar4.localPosition = VVar16;
        this_06 = ChatManager.Instance;
        if ((this_06) != (null))
        {
            this_06.SubscribeWhisper(this.NELPNOHAGDB);
            return;
        }
    }

    public void ClickSpeed(bool EFAKPPHOECD)
    {
        BattlePartyManager this_00;
        BattleParty this_01;
        TimeController this_02;

        EGAME_SPEED EFAKPPHOECD_00 = EFAKPPHOECD ? EGAME_SPEED.GAME_SPEED_FAST : EGAME_SPEED.GAME_SPEED_NORMAL;
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetUserParty();
        this_01.ResetClickForClickSystemMenu();
        this_02 = TimeController.Instance;
        this_02.NotifyChangeGameSpeedFromUI(EFAKPPHOECD_00);
        LocalPlayerData.SetData_3(LocalPlayerData.Type.GAME_SPEED_TYPE, (int)EFAKPPHOECD_00);
        return;
    }

    public void ShowChat(bool POCNBNHDDBG)
    {
        GameObject pGVar1;
        pGVar1 = this.PBNBKHNJGII;
        UtilityClass.SetActiveSafe(pGVar1, POCNBNHDDBG);
        pGVar1 = this.AGODIEJBACK.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, POCNBNHDDBG);
        return;
    }

    public void ClickHelp()
    {
        GameDefine.ESTAGE_TYPE GVar3;
        GameInfo this_00;
        TimeController this_01;
        UIManager this_02;
        UI_Settings_Help this_03;

        this_00 = GameInfo.Instance;
        GVar3 = this_00.GetStageType();
        if (GVar3 != ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_01 = TimeController.Instance;
            this_01.NotifyGamePause(true);
        }
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        if ((this_03) != (null))
        {
            this_03.Init(0x27420, true, () =>
            {
                GameDefine.ESTAGE_TYPE GVar1;
                GameInfo this_00;
                TimeController this_01;

                this_00 = GameInfo.Instance;
                GVar1 = this_00.GetStageType();
                if ((GVar1) == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    return;
                }
                this_01 = TimeController.Instance;
                this_01.NotifyGamePause(false);
                return;
            });
            return;
        }
    }

    public void SetVisible_UI_ForTutorial(bool EHBAEIFKANF)
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.AKMLOEOPCDL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !EHBAEIFKANF);
        UtilityClass.SetActiveSafe(this.MDBFHLKFFMM, !EHBAEIFKANF);
        this.ShowChat(EHBAEIFKANF);
        return;
    }

}