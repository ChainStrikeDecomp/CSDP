using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Pvp_Battle : BaseSubUI
{
    private List<GameDefine.BattleListData> LKECAIBMKNC;
    protected UI_UPGridReuse OKANNJAGFLH;

    public override void Awake()
    {
        int BNIBFABJFMI;
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        PvPManager this_01;
        UserInfo pUVar7;
        UserInfo this_02;
        UISprite AFGHGGHIJIN;
        List<EventDelegate> pLVar8;
        UserInfoObj GStack_270;
        CharRscTableStr GStack_1a8;
        UserInfoObj GStack_120;
        int iStack_54;

        iStack_54 = 0;
        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Label_TabTitle");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0119");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Btn_Guide");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5.onClick;
        EventDelegate.Set(pLVar8, this.ClickInfo);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Scroll View/Grid");
        var pUVar5_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar5_00;
        pUVar5_00.InitSlots<UI_Pvp_BattleSlot>(this.InitSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Auto_Matching/Btn_Fight");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5.onClick;
        EventDelegate.Set(pLVar8, this.ClickBattle);
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Background/Label_Fight");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0115");
        pUVar2.text = pSVar4;
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Background/Label-cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_01 = PvPManager.Instance;
        iStack_54 = this_01.GetNeedPvpTicket();
        var IPJKHGDPJFJ = Inlined.FUN_024e61d4(iStack_54);
        pSVar4 = UtilityClass.StrFormat("-{0}", IPJKHGDPJFJ);
        pUVar2.text = pSVar4;
        pUVar7 = UserInfo.Instance;
        this_02 = UserInfo.Instance;
        GStack_120 = this_02.UserInfoObj;
        BNIBFABJFMI = pUVar7.GetRepresentativeCharResourceTableID_ByCharUID(GStack_120.mRepresentative);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Auto_Matching/Portrait_Me/Portrait");
        AFGHGGHIJIN = pTVar1.GetComponent<UISprite>();
        pTVar3 = TableManager.Instance;
        GStack_1a8 = pTVar3.GetCharResourceTable(BNIBFABJFMI);
        UIUtilityClass.SetSprite(GStack_1a8.mPortraitSprite, AFGHGGHIJIN);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Auto_Matching/Portrait_Me/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar7 = UserInfo.Instance;
        GStack_270 = pUVar7.UserInfoObj;
        pUVar2.text = GStack_270.mGameNickName;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Bar_Match_Result/Label_Shop");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0116");
        pUVar2.text = pSVar4;
        return;
    }

    public void ClickBattle()
    {
        bool bVar2;
        int iVar3;
        GameInfo pGVar4;
        TableManager pTVar5;
        List<StageStr> this_00;
        PvPManager pPVar6;
        UserInfo pUVar7;
        CharacterObj[] pGVar8;
        EquipmentObj[] pGVar9;
        UIManager pUVar10;
        UIPanel this_02;
        string NIALLLEJJJA;
        CommonMessageBox this_03;
        int index;
        string AACDGMKJPIM;
        StageStr GStack_360;
        StageStr GStack_268;
        ChapterStr GStack_170;
        ChapterStr GStack_e8;

        pGVar4 = GameInfo.Instance;
        bVar2 = pGVar4.IsPlayingPvpSeriesBattle();
        if (!(bVar2))
        {
            pGVar4 = GameInfo.Instance;
            pTVar5 = TableManager.Instance;
            GStack_e8 = pTVar5.GetChapter(ChapterType.PVP, ChapterIndex.None, ComplexType.NONE);
            pGVar4.CurrentChapter = GStack_e8;
            pTVar5 = TableManager.Instance;
            pGVar4 = GameInfo.Instance;
            GStack_170 = pGVar4.CurrentChapter;
            this_00 = pTVar5.GetStageList(GStack_170.mID);
            index = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                GStack_268 = this_00[index];
                if ((GStack_268.mStage_type) == ESTAGE_TYPE.PVP_STAGE)
                {
                    pGVar4 = GameInfo.Instance;
                    GStack_268 = this_00[index];
                    GStack_360 = GStack_268;
                    pGVar4.CurrentStage = GStack_360;
                    break;
                }
                index = (index) + (1);
            }
            bVar2 = UIUtilityClass.IsEnoughTicket();
            if (bVar2)
            {
                pPVar6 = PvPManager.Instance;
                bVar2 = pPVar6.IsSeason();
                if (bVar2)
                {
                    pUVar7 = UserInfo.Instance;
                    var GStack_268_00 = pUVar7.UserInfoObj;
                    pUVar7 = UserInfo.Instance;
                    pGVar8 = pUVar7.GetCharObjs();
                    if ((pGVar8.Length) < (GStack_268_00.mCharSlotNum))
                    {
                        pUVar7 = UserInfo.Instance;
                        iVar3 = pUVar7.GetMaxEquipCount();
                        pUVar7 = UserInfo.Instance;
                        pGVar9 = pUVar7.GetUnInstalledEquips_1(EQUIPMENT_TYPE.EQUIP);
                        if ((pGVar9.Length) < (iVar3))
                        {
                            pUVar7 = UserInfo.Instance;
                            iVar3 = pUVar7.GetMaxRelicCount();
                            pUVar7 = UserInfo.Instance;
                            pGVar9 = pUVar7.GetUnInstalledEquips_1(EQUIPMENT_TYPE.RELIC);
                            if ((pGVar9.Length) < (iVar3))
                            {
                                pUVar10 = UIManager.Instance;
                                var pOVar11 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Flow) as UI_Pvp_Flow;
                                if ((pOVar11) != (null))
                                {
                                    var uiFlow = pOVar11;
                                    pOVar11.ShowMatching(UI_Pvp_Flow_Matching.eSTATE.FINDING, null, 0.0f);
                                    this_02 = pOVar11.GetComponent<UIPanel>();
                                    this_02.depth = 0x7d2;
                                    this_02.sortingOrder = 2;
                                    pUVar10 = UIManager.Instance;
                                    pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                                    pPVar6 = PvPManager.Instance;
                                    pPVar6.SendRankBattleMatching(() =>
                                    {
                                        IEnumerator routine;

                                        routine = this.StartShowReady(uiFlow);
                                        this.StartCoroutine(routine);
                                        return;
                                    });
                                    return;
                                }
                            }
                            pTVar5 = TableManager.Instance;
                            NIALLLEJJJA = pTVar5.GetDescription("common_msg0049");
                            this_03 = CommonMessageBox.Instance;
                            AACDGMKJPIM = String.Empty;
                            this_03.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action HAIGDEJKPGC) =>
                            {
                                bool bVar1;
                                TableManager this_00;
                                ToReverse pTVar2;
                                GameInfo this_01;
                                int GJFGDJHLAGM;
                                StageStr GStack_128;
                                int iStack_24;

                                if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                                {
                                    this_00 = TableManager.Instance;
                                    bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                    pTVar2 = ToReverse.Begin(Goto.Type.StageNotReady);
                                    if (!(bVar1))
                                    {
                                        GJFGDJHLAGM = 2;
                                    }
                                    else
                                    {
                                        GJFGDJHLAGM = 0;
                                    }
                                    pTVar2 = pTVar2.GotoType(Goto.Type.Char, GJFGDJHLAGM, !(bVar1) ? 1 : 0);
                                    this_01 = GameInfo.Instance;
                                    GStack_128 = this_01.CurrentStage;
                                    iStack_24 = GStack_128.mID;
                                    pTVar2 = pTVar2.Parameter(iStack_24, null, true);
                                    pTVar2.End();
                                }
                                return;
                            });
                        }
                        else
                        {
                            pTVar5 = TableManager.Instance;
                            NIALLLEJJJA = pTVar5.GetDescription("common_msg0014");
                            this_03 = CommonMessageBox.Instance;
                            AACDGMKJPIM = String.Empty;
                            this_03.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action HAIGDEJKPGC) =>
                            {
                                bool bVar1;
                                TableManager this_00;
                                ToReverse pTVar2;
                                GameInfo this_01;
                                int GJFGDJHLAGM;
                                StageStr GStack_128;
                                int iStack_24;

                                if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                                {
                                    this_00 = TableManager.Instance;
                                    bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                    pTVar2 = ToReverse.Begin(Goto.Type.StageNotReady);
                                    if (bVar1)
                                    {
                                        GJFGDJHLAGM = 0;
                                    }
                                    else
                                    {
                                        GJFGDJHLAGM = 2;
                                    }
                                    pTVar2 = pTVar2.GotoType(Goto.Type.Char, GJFGDJHLAGM, 0);
                                    this_01 = GameInfo.Instance;
                                    GStack_128 = this_01.CurrentStage;
                                    iStack_24 = GStack_128.mID;
                                    pTVar2 = pTVar2.Parameter(iStack_24, null, true);
                                    pTVar2.End();
                                }
                                return;
                            });
                        }
                    }
                    else
                    {
                        pTVar5 = TableManager.Instance;
                        NIALLLEJJJA = pTVar5.GetDescription("common_msg0013");
                        this_03 = CommonMessageBox.Instance;
                        AACDGMKJPIM = String.Empty;
                        this_03.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action HAIGDEJKPGC) =>
                        {
                            ToReverse pTVar1;
                            GameInfo this_00;
                            StageStr GStack_128;
                            int iStack_24;

                            if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                            {
                                pTVar1 = ToReverse.Begin(Goto.Type.StageNotReady);
                                pTVar1 = pTVar1.GotoType(Goto.Type.Char, 0, 0);
                                this_00 = GameInfo.Instance;
                                GStack_128 = this_00.CurrentStage;
                                iStack_24 = GStack_128.mID;
                                pTVar1 = pTVar1.Parameter(iStack_24, null, true);
                                pTVar1.End();
                            }
                            return;
                        });
                    }
                }
                else
                {
                    pPVar6 = PvPManager.Instance;
                    pPVar6.ShowIsNotSeason(null);
                }
            }
            else
            {
                UIUtilityClass.ShowNotEnoughTicket(null);
            }
        }
        return;
    }

    public void ClickInfo()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        var _ = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Battle_Info) as UI_Pvp_Battle_Info;
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_Pvp_BattleSlot this_00;
        BattleListData GStack_2e0;
        BattleListData GStack_190;

        this_00 = KPABBBGBLAP.GetComponent<UI_Pvp_BattleSlot>();
        GStack_190 = this.LKECAIBMKNC[FGNBLEPEEJI];
        GStack_2e0 = GStack_190;
        this_00.SetData(GStack_2e0);
        return;
    }

    public void SetData(UserBattleRankObj JNOBDOKFNCG, List<BattleListData> BNEOLGCNGKE)
    {
        bool bVar1;
        int NFCBLLCLGHM;
        PvPManager pPVar2;
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        UI_UPGridReuse this_02;

        this.LKECAIBMKNC = BNEOLGCNGKE;
        if ((BNEOLGCNGKE) != (null))
        {
            BNEOLGCNGKE.Sort((BattleListData LGEHBDIOBEC, BattleListData GNLEADMOMJK) =>
            {
                int iVar1;
                iVar1 = Inlined.FUN_024e6118(LGEHBDIOBEC.mIndex, GNLEADMOMJK.mIndex);
                return -(iVar1);
            });
            this_02 = this.OKANNJAGFLH;
            NFCBLLCLGHM = this.LKECAIBMKNC.Count;
            this_02.UpdateSlotDatas(NFCBLLCLGHM);
            pPVar2 = PvPManager.Instance;
            bVar1 = pPVar2.mShowRefreshList;
            if (bVar1)
            {
                this_00 = CommonMessageBox.Instance;
                this_01 = TableManager.Instance;
                NIALLLEJJJA = this_01.GetDescription("arena_0102");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                pPVar2 = PvPManager.Instance;
                pPVar2.mShowRefreshList = false;
                return;
            }
        }
        return;
    }

    public IEnumerator StartShowReady(UI_Pvp_Flow uiFlow)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        UI_Pvp_Flow this_02;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_02 = uiFlow;
                this_02.ShowMatching(UI_Pvp_Flow_Matching.eSTATE.FINDED, () =>
                {
                    UIManager pUVar1;

                    pUVar1 = UIManager.Instance;
                    pUVar1.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Pvp);
                    uiFlow.ShowOpening();
                    pUVar1 = UIManager.Instance;
                    pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    return;
                }, 0.5f);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new(0.5f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}