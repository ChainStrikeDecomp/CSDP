using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Cronous_RewardPopupSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UILabel LJGPIBIDCMC;
    private GameObject PGNJLAIPEBE;
    private GameObject CMFLCKPGNDD;
    private GameObject[] FBHAKEBHHBC;
    private GameObject[] KBDMENCCJIO;
    private RewardIcon JNFBPINIMEG;
    private RewardIcon DAEACEBJEMM;
    private RewardIcon IAJDPAJJNMC;
    private Transform[] CMOMDPDGBGL;
    private UIEventTrigger[] FNMCEJAGEGL;

    public class RewardIcon : MonoBehaviour
    {
        public GameObject mGoItem;
        public GameObject mGoEquip;
        public UILabel mLbItemNum;
        public UISprite mSpItem;
        public UISprite[] mSpGradeGroup;
        public UISprite mSpEquip;

        public void Awake()
        {
            Transform pTVar1;
            Transform pTVar2;
            GameObject pGVar3;
            UILabel pUVar4;
            UISprite pUVar5;
            UISprite[] pUVar6;

            pTVar1 = this.transform;
            pTVar2 = pTVar1.Find("Item");
            pGVar3 = pTVar2.gameObject;
            this.mGoItem = pGVar3;
            pTVar2 = pTVar1.Find("Equip");
            pGVar3 = pTVar2.gameObject;
            this.mGoEquip = pGVar3;
            pTVar2 = pTVar1.Find("Item/Label_Num");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.mLbItemNum = pUVar4;
            pTVar2 = pTVar1.Find("Item/Item");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            this.mSpItem = pUVar5;
            pUVar6 = new UISprite[6];
            pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade0");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            pUVar6[0] = pUVar5;
            pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade1");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            pUVar6[1] = pUVar5;
            pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade2");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            pUVar6[2] = pUVar5;
            pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade3");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            pUVar6[3] = pUVar5;
            pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade4");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            pUVar6[4] = pUVar5;
            pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade5");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            pUVar6[5] = pUVar5;
            this.mSpGradeGroup = pUVar6;
            if ((pTVar1) != (null))
            {
                pTVar1 = pTVar1.Find("Equip/Portrait");
                if ((pTVar1) != (null))
                {
                    pUVar5 = pTVar1.GetComponent<UISprite>();
                    this.mSpEquip = pUVar5;
                    return;
                }
            }
        }

        public void Off()
        {
            GameObject pGVar1;

            pGVar1 = this.mGoItem;
            UtilityClass.SetActiveSafe(pGVar1, false);
            UtilityClass.SetActiveSafe(this.mGoEquip, false);
            pGVar1 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
            return;
        }

        public void Set_1(EquipmentMainStr HHHAAPFAKPI)
        {
            int JBNCBFNHGKH;
            GameObject pGVar1;
            string LNENGBAHBKI;
            UISprite[] pUVar3;
            UISprite pUVar4;
            int uVar5;

            pGVar1 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, true);
            UtilityClass.SetActiveSafe(this.mGoItem, false);
            UtilityClass.SetActiveSafe(this.mGoEquip, true);
            uVar5 = 0;
            while (true)
            {
                if ((this.mSpGradeGroup.Length) <= (uVar5))
                {
                    break;
                }
                pUVar3 = this.mSpGradeGroup;
                pGVar1 = pUVar3[uVar5].gameObject;
                UtilityClass.SetActiveSafe(pGVar1, false);
                uVar5 = (uVar5) + (1);
            }
            if (((HHHAAPFAKPI.mSlot) != EEQUIPMENT_SLOT.SET_STONE) && ((0) < (HHHAAPFAKPI.mGrade)))
            {
                uVar5 = 0;
                do
                {
                    if ((uVar5) < (this.mSpGradeGroup.Length))
                    {
                        pUVar3 = this.mSpGradeGroup;
                        pUVar4 = pUVar3[uVar5];
                        LNENGBAHBKI = UIUtilityClass.GetSpriteName_Grade(false);
                        pUVar4.spriteName = LNENGBAHBKI;
                        pUVar3 = this.mSpGradeGroup;
                        pGVar1 = pUVar3[uVar5].gameObject;
                        UtilityClass.SetActiveSafe(pGVar1, true);
                    }
                    uVar5 = (uVar5) + (1);
                } while ((uVar5) < (HHHAAPFAKPI.mGrade));
            }
            pUVar4 = this.mSpEquip;
            JBNCBFNHGKH = HHHAAPFAKPI.mResource;
            UIUtilityClass.SetCommonRsc(pUVar4, JBNCBFNHGKH);
            return;
        }

        public void Set_2(int MPAAIECCCDO, int NPKGEJBHFOE)
        {
            GameObject BGPFPBHEKJL;
            TableManager this_00;
            UIAtlas LNENGBAHBKI;
            string LNENGBAHBKI_00;
            UILabel this_01;
            UISprite this_02;
            CommonRscStr GStack_58;
            int iStack_34;

            iStack_34 = NPKGEJBHFOE;
            BGPFPBHEKJL = this.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            UtilityClass.SetActiveSafe(this.mGoItem, true);
            UtilityClass.SetActiveSafe(this.mGoEquip, false);
            this_00 = TableManager.Instance;
            if ((this_00) != (null))
            {
                GStack_58 = this_00.GetCommonRscInfo(MPAAIECCCDO);
                this_02 = this.mSpItem;
                LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_58.mRsc1);
                if ((this_02) != (null))
                {
                    this_02.atlas = LNENGBAHBKI;
                    this.mSpItem.spriteName = GStack_58.mRsc1_Sprite;
                    this_01 = this.mLbItemNum;
                    if ((iStack_34) == (0))
                    {
                        LNENGBAHBKI_00 = string.Empty;
                    }
                    else
                    {
                        LNENGBAHBKI_00 = Inlined.FUN_024e6208(iStack_34, "N0");
                    }
                    this_01.text = LNENGBAHBKI_00;
                    return;
                }
            }
        }

        public void Set(CharacterTableStr HHHAAPFAKPI)
        {
            bool bVar1;
            int BNIBFABJFMI;
            GameObject pGVar3;
            TableManager this_00;
            string LNENGBAHBKI;
            UISprite[] pUVar5;
            UISprite pUVar6;
            int uVar7;
            CharRscTableStr GStack_d8;

            pGVar3 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            UtilityClass.SetActiveSafe(this.mGoItem, false);
            UtilityClass.SetActiveSafe(this.mGoEquip, true);
            this_00 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(HHHAAPFAKPI);
            GStack_d8 = this_00.GetCharResourceTable(BNIBFABJFMI);
            pUVar6 = this.mSpEquip;
            UIUtilityClass.SetSprite(GStack_d8.mPortraitSprite, pUVar6);
            uVar7 = 0;
            while (true)
            {
                if ((this.mSpGradeGroup.Length) <= (uVar7))
                {
                    return;
                }
                pUVar5 = this.mSpGradeGroup;
                if ((pUVar5.Length) <= (uVar7))
                {
                    break;
                }
                pUVar6 = pUVar5[uVar7];
                bVar1 = HHHAAPFAKPI.mIsAwaken;
                LNENGBAHBKI = UIUtilityClass.GetSpriteName_Grade((bVar1) != (false));
                pUVar6.spriteName = LNENGBAHBKI;
                pUVar5 = this.mSpGradeGroup;
                pGVar3 = pUVar5[uVar7].gameObject;
                var bVar2 = HHHAAPFAKPI.mGrade;
                UtilityClass.SetActiveSafe(pGVar3, (uVar7) < (bVar2));
                uVar7 = (uVar7) + (1);
            }
        }
    }

    public void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameObject pGVar3;
        GameObject[] pGVar4;
        RewardIcon pUVar7;
        UIEventTrigger[] pUVar8;
        UIEventTrigger pUVar9;
        Transform[] pTVar10;
        TableManager pTVar11;
        string pSVar12;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Group_Info/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_First/reward_First/Get");
        pGVar3 = pTVar1.gameObject;
        this.PGNJLAIPEBE = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/Get");
        pGVar3 = pTVar1.gameObject;
        this.CMFLCKPGNDD = pGVar3;
        pGVar4 = new GameObject[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/reward_Clear_L/Dim");
        pGVar3 = pTVar1.gameObject;
        pGVar4[0] = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/reward_Clear_R/Dim");
        pGVar3 = pTVar1.gameObject;
        pGVar4[1] = pGVar3;
        this.FBHAKEBHHBC = pGVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_First/reward_First");
        pGVar3 = pTVar1.gameObject;
        pUVar7 = pGVar3.AddComponent<RewardIcon>();
        this.JNFBPINIMEG = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/reward_Clear_L");
        pGVar3 = pTVar1.gameObject;
        pUVar7 = pGVar3.AddComponent<RewardIcon>();
        this.DAEACEBJEMM = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/reward_Clear_R");
        pGVar3 = pTVar1.gameObject;
        pUVar7 = pGVar3.AddComponent<RewardIcon>();
        this.IAJDPAJJNMC = pUVar7;
        pUVar8 = new UIEventTrigger[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_First/reward_First");
        pUVar9 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar8[0] = pUVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/reward_Clear_L");
        pUVar9 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar8[1] = pUVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/reward_Clear_R");
        pUVar9 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar8[2] = pUVar9;
        this.FNMCEJAGEGL = pUVar8;
        pTVar10 = new Transform[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_First/reward_First/Tooltip_Position");
        pTVar10[0] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/reward_Clear_L/Tooltip_Position");
        pTVar10[1] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/reward_Clear_R/Tooltip_Position");
        pTVar10[2] = pTVar1;
        this.CMOMDPDGBGL = pTVar10;
        pGVar4 = new GameObject[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Left_Bg/Icon_Gate_Blue");
        pGVar3 = pTVar1.gameObject;
        pGVar4[0] = pGVar3;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Left_Bg/Icon_Gate_Green");
            pGVar3 = pTVar1.gameObject;
            pGVar4[1] = pGVar3;
            this.KBDMENCCJIO = pGVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_First/reward_First/Get/Label");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar11 = TableManager.Instance;
            pSVar12 = pTVar11.GetDescription("cronous_tower_txt_15");
            pUVar2.text = pSVar12;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Clear/Get/Label");
                pUVar2 = pTVar1.GetComponent<UILabel>();
                pTVar11 = TableManager.Instance;
                if ((pTVar11) != (null))
                {
                    pSVar12 = pTVar11.GetDescription("cronous_tower_txt_15");
                    if ((pUVar2) != (null))
                    {
                        pUVar2.text = pSVar12;
                        return;
                    }
                }
            }
        }
    }

    public void SetData(StageStr NHAEODCLFJH, int NHOHPAGAILN)
    {
        int NHOHPAGAILN_00;
        StageStr GStack_230;
        StageStr GStack_138;

        this.LJGPIBIDCMC.text = NHAEODCLFJH.mStage_NameStr;
        NHOHPAGAILN_00 = 0xf8;
        GStack_138 = NHAEODCLFJH;
        this.SetInfo(GStack_138, NHOHPAGAILN_00);
        GStack_230 = NHAEODCLFJH;
        this.SetClearInfo(GStack_230, NHOHPAGAILN);
        return;
    }

    public void SetInfo(StageStr NHAEODCLFJH, int NHOHPAGAILN)
    {
        int NBFKAKBLABM;
        TableManager pTVar2;
        TableManager pTVar3;
        List<RewardTableStr> GKMEFHBPPKM;
        List<RewardTableStr> GKMEFHBPPKM_00;
        GameObject[] pGVar5;
        GameObject BGPFPBHEKJL;
        CronustowerStr GStack_b0;
        CronustowerStr GStack_80;

        pTVar2 = TableManager.Instance;
        pTVar3 = TableManager.Instance;
        GStack_80 = pTVar3.GetCronustowerInfo(NHAEODCLFJH.mID);
        GKMEFHBPPKM = pTVar2.GetRewardTable(GStack_80.mOnceReward);
        pTVar2 = TableManager.Instance;
        if ((pTVar2) != (null))
        {
            GStack_b0 = pTVar2.GetCronustowerInfo(NHAEODCLFJH.mID);
            pGVar5 = this.KBDMENCCJIO;
            if ((pGVar5.Length) != (0))
            {
                BGPFPBHEKJL = pGVar5[0];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (GStack_b0.mIsHidden) != (1));
                pGVar5 = this.KBDMENCCJIO;
                UtilityClass.SetActiveSafe(pGVar5[1], (GStack_b0.mIsHidden) == (1));
                if ((GStack_b0.mIsHidden) == (1))
                {
                    pTVar2 = TableManager.Instance;
                    pTVar3 = TableManager.Instance;
                    NBFKAKBLABM = pTVar3.GetWaveReward(10);
                }
                else
                {
                    pTVar2 = TableManager.Instance;
                    NBFKAKBLABM = NHAEODCLFJH.mAdditional_reward_1;
                }
                GKMEFHBPPKM_00 = pTVar2.GetRewardTable(NBFKAKBLABM);
                this.SetGoldToRewardIcon(NHAEODCLFJH.mWin_gold, this.DAEACEBJEMM, 1);
                this.SetRewardToRewardIcon(GKMEFHBPPKM_00, this.IAJDPAJJNMC, 2, (GStack_b0.mIsHidden) == (1));
                this.SetRewardToRewardIcon(GKMEFHBPPKM, this.JNFBPINIMEG, 0, false);
                return;
            }
        }
    }

    public void SetClearInfo(StageStr NHAEODCLFJH, int NHOHPAGAILN)
    {
        TableManager this_01;
        GameInfo pPVar1;
        bool JBOEDGIAEDJ;
        List<CronusHiddenStageObj> this_03;
        CronustowerStr GStack_188;
        CronusHiddenStageObj aGStack_158;

        var stageInfo = NHAEODCLFJH;
        this_01 = TableManager.Instance;
        GStack_188 = this_01.GetCronustowerInfo(stageInfo.mID);
        if ((GStack_188.mIsHidden) != (1))
        {
            var this_00 = UIManager.Instance.GetCurrentMainUI() as UI_Cronous;
            var IHPAGGKEFLD = this_00.CurrentGrade;
            var stack38 = GameInfo.Instance.GetCronusRecordData((int)IHPAGGKEFLD);
            var unaff_w22 = NHOHPAGAILN;
            var unaff_x20 = stageInfo;

            bool bVar2 = false;
            if (unaff_w22 < stack38.mCurrentFloor && 0 < unaff_x20.mWin_gold && 0 < stageInfo.mAdditional_reward_1)
            {
                bVar2 = true;
            }
            else
            {
                bVar2 = false;
            }
            this.SetClearGetUI(bVar2);
            if (unaff_w22 < stack38.mBestFloor)
            {
                var param_1 = TableManager.Instance.GetCronustowerInfo(unaff_x20.mID);
                if (0 < param_1.mOnceReward)
                {
                    bVar2 = true;
                    this.SetFirstGetUI(bVar2);
                    return;
                }
            }
            this.SetFirstGetUI(false);
            return;
        }
        pPVar1 = GameInfo.Instance;
        this_03 = pPVar1.mCronusHiddenStageList;
        aGStack_158 = this_03.Find((CronusHiddenStageObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mId) == (stageInfo.mID);
        });
        if ((((aGStack_158.mState) == (2)) && ((0) < stageInfo.mWin_gold)) && ((0) < stageInfo.mAdditional_reward_1))
        {
            JBOEDGIAEDJ = true;
        }
        else
        {
            JBOEDGIAEDJ = false;
        }
        this.SetClearGetUI(JBOEDGIAEDJ);
        this.SetFirstGetUI(false);
        return;
    }

    public void SetClearGetUI(bool JBOEDGIAEDJ)
    {
        GameObject[] pGVar2;
        GameObject BGPFPBHEKJL;

        pGVar2 = this.FBHAKEBHHBC;
        BGPFPBHEKJL = pGVar2[0];
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, JBOEDGIAEDJ);
        pGVar2 = this.FBHAKEBHHBC;
        UtilityClass.SetActiveSafe(pGVar2[1], JBOEDGIAEDJ);
        UtilityClass.SetActiveSafe(this.CMFLCKPGNDD, JBOEDGIAEDJ);
        return;
    }

    public void SetFirstGetUI(bool JBOEDGIAEDJ)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.PGNJLAIPEBE;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, JBOEDGIAEDJ);
        return;
    }

    public void SetGoldToRewardIcon(int IKNPJEDDCOB, RewardIcon BGPFPBHEKJL, int IDMNGAEOCBB)
    {
        TableManager pTVar1;
        List<EventDelegate> pLVar5;
        UIEventTrigger[] pUVar6;
        GoodsStr GStack_e0;
        GoodsStr GStack_98;

        if ((IKNPJEDDCOB) < (1))
        {
            BGPFPBHEKJL.Off();
            return;
        }
        pTVar1 = TableManager.Instance;
        GStack_98 = pTVar1.GetGoodsTable(EGAME_GOODS_TYPE.GOLD);
        BGPFPBHEKJL.Set_2(GStack_98.mResourceID, IKNPJEDDCOB);
        pTVar1 = TableManager.Instance;
        GStack_e0 = pTVar1.GetGoodsTable(EGAME_GOODS_TYPE.GOLD);
        var goodsTable = GStack_e0;
        var selectedIndex = IDMNGAEOCBB;
        pUVar6 = this.FNMCEJAGEGL;
        pLVar5 = pUVar6[IDMNGAEOCBB].onPress;
        EventDelegate.Set(pLVar5, () =>
        {
            bool bVar2;
            UIManager pUVar3;
            UI_Popup_Material_Tooltip this_00;
            UI_Cronous_RewardPopup this_01;
            Transform DMPCKJLPPBC;
            Transform[] pTVar5;
            Transform CMHFMCLGHLB;

            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Cronous_RewardPopup) as UI_Cronous_RewardPopup;
            bVar2 = this_00 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            }
            pTVar5 = this.CMOMDPDGBGL;
            CMHFMCLGHLB = pTVar5[selectedIndex];
            if ((this_01) != (null))
            {
                DMPCKJLPPBC = this_01.transform;
                if ((this_00) != (null))
                {
                    this_00.Set_2(CMHFMCLGHLB, DMPCKJLPPBC, goodsTable.mNameDesStr, goodsTable.mDescriptionStr);
                    return;
                }
            }
        });
        pUVar6 = this.FNMCEJAGEGL;
        pLVar5 = pUVar6[selectedIndex].onRelease;
        EventDelegate.Set(pLVar5, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            return;
        });
        return;
    }

    public void SetRewardToRewardIcon(List<RewardTableStr> GKMEFHBPPKM, RewardIcon BGPFPBHEKJL, int IDMNGAEOCBB, bool ALCMHLMEHDI)
    {
        int iVar1;
        TableManager pTVar2;
        List<EventDelegate> pLVar7;
        UIEventTrigger[] pUVar8;

        string tooltipTitle = string.Empty;
        string tooltipDesc = string.Empty;

        iVar1 = GKMEFHBPPKM.Count;
        if ((iVar1) < (1))
        {
            if ((BGPFPBHEKJL) != (null))
            {
                BGPFPBHEKJL.Off();
                return;
            }
        }
        var auStack_148 = GKMEFHBPPKM[0];
        if (auStack_148.mType == EGAME_GOODS_TYPE.EQUIPMENT)
        {
            pTVar2 = TableManager.Instance;
            var auStack_190 = GKMEFHBPPKM[0];
            var auStack_148_00 = pTVar2.GetEquipmentMainTable(auStack_190.mRewardID);
            var auStack_320 = auStack_148_00;
            BGPFPBHEKJL.Set_1(auStack_320);
            tooltipTitle = auStack_148_00.mNameDesStr;
            tooltipDesc = auStack_148_00.mNameDesStr;
        }
        else if (auStack_148.mType == EGAME_GOODS_TYPE.ITEM)
        {
            pTVar2 = TableManager.Instance;
            var auStack_1f0 = GKMEFHBPPKM[0];
            var auStack_148_00 = pTVar2.GetItemInfo(auStack_1f0.mRewardID);
            var auStack_190 = GKMEFHBPPKM[0];
            BGPFPBHEKJL.Set_2(auStack_148_00.mCommonRscTableId, auStack_190.mReward_value);
            tooltipTitle = auStack_148_00.mNameStr;
            tooltipDesc = auStack_148_00.mDescriptionStr;
        }
        else if (auStack_148.mType == EGAME_GOODS_TYPE.CHAR)
        {
            pTVar2 = TableManager.Instance;
            var auStack_90 = GKMEFHBPPKM[0];
            var auStack_148_00 = pTVar2.GetCharacterTable(auStack_90.mRewardID);
            var auStack_190 = auStack_148_00;
            var auStack_2b0 = auStack_190;
            BGPFPBHEKJL.Set(auStack_2b0);
            tooltipTitle = auStack_148_00.mCharNameStr;
            tooltipDesc = auStack_148_00.mCharInfoStr;
        }
        else
        {
            pTVar2 = TableManager.Instance;
            var auStack_1f0 = GKMEFHBPPKM[0];
            var auStack_148_00 = pTVar2.GetGoodsTable(auStack_1f0.mType);
            int value = 0;
            if (ALCMHLMEHDI)
            {
                value = 0;
            }
            else
            {
                auStack_148 = GKMEFHBPPKM[0];
                value = auStack_148.mReward_value;
            }
            BGPFPBHEKJL.Set_2(auStack_148_00.mResourceID, value);
            tooltipTitle = auStack_148_00.mNameDesStr;
            tooltipDesc = auStack_148_00.mDescriptionStr;
        }
        var selectedIndex = IDMNGAEOCBB;
        pUVar8 = this.FNMCEJAGEGL;
        pLVar7 = pUVar8[IDMNGAEOCBB].onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            bool bVar2;
            UIManager pUVar3;
            UI_Popup_Material_Tooltip this_00;
            UI_Cronous_RewardPopup this_01;
            Transform DMPCKJLPPBC;
            Transform[] pTVar5;
            Transform CMHFMCLGHLB;

            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Cronous_RewardPopup) as UI_Cronous_RewardPopup;
            bVar2 = this_00 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            }
            pTVar5 = this.CMOMDPDGBGL;
            CMHFMCLGHLB = pTVar5[selectedIndex];
            if ((this_01) != (null))
            {
                DMPCKJLPPBC = this_01.transform;
                if ((this_00) != (null))
                {
                    this_00.Set_2(CMHFMCLGHLB, DMPCKJLPPBC, tooltipTitle, tooltipDesc);
                    return;
                }
            }
        });
        pUVar8 = this.FNMCEJAGEGL;
        if ((pUVar8) != (null))
        {
            if ((pUVar8[selectedIndex]) != (null))
            {
                pLVar7 = pUVar8[selectedIndex].onRelease;
                EventDelegate.Set(pLVar7, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
                return;
            }
        }
    }
}