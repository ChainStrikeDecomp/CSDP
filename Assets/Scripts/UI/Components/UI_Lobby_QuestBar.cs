using Goto;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Lobby_QuestBar : MonoBehaviour
{
    private Transform LOGKECEGFMB;
    private GameObject CBHADDEHNFB;
    private TweenAlpha JAMDGKALGEG;
    private TweenPosition PIFONNEPLNJ;
    private UILabel FCPPDMNMEDH;
    private UILabel OFHFJKMEGHL;
    private GameObject BPGFFHKDKPG;
    private GameObject EGLOLEPFLHE;
    private GameDefine.QuestMainStr ODFCLDCFCHL;
    public static eSTATE QuestBarState;

    public enum eSTATE
    {
        DISABLE = 0,
        OPEN = 1,
        CLOSE = 2
    }

    static UI_Lobby_QuestBar()
    {
        QuestBarState = eSTATE.OPEN;
    }

    public void Init(Transform EEEDHJHDAME)
    {
        QuestMainStr pGVar1;
        bool bVar2;
        Transform pTVar3;
        GameObject pGVar4;
        TweenPosition pTVar5;
        TweenAlpha pTVar6;
        UILabel pUVar7;
        UIButton pUVar8;
        UPTutorialManager this_00;
        bool uVar11;
        string pSVar12;
        string pSVar14;
        TableManager this_01;
        eSTATE iVar16;
        List<EventDelegate> pLVar18;
        QuestMainStr GStack_98;

        this.LOGKECEGFMB = EEEDHJHDAME;
        pTVar3 = EEEDHJHDAME.Find("Group_Questbar");
        pGVar4 = pTVar3.gameObject;
        this.CBHADDEHNFB = pGVar4;
        pTVar3 = this.LOGKECEGFMB.Find("Group_Questbar/Btn_Questbar");
        pTVar5 = pTVar3.GetComponent<TweenPosition>();
        this.PIFONNEPLNJ = pTVar5;
        pTVar3 = this.LOGKECEGFMB.Find("Group_Questbar/Btn_Questbar");
        pTVar6 = pTVar3.GetComponent<TweenAlpha>();
        this.JAMDGKALGEG = pTVar6;
        pTVar3 = this.LOGKECEGFMB.Find("Group_Questbar/Btn_Questbar/Arrow1");
        pGVar4 = pTVar3.gameObject;
        this.BPGFFHKDKPG = pGVar4;
        pTVar3 = this.LOGKECEGFMB.Find("Group_Questbar/Btn_Questbar/Arrow2");
        pGVar4 = pTVar3.gameObject;
        this.EGLOLEPFLHE = pGVar4;
        pTVar3 = this.LOGKECEGFMB.Find("Group_Questbar/Btn_Questbar/Base/Label_Title");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.FCPPDMNMEDH = pUVar7;
        pTVar3 = this.LOGKECEGFMB.Find("Group_Questbar/Btn_Questbar/Base/Label_Description");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.OFHFJKMEGHL = pUVar7;
        pTVar3 = this.LOGKECEGFMB.Find("Group_Questbar/Btn_Questbar");
        pUVar8 = pTVar3.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.OnSwitch);
        pTVar3 = this.LOGKECEGFMB.Find("Group_Questbar/Btn_Questbar/Base");
        pUVar8 = pTVar3.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.OnGoto);
        this.FCPPDMNMEDH.text = String.Empty;
        this.OFHFJKMEGHL.text = String.Empty;
        GStack_98 = Quest.Manager.GetFocusedQuest(false);
        pGVar1 = this.ODFCLDCFCHL;
        pGVar1 = GStack_98;
        bVar2 = EditorGameOption.IsValidTutorial;
        if (bVar2)
        {
            this_00 = UPTutorialManager.Instance;
            bVar2 = this_00.IsCleared(0xaf);
            if (!bVar2)
            {
                QuestBarState = eSTATE.CLOSE;
            }
        }
        else
        {
            GStack_98 = Quest.Manager.GetCapturedMainQuest();
            var auStack_e8 = GStack_98;
            uVar11 = pGVar1.Equals(auStack_e8);
            if (!uVar11)
            {
                QuestBarState = eSTATE.OPEN;
            }
        }
        pSVar12 = LocalPlayerData.GetString(LocalPlayerData.Type.QUEST_BAR_STATE);
        pSVar12 = pSVar12.ToUpper();
        bVar2 = pSVar12.Equals(String.Empty);
        if (bVar2)
        {
            iVar16 = eSTATE.OPEN;
        }
        else
        {
            pSVar14 = eSTATE.OPEN.ToString();
            pSVar14 = pSVar14.ToUpper();
            bVar2 = pSVar14 == pSVar12;
            iVar16 = eSTATE.OPEN;
            if (!(bVar2))
            {
                iVar16 = eSTATE.CLOSE;
            }
        }
        UI_Lobby_QuestBar.QuestBarState = iVar16;
        this_01 = TableManager.Instance;
        bVar2 = this_01.IsBlockedFunctionControl("lobby_MainQuest");
        if (bVar2)
        {
            UI_Lobby_QuestBar.QuestBarState = eSTATE.CLOSE;
        }
        Quest.Manager.CaptureProgressingMainQuest();
        this.UpdateContents();
        return;
    }

    public void SetState(eSTATE IINBFAGPPKF)
    {
        bool bVar1;
        TableManager pTVar2;
        string pSVar3;
        bool uVar4;
        GameInfo this_00;
        GameObject pGVar5;
        UILabel pUVar6;
        StageStr GStack_240;
        StageStr GStack_148;

        GStack_148 = new();
        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_MainQuest");
        if (bVar1)
        {
            UI_Lobby_QuestBar.QuestBarState = 0;
            pGVar5 = this.CBHADDEHNFB;
            UtilityClass.SetActiveSafe(pGVar5, false);
            return;
        }
        if ((IINBFAGPPKF) == (UI_Lobby_QuestBar.eSTATE.CLOSE))
        {
            pGVar5 = this.CBHADDEHNFB;
            UtilityClass.SetActiveSafe(pGVar5, true);
            UtilityClass.SetActiveSafe(this.BPGFFHKDKPG, true);
            UtilityClass.SetActiveSafe(this.EGLOLEPFLHE, false);
            if ((this.PIFONNEPLNJ) != (null))
            {
                this.PIFONNEPLNJ.PlayReverse();
                return;
            }
        }
        if ((IINBFAGPPKF) != (UI_Lobby_QuestBar.eSTATE.OPEN))
        {
            if ((IINBFAGPPKF) != (UI_Lobby_QuestBar.eSTATE.DISABLE))
            {
                return;
            }
            pGVar5 = this.CBHADDEHNFB;
            UtilityClass.SetActiveSafe(pGVar5, false);
            return;
        }
        pGVar5 = this.CBHADDEHNFB;
        UtilityClass.SetActiveSafe(pGVar5, true);
        UtilityClass.SetActiveSafe(this.BPGFFHKDKPG, false);
        UtilityClass.SetActiveSafe(this.EGLOLEPFLHE, true);
        pUVar6 = this.FCPPDMNMEDH;
        pTVar2 = TableManager.Instance;
        pSVar3 = UtilityClass.StrFormat("{0}_enter", this.ODFCLDCFCHL.mTitle);
        pSVar3 = pTVar2.GetDescription(pSVar3);
        pUVar6.text = pSVar3;
        pTVar2 = TableManager.Instance;
        GStack_240 = pTVar2.GetStage_1(this.ODFCLDCFCHL.mGoto_Value);
        GStack_148 = GStack_240;
        uVar4 = Inlined.FUN_01b28bac(GStack_148);
        if (uVar4)
        {
            this_00 = GameInfo.Instance;
            bVar1 = this_00.IsClearedStage(GStack_148.mOpen_condition, true);
            if (bVar1)
            {
                pUVar6 = this.OFHFJKMEGHL;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription(this.ODFCLDCFCHL.mCondition_Desc);
                pUVar6.text = pSVar3;
                if ((this.PIFONNEPLNJ) != (null))
                {
                    this.PIFONNEPLNJ.PlayForward();
                    return;
                }
                return;
            }
        }
        pUVar6 = this.OFHFJKMEGHL;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription(this.ODFCLDCFCHL.mCondition_Desc);
        pSVar3 = UtilityClass.StrFormat("[A6A3A4]{0}[-]", pSVar3);
        pUVar6.text = pSVar3;
        if ((this.PIFONNEPLNJ) != (null))
        {
            this.PIFONNEPLNJ.PlayForward();
            return;
        }
        return;
    }


    public void SetAlpha(bool DBGHPIJENHO)
    {
        TweenAlpha this_00;
        if ((UI_Lobby_QuestBar.QuestBarState) == (0))
        {
            return;
        }
        this_00 = this.JAMDGKALGEG;
        if (DBGHPIJENHO)
        {
            this_00.PlayForward();
            return;
        }
        this_00.PlayReverse();
        return;
    }

    public void UpdateContents()
    {
        bool uVar1;
        eSTATE IINBFAGPPKF;

        uVar1 = Inlined.FUN_01b27ce8(this.ODFCLDCFCHL);
        if (!uVar1)
        {
            IINBFAGPPKF = UI_Lobby_QuestBar.eSTATE.DISABLE;
        }
        else
        {
            IINBFAGPPKF = UI_Lobby_QuestBar.QuestBarState;
        }
        this.SetState(IINBFAGPPKF);
        return;
    }

    public void OnGoto()
    {
        UPSceneManager.Instance.BeginFade(() =>
        {
            ToMove.Excute((Goto.Type)this.ODFCLDCFCHL.mGoto_Type, true, this.ODFCLDCFCHL.mGoto_Value, 0);
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void OnSwitch()
    {
        string pSVar3;
        eSTATE iVar6;
        eSTATE iVar7;

        iVar6 = QuestBarState;
        if ((iVar6) == (0))
        {
            return;
        }
        iVar7 = eSTATE.OPEN;
        if ((iVar6) == eSTATE.OPEN)
        {
            iVar7 = eSTATE.CLOSE;
        }
        QuestBarState = iVar7;
        pSVar3 = QuestBarState.ToString();
        pSVar3 = pSVar3.ToLower();
        LocalPlayerData.SetData_2(LocalPlayerData.Type.QUEST_BAR_STATE, pSVar3);
        this.SetState(UI_Lobby_QuestBar.QuestBarState);
        return;
    }
}