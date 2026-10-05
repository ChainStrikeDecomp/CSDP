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
}