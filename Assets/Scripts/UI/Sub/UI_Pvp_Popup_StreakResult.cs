using System;
using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Pvp_Popup_StreakResult : BaseSubUI
{
    public void Init(int OIEOKCOBHNG, int OLOHLNCODGG, int JPEEECFOAAM, int IOHGJOAFCMG, int HJBAKAMPKML, int EJHEDKNHMIC, int NJAKHGCPHCN)
    {
        string ppSVar1;
        string ppSVar2;
        int iVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UISprite pUVar8;
        string KJBEPNIOLDN;
        UIButton this_00;
        int local_a0;
        int local_9c;
        PvpGrade GStack_98;
        int local_6c;
        int local_68;
        int local_64;

        local_6c = NJAKHGCPHCN;
        local_68 = EJHEDKNHMIC;
        local_64 = IOHGJOAFCMG;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Background/Title/Label_Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("arena_0108");
        pUVar5.text = pSVar7;
        pTVar6 = TableManager.Instance;
        GStack_98 = pTVar6.GetPvpGradeByScore(GameDefine.PVP_GRADE_TYPE.PVP, IOHGJOAFCMG);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Rank/Icon");
        pUVar8 = pTVar4.GetComponent<UISprite>();
        pSVar7 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_98.mPvp_grade);
        pUVar8.spriteName = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Rank/Box/Label_Point");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription(GStack_98.mDescription);
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_VsResult/Label_VsResult_Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("arena_0116");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_VsResult/Label_VsResult_Data");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        local_9c = OIEOKCOBHNG;
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("arena_0109");
        local_a0 = OLOHLNCODGG;
        pTVar6 = TableManager.Instance;
        KJBEPNIOLDN = pTVar6.GetDescription("arena_0110");
        pSVar7 = UtilityClass.StrFormat("{0}{1} {2}{3}", local_9c.ToString(), pSVar7, local_a0.ToString(), KJBEPNIOLDN);
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Point/Label_Point_Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("arena_0117");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Point/Label_Point_data_Default");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar7 = local_64.ToString();
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Point/Label_Point_data_fluctuation");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar7 = GetScore(JPEEECFOAAM, local_64);
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Record/Label_Record_Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("arena_0118");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Record/Label_Record_data");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar7 = local_68.ToString();
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Record/Label_Record_fluctuation/Arrow");
        pUVar8 = pTVar4.GetComponent<UISprite>();
        iVar3 = local_68;
        ppSVar1 = "ui_icon_up";
        if ((HJBAKAMPKML) <= (iVar3))
        {
            ppSVar1 = "ui_icon_equal";
        }
        ppSVar2 = "ui_icon_down";
        if ((iVar3) <= (HJBAKAMPKML))
        {
            ppSVar2 = ppSVar1;
        }
        pUVar8.spriteName = ppSVar2;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Record/Label_Record_fluctuation");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar7 = GetRankDiff(HJBAKAMPKML, local_68);
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Group_Reward/Label_Record_fluctuation");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar7 = local_6c.ToString();
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("MessageBox/Background/Button_Ok");
        this_00 = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(this_00.onClick, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_StreakResult);
            return;
        });
        pTVar4 = this_00.transform;
        pTVar4 = pTVar4.Find("Label_No");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        return;
    }

    public string GetScore(int JPEEECFOAAM, int IOHGJOAFCMG)
    {
        int value;
        TableManager pTVar2;
        string pSVar3;
        string ppSVar4;
        int local_28;
        int local_24;
        string IBCMBJBAJOD;

        local_24 = 0;
        value = (IOHGJOAFCMG) - (JPEEECFOAAM);
        if (((value) == (0)) || ((IOHGJOAFCMG) < (JPEEECFOAAM)))
        {
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("arena_0121");
            local_28 = Mathf.Abs(value);
            IBCMBJBAJOD = local_28.ToString();
            ppSVar4 = "{0}[ff0000]{1}[-]";
        }
        else
        {
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("arena_0120");
            local_24 = value;
            IBCMBJBAJOD = Inlined.FUN_024e6208(local_24, "N0");
            ppSVar4 = "{0}[9ff21e]{1}[-]";
        }
        pSVar3 = UtilityClass.StrFormat_1(ppSVar4, pSVar3, IBCMBJBAJOD);
        return pSVar3;
    }

    public string GetRankDiff(int HJBAKAMPKML, int EJHEDKNHMIC)
    {
        int value;
        string IPJKHGDPJFJ;
        string pSVar1;
        string ppSVar2;
        int local_24;

        value = (EJHEDKNHMIC) - (HJBAKAMPKML);
        local_24 = 0;
        if (((value) == (0)) || ((EJHEDKNHMIC) < (HJBAKAMPKML)))
        {
            if ((HJBAKAMPKML) <= (EJHEDKNHMIC))
            {
                return string.Empty;
            }
            local_24 = Mathf.Abs(value);
            IPJKHGDPJFJ = Inlined.FUN_024e6208(local_24, "N0");
            ppSVar2 = "[9ff21e]{0}[-]";
        }
        else
        {
            local_24 = value;
            IPJKHGDPJFJ = Inlined.FUN_024e6208(local_24, "N0");
            ppSVar2 = "[ff0000]{0}[-]";
        }
        pSVar1 = UtilityClass.StrFormat(ppSVar2, IPJKHGDPJFJ);
        return pSVar1;
    }
}