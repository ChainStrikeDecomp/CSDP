using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_User_Levelup : BaseSubUI
{
    public override void Awake()
    {
        Transform OHJPMCMDAFE;

        base.Awake();
        OHJPMCMDAFE = this.transform;
        UIUtilityClass.SetScale(OHJPMCMDAFE);
        return;
    }


    public void Init(Action HCEJIEGCLAG, Action ACNMKHLKKMF)
    {
        Transform pTVar1;
        UIManager this_01;
        UIButton pUVar2;
        ParticleSystem[] pUVar3;
        UILabel pUVar5;
        UserInfo pUVar6;
        string pSVar7;
        TableManager this_04;
        List<EventDelegate> GKMEFHBPPKM;
        uint uVar8;
        UserInfoObj GStack_390;
        UserExpStr GStack_2c8;
        UserInfoObj GStack_2b0;
        UserInfoObj GStack_1e8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Title/Title");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        SoundHelper.Play("se_ui_user_level_up", 0.0f);
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        pTVar1 = this.transform;
        var pUVar2_1 = pTVar1.GetComponent<UIAnimationEvent>();
        pUVar2_1.SetEvent("EndAni", () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            if ((ACNMKHLKKMF) != (null))
            {
                ACNMKHLKKMF.Invoke();
                return;
            }
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_User_Levelup);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            if ((HCEJIEGCLAG) != (null))
            {
                HCEJIEGCLAG.Invoke();
                return;
            }
            return;
        });
        pUVar3 = this.GetComponentsInChildren<ParticleSystem>();
        uVar8 = 0;
        while (true)
        {
            if ((pUVar3.Length) <= (uVar8))
            {
                break;
            }
            pUVar3[uVar8].Play(false);
            uVar8 = (uVar8) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Level/Label_Level");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar6 = UserInfo.Instance;
        GStack_1e8 = pUVar6.UserInfoObj;
        var auStack_108 = GStack_1e8;
        pSVar7 = Inlined.FUN_024e61d4(auStack_108.mLevel);
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Reward/Base/Label_Level");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this_04 = TableManager.Instance;
        pUVar6 = UserInfo.Instance;
        GStack_2b0 = pUVar6.UserInfoObj;
        GStack_2c8 = this_04.GetUserLevel(GStack_2b0.mLevel);
        var uStack_120 = GStack_2c8;
        pSVar7 = Inlined.FUN_024e61d4(uStack_120.mPVE_Ticket_Max);
        pUVar5.text = pSVar7;
        pUVar6 = UserInfo.Instance;
        GStack_390 = pUVar6.UserInfoObj;
        if ((GStack_390.mLevel) == (2))
        {
            Achievement.Clear(1);
        }
        return;
    }
}