using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Tutorial;
using UnityEngine;
using static EventDelegate;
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

    public bool CanUseBackFunction { get => _ILDEJFGEGOP_k__BackingField; set => _ILDEJFGEGOP_k__BackingField = value; }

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
        bool bVar2;
        System.DayOfWeek NDHDPAFBIAI;
        int iVar3;
        GameInfo pGVar4;
        TableManager pTVar5;
        BattleRule this_00;
        UserInfo pUVar6;
        string pSVar7;
        CommonMessageBox pCVar8;
        string pSVar9;
        string ppSVar12;
        List<InnerDungeonLimitTalbeStr> pLVar15;
        DungeonLimitTalbeStr GVar17;
        Action<UI_MessageBox.Action> pAVar14;

        this.DisableButtons();
        bVar2 = UIUtilityClass.IsEnoughTicket();
        if (!(bVar2))
        {
            UIUtilityClass.ShowNotEnoughTicket(this.SetCurTicket);
            return;
        }
        bVar2 = this.IsEnoughLimit();
        if (bVar2)
        {
            bVar2 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, 1);
            if (bVar2)
            {
                bVar2 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, 1);
                if (bVar2)
                {
                    bVar2 = UIUtilityClass.IsEnoughSlot(1);
                    if (bVar2)
                    {
                        pGVar4 = GameInfo.Instance;
                        var auStack_230 = pGVar4.CurrentChapter;
                        if ((auStack_230.mType) != ChapterType.Event)
                        {
                            this_00 = BattleRule.Instance;
                            this_00.NotifyEnd_BattleResult();
                            Flag.EnumBattleResult = EBATTLE_RESULT_TYPE.NONE;
                            pUVar6 = UserInfo.Instance;
                            pUVar6.mFriendRepObj = new();
                            pGVar4 = GameInfo.Instance;
                            bVar2 = pGVar4.IsPlayingRepeatBattle();
                            if (bVar2)
                            {
                                this.SendEquipDismantle(() =>
                                {
                                    this.SendEquipSell(() =>
                                    {
                                        this.SendFriendList(this.SendStartDungeon);
                                        return;
                                    });
                                    return;
                                });
                                return;
                            }
                            this.SendStartDungeon();
                            return;
                        }
                        var DStack_68 = ServerTimeInfo.GetServerCurrentTime(true);
                        pTVar5 = TableManager.Instance;
                        pGVar4 = GameInfo.Instance;
                        auStack_230 = pGVar4.CurrentChapter;
                        NDHDPAFBIAI = Inlined.FUN_013a5800(DStack_68);
                        var auStack_e0 = pTVar5.GetSeasonalScheduleByStartDay(auStack_230.mSeasonal_schedule, NDHDPAFBIAI);
                        if ((auStack_e0.mId) != (0))
                        {
                            pTVar5 = TableManager.Instance;
                            var auStack_110 = auStack_e0;
                            bVar2 = pTVar5.IsSeasonOpened_LocalTime(auStack_110);
                            if (bVar2)
                            {
                                this_00 = BattleRule.Instance;
                                this_00.NotifyEnd_BattleResult();
                                Flag.EnumBattleResult = EBATTLE_RESULT_TYPE.NONE;
                                pUVar6 = UserInfo.Instance;
                                pUVar6.mFriendRepObj = new();
                                pGVar4 = GameInfo.Instance;
                                bVar2 = pGVar4.IsPlayingRepeatBattle();
                                if (bVar2)
                                {
                                    this.SendEquipDismantle(() =>
                                    {
                                        this.SendEquipSell(() =>
                                        {
                                            this.SendFriendList(this.SendStartDungeon);
                                            return;
                                        });
                                        return;
                                    });
                                    return;
                                }
                                this.SendStartDungeon();
                                return;
                            }
                        }
                        pCVar8 = CommonMessageBox.Instance;
                        pTVar5 = TableManager.Instance;
                        pSVar9 = pTVar5.GetDescription("cronous_tower_txt_20");
                        pSVar7 = string.Empty;
                        pAVar14 = (UI_MessageBox.Action JPJMAICOPIE) =>
                        {
                            bool bVar1;
                            GameInfo pGVar2;

                            pGVar2 = GameInfo.Instance;
                            bVar1 = pGVar2.IsPlayingRepeatBattle();
                            if (!(bVar1))
                            {
                                return;
                            }
                            pGVar2 = GameInfo.Instance;
                            pGVar2.ShowRepeatBattleReward();
                            pGVar2 = GameInfo.Instance;
                            pGVar2.InitRepeatBattle();
                            return;
                        };
                        pCVar8.ShowOk(pSVar9, pSVar7, pSVar7, pAVar14);
                        return;
                    }
                    pTVar5 = TableManager.Instance;
                    pSVar7 = pTVar5.GetDescription("common_msg0013");
                    pCVar8 = CommonMessageBox.Instance;
                    pSVar9 = String.Empty;
                    pAVar14 = (UI_MessageBox.Action HAIGDEJKPGC) =>
                    {
                        if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                        {
                            this.GotoCharacter(0, 0);
                            return;
                        }
                        return;
                    };
                }
                else
                {
                    pTVar5 = TableManager.Instance;
                    pSVar7 = pTVar5.GetDescription("common_msg0049");
                    pCVar8 = CommonMessageBox.Instance;
                    pSVar9 = String.Empty;
                    pAVar14 = (UI_MessageBox.Action HAIGDEJKPGC) =>
                    {
                        if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                        {
                            this.GotoCharacter(2, 1);
                            return;
                        }
                        return;
                    };
                }
            }
            else
            {
                pTVar5 = TableManager.Instance;
                pSVar7 = pTVar5.GetDescription("common_msg0014");
                pCVar8 = CommonMessageBox.Instance;
                pSVar9 = String.Empty;
                pAVar14 = (UI_MessageBox.Action HAIGDEJKPGC) =>
                {
                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                    {
                        this.GotoCharacter(2, 0);
                        return;
                    }
                    return;
                };
            }
            pCVar8.ShowYesNo(pSVar7, pSVar9, pSVar9, pAVar14);
            return;
        }
        pGVar4 = GameInfo.Instance;
        var auStack_230_00 = pGVar4.CurrentChapter;
        if ((auStack_230_00.mType) == ChapterType.Equipment)
        {
            pGVar4 = GameInfo.Instance;
            var auStack_230_01 = pGVar4.CurrentStage;
            if ((auStack_230_01.mTicket_type) == EGAME_GOODS_TYPE.PVE_TICKET)
            {
                pGVar4 = GameInfo.Instance;
                auStack_230_00 = pGVar4.CurrentChapter;
                if ((auStack_230_00.mType) == ChapterType.Awaken_Material || (auStack_230_00.mType) == ChapterType.Evolution_Material || (auStack_230_00.mType) == ChapterType.Legend_Material)
                {
                    pTVar5 = TableManager.Instance;
                    pGVar4 = GameInfo.Instance;
                    auStack_230_00 = pGVar4.CurrentChapter;
                    GVar17 = pTVar5.GetDungeonLimitTable(auStack_230_00.mDungeonLimitId);
                    var dungeonLimitTable = GVar17;
                    pUVar6 = UserInfo.Instance;
                    var auStack_e0 = pUVar6.GetDungeonEnterLimitObj(dungeonLimitTable.id);
                    if ((auStack_e0.mId) == (0))
                    {
                        return;
                    }
                    if ((auStack_e0.mId) == (10000))
                    {
                        return;
                    }
                    if ((0) < (auStack_e0.mLimitCount))
                    {
                        return;
                    }
                    iVar3 = dungeonLimitTable.list.Count;
                    if ((auStack_e0.mPurchaseCount) < (iVar3))
                    {
                        var listIndex = auStack_e0.mPurchaseCount;
                        pGVar4 = GameInfo.Instance;
                        auStack_230_00 = pGVar4.CurrentChapter;
                        if ((auStack_230_00.mType) == ChapterType.Awaken_Material)
                        {
                            pTVar5 = TableManager.Instance;
                            ppSVar12 = "dungeon_popup_txt_04";
                        }
                        else
                        {
                            pTVar5 = TableManager.Instance;
                            ppSVar12 = "dungeon_popup_txt_05";
                        }
                        pSVar9 = pTVar5.GetDescription(ppSVar12);
                        pCVar8 = CommonMessageBox.Instance;
                        pLVar15 = dungeonLimitTable.list;
                        var auStack_230_02 = pLVar15[listIndex];
                        var iStack_a4 = auStack_230_02.enterLimit;
                        pLVar15 = dungeonLimitTable.list;
                        var auStack_e0_01 = pLVar15[listIndex];
                        var iStack_a8 = auStack_e0_01.price;
                        pLVar15 = dungeonLimitTable.list;
                        iVar3 = pLVar15.Count;
                        var iStack_ac = (iVar3) - (auStack_e0_01.purchaseLimit);
                        pSVar7 = UtilityClass.StrFormat_2(pSVar9, iStack_a4, iStack_a8, iStack_ac);
                        pSVar9 = string.Empty;
                        pCVar8.ShowYesNo(pSVar7, pSVar9, pSVar9, (UI_MessageBox.Action JPJMAICOPIE) =>
                        {
                            bool bVar2;
                            NetworkManager this_00;
                            GameInfo this_01;
                            HttpData_SetDungeonEnterLimitReset this_02;
                            List<InnerDungeonLimitTalbeStr> pLVar3;
                            InnerDungeonLimitTalbeStr GStack_58;

                            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                            {
                                pLVar3 = dungeonLimitTable.list;
                                var auStack_150 = pLVar3[listIndex];
                                var bVar1 = auStack_150.goodsType;
                                pLVar3 = dungeonLimitTable.list;
                                GStack_58 = pLVar3[listIndex];
                                bVar2 = UIUtilityClass.IsEnoughGoods(bVar1, GStack_58.price);
                                if (bVar2)
                                {
                                    this_00 = NetworkManager.Instance;
                                    this_01 = GameInfo.Instance;
                                    var auStack_150_00 = this_01.CurrentStage;
                                    this_02 = new(auStack_150_00.mID);
                                    this_00.SendPacket<HttpData_SetDungeonEnterLimitReset>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
                                    {
                                        UserInfo this_00;
                                        this_00 = UserInfo.Instance;
                                        this_00.AddDungeonEnterLimit(KPKFOPLHEJN);
                                        return;
                                    }, true);
                                }
                                else
                                {
                                    pLVar3 = dungeonLimitTable.list;
                                    auStack_150 = pLVar3[listIndex];
                                    UIUtilityClass.ShowNotEnoughGoodsPopup(auStack_150.goodsType, null, null);
                                }
                            }
                            return;
                        });
                        return;
                    }
                    pCVar8 = CommonMessageBox.Instance;
                }
                pTVar5 = TableManager.Instance;
                ppSVar12 = "dungeon_popup_txt_03";
            }
            else
            {
                pCVar8 = CommonMessageBox.Instance;
                pTVar5 = TableManager.Instance;
                ppSVar12 = "advanced_dunegeon_04";
            }
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            auStack_230_00 = pGVar4.CurrentChapter;
            if ((auStack_230_00.mType) == ChapterType.Awaken_Material || (auStack_230_00.mType) == ChapterType.Evolution_Material || (auStack_230_00.mType) == ChapterType.Legend_Material)
            {
                pTVar5 = TableManager.Instance;
                pGVar4 = GameInfo.Instance;
                auStack_230_00 = pGVar4.CurrentChapter;
                GVar17 = pTVar5.GetDungeonLimitTable(auStack_230_00.mDungeonLimitId);
                var dungeonLimitTable = GVar17;
                pUVar6 = UserInfo.Instance;
                var auStack_e0 = pUVar6.GetDungeonEnterLimitObj(dungeonLimitTable.id);
                if ((auStack_e0.mId) == (0))
                {
                    return;
                }
                if ((auStack_e0.mId) == (10000))
                {
                    return;
                }
                if ((0) < (auStack_e0.mLimitCount))
                {
                    return;
                }
                iVar3 = dungeonLimitTable.list.Count;
                if ((auStack_e0.mPurchaseCount) < (iVar3))
                {
                    var listIndex = auStack_e0.mPurchaseCount;
                    pGVar4 = GameInfo.Instance;
                    auStack_230_00 = pGVar4.CurrentChapter;
                    if ((auStack_230_00.mType) == ChapterType.Awaken_Material)
                    {
                        pTVar5 = TableManager.Instance;
                        ppSVar12 = "dungeon_popup_txt_04";
                    }
                    else
                    {
                        pTVar5 = TableManager.Instance;
                        ppSVar12 = "dungeon_popup_txt_05";
                    }
                    pSVar9 = pTVar5.GetDescription(ppSVar12);
                    pCVar8 = CommonMessageBox.Instance;
                    pLVar15 = dungeonLimitTable.list;
                    var auStack_230_01 = pLVar15[listIndex];
                    var iStack_a4 = auStack_230_01.enterLimit;
                    pLVar15 = dungeonLimitTable.list;
                    var auStack_e0_01 = pLVar15[listIndex];
                    var iStack_a8 = auStack_e0_01.price;
                    pLVar15 = dungeonLimitTable.list;
                    iVar3 = pLVar15.Count;
                    var iStack_ac = (iVar3) - (auStack_e0_01.purchaseLimit);
                    pSVar7 = UtilityClass.StrFormat_2(pSVar9, iStack_a4, iStack_a8, iStack_ac);
                    pSVar9 = string.Empty;
                    pCVar8.ShowYesNo(pSVar7, pSVar9, pSVar9, (UI_MessageBox.Action JPJMAICOPIE) =>
                    {
                        bool bVar2;
                        NetworkManager this_00;
                        GameInfo this_01;
                        HttpData_SetDungeonEnterLimitReset this_02;
                        List<InnerDungeonLimitTalbeStr> pLVar3;
                        InnerDungeonLimitTalbeStr auStack_150;
                        InnerDungeonLimitTalbeStr GStack_58;

                        if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                        {
                            pLVar3 = dungeonLimitTable.list;
                            auStack_150 = pLVar3[listIndex];
                            var uVar1 = auStack_150.goodsType;
                            pLVar3 = dungeonLimitTable.list;
                            GStack_58 = pLVar3[listIndex];
                            bVar2 = UIUtilityClass.IsEnoughGoods(uVar1, GStack_58.price);
                            if (bVar2)
                            {
                                this_00 = NetworkManager.Instance;
                                this_01 = GameInfo.Instance;
                                var auStack_150_00 = this_01.CurrentStage;
                                this_02 = new(auStack_150_00.mID);
                                this_00.SendPacket<HttpData_SetDungeonEnterLimitReset>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
                                {
                                    UserInfo this_00;
                                    this_00 = UserInfo.Instance;
                                    this_00.AddDungeonEnterLimit(KPKFOPLHEJN);
                                    return;
                                }, true);
                            }
                            else
                            {
                                pLVar3 = dungeonLimitTable.list;
                                auStack_150 = pLVar3[listIndex];
                                UIUtilityClass.ShowNotEnoughGoodsPopup(auStack_150.goodsType, null, null);
                            }
                        }
                        return;
                    });
                    return;
                }
                pCVar8 = CommonMessageBox.Instance;
            }
            pTVar5 = TableManager.Instance;
            ppSVar12 = "dungeon_popup_txt_03";
        }
        pSVar9 = pTVar5.GetDescription(ppSVar12);
        pAVar14 = null;
        pSVar7 = string.Empty;
        pCVar8 = CommonMessageBox.Instance;
        pCVar8.ShowOk(pSVar9, pSVar7, pSVar7, pAVar14);
        return;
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

    public void SetBackImageAndSoundByResult(EBATTLE_RESULT_TYPE FELNKOJNMAC)
    {
        GameInfo this_00;
        string IKDDFLFAMGN;
        string ppSVar1;
        UISprite AFGHGGHIJIN;
        StageStr GStack_128;

        if ((FELNKOJNMAC) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            AFGHGGHIJIN = this.KHMNBGHIMDF;
            ppSVar1 = "UI/Atlas/atlas_result_back-01_A#ui_result_back_win";
        }
        else
        {
            if (FELNKOJNMAC == EBATTLE_RESULT_TYPE.NONE || FELNKOJNMAC == EBATTLE_RESULT_TYPE.SUCCESS)
            {
                SoundHelper.StopAll();
                this_00 = GameInfo.Instance;
                if ((this_00) != (null))
                {
                    GStack_128 = this_00.CurrentStage;
                    IKDDFLFAMGN = "bg_battle_win";
                    if (((GStack_128.mBattle_mode) != ESTAGE_BATTLE_TYPE.WAVE) && ((FELNKOJNMAC) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS)))
                    {
                        IKDDFLFAMGN = "bg_battle_lose";
                    }
                    SoundHelper.Play(IKDDFLFAMGN, 0.0f);
                    return;
                }
                return;
            }
            AFGHGGHIJIN = this.KHMNBGHIMDF;
            ppSVar1 = "UI/Atlas/atlas_result_back-02_A#ui_result_back_lose";
        }
        UIUtilityClass.SetSprite(ppSVar1, AFGHGGHIJIN);
        SoundHelper.StopAll();
        this_00 = GameInfo.Instance;
        if ((this_00) != (null))
        {
            GStack_128 = this_00.CurrentStage;
            IKDDFLFAMGN = "bg_battle_win";
            if (((GStack_128.mBattle_mode) != ESTAGE_BATTLE_TYPE.WAVE) && ((FELNKOJNMAC) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS)))
            {
                IKDDFLFAMGN = "bg_battle_lose";
            }
            SoundHelper.Play(IKDDFLFAMGN, 0.0f);
            return;
        }
        return;
    }

    public void SetCurTicket()
    {
        bool bVar1;
        bool bVar2;
        int JCCKOJJLIHL;
        TableManager pTVar3;
        GameInfo pGVar4;
        IEnumerator routine;
        Coroutine pCVar5;
        CheckEventShop this_00;
        Transform pTVar7;
        GameObject pGVar8;
        UserInfo pPVar9;
        string pSVar11;
        UserInfo this_01;
        UIButton pHVar12;
        bool uVar15;
        UILabel pUVar19;
        UISprite pUVar20;
        ICheckEventShop pIVar21;
        GoodsStr local_190;
        StageStr GStack_148;

        pUVar19 = this.KCEEOHCFJBA;
        bVar1 = pUVar19 != null;
        if (bVar1)
        {
            pUVar20 = this.GEEGEJJPFEB;
            bVar1 = pUVar20 != null;
            if (bVar1)
            {
                pTVar3 = TableManager.Instance;
                pGVar4 = GameInfo.Instance;
                GStack_148 = pGVar4.CurrentStage;
                local_190 = pTVar3.GetGoodsTable(GStack_148.mTicket_type);
                pTVar3 = TableManager.Instance;
                var local_1b0 = pTVar3.GetCommonRscInfo(local_190.mReward_ResourceId);
                this.GEEGEJJPFEB.spriteName = local_1b0.mRsc1_Sprite;
                if ((this.LKNPJICBPJF) == (null))
                {
                    routine = this.StartSetTicket();
                    pCVar5 = this.StartCoroutine(routine);
                    this.LKNPJICBPJF = pCVar5;
                }
            }
        }
        pGVar4 = GameInfo.Instance;
        GStack_148 = pGVar4.CurrentStage;
        if ((GStack_148.mEventItem) != (0))
        {
            this_00 = new(GameDefine.Shop_Type.Event);
            this.GKGLANCIDLL = this_00;
            uVar15 = this_00.IsAbleToGetEventCash();
            pIVar21 = this.GKGLANCIDLL;
            bVar2 = pIVar21.IsAbleToUseShop();
            if (uVar15)
            {
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("Root/Goods_Info2");
                pGVar8 = pTVar7.gameObject;
                this.BFLHGBCGCLO = pGVar8;
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("Root/Goods_Info2/Label");
                pUVar19 = pTVar7.GetComponent<UILabel>();
                this.KDAOKAALEGF = pUVar19;
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("Root/Goods_Info2/Icon");
                pUVar20 = pTVar7.GetComponent<UISprite>();
                this.COIHBMHDJDM = pUVar20;
                pTVar3 = TableManager.Instance;
                pPVar9 = UserInfo.Instance;
                pSVar11 = string.Format("small_event_item_{0:D2}", pPVar9.mEventGoodsType);
                JCCKOJJLIHL = pTVar3.GetCommonRscUID(pSVar11);
                pTVar3 = TableManager.Instance;
                var GStack_148_1 = pTVar3.GetCommonRscInfo(JCCKOJJLIHL);
                this.COIHBMHDJDM.spriteName = GStack_148_1.mRsc1_Sprite;
                pUVar19 = this.KDAOKAALEGF;
                this_01 = UserInfo.Instance;
                var local_1b0 = this_01.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.EVENT_CASH);
                pSVar11 = UtilityClass.StrFormat("{0}", local_1b0);
                pUVar19.text = pSVar11;
                pHVar12 = this.BFLHGBCGCLO.AddComponent<UIButton>();
                var GKMEFHBPPKM = pHVar12.onClick;
                EventDelegate.Set(GKMEFHBPPKM, this.ClickEventShop);
                UtilityClass.SetActiveSafe(this.BFLHGBCGCLO, bVar2);
            }
        }
        return;
    }

    public void ClickEventShop()
    {
        ActionPack HOEKIKJFBFP;
        bool bVar1;
        GameInfo this_00;

        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsPlayingRepeatBattle();
        if (!(bVar1))
        {
            ActionPack uStack_30 = new();
            Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Shop_Event, 0, 0);
            HOEKIKJFBFP = uStack_30;
            UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE);
        }
        return;
    }

    public IEnumerator StartSetTicket()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UserInfo pUVar2;
        UserGoodsObj this_00;
        GameInfo this_01;
        string LNENGBAHBKI;
        WaitForSeconds pWVar3;
        UILabel this_02;
        Base_UI_Result pBVar4;
        StageStr GStack_140;
        int iStack_44;

        while (true)
        {
            iStack_44 = 0;
            bVar1 = false;
            if ((DKPPOLODFOJ) < (2))
            {
                DKPPOLODFOJ = -(1);
                pBVar4 = this;
                pUVar2 = UserInfo.Instance;
                this_00 = pUVar2.Goods;
                this_00.UpdateTickets();
                this_02 = pBVar4.KCEEOHCFJBA;
                pUVar2 = UserInfo.Instance;
                this_01 = GameInfo.Instance;
                GStack_140 = this_01.CurrentStage;
                iStack_44 = pUVar2.GetGoodsCount(GStack_140.mTicket_type);
                LNENGBAHBKI = Inlined.FUN_024e6208(iStack_44, "N0");
                this_02.text = LNENGBAHBKI;
                pWVar3 = pBVar4.NMCHHCHCDLJ;
                bVar1 = true;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar3;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public void SetHotTime()
    {
        bool bVar1;
        bool bVar2;
        Transform pTVar3;
        UIEventTrigger pUVar5;
        GameObject pGVar6;
        UserInfo pUVar7;
        GameInfo pGVar8;
        GameObject this_01;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root/Group_Reward/Base/Group_Event_Hottime/Exp");
        var pOVar4 = pTVar3.GetComponent<UIEventTrigger>();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root/Group_Reward/Base/Group_Event_Hottime/Gold");
        var pOVar4_1 = pTVar3.GetComponent<UIEventTrigger>();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root/Group_Reward/Base/Group_Event_Hottime/Shoes");
        pUVar5 = pTVar3.GetComponent<UIEventTrigger>();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root/Group_Reward/Base/Group_Event_Hottime/Exp_Boost");
        var pOVar4_3 = pTVar3.GetComponent<UIEventTrigger>();
        pTVar3 = pOVar4.transform;
        pTVar3 = pTVar3.Find("Icon_Exp");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = pOVar4_1.transform;
        pTVar3 = pTVar3.Find("Icon_Gold");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = pUVar5.transform;
        pTVar3 = pTVar3.Find("Icon_Shoes");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = pOVar4_3.transform;
        pTVar3 = pTVar3.Find("Icon_Exp");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pGVar6 = pOVar4.gameObject;
        pUVar7 = UserInfo.Instance;
        pGVar8 = GameInfo.Instance;
        var GStack_108 = pGVar8.CurrentChapter;
        var local_128 = pUVar7.GetGmsHotTimeEvent(GStack_108.mType, GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP);
        var local_80 = local_128;
        bVar1 = local_80.Equals(new GmsHotTimeEventObj());
        pGVar6.SetActive(!bVar1);
        pGVar6 = pOVar4_1.gameObject;
        pUVar7 = UserInfo.Instance;
        pGVar8 = GameInfo.Instance;
        var GStack_1d0 = pGVar8.CurrentChapter;
        var local_1f0 = pUVar7.GetGmsHotTimeEvent(GStack_1d0.mType, GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.GOLD);
        local_80 = local_1f0;
        bVar1 = local_80.Equals(new GmsHotTimeEventObj());
        pGVar6.SetActive(!bVar1);
        pGVar6 = pUVar5.gameObject;
        pUVar7 = UserInfo.Instance;
        pGVar8 = GameInfo.Instance;
        var GStack_298 = pGVar8.CurrentChapter;
        var local_2b8 = pUVar7.GetGmsHotTimeEvent(GStack_298.mType, GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.FREE_STAMINA);
        local_80 = local_2b8;
        bVar1 = local_80.Equals(new GmsHotTimeEventObj());
        pGVar6.SetActive(!bVar1);
        pGVar6 = pOVar4_3.gameObject;
        pUVar7 = UserInfo.Instance;
        this_01 = pOVar4.gameObject;
        bVar2 = this_01.activeSelf;
        bVar2 = pUVar7.GetItemBoostActiveState(bVar2, GameDefine.UserBoosterObj.eBOOST_TYPE.EXP);
        pGVar6.SetActive(bVar2);
        var pLVar14 = pOVar4.onPress;
        EventDelegate.Set(pLVar14, () =>
        {
            UIManager this_00;
            UI_Popup_Material_Tooltip this_01;
            Transform pTVar2;
            TableManager this_02;
            string this_03;
            string MJIIKLLPGPJ;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            pTVar2 = pOVar4.transform;
            pTVar2 = pTVar2.Find("Tooltip_Position");
            this_02 = TableManager.Instance;
            this_03 = this_02.GetDescription("event_hottime_06");
            MJIIKLLPGPJ = this.MakeHotTimeDescription(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP);
            this_01.Set_1(pTVar2, this_03, MJIIKLLPGPJ);
        });
        pLVar14 = pOVar4.onRelease;
        EventDelegate.Set(pLVar14, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            return;
        });
        pLVar14 = pOVar4_1.onPress;
        EventDelegate.Set(pLVar14, () =>
        {
            UIManager this_00;
            UI_Popup_Material_Tooltip this_01;
            Transform pTVar2;
            TableManager this_02;
            string this_03;
            string MJIIKLLPGPJ;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            pTVar2 = pOVar4_1.transform;
            pTVar2 = pTVar2.Find("Tooltip_Position");
            this_02 = TableManager.Instance;
            this_03 = this_02.GetDescription("event_hottime_07");
            MJIIKLLPGPJ = this.MakeHotTimeDescription(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP);
            this_01.Set_1(pTVar2, this_03, MJIIKLLPGPJ);
        });
        pLVar14 = pOVar4_1.onRelease;
        EventDelegate.Set(pLVar14, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            return;
        });
        pLVar14 = pUVar5.onPress;
        EventDelegate.Set(pLVar14, () =>
        {
            UIManager this_00;
            UI_Popup_Material_Tooltip this_01;
            Transform pTVar2;
            TableManager this_02;
            string this_03;
            string MJIIKLLPGPJ;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            pTVar2 = pUVar5.transform;
            pTVar2 = pTVar2.Find("Tooltip_Position");
            this_02 = TableManager.Instance;
            this_03 = this_02.GetDescription("event_hottime_08");
            MJIIKLLPGPJ = this.MakeHotTimeDescription(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP);
            this_01.Set_1(pTVar2, this_03, MJIIKLLPGPJ);
        });
        pLVar14 = pUVar5.onRelease;
        EventDelegate.Set(pLVar14, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            return;
        });
        pLVar14 = pOVar4_3.onPress;
        EventDelegate.Set(pLVar14, () =>
        {
            UIManager this_00;
            UI_Popup_Material_Tooltip this_01;
            Transform pTVar2;
            TableManager pTVar3;
            string IBNNNEKJJJF;
            string MJIIKLLPGPJ;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            pTVar2 = pOVar4_3.transform;
            pTVar2 = pTVar2.Find("Tooltip_Position");
            pTVar3 = TableManager.Instance;
            IBNNNEKJJJF = pTVar3.GetDescription("exp_boost_06");
            pTVar3 = TableManager.Instance;
            MJIIKLLPGPJ = pTVar3.GetDescription("exp_boost_04");
            this_01.Set_1(pTVar2, IBNNNEKJJJF, MJIIKLLPGPJ);
            return;
        });
        pLVar14 = pOVar4_3.onRelease;
        EventDelegate.Set(pLVar14, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            return;
        });
        return;
    }

    public void SendEquipDismantle(Action ACNMKHLKKMF)
    {
        GameInfo pGVar1;
        SaveData_RepeatOption GVar2;

        pGVar1 = GameInfo.Instance;
        GVar2 = pGVar1.LoadRepeatOption();
        if (GVar2.mEquipDismantle == false)
        {
            if ((ACNMKHLKKMF) != (null))
            {
                ACNMKHLKKMF.Invoke();
                return;
            }
            return;
        }
        pGVar1 = GameInfo.Instance;
        pGVar1.DismantleRepeatReward_Equip(ACNMKHLKKMF);
        return;
    }

    public string MakeHotTimeDescription(GmsHotTimeEventObj.eEVENT_TYPE KDOLOMBDOCN)
    {
        int iVar2;
        UserInfo this_00;
        List<GmsHotTimeEventObj> this_01;
        StringBuilder this_02;
        TableManager pTVar3;
        string pSVar4;
        ChapterStr[] pGVar5;
        string IBCMBJBAJOD;
        object[] args;
        StringBuilder this_03;
        int index;
        GmsHotTimeEventObj GStack_80;

        this_00 = UserInfo.Instance;
        this_01 = this_00.GetGmsHotTimeEvents(KDOLOMBDOCN);
        if ((this_01) == (null))
        {
            pSVar4 = String.Empty;
        }
        else
        {
            this_02 = new();
            iVar2 = this_01.Count;
            if ((0) < (iVar2))
            {
                index = 0;
                do
                {
                    if ((index) != (0))
                    {
                        this_02.Append("  ");
                    }
                    GStack_80 = this_01[index];
                    if ((GStack_80.mDungeon_chapter_type) == (GameDefine.ChapterType.NormalBattle))
                    {
                        pTVar3 = TableManager.Instance;
                        pSVar4 = pTVar3.GetDescription("chapter_name_0110");
                        this_02.AppendFormat("<{0}>", pSVar4);
                    }
                    else
                    {
                        pTVar3 = TableManager.Instance;
                        GStack_80 = this_01[index];
                        pGVar5 = pTVar3.GetChapters(GStack_80.mDungeon_chapter_type);
                        if ((pGVar5.Length) != (0))
                        {
                            GStack_80 = this_01[index];
                            pSVar4 = pGVar5[0].mChapter_NameStr;
                            if ((GStack_80.mDungeon_chapter_type) != (GameDefine.ChapterType.Evolution_Material))
                            {
                                this_02.AppendFormat("<{0}>", pSVar4);
                                index = (index) + (1);
                                iVar2 = this_01.Count;
                                continue;
                            }
                            pTVar3 = TableManager.Instance;
                            IBCMBJBAJOD = pTVar3.GetDescription("event_hottime_09_1");
                            pSVar4 = UtilityClass.StrFormat("<{0}> {1}", pSVar4, IBCMBJBAJOD);
                            args = Array.Empty<object>();
                            this_02.AppendFormat(pSVar4, args);
                        }
                    }
                    index = (index) + (1);
                    iVar2 = this_01.Count;
                } while ((index) < (iVar2));
            }
            if (KDOLOMBDOCN == (GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP) || KDOLOMBDOCN == (GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.GOLD))
            {
                iVar2 = this_01.FindIndex((LBMMGPPOFME) => LBMMGPPOFME.mDungeon_chapter_type == ChapterType.NormalBattle || LBMMGPPOFME.mDungeon_chapter_type == ChapterType.Cronous);
                if ((iVar2) != (-(1)))
                {
                    this_03 = this_02.AppendLine();
                    pTVar3 = TableManager.Instance;
                    pSVar4 = pTVar3.GetDescription("event_hottime_10");
                    this_03.Append(pSVar4);
                }
            }
            pSVar4 = this_02.ToString();
        }
        return pSVar4;
    }

    public void SendEquipSell(Action ACNMKHLKKMF)
    {
        GameInfo pGVar1;
        SaveData_RepeatOption GVar2;

        pGVar1 = GameInfo.Instance;
        GVar2 = pGVar1.LoadRepeatOption();
        if (!GVar2.mEquipSell)
        {
            if ((ACNMKHLKKMF) != (null))
            {
                ACNMKHLKKMF.Invoke();
                return;
            }
            return;
        }
        pGVar1 = GameInfo.Instance;
        pGVar1.SellRepeatReward_Equip(ACNMKHLKKMF);
        return;
    }

    public bool IsEnoughLimit()
    {
        bool bVar1;
        GameInfo pGVar2;
        TableManager pTVar3;
        UserInfo pUVar4;
        DungeonLimitTalbeStr GVar5;
        DungeonEnterLimitLogObj GStack_140;

        pGVar2 = GameInfo.Instance;
        var auStack_128 = pGVar2.CurrentChapter;
        if ((auStack_128.mType) == ChapterType.Equipment)
        {
            pGVar2 = GameInfo.Instance;
            var auStack_128_00 = pGVar2.CurrentStage;
            if ((auStack_128_00.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
            {
                pTVar3 = TableManager.Instance;
                GVar5 = pTVar3.GetDungeonLimitTable(21000);
                pUVar4 = UserInfo.Instance;
                var auStack_128_01 = pUVar4.GetDungeonEnterLimitObj(GVar5.id);
                GStack_140 = auStack_128_01;
                if ((((GStack_140.mId) == (0)) || ((GStack_140.mId) == (10000))) || ((0) < (GStack_140.mLimitCount)))
                {
                    bVar1 = true;
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            }
        }
        pTVar3 = TableManager.Instance;
        pGVar2 = GameInfo.Instance;
        auStack_128 = pGVar2.CurrentChapter;
        GVar5 = pTVar3.GetDungeonLimitTable(auStack_128.mDungeonLimitId);
        pUVar4 = UserInfo.Instance;
        GStack_140 = pUVar4.GetDungeonEnterLimitObj(GVar5.id);
        if ((((GStack_140.mId) == (0)) || ((GStack_140.mId) == (10000))) || ((0) < (GStack_140.mLimitCount)))
        {
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void SendStartDungeon()
    {
        int iVar1;
        List<int> this_00;
        UserInfo pUVar2;
        List<ArrangedChar> this_01;
        NetworkManager this_02;
        GameInfo this_03;
        HttpData_StartDungeon this_04;
        int index;
        FriendRepresentativeObj GStack_388;
        StageStr GStack_158;

        this_00 = new();
        pUVar2 = UserInfo.Instance;
        this_01 = pUVar2.LoadArrangedChars(false);
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            var auStack_270 = this_01[index];
            if ((auStack_270.mIsFriend) == (false))
            {
                auStack_270 = this_01[index];
                if ((auStack_270.mIsNexus) == (false))
                {
                    auStack_270 = this_01[index];
                    this_00.Add(auStack_270.mCharObj.mUID);
                }
            }
            index = (index) + (1);
        }
        this_02 = NetworkManager.Instance;
        this_03 = GameInfo.Instance;
        GStack_158 = this_03.CurrentStage;
        pUVar2 = UserInfo.Instance;
        var auStack_270_00 = pUVar2.mFriendRepObj;
        pUVar2 = UserInfo.Instance;
        GStack_388 = pUVar2.mFriendRepObj;
        this_04 = new(GStack_158.mID, auStack_270_00.mUser_id, GStack_388.mCharObj.mUID, this_00);
        this_02.SendPacket<HttpData_StartDungeon>(this_04, (Dictionary<string, object> IHDIMAPMCNH) =>
        {
            bool bVar3;
            GameInfo pGVar4;
            Dictionary<string, object> HHHAAPFAKPI;
            UIManager this_00;
            UPSceneManager this_01;
            UI_Result_Sub_RepeatBattle pUVar5;
            ChapterStr GStack_b8;

            bVar3 = IHDIMAPMCNH.ContainsKey("dungeon_stage_info");
            if (bVar3)
            {
                pGVar4 = GameInfo.Instance;
                HHHAAPFAKPI = IHDIMAPMCNH["dungeon_stage_info"] as Dictionary<string, object>;
                pGVar4.UpdateClearedStage(HHHAAPFAKPI);
            }
            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this_01 = UPSceneManager.Instance;
            if ((this_01) != (null))
            {
                this_01.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                pGVar4 = GameInfo.Instance;
                GStack_b8 = pGVar4.CurrentChapter;
                if ((GStack_b8.mType) == ChapterType.Cronous)
                {
                    pGVar4 = GameInfo.Instance;
                    bVar3 = pGVar4.IsPlayingCronusSeriesBattle();
                    if (!(bVar3))
                    {
                        pUVar5 = this.HBIILPJGMLF;
                        bVar3 = pUVar5 != null;
                        if (bVar3)
                        {
                            bVar3 = this.HBIILPJGMLF.IsCheckedRepeatBattle();
                            if (bVar3)
                            {
                                pGVar4 = GameInfo.Instance;
                                pGVar4.StartCronusSeriesBattle();
                            }
                            else
                            {
                                bVar3 = UIUtilityClass.IsValidCronousSeriesBattle(0);
                                if (bVar3)
                                {
                                    pGVar4 = GameInfo.Instance;
                                    pGVar4.TurnOffCronusSeriesBattle();
                                }
                            }
                        }
                    }
                }
                else
                {
                    pGVar4 = GameInfo.Instance;
                    GStack_b8 = pGVar4.CurrentChapter;
                    if ((0) < (GStack_b8.mBattle_repeat))
                    {
                        pGVar4 = GameInfo.Instance;
                        bVar3 = pGVar4.IsPlayingRepeatBattle();
                        if (!(bVar3))
                        {
                            pUVar5 = this.HBIILPJGMLF;
                            bVar3 = pUVar5 != null;
                            if (bVar3)
                            {
                                bVar3 = this.HBIILPJGMLF.IsCheckedRepeatBattle();
                                if (bVar3)
                                {
                                    pGVar4 = GameInfo.Instance;
                                    pGVar4.StartRepeatBattle();
                                    pGVar4 = GameInfo.Instance;
                                    pGVar4.DiscountRepeatBattle();
                                }
                                else
                                {
                                    bVar3 = UIUtilityClass.IsValidRepeatStage();
                                    if (bVar3)
                                    {
                                        pGVar4 = GameInfo.Instance;
                                        pGVar4.TurnOffRepeatBattle();
                                    }
                                }
                            }
                        }
                    }
                }
                return;
            }
        }, true);
        return;
    }

    public void SendFriendList(Action ACNMKHLKKMF)
    {
        GameInfo this_01;
        NetworkManager this_02;
        HttpData_FriendRepresentativeList BMNGCPCMGPJ;
        SaveData_RepeatOption GVar1;
        
        var onFinish = ACNMKHLKKMF;
        this_01 = GameInfo.Instance;
        GVar1 = this_01.LoadRepeatOption();
        if (GVar1.mUseFriend == false)
        {
            if (onFinish != (null))
            {
                onFinish.Invoke();
                return;
            }
            return;
        }
        this_02 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_02.SendPacket<HttpData_FriendRepresentativeList>(BMNGCPCMGPJ, (Dictionary<string, object> GDCDAPAAKAG) =>
        {
            bool bVar4;
            int iVar5;
            GameDefine.ESORT_ORDER HJPNBNKHEJO;
            List<FriendRepresentativeObj> this_00;
            List<object> this_01;
            Dictionary<string, object> GNBGAECDLEP;
            UserInfo pUVar6;
            List<ArrangedChar> this_03;
            int iVar8;

            this_00 = new();
            bVar4 = GDCDAPAAKAG.ContainsKey("friend_representative_list");
            if (bVar4)
            {
                this_01 = GDCDAPAAKAG["friend_representative_list"] as List<object>;
                iVar8 = 0;
                while (true)
                {
                    iVar5 = this_01.Count;
                    if ((iVar5) <= (iVar8))
                    {
                        break;
                    }
                    GNBGAECDLEP = this_01[iVar8] as Dictionary<string, object>;
                    var auStack_3b0 = ServerObjectParser.ParseFriendRepresentativeList(GNBGAECDLEP);
                    var auStack_178_00 = auStack_3b0;
                    this_00.Add(auStack_178_00);
                    iVar8 = (iVar8) + (1);
                }
            }
            pUVar6 = UserInfo.Instance;
            HJPNBNKHEJO = pUVar6.LoadSortOrder(ECHARACTER_MATERIAL_TYPE.NONE);
            var this_02 = UIUtilityClass.GetSortedFriendRepObjs(this_00, HJPNBNKHEJO, ESORT_DIRECTION.DECREASE);
            var auStack_178 = this.GetValidStageFriendChar(this_02);
            var lVar2 = auStack_178.mUser_id;
            if ((lVar2) != (0))
            {
                pUVar6 = UserInfo.Instance;
                bVar4 = pUVar6.IsInFriendAtSaveSlot();
                if (bVar4)
                {
                    pUVar6 = UserInfo.Instance;
                    var auStack_4c8 = auStack_178;
                    pUVar6.mFriendRepObj = auStack_4c8;
                    pUVar6 = UserInfo.Instance;
                    this_03 = pUVar6.LoadArrangedChars(false);
                    iVar8 = 0;
                    while (true)
                    {
                        iVar5 = this_03.Count;
                        if ((iVar5) <= (iVar8))
                        {
                            break;
                        }
                        var auStack_178_00 = this_03[iVar8];
                        if ((auStack_178_00.mIsFriend) != (false))
                        {
                            var auStack_3b0 = this_03[iVar8];
                            auStack_178_00 = auStack_3b0;
                            this_03[iVar8] = auStack_178_00;
                            break;
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    pUVar6 = UserInfo.Instance;
                    pUVar6.SaveArrangedChar(this_03);
                }
            }
            if ((onFinish) != (null))
            {
                onFinish.Invoke();
            }
            return;
        }, true);
        return;
    }

    public FriendRepresentativeObj GetValidStageFriendChar(List<FriendRepresentativeObj> DBMKPGFABDJ)
    {
        bool bVar1;
        int iVar2;
        ECHAR_ATTACK_RANGE_TYPE GVar3;
        List<int> this_00;
        UserInfo this_01;
        List<ArrangedChar> this_02;
        List<CharacterObj> PLMKCJHJENF;
        GameInfo pGVar4;
        TableManager pTVar5;
        int iVar6;
        int CKNCLBKBLOG;
        CharacterObj GStack_4a8;
        CharacterObj GStack_3e8;
        StageStr GStack_328;
        CharacterTableStr GStack_230;

        this_00 = new();
        this_01 = UserInfo.Instance;
        this_02 = this_01.LoadArrangedChars(false);
        iVar6 = 0;
        while (true)
        {
            iVar2 = this_02.Count;
            if ((iVar2) <= (iVar6))
            {
                break;
            }
            var auStack_178 = this_02[iVar6];
            if ((auStack_178.mIsFriend) == (false))
            {
                auStack_178 = this_02[iVar6];
                if ((auStack_178.mIsNexus) == (false))
                {
                    auStack_178 = this_02[iVar6];
                    this_00.Add(auStack_178.mCharObj.mUID);
                }
            }
            iVar6 = (iVar6) + (1);
        }
        PLMKCJHJENF = UIUtilityClass.GetSelectKeepChar(this_00);
        iVar6 = 0;
        do
        {
            iVar2 = DBMKPGFABDJ.Count;
            if ((iVar2) <= (iVar6))
            {
                return new();
            }
            var auStack_178 = DBMKPGFABDJ[iVar6];
            if ((auStack_178.mState) == EFREIND_STATE.FREE)
            {
                pGVar4 = GameInfo.Instance;
                var auStack_178_00 = pGVar4.CurrentStage;
                if ((auStack_178_00.mCompulsoryAttackRange) != (0))
                {
                    pTVar5 = TableManager.Instance;
                    auStack_178 = DBMKPGFABDJ[iVar6];
                    GStack_230 = pTVar5.GetCharacterTable(auStack_178.mCharObj.mID);
                    CKNCLBKBLOG = GStack_230.mAttackRangeTableID;
                    pTVar5 = TableManager.Instance;
                    GVar3 = pTVar5.GetAttackRangeType(CKNCLBKBLOG);
                    pGVar4 = GameInfo.Instance;
                    GStack_328 = pGVar4.CurrentStage;
                    if ((int)GVar3 != (GStack_328.mCompulsoryAttackRange - 100))
                    {
                        iVar6 = (iVar6) + (1);
                        continue;
                    }
                }
                auStack_178 = DBMKPGFABDJ[iVar6];
                var GStack_328_00 = auStack_178.mCharObj;
                GStack_3e8 = GStack_328_00;
                bVar1 = UIUtilityClass.IsOverlap(GStack_3e8, PLMKCJHJENF);
                if (!(bVar1))
                {
                    auStack_178 = DBMKPGFABDJ[iVar6];
                    GStack_328_00 = auStack_178.mCharObj;
                    GStack_4a8 = GStack_328_00;
                    bVar1 = UIUtilityClass.IsOverlapDirection(GStack_4a8, PLMKCJHJENF);
                    if (!(bVar1))
                    {
                        if ((DBMKPGFABDJ) != (null))
                        {
                            return DBMKPGFABDJ[iVar6];
                        }
                    }
                }
            }
            iVar6 = (iVar6) + (1);
        } while (true);
    }
}