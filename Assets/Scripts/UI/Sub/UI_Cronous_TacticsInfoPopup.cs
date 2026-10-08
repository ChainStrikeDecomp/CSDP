using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Cronous_TacticsInfoPopup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UILabel AHGCCIEBGPD;
    private GameObject AEIKNLPACNK;
    private UILabel BFAHKOIOLHM;
    private UI_UPGridReuse MAFJBHMPIID;
    private UI_UPGridReuse OKANNJAGFLH;
    private UISprite OBCMLEDIFKO;
    private UILabel ENOPJJJMHPK;
    private UILabel AHEKIMIMPEM;
    private GameObject HPHCIBKIDLH;
    private int HGCJHCLPCAO;
    private List<GameDefine.StageStr> JDDKHGAKNBH;
    private List<GameDefine.StageStr> GLDIOJMJLAC;
    private List<GameDefine.CharacterRankObj> KGLEIJOKMLO;
    private List<GameDefine.InnerDungeonRankMissionTableStr> BIIFIPLIJKC;

    private class DropDownSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UILabel HEDBAKHEBPH;
        private UILabel FKLEMJLEODD;
        private GameObject BPOLEGMOBMO;
        private UIButton AFLAPIBNIEB;

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            GameObject pGVar3;
            UIButton pUVar4;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pTVar1 = pTVar1.Find("Label");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.HEDBAKHEBPH = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Block/Label");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.FKLEMJLEODD = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Block");
            pGVar3 = pTVar1.gameObject;
            this.BPOLEGMOBMO = pGVar3;
            pUVar4 = this.JJMOAMBLDHO.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar4;
            return;
        }

        public void SetData(int IDMNGAEOCBB, string IBNNNEKJJJF, bool LMFAMDGJEKD, Action<int> CMNOLFOPCHG)
        {
            List<EventDelegate> GKMEFHBPPKM;
            GameObject BGPFPBHEKJL;

            var selectAction = CMNOLFOPCHG;
            var index = IDMNGAEOCBB;
            this.HEDBAKHEBPH.text = IBNNNEKJJJF;
            this.FKLEMJLEODD.text = IBNNNEKJJJF;
            BGPFPBHEKJL = this.BPOLEGMOBMO;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, LMFAMDGJEKD);
            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                selectAction.Invoke(index);
                return;
            });
            return;
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameObject pGVar3;
        UIButton pUVar4;
        UISprite pUVar7;
        TableManager pTVar8;
        string pSVar9;
        List<EventDelegate> pLVar10;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Group_Info_Top/Text_Success");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.AHGCCIEBGPD = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList/DropList");
        pGVar3 = pTVar1.gameObject;
        this.AEIKNLPACNK = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            GameObject BGPFPBHEKJL;

            this.SetDropDownScroll();
            BGPFPBHEKJL = this.AEIKNLPACNK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BFAHKOIOLHM = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList/DropList/Scroll View/Grid");
        var pUVar4_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.MAFJBHMPIID = pUVar4_00;
        pUVar4_00.InitSlots<DropDownSlot>(this.InitDropDownSlot);
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList/DropList/BackgroundBlack");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.AEIKNLPACNK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        });
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Scroll View/Grid");
        pUVar4_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar4_00;
        pUVar4_00.InitSlots<UI_Cronous_TacticsInfoPopupSlot>(this.InitSlot);
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Penalty/Label_Title/Penalty_Info/Mark_Icon_Terms");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.OBCMLEDIFKO = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Penalty/Label_Title/Penalty_Info/Mark_Icon_Terms/Text");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.ENOPJJJMHPK = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Penalty/Label_Title/Penalty_Info/Mark_Icon_None");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.AHEKIMIMPEM = pUVar2;
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_38");
        pUVar2.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Default/Icon_List");
        pGVar3 = pTVar1.gameObject;
        this.HPHCIBKIDLH = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, this.ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_05");
        pUVar2.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Penalty/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_08");
        pUVar2.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Default/Icon_List/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_25");
        pUVar2.text = pSVar9;
        return;
    }

    public void Start()
    {
        CRONUS_GRADE IHPAGGKEFLD;
        int iVar2;
        int IDMNGAEOCBB;
        UIManager this_01;
        UI_Cronous this_02;
        TableManager pTVar3;
        GameInfo pGVar4;
        List<StageStr> pLVar5;
        GameObject BGPFPBHEKJL;
        CronusRecordObj GStack_a0;
        CronusSeasonObj GStack_80;
        CronusSeasonObj GStack_68;

        this_01 = UIManager.Instance;
        this_02 = this_01.GetCurrentMainUI() as UI_Cronous;
        IHPAGGKEFLD = this_02.CurrentGrade;
        pTVar3 = TableManager.Instance;
        pGVar4 = GameInfo.Instance;
        GStack_68 = pGVar4.mCronusSeasonInfo;
        pLVar5 = pTVar3.GetCronousAllStageList(GStack_68.mSeason, (int)IHPAGGKEFLD);
        this.JDDKHGAKNBH = pLVar5;
        pTVar3 = TableManager.Instance;
        pGVar4 = GameInfo.Instance;
        if ((pGVar4) != (null))
        {
            GStack_80 = pGVar4.mCronusSeasonInfo;
            pLVar5 = pTVar3.GetCronousNormalStageList(GStack_80.mSeason, (int)IHPAGGKEFLD);
            this.GLDIOJMJLAC = pLVar5;
            pGVar4 = GameInfo.Instance;
            GStack_a0 = pGVar4.GetCronusRecordData((int)IHPAGGKEFLD);
            iVar2 = this.GLDIOJMJLAC.Count;
            iVar2 = Mathf.Min(GStack_a0.mCurrentFloor, (iVar2) + (-(1)));
            var currentfloor = iVar2;
            pLVar5 = this.JDDKHGAKNBH;
            if ((pLVar5) != (null))
            {
                IDMNGAEOCBB = pLVar5.FindIndex((StageStr LGMPNDOONNL) =>
                {
                    int iVar1;
                    List<StageStr> this_00;
                    StageStr GStack_138;

                    iVar1 = LGMPNDOONNL.mID;
                    this_00 = this.GLDIOJMJLAC;
                    GStack_138 = this_00[currentfloor];
                    return (iVar1) == (GStack_138.mID);
                });
                this.SetStage(IDMNGAEOCBB);
                this.SetDropDownScroll();
                BGPFPBHEKJL = this.AEIKNLPACNK;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            }
        }
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public UI_Cronous_TacticsInfoPopup()
    {
        List<InnerDungeonRankMissionTableStr> this_00;

        this_00 = new();
        this.BIIFIPLIJKC = this_00;
        return;
    }

    public void ClickBack()
    {
        bool bVar1;
        UIManager pUVar2;
        BaseMainUI pBVar3;

        pUVar2 = UIManager.Instance;
        pBVar3 = pUVar2.GetCurrentMainUI();
        if ((pBVar3) != (null))
        {
            var this_02 = pBVar3 as UI_Cronous;
            if (this_02 != null)
            {
                this_02.SetParticleObjects(true);
            }
            UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Cronous_TacticsInfoPopup);
            return;
        }
        bVar1 = null != null;
        if (!(bVar1))
        {
            pUVar2 = UIManager.Instance;
            if ((pUVar2) != (null))
            {
                pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Cronous_TacticsInfoPopup);
                return;
            }
        }
    }

    public void InitDropDownSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        DropDownSlot this_01;
        string IBNNNEKJJJF;

        iVar3 = this.JDDKHGAKNBH.Count;
        iVar2 = ((iVar3) - (FGNBLEPEEJI)) + (-(1));
        var stageIndex = iVar2;
        iVar1 = this.HGCJHCLPCAO;
        this_01 = KPABBBGBLAP.GetComponent<DropDownSlot>();
        iVar3 = stageIndex;
        IBNNNEKJJJF = this.GetDropDownStageString(iVar3);
        this_01.SetData(iVar3, IBNNNEKJJJF, (iVar1) == (iVar2), (int JPJMAICOPIE) =>
        {
            NetworkManager this_01;
            HttpData_CronusClearInfo this_02;
            GameObject BGPFPBHEKJL;
            List<StageStr> this_04;
            StageStr GStack_138;

            var param = JPJMAICOPIE;
            BGPFPBHEKJL = this.AEIKNLPACNK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            this_01 = NetworkManager.Instance;
            this_04 = this.JDDKHGAKNBH;
            GStack_138 = this_04[stageIndex];
            this_02 = new(GStack_138.mID);
            this_01.SendPacket<HttpData_CronusClearInfo>(this_02, (Dictionary<string, object> GDCDAPAAKAG) =>
            {
                GameInfo pGVar2;
                List<object> pLVar3;

                pGVar2 = GameInfo.Instance;
                pLVar3 = GDCDAPAAKAG["character_rank_list"] as List<object>;
                pGVar2.SetCharacterRankList(pLVar3);
                pGVar2 = GameInfo.Instance;
                pLVar3 = GDCDAPAAKAG["cronus_season_hidden_list"] as List<object>;
                pGVar2.SetCronusSeasonHiddenList(pLVar3);
                this.SetStage(param);
                return;
            }, true);
            return;
        });
        return;
    }

    public void SetDropDownScroll()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        UI_UPGridReuse pUVar4;

        pUVar4 = this.MAFJBHMPIID;
        iVar2 = this.JDDKHGAKNBH.Count;
        pUVar4.UpdateSlotDatas(iVar2);
        pUVar4 = this.MAFJBHMPIID;
        iVar2 = this.JDDKHGAKNBH.Count;
        iVar1 = this.HGCJHCLPCAO;
        iVar3 = this.MAFJBHMPIID.mShowItem;
        pUVar4.SetPosition(Mathf.FloorToInt(((iVar2) - (iVar1)) - ((iVar3) * (0.5f))), false);
        return;
    }

    public void SetStage(int IDMNGAEOCBB)
    {
        UILabel this_00;

        this_00 = this.BFAHKOIOLHM;
        var method_00 = this.GetDropDownStageString(IDMNGAEOCBB);
        this_00.text = method_00;
        this.HGCJHCLPCAO = IDMNGAEOCBB;
        this.SetSuccessUser();
        this.SetPenalty();
        this.SetInfoScroll();
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int BOPIODIANLI;
        UI_Cronous_TacticsInfoPopupSlot this_00;
        TableManager this_01;
        GameInfo pPVar1;
        List<CronusSeasonHiddenObj> this_03;
        CharacterRankObj HHHAAPFAKPI;
        InnerDungeonRankMissionTableStr GStack_280;
        CronustowerStr GStack_238;

        this_00 = KPABBBGBLAP.GetComponent<UI_Cronous_TacticsInfoPopupSlot>();
        var auStack_208 = this.JDDKHGAKNBH[this.HGCJHCLPCAO];
        BOPIODIANLI = auStack_208.mID;
        this_01 = TableManager.Instance;
        if ((this_01) != (null))
        {
            GStack_238 = this_01.GetCronustowerInfo(BOPIODIANLI);
            if ((GStack_238.mIsHidden) < (1))
            {
                HHHAAPFAKPI = this.KGLEIJOKMLO[FGNBLEPEEJI];
                this_00.SetNormal(HHHAAPFAKPI, FGNBLEPEEJI);
            }
            else
            {
                pPVar1 = GameInfo.Instance;
                this_03 = pPVar1.mCronusSeasonHiddenList;
                var GStack_238_00 = this_03.Find((CronusSeasonHiddenObj LGMPNDOONNL) =>
                {
                    int iVar1;
                    StageStr GStack_128;

                    iVar1 = LGMPNDOONNL.mStageId;
                    GStack_128 = this.JDDKHGAKNBH[this.HGCJHCLPCAO];
                    return (iVar1) == (GStack_128.mID);
                });
                var auStack_208_00 = this.BIIFIPLIJKC[FGNBLEPEEJI];
                GStack_280 = auStack_208_00;
                this_00.SetHidden(GStack_280, FGNBLEPEEJI, (GStack_238_00.mState) != (0) ? CRONUS_STAGE_STATE.OPEN : CRONUS_STAGE_STATE.LOCK, GStack_238.mHiddenMissionStage);
            }
            return;
        }
    }

    public String GetDropDownStageString(int IDMNGAEOCBB)
    {
        StageStr GStack_128;
        GStack_128 = this.JDDKHGAKNBH[IDMNGAEOCBB];
        return GStack_128.mStage_NameStr;
    }

    public void SetInfoScroll()
    {
        int iVar2;
        int NFCBLLCLGHM;
        TableManager pTVar3;
        GameInfo pPVar5;
        List<CharacterRankObj> this_02;
        List<InnerDungeonRankMissionTableStr> this_03;
        GameObject BGPFPBHEKJL;
        int iVar6;
        UI_UPGridReuse this_04;
        List<InnerDungeonRankMissionTableStr> this_06;
        int uVar7;
        DungeonRankMissionTableStr GVar8;

        var auStack_160 = this.JDDKHGAKNBH[this.HGCJHCLPCAO];
        var selectedStage = auStack_160;
        pTVar3 = TableManager.Instance;
        var auStack_1a0 = pTVar3.GetCronustowerInfo(selectedStage.mID);
        var pSVar1 = auStack_1a0.mHiddenMissionStage;
        if ((auStack_1a0.mIsHidden) < (1))
        {
            pPVar5 = GameInfo.Instance;
            var this_05 = pPVar5.mCharacterRankList;
            this_02 = this_05.FindAll((CharacterRankObj LGMPNDOONNL) =>
            {
                return (selectedStage.mID) == (LGMPNDOONNL.mStageId);
            });
            this.KGLEIJOKMLO = this_02;
            iVar2 = this_02.Count;
            this_04 = this.OKANNJAGFLH;
            NFCBLLCLGHM = this.KGLEIJOKMLO.Count;
        }
        else
        {
            this.BIIFIPLIJKC.Clear();
            uVar7 = 0;
            while (true)
            {
                if ((pSVar1.Length) <= (uVar7))
                {
                    break;
                }
                pTVar3 = TableManager.Instance;
                auStack_160 = pTVar3.GetStage_1(pSVar1[uVar7]);
                iVar6 = auStack_160.mRankMissionTableID;
                if ((0) < (auStack_160.mRankMissionTableID))
                {
                    pTVar3 = TableManager.Instance;
                    GVar8 = pTVar3.GetDungeonRankMissionTable(iVar6);
                    this_03 = GVar8.mRankMissionInfoList;
                    iVar6 = 0;
                    while (true)
                    {
                        iVar2 = this_03.Count;
                        if ((iVar2) <= (iVar6))
                        {
                            break;
                        }
                        this_06 = this.BIIFIPLIJKC;
                        var auStack_1a0_00 = this_03[iVar6];
                        var auStack_160_00 = auStack_1a0_00;
                        this_06.Add(auStack_160_00);
                        iVar6 = (iVar6) + (1);
                    }
                }
                uVar7 = (uVar7) + (1);
            }
            NFCBLLCLGHM = this.BIIFIPLIJKC.Count;
            this_04 = this.OKANNJAGFLH;
            iVar2 = NFCBLLCLGHM;
        }
        this_04.UpdateSlotDatas(NFCBLLCLGHM);
        BGPFPBHEKJL = this.HPHCIBKIDLH;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar2) < (1));
        return;
    }

    public void SetPenalty()
    {
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        TableManager pTVar1;
        GameObject pGVar2;
        string LNENGBAHBKI;
        UISprite this_00;
        SkillTableStr GStack_1a0;

        var auStack_138 = this.JDDKHGAKNBH[this.HGCJHCLPCAO];
        if ((auStack_138.mStageSkillTableID) < (1))
        {
            pGVar2 = this.OBCMLEDIFKO.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            if ((this.ENOPJJJMHPK) != (null))
            {
                pGVar2 = this.ENOPJJJMHPK.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, false);
                if ((this.AHEKIMIMPEM) != (null))
                {
                    pGVar2 = this.AHEKIMIMPEM.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, true);
                    return;
                }
            }
        }
        pTVar1 = TableManager.Instance;
        GStack_1a0 = pTVar1.GetSkillTable(auStack_138.mStageSkillTableID);
        pTVar1 = TableManager.Instance;
        var auStack_138_00 = pTVar1.GetSkillTableLevelData(GStack_1a0.mTableID, 1);
        pGVar2 = this.OBCMLEDIFKO.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pGVar2 = this.ENOPJJJMHPK.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pGVar2 = this.AHEKIMIMPEM.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        switch (auStack_138_00.mTargetTypeEnum)
        {
            case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_BISHIP:
                this_00 = this.OBCMLEDIFKO;
                OMFLOJFMKNO = ECHAR_ATTACK_RANGE_TYPE.BISHOP;
                break;
            case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_KING:
                this_00 = this.OBCMLEDIFKO;
                OMFLOJFMKNO = ECHAR_ATTACK_RANGE_TYPE.KING;
                break;
            case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_KNIGHT:
                this_00 = this.OBCMLEDIFKO;
                OMFLOJFMKNO = ECHAR_ATTACK_RANGE_TYPE.KNIGHT;
                break;
            case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_QUEEN:
                this_00 = this.OBCMLEDIFKO;
                OMFLOJFMKNO = ECHAR_ATTACK_RANGE_TYPE.QUEEN;
                break;
            default:
                this_00 = this.OBCMLEDIFKO;
                if ((auStack_138_00.mTargetTypeEnum) != ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_ROOK)
                {
                    LNENGBAHBKI = string.Empty;
                    this_00.spriteName = LNENGBAHBKI;
                    this.ENOPJJJMHPK.text = auStack_138_00.mDescriptionStr;
                    return;
                }
                OMFLOJFMKNO = ECHAR_ATTACK_RANGE_TYPE.ROOK;
                break;
        }
        LNENGBAHBKI = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
        this_00.spriteName = LNENGBAHBKI;
        this.ENOPJJJMHPK.text = auStack_138_00.mDescriptionStr;
        return;
    }

    public void SetSuccessUser()
    {
        TableManager pTVar2;
        GameInfo pPVar3;
        string pSVar4;
        UILabel this_01;
        List<CronusSeasonHiddenObj> this_02;
        CronusSeasonHiddenObj GStack_180;
        CronustowerStr GStack_168;
        StageStr GStack_138;

        if ((this.JDDKHGAKNBH) != (null))
        {
            GStack_138 = this.JDDKHGAKNBH[this.HGCJHCLPCAO];
            pTVar2 = TableManager.Instance;
            GStack_168 = pTVar2.GetCronustowerInfo(GStack_138.mID);
            pPVar3 = GameInfo.Instance;
            this_02 = pPVar3.mCronusSeasonHiddenList;
            GStack_180 = this_02.Find((CronusSeasonHiddenObj LGMPNDOONNL) =>
            {
                int iVar1;
                StageStr GStack_128;
                iVar1 = LGMPNDOONNL.mStageId;
                GStack_128 = this.JDDKHGAKNBH[this.HGCJHCLPCAO];
                return (iVar1) == (GStack_128.mID);
            });
            if ((GStack_168.mIsHidden) == (1))
            {
                this_01 = this.AHGCCIEBGPD;
                if ((GStack_180.mState) == (1))
                {
                    pTVar2 = TableManager.Instance;
                    pSVar4 = pTVar2.GetDescription("cronous_tower_txt_10");
                }
                else
                {
                    pTVar2 = TableManager.Instance;
                    pSVar4 = pTVar2.GetDescription("cronous_tower_txt_10");
                    GStack_180.mDiscoverNickname = string.Empty;
                }
                pSVar4 = UtilityClass.StrFormat_1("{0} : {1}", pSVar4, GStack_180.mDiscoverNickname);
            }
            else
            {
                this_01 = this.AHGCCIEBGPD;
                pTVar2 = TableManager.Instance;
                pSVar4 = pTVar2.GetDescription("cronous_tower_txt_07");
            }
            if ((this_01) != (null))
            {
                this_01.text = pSVar4;
                return;
            }
        }
    }
}