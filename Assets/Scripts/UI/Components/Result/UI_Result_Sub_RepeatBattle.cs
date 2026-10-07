using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Result_Sub_RepeatBattle : MonoBehaviour
{
    private UIToggle MOKNJOMKKFL; // 0x18
    private GameDefine.EBATTLE_RESULT_TYPE JOEPFJACBNN; // 0x20

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UIToggle pUVar3;
        GameInfo pGVar4;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar5;
        Callback this_02;
        GameObject this_03;
        List<EventDelegate> GKMEFHBPPKM;
        ChapterStr GStack_148;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_CheckBox/Toggle_Check");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.MOKNJOMKKFL = pUVar3;
        pGVar4 = GameInfo.Instance;
        GStack_148 = pGVar4.CurrentChapter;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_CheckBox/Label_Repeat");
        this_00 = pTVar2.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("battleready0064");
        this_00.text = LNENGBAHBKI;
        pUVar3 = this.MOKNJOMKKFL;
        bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.REPEAT_BATTLE);
        if (bVar1)
        {
            bVar1 = UIUtilityClass.IsValidRepeatStage();
        }
        else
        {
            bVar1 = false;
        }
        pUVar3.value = bVar1;
        pUVar5 = this.MOKNJOMKKFL.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar2;
            GameInfo this_00;
            UIManager this_01;
            UI_Result_Repeat_Option this_02;
            Action this_03;
            CommonMessageBox this_04;
            TableManager pTVar3;
            string NIALLLEJJJA;
            string AACDGMKJPIM;
            ChapterStr GStack_c8;

            bVar2 = this.MOKNJOMKKFL.value;
            if (bVar2)
            {
                bVar2 = UIUtilityClass.IsValidRepeatStage();
                if (!(bVar2))
                {
                    this_00 = GameInfo.Instance;
                    GStack_c8 = this_00.CurrentChapter;
                    if ((GStack_c8.mType) != ChapterType.Event)
                    {
                        this_04 = CommonMessageBox.Instance;
                        pTVar3 = TableManager.Instance;
                        NIALLLEJJJA = pTVar3.GetDescription("battleready0058");
                        pTVar3 = TableManager.Instance;
                        AACDGMKJPIM = pTVar3.GetDescription("battleready0059");
                        if ((this_04) != (null))
                        {
                            this_04.ShowOk(NIALLLEJJJA, AACDGMKJPIM, string.Empty, (_) =>
                            {
                                this.MOKNJOMKKFL.value = false;
                                return;
                            });
                            return;
                        }
                    }
                }
                this_01 = UIManager.Instance;
                this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Result_Repeat_Option) as UI_Result_Repeat_Option;
                this_02.Init(() =>
                {
                    this.MOKNJOMKKFL.value = false;
                });
            }
            return;
        });
        if ((GStack_148.mBattle_repeat) < (1))
        {
            this_03 = this.gameObject;
            bVar1 = false;
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            var GStack_148_1 = pGVar4.CurrentStage;
            if ((GStack_148_1.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
            {
                pGVar4 = GameInfo.Instance;
                GStack_148 = pGVar4.CurrentChapter;
                if ((GStack_148.mType) != ChapterType.Event)
                {
                    pGVar4 = GameInfo.Instance;
                    GStack_148 = pGVar4.CurrentChapter;
                    if ((GStack_148.mType) != ChapterType.Awaken_Material)
                    {
                        this_03 = this.gameObject;
                        bVar1 = false;
                        this_03.SetActive(bVar1);
                        return;
                    }
                }
            }
            this_03 = this.gameObject;
            bVar1 = true;
        }
        this_03.SetActive(bVar1);
        return;
    }

    public void SetResult(EBATTLE_RESULT_TYPE ABGAJNCDLLL)
    {
        int iVar2;
        bool bVar3;
        GameInfo pGVar4;
        GameObject pGVar5;
        UI_Battle pUVar6;
        bool uVar9;
        StageStr local_148;
        SaveData_RepeatOption local_50;

        local_50 = new();
        pGVar4 = GameInfo.Instance;
        var local_148_1 = pGVar4.CurrentChapter;
        if ((local_148_1.mBattle_repeat) < (1))
        {
            pGVar5 = this.gameObject;
            if ((pGVar5) != (null))
            {
                pGVar5.SetActive(false);
                return;
            }
            return;
        }
        pGVar4 = GameInfo.Instance;
        local_148 = pGVar4.CurrentStage;
        if ((local_148.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
        {
            pGVar4 = GameInfo.Instance;
            local_148_1 = pGVar4.CurrentChapter;
            if ((local_148_1.mType) != ChapterType.Event)
            {
                pGVar4 = GameInfo.Instance;
                local_148_1 = pGVar4.CurrentChapter;
                if ((local_148_1.mType) != ChapterType.Awaken_Material)
                {
                    pGVar5 = this.gameObject;
                    if ((pGVar5) != (null))
                    {
                        pGVar5.SetActive(false);
                        return;
                    }
                    return;
                }
            }
        }
        if ((ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar5 = this.gameObject;
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            local_148_1 = pGVar4.CurrentChapter;
            pGVar5 = this.gameObject;
            if ((local_148_1.mType) != (ChapterType.Event))
            {
                pGVar5.SetActive(false);
                pGVar4 = GameInfo.Instance;
                local_50 = pGVar4.LoadRepeatOption();
                uVar9 = local_50.Equals(new SaveData_RepeatOption());
                if ((!uVar9) && !local_50.mIgnoreDepeat)
                {
                    pUVar6 = UI_Battle.Instance;
                    pUVar6.TurnOff_RepeatBattle();
                }
                pGVar4 = GameInfo.Instance;
                bVar3 = pGVar4.IsPlayingRepeatBattle();
                if (bVar3)
                {
                    pUVar6 = UI_Battle.Instance;
                    pUVar6.SetActive_RepeatBattleBlock(true);
                    pUVar6 = UI_Battle.Instance;
                    pUVar6.SetPanelDepth_RepeatBattle(0x3e9);
                }
                else
                {
                    pUVar6 = UI_Battle.Instance;
                    pUVar6.SetActive_RepeatBattle(false);
                }
                return;
            }
        }
        pGVar5.SetActive(true);
        pGVar4 = GameInfo.Instance;
        bVar3 = pGVar4.IsPlayingRepeatBattle();
        if (bVar3)
        {
            pUVar6 = UI_Battle.Instance;
            pUVar6.SetActive_RepeatBattleBlock(true);
            pUVar6 = UI_Battle.Instance;
            pUVar6.SetPanelDepth_RepeatBattle(0x3e9);
        }
        else
        {
            pUVar6 = UI_Battle.Instance;
            pUVar6.SetActive_RepeatBattle(false);
        }
        return;
    }

    public bool IsCheckedRepeatBattle()
    {
        bool bVar1;
        bVar1 = this.MOKNJOMKKFL.value;
        return bVar1;
    }

    public void InitCronousSeriesBattle()
    {
        bool bVar1;
        bool bVar2;
        Transform pTVar3;
        UILabel this_00;
        TableManager pTVar4;
        string LNENGBAHBKI;
        GameInfo pGVar5;
        UIButton pUVar6;
        Callback this_01;
        GameObject BGPFPBHEKJL;
        UIToggle this_02;
        List<EventDelegate> GKMEFHBPPKM;
        ChapterStr GStack_200;
        CronustowerStr GStack_178;
        StageStr GStack_148;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_CheckBox/Label_Repeat");
        this_00 = pTVar3.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        LNENGBAHBKI = pTVar4.GetDescription("continuous_battle_01");
        this_00.text = LNENGBAHBKI;
        this_02 = this.MOKNJOMKKFL;
        bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.CRONUS_SERIES_BATTLE);
        if (bVar1)
        {
            bVar2 = UIUtilityClass.IsValidCronousSeriesBattle(0);
            bVar1 = false;
            if (bVar2)
            {
                pGVar5 = GameInfo.Instance;
                GStack_148 = pGVar5.CurrentStage;
                bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(GStack_148.mNext_stage);
            }
        }
        else
        {
            bVar1 = false;
        }
        this_02.value = bVar1;
        pUVar6 = this.MOKNJOMKKFL.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar6.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            GameInfo this_00;
            CommonMessageBox this_01;
            TableManager pTVar2;
            string NIALLLEJJJA;
            string AACDGMKJPIM;
            string AHFAENKFOJE;
            StageStr GStack_148;

            bVar1 = this.MOKNJOMKKFL.value;
            if (bVar1)
            {
                bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(0);
                if (!(bVar1))
                {
                    CommonMessageBox.Instance.ShowOk(
                        TableManager.Instance.GetDescription("continuous_battle_04"),
                        TableManager.Instance.GetDescription("continuous_battle_05"),
                        TableManager.Instance.GetDescription("common0003"),
                        (UI_MessageBox.Action IHDIMAPMCNH) =>
                        {
                            this.MOKNJOMKKFL.value = false;
                            return;
                        }
                    );
                    return;
                }
                if ((this.JOEPFJACBNN) == EBATTLE_RESULT_TYPE.SUCCESS)
                {
                    this_00 = GameInfo.Instance;
                    GStack_148 = this_00.CurrentStage;
                    bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(GStack_148.mNext_stage);
                    if (!(bVar1))
                    {
                        CommonMessageBox.Instance.ShowOk(
                            TableManager.Instance.GetDescription("continuous_battle_04"),
                            TableManager.Instance.GetDescription("continuous_battle_05"),
                            TableManager.Instance.GetDescription("common0003"),
                            (UI_MessageBox.Action IHDIMAPMCNH) =>
                            {
                                this.MOKNJOMKKFL.value = false;
                                return;
                            }
                        );
                        return;
                    }
                }
                this_01 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("continuous_battle_02");
                pTVar2 = TableManager.Instance;
                AACDGMKJPIM = pTVar2.GetDescription("continuous_battle_03");
                pTVar2 = TableManager.Instance;
                AHFAENKFOJE = pTVar2.GetDescription("common0003");
                this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, (UI_MessageBox.Action IHDIMAPMCNH) =>
                {
                    if ((IHDIMAPMCNH) != (UI_MessageBox.Action.OKorNO))
                    {
                        return;
                    }
                    this.MOKNJOMKKFL.value = false;
                    return;
                });
            }
            return;
        });
        pTVar4 = TableManager.Instance;
        pGVar5 = GameInfo.Instance;
        GStack_148 = pGVar5.CurrentStage;
        GStack_178 = pTVar4.GetCronustowerInfo(GStack_148.mID);
        BGPFPBHEKJL = this.gameObject;
        pGVar5 = GameInfo.Instance;
        GStack_200 = pGVar5.CurrentChapter;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, ((GStack_200.mType) == ChapterType.Cronous) && ((GStack_178.mIsHidden) == (0)));
        return;
    }

    public void SetResultCronousSeriesBattle(EBATTLE_RESULT_TYPE ABGAJNCDLLL)
    {
        bool bVar2;
        TableManager this_00;
        GameInfo pGVar3;
        GameObject BGPFPBHEKJL;
        UI_Battle pUVar4;
        ChapterStr GStack_200;
        CronustowerStr GStack_178;
        StageStr GStack_148;

        this.JOEPFJACBNN = ABGAJNCDLLL;
        this_00 = TableManager.Instance;
        pGVar3 = GameInfo.Instance;
        GStack_148 = pGVar3.CurrentStage;
        GStack_178 = this_00.GetCronustowerInfo(GStack_148.mID);
        pGVar3 = GameInfo.Instance;
        GStack_200 = pGVar3.CurrentChapter;
        BGPFPBHEKJL = this.gameObject;
        if (((GStack_178.mIsHidden) == (0)) && ((GStack_200.mType) == ChapterType.Cronous))
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            pGVar3 = GameInfo.Instance;
            bVar2 = pGVar3.IsPlayingCronusSeriesBattle();
            if (bVar2)
            {
                if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
                {
                    pUVar4 = UI_Battle.Instance;
                    pUVar4.SetActive_RepeatBattleBlock(true);
                    pUVar4 = UI_Battle.Instance;
                    pUVar4.SetPanelDepth_RepeatBattle(0x3e9);
                }
                else
                {
                    pGVar3 = GameInfo.Instance;
                    pGVar3.ShowCronousSeriesBattleReward();
                }
            }
            else
            {
                pUVar4 = UI_Battle.Instance;
                pUVar4.SetActive_RepeatBattle(false);
            }
        }
        else
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        }
        return;
    }
}