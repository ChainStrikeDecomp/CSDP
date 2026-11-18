using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_WorldBoss_TacticsInfoPopup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UIButton[] NFILMAPLOJP;
    private UILabel[] BFAHKOIOLHM;
    private Transform[] MGDABBANCJN;
    private GameObject[] AEIKNLPACNK;
    private UIGrid[] MKAFBIPKBEB;
    private UISprite[] KKNLALIODLO;
    private UIButton[] LEFHDBGBKNG;
    private GameObject[] APMOJHFCDNK;
    private List<DropListSlot> KNAOIKLBONA;
    private List<DropListSlot> DLLLKEOHIFP;
    private UI_UPGridReuse OKANNJAGFLH;
    private GameObject HPHCIBKIDLH;
    private List<GameDefine.CharacterRankObj> KMICKNADODO;
    private GameDefine.StageStr GBDHEKJGKCI;
    private GameDefine.StageStr[] BJDIJACMBII;
    private GameDefine.WorldBoss_Grade EJGIDCPOEDL;
    private List<GameDefine.WorldBoss_Grade> BFJDIEFEODA;

    private class DropListSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UIButton GEEBCHFPLPA;
        private GameObject AJFHKKHAJKB;
        private UILabel[] DDNLDGNMECP;

        public void Awake()
        {
            Transform pTVar1;
            UIButton pUVar2;
            GameObject pGVar3;
            UILabel[] pUVar4;
            UILabel pUVar5;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pUVar2 = pTVar1.GetComponent<UIButton>();
            this.GEEBCHFPLPA = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Block");
            pGVar3 = pTVar1.gameObject;
            this.AJFHKKHAJKB = pGVar3;
            pUVar4 = new UILabel[2];
            pTVar1 = this.JJMOAMBLDHO.Find("Block/Label");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar4[0] = pUVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Label");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            if ((1) < (pUVar4.Length))
            {
                pUVar4[1] = pUVar5;
                this.DDNLDGNMECP = pUVar4;
                return;
            }
        }

        public void Set_1(WorldBoss_Grade IHPAGGKEFLD, int HIJNAOONJJF, Action<WorldBoss_Grade> AHGLDGJGEMD)
        {
            int iVar1;
            TableManager pTVar3;
            string pSVar4;
            GameObject BGPFPBHEKJL;
            List<EventDelegate> GKMEFHBPPKM;
            UILabel[] pUVar5;
            UILabel pUVar6;

            var setGrade = AHGLDGJGEMD;
            var grade = IHPAGGKEFLD;
            GKMEFHBPPKM = this.GEEBCHFPLPA.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                WorldBoss_Grade GStack_50;

                GStack_50 = grade;
                setGrade.Invoke(GStack_50);
                return;
            });
            pUVar5 = this.DDNLDGNMECP;
            pUVar6 = pUVar5[0];
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription(grade.mGrade_desc);
            pUVar6.text = pSVar4;
            pUVar5 = this.DDNLDGNMECP;
            pUVar6 = pUVar5[1];
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription(grade.mGrade_desc);
            pUVar6.text = pSVar4;
            BGPFPBHEKJL = this.AJFHKKHAJKB;
            iVar1 = grade.mWorldboss_grade;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (HIJNAOONJJF));
            return;
        }

        public void Set(StageStr KGLIBNHAPHA, int HIJNAOONJJF, Action<StageStr> IMNLGCBEHJF)
        {
            int iVar1;
            GameObject BGPFPBHEKJL;
            UILabel[] pUVar3;
            List<EventDelegate> GKMEFHBPPKM;

            var setStage = IMNLGCBEHJF;
            var auStack_148 = KGLIBNHAPHA;
            var stage = auStack_148;
            GKMEFHBPPKM = this.GEEBCHFPLPA.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                var this_00 = setStage;
                var auStack_220 = stage;
                var GStack_128 = auStack_220;
                this_00.Invoke(GStack_128);
                return;
            });
            pUVar3 = this.DDNLDGNMECP;
            pUVar3[0].text = stage.mStage_NameStr;
            pUVar3 = this.DDNLDGNMECP;
            pUVar3[1].text = stage.mStage_NameStr;
            BGPFPBHEKJL = this.AJFHKKHAJKB;
            iVar1 = stage.mID;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (HIJNAOONJJF));
            return;
        }
    }

    private class TacticsSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UISprite GLNLHOINGJC;
        private UISprite CFKLGCLNNGO;
        private UISlider MEOACMJMLLG;
        private UILabel BHJEEDFHFCN;
        private UILabel KMALEPPILAC;
        private UILabel EGJIGMICOPE;
        private GameObject[] NOJCHPLNNHJ;
        private GameObject BOJEDACNLGE;
        private UIEventTrigger FNMCEJAGEGL;

        public void Awake()
        {
            Transform pTVar1;
            UISprite pUVar2;
            UISlider pUVar3;
            UILabel pUVar4;
            GameObject pGVar5;
            GameObject[] pGVar6;
            UIEventTrigger pUVar9;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pTVar1 = pTVar1.Find("Group_Rank/Common_CharacterInfo/Moverange");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.GLNLHOINGJC = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Common_CharacterInfo/Portrait");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.CFKLGCLNNGO = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Progress Bar");
            pUVar3 = pTVar1.GetComponent<UISlider>();
            this.MEOACMJMLLG = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Progress Bar/Label_Per");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            this.BHJEEDFHFCN = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Label_Cha_Name");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            this.KMALEPPILAC = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Ranking_Icon/Label_Icon_Num");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            this.EGJIGMICOPE = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Common_CharacterInfo/Frame_Legend");
            pGVar5 = pTVar1.gameObject;
            this.BOJEDACNLGE = pGVar5;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar6 = new GameObject[3];
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Ranking_Icon/Icon01");
                pGVar5 = pTVar1.gameObject;
                pGVar6[0] = pGVar5;
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Ranking_Icon/Icon02");
                pGVar5 = pTVar1.gameObject;
                pGVar6[1] = pGVar5;
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Ranking_Icon/Icon03");
                    pGVar5 = pTVar1.gameObject;
                    pGVar6[2] = pGVar5;
                    this.NOJCHPLNNHJ = pGVar6;
                    if ((this.JJMOAMBLDHO) != (null))
                    {
                        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Common_CharacterInfo");
                        if ((pTVar1) != (null))
                        {
                            pUVar9 = pTVar1.GetComponent<UIEventTrigger>();
                            this.FNMCEJAGEGL = pUVar9;
                            return;
                        }
                    }
                }
            }
        }

        public void Set(CharacterRankObj GKDBFOCCIJJ, int FGNBLEPEEJI)
        {
            int iVar1;
            int BNIBFABJFMI;
            ECHAR_ATTACK_RANGE_TYPE GVar2;
            TableManager pTVar3;
            string pSVar4;
            List<EventDelegate> GKMEFHBPPKM;
            UILabel pUVar7;
            GameObject[] pGVar8;
            GameObject pGVar9;
            UISprite pUVar10;
            CharRscTableStr GStack_1a0;
            CharacterTableStr GStack_118;

            pTVar3 = TableManager.Instance;
            GStack_118 = pTVar3.GetCharacterTable(GKDBFOCCIJJ.mId);
            var character = GStack_118;
            pTVar3 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(character);
            GStack_1a0 = pTVar3.GetCharResourceTable(BNIBFABJFMI);
            pUVar10 = this.CFKLGCLNNGO;
            UIUtilityClass.SetSprite(GStack_1a0.mPortraitSprite, pUVar10);
            pGVar9 = this.BOJEDACNLGE;
            iVar1 = (int)character.mLegendType;
            UtilityClass.SetActiveSafe(pGVar9, (iVar1) != (0));
            pTVar3 = TableManager.Instance;
            GVar2 = pTVar3.GetAttackRangeType(character.mAttackRangeTableID);
            pUVar10 = this.GLNLHOINGJC;
            if (GVar2 < ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN)
            {
                pSVar4 = ((int)GVar2).ToString();
            }
            else
            {
                pSVar4 = "-n";
            }
            pSVar4 = UtilityClass.StrFormat("ui_common_mark-p{0}", pSVar4);
            pUVar10.spriteName = pSVar4;
            this.MEOACMJMLLG.value = (GKDBFOCCIJJ.mPercent) * (0.01f);
            pUVar7 = this.BHJEEDFHFCN;
            pSVar4 = UtilityClass.StrFormat("{0:0.##}%", GKDBFOCCIJJ.mPercent);
            pUVar7.text = pSVar4;
            this.KMALEPPILAC.text = character.mCharNameStr;
            pUVar7 = this.EGJIGMICOPE;
            pSVar4 = UtilityClass.StrFormat("{0}", (FGNBLEPEEJI) + (1));
            pUVar7.text = pSVar4;
            pGVar8 = this.NOJCHPLNNHJ;
            pGVar9 = pGVar8[0];
            UtilityClass.SetActiveSafe(pGVar9, (FGNBLEPEEJI) == (0));
            pGVar8 = this.NOJCHPLNNHJ;
            pGVar9 = pGVar8[1];
            UtilityClass.SetActiveSafe(pGVar9, FGNBLEPEEJI == 1 || FGNBLEPEEJI == 2);
            pGVar8 = this.NOJCHPLNNHJ;
            if ((pGVar8) != (null))
            {
                pGVar9 = pGVar8[2];
                UtilityClass.SetActiveSafe(pGVar9, (2) < (FGNBLEPEEJI));
                if ((this.FNMCEJAGEGL) != (null))
                {
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onClick;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        int EEMBMICGNJJ;
                        Vector3 value;
                        UIManager this_00;
                        UI_Popup_PlayerInfo this_01;
                        Transform this_02;
                        Vector3 VStack_1c0;
                        CharacterObj GStack_1b0;

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                        EEMBMICGNJJ = character.mID;
                        GStack_1b0 = new();
                        this_01.Init(EEMBMICGNJJ, 1, false, GStack_1b0);
                        this_02 = this_01.transform;
                        VStack_1c0 = new(0.0f, 0.0f, -(40.0f));
                        value.z = VStack_1c0.z;
                        value.x = VStack_1c0.x;
                        value.y = VStack_1c0.y;
                        this_02.localPosition = value;
                        return;
                    });
                    return;
                }
            }
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        UIButton[] pUVar2;
        UIButton pUVar3;
        UILabel[] pUVar6;
        UILabel pUVar7;
        Transform[] pTVar8;
        GameObject[] pGVar9;
        GameObject pGVar10;
        UIGrid[] pUVar11;
        UISprite[] pUVar13;
        UISprite pUVar14;
        TableManager pTVar15;
        string pSVar16;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pUVar2 = new UIButton[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_L");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pUVar2[0] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_R");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pUVar2[1] = pUVar3;
        this.NFILMAPLOJP = pUVar2;
        pUVar6 = new UILabel[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_L/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pUVar6[0] = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_R/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pUVar6[1] = pUVar7;
        this.BFAHKOIOLHM = pUVar6;
        pTVar8 = new Transform[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_L/DropList/Grid");
        pTVar8[0] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_R/DropList/Grid");
        pTVar8[1] = pTVar1;
        this.MGDABBANCJN = pTVar8;
        pGVar9 = new GameObject[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_L/DropList");
        pGVar10 = pTVar1.gameObject;
        pGVar9[0] = pGVar10;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_R/DropList");
        pGVar10 = pTVar1.gameObject;
        pGVar9[1] = pGVar10;
        this.AEIKNLPACNK = pGVar9;
        pGVar10 = pGVar9[0];
        UtilityClass.SetActiveSafe(pGVar10, false);
        pGVar9 = this.AEIKNLPACNK;
        UtilityClass.SetActiveSafe(pGVar9[1], false);
        pUVar11 = new UIGrid[2];
        pTVar8 = this.MGDABBANCJN;
        var pUVar12 = pTVar8[0].GetComponent<UIGrid>();
        pUVar11[0] = pUVar12;
        pTVar8 = this.MGDABBANCJN;
        pUVar12 = pTVar8[1].GetComponent<UIGrid>();
        pUVar11[1] = pUVar12;
        this.MKAFBIPKBEB = pUVar11;
        pUVar2 = new UIButton[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_L/DropList/BackgroundBlack");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pUVar2[0] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_R/DropList/BackgroundBlack");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pUVar2[1] = pUVar3;
        this.LEFHDBGBKNG = pUVar2;
        pGVar9 = new GameObject[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_L/DropList/Slot");
        pGVar10 = pTVar1.gameObject;
        pGVar9[0] = pGVar10;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_R/DropList/Slot");
        pGVar10 = pTVar1.gameObject;
        pGVar9[1] = pGVar10;
        this.APMOJHFCDNK = pGVar9;
        pUVar13 = new UISprite[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_L/DropList/Base");
        pUVar14 = pTVar1.GetComponent<UISprite>();
        pUVar13[0] = pUVar14;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Btn_DropList_R/DropList/Base");
        pUVar14 = pTVar1.GetComponent<UISprite>();
        pUVar13[1] = pUVar14;
        pGVar9 = this.APMOJHFCDNK;
        this.KKNLALIODLO = pUVar13;
        UtilityClass.SetActiveSafe(pGVar9[0], false);
        pGVar9 = this.APMOJHFCDNK;
        UtilityClass.SetActiveSafe(pGVar9[1], false);
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Scroll View/Grid");
            var pUVar12_00 = pTVar1.GetComponent<UI_UPGridReuse>();
            this.OKANNJAGFLH = pUVar12_00;
            pUVar12_00.InitSlots<TacticsSlot>(this.InitTacticsSlot);
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Default/Icon_List");
            pGVar10 = pTVar1.gameObject;
            this.HPHCIBKIDLH = pGVar10;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
            var pUVar12_01 = pTVar1.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar12_01.onClick;
            EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Default/Icon_List/Label");
            pUVar7 = pTVar1.GetComponent<UILabel>();
            pTVar15 = TableManager.Instance;
            pSVar16 = pTVar15.GetDescription("cronous_tower_txt_25");
            pUVar7.text = pSVar16;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_Top/Text_Success");
            pUVar7 = pTVar1.GetComponent<UILabel>();
            pTVar15 = TableManager.Instance;
            pSVar16 = pTVar15.GetDescription("dungeon_popup_txt_08");
            pUVar7.text = pSVar16;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Label_Title");
                pUVar7 = pTVar1.GetComponent<UILabel>();
                pTVar15 = TableManager.Instance;
                if ((pTVar15) != (null))
                {
                    pSVar16 = pTVar15.GetDescription("cronous_tower_txt_05");
                    if ((pUVar7) != (null))
                    {
                        pUVar7.text = pSVar16;
                        return;
                    }
                }
            }
        }
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public UI_WorldBoss_TacticsInfoPopup()
    {
        List<DropListSlot> pLVar1;
        List<CharacterRankObj> this_00;

        pLVar1 = new();
        this.KNAOIKLBONA = pLVar1;
        pLVar1 = new();
        this.DLLLKEOHIFP = pLVar1;
        this_00 = new();
        this.KMICKNADODO = this_00;
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_WorldBoss_TacticsInfoPopup);
        return;
    }

    public void InitTacticsSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        TacticsSlot this_00;
        CharacterRankObj GKDBFOCCIJJ;

        this_00 = KPABBBGBLAP.GetComponent<TacticsSlot>();
        GKDBFOCCIJJ = this.KMICKNADODO[FGNBLEPEEJI];
        this_00.Set(GKDBFOCCIJJ, FGNBLEPEEJI);
        return;
    }

    public void Set(ChapterType NDJBMIIJLCH)
    {
        TableManager pTVar1;
        ChapterStr[] pGVar2;
        StageStr[] pGVar3;
        List<StageStr> this_00;
        List<WorldBoss_Grade> this_01;
        int uVar5;

        pTVar1 = TableManager.Instance;
        pGVar2 = pTVar1.GetChapters(NDJBMIIJLCH);
        pGVar3 = new StageStr[pGVar2.Length];
        this.BJDIJACMBII = pGVar3;
        if ((0) < (pGVar2.Length))
        {
            uVar5 = 0;
            while (true)
            {
                pTVar1 = TableManager.Instance;
                this_00 = pTVar1.GetStageList(pGVar2[uVar5].mID);
                var auStack_160_00 = this_00[0];
                var auStack_258 = auStack_160_00;
                pGVar3[uVar5] = auStack_258;
                uVar5 = (uVar5) + (1);
                if ((pGVar2.Length) <= (uVar5))
                {
                    break;
                }
                pGVar3 = this.BJDIJACMBII;
            }
        }
        pTVar1 = TableManager.Instance;
        this_01 = pTVar1.GetWorldBoss_Grade();
        this.BFJDIEFEODA = this_01;
        var auStack_288 = this_01[0];
        pGVar3 = this.BJDIJACMBII;
        this.EJGIDCPOEDL = auStack_288;
        this.GBDHEKJGKCI = pGVar3[0];
        var auStack_160 = this.EJGIDCPOEDL;
        this.SetGrade(auStack_160);
        return;
    }

    public void SetGrade(WorldBoss_Grade IHPAGGKEFLD)
    {
        int iVar1;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        TableManager this_00;
        UIButton[] pUVar10;
        List<EventDelegate> pLVar11;
        UILabel[] pUVar12;
        UILabel this_01;
        string pSVar13;
        string pSVar14;

        iVar3 = IHPAGGKEFLD.mGrade_reward_boss;
        iVar4 = IHPAGGKEFLD.mGrade_score;
        iVar5 = IHPAGGKEFLD.mGrade_score_season;
        pSVar13 = IHPAGGKEFLD.mGrade_rsc;
        iVar1 = IHPAGGKEFLD.mGrade_reward_season;
        pSVar14 = IHPAGGKEFLD.mGrade_desc;
        iVar6 = IHPAGGKEFLD.mWorldboss_grade;
        pUVar10 = this.NFILMAPLOJP;
        this.EJGIDCPOEDL.mGrade_reward_once = IHPAGGKEFLD.mGrade_reward_once;
        this.EJGIDCPOEDL.mGrade_reward_boss = iVar3;
        this.EJGIDCPOEDL.mGrade_score = iVar4;
        this.EJGIDCPOEDL.mGrade_score_season = iVar5;
        this.EJGIDCPOEDL.mGrade_rsc = pSVar13;
        this.EJGIDCPOEDL.mGrade_reward_season = iVar1;
        this.EJGIDCPOEDL.mGrade_desc = pSVar14;
        this.EJGIDCPOEDL.mWorldboss_grade = iVar6;
        pLVar11 = pUVar10[0].onClick;
        EventDelegate.Set(pLVar11, () =>
        {
            this.ClickDropList(0);
            return;
        });
        pUVar12 = this.BFAHKOIOLHM;
        pUVar12[0].text = this.GBDHEKJGKCI.mStage_NameStr;
        pUVar10 = this.NFILMAPLOJP;
        pLVar11 = pUVar10[1].onClick;
        EventDelegate.Set(pLVar11, () =>
        {
            this.ClickDropList(1);
            return;
        });
        pUVar12 = this.BFAHKOIOLHM;
        this_01 = pUVar12[1];
        this_00 = TableManager.Instance;
        this_01.text = this_00.GetDescription(this.EJGIDCPOEDL.mGrade_desc);
        this.SetTacticsSlot();
        return;
    }

    public void SetTacticsSlot()
    {
        int KNDBPBKEGJA;
        int MAEBMMAJDBC;
        NetworkManager this_00;
        HttpData_GetWorldBossClearInfo this_01;

        this_00 = NetworkManager.Instance;
        KNDBPBKEGJA = this.GBDHEKJGKCI.mID;
        MAEBMMAJDBC = this.EJGIDCPOEDL.mWorldboss_grade;
        this_01 = new(KNDBPBKEGJA, MAEBMMAJDBC);
        this_00.SendPacket<HttpData_GetWorldBossClearInfo>(this_01, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            int NFCBLLCLGHM;
            List<CharacterRankObj> this_00;
            GameObject BGPFPBHEKJL;

            this_00 = this.Parse(KPKFOPLHEJN);
            this.KMICKNADODO = this_00;
            NFCBLLCLGHM = this_00.Count;
            this.OKANNJAGFLH.UpdateSlotDatas(NFCBLLCLGHM);
            BGPFPBHEKJL = this.HPHCIBKIDLH;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (NFCBLLCLGHM) < (1));
            return;
        }, true);
        return;
    }

    public void ClickDropList(int IDMNGAEOCBB)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        UIGrid pUVar7;
        int FGNBLEPEEJI;
        UISprite[] pUVar8;
        UISprite this_02;
        GameObject[] pGVar9;
        GameObject pGVar10;
        UIButton[] pUVar11;
        List<EventDelegate> GKMEFHBPPKM;
        UIGrid[] pUVar12;
        StageStr[] pGVar13;

        pGVar9 = this.AEIKNLPACNK;
        bVar1 = pGVar9[IDMNGAEOCBB].activeSelf;
        pGVar9 = this.AEIKNLPACNK;
        pGVar10 = pGVar9[IDMNGAEOCBB];
        UtilityClass.SetActiveSafe(pGVar10, !(bVar1));
        pUVar11 = this.LEFHDBGBKNG;
        pGVar10 = pUVar11[IDMNGAEOCBB].gameObject;
        UtilityClass.SetActiveSafe(pGVar10, !(bVar1));
        var selected = IDMNGAEOCBB;
        pUVar11 = this.LEFHDBGBKNG;
        GKMEFHBPPKM = pUVar11[IDMNGAEOCBB].onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            GameObject[] pGVar2;
            GameObject pGVar3;
            UIButton[] pUVar4;

            pGVar2 = this.AEIKNLPACNK;
            pGVar3 = pGVar2[selected];
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar4 = this.LEFHDBGBKNG;
            pGVar3 = pUVar4[selected].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            return;
        });
        if (!(bVar1))
        {
            if ((IDMNGAEOCBB) == (0))
            {
                FGNBLEPEEJI = 0;
                while (true)
                {
                    if ((this.BJDIJACMBII.Length) <= (FGNBLEPEEJI))
                    {
                        break;
                    }
                    pGVar13 = this.BJDIJACMBII;
                    var GStack_168 = pGVar13[FGNBLEPEEJI];
                    this.SetStageSlot(GStack_168, FGNBLEPEEJI);
                    FGNBLEPEEJI = (FGNBLEPEEJI) + (1);
                }
                iVar2 = this.KNAOIKLBONA.Count;
                if ((this.BJDIJACMBII.Length) < (iVar2))
                {
                    iVar4 = this.BJDIJACMBII.Length;
                    while (true)
                    {
                        iVar2 = this.KNAOIKLBONA.Count;
                        if ((iVar2) <= (iVar4))
                        {
                            break;
                        }
                        var pDVar6 = this.KNAOIKLBONA[iVar4];
                        pGVar10 = pDVar6.gameObject;
                        UtilityClass.SetActiveSafe(pGVar10, false);
                        iVar4 = (iVar4) + (1);
                    }
                }
                pUVar8 = this.KKNLALIODLO;
                this_02 = pUVar8[IDMNGAEOCBB];
                pUVar12 = this.MKAFBIPKBEB;
                iVar4 = (int)((this.BJDIJACMBII.Length) * (pUVar12[IDMNGAEOCBB].cellHeight));
            }
            else
            {
                iVar4 = 0;
                while (true)
                {
                    iVar2 = this.BFJDIEFEODA.Count;
                    if ((iVar2) <= (iVar4))
                    {
                        break;
                    }
                    var auStack_198 = this.BFJDIEFEODA[iVar4];
                    var auStack_1d0 = auStack_198;
                    this.SetGradeSlot(auStack_1d0, iVar4);
                    iVar4 = (iVar4) + (1);
                }
                iVar2 = this.DLLLKEOHIFP.Count;
                iVar3 = this.BFJDIEFEODA.Count;
                if ((iVar3) < (iVar2))
                {
                    iVar4 = this.BFJDIEFEODA.Count;
                    while (true)
                    {
                        iVar2 = this.DLLLKEOHIFP.Count;
                        if ((iVar2) <= (iVar4))
                        {
                            break;
                        }
                        var pDVar6 = this.DLLLKEOHIFP[iVar4];
                        pGVar10 = pDVar6.gameObject;
                        UtilityClass.SetActiveSafe(pGVar10, false);
                        iVar4 = (iVar4) + (1);
                    }
                }
                pUVar8 = this.KKNLALIODLO;
                this_02 = pUVar8[IDMNGAEOCBB];
                iVar2 = this.BFJDIEFEODA.Count;
                pUVar12 = this.MKAFBIPKBEB;
                iVar4 = (int)((iVar2) * (pUVar12[IDMNGAEOCBB].cellHeight));
            }
            this_02.height = (iVar4) + (10);
            pUVar12 = this.MKAFBIPKBEB;
            pUVar7 = pUVar12[IDMNGAEOCBB];
            pUVar7.Reposition();
        }
        return;
    }

    public List<CharacterRankObj> Parse(Dictionary<string, object> KPKFOPLHEJN)
    {
        int iVar2;
        List<CharacterRankObj> this_00;
        List<object> this_01;
        Dictionary<string, object> pDVar3;
        object pUVar4;
        List<object> this_02;
        List<object> this_03;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        int index_00;
        int index_01;
        CharacterRankObj item;

        this_00 = new();
        this_01 = KPKFOPLHEJN["boss_list"] as List<object>;
        index = 0;
        do
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (index))
            {
                return this_00;
            }
            pDVar3 = this_01[index] as Dictionary<string, object>;
            pUVar4 = pDVar3["boss_id"];
            iVar2 = Convert.ToInt32(pUVar4);
            if ((iVar2) == (this.GBDHEKJGKCI.mID))
            {
                this_02 = pDVar3["grade_list"] as List<object>;
                index_00 = 0;
                while (true)
                {
                    iVar2 = this_02.Count;
                    if ((iVar2) <= (index_00))
                    {
                        break;
                    }
                    pDVar3 = this_02[index_00] as Dictionary<string, object>;
                    pUVar4 = pDVar3["grade_id"];
                    iVar2 = Convert.ToInt32(pUVar4);
                    if ((iVar2) == (this.EJGIDCPOEDL.mWorldboss_grade))
                    {
                        this_03 = pDVar3["char_list"] as List<object>;
                        index_01 = 0;
                        while (true)
                        {
                            iVar2 = this_03.Count;
                            if ((iVar2) <= (index_01))
                            {
                                break;
                            }
                            GDCDAPAAKAG = this_03[index_01] as Dictionary<string, object>;
                            if ((GDCDAPAAKAG) != (null))
                            {
                                item = ServerObjectParser.ParseCharacterRankObj(GDCDAPAAKAG);
                                this_00.Add(item);
                            }
                            index_01 = (index_01) + (1);
                        }
                    }
                    index_00 = (index_00) + (1);
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetGradeSlot(WorldBoss_Grade IHPAGGKEFLD, int FGNBLEPEEJI)
    {
        int iVar1;
        DropListSlot this_00;
        GameObject pGVar2;
        string value;
        Transform pTVar4;
        GameObject[] pGVar5;
        GameObject pUVar6;
        Transform[] pTVar7;
        Vector3 value_00;

        iVar1 = this.DLLLKEOHIFP.Count;
        if ((FGNBLEPEEJI) < (iVar1))
        {
            this_00 = this.DLLLKEOHIFP[FGNBLEPEEJI];
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
        }
        else
        {
            pGVar5 = this.APMOJHFCDNK;
            pUVar6 = pGVar5[1];
            pUVar6 = GameObject.Instantiate<GameObject>(pUVar6);
            this_00 = pUVar6.AddComponent<DropListSlot>();
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            iVar1 = this.DLLLKEOHIFP.Count;
            value = UtilityClass.StrFormat("item_{0}", iVar1);
            this_00.name = value;
            pTVar4 = this_00.transform;
            pTVar7 = this.MGDABBANCJN;
            pTVar4.parent = pTVar7[1];
            pTVar4 = this_00.transform;
            value_00 = Vector3.one;
            pTVar4.localScale = value_00;
            this.DLLLKEOHIFP.Add(this_00);
        }
        var uStack_80 = IHPAGGKEFLD;
        iVar1 = this.EJGIDCPOEDL.mWorldboss_grade;
        var auStack_b0 = uStack_80;
        this_00.Set_1(auStack_b0, iVar1, (WorldBoss_Grade JPJMAICOPIE) =>
        {
            GameObject[] pGVar2;
            GameObject pGVar3;
            UIButton[] pUVar4;
            WorldBoss_Grade GStack_60;

            pGVar2 = this.AEIKNLPACNK;
            pGVar3 = pGVar2[1];
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar4 = this.LEFHDBGBKNG;
            pGVar3 = pUVar4[1].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            GStack_60 = JPJMAICOPIE;
            this.SetGrade(GStack_60);
            return;
        });
        return;
    }

    public void SetStageSlot(StageStr KGLIBNHAPHA, int FGNBLEPEEJI)
    {
        int iVar1;
        DropListSlot this_00;
        GameObject pGVar2;
        string value;
        Transform pTVar4;
        GameObject[] pGVar5;
        GameObject pUVar6;
        Transform[] pTVar7;
        Vector3 value_00;
        StageStr GStack_250;

        iVar1 = this.KNAOIKLBONA.Count;
        if ((FGNBLEPEEJI) < (iVar1))
        {
            this_00 = this.KNAOIKLBONA[FGNBLEPEEJI];
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
        }
        else
        {
            pGVar5 = this.APMOJHFCDNK;
            pUVar6 = pGVar5[0];
            pUVar6 = GameObject.Instantiate<GameObject>(pUVar6);
            this_00 = pUVar6.AddComponent<DropListSlot>();
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            value = UtilityClass.StrFormat("item_{0}", this.KNAOIKLBONA.Count);
            this_00.name = value;
            pTVar4 = this_00.transform;
            pTVar7 = this.MGDABBANCJN;
            pTVar4.parent = pTVar7[0];
            pTVar4 = this_00.transform;
            value_00 = Vector3.one;
            pTVar4.localScale = value_00;
            this.KNAOIKLBONA.Add(this_00);
        }
        var aiStack_158 = KGLIBNHAPHA;
        iVar1 = this.GBDHEKJGKCI.mID;
        GStack_250 = aiStack_158;
        this_00.Set(GStack_250, iVar1, (StageStr JPJMAICOPIE) =>
        {
            GameObject[] pGVar2;
            GameObject pGVar3;
            UIButton[] pUVar4;
            WorldBoss_Grade GStack_60;

            pGVar2 = this.AEIKNLPACNK;
            pGVar3 = pGVar2[0];
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar4 = this.LEFHDBGBKNG;
            pGVar3 = pUVar4[0].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            this.GBDHEKJGKCI = JPJMAICOPIE;
            GStack_60 = this.EJGIDCPOEDL;
            this.SetGrade(GStack_60);
            return;
        });
        return;
    }
}