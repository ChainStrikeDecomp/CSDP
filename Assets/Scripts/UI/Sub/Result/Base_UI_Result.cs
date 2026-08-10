using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Tutorial;
using UnityEngine;
using static GameDefine;
using static Goto.ToMove;

public class Base_UI_Result : BaseSubUI
{
    protected UILabel KCEEOHCFJBA; // 0x30
    protected UISprite GEEGEJJPFEB; // 0x38
    protected UISprite KHMNBGHIMDF; // 0x40
    protected UILabel KDAOKAALEGF; // 0x48
    protected UISprite COIHBMHDJDM; // 0x50
    protected GameObject BFLHGBCGCLO; // 0x58
    protected ICheckEventShop GKGLANCIDLL; // 0x60
    protected UI_Result_Sub_RepeatBattle HBIILPJGMLF; // 0x68
    private WaitForSeconds NMCHHCHCDLJ; // 0x70
    private Coroutine LKNPJICBPJF; // 0x78
    private bool _ILDEJFGEGOP_k__BackingField; // 0x80

    public bool CanUseBackFunction { get => _ILDEJFGEGOP_k__BackingField; }

    public override void CustomBackFunction()
    {
        return;
    }


    public override void OnRefreshMidNight()
    {
        bool bVar1;
        int JCCKOJJLIHL;
        Transform pTVar2;
        UISprite x;
        TableManager pTVar3;
        string LHMIFGOPIPP;
        CommonRscStr GStack_60;
        DateTime DStack_38;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root/Goods_Info2/Icon");
        x = pTVar2.GetComponent<UISprite>();
        this.COIHBMHDJDM = x;
        bVar1 = x != null;
        if (bVar1)
        {
            pTVar3 = TableManager.Instance;
            DStack_38 = ServerTimeInfo.GetServerCurrentTime(true);
            var uStack_3c = DStack_38.Month;
            LHMIFGOPIPP = string.Format("small_event_item_{0:D2}", uStack_3c);
            JCCKOJJLIHL = pTVar3.GetCommonRscUID(LHMIFGOPIPP);
            pTVar3 = TableManager.Instance;
            GStack_60 = pTVar3.GetCommonRscInfo(JCCKOJJLIHL);
            this.COIHBMHDJDM.spriteName = GStack_60.mRsc1_Sprite;
        }
        return;
    }


    public virtual new void OnDestroy()
    {
        this.StopAllCoroutines();
        return;
    }


    public Base_UI_Result() : base()
    {
        WaitForSeconds this_00;

        this_00 = new(1.0f);
        this.NMCHHCHCDLJ = this_00;
        return;
    }

    public void ClickCharacter()
    {
        this.GotoCharacter(0, 0);
        return;
    }

    public void ClickDungeon()
    {
        Goto.ToMove.ActionPack HOEKIKJFBFP;
        UserInfo this_00;
        GameInfo this_01;
        Goto.ToMove.ActionPack uStack_368;
        StageStr GStack_358;
        FriendRepresentativeObj GStack_260;
        FriendRepresentativeObj auStack_148;

        this.DisableButtons();
        this_00 = UserInfo.Instance;
        auStack_148 = new();
        GStack_260 = auStack_148;
        this_00.mFriendRepObj = GStack_260;
        this_01 = GameInfo.Instance;
        GStack_358 = this_01.CurrentStage;
        uStack_368 = new();
        Inlined.FUN_01c238e4(ref uStack_368, Goto.Type.StageNotReady, GStack_358.mID, 0);
        HOEKIKJFBFP = uStack_368;
        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE);
        return;
    }

    public void ClickLobby()
    {
        ActionPack HOEKIKJFBFP;
        UserInfo this_00;
        ActionPack uStack_270;
        FriendRepresentativeObj GStack_260;
        FriendRepresentativeObj auStack_148;

        this.DisableButtons();
        this_00 = UserInfo.Instance;
        auStack_148 = new();
        GStack_260 = auStack_148;
        this_00.mFriendRepObj = GStack_260;
        uStack_270 = new();
        Inlined.FUN_01c238e4(ref uStack_270, Goto.Type.Lobby, 0, 0);
        HOEKIKJFBFP = uStack_270;
        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE);
        return;
    }

    public void ClickNext()
    {
        ActionPack HOEKIKJFBFP;
        UserInfo this_00;
        GameInfo this_01;
        ActionPack uStack_368;
        StageStr GStack_358;
        FriendRepresentativeObj GStack_260;
        FriendRepresentativeObj auStack_148;

        this.DisableButtons();
        this_00 = UserInfo.Instance;
        auStack_148 = new();
        GStack_260 = auStack_148;
        this_00.mFriendRepObj = GStack_260;
        this_01 = GameInfo.Instance;
        GStack_358 = this_01.CurrentStage;
        uStack_368 = new();
        Inlined.FUN_01c238e4(ref uStack_368, Goto.Type.StageReady, GStack_358.mNext_stage, 0);
        HOEKIKJFBFP = uStack_368;
        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE);
        return;
    }

    public void ClickPrev()
    {
        ActionPack HOEKIKJFBFP;
        UserInfo this_00;
        GameInfo this_01;
        ActionPack uStack_368;
        StageStr GStack_358;
        FriendRepresentativeObj GStack_260;
        FriendRepresentativeObj auStack_148;

        this.DisableButtons();
        this_00 = UserInfo.Instance;
        auStack_148 = new();
        GStack_260 = auStack_148;
        this_00.mFriendRepObj = GStack_260;
        this_01 = GameInfo.Instance;
        GStack_358 = this_01.CurrentStage;
        uStack_368 = new();
        Inlined.FUN_01c238e4(ref uStack_368, Goto.Type.StageReady, GStack_358.mPrev_stage, 0);
        HOEKIKJFBFP = uStack_368;
        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE);
        return;
    }

    public void ClickReGame()
    {
        throw new NotImplementedException();
    }

    public void ClickRetry()
    {
        ActionPack HOEKIKJFBFP;
        bool bVar1;
        UserInfo this_00;
        GameInfo pGVar2;
        UI_Result_Sub_RepeatBattle x;
        ChapterStr GStack_2f8;
        FriendRepresentativeObj GStack_270;
        FriendRepresentativeObj GStack_158;

        this.DisableButtons();
        this_00 = UserInfo.Instance;
        GStack_158 = new();
        GStack_270 = GStack_158;
        this_00.mFriendRepObj = GStack_270;
        pGVar2 = GameInfo.Instance;
        GStack_2f8 = pGVar2.CurrentChapter;
        if ((GStack_2f8.mType) == ChapterType.Cronous)
        {
            pGVar2 = GameInfo.Instance;
            bVar1 = pGVar2.IsPlayingCronusSeriesBattle();
            if (!(bVar1))
            {
                x = this.HBIILPJGMLF;
                bVar1 = x != null;
                if (bVar1)
                {
                    bVar1 = this.HBIILPJGMLF.IsCheckedRepeatBattle();
                    if (bVar1)
                    {
                        pGVar2 = GameInfo.Instance;
                        bVar1 = pGVar2.IsPlayingCronusSeriesBattle();
                        if (!(bVar1))
                        {
                            pGVar2 = GameInfo.Instance;
                            pGVar2.StartCronusSeriesBattle();
                        }
                    }
                    else
                    {
                        bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(0);
                        if (bVar1)
                        {
                            pGVar2 = GameInfo.Instance;
                            pGVar2.TurnOffCronusSeriesBattle();
                        }
                    }
                }
            }
        }
        pGVar2 = GameInfo.Instance;
        var GStack_158_1 = pGVar2.CurrentStage;
        ActionPack GStack_2f8_1 = new();
        Inlined.FUN_01c238e4(ref GStack_2f8_1, Goto.Type.StageReady, GStack_158_1.mID, 0);
        HOEKIKJFBFP = GStack_2f8_1;
        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE);
        return;
    }

    public void DisableButtons()
    {
        bool bVar1;
        UPTutorialManager this_00;
        BoxCollider[] pUVar2;
        int uVar5;
        int iVar4;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (bVar1)
        {
            pUVar2 = this.LOOBBJGDEEF.GetComponentsInChildren<BoxCollider>();
            if (((pUVar2) != (null)) && pUVar2.Length > 0)
            {
                uVar5 = 0;
                do
                {
                    pUVar2[uVar5].enabled = false;
                    iVar4 = pUVar2.Length;
                    uVar5 = (uVar5) + (1);
                } while ((uVar5) < (iVar4));
            }
        }
        return;
    }

    public void GotoCharacter(int GJFGDJHLAGM, int PLLDLJHECJA)
    {
        ActionPack HOEKIKJFBFP;
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UserInfo this_01;
        FriendRepresentativeObj GStack_280;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("lobby_character");
        if (!(bVar1))
        {
            this.DisableButtons();
            this_01 = UserInfo.Instance;
            FriendRepresentativeObj uStack_168 = new();
            if ((this_01) != (null))
            {
                GStack_280 = uStack_168;
                this_01.mFriendRepObj = GStack_280;
                pTVar2 = TableManager.Instance;
                if ((pTVar2) != (null))
                {
                    bVar1 = pTVar2.IsBlockedFunctionControl("135_7_3");
                    if (bVar1)
                    {
                        GJFGDJHLAGM = 0;
                        PLLDLJHECJA = 0;
                    }
                    ActionPack uStack_168_1 = new();
                    Inlined.FUN_01c238e4(ref uStack_168_1, Goto.Type.Char, GJFGDJHLAGM, PLLDLJHECJA);
                    HOEKIKJFBFP = uStack_168_1;
                    UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE);
                    return;
                }
            }
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        if ((pTVar2) != (null))
        {
            NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
            if ((this_00) != (null))
            {
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                return;
            }
        }
    }
}