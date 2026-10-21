using System;
using System.Collections;
using System.Collections.Generic;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

[CanBack]
public class UI_Result_Rival : Base_UI_Result
{
    private UIPlayTween KBAIKKALGIM; // 0x88
    private ParticleSystem[] GLODAFGNEEK; // 0x90
    private Info PHMAMCCLJGI; // 0x98
    private Info MPFDOFICBHK; // 0xC0
    private UILabel ELCLEEAKBDP; // 0xE8
    private UILabel FCDIOPONOKN; // 0xF0
    private UIButton PGDINMDGFLL; // 0xF8

    public struct Info
    {
        public UILabel mLbLevel; // 0x00
        public UILabel mLbName; // 0x08
        public GameObject mGoWin; // 0x10
        public GameObject mGoLose; // 0x18
        public Char[] mChars; // 0x20
    }

    public struct Char
    {
        public UISprite mSpChar; // 0x00
        public UISprite mSpRange; // 0x08
        public UILabel mLbLevel; // 0x10
        public UISprite[] mSpGrades; // 0x18
        public GameObject mGo; // 0x20
        public GameObject mGoLegendFrame; // 0x28
    }

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        ParticleSystem[] pSVar3;
        UISprite pUVar5;
        ParticleSystem[] pPVar6;
        int uVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Player/Base/Win/Add_win");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Enemy/Base/Win/Add_win");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Flag/Result/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Player/Base/Lose");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Enemy/Base/Lose");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Player/Base/Win");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Enemy/Base/Win");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Vs");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        pSVar3 = this.GetComponentsInChildren<ParticleSystem>(true);
        uVar7 = 0;
        this.GLODAFGNEEK = pSVar3;
        while (true)
        {
            if ((pSVar3.Length) <= (uVar7))
            {
                break;
            }
            pPVar6 = this.GLODAFGNEEK;
            pPVar6[uVar7].playOnAwake = false;
            pSVar3 = this.GLODAFGNEEK;
            uVar7 = (uVar7) + (1);
        }
        this.InitButtons();
        this.InitInfo();
        this.InitRewardPoint();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Background");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.KHMNBGHIMDF = pUVar5;
        return;
    }

    public void InitRewardPoint()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager this_00;
        string LNENGBAHBKI;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Reward/Label_Reward");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("battleresult_0039");
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Reward/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.ELCLEEAKBDP = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Reward/Label_Moon");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.FCDIOPONOKN = pUVar2;
        return;
    }

    public void InitInfo()
    {
        Transform pTVar1;
        Transform pUVar2;
        Info UStack_70;
        Info UStack_48;

        pTVar1 = this.transform;
        pUVar2 = pTVar1.Find("Root/Group_Vs_Player");
        UStack_48 = this.GetInfo(pUVar2);
        this.PHMAMCCLJGI.mChars = UStack_48.mChars;
        this.PHMAMCCLJGI.mGoLose = UStack_48.mGoLose;
        this.PHMAMCCLJGI.mGoWin = UStack_48.mGoWin;
        this.PHMAMCCLJGI.mLbName = UStack_48.mLbName;
        this.PHMAMCCLJGI.mLbLevel = UStack_48.mLbLevel;
        pTVar1 = this.transform;
        pUVar2 = pTVar1.Find("Root/Group_Vs_Enemy");
        UStack_70 = this.GetInfo(pUVar2);
        this.MPFDOFICBHK.mChars = UStack_70.mChars;
        this.MPFDOFICBHK.mGoLose = UStack_70.mGoLose;
        this.MPFDOFICBHK.mGoWin = UStack_70.mGoWin;
        this.MPFDOFICBHK.mLbName = UStack_70.mLbName;
        this.MPFDOFICBHK.mLbLevel = UStack_70.mLbLevel;
        return;
    }

    public void InitButtons()
    {
        Transform pTVar1;
        UIButton this_00;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        TweenAlpha[] pTVar5;
        UIButton pUVar7;
        List<EventDelegate> pLVar9;
        TweenAlpha pTVar11;
        int uVar13;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Exit");
        this_00 = pTVar1.GetComponent<UIButton>();
        pLVar9 = this_00.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            ActionPack HOEKIKJFBFP;
            GameInfo this_00;
            ActionPack TStack_128;
            StageStr GStack_118;

            this_00 = GameInfo.Instance;
            GStack_118 = this_00.CurrentStage;
            TStack_128 = new();
            Inlined.FUN_01c238e4(ref TStack_128, Goto.Type.StageNotReady, GStack_118.mID, 0);
            HOEKIKJFBFP.mValue2 = TStack_128.mValue2;
            HOEKIKJFBFP.mType = TStack_128.mType;
            HOEKIKJFBFP.mValue1 = TStack_128.mValue1;
            UIUtilityClass.GotoScene(HOEKIKJFBFP, true, false, ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        });
        this_00.CacheDefaultColor();
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleresult_0033");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Exit/Background");
        pTVar5 = pTVar1.GetComponents<TweenAlpha>();
        uVar13 = 0;
        while (true)
        {
            if ((pTVar5.Length) <= (uVar13))
            {
                break;
            }
            pTVar11 = pTVar5[uVar13];
            if ((pTVar11.duration) != (0.0))
            {
                pTVar11 = pTVar5[uVar13];
                pLVar9 = pTVar11.onFinished;
                EventDelegate.Set(pLVar9, this.OnFxFinished);
            }
            uVar13 = (uVar13) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Regame");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        this.PGDINMDGFLL = pUVar7;
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            ActionPack HOEKIKJFBFP;
            GameInfo this_00;
            ActionPack TStack_128;
            StageStr GStack_118;

            this_00 = GameInfo.Instance;
            GStack_118 = this_00.CurrentStage;
            TStack_128 = new();
            Inlined.FUN_01c238e4(ref TStack_128, Goto.Type.StageReady, GStack_118.mID, 0);
            HOEKIKJFBFP.mValue2 = TStack_128.mValue2;
            HOEKIKJFBFP.mType = TStack_128.mType;
            HOEKIKJFBFP.mValue1 = TStack_128.mValue1;
            UIUtilityClass.GotoScene(HOEKIKJFBFP, true, false, ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        });
        this.PGDINMDGFLL.CacheDefaultColor();
        pTVar1 = this.PGDINMDGFLL.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleresult_0108");
        pUVar2.text = pSVar4;
        return;
    }

    public void Show(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        GameObject pGVar2;
        UIManager pUVar3;
        IEnumerator routine;
        Dictionary<string, object> GDCDAPAAKAG_00;

        pGVar2 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pUVar3 = UIManager.Instance;
        GDCDAPAAKAG_00 = null;
        bVar1 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        if (bVar1)
        {
            pUVar3 = UIManager.Instance;
            GDCDAPAAKAG_00 = null;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        }
        this.SetInfo(ABGAJNCDLLL, GDCDAPAAKAG_00);
        this.SetRewards(ABGAJNCDLLL, GDCDAPAAKAG);
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        pGVar2 = this.PGDINMDGFLL.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, (ABGAJNCDLLL) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS));
        base.SetBackImageAndSoundByResult(ABGAJNCDLLL);
        return;
    }

    public IEnumerator StartEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        ParticleSystem[] pPVar2;
        UI_Result_Rival pUVar3;
        int uVar4;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar3 = this;
                DKPPOLODFOJ = -(1);
                pUVar3.KBAIKKALGIM.Play(true);
                uVar4 = 0;
                while (true)
                {
                    if ((pUVar3.GLODAFGNEEK.Length) <= (uVar4))
                    {
                        break;
                    }
                    pPVar2 = pUVar3.GLODAFGNEEK;
                    pPVar2[uVar4].Play();
                    uVar4 = (uVar4) + (1);
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void SetRewards(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<object> pLVar4;
        Dictionary<string, object> pDVar5;
        string pSVar6;
        int iVar7;
        UILabel pUVar8;
        RewardItemObj GVar9;
        RewardItemObj.Item GStack_2d0;

        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            bVar2 = GDCDAPAAKAG.ContainsKey("additional_reward_list");
            if (bVar2)
            {
                pLVar4 = GDCDAPAAKAG["additional_reward_list"] as List<object>;
                if ((pLVar4) != (null))
                {
                    iVar7 = 0;
                    do
                    {
                        pDVar5 = pLVar4[iVar7] as Dictionary<string, object>;
                        GVar9 = ServerObjectParser.ParseRewardItemObj(pDVar5, false);
                        if (GVar9.mItemType == EGAME_GOODS_TYPE.HONOR_POINT)
                        {
                            pUVar8 = this.ELCLEEAKBDP;
                            GStack_2d0 = GVar9.mReward_item_obj_list[0];
                            var auStack_198 = GStack_2d0;
                            pSVar6 = Inlined.FUN_024e6208(auStack_198.mItemObj.mCount, "N0");
                            pUVar8.text = pSVar6;
                        }
                        iVar7 = (iVar7) + (1);
                        iVar3 = pLVar4.Count;
                    } while ((iVar7) < (iVar3));
                }
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("reward_item_list");
            if (bVar2)
            {
                pLVar4 = GDCDAPAAKAG["reward_item_list"] as List<object>;
                if ((pLVar4) != (null))
                {
                    if (((pLVar4) != (null)) && 0 < pLVar4.Count)
                    {
                        iVar7 = 0;
                        do
                        {
                            pDVar5 = pLVar4[iVar7] as Dictionary<string, object>;
                            GVar9 = ServerObjectParser.ParseRewardItemObj(pDVar5, false);
                            if (GVar9.mItemType == EGAME_GOODS_TYPE.ELYON)
                            {
                                pUVar8 = this.FCDIOPONOKN;
                                GStack_2d0 = GVar9.mReward_item_obj_list[0];
                                var auStack_198 = GStack_2d0;
                                pSVar6 = Inlined.FUN_024e6208(auStack_198.mItemObj.mCount, "N0");
                                pUVar8.text = pSVar6;
                            }
                            iVar7 = (iVar7) + (1);
                            iVar3 = pLVar4.Count;
                        } while ((iVar7) < (iVar3));
                    }
                }
            }
        }
        else
        {
            this.ELCLEEAKBDP.text = "0";
            this.FCDIOPONOKN.text = "0";
        }
        return;
    }

    public void SetInfo(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        ECHAR_ATTACK_RANGE_TYPE GVar3;
        TableManager pTVar4;
        string pSVar5;
        UserInfo pUVar6;
        List<ArrangedChar> this_00;
        GameInfo pGVar8;
        List<CharacterPlacementTableStr> PKAFNDKDBJE;
        UILabel pUVar10;
        int uVar11;
        Char[] pUVar12;
        GameObject pGVar13;
        UISprite[] pUVar14;
        UISprite pUVar15;
        int uVar16;
        int uVar17;
        PlacementTableStr GVar18;
        CharacterPlacementTableStr GStack_b00;
        
        pUVar10 = this.PHMAMCCLJGI.mLbLevel;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleready0021");
        pUVar6 = UserInfo.Instance;
        var auStack_988_00 = pUVar6.UserInfoObj;
        pSVar5 = UtilityClass.StrFormat(pSVar5, auStack_988_00.mLevel);
        pUVar10.text = pSVar5;
        pUVar10 = this.PHMAMCCLJGI.mLbName;
        pUVar6 = UserInfo.Instance;
        var GStack_b00_00 = pUVar6.UserInfoObj;
        pSVar5 = GStack_b00_00.mGameNickName.ToString();
        pUVar10.text = pSVar5;
        UtilityClass.SetActiveSafe(this.PHMAMCCLJGI.mGoLose, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.FAIL));
        UtilityClass.SetActiveSafe(this.PHMAMCCLJGI.mGoWin, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS));
        pUVar6 = UserInfo.Instance;
        this_00 = pUVar6.LoadArrangedChars(false);
        uVar11 = 0;
        do
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (uVar11))
            {
                pTVar4 = TableManager.Instance;
                pGVar8 = GameInfo.Instance;
                var GStack_b00_01 = pGVar8.CurrentStage;
                pGVar8 = GameInfo.Instance;
                var auStack_718_00 = pGVar8.CurrentStage;
                iVar2 = auStack_718_00.mRoundTableIDList.Count;
                var GStack_810 = GStack_b00_01;
                GVar18 = pTVar4.GetPlacementTable(GStack_810, (iVar2) - 1);
                PKAFNDKDBJE = GVar18.mCharacterPlacementList;
                var auStack_988_01 = this.GetLeaderChar(PKAFNDKDBJE);
                iVar2 = auStack_988_01.mCharacterTableID;
                pUVar10 = this.MPFDOFICBHK.mLbLevel;
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("battleready0021");
                pSVar5 = UtilityClass.StrFormat(pSVar5, auStack_988_01.mLevel);
                pUVar10.text = pSVar5;
                pUVar10 = this.MPFDOFICBHK.mLbName;
                pTVar4 = TableManager.Instance;
                var auStack_530 = pTVar4.GetCharacterTable(iVar2);
                pUVar10.text = auStack_530.mCharNameStr;
                UtilityClass.SetActiveSafe(this.MPFDOFICBHK.mGoLose, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS));
                UtilityClass.SetActiveSafe(this.MPFDOFICBHK.mGoWin, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.FAIL));
                uVar17 = 0;
                uVar11 = 0;
                do
                {
                    iVar2 = PKAFNDKDBJE.Count;
                    if ((iVar2) <= (uVar17))
                    {
                        return;
                    }
                    var auStack_988_02 = PKAFNDKDBJE[uVar17];
                    if (auStack_988_02.mPartyTypeEnum == EPARTY_TYPE.ENEMY)
                    {
                        pUVar12 = this.MPFDOFICBHK.mChars;
                        pGVar13 = pUVar12[uVar11].mGo;
                        UtilityClass.SetActiveSafe(pGVar13, true);
                        pTVar4 = TableManager.Instance;
                        auStack_988_02 = PKAFNDKDBJE[uVar17];
                        var auStack_718_01 = pTVar4.GetCharacterTable(auStack_988_02.mCharacterTableID);
                        var GStack_300 = auStack_718_01;
                        pTVar4 = TableManager.Instance;
                        iVar2 = Inlined.FUN_01a25718(GStack_300);
                        var auStack_530_00 = pTVar4.GetCharResourceTable(iVar2);
                        pSVar5 = auStack_530_00.mPortraitSprite;
                        pUVar12 = this.MPFDOFICBHK.mChars;
                        pUVar15 = pUVar12[uVar11].mSpChar;
                        UIUtilityClass.SetSprite(pSVar5, pUVar15);
                        pUVar12 = this.MPFDOFICBHK.mChars;
                        pUVar15 = pUVar12[uVar11].mSpRange;
                        pTVar4 = TableManager.Instance;
                        GVar3 = pTVar4.GetAttackRangeType(GStack_300.mAttackRangeTableID);
                        pSVar5 = UIUtilityClass.GetSpriteName_Pattern_2(GVar3, EPARTY_TYPE.ENEMY, false);
                        pUVar15.spriteName = pSVar5;
                        pUVar12 = this.MPFDOFICBHK.mChars;
                        pUVar10 = pUVar12[uVar11].mLbLevel;
                        GStack_b00 = PKAFNDKDBJE[uVar17];
                        var auStack_478 = GStack_b00;
                        pSVar5 = Inlined.FUN_024e61d4(auStack_478.mLevel);
                        pUVar10.text = pSVar5;
                        pUVar12 = this.MPFDOFICBHK.mChars;
                        UtilityClass.SetActiveSafe(pUVar12[uVar17].mGoLegendFrame, (GStack_300.mLegendType) != (0));
                        if ((GStack_300.mGrade) != (0))
                        {
                            uVar16 = 0;
                            do
                            {
                                pUVar12 = this.MPFDOFICBHK.mChars;
                                pUVar14 = pUVar12[uVar11].mSpGrades;
                                pGVar13 = pUVar14[uVar16].gameObject;
                                UtilityClass.SetActiveSafe(pGVar13, true);
                                bVar1 = GStack_300.mIsAwaken;
                                pUVar12 = this.MPFDOFICBHK.mChars;
                                pUVar14 = pUVar12[uVar11].mSpGrades;
                                pUVar15 = pUVar14[uVar16];
                                if (((GStack_300.mLegendType) == (0)) || ((GStack_300.mIsAwaken) == (false)))
                                {
                                    pSVar5 = UIUtilityClass.GetSpriteName_Grade((bVar1) != (false));
                                }
                                else
                                {
                                    pSVar5 = UIUtilityClass.GetSpriteName_GradeLegend(true);
                                }
                                pUVar15.spriteName = pSVar5;
                                uVar16 = (uVar16) + (1);
                            } while ((uVar16) < (GStack_300.mGrade));
                        }
                        uVar11 = (uVar11) + (1);
                    }
                    uVar17 = (uVar17) + (1);
                } while (true);
            }
            var auStack_988 = this_00[uVar11];
            if ((auStack_988.mIsNexus) == (false))
            {
                pTVar4 = TableManager.Instance;
                auStack_988 = this_00[uVar11];
                var auStack_530 = pTVar4.GetCharacterTable(auStack_988.mCharObj.mID);
                var GStack_118 = auStack_530;
                var GStack_b00_01 = this_00[uVar11];
                var auStack_248 = GStack_b00_01;
                var auStack_558 = Inlined.FUN_01a25344(auStack_248.mCharObj);
                var uStack_140 = auStack_558;
                pUVar12 = this.PHMAMCCLJGI.mChars;
                pGVar13 = pUVar12[uVar11].mGo;
                UtilityClass.SetActiveSafe(pGVar13, true);
                var auStack_610 = uStack_140;
                CharRscTableStr aiStack_5e0 = new();
                Inlined.FUN_01a25648(ref aiStack_5e0, GStack_118, auStack_610);
                pSVar5 = aiStack_5e0.mPortraitSprite;
                pUVar12 = this.PHMAMCCLJGI.mChars;
                pUVar15 = pUVar12[uVar11].mSpChar;
                UIUtilityClass.SetSprite(pSVar5, pUVar15);
                pUVar12 = this.PHMAMCCLJGI.mChars;
                pUVar15 = pUVar12[uVar11].mSpRange;
                pTVar4 = TableManager.Instance;
                GVar3 = pTVar4.GetAttackRangeType(GStack_118.mAttackRangeTableID);
                pSVar5 = UIUtilityClass.GetSpriteName_Pattern_2(GVar3, EPARTY_TYPE.USER, false);
                pUVar15.spriteName = pSVar5;
                pUVar12 = this.PHMAMCCLJGI.mChars;
                pUVar10 = pUVar12[uVar11].mLbLevel;
                var auStack_718 = this_00[uVar11];
                auStack_248 = auStack_718;
                pSVar5 = Inlined.FUN_024e61d4(auStack_248.mCharObj.mLevel);
                pUVar10.text = pSVar5;
                pUVar12 = this.PHMAMCCLJGI.mChars;
                UtilityClass.SetActiveSafe(pUVar12[uVar11].mGoLegendFrame, (GStack_118.mLegendType) != (0));
                if ((GStack_118.mGrade) != (0))
                {
                    uVar17 = 0;
                    do
                    {
                        pUVar12 = this.PHMAMCCLJGI.mChars;
                        pUVar14 = pUVar12[uVar11].mSpGrades;
                        pGVar13 = pUVar14[uVar17].gameObject;
                        UtilityClass.SetActiveSafe(pGVar13, true);
                        bVar1 = GStack_118.mIsAwaken;
                        pUVar12 = this.PHMAMCCLJGI.mChars;
                        pUVar14 = pUVar12[uVar11].mSpGrades;
                        pUVar15 = pUVar14[uVar17];
                        if (((GStack_118.mLegendType) == (0)) || ((GStack_118.mIsAwaken) == (false)))
                        {
                            pSVar5 = UIUtilityClass.GetSpriteName_Grade((bVar1) != (false));
                        }
                        else
                        {
                            pSVar5 = UIUtilityClass.GetSpriteName_GradeLegend(true);
                        }
                        pUVar15.spriteName = pSVar5;
                        uVar17 = (uVar17) + (1);
                    } while ((uVar17) < (GStack_118.mGrade));
                }
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        bVar1 = this.CanUseBackFunction;
        if (bVar1)
        {
            this.ClickDungeon();
            return;
        }
        return;
    }

    public Info GetInfo(Transform NFIPLOKHHHN)
    {
        Transform pTVar1;
        GameObject pGVar2;
        GameObject pGVar3;
        UILabel pUVar4;
        UILabel pUVar5;
        Char[] pUVar6;
        string pSVar8;
        GameObject pGVar9;
        Transform pTVar11;
        UISprite pUVar12;
        UILabel pUVar13;
        UISprite[] pUVar14;
        UISprite[] ppUVar16;
        int uVar17;
        GameObject ppGVar18;
        int uVar19;
        int uStack_68;
        int uStack_64;

        pTVar1 = NFIPLOKHHHN.Find("Base/Lose");
        pGVar2 = pTVar1.gameObject;
        pTVar1 = NFIPLOKHHHN.Find("Base/Win");
        pGVar3 = pTVar1.gameObject;
        pTVar1 = NFIPLOKHHHN.Find("Base/Group_Info/Label_Lv");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar1 = NFIPLOKHHHN.Find("Base/Group_Info/Label_Name");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar6 = new Char[5];
        uVar19 = 0;
        while (true)
        {
            if ((pUVar6.Length) <= (uVar19))
            {
                Info __return_storage_ptr__ = new()
                {
                    mLbLevel = pUVar4,
                    mLbName = pUVar5,
                    mGoWin = pGVar3,
                    mGoLose = pGVar2,
                    mChars = pUVar6
                };
                return __return_storage_ptr__;
            }
            uStack_64 = uVar19;
            pSVar8 = UtilityClass.StrFormat("Base/Group_Info/Group_Character/Portrait{0}", uStack_64);
            pTVar1 = NFIPLOKHHHN.Find(pSVar8);
            pGVar9 = pTVar1.gameObject;
            pUVar6[uVar19].mGo = pGVar9;
            ppGVar18 = pUVar6[uVar19].mGo;
            pTVar11 = pTVar1.Find("base/Character/Image");
            pUVar12 = pTVar11.GetComponent<UISprite>();
            pUVar6[uVar19].mSpChar = pUVar12;
            pTVar11 = pTVar1.Find("base/Label_Lv");
            pUVar13 = pTVar11.GetComponent<UILabel>();
            pUVar6[uVar19].mLbLevel = pUVar13;
            pTVar11 = pTVar1.Find("base/Character/Area");
            pUVar12 = pTVar11.GetComponent<UISprite>();
            pUVar6[uVar19].mSpRange = pUVar12;
            pTVar11 = pTVar1.Find("Frame_Legend");
            pGVar9 = pTVar11.gameObject;
            if ((pUVar6.Length) <= (uVar19))
            {
                break;
            }
            pUVar6[uVar19].mGoLegendFrame = pGVar9;
            pUVar14 = new UISprite[6];
            uVar17 = 0;
            pUVar6[uVar19].mSpGrades = pUVar14;
            ppUVar16 = pUVar6[uVar19].mSpGrades;
            while (true)
            {
                if ((ppUVar16.Length) <= (uVar17))
                {
                    break;
                }
                pUVar14 = ppUVar16;
                uStack_68 = uVar17;
                pSVar8 = UtilityClass.StrFormat("base/GradeGroup/Grade{0}", uStack_68);
                pTVar11 = pTVar1.Find(pSVar8);
                pUVar12 = pTVar11.GetComponent<UISprite>();
                pUVar14[uVar17] = pUVar12;
                pUVar14 = ppUVar16;
                pGVar9 = pUVar14[uVar17].gameObject;
                UtilityClass.SetActiveSafe(pGVar9, false);
                uVar17 = (uVar17) + (1);
            }
            pGVar9 = ppGVar18;
            UtilityClass.SetActiveSafe(pGVar9, false);
            uVar19 = (uVar19) + (1);
        }
        return new();
    }

    public CharacterPlacementTableStr GetLeaderChar(List<CharacterPlacementTableStr> PKAFNDKDBJE)
    {
        int iVar1;
        int index;
        CharacterPlacementTableStr GStack_1b8;
        index = 0;
        while (true)
        {
            iVar1 = PKAFNDKDBJE.Count;
            if ((iVar1) <= (index))
            {
                return new();
            }
            GStack_1b8 = PKAFNDKDBJE[index];
            if ((GStack_1b8.mIsActiveLeaderSkill) != (false))
            {
                break;
            }
            index = (index) + (1);
        }
        return PKAFNDKDBJE[index];
    }

    public void OnFxFinished()
    {
        EBATTLE_RESULT_TYPE LNENGBAHBKI;
        BattleRule this_00;
        UIManager this_01;

        this_00 = BattleRule.Instance;
        LNENGBAHBKI = this_00.GetBattleResultTypeEnum();
        Flag.EnumBattleResult = LNENGBAHBKI;
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        this.CanUseBackFunction = true;
        return;
    }
}