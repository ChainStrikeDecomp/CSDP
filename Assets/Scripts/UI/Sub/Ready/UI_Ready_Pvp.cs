using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;
using static UPResourceManager;

[CanBack]
public class UI_Ready_Pvp : Base_UI_Ready
{
    private GameObject[,] GJGLNHFEMCC;
    private UI_Ready_Arrangement_Slot_MyCharacter[,] MHDLOBAJGLM;
    private UI_Ready_Arrangement_Slot_Enemy[,] JMNKMOMEJIJ;
    private UILabel AMMEJJHOBBK;
    private UILabel EGIGBKBLNJF;
    private GameObject PDLFFHLFJDH;
    private Coroutine CELHOLKNMOJ;
    private int PNEMAOGMCHC;
    private readonly Vector2 CIOAEABELPA;
    private UIButton NMDGLPBHGNO;
    private WaitForSeconds PIKLMHLNAIN;
    private GameObject DDMHDIPLILH;
    private UIToggle JAEIFIPOKPP;
    private UI_Battle_Notification_Repeat FFHHALMAMLF;
    private WaitForSeconds DLOCDCJCBEK;

    public override void Awake()
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        Transform pTVar4;
        GameInfo pGVar5;
        WaveManager this_00;
        UIManager pUVar6;
        UI_Ready_Mouse this_01;
        UILabel pUVar8;
        TableManager pTVar9;
        string pSVar10;
        UIButton pUVar11;
        GameObject pGVar13;
        UIEventTrigger AEGAPEGBCOF;
        UIButton this_02;
        UIEventTrigger this_03;
        Transform pTVar14;
        PvPManager this_04;
        UI_CommonSort_Character this_05;
        UIButton FAMJCIPKINI;
        Transform FFEHFGIOMIL;
        UISprite pUVar15;
        List<EventDelegate> pLVar17;

        base.Awake();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_ReleaseAll/Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/Enemy_Original/Boss");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/MyCharacter_Original/Leader");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pGVar5 = GameInfo.Instance;
        var auStack_1b0 = pGVar5.CurrentStage;
        if ((auStack_1b0.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            this_00 = WaveManager.Instance;
            this_00.Init();
        }
        pUVar6 = UIManager.Instance;
        pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
        pUVar6 = UIManager.Instance;
        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Mouse) as UI_Ready_Mouse;
        this_01.Init(this, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("battleready0046");
        pUVar8.text = pSVar10;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Button_Back");
        pUVar11 = pTVar4.GetComponent<UIButton>();
        pLVar17 = pUVar11.onClick;
        EventDelegate.Set(pLVar17, this.ClickBack);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Dimmed");
        pUVar11 = pTVar4.GetComponent<UIButton>();
        pLVar17 = pUVar11.onClick;
        EventDelegate.Set(pLVar17, this.ClickThis);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_ReleaseAll");
        pUVar11 = pTVar4.GetComponent<UIButton>();
        pGVar13 = pUVar11.gameObject;
        pTVar4 = pGVar13.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("common0020");
        pUVar8.text = pSVar10;
        pLVar17 = pUVar11.onClick;
        EventDelegate.Set(pLVar17, this.DoReleaseAll);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Auto");
        AEGAPEGBCOF = pTVar4.GetComponent<UIEventTrigger>();
        pGVar13 = AEGAPEGBCOF.gameObject;
        pTVar4 = pGVar13.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("lobby_0016");
        pUVar8.text = pSVar10;
        pLVar17 = AEGAPEGBCOF.onClick;
        EventDelegate.Set(pLVar17, this.DoAutoArrange);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Ready_Pvp_Btn_Arrange");
        this_02 = pTVar4.GetComponent<UIButton>();
        pGVar13 = this_02.gameObject;
        pTVar4 = pGVar13.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("battleready0060");
        pUVar8.text = pSVar10;
        pLVar17 = this_02.onClick;
        EventDelegate.Set(pLVar17, this.DoArrange);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Reset");
        bVar2 = pTVar4 != null;
        if (bVar2)
        {
            this_03 = pTVar4.GetComponent<UIEventTrigger>();
            pLVar17 = this_03.onClick;
            EventDelegate.Set(pLVar17, this.DoRearrange);
            pTVar14 = this_03.transform;
            pTVar14 = pTVar14.Find("Label");
            pUVar8 = pTVar14.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("battleready0053");
            pUVar8.text = pSVar10;
            pGVar13 = pTVar4.gameObject;
            pGVar13.SetActive(false);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Tooltip");
        pGVar13 = pTVar4.gameObject;
        pTVar4 = pGVar13.transform;
        pTVar4 = pTVar4.Find("Label_description");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        this.SetTooltip(AEGAPEGBCOF, null, pGVar13, pUVar8);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("StageFrame/Stage");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pGVar5 = GameInfo.Instance;
        GVar3 = pGVar5.GetStageType();
        var txt = string.Empty;
        if (GVar3 == ESTAGE_TYPE.PVP_STAGE)
        {
            this_04 = PvPManager.Instance;
            var auStack_1b0_00 = this_04.mSelectedEnemyBattleList;
            txt = auStack_1b0_00.mGameNickName;
        }
        else
        {
            pGVar5 = GameInfo.Instance;
            auStack_1b0 = pGVar5.CurrentStage;
            txt = auStack_1b0.mStage_NameStr;
        }
        pUVar8.text = txt;
        this.InitStartButton();
        this.InitLeader();
        this.InitCharList("List/Info_UserCharList/Scroll View/Grid");
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Button_tab-myteam/Sprite-toggle/Label");
        pUVar8 = pTVar4.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("battleready0005");
        pUVar8.text = pSVar10;
        pTVar4 = this.transform;
        if ((pTVar4) != (null))
        {
            pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort@Old01");
            pGVar13 = pTVar4.gameObject;
            pGVar13.SetActive(false);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort");
            pGVar13 = pTVar4.gameObject;
            this_05 = pGVar13.AddComponent<UI_CommonSort_Character>();
            this_05.Init(base.SetCharList, ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
            pGVar13 = this_05.gameObject;
            pGVar13.SetActive(true);
            this.InitGoalButton();
            this.InitFirstTurn();
            this.InitRange();
            this.InitArrangedSlots();
            this.InitLeftInfo();
            this.InitEnemies();
            this.InitNexus();
            this.InitRepeatBattle();
            this.InitRageButton();
            pTVar4 = this.LOOBBJGDEEF.Find("UI_Ready_Pvp_Btn_Auto_Battle");
            FAMJCIPKINI = pTVar4.GetComponent<UIButton>();
            this.InitAutoBattle(FAMJCIPKINI);
            pTVar4 = pUVar11.transform;
            pTVar14 = this_02.transform;
            FFEHFGIOMIL = this.DDMHDIPLILH.transform;
            var this_07 = this.ANMNHMMGMOJ.transform;
            this.SetButtonState(pTVar4, pTVar14, FFEHFGIOMIL, this_07);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Good_Info/Label-cost");
            pUVar8 = pTVar4.GetComponent<UILabel>();
            this.KCEEOHCFJBA = pUVar8;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Good_Info/Icon");
            pUVar15 = pTVar4.GetComponent<UISprite>();
            this.GEEGEJJPFEB = pUVar15;
            this.SetCurTicket();
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Black/Sprite");
            pUVar15 = pTVar4.GetComponent<UISprite>();
            this.ELOEDJOJBCH = pUVar15;
            this.DisableBlock();
            this.ClearSeletedChar();
            return;
        }
    }

    public override void CustomBackFunction() => this.ClickBack();

    public void ClickBack()
    {
        bool bVar1;
        GameDefine.EPVP_STATE GVar2;
        GameInfo pGVar3;
        PvPManager pPVar4;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        StageStr GStack_148;

        Action action_back = () =>
        {
            UIManager pUVar2;
            UI_TopInfo this_00;
            eGOODS[] MKIHBKGJBNC;
            int uVar4;

            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Pvp);
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Mouse);
            pUVar2 = UIManager.Instance;
            this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
            MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
            uVar4 = MKIHBKGJBNC.Length;
            MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVP;
            MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.HONOR;
            this_00.ShowOtherType(MKIHBKGJBNC);
            SoundHelper.Play("bg_adventure", 0.0f);
            return;
        };
        pGVar3 = GameInfo.Instance;
        GStack_148 = pGVar3.CurrentStage;
        if ((GStack_148.mStage_type) == ESTAGE_TYPE.PVP_STAGE)
        {
            pPVar4 = PvPManager.Instance;
            bVar1 = pPVar4.IsSeason();
            if (bVar1)
            {
                pPVar4 = PvPManager.Instance;
                GVar2 = pPVar4.mPvpState;
                if ((GVar2) == (EPVP_STATE.NORMAL))
                {
                    pGVar3 = GameInfo.Instance;
                    bVar1 = pGVar3.IsPlayingPvpSeriesBattle();
                    if (bVar1)
                    {
                        return;
                    }
                    this_01 = CommonMessageBox.Instance;
                    this_02 = TableManager.Instance;
                    if ((this_02) != (null))
                    {
                        NIALLLEJJJA = this_02.GetDescription("arena_0103");
                        if ((this_01) != (null))
                        {
                            this_01.ShowYesNo(NIALLLEJJJA, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
                            {
                                PvPManager pPVar1;
                                UserInfo this_00;
                                UserGoodsObj pGVar2;
                                NetworkManager this_01;
                                HttpData_EndBattleRank this_02;
                                BattleListData GStack_2e0;
                                BattleListData GStack_190;

                                if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
                                {
                                    pPVar1 = PvPManager.Instance;
                                    this_00 = UserInfo.Instance;
                                    pGVar2 = this_00.Goods;
                                    pPVar1.mPrevHonorPoint = pGVar2.mHonorPoint;
                                    this_01 = NetworkManager.Instance;
                                    pPVar1 = PvPManager.Instance;
                                    GStack_190 = pPVar1.mSelectedEnemyBattleList;
                                    pPVar1 = PvPManager.Instance;
                                    GStack_2e0 = pPVar1.mSelectedEnemyBattleList;
                                    this_02 = new(GStack_190.mUser_id, GStack_2e0.mUser_id, 0, 0, 0, 0, true, true, true, null);
                                    this_01.SendPacket<HttpData_EndBattleRank>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
                                    {
                                        UserInfo this_00;
                                        List<ArrangedChar> AOKBDPHONBO;
                                        UIManager this_01;
                                        UI_Result_PVP this_02;
                                        UIPanel this_03;
                                        UI_Ready_Arrangement_Slot_MyCharacter[,] NHEKCHJJJHP;
                                        CharacterObj GStack_1c0;
                                        CharacterObj GStack_100;

                                        this_00 = UserInfo.Instance;
                                        NHEKCHJJJHP = this.MHDLOBAJGLM;
                                        GStack_100 = this.mLeader0;
                                        GStack_1c0 = GStack_100;
                                        AOKBDPHONBO = this.GetArrangedInfo(NHEKCHJJJHP, GStack_1c0);
                                        this_00.SaveArrangedChar(AOKBDPHONBO);
                                        this_01 = UIManager.Instance;
                                        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Result_PVP) as UI_Result_PVP;
                                        if ((this_02) != (null))
                                        {
                                            this_02.Init();
                                            this_03 = this_02.GetComponent<UIPanel>();
                                            this_03.depth = 0xc;
                                            this_02.Show(EBATTLE_RESULT_TYPE.FAIL, KPKFOPLHEJN, () =>
                                            {
                                                PvPManager this_00;

                                                action_back.Invoke();
                                                this_00 = PvPManager.Instance;
                                                this_00.ShowPvpUI(false);
                                                return;
                                            });
                                            return;
                                        }
                                    }, false);
                                }
                                return;
                            });
                            return;
                        }
                    }
                }
            }
        }
        if ((action_back) != (null))
        {
            action_back.Invoke();
            return;
        }
    }

    public UI_Ready_Pvp()
    {
        GameObject[,] pGVar1;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar2;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar3;
        WaitForSeconds pWVar4;
        Vector2 VStack_68;

        pGVar1 = new GameObject[5, 7];
        this.GJGLNHFEMCC = pGVar1;
        pUVar2 = new UI_Ready_Arrangement_Slot_MyCharacter[5, 7];
        this.MHDLOBAJGLM = pUVar2;
        pUVar3 = new UI_Ready_Arrangement_Slot_Enemy[5, 7];
        this.JMNKMOMEJIJ = pUVar3;
        VStack_68 = new(2.0f, 0.0f);
        this.CIOAEABELPA.x = VStack_68.x;
        this.CIOAEABELPA.y = VStack_68.y;
        pWVar4 = new(2.0f);
        this.PIKLMHLNAIN = pWVar4;
        pWVar4 = new(3.0f);
        this.DLOCDCJCBEK = pWVar4;
        return;
    }

    public override void ClearSeletedChar()
    {
        base.ClearSeletedChar();
        this.SetNormalState();
        this.TurnOffRange();
        this.CEJDHGKAMBK = false;
        this.HAJCHLCHPKB.SetEffect(false);
        return;
    }

    public override void ClickListSlot(CharacterObj EANLOPNHBIE)
    {
        CharacterObj pGVar1;
        bool bVar2;
        TableManager this_00;
        TableManager this_01;
        CharacterObj GStack_350;
        CharacterTableStr GStack_110;

        if ((EANLOPNHBIE.mChar_type) != (0))
        {
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        var GStack_110_00 = EANLOPNHBIE;
        var uVar5 = pGVar1.Equals(GStack_110_00);
        if (!uVar5)
        {
            if ((EANLOPNHBIE.mID) != (0))
            {
                this_00 = TableManager.Instance;
                this_01 = TableManager.Instance;
                GStack_110 = this_01.GetCharacterTable(EANLOPNHBIE.mID);
                bVar2 = this_00.IsBlockedFunctionControlInt("char_batch_dimmed", GStack_110.mCharacterGroupUID);
                if (bVar2)
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
            }
            if ((this.CEJDHGKAMBK) != (false))
            {
                var auStack_1d0 = EANLOPNHBIE;
                GStack_110_00 = auStack_1d0;
                var x = this.GetArrangedSlot(GStack_110_00);
                bVar2 = x != null;
                if (bVar2)
                {
                    var auStack_290 = EANLOPNHBIE;
                    GStack_110_00 = auStack_290;
                    this.SetLeader(GStack_110_00);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
            }
            this.TurnOffRange();
            this.SetNormalState();
            this.FNFGNLGLPEC = EANLOPNHBIE;
            GStack_350 = EANLOPNHBIE;
            this.SetArrangementState(GStack_350);
            this.CEJDHGKAMBK = false;
        }
        else
        {
            this.ClearSeletedChar();
        }
        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        return;
    }

    public override UI_Ready_Arrangement_Slot_MyCharacter GetArrangedSlot(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar11;
        int uVar12;
        CharacterObj GStack_1e0;

        uVar11 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar11))
            {
                return null;
            }
            uVar12 = 0;
            var lVar10 = uVar11;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar12))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar10, uVar12];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_1e0 = pUVar8[lVar10, uVar12].mCharObj;
                    var auStack_120 = GStack_1e0;
                    var auStack_2a0 = EANLOPNHBIE;
                    var uVar6 = auStack_120.Equals(auStack_2a0);
                    if (uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        return pUVar8[lVar10, uVar12];
                    }
                }
                uVar12 = (uVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }

    public void InitRepeatBattle()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIToggle pUVar4;
        GameInfo pGVar5;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UI_Battle_Notification_Repeat this_03;
        IEnumerator routine;
        StageStr GStack_148;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Ready_Pvp_Btn_Repeat");
        pGVar3 = pTVar2.gameObject;
        this.DDMHDIPLILH = pGVar3;
        pUVar4 = pGVar3.GetComponent<UIToggle>();
        this.JAEIFIPOKPP = pUVar4;
        pGVar5 = GameInfo.Instance;
        GStack_148 = pGVar5.CurrentStage;
        if ((GStack_148.mStage_type) == ESTAGE_TYPE.RIVAL)
        {
            this.DDMHDIPLILH.SetActive(false);
        }
        else if (GStack_148.mStage_type == ESTAGE_TYPE.PVP_STAGE)
        {
            pUVar4 = this.JAEIFIPOKPP;
            bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.PVP_SERIES_BATTLE);
            pUVar4.Set(bVar1, true);
            pTVar2 = this.DDMHDIPLILH.transform;
            pTVar2 = pTVar2.Find("Label");
            this_00 = pTVar2.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("arena_0106");
            this_00.text = LNENGBAHBKI;
            var pUVar6 = this.DDMHDIPLILH.GetComponent<UIButton>();
            var GKMEFHBPPKM = pUVar6.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar1;
                CommonMessageBox this_00;
                TableManager pTVar2;
                string NIALLLEJJJA;
                string AACDGMKJPIM;
                string LGLOFOELJLN;

                bVar1 = this.JAEIFIPOKPP.value;
                if (!(bVar1))
                {
                    return;
                }
                this_00 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("arena_0104");
                pTVar2 = TableManager.Instance;
                AACDGMKJPIM = pTVar2.GetDescription("arena_0105");
                bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.PVP_AUTO_REARRANGE);
                pTVar2 = TableManager.Instance;
                LGLOFOELJLN = pTVar2.GetDescription("arena_0111");
                this_00.ShowYesNo_CheckBox(NIALLLEJJJA, AACDGMKJPIM, string.Empty, bVar1, LGLOFOELJLN, (UI_MessageBox.Action LNENGBAHBKI, bool AEILAEKADPI) =>
                {
                    if ((LNENGBAHBKI) == (UI_MessageBox.Action.Yes))
                    {
                        LocalPlayerData.SetData_1(LocalPlayerData.Type.PVP_AUTO_REARRANGE, AEILAEKADPI);
                        return;
                    }
                    if ((LNENGBAHBKI) != (UI_MessageBox.Action.OKorNO))
                    {
                        return;
                    }
                    this.JAEIFIPOKPP.Set(false, true);
                    return;
                });
                return;
            });
            pGVar5 = GameInfo.Instance;
            bVar1 = pGVar5.IsEnablePvpSeriesBattleNext();
            if (!(bVar1))
            {
                pGVar5 = GameInfo.Instance;
                bVar1 = pGVar5.IsPlayingPvpSeriesBattle();
                if (bVar1)
                {
                    pGVar5 = GameInfo.Instance;
                    pGVar5.ShowPvpSeriesBattleReward();
                }
            }
            pGVar5 = GameInfo.Instance;
            bVar1 = pGVar5.IsPlayingPvpSeriesBattle();
            if (bVar1)
            {
                bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.PVP_AUTO_REARRANGE);
                if (bVar1)
                {
                    this.DoRearrange();
                }
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("UI_Ready_Pvp_Notification_Repeat");
                pGVar3 = pTVar2.gameObject;
                this_03 = pGVar3.AddComponent<UI_Battle_Notification_Repeat>();
                this.FFHHALMAMLF = this_03;
                this_03.InitPvpSeries(true);
                this.FFHHALMAMLF.SetDepth(0x3e9);
                pGVar3 = this.FFHHALMAMLF.gameObject;
                pGVar5 = GameInfo.Instance;
                bVar1 = pGVar5.IsPlayingPvpSeriesBattle();
                UtilityClass.SetActiveSafe(pGVar3, bVar1);
                routine = this.StartDelayedSeriesBattle();
                this.StartCoroutine(routine);
            }
        }
        return;
    }

    protected override void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_Ready_Slot this_00;
        TableManager this_03;
        TableManager this_04;
        CharacterObj[] pGVar9;
        CharacterObj GStack_290;
        CharacterObj GStack_110;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar9 = this.FKMGCHPHCGI;
        GStack_110 = pGVar9[FGNBLEPEEJI];
        GStack_290 = GStack_110;
        this_00.SetData(GStack_290, this.ClickListSlot, this.ShowPlayerInfo);
        var auStack_350 = this_00.mCharObj;
        var auStack_1d0 = auStack_350;
        var uVar6 = auStack_1d0.Equals(new CharacterObj());
        if (uVar6)
        {
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            GStack_110 = this_00.mCharObj;
            auStack_350 = GStack_110;
            uVar6 = pGVar1.Equals(auStack_350);
            if (uVar6)
            {
                this_00.SetDimmed(false);
                bVar2 = true;
                goto LAB_01fc5fc4;
            }
            this_00.SetDimmed(true);
        }
        else
        {
            this_00.SetDimmed(false);
        }
        bVar2 = false;
    LAB_01fc5fc4:
        this_00.SetSelecting(bVar2);
        GStack_110 = this_00.mCharObj;
        if ((GStack_110.mID) != (0))
        {
            this_03 = TableManager.Instance;
            this_04 = TableManager.Instance;
            GStack_110 = this_00.mCharObj;
            var auStack_350_00 = this_04.GetCharacterTable(GStack_110.mID);
            bVar2 = this_03.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_350_00.mCharacterGroupUID);
            if (bVar2)
            {
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        auStack_350 = this_00.mCharObj;
        var auStack_4d0 = auStack_350;
        GStack_110 = auStack_4d0;
        var x = this.GetArrangedSlot(GStack_110);
        bVar2 = x != null;
        if ((this_00) != (null))
        {
            this_00.SetSelection(bVar2);
            return;
        }
    }

    public override void SetLeader(CharacterObj EANLOPNHBIE)
    {
        UI_Ready_LeaderSlot GHPNMNPENMN;
        UILabel JJDACFGKCKA;
        CharacterObj GStack_f0;

        this.ClearSeletedChar();
        GHPNMNPENMN = this.HAJCHLCHPKB;
        JJDACFGKCKA = this.LBPNDNABHID;
        GStack_f0 = EANLOPNHBIE;
        this.SetLeaderSlot(GHPNMNPENMN, JJDACFGKCKA, GStack_f0);
        this.UpdateArrangedLeader();
        return;
    }

    public void ClickThis()
    {
        this.ClearSeletedChar();
        return;
    }

    public void DoArrange()
    {
        NetworkManager this_00;
        GameInfo this_01;
        HttpData_GetManagedDeck this_02;
        StageStr GStack_138;

        this_00 = NetworkManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_138 = this_01.CurrentStage;
        this_02 = new(GStack_138.mChapter_id);
        this_00.SendPacket<HttpData_GetManagedDeck>(this_02, (Dictionary<string, object> IHDIMAPMCNH) =>
        {
            UserInfo pUVar2;
            UIManager this_00;
            UI_Ready_Deck_List this_01;
            List<List<BattleDeckObj>> HFINEAOMDHN;

            pUVar2 = UserInfo.Instance;
            pUVar2.DeckSetting(IHDIMAPMCNH);
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Deck_List) as UI_Ready_Deck_List;
            pUVar2 = UserInfo.Instance;
            HFINEAOMDHN = pUVar2.mDeckGroupList;
            this_01.CreateDeckList(UI_Ready_Deck_List.eDECK_TYPE.PVP, HFINEAOMDHN, UI_Ready_Deck_List.eLINE._2);
            return;
        }, true);
        return;
    }

    public void DoAutoArrange()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        UserInfo this_00;
        CharacterObj[] collection;
        List<CharacterObj> pLVar4;
        List<CharacterObj> this_01;
        GameInfo this_02;
        TableManager this_03;
        TableManager this_04;
        int index;
        CharacterObj GStack_218;
        StageStr GStack_158;

        this_00 = UserInfo.Instance;
        collection = this_00.GetCharObjs();
        pLVar4 = new(collection);
        pLVar4 = this.GetSortedCharObjs(pLVar4);
        this_01 = new();
        index = 0;
        while (true)
        {
            iVar3 = pLVar4.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            this_02 = GameInfo.Instance;
            GStack_158 = this_02.CurrentStage;
            iVar1 = GStack_158.mUser_character;
            iVar3 = this_01.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            this_03 = TableManager.Instance;
            this_04 = TableManager.Instance;
            var GStack_158_00 = pLVar4[index];
            var auStack_2d8 = this_04.GetCharacterTable(GStack_158_00.mID);
            bVar2 = this_03.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_2d8.mCharacterGroupUID);
            if (!(bVar2))
            {
                GStack_158_00 = pLVar4[index];
                GStack_218 = GStack_158_00;
                bVar2 = this.IsOverlap(GStack_218, this_01, false);
                if (!(bVar2))
                {
                    var auStack_2d8_00 = pLVar4[index];
                    GStack_158_00 = auStack_2d8_00;
                    this_01.Add(GStack_158_00);
                }
            }
            index = (index) + (1);
        }
        this.DoArrangeAll(this_01);
        return;
    }

    public void DoRearrange()
    {
        List<CharacterObj> pLVar1;

        pLVar1 = this.GetArrangedChars_WithOutNexus();
        pLVar1 = this.GetSortedCharObjs(pLVar1);
        this.DoArrangeAll(pLVar1);
        return;
    }

    public void DoReleaseAll()
    {
        this.ClearCharSlots();
        this.SetLeader(new());
        this.CheckAttackRange();
        return;
    }

    public void InitArrangedSlots()
    {
        float fVar1;
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        GameInfo this_00;
        Transform pTVar5;
        GameObject original;
        GameObject this_01;
        Transform pTVar6;
        GameObject BGPFPBHEKJL;
        UserInfo this_05;
        List<ArrangedChar> this_06;
        TableManager this_07;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        GameObject[,] pGVar10;
        int uVar12;
        int uVar13;
        StageUserPlacementTableStr GVar15;
        Vector3 VVar16;
        CharacterObj GStack_528;
        ArrangedChar GStack_198;

        pTVar4 = TableManager.Instance;
        this_00 = GameInfo.Instance;
        var GStack_198_00 = this_00.CurrentStage;
        GVar15 = pTVar4.GetStageUserPlacementTable(GStack_198_00.mUserPlacementTableID);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Background/Info_Arrange/MyCharacter_Original");
        original = pTVar5.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar12 = 0;
        do
        {
            iVar3 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar3) <= (uVar12))
            {
                this_05 = UserInfo.Instance;
                this_06 = this_05.LoadArrangedChars(false);
                index = 0;
                do
                {
                    iVar3 = this_06.Count;
                    if ((iVar3) <= (index))
                    {
                        this.UpdateArrangedLeader();
                        return;
                    }
                    GStack_198 = this_06[index];
                    if ((GStack_198.mCharObj.mID) != (0))
                    {
                        pTVar4 = TableManager.Instance;
                        this_07 = TableManager.Instance;
                        GStack_198 = this_06[index];
                        var auStack_2a0 = this_07.GetCharacterTable(GStack_198.mCharObj.mID);
                        bVar2 = pTVar4.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_2a0.mCharacterGroupUID);
                        if (!(bVar2))
                        {
                            pUVar8 = this.MHDLOBAJGLM;
                            GStack_198 = this_06[index];
                            fVar1 = GStack_198.mX;
                            var lVar11 = GStack_198.mX;
                            var auStack_2a0_00 = this_06[index];
                            pUVar9 = pUVar8[lVar11, auStack_2a0_00.mY];
                            var auStack_3a8 = this_06[index];
                            var auStack_468 = auStack_3a8.mCharObj;
                            GStack_528 = auStack_468;
                            pUVar9.SetCharacter(GStack_528);
                        }
                    }
                    index = (index) + (1);
                } while (true);
            }
            uVar13 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar3) <= (uVar13))
                {
                    break;
                }
                UPVector2 GStack_198_01 = new();
                Inlined.FUN_01b28c18(uVar12, uVar13, ref GStack_198_01);
                bVar2 = GVar15.mLocationInfoDictionary.ContainsKey(GStack_198_01);
                if (bVar2)
                {
                    this_01 = GameObject.Instantiate<GameObject>(original);
                    pUVar9 = this_01.AddComponent<UI_Ready_Arrangement_Slot_MyCharacter>();
                    pTVar5 = pUVar9.transform;
                    pGVar10 = this.GJGLNHFEMCC;
                    pTVar6 = pGVar10[uVar12, uVar13].transform;
                    pTVar6 = pTVar6.parent;
                    pTVar5.parent = pTVar6;
                    pTVar5 = pUVar9.transform;
                    VVar16 = Vector3.zero;
                    pTVar5.localPosition = VVar16;
                    pTVar5 = pUVar9.transform;
                    VVar16 = Vector3.one;
                    pTVar5.localScale = VVar16;
                    var GStack_198_02 = new Vector2(uVar12, uVar13);
                    pUVar9.Init(this, GStack_198_02, this.ClickArrangedSlot, this.TurnOnRange, this.TurnOffRange, string.Empty);
                    BGPFPBHEKJL = pUVar9.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    pUVar8 = this.MHDLOBAJGLM;
                    pUVar8[uVar12, uVar13] = pUVar9;
                }
                uVar13 = (uVar13) + (1);
            }
            uVar12 = (uVar12) + (1);
        } while (true);
    }

    public void InitEnemies()
    {
        int iVar1;
        Transform pTVar2;
        GameObject original;
        GameObject this_00;
        UI_Ready_Arrangement_Slot_Enemy this_01;
        Transform pTVar4;
        GameObject BGPFPBHEKJL;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar5;
        GameObject[,] pGVar6;
        int uVar8;
        int uVar9;
        Vector3 VVar10;
        Vector2 VStack_88;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info_Arrange/Enemy_Original");
        original = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar8 = 0;
        do
        {
            iVar1 = this.JMNKMOMEJIJ.GetLength(0);
            if ((iVar1) <= (uVar8))
            {
                this.SetEnemysByRound(0);
                return;
            }
            uVar9 = 0;
            while (true)
            {
                iVar1 = this.JMNKMOMEJIJ.GetLength(1);
                if ((iVar1) <= (uVar9))
                {
                    break;
                }
                this_00 = GameObject.Instantiate<GameObject>(original);
                this_01 = this_00.AddComponent<UI_Ready_Arrangement_Slot_Enemy>();
                VStack_88 = new(uVar8, uVar9);
                this_01.Init(VStack_88);
                pTVar2 = this_01.transform;
                pGVar6 = this.GJGLNHFEMCC;
                pTVar4 = pGVar6[uVar8, uVar9].transform;
                pTVar4 = pTVar4.parent;
                pTVar2.parent = pTVar4;
                pTVar2 = this_01.transform;
                VVar10 = Vector3.zero;
                pTVar2.localPosition = VVar10;
                pTVar2 = this_01.transform;
                VVar10 = Vector3.one;
                pTVar2.localScale = VVar10;
                pUVar5 = this.JMNKMOMEJIJ;
                pUVar5[uVar8, uVar9] = this_01;
                BGPFPBHEKJL = this_01.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                uVar9 = (uVar9) + (1);
            }
            uVar8 = (uVar8) + (1);
        } while (true);
    }

    public void InitFirstTurn()
    {
        TableManager pTVar1;
        GameInfo this_00;
        Transform pTVar2;
        GameObject pGVar3;
        UILabel pUVar4;
        string pSVar5;
        StageStr GStack_258;
        RoundTableStr GStack_160;
        StageStr GStack_138;

        pTVar1 = TableManager.Instance;
        this_00 = GameInfo.Instance;
        GStack_138 = this_00.CurrentStage;
        GStack_258 = GStack_138;
        GStack_160 = pTVar1.GetRoundTable(GStack_258, 0);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Player/Add_Firstattack");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_160.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.USER_TURN);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Label - PlayerTurn");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_160.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.USER_TURN);
        pUVar4 = pGVar3.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar5 = pTVar1.GetDescription("battle0041");
        pUVar4.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Enemy/Add_Firstattack");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_160.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.ENEMY_TURN);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Label - EnemyTurn");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar5 = pTVar1.GetDescription("battle0040");
        pUVar4.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Label - RandomTurn");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar5 = pTVar1.GetDescription("battleready0054");
        pUVar4.text = pSVar5;
        return;
    }

    public void InitGoalButton()
    {
        Transform pTVar1;
        UIEventTrigger this_00;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        List<EventDelegate> pLVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Objective");
        this_00 = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("battleready0038");
        this_01.text = LNENGBAHBKI;
        pLVar4 = this_00.onPress;
        EventDelegate.Set(pLVar4, () =>
        {
            UIManager this_00;
            UI_Goal_Ready_Pvp this_01;
            Transform this_02;
            Transform value;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Pvp) as UI_Goal_Ready_Pvp;
            this_01.Init(UI_Goal_Ready_Pvp.eTYPE.DEFAULT);
            this_02 = this_01.transform;
            value = this.transform;
            this_02.parent = value;
            return;
        });
        pLVar4 = this_00.onRelease;
        EventDelegate.Set(pLVar4, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Pvp);
            return;
        });
        return;
    }

    public void InitLeader()
    {
        int iVar1;
        Transform pTVar2;
        GameObject this_00;
        UI_Ready_LeaderSlot pUVar3;
        UILabel pUVar4;
        UserInfo this_02;
        List<ArrangedChar> this_03;
        int index;
        CharacterObj GStack_2e8;
        CharacterObj GStack_120;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("LeaderSlot");
        this_00 = pTVar2.gameObject;
        pUVar3 = this_00.AddComponent<UI_Ready_LeaderSlot>();
        this.HAJCHLCHPKB = pUVar3;
        pUVar3.Init(eTEAM._1, this.ClickLeaderSlot);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Leader_Info/Label_description");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.LBPNDNABHID = pUVar4;
        this_02 = UserInfo.Instance;
        this_03 = this_02.LoadArrangedChars(false);
        pUVar3 = this.HAJCHLCHPKB;
        pUVar4 = this.LBPNDNABHID;
        GStack_120 = new();
        this.SetLeaderSlot(pUVar3, pUVar4, GStack_120);
        index = 0;
        while (true)
        {
            iVar1 = this_03.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            var auStack_228 = this_03[index];
            if ((auStack_228.mIsLeader) != (false))
            {
                pUVar3 = this.HAJCHLCHPKB;
                pUVar4 = this.LBPNDNABHID;
                auStack_228 = this_03[index];
                GStack_2e8 = auStack_228.mCharObj;
                this.SetLeaderSlot(pUVar3, pUVar4, GStack_2e8);
            }
            index = (index) + (1);
        }
        return;
    }

    public void InitLeftInfo()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameInfo this_00;
        string LNENGBAHBKI;
        GameObject pGVar3;
        StageStr GStack_138;
        int iStack_34;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Info/Enemy/Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.AMMEJJHOBBK = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Info/Player/Total");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = GameInfo.Instance;
        GStack_138 = this_00.CurrentStage;
        iStack_34 = GStack_138.mUser_character;
        LNENGBAHBKI = UtilityClass.StrFormat("/{0}", iStack_34);
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Info/Player/Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.EGIGBKBLNJF = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Info/Player/Effect");
        pGVar3 = pTVar1.gameObject;
        this.PDLFFHLFJDH = pGVar3;
        this.SetCharacterNumber();
        return;
    }

    public void InitNexus()
    {
        UserInfo this_00;
        int uVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar3;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        int uVar4;
        CharacterObj GStack_230;
        NexusObj GStack_170;
        CharacterObj GStack_140;
        NexusObj GStack_80;

        pUVar3 = this.MHDLOBAJGLM;
        uVar4 = (int)this.CIOAEABELPA.x;
        uVar2 = (int)this.CIOAEABELPA.y;
        this_01 = pUVar3[uVar4, uVar2];
        this_00 = UserInfo.Instance;
        GStack_80 = this_00.GetNexusObj();
        GStack_170 = GStack_80;
        GStack_140 = UtilityClass.ChangeToCharObj(GStack_170);
        GStack_230 = GStack_140;
        this_01.SetCharacter(GStack_230);
        this.SetCharacterNumber();
        return;
    }

    public void InitRange()
    {
        int iVar1;
        string n;
        Transform pTVar2;
        GameObject pGVar3;
        int uVar6;
        int uVar8;
        GameObject[,] pGVar9;
        int iStack_68;
        int uStack_64;

        uVar6 = 0;
        do
        {
            iVar1 = this.GJGLNHFEMCC.GetLength(0);
            if ((iVar1) <= (uVar6))
            {
                this.TurnOffRange();
                return;
            }
            uVar8 = 0;
            while (true)
            {
                iVar1 = this.GJGLNHFEMCC.GetLength(1);
                if ((iVar1) <= (uVar8))
                {
                    break;
                }
                uStack_64 = uVar8;
                iVar1 = this.GJGLNHFEMCC.GetLength(0);
                iStack_68 = (uVar6) + ((iVar1) * (uVar8));
                n = UtilityClass.StrFormat_1("Background/Info_Arrange/Slots/Slots{0}/Slot_{1}/Range", uStack_64, iStack_68);
                pGVar9 = this.GJGLNHFEMCC;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find(n);
                pGVar3 = pTVar2.gameObject;
                var lVar7 = uVar8;
                uVar8 = (uVar8) + (1);
                pGVar9[uVar6, lVar7] = pGVar3;
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void InitStartButton()
    {
        ESTAGE_TYPE GVar1;
        EPVP_STATE GVar2;
        GameInfo pGVar3;
        PvPManager pPVar4;
        Transform pTVar5;
        GameObject pGVar6;
        UIButton pUVar7;
        UISprite this_00;
        TableManager pTVar9;
        UIAtlas LNENGBAHBKI;
        UILabel pUVar10;
        string pSVar11;
        List<EventDelegate> pLVar12;
        CommonRscStr GStack_1b0;
        GoodsStr GStack_190;
        StageStr GStack_148;

        pGVar3 = GameInfo.Instance;
        GVar1 = pGVar3.GetStageType();
        if (GVar1 == ESTAGE_TYPE.PVP_STAGE)
        {
            pPVar4 = PvPManager.Instance;
            GVar2 = pPVar4.mPvpState;
            if ((GVar2) == (EPVP_STATE.NORMAL))
            {
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("Btn_GameStart2");
                pGVar6 = pTVar5.gameObject;
                pGVar6.SetActive(false);
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("Btn_GameStart1");
                pUVar7 = pTVar5.GetComponent<UIButton>();
                this.NMDGLPBHGNO = pUVar7;
                pLVar12 = pUVar7.onClick;
                EventDelegate.Set(pLVar12, () =>
                {
                    this.StartBattle(false);
                    return;
                });
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("Btn_GameStart1/Background/Label");
                pUVar10 = pTVar5.GetComponent<UILabel>();
                pTVar9 = TableManager.Instance;
                if ((pTVar9) != (null))
                {
                    pSVar11 = pTVar9.GetDescription("battleready0035");
                    if ((pUVar10) != (null))
                    {
                        pUVar10.text = pSVar11;
                        return;
                    }
                }
            }
        }
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_GameStart1");
        pGVar6 = pTVar5.gameObject;
        pGVar6.SetActive(false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_GameStart2");
        pUVar7 = pTVar5.GetComponent<UIButton>();
        this.NMDGLPBHGNO = pUVar7;
        pLVar12 = pUVar7.onClick;
        EventDelegate.Set(pLVar12, () =>
        {
            this.StartBattle(true);
            return;
        });
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_GameStart2/Background/Label-cost/Icon");
        this_00 = pTVar5.GetComponent<UISprite>();
        pTVar9 = TableManager.Instance;
        pGVar3 = GameInfo.Instance;
        if ((pGVar3) != (null))
        {
            GStack_148 = pGVar3.CurrentStage;
            GStack_190 = pTVar9.GetGoodsTable(GStack_148.mTicket_type);
            pTVar9 = TableManager.Instance;
            GStack_1b0 = pTVar9.GetCommonRscInfo(GStack_190.mReward_ResourceId);
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_1b0.mRsc1);
            this_00.atlas = LNENGBAHBKI;
            this_00.spriteName = GStack_1b0.mRsc1_Sprite;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Btn_GameStart2/Background/Label");
            pUVar10 = pTVar5.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar11 = pTVar9.GetDescription("battleready0035");
            pUVar10.text = pSVar11;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Btn_GameStart2/Background/Label-cost");
            if ((pTVar5) != (null))
            {
                pUVar10 = pTVar5.GetComponent<UILabel>();
                pPVar4 = PvPManager.Instance;
                if ((pPVar4) != (null))
                {
                    GVar2 = pPVar4.mPvpState;
                    if ((GVar2) == (EPVP_STATE.FRIEND))
                    {
                        pSVar11 = "-0";
                    }
                    else
                    {
                        pSVar11 = UtilityClass.StrFormat("-{0}", UIUtilityClass.GetNeedTicket());
                    }
                    pUVar10.text = pSVar11;
                    return;
                }
            }
        }
    }

    public void SetArrangementState(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        List<CharacterObj> pLVar6;
        GameInfo this_00;
        TableManager pTVar8;
        UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar13;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        int uVar17;
        int uVar18;
        CharacterTableStr GStack_450;
        CharacterObj GStack_398;
        CharacterTableStr GStack_2d8;

        pLVar6 = this.GetArrangedChars_WithOutNexus();
        iVar4 = pLVar6.Count;
        this_00 = GameInfo.Instance;
        var auStack_218 = this_00.CurrentStage;
        var GStack_2d8_00 = EANLOPNHBIE;
        pLVar6 = this.GetArrangedChars_WithOutNexus();
        GStack_398 = GStack_2d8_00;
        bVar2 = this.IsOverlap(GStack_398, pLVar6, false);
        uVar18 = 0;
        do
        {
            iVar5 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar5) <= (uVar18))
            {
                return;
            }
            uVar17 = 0;
            while (true)
            {
                iVar5 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar5) <= (uVar17))
                {
                    break;
                }
                pUVar13 = this.MHDLOBAJGLM;
                this_01 = pUVar13[uVar18, uVar17];
                bVar3 = this_01 != null;
                if (bVar3)
                {
                    var auStack_218_00 = this_01.mCharObj;
                    if ((auStack_218_00.mChar_type) == EPvPCharacterType.CHARACTER)
                    {
                        if (bVar2)
                        {
                            pTVar8 = TableManager.Instance;
                            GStack_450 = pTVar8.GetCharacterTable(EANLOPNHBIE.mID);
                            var sVar1 = GStack_450.mCharacterGroupUID;
                            auStack_218_00 = this_01.mCharObj;
                            var auStack_120 = auStack_218_00;
                            var uVar11 = auStack_120.Equals(new CharacterObj());
                            if (!uVar11)
                            {
                                pTVar8 = TableManager.Instance;
                                auStack_218_00 = this_01.mCharObj;
                                GStack_2d8 = pTVar8.GetCharacterTable(auStack_218_00.mID);
                                if ((sVar1) != (GStack_2d8.mCharacterGroupUID))
                                {
                                    uVar17 = (uVar17) + (1);
                                    continue;
                                }
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                            }
                            else
                            {
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                            }
                        }
                        else
                        {
                            auStack_218_00 = this_01.mCharObj;
                            var auStack_120 = auStack_218_00;
                            var uVar11 = auStack_120.Equals(EANLOPNHBIE);
                            if (!uVar11)
                            {
                                auStack_218_00 = this_01.mCharObj;
                                auStack_120 = auStack_218_00;
                                uVar11 = auStack_120.Equals(new CharacterObj());
                                if (!uVar11)
                                {
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                }
                                else
                                {
                                    if ((iVar4) == (auStack_218.mUser_character))
                                    {
                                        var auStack_510 = EANLOPNHBIE;
                                        auStack_218_00 = auStack_510;
                                        var x = this.GetArrangedSlot(auStack_218_00);
                                        bVar3 = x != null;
                                        if (!(bVar3))
                                        {
                                            uVar17 = (uVar17) + (1);
                                            continue;
                                        }
                                    }
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                                }
                            }
                            else
                            {
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                            }
                        }
                        this_01.SetState(DJGCFHHJPLL);
                    }
                }
                uVar17 = (uVar17) + (1);
            }
            uVar18 = (uVar18) + (1);
        } while (true);
    }

    public void SetButtonState(Transform FLCBGANAKMB, Transform HNLAGNBFCPJ, Transform FFEHFGIOMIL, Transform MDCPCKNMGBE)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        GameInfo this_00;
        GameObject pGVar2;
        Vector3 VVar3;
        Vector3 value;
        Vector3 value_00;

        this_00 = GameInfo.Instance;
        GVar1 = this_00.GetStageType();
        if (GVar1 == ESTAGE_TYPE.PVP_STAGE)
        {
            pGVar2 = FLCBGANAKMB.gameObject;
            pGVar2.SetActive(false);
            if ((FFEHFGIOMIL) != (null))
            {
                VVar3 = FFEHFGIOMIL.localPosition;
                value_00.z = VVar3.z;
                value_00.y = VVar3.y;
                value_00.x = -(56.0f);
                FFEHFGIOMIL.localPosition = value_00;
                return;
            }
        }
        VVar3 = FLCBGANAKMB.localPosition;
        VVar3.x = -(162.0f);
        FLCBGANAKMB.localPosition = VVar3;
        value.y = VVar3.y;
        value.x = -(56.0f);
        value.z = VVar3.z;
        HNLAGNBFCPJ.localPosition = value;
        pGVar2 = MDCPCKNMGBE.gameObject;
        pGVar2.SetActive(true);
        return;
    }

    public void SetNormalState()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        List<CharacterObj> this_00;
        GameInfo this_01;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar5;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar6;
        int uVar7;
        StageStr GStack_158;

        this_00 = this.GetArrangedChars_WithOutNexus();
        iVar2 = this_00.Count;
        this_01 = GameInfo.Instance;
        GStack_158 = this_01.CurrentStage;
        uVar6 = 0;
        do
        {
            iVar3 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar3) <= (uVar6))
            {
                this.SetCharacterNumber();
                this.CheckAttackRange();
                if ((this.FKMGCHPHCGI) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                }
                this.SetChainSkillState(this.MHDLOBAJGLM, this.JMNKMOMEJIJ);
                return;
            }
            uVar7 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar3) <= (uVar7))
                {
                    break;
                }
                pUVar5 = this.MHDLOBAJGLM;
                x = pUVar5[uVar6, uVar7];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar5 = this.MHDLOBAJGLM;
                    pUVar5[uVar6, uVar7].SetState((iVar2) == (GStack_158.mUser_character) ? UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX : UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL);
                }
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public IEnumerator StartDelayedSeriesBattle()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        GameInfo pGVar2;
        PvPManager this_00;
        GameObject BGPFPBHEKJL;
        WaitForSeconds pWVar3;
        UI_Ready_Pvp this_01;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pGVar2 = GameInfo.Instance;
                bVar1 = pGVar2.IsPlayingPvpSeriesBattle();
                if (bVar1)
                {
                    this_00 = PvPManager.Instance;
                    bVar1 = this_00.IsSeason();
                    if (bVar1)
                    {
                        pGVar2 = GameInfo.Instance;
                        bVar1 = pGVar2.IsEnablePvpSeriesBattleNext();
                        if (bVar1)
                        {
                            BGPFPBHEKJL = this_01.FFHHALMAMLF.gameObject;
                            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                            this_01.StartBattle(false);
                        }
                        else
                        {
                            pGVar2 = GameInfo.Instance;
                            pGVar2.ShowPvpSeriesBattleReward();
                        }
                    }
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_01) != (null))
                {
                    pWVar3 = this_01.DLOCDCJCBEK;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void TurnOffRange()
    {
        int iVar1;
        GameObject[,] pGVar3;
        GameObject BGPFPBHEKJL;
        int uVar4;
        int uVar5;

        uVar4 = 0;
        do
        {
            iVar1 = this.GJGLNHFEMCC.GetLength(0);
            if ((iVar1) <= (uVar4))
            {
                return;
            }
            uVar5 = 0;
            while (true)
            {
                iVar1 = this.GJGLNHFEMCC.GetLength(1);
                if ((iVar1) <= (uVar5))
                {
                    break;
                }
                pGVar3 = this.GJGLNHFEMCC;
                BGPFPBHEKJL = pGVar3[uVar4, uVar5];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                uVar5 = (uVar5) + (1);
            }
            uVar4 = (uVar4) + (1);
        } while (true);
    }

    public void UpdateArrangedLeader()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        int uVar11;
        int uVar12;
        CharacterObj GStack_2a0;
        CharacterObj GStack_1e0;

        uVar11 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar11))
            {
                return;
            }
            uVar12 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar12))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                pUVar9 = pUVar8[uVar11, uVar12];
                bVar1 = pUVar9 != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    pUVar9 = pUVar8[uVar11, uVar12];
                    GStack_1e0 = pUVar9.mCharObj;
                    var auStack_120 = GStack_1e0;
                    GStack_2a0 = this.mLeader0;
                    var auStack_360 = GStack_2a0;
                    var uVar6 = auStack_120.Equals(auStack_360);
                    if (!uVar6)
                    {
                        bVar1 = false;
                    }
                    else
                    {
                        GStack_1e0 = pUVar9.mCharObj;
                        auStack_120 = GStack_1e0;
                        uVar6 = auStack_120.Equals(new CharacterObj());
                        if (uVar6)
                        {
                            bVar1 = false;
                        }
                        else
                        {
                            bVar1 = true;
                        }
                    }
                    pUVar9.SetLeader(bVar1);
                }
                uVar12 = (uVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }

    public void CheckAttackRange()
    {
        float fVar1;
        float fVar2;
        bool bVar3;
        int iVar4;
        TableManager this_00;
        GameInfo this_01;
        List<Vector2> pLVar5;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_02;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar6;
        List<CharacterPlacementTableStr> this_03;
        int uVar12;
        int uVar13;
        int iVar14;
        int iVar15;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar16;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar18;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        PlacementTableStr GVar21;
        Vector2 VVar22;
        Vector2 VVar23;
        CharacterPlacementTableStr GStack_690;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;

        uVar12 = 0;
        while (true)
        {
            iVar4 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar4) <= (uVar12))
            {
                break;
            }
            uVar13 = 0;
            while (true)
            {
                iVar4 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar4) <= (uVar13))
                {
                    break;
                }
                pUVar16 = this.MHDLOBAJGLM;
                pUVar6 = pUVar16[uVar12, uVar13];
                bVar3 = pUVar6 != null;
                if (bVar3)
                {
                    pUVar16 = this.MHDLOBAJGLM;
                    pUVar16[uVar12, uVar13].SetInAttackRange(false);
                }
                uVar13 = (uVar13) + (1);
            }
            uVar12 = (uVar12) + (1);
        }
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        var GStack_3a0_00 = this_01.CurrentStage;
        iVar4 = this.PNEMAOGMCHC;
        GStack_228 = GStack_3a0_00;
        GVar21 = this_00.GetPlacementTable(GStack_228, iVar4);
        this_03 = GVar21.mCharacterPlacementList;
        if ((this_03) != (null))
        {
            //Vector2.zero;
            iVar4 = this_03.Count;
            if ((0) < (iVar4))
            {
                iVar14 = 0;
                do
                {
                    GStack_3a0 = this_03[iVar14];
                    fVar2 = GStack_3a0.mStartPositionX;
                    GStack_518 = this_03[iVar14];
                    fVar1 = GStack_518.mStartPositionY;
                    GStack_690 = this_03[iVar14];
                    VVar22.y = fVar1;
                    VVar22.x = fVar2;
                    pLVar5 = this.GetAttackRanges(GStack_690.mCharacterTableID, VVar22, EDIRECTION.DIRECTION_DOWN);
                    iVar15 = 0;
                    while (true)
                    {
                        iVar4 = pLVar5.Count;
                        if ((iVar4) <= (iVar15))
                        {
                            break;
                        }
                        pUVar16 = this.MHDLOBAJGLM;
                        VVar22 = pLVar5[iVar15];
                        VVar23 = pLVar5[iVar15];
                        pUVar6 = pUVar16[(int)VVar22.x, (int)VVar23.y];
                        bVar3 = pUVar6 != null;
                        if (bVar3)
                        {
                            var GStack_3a0_01 = pUVar6.mCharObj;
                            var auStack_130 = GStack_3a0_01;
                            var uVar10 = auStack_130.Equals(new CharacterObj());
                            if (!uVar10)
                            {
                                pUVar6.SetInAttackRange(true);
                            }
                        }
                        iVar15 = (iVar15) + (1);
                    }
                    iVar14 = (iVar14) + (1);
                    iVar4 = this_03.Count;
                } while ((iVar14) < (iVar4));
            }
            uVar12 = 0;
            while (true)
            {
                iVar4 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar4) <= (uVar12))
                {
                    break;
                }
                uVar13 = 0;
                while (true)
                {
                    iVar4 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar4) <= (uVar13))
                    {
                        break;
                    }
                    pUVar18 = this.JMNKMOMEJIJ;
                    pUVar18[uVar12, uVar13].SetInAttackRange(false);
                    uVar13 = (uVar13) + (1);
                }
                uVar12 = (uVar12) + (1);
            }
            this_02 = this.GetValidCharSlots();
            iVar14 = 0;
            while (true)
            {
                iVar4 = this_02.Count;
                if ((iVar4) <= (iVar14))
                {
                    break;
                }
                pUVar6 = this_02[iVar14];
                var GStack_3a0_02 = pUVar6.mCharObj;
                iVar4 = GStack_3a0_02.mID;
                pUVar6 = this_02[iVar14];
                VVar22 = pUVar6.V2Position;
                pLVar5 = this.GetAttackRanges(iVar4, VVar22, EDIRECTION.DIRECTION_UP);
                iVar15 = 0;
                while (true)
                {
                    iVar4 = pLVar5.Count;
                    if ((iVar4) <= (iVar15))
                    {
                        break;
                    }
                    pUVar18 = this.JMNKMOMEJIJ;
                    VVar22 = pLVar5[iVar15];
                    VVar23 = pLVar5[iVar15];
                    this_04 = pUVar18[(int)VVar22.x, (int)VVar23.y];
                    var uVar10 = this_04.EnemyTable.Equals(new CharacterPlacementTableStr());
                    if (!uVar10)
                    {
                        this_04.SetInAttackRange(true);
                    }
                    iVar15 = (iVar15) + (1);
                }
                iVar14 = (iVar14) + (1);
            }
        }
        return;
    }

    public void ClearCharSlots()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar5;
        int uVar6;
        int uVar7;
        CharacterObj GStack_1e0;
        CharacterObj GStack_120;

        uVar6 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar6))
            {
                return;
            }
            uVar7 = 0;
            var lVar8 = uVar6;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar7))
                {
                    break;
                }
                pUVar4 = this.MHDLOBAJGLM;
                pUVar5 = pUVar4[lVar8, uVar7];
                bVar1 = pUVar5 != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    GStack_120 = pUVar4[lVar8, uVar7].mCharObj;
                    if ((GStack_120.mChar_type) != EPvPCharacterType.NEXUS)
                    {
                        pUVar4 = this.MHDLOBAJGLM;
                        pUVar5 = pUVar4[lVar8, uVar7];
                        GStack_120 = new();
                        GStack_1e0 = GStack_120;
                        pUVar5.SetCharacter(GStack_1e0);
                    }
                }
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void ClickArrangedSlot(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL, CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        List<CharacterObj> pLVar3;
        CharacterObj pGVar8;
        CharacterObj GStack_650;
        CharacterObj GStack_590;
        CharacterObj GStack_410;
        CharacterObj GStack_350;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        if ((EANLOPNHBIE.mChar_type) != (0))
        {
            return;
        }
        switch (DJGCFHHJPLL)
        {
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL:
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX:
                pGVar8 = this.FNFGNLGLPEC;
                GStack_1d0 = pGVar8;
                pLVar3 = this.GetArrangedChars_WithOutNexus();
                bVar1 = this.IsOverlap(GStack_1d0, pLVar3, false);
                if (bVar1)
                {
                    this.ShowOverlapPopup();
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                this.FNFGNLGLPEC = EANLOPNHBIE;
                pGVar8 = this.FNFGNLGLPEC;
                var uVar6 = pGVar8.Equals(new CharacterObj());
                if (!uVar6)
                {
                    GStack_290 = EANLOPNHBIE;
                    this.SetArrangementState(GStack_290);
                    this.TurnOnRange(EANLOPNHBIE.mID, POPOPJDMDDO, EDIRECTION.DIRECTION_UP);
                    this.HAJCHLCHPKB.SetEffect(true);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                break;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE:
                GStack_350 = this.FNFGNLGLPEC;
                pGVar8 = GStack_350;
                this.ArrangeCharacter(pGVar8, POPOPJDMDDO);
                this.ClearSeletedChar();
                SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE:
                GStack_410 = this.FNFGNLGLPEC;
                pGVar8 = GStack_410;
                this.ArrangeCharacter(pGVar8, POPOPJDMDDO);
                this.ClearSeletedChar();
                SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED:
                var auStack_4d0 = EANLOPNHBIE;
                GStack_110 = auStack_4d0;
                this_00 = this.GetArrangedSlot(GStack_110);
                GStack_110 = new();
                GStack_590 = GStack_110;
                this_00.SetCharacter(GStack_590);
                this.ClearSeletedChar();
                pLVar3 = this.GetArrangedChars_WithOutNexus();
                iVar2 = pLVar3.Count;
                if ((iVar2) < (1))
                {
                    this.SetLeader(new());
                }
                else
                {
                    GStack_110 = this.mLeader0;
                    GStack_650 = GStack_110;
                    uVar6 = EANLOPNHBIE.Equals(GStack_650);
                    if (!uVar6)
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    pLVar3 = this.GetArrangedChars_WithOutNexus();
                    pLVar3 = this.GetSortedCharObjs(pLVar3);
                    GStack_650 = pLVar3[0];
                    var auStack_710 = GStack_650;
                    GStack_110 = auStack_710;
                    this.SetLeader(GStack_110);
                }
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER:
                uVar6 = EANLOPNHBIE.Equals(new CharacterObj());
                if (!uVar6)
                {
                    var auStack_7d0 = EANLOPNHBIE;
                    GStack_110 = auStack_7d0;
                    this.SetLeader(GStack_110);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                break;
            default:
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
        }
        this.ClearSeletedChar();
        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        return;
    }

    public void ClickLeaderSlot()
    {
        CharacterObj pGVar1;
        bool bVar2;
        int iVar3;
        List<CharacterObj> this_00;
        UI_Ready_LeaderSlot this_01;

        pGVar1 = this.FNFGNLGLPEC;
        var uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            var auStack_1c0 = pGVar1;
            var auStack_100 = auStack_1c0;
            var x = this.GetArrangedSlot(auStack_100);
            bVar2 = x != null;
            if (bVar2)
            {
                var auStack_280 = pGVar1;
                auStack_100 = auStack_280;
                this.SetLeader(auStack_100);
            }
        }
        else
        {
            this_00 = this.GetArrangedChars_WithOutNexus();
            iVar3 = this_00.Count;
            if ((0) < (iVar3))
            {
                bVar2 = this.CEJDHGKAMBK;
                this.CEJDHGKAMBK = !bVar2;
                if ((bVar2) == (false))
                {
                    this.ClearSeletedChar();
                    this.SetSelectLeaderState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar2 = true;
                }
                else
                {
                    this.SetNormalState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar2 = false;
                }
                this_01.SetEffect(bVar2);
            }
        }
        return;
    }

    public void DoArrangeAll(List<CharacterObj> PHMFKOIKBMB)
    {
        int CKNCLBKBLOG;
        int iVar1;
        List<UI_Ready_Arrangement_Slot_MyCharacter> IGPONAPIKKK;
        List<UI_Ready_Arrangement_Slot_Enemy> AIGAKCIDPHD;
        List<CharacterObj> this_00;
        TableManager pTVar2;
        int index;

        iVar1 = PHMFKOIKBMB.Count;
        if ((iVar1) != (0))
        {
            this.DoReleaseAll();
            IGPONAPIKKK = this.GetSortedSlotsByValue();
            AIGAKCIDPHD = this.GetEnemySlots();
            this.ArrangeAuto(PHMFKOIKBMB, IGPONAPIKKK, AIGAKCIDPHD);
            this_00 = new();
            index = 0;
            while (true)
            {
                iVar1 = PHMFKOIKBMB.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                pTVar2 = TableManager.Instance;
                var auStack_120_00 = PHMFKOIKBMB[index];
                var GStack_1e0_00 = pTVar2.GetCharacterTable(auStack_120_00.mID);
                CKNCLBKBLOG = GStack_1e0_00.mLeaderSkillTableID;
                if ((GStack_1e0_00.mLeaderSkillTableID) != (0))
                {
                    pTVar2 = TableManager.Instance;
                    var auStack_120 = pTVar2.GetSkillTable(CKNCLBKBLOG);
                    if (((auStack_120.mIsLeaderSkill) != (false)) && (auStack_120.mLeaderSkillActiveChapterTypeEnum == ESKILL_CHATER_TYPE.NONE || auStack_120.mLeaderSkillActiveChapterTypeEnum == ESKILL_CHATER_TYPE.PVP))
                    {
                        var GStack_1e0 = PHMFKOIKBMB[index];
                        var auStack_120_01 = GStack_1e0;
                        this_00.Add(auStack_120_01);
                    }
                }
                index = (index) + (1);
            }
            iVar1 = this_00.Count;
            if ((iVar1) == (0))
            {
                var GStack_1e0 = PHMFKOIKBMB[0];
                var auStack_2a0 = GStack_1e0;
                this.SetLeader(auStack_2a0);
            }
            else
            {
                var GStack_1e0 = this.GetCharObj_Leader(this_00);
                var auStack_360 = GStack_1e0;
                this.SetLeader(auStack_360);
            }
            this.ClearSeletedChar();
            SoundHelper.Play("se_ui_dungeon 01_standby_02", 0.0f);
        }
        return;
    }

    public List<CharacterObj> GetArrangedChars_WithOutNexus()
    {
        bool bVar1;
        int iVar2;
        List<CharacterObj> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;
        CharacterObj GStack_2a0;
        CharacterObj GStack_120;

        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            var lVar12 = uVar10;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar12, uVar11];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_120 = pUVar8[lVar12, uVar11].mCharObj;
                    var auStack_1e0 = GStack_120;
                    var uVar6 = auStack_1e0.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        GStack_120 = pUVar8[lVar12, uVar11].mCharObj;
                        if ((GStack_120.mChar_type) == (0))
                        {
                            pUVar8 = this.MHDLOBAJGLM;
                            GStack_2a0 = pUVar8[lVar12, uVar11].mCharObj;
                            GStack_120 = GStack_2a0;
                            this_00.Add(GStack_120);
                        }
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void SetCharacterNumber()
    {
        List<CharacterObj> this_00;
        string LNENGBAHBKI;
        GameInfo this_01;
        UILabel this_02;
        StageStr GStack_130;
        int iStack_34;

        this_00 = this.GetArrangedChars_WithOutNexus();
        iStack_34 = this_00.Count;
        this_02 = this.EGIGBKBLNJF;
        LNENGBAHBKI = Inlined.FUN_024e61d4(iStack_34);
        this_02.text = LNENGBAHBKI;
        this_01 = GameInfo.Instance;
        GStack_130 = this_01.CurrentStage;
        UtilityClass.SetActiveSafe(this.PDLFFHLFJDH, iStack_34 == GStack_130.mUser_character);
        return;
    }

    public void SetEnemysByRound(int JALOEOJMAMF)
    {
        float fVar1;
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        GameInfo pGVar5;
        GameObject BGPFPBHEKJL;
        WaveManager this_00;
        List<CharacterPlacementTableStr> this_02;
        UILabel this_03;
        int uVar8;
        int iVar9;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar10;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        int uVar11;
        PlacementTableStr GVar13;
        CharacterPlacementTableStr GStack_808;
        CharacterPlacementTableStr GStack_690;
        CharacterPlacementTableStr GStack_518;
        StageStr GStack_228;
        CharacterTableStr GStack_130;
        int iStack_74;

        this.PNEMAOGMCHC = JALOEOJMAMF;
        pTVar4 = TableManager.Instance;
        pGVar5 = GameInfo.Instance;
        var auStack_3a0 = pGVar5.CurrentStage;
        GStack_228 = auStack_3a0;
        GVar13 = pTVar4.GetPlacementTable(GStack_228, JALOEOJMAMF);
        this_02 = GVar13.mCharacterPlacementList;
        if ((this_02) != (null))
        {
            uVar8 = 0;
            while (true)
            {
                iVar2 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar2) <= (uVar8))
                {
                    break;
                }
                uVar11 = 0;
                while (true)
                {
                    iVar2 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar2) <= (uVar11))
                    {
                        break;
                    }
                    pUVar10 = this.JMNKMOMEJIJ;
                    BGPFPBHEKJL = pUVar10[uVar8, uVar11].gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                    uVar11 = (uVar11) + (1);
                }
                uVar8 = (uVar8) + (1);
            }
            iVar3 = this_02.Count;
            pGVar5 = GameInfo.Instance;
            auStack_3a0 = pGVar5.CurrentStage;
            if ((auStack_3a0.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
            {
                this_00 = WaveManager.Instance;
                iVar3 = this_00.GetAppearBattlePawnCount();
            }
            //Vector2.zero;
            if ((iVar3) < (1))
            {
                iStack_74 = 0;
            }
            else
            {
                iVar9 = 0;
                do
                {
                    var auStack_3a0_00 = this_02[iVar9];
                    fVar1 = auStack_3a0_00.mStartPositionX;
                    GStack_518 = this_02[iVar9];
                    pUVar10 = this.JMNKMOMEJIJ;
                    this_04 = pUVar10[(int)fVar1, (int)GStack_518.mStartPositionY];
                    GStack_690 = this_02[iVar9];
                    GStack_808 = GStack_690;
                    this_04.SetData(GStack_808, this.TurnOnRange, true);
                    iVar9 = (iVar9) + (1);
                } while ((iVar3) != (iVar9));
                iStack_74 = 0;
                if ((0) < (iVar3))
                {
                    iVar9 = 0;
                    do
                    {
                        pTVar4 = TableManager.Instance;
                        var auStack_3a0_00 = this_02[iVar9];
                        var GStack_518_00 = pTVar4.GetCharacterTable(auStack_3a0_00.mCharacterTableID);
                        GStack_130 = GStack_518_00;
                        var uVar7 = Inlined.FUN_01a25b94(GStack_130);
                        if (!uVar7)
                        {
                            iStack_74 = (iStack_74) + (1);
                        }
                        iVar9 = (iVar9) + (1);
                    } while ((iVar3) != (iVar9));
                }
            }
            this_03 = this.AMMEJJHOBBK;
            var method_00 = Inlined.FUN_024e61d4(iStack_74);
            this_03.text = method_00;
            this.CheckAttackRange();
            this.TurnOffRange();
        }
        return;
    }

    public void StartBattle(bool JLKOEHCCOLN)
    {
        bool bVar1;
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;

        var pMVar2 = this.GetArrangedChars_WithOutNexus();
        bVar1 = this.IsValidStart(pMVar2, JLKOEHCCOLN);
        if (!(bVar1))
        {
            return;
        }
        pMVar2 = this.GetArrangedChars_WithOutNexus();
        bVar1 = this.IsSatisfiedLeaderSkill(pMVar2);
        if (bVar1)
        {
            this.InnerStartBattle();
            return;
        }
        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("battleready0062");
        this_00.ShowYesNo(NIALLLEJJJA, string.Empty, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
        {
            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
            {
                this.InnerStartBattle();
                return;
            }
            return;
        });
        return;
    }

    public void TurnOnRange(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        IEnumerator routine;
        Coroutine pCVar1;
        Vector2 POPOPJDMDDO_00;

        if ((this.CELHOLKNMOJ) != (null))
        {
            this.StopCoroutine(this.CELHOLKNMOJ);
        }
        POPOPJDMDDO_00 = POPOPJDMDDO;
        routine = this.StartTurnOnRange(ALDBJDMLJFN, POPOPJDMDDO_00, NJCBOPDJKFA);
        pCVar1 = this.StartCoroutine(routine);
        this.CELHOLKNMOJ = pCVar1;
        return;
    }

    public void ArrangeAuto(List<CharacterObj> IAJBENMNGCK, List<UI_Ready_Arrangement_Slot_MyCharacter> IGPONAPIKKK, List<UI_Ready_Arrangement_Slot_Enemy> AIGAKCIDPHD)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar4;
        List<Vector2> this_00;
        UI_Ready_Arrangement_Slot_Enemy this_01;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter this_02;
        int index_00;
        int index_01;
        Vector2 rhs;
        Vector2 VVar5;
        int iStack_214;
        int iStack_208;
        CharacterObj GStack_200;
        CharacterObj GStack_140;

        iStack_214 = 0;
        do
        {
            iVar3 = IAJBENMNGCK.Count;
            if ((iVar3) <= (iStack_214))
            {
                return;
            }
            index_00 = 0;
            this_02 = null;
            iStack_208 = 0;
            while (true)
            {
                iVar3 = IGPONAPIKKK.Count;
                if ((iVar3) <= (index_00))
                {
                    break;
                }
                GStack_140 = IAJBENMNGCK[iStack_214];
                iVar3 = GStack_140.mID;
                pUVar4 = IGPONAPIKKK[index_00];
                VVar5 = pUVar4.V2Position;
                this_00 = this.GetAttackRanges(iVar3, VVar5, EDIRECTION.DIRECTION_UP);
                pUVar4 = IGPONAPIKKK[index_00];
                iVar2 = pUVar4.mAttackableValue;
                index_01 = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index_01))
                    {
                        break;
                    }
                    index = 0;
                    while (true)
                    {
                        iVar3 = AIGAKCIDPHD.Count;
                        if ((iVar3) <= (index))
                        {
                            break;
                        }
                        this_01 = AIGAKCIDPHD[index];
                        VVar5 = this_01.V2Position;
                        rhs = this_00[index_01];
                        bVar1 = VVar5 == rhs;
                        iVar2 = (iVar2) + (bVar1 ? 1 : 0);
                        index = (index) + (1);
                    }
                    index_01 = (index_01) + (1);
                }
                if (((iStack_208) == (0)) || ((iStack_208) < (iVar2)))
                {
                    this_02 = IGPONAPIKKK[index_00];
                    iStack_208 = iVar2;
                }
                index_00 = (index_00) + (1);
            }
            GStack_140 = IAJBENMNGCK[iStack_214];
            VVar5 = this_02.V2Position;
            GStack_200 = GStack_140;
            this.ArrangeCharacter(GStack_200, VVar5);
            IGPONAPIKKK.Remove(this_02);
            iStack_214 = (iStack_214) + (1);
        } while (true);
    }

    public List<UI_Ready_Arrangement_Slot_Enemy> GetEnemySlots()
    {
        CharacterPlacementTableStr pGVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_Enemy> this_00;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar8;
        int uVar10;
        int uVar11;

        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.JMNKMOMEJIJ.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            while (true)
            {
                iVar2 = this.JMNKMOMEJIJ.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.JMNKMOMEJIJ;
                pGVar1 = pUVar8[uVar10, uVar11].EnemyTable;
                var uVar6 = pGVar1.Equals(new CharacterPlacementTableStr());
                if (!uVar6)
                {
                    pUVar8 = this.JMNKMOMEJIJ;
                    this_00.Add(pUVar8[uVar10, uVar11]);
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public List<Vector2> GetAttackRanges(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        int LILCPCEJMAP;
        TableManager this_00;
        GameInfo this_01;
        List<Vector2> pLVar1;
        Vector2 VStack_270;
        StageStr GStack_268;
        RoundTableStr GStack_170;
        StageStr GStack_148;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_148 = this_01.CurrentStage;
        LILCPCEJMAP = this.PNEMAOGMCHC;
        GStack_268 = GStack_148;
        GStack_170 = this_00.GetRoundTable(GStack_268, LILCPCEJMAP);
        VStack_270 = new(POPOPJDMDDO.x, POPOPJDMDDO.y);
        pLVar1 = this.GetEnemyPos(NJCBOPDJKFA);
        pLVar1 = UIUtilityClass.CalculateMoveRange(ALDBJDMLJFN, VStack_270, NJCBOPDJKFA, GStack_170.mMapTableID, pLVar1);
        return pLVar1;
    }

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetValidCharSlots()
    {
        bool bVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;
        CharacterObj GStack_1e0;

        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            var lVar12 = uVar10;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar12, uVar11];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_1e0 = pUVar8[lVar12, uVar11].mCharObj;
                    var auStack_120 = GStack_1e0;
                    var uVar6 = auStack_120.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        this_00.Add(pUVar8[lVar12, uVar11]);
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void ArrangeCharacter(CharacterObj AOAMHCAMHJI, Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;

        var auStack_2a0 = AOAMHCAMHJI;
        var GStack_120 = auStack_2a0;
        this_00 = this.GetArrangedSlot(GStack_120);
        pUVar8 = this.MHDLOBAJGLM;
        this_01 = pUVar8[(int)POPOPJDMDDO.x, (int)POPOPJDMDDO.y];
        bVar1 = this_00 != null;
        if (bVar1)
        {
            GStack_120 = this_01.mCharObj;
            var GStack_360 = GStack_120;
            this_00.SetCharacter(GStack_360);
        }
        else
        {
            GStack_120 = this_01.mCharObj;
            var auStack_1e0_00 = GStack_120;
            var GStack_420_00 = this.mLeader0;
            var auStack_4e0 = GStack_420_00;
            var uVar5_00 = auStack_1e0_00.Equals(auStack_4e0);
            if (uVar5_00)
            {
                var auStack_5a0 = AOAMHCAMHJI;
                GStack_120 = auStack_5a0;
                this.SetLeader(GStack_120);
            }
        }
        GStack_120 = AOAMHCAMHJI;
        var GStack_660 = GStack_120;
        this_01.SetCharacter(GStack_660);
        var GStack_420 = this.mLeader0;
        var auStack_1e0 = GStack_420;
        var uVar5 = auStack_1e0.Equals(new CharacterObj());
        if (uVar5)
        {
            var auStack_720 = AOAMHCAMHJI;
            GStack_120 = auStack_720;
            this.SetLeader(GStack_120);
        }
        this.UpdateArrangedLeader();
        this.CheckAttackRange();
        return;
    }

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetSortedSlotsByValue()
    {
        float fVar1;
        float fVar2;
        bool bVar3;
        int iVar4;
        TableManager this_00;
        GameInfo this_01;
        List<Vector2> this_02;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_03;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar6;
        List<CharacterPlacementTableStr> this_04;
        int iVar8;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar9;
        int uVar10;
        int uVar11;
        int index;
        PlacementTableStr GVar14;
        Vector2 VVar15;
        Vector2 VVar16;
        CharacterPlacementTableStr GStack_5e0;
        CharacterPlacementTableStr GStack_468;
        CharacterPlacementTableStr GStack_2f0;
        StageStr GStack_178;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        var GStack_2f0_00 = this_01.CurrentStage;
        iVar4 = this.PNEMAOGMCHC;
        GStack_178 = GStack_2f0_00;
        GVar14 = this_00.GetPlacementTable(GStack_178, iVar4);
        this_04 = GVar14.mCharacterPlacementList;
        uVar10 = 0;
        while (true)
        {
            iVar4 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar4) <= (uVar10))
            {
                break;
            }
            uVar11 = 0;
            while (true)
            {
                iVar4 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar4) <= (uVar11))
                {
                    break;
                }
                pUVar9 = this.MHDLOBAJGLM;
                pUVar6 = pUVar9[uVar10, uVar11];
                bVar3 = pUVar6 != null;
                if (bVar3)
                {
                    pUVar6.mAttackableValue = 0;
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        }
        if ((this_04) != (null))
        {
            //Vector2.zero;
            iVar4 = this_04.Count;
            if ((0) < (iVar4))
            {
                iVar8 = 0;
                do
                {
                    GStack_2f0 = this_04[iVar8];
                    fVar2 = GStack_2f0.mStartPositionX;
                    GStack_468 = this_04[iVar8];
                    fVar1 = GStack_468.mStartPositionY;
                    GStack_5e0 = this_04[iVar8];
                    VVar15.y = fVar1;
                    VVar15.x = fVar2;
                    this_02 = this.GetAttackRanges(GStack_5e0.mCharacterTableID, VVar15, EDIRECTION.DIRECTION_DOWN);
                    index = 0;
                    while (true)
                    {
                        iVar4 = this_02.Count;
                        if ((iVar4) <= (index))
                        {
                            break;
                        }
                        pUVar9 = this.MHDLOBAJGLM;
                        VVar15 = this_02[index];
                        VVar16 = this_02[index];
                        pUVar6 = pUVar9[(int)VVar15.x, (int)VVar16.y];
                        bVar3 = pUVar6 != null;
                        if (bVar3)
                        {
                            iVar4 = pUVar6.mAttackableValue;
                            pUVar6.mAttackableValue = (iVar4) + (-(1));
                        }
                        index = (index) + (1);
                    }
                    iVar8 = (iVar8) + (1);
                    iVar4 = this_04.Count;
                } while ((iVar8) < (iVar4));
            }
        }
        this_03 = new();
        uVar10 = 0;
        do
        {
            iVar4 = this.MHDLOBAJGLM.GetLength(1);
            if ((iVar4) <= (uVar10))
            {
                this_03.Sort((UI_Ready_Arrangement_Slot_MyCharacter FOHLMBBGHJM, UI_Ready_Arrangement_Slot_MyCharacter LHFMFAOOPCM) =>
                {
                    int iVar1;
                    int iStack_24;
                    iStack_24 = 0;
                    iStack_24 = LHFMFAOOPCM.mAttackableValue;
                    iVar1 = FOHLMBBGHJM.mAttackableValue;
                    iVar1 = Inlined.FUN_024e6118(iStack_24, iVar1);
                    return iVar1;
                });
                iVar8 = 0;
                while (true)
                {
                    iVar4 = this_03.Count;
                    if ((iVar4) <= (iVar8))
                    {
                        return this_03;
                    }
                    pUVar6 = this_03[iVar8];
                    if ((pUVar6) == (null))
                    {
                        break;
                    }
                    VVar16 = pUVar6.V2Position;
                    VVar15 = this.CIOAEABELPA;
                    bVar3 = VVar16 == VVar15;
                    if (bVar3)
                    {
                        if ((this_03) != (null))
                        {
                            this_03.RemoveAt(iVar8);
                            return this_03;
                        }
                    }
                    iVar8 = (iVar8) + (1);
                }
            }
            uVar11 = 0;
            while (true)
            {
                iVar4 = this.MHDLOBAJGLM.GetLength(0);
                if ((iVar4) <= (uVar11))
                {
                    break;
                }
                pUVar9 = this.MHDLOBAJGLM;
                pUVar6 = pUVar9[uVar11, uVar10];
                bVar3 = pUVar6 != null;
                if (bVar3)
                {
                    pUVar9 = this.MHDLOBAJGLM;
                    this_03.Add(pUVar9[uVar11, uVar10]);
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void SetSelectLeaderState()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar5;
        int uVar6;
        CharacterObj GStack_120;

        uVar5 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar5))
            {
                return;
            }
            uVar6 = 0;
            var lVar7 = uVar5;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar6))
                {
                    break;
                }
                pUVar4 = this.MHDLOBAJGLM;
                x = pUVar4[lVar7, uVar6];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    GStack_120 = pUVar4[lVar7, uVar6].mCharObj;
                    if ((GStack_120.mChar_type) == (0))
                    {
                        pUVar4 = this.MHDLOBAJGLM;
                        pUVar4[lVar7, uVar6].SetState(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER);
                    }
                }
                uVar6 = (uVar6) + (1);
            }
            uVar5 = (uVar5) + (1);
        } while (true);
    }

    public IEnumerator StartTurnOnRange(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, EDIRECTION NJCBOPDJKFA)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        EDIRECTION eDirection = NJCBOPDJKFA;
        Vector2 v2Position = POPOPJDMDDO;
        int nID = ALDBJDMLJFN;

        int uVar1;
        int uVar2;
        int iVar3;
        List<Vector2> this_00;
        GameObject[,] pGVar5;
        UI_Ready_Pvp this_01;
        int index;
        GameObject BGPFPBHEKJL;
        Vector2 VVar10;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01.TurnOffRange();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_01.TurnOffRange();
                this_00 = this_01.GetAttackRanges(nID, v2Position, eDirection);
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        HNDLHAEMIJF = this_01.PIKLMHLNAIN;
                        DKPPOLODFOJ = 1;
                        goto _continue;
                    }
                    pGVar5 = this_01.GJGLNHFEMCC;
                    if ((this_00) == (null))
                    {
                        break;
                    }
                    VVar10 = this_00[index];
                    uVar1 = Mathf.FloorToInt(VVar10.x);
                    VVar10 = this_00[index];
                    uVar2 = Mathf.FloorToInt(VVar10.y);
                    BGPFPBHEKJL = pGVar5[uVar1, uVar2];
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    index = (index) + (1);
                }
            }
            yield break;
        _continue:
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void InnerStartBattle()
    {
        List<PvPBattleCharacterInfoStr> this_00;
        bool bVar1;
        EPVP_STATE GVar2;
        int iVar3;
        UserInfo pUVar4;
        List<ArrangedChar> AOKBDPHONBO;
        PvPManager pPVar5;
        UPSceneManager this_01;
        List<CharacterObj> pLVar6;
        List<int> pLVar7;
        NetworkManager this_02;
        GameInfo pGVar8;
        List<int> this_05;
        UI_Ready_Arrangement_Slot_MyCharacter[,] NHEKCHJJJHP;
        int iVar11;
        FriendRepresentativeObj GStack_480;
        StageStr GStack_368;
        CharacterObj GStack_120;

        pUVar4 = UserInfo.Instance;
        NHEKCHJJJHP = this.MHDLOBAJGLM;
        var auStack_270 = this.mLeader0;
        GStack_120 = auStack_270;
        AOKBDPHONBO = this.GetArrangedInfo(NHEKCHJJJHP, GStack_120);
        pUVar4.SaveArrangedChar(AOKBDPHONBO);
        pPVar5 = PvPManager.Instance;
        GVar2 = pPVar5.mPvpState;
        if ((GVar2) == (EPVP_STATE.FRIEND))
        {
            this.EnableBlock(true);
            this_01 = UPSceneManager.Instance;
            if ((this_01) != (null))
            {
                this_01.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                return;
            }
        }
        pPVar5 = PvPManager.Instance;
        GVar2 = pPVar5.mPvpState;
        if ((GVar2) == (EPVP_STATE.REVENGE))
        {
            pPVar5 = PvPManager.Instance;
            bVar1 = pPVar5.IsSeason();
            if (!(bVar1))
            {
                pPVar5 = PvPManager.Instance;
                pPVar5.ShowIsNotSeason(null);
                return;
            }
            pLVar6 = this.GetArrangedChars_WithOutNexus();
            pLVar7 = new();
            iVar11 = 0;
            while (true)
            {
                iVar3 = pLVar6.Count;
                if ((iVar3) <= (iVar11))
                {
                    break;
                }
                auStack_270 = pLVar6[iVar11];
                pLVar7.Add(auStack_270.mUID);
                iVar11 = (iVar11) + (1);
            }
            this_02 = NetworkManager.Instance;
            pPVar5 = PvPManager.Instance;
            iVar3 = pPVar5.mDefense_idx;
            var this_03 = new HttpData_StartRevengeBattle(iVar3, pLVar7);
            this_02.SendPacket(this_03, (Dictionary<string, object> IHDIMAPMCNH) =>
            {
                bool bVar2;
                Dictionary<string, object> GDCDAPAAKAG;
                PvPManager pPVar3;
                UPSceneManager this_00;
                
                this.NMDGLPBHGNO.enabled = false;
                bVar2 = IHDIMAPMCNH.ContainsKey("battle_defense_log_obj");
                if (bVar2)
                {
                    GDCDAPAAKAG = IHDIMAPMCNH["battle_defense_log_obj"] as Dictionary<string, object>;
                    var GStack_1f0 = ServerObjectParser.ParseBattleDefenseLogObj(GDCDAPAAKAG);
                    pPVar3 = PvPManager.Instance;
                    var auStack_340 = pPVar3.mSelectedEnemyBattleList;
                    var uStack_60 = auStack_340;
                    pPVar3 = PvPManager.Instance;
                    var uStack_360 = uStack_60;
                    var auStack_5f0 = uStack_360;
                    pPVar3.SetPvpInfo(auStack_5f0, 0);
                }
                this.EnableBlock(true);
                this_00 = UPSceneManager.Instance;
                if ((this_00) != (null))
                {
                    this_00.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                    return;
                }
            }, true);
        }
        else
        {
            pGVar8 = GameInfo.Instance;
            var auStack_270_00 = pGVar8.CurrentStage;
            if ((auStack_270_00.mStage_type) == ESTAGE_TYPE.PVP_STAGE)
            {
                pPVar5 = PvPManager.Instance;
                bVar1 = pPVar5.IsSeason();
                if (!(bVar1))
                {
                    pPVar5 = PvPManager.Instance;
                    pPVar5.ShowIsNotSeason(this.ClickBack);
                    return;
                }
                pLVar7 = new();
                pLVar6 = this.GetArrangedChars_WithOutNexus();
                iVar11 = 0;
                while (true)
                {
                    iVar3 = pLVar6.Count;
                    if ((iVar3) <= (iVar11))
                    {
                        break;
                    }
                    auStack_270 = pLVar6[iVar11];
                    pLVar7.Add(auStack_270.mUID);
                    iVar11 = (iVar11) + (1);
                }
                this_05 = new();
                pPVar5 = PvPManager.Instance;
                var auStack_270_01 = pPVar5.mSelectedEnemyBattleList;
                this_00 = auStack_270_01.mCharacterInfos;
                iVar11 = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (iVar11))
                    {
                        break;
                    }
                    var auStack_270_02 = this_00[iVar11];
                    this_05.Add(auStack_270_02.mCharObj.mUID);
                    iVar11 = (iVar11) + (1);
                }
                this_02 = NetworkManager.Instance;
                pPVar5 = PvPManager.Instance;
                auStack_270_01 = pPVar5.mSelectedEnemyBattleList;
                var this_03 = new HttpData_StartBattleRank(auStack_270_01.mUser_id, pLVar7, this_05);
                this_02.SendPacket(this_03, (Dictionary<string, object> IHDIMAPMCNH) =>
                {
                    List<EquipmentObj> this_00;
                    bool bVar3;
                    int iVar4;
                    GameInfo pGVar5;
                    PvPManager this_01;
                    Dictionary<int, List<int>> this_02;
                    Dictionary<string, object> this_03;
                    string key;
                    List<object> this_04;
                    Dictionary<string, object> GDCDAPAAKAG;
                    TableManager pTVar7;
                    int index;
                    int iVar8;

                    bVar3 = this.DDMHDIPLILH.activeSelf;
                    if (bVar3)
                    {
                        bVar3 = this.JAEIFIPOKPP.value;
                        if (!(bVar3))
                        {
                            bVar3 = UIUtilityClass.IsValidPvpSeriesBattle();
                            if (bVar3)
                            {
                                pGVar5 = GameInfo.Instance;
                                pGVar5.TurnOffPvpSeriesBattle();
                            }
                        }
                        else
                        {
                            pGVar5 = GameInfo.Instance;
                            bVar3 = pGVar5.IsPlayingPvpSeriesBattle();
                            if (!(bVar3))
                            {
                                pGVar5 = GameInfo.Instance;
                                pGVar5.StartPvpSeriesBattle();
                            }
                        }
                    }
                    else
                    {
                        bVar3 = UIUtilityClass.IsValidPvpSeriesBattle();
                        if (bVar3)
                        {
                            pGVar5 = GameInfo.Instance;
                            pGVar5.TurnOffPvpSeriesBattle();
                        }
                    }
                    this_01 = PvPManager.Instance;
                    var auStack_558 = this_01.mSelectedEnemyBattleList;
                    var uStack_a0 = auStack_558;
                    bVar3 = IHDIMAPMCNH.ContainsKey("defense_char_equipment_list");
                    if (bVar3)
                    {
                        this_02 = ServerObjectParser.CharGroupIDDirectionSetting(IHDIMAPMCNH);
                        this_03 = IHDIMAPMCNH["defense_char_equipment_list"] as Dictionary<string, object>;
                        index = 0;
                        while (true)
                        {
                            iVar4 = auStack_558.mCharacterInfos.Count;
                            if ((iVar4) <= (index))
                            {
                                break;
                            }
                            var auStack_558_00 = auStack_558.mCharacterInfos[index];
                            var auStack_3c0 = auStack_558_00;
                            key = Inlined.FUN_024e61d4(auStack_3c0.mCharObj.mUID);
                            this_04 = this_03[key] as List<object>;
                            iVar8 = 0;
                            while (true)
                            {
                                iVar4 = this_04.Count;
                                if ((iVar4) <= (iVar8))
                                {
                                    break;
                                }
                                GDCDAPAAKAG = this_04[iVar8] as Dictionary<string, object>;
                                var auStack_610_00 = ServerObjectParser.ParseEquipmentObj(GDCDAPAAKAG);
                                var auStack_408 = auStack_610_00;
                                auStack_558_00 = auStack_558.mCharacterInfos[index];
                                this_00 = auStack_558_00.mEquipments;
                                var auStack_5a0 = auStack_408;
                                var auStack_708_01 = auStack_5a0;
                                this_00.Add(auStack_708_01);
                                iVar8 = (iVar8) + (1);
                            }
                            auStack_558_00 = auStack_558.mCharacterInfos[index];
                            pTVar7 = TableManager.Instance;
                            var VVar6_00 = auStack_558_00.mCharObj.mDirectionList;
                            var auStack_708 = pTVar7.GetCharacterTable(auStack_558_00.mCharObj.mID);
                            iVar8 = auStack_708.mCharacterGroupUID;
                            bVar3 = this_02.ContainsKey(iVar8);
                            if (bVar3)
                            {
                                VVar6_00 = this_02[iVar8];
                            }
                            auStack_558_00.mCharObj.mDirectionList = VVar6_00;
                            auStack_558.mCharacterInfos[index] = auStack_558_00;
                            index = (index) + (1);
                        }
                    }
                    pTVar7 = TableManager.Instance;
                    pGVar5 = GameInfo.Instance;
                    var auStack_708_00 = pGVar5.CurrentStage;
                    var auStack_610 = uStack_a0;
                    var GStack_800 = auStack_708_00;
                    var auStack_950 = auStack_610;
                    pTVar7.SetPlacementTableForPvP(GStack_800, auStack_950);
                    if ((this.NMDGLPBHGNO) != (null))
                    {
                        this.NMDGLPBHGNO.enabled = false;
                        this.EnableBlock(true);
                        UPSceneManager.Instance.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                        return;
                    }
                }, true);
            }
            else
            {
                pLVar7 = new();
                pLVar6 = this.GetArrangedChars_WithOutNexus();
                iVar11 = 0;
                while (true)
                {
                    iVar3 = pLVar6.Count;
                    if ((iVar3) <= (iVar11))
                    {
                        break;
                    }
                    auStack_270 = pLVar6[iVar11];
                    pLVar7.Add(auStack_270.mUID);
                    iVar11 = (iVar11) + (1);
                }
                this_02 = NetworkManager.Instance;
                pGVar8 = GameInfo.Instance;
                GStack_368 = pGVar8.CurrentStage;
                pUVar4 = UserInfo.Instance;
                var auStack_270_01 = pUVar4.mFriendRepObj;
                pUVar4 = UserInfo.Instance;
                GStack_480 = pUVar4.mFriendRepObj;
                var this_03 = new HttpData_StartDungeon(GStack_368.mID, auStack_270_01.mUser_id, GStack_480.mCharObj.mUID, pLVar7);
                this_02.SendPacket(this_03, (Dictionary<string, object> IHDIMAPMCNH) =>
                {
                    GameInfo this_00;
                    Dictionary<string, object> HHHAAPFAKPI;
                    UIManager this_01;
                    UPSceneManager this_02;

                    this.NMDGLPBHGNO.enabled = false;
                    this_00 = GameInfo.Instance;
                    HHHAAPFAKPI = IHDIMAPMCNH["dungeon_stage_info"] as Dictionary<string, object>;
                    this_00.UpdateClearedStage(HHHAAPFAKPI);
                    this_01 = UIManager.Instance;
                    this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    this.EnableBlock(true);
                    this_02 = UPSceneManager.Instance;
                    if ((this_02) != (null))
                    {
                        this_02.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                        return;
                    }
                }, true);
            }
        }
        return;
    }

    public List<Vector2> GetEnemyPos(GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        float fVar1;
        bool bVar2;
        int iVar3;
        List<Vector2> this_00;
        TableManager this_01;
        GameInfo this_02;
        List<CharacterPlacementTableStr> this_03;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar9;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar11;
        int uVar12;
        PlacementTableStr GVar14;
        Vector2 VVar15;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;

        this_00 = new();
        if ((NJCBOPDJKFA) == (EDIRECTION.DIRECTION_UP))
        {
            this_01 = TableManager.Instance;
            this_02 = GameInfo.Instance;
            var GStack_3a0_00 = this_02.CurrentStage;
            iVar3 = this.PNEMAOGMCHC;
            GStack_228 = GStack_3a0_00;
            GVar14 = this_01.GetPlacementTable(GStack_228, iVar3);
            this_03 = GVar14.mCharacterPlacementList;
            //Vector2.zero;
            index = 0;
            while (true)
            {
                iVar3 = this_03.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                GStack_3a0 = this_03[index];
                fVar1 = GStack_3a0.mStartPositionX;
                GStack_518 = this_03[index];
                VVar15.y = GStack_518.mStartPositionY;
                VVar15.x = fVar1;
                this_00.Add(VVar15);
                index = (index) + (1);
            }
        }
        else
        {
            uVar11 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(0);
                if ((iVar3) <= (uVar11))
                {
                    break;
                }
                uVar12 = 0;
                var lVar13 = uVar11;
                while (true)
                {
                    iVar3 = this.MHDLOBAJGLM.GetLength(1);
                    if ((iVar3) <= (uVar12))
                    {
                        break;
                    }
                    pUVar9 = this.MHDLOBAJGLM;
                    x = pUVar9[lVar13, uVar12];
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        pUVar9 = this.MHDLOBAJGLM;
                        var GStack_3a0_00 = pUVar9[lVar13, uVar12].mCharObj;
                        var auStack_130 = GStack_3a0_00;
                        var uVar7 = auStack_130.Equals(new CharacterObj());
                        if (!uVar7)
                        {
                            pUVar9 = this.MHDLOBAJGLM;
                            VVar15 = pUVar9[lVar13, uVar12].V2Position;
                            this_00.Add(VVar15);
                        }
                    }
                    uVar12 = (uVar12) + (1);
                }
                uVar11 = (uVar11) + (1);
            }
        }
        return this_00;
    }

    public void LoadDeckSetting(List<BattleDeckObj> HFINEAOMDHN)
    {
        int KLNBJIGCNCJ;
        float fVar1;
        bool bVar2;
        int iVar3;
        UserInfo this_00;
        TableManager this_01;
        TableManager this_02;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar6;
        UI_Ready_Arrangement_Slot_MyCharacter this_03;

        this.DoReleaseAll();
        index = 0;
        do
        {
            iVar3 = HFINEAOMDHN.Count;
            if ((iVar3) <= (index))
            {
                this.SetNormalState();
                return;
            }
            var auStack_130 = HFINEAOMDHN[index];
            if ((auStack_130.mType) != EPvPCharacterType.NEXUS)
            {
                this_00 = UserInfo.Instance;
                var GStack_200 = HFINEAOMDHN[index];
                var auStack_130_00 = this_00.GetCharObj(GStack_200.mCharUID);
                KLNBJIGCNCJ = auStack_130_00.mID;
                iVar3 = auStack_130_00.mUID;
                if ((KLNBJIGCNCJ) != (0))
                {
                    this_01 = TableManager.Instance;
                    this_02 = TableManager.Instance;
                    var auStack_130_01 = this_02.GetCharacterTable(KLNBJIGCNCJ);
                    bVar2 = this_01.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_130_01.mCharacterGroupUID);
                    if (!(bVar2))
                    {
                        pUVar6 = this.MHDLOBAJGLM;
                        auStack_130 = HFINEAOMDHN[index];
                        fVar1 = auStack_130.mLocation.x;
                        GStack_200 = HFINEAOMDHN[index];
                        this_03 = pUVar6[(int)fVar1, (int)GStack_200.mLocation.y];
                        bVar2 = this_03 != null;
                        if (bVar2)
                        {
                            var auStack_2c0 = auStack_130_00;
                            this_03.SetCharacter(auStack_2c0);
                            GStack_200 = HFINEAOMDHN[index];
                            this_03.SetLeader((GStack_200.mIsLeader) != (false));
                            var GStack_2d8 = HFINEAOMDHN[index];
                            if ((GStack_2d8.mIsLeader) != (false))
                            {
                                this.SetLeader(auStack_130_00);
                            }
                        }
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }
}