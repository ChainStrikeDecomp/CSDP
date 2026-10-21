using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Guild_Battle_Ready_Defence : BaseSubUI
{
    private UI_Guild_Battle_Background ONPAJHBCBEG;
    private UIButton LGNHBDBIEDH;
    private UIButton INEBNLGMOMC;
    private List<Button> NHIAKPILJJJ;
    private Vector3 NKLGBADOLOA;
    private float AJKMBFNHHBM;
    private readonly float HHFGJCLDPBG;
    private readonly float FFKCOBDDLAM;
    private UIPlayTween DHIKBNDNDID;
    private UILabel ILMMOFAFBLH;
    private GameObject BIPLOMPDMLB;
    private GameObject CCMGPNLFFNL;
    private TweenPosition[] PPFEKOEGAAP;
    private TweenAlpha[] MCDECBDDCPE;
    private bool FCPIPJBNIFG;

    public struct Button
    {
        public UIButton mBt;
        public GameObject mGoCheck;
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject this_00;
        TweenPosition[] pTVar2;
        TweenAlpha[] pTVar3;
        TweenAlpha pUVar4;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Fx_Start_Battle");
        this_00 = pTVar1.gameObject;
        this.CCMGPNLFFNL = this_00;
        pTVar1 = this_00.transform;
        pTVar2 = pTVar1.GetComponentsInChildren<TweenPosition>();
        this.PPFEKOEGAAP = pTVar2;
        pTVar1 = this.CCMGPNLFFNL.transform;
        pTVar3 = pTVar1.GetComponentsInChildren<TweenAlpha>();
        this.MCDECBDDCPE = pTVar3;
        pTVar1 = this.CCMGPNLFFNL.transform;
        pTVar1 = pTVar1.Find("Label_Main");
        pUVar4 = pTVar1.GetComponent<TweenAlpha>();
        GKMEFHBPPKM = pUVar4.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            this.CCMGPNLFFNL.SetActive(false);
            return;
        });
        this.CCMGPNLFFNL.SetActive(false);
        return;
    }

    public void LateUpdate()
    {
        bool bVar1;
        Vector3 VVar2;

        bVar1 = UtilityClass.GetMouseButtonDown();
        if (bVar1)
        {
            VVar2 = UtilityClass.GetMousePosition();
            this.OnInputDown(VVar2);
        }
        bVar1 = UtilityClass.GetMouseButton();
        if (bVar1)
        {
            VVar2 = UtilityClass.GetMousePosition();
            this.OnInput(VVar2);
        }
        bVar1 = UtilityClass.GetMouseButtonUp();
        if (bVar1)
        {
            VVar2 = UtilityClass.GetMousePosition();
            this.OnInputUp(VVar2);
            return;
        }
        return;
    }

    private void OnInputUp(Vector3 vVar2)
    {
        throw new NotImplementedException();
    }

    private void OnInput(Vector3 vVar2)
    {
        throw new NotImplementedException();
    }

    private void OnInputDown(Vector3 vVar2)
    {
        throw new NotImplementedException();
    }

    public void Init(UI_Guild_Battle_Background.EMode LFANFILBMCK)
    {
        bool bVar2;
        Transform pTVar3;
        GameObject pGVar4;
        UIManager this_00;
        UI_Guild_Battle_Background pUVar5;
        Transform value;
        UIPlayTween pUVar6;
        UILabel pUVar7;
        TableManager this_01;
        string LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Contents_Ready_Battle/GuildBattleDirectionForTutorial");
        pGVar4 = pTVar3.gameObject;
        this.BIPLOMPDMLB = pGVar4;
        pGVar4.SetActive(false);
        this_00 = UIManager.Instance;
        pUVar5 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Background) as UI_Guild_Battle_Background;
        if ((pUVar5) != (null))
        {
            this.ONPAJHBCBEG = pUVar5;
            pTVar3 = pUVar5.transform;
            value = this.transform;
            pTVar3.parent = value;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("BossName");
            pUVar6 = pTVar3.GetComponent<UIPlayTween>();
            this.DHIKBNDNDID = pUVar6;
            pGVar4 = pUVar6.gameObject;
            pGVar4.SetActive(false);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("BossName/UI_Guild_Battle_Ready_Defence_Boss_Start_Btn/Text_Bg/Label");
            pUVar7 = pTVar3.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("guild_default_35");
            pUVar7.text = LNENGBAHBKI;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("BossName/UI_Guild_Battle_Ready_Defence_Boss_Start_Btn/Text_Bg/Label_Boss_Name");
            pUVar7 = pTVar3.GetComponent<UILabel>();
            pUVar5 = this.ONPAJHBCBEG;
            this.ILMMOFAFBLH = pUVar7;
            if ((pUVar5) != (null))
            {
                if ((LFANFILBMCK) == (UI_Guild_Battle_Background.EMode.Friend))
                {
                    pUVar5.ShowFriend();
                }
                else
                {
                    pUVar5.ShowEnemy();
                }
                pGVar4 = this.gameObject;
                bVar2 = pGVar4.activeSelf;
                if (((LFANFILBMCK) == (UI_Guild_Battle_Background.EMode.Enemy)) && (bVar2))
                {
                    this.StartCoroutine("ShowBattleStartFx");
                }
                this.InitArrowBts();
                this.InitDirectionBts(LFANFILBMCK);
                this.InitTopInfo(LFANFILBMCK);
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("BossName/UI_Guild_Battle_Ready_Defence_Boss_Start_Btn");
                var pUVar6_00 = pTVar3.GetComponent<UIButton>();
                GKMEFHBPPKM = pUVar6_00.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar1;
                    Transform this_00;
                    UI_Guild_Battle_Background_Boss this_01;

                    this_00 = this.ONPAJHBCBEG.transform;
                    this_01 = this_00.GetComponentInChildren<UI_Guild_Battle_Background_Boss>();
                    bVar1 = this_01 != null;
                    if (bVar1)
                    {
                        this_01.OnClick();
                        return;
                    }
                    return;
                });
                return;
            }
        }
        this.ONPAJHBCBEG = null;
    }

    private void InitTopInfo(UI_Guild_Battle_Background.EMode lFANFILBMCK)
    {
        throw new NotImplementedException();
    }

    private void InitDirectionBts(UI_Guild_Battle_Background.EMode lFANFILBMCK)
    {
        throw new NotImplementedException();
    }

    private void InitArrowBts()
    {
        throw new NotImplementedException();
    }

    internal void PlayVFXTutorial(bool bVar3)
    {
        throw new NotImplementedException();
    }

    public UI_Guild_Battle_Ready_Defence()
    {
        this.HHFGJCLDPBG = 0.6f;
        this.FFKCOBDDLAM = 180.0f;
        return;
    }
}