using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Guild_Battle : BaseMainUI
{
    private GameObject KLFMHFCEGBF;
    private UISprite FFNLCICBJCC;
    private bool GOPMAAKIHKP;
    private GuildBattle_Group_Guild_Tit PPKNFMNKPAI;
    private UILabel CJLOCAENBDO;
    private UILabel DFFBJPFIEDJ;
    private UI_Guild_Battle_Ready INNMJCNFGIK;

    public void OnDestroy()
    {
        return;
    }

    public void Start()
    {
        UPSceneManager this_00;

        this_00 = UPSceneManager.Instance;
        this_00.EndFade(() =>
        {
            GOPMAAKIHKP = true;
        }, 0.5f);
        return;
    }

    public override void CustomBackFunction()
    {
        UPSceneManager this_00;

        if ((this.GOPMAAKIHKP) == (false))
        {
            return;
        }
        this_00 = UPSceneManager.Instance;
        this_00.BeginFade(() =>
        {
            GuildWarManager pAVar1;
            UPSceneManager this_00;

            this.PPKNFMNKPAI.UnSubWhisperBadge();
            pAVar1 = GuildWarManager.Instance;
            pAVar1.mIsGuildBattleClickBackButton = true;
            this_00 = UPSceneManager.Instance;
            this_00.LoadSceneLobbyOther("Lobby", null);
            return;
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public override void Awake()
    {
        GuildWarManager pAVar2;
        GuildWarManager pAVar3;
        GuildWarManager pAVar4;
        Transform pTVar2;
        GameObject pGVar3;
        UIButton pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        GuildBattle_Group_Guild_Tit pGVar8;
        UIButton pUVar9;
        UIButton pUVar10;
        UIButton pUVar11;
        UIButton this_00;
        UIManager this_01;
        UI_Guild_Battle_Ready this_02;
        UISprite pUVar12;

        pAVar2 = GuildWarManager.Instance;
        pAVar2.mPractice = false;
        pAVar3 = GuildWarManager.Instance;
        pAVar3.mStopPacket = false;
        this.GOPMAAKIHKP = false;
        pAVar4 = GuildWarManager.Instance;
        pAVar4.mScreenType = 0;
        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Time");
        pGVar3 = pTVar2.gameObject;
        this.KLFMHFCEGBF = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Top/UI_Guild_Battle_Btn_Back");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, ClickBack);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Top/Label_Title");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guild_main_01");
        pUVar5.text = pSVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Guild_Tit");
        pGVar3 = pTVar2.gameObject;
        pGVar8 = pGVar3.AddComponent<GuildBattle_Group_Guild_Tit>();
        this.PPKNFMNKPAI = pGVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Bottom_Menu/UI_GuildBattle_Btn_Member");
        pUVar9 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar9.onClick, ClickMember);
        pTVar2 = pUVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guild_main_02");
        pUVar5.text = pSVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Bottom_Menu/UI_GuildBattle_Btn_Info");
        pUVar10 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar10.onClick, ClickInfo);
        pTVar2 = pUVar10.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guild_main_03");
        pUVar5.text = pSVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Bottom_Menu/UI_GuildBattle_Btn_Defense");
        pUVar11 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar11.onClick, ClickDefense);
        pTVar2 = pUVar11.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("rankgame_0006");
        pUVar5.text = pSVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Bottom_Menu/UI_GuildBattle_Btn_Store");
        this_00 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(this_00.onClick, ClickStore);
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("shop0001");
        pUVar5.text = pSVar7;
        pTVar2 = this.KLFMHFCEGBF.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.CJLOCAENBDO = pUVar5;
        pTVar2 = this.KLFMHFCEGBF.transform;
        pTVar2 = pTVar2.Find("Label_Time");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = pUVar5;
        pGVar3 = pUVar5.gameObject;
        pGVar3.SetActive(false);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Ready) as UI_Guild_Battle_Ready;
        this.INNMJCNFGIK = this_02;
        pTVar2 = this_02.transform;
        pTVar2.parent = this.transform;
        this.GroupPrefabDisable();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Bg");
        pUVar12 = pTVar2.GetComponent<UISprite>();
        this.FFNLCICBJCC = pUVar12;
        SoundHelper.StopAll();
        SoundHelper.Play("bgm_guildbattle", 0.0f);
        this.ChangeNetworkStep();
        return;
    }

    private void ClickBack()
    {
        throw new NotImplementedException();
    }

    private void ClickDefense()
    {
        throw new NotImplementedException();
    }

    private void ClickInfo()
    {
        throw new NotImplementedException();
    }

    private void ClickMember()
    {
        throw new NotImplementedException();
    }

    private void ClickStore()
    {
        throw new NotImplementedException();
    }

    private void GroupPrefabDisable()
    {
        throw new NotImplementedException();
    }

    private void ChangeNetworkStep()
    {
        throw new NotImplementedException();
    }

    internal void ScreenChange(GuildWarManager.eSCREEN_TYPE PFHDNAOPOKC)
    {
        throw new NotImplementedException();
    }

    public void SetActive_BackgroundCamera(bool HMJKFJGNEOP)
    {
        throw new NotImplementedException();
    }
}