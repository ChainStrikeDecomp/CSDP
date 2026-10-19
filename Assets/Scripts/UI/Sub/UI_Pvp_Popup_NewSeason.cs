using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Pvp_Popup_NewSeason : BaseSubUI
{
    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        UISprite this_00;
        PvPManager this_01;
        UITweener[] pTVar6;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar9;
        PvpGrade GStack_100;
        BattleInfo GStack_d8;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0048");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Label_Contents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0049");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Button_Ok/Label_No");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0001");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Button_Ok");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_NewSeason);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Icon/Slot");
        this_00 = pTVar1.GetComponent<UISprite>();
        pTVar3 = TableManager.Instance;
        this_01 = PvPManager.Instance;
        GStack_d8 = this_01.mBattleInfo;
        GStack_100 = pTVar3.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, GStack_d8.mMyRank.mScore);
        pSVar4 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_100.mPvp_grade);
        this_00.spriteName = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background");
        pTVar6 = pTVar1.GetComponents<UITweener>();
        uVar9 = 0;
        while (true)
        {
            if ((pTVar6.Length) <= (uVar9))
            {
                return;
            }
            if ((pTVar6[uVar9]) == (null))
            {
                break;
            }
            pTVar6[uVar9].PlayForward();
            uVar9 = (uVar9) + (1);
        }
    }

    public void Start()
    {
        bool bVar2;
        int iVar3;
        UIManager this_00;
        BaseSubUI x;
        UIPanel this_01;
        UIPanel this_02;

        this_00 = UIManager.Instance;
        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Nexus_Setting) as UI_Nexus_Setting;
        bVar2 = x != null;
        if (!(bVar2))
        {
            return;
        }
        this_01 = this.GetComponent<UIPanel>();
        this_02 = x.GetComponent<UIPanel>();
        if ((this_02) != (null))
        {
            iVar3 = this_02.depth;
            if ((this_01) != (null))
            {
                this_01.depth = (iVar3) + (-(1));
                return;
            }
        }
    }
}