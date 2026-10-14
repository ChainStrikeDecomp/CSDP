using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

[CanBack]
public class UI_Dungeon_TacticsInfoPopup : BaseSubUI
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
    private List<DropListSlot> IKBAPMMLKFI;
    private List<DropListSlot> KNAOIKLBONA;
    private UI_UPGridReuse OKANNJAGFLH;
    private GameObject HPHCIBKIDLH;
    private List<GameDefine.CharacterRankObj> KMICKNADODO;
    private GameDefine.ChapterStr IECNAHFNILP;
    private GameDefine.ChapterStr[] NFJCHGNGFIG;
    private GameDefine.StageStr GBDHEKJGKCI;
    private List<GameDefine.StageStr> JDDKHGAKNBH;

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

        public void Set_1(StageStr KGLIBNHAPHA, int HIJNAOONJJF, Action<StageStr> IMNLGCBEHJF)
        {
            int iVar1;
            TableManager pTVar3;
            string LNENGBAHBKI;
            GameObject BGPFPBHEKJL;
            UILabel[] pUVar4;
            UILabel pUVar5;
            List<EventDelegate> GKMEFHBPPKM;
            string LNENGBAHBKI_00;

            var setStage = IMNLGCBEHJF;
            var auStack_148 = KGLIBNHAPHA;
            var stage = auStack_148;
            GKMEFHBPPKM = this.GEEBCHFPLPA.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                StageStr GStack_128;

                var this_00 = setStage;
                var auStack_220 = stage;
                GStack_128 = auStack_220;
                this_00.Invoke(GStack_128);
                return;
            });
            pUVar4 = this.DDNLDGNMECP;
            pUVar5 = pUVar4[0];
            if (stage.mTicket_type == EGAME_GOODS_TYPE.PVE_TICKET)
            {
                pUVar5.text = stage.mStage_NameStr;
                pUVar4 = this.DDNLDGNMECP;
                pUVar5 = pUVar4[1];
                LNENGBAHBKI_00 = stage.mStage_NameStr;
            }
            else
            {
                pTVar3 = TableManager.Instance;
                LNENGBAHBKI = pTVar3.GetDescription("advanced_dunegeon_03");
                pUVar5.text = LNENGBAHBKI;
                pUVar4 = this.DDNLDGNMECP;
                pUVar5 = pUVar4[1];
                pTVar3 = TableManager.Instance;
                LNENGBAHBKI_00 = pTVar3.GetDescription("advanced_dunegeon_03");
            }
            pUVar5.text = LNENGBAHBKI_00;
            BGPFPBHEKJL = this.AJFHKKHAJKB;
            iVar1 = stage.mID;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (HIJNAOONJJF));
            return;
        }

        public void Set(ChapterStr PGMCCKBHNJN, int HIJNAOONJJF, Action<ChapterStr> JPGPDLFDICI)
        {
            int iVar1;
            TableManager pTVar3;
            string pSVar4;
            GameObject BGPFPBHEKJL;
            List<EventDelegate> GKMEFHBPPKM;
            UILabel[] pUVar5;
            UILabel pUVar6;
            
            var setChapter = JPGPDLFDICI;
            var auStack_d8 = PGMCCKBHNJN;
            var chapter = auStack_d8;
            GKMEFHBPPKM = this.GEEBCHFPLPA.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                ChapterStr GStack_b8;

                var this_00 = setChapter;
                var auStack_140 = chapter;
                GStack_b8 = auStack_140;
                this_00.Invoke(GStack_b8);
                return;
            });
            var DACPJPKFMAG = chapter.mTapNameTableIDStr;
            if (chapter.mType != ChapterType.Legend_Material)
            {
                DACPJPKFMAG = UtilityClass.StrFormat("{0}_short", DACPJPKFMAG);
            }
            pUVar5 = this.DDNLDGNMECP;
            pUVar6 = pUVar5[0];
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription(DACPJPKFMAG);
            pUVar6.text = pSVar4;
            pUVar5 = this.DDNLDGNMECP;
            pUVar6 = pUVar5[1];
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription(DACPJPKFMAG);
            pUVar6.text = pSVar4;
            BGPFPBHEKJL = this.AJFHKKHAJKB;
            iVar1 = chapter.mID;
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
            ELEGEND_CHAR_TYPE iVar1;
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
            iVar1 = character.mLegendType;
            UtilityClass.SetActiveSafe(pGVar9, (iVar1) != ELEGEND_CHAR_TYPE.NONE);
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
            UtilityClass.SetActiveSafe(pGVar9, ((FGNBLEPEEJI) - (1U)) < (2));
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

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                        EEMBMICGNJJ = character.mID;
                        this_01.Init(EEMBMICGNJJ, 1, false, new());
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
        UIButton pUVar12;
        UISprite[] pUVar13;
        UISprite pUVar14;
        Callback this_01;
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
        var pUVar12_00 = pTVar8[0].GetComponent<UIGrid>();
        pUVar11[0] = pUVar12_00;
        pTVar8 = this.MGDABBANCJN;
        pUVar12_00 = pTVar8[1].GetComponent<UIGrid>();
        pUVar11[1] = pUVar12_00;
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
            var pUVar12_01 = pTVar1.GetComponent<UI_UPGridReuse>();
            this.OKANNJAGFLH = pUVar12_01;
            pUVar12_01.InitSlots<TacticsSlot>(this.InitTacticsSlot);
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Default/Icon_List");
            pGVar10 = pTVar1.gameObject;
            this.HPHCIBKIDLH = pGVar10;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
            pUVar12 = pTVar1.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar12.onClick;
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

    public UI_Dungeon_TacticsInfoPopup()
    {
        List<DropListSlot> pLVar1;
        List<CharacterRankObj> this_00;

        pLVar1 = new();
        this.IKBAPMMLKFI = pLVar1;
        pLVar1 = new();
        this.KNAOIKLBONA = pLVar1;
        this_00 = new();
        this.KMICKNADODO = this_00;
        return;
    }

    public void ClickBack()
    {
        eMAIN_UI UVar2;
        UIManager pUVar3;
        UI_Dungeon_Awaken this_00;

        pUVar3 = UIManager.Instance;
        UVar2 = pUVar3.GetCurrentMainUiType();
        if ((UVar2) == (UIManager.eMAIN_UI.UI_Dungeon_Awaken))
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetCurrentMainUI() as UI_Dungeon_Awaken;
            this_00.SetActiveFx(true, false);
        }
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Dungeon_TacticsInfoPopup);
            return;
        }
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
        TableManager this_00;
        ChapterStr[] pGVar1;
        ChapterStr GStack_b8;

        this_00 = TableManager.Instance;
        pGVar1 = this_00.GetChapters(NDJBMIIJLCH);
        this.NFJCHGNGFIG = pGVar1;
        GStack_b8 = pGVar1[0];
        this.SetChapter(GStack_b8);
        return;
    }

    public void SetChapter(ChapterStr PGMCCKBHNJN)
    {
        bool bVar1;
        TableManager pTVar2;
        List<StageStr> pLVar3;
        StageStr GStack_230;
        StageStr GStack_138;

        this.IECNAHFNILP = PGMCCKBHNJN;
        pTVar2 = TableManager.Instance;
        pLVar3 = pTVar2.GetStageList(this.IECNAHFNILP.mID);
        this.JDDKHGAKNBH = pLVar3;
        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("DungeonEquipHardHide");
        if (bVar1)
        {
            pLVar3 = this.JDDKHGAKNBH;
            pLVar3.RemoveAll((StageStr LGMPNDOONNL) =>
            {
                int uVar1;

                uVar1 = (LGMPNDOONNL.mID) - (0x14be);
                if ((uVar1) < (0x15))
                {
                    return uVar1 == 0 || uVar1 == 10 || uVar1 == 20;
                }
                return false;
            });
        }
        GStack_138 = this.JDDKHGAKNBH[0];
        GStack_230 = GStack_138;
        this.SetStage(GStack_230);
        return;
    }

    public void SetStage(StageStr KGLIBNHAPHA)
    {
        GameObject BGPFPBHEKJL;
        TableManager pTVar3;
        UIButton[] pUVar4;
        List<EventDelegate> pLVar5;
        string pSVar6;
        ChapterStr[] pGVar7;
        UILabel[] pUVar8;
        UILabel pUVar9;

        this.GBDHEKJGKCI = KGLIBNHAPHA;
        pUVar4 = this.NFILMAPLOJP;
        BGPFPBHEKJL = pUVar4[0].gameObject;
        pGVar7 = this.NFJCHGNGFIG;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (1) < (pGVar7.Length));
        if ((1) < (this.NFJCHGNGFIG.Length))
        {
            pUVar4 = this.NFILMAPLOJP;
            pLVar5 = pUVar4[0].onClick;
            EventDelegate.Set(pLVar5, () =>
            {
                this.ClickDropList(0);
                return;
            });
            pSVar6 = this.IECNAHFNILP.mTapNameTableIDStr;
            if ((this.IECNAHFNILP.mType) != ChapterType.Legend_Material)
            {
                pSVar6 = UtilityClass.StrFormat("{0}_short", pSVar6);
            }
            pUVar8 = this.BFAHKOIOLHM;
            pUVar9 = pUVar8[0];
            pTVar3 = TableManager.Instance;
            pSVar6 = pTVar3.GetDescription(pSVar6);
            pUVar9.text = pSVar6;
        }
        pUVar4 = this.NFILMAPLOJP;
        pLVar5 = pUVar4[1].onClick;
        EventDelegate.Set(pLVar5, () =>
        {
            this.ClickDropList(1);
            return;
        });
        pUVar8 = this.BFAHKOIOLHM;
        if ((pUVar8) != (null))
        {
            pUVar9 = pUVar8[1];
            string method_00 = string.Empty;
            if ((this.GBDHEKJGKCI.mTicket_type) == EGAME_GOODS_TYPE.PVE_TICKET)
            {
                method_00 = this.GBDHEKJGKCI.mStage_NameStr;
            }
            else
            {
                pTVar3 = TableManager.Instance;
                method_00 = pTVar3.GetDescription("advanced_dunegeon_03");
            }
            pUVar9.text = method_00;
            this.SetTacticsSlot();
            return;
        }
    }

    public void SetTacticsSlot()
    {
        int BOPIODIANLI;
        NetworkManager this_00;
        HttpData_DungeonClearInfo this_01;

        this_00 = NetworkManager.Instance;
        BOPIODIANLI = this.GBDHEKJGKCI.mID;
        this_01 = new(BOPIODIANLI);
        this_00.SendPacket<HttpData_DungeonClearInfo>(this_01, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            bool bVar2;
            int iVar3;
            List<object> this_00;
            Dictionary<string, object> GDCDAPAAKAG;
            GameObject BGPFPBHEKJL;
            int index;
            List<CharacterRankObj> this_01;
            CharacterRankObj item;

            bVar2 = KPKFOPLHEJN.ContainsKey("character_rank_list");
            if (bVar2)
            {
                this_00 = KPKFOPLHEJN["character_rank_list"] as List<object>;
            }
            else
            {
                this_00 = new();
            }
            this.KMICKNADODO.Clear();
            index = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                GDCDAPAAKAG = this_00[index] as Dictionary<string, object>;
                if ((GDCDAPAAKAG) != (null))
                {
                    this_01 = this.KMICKNADODO;
                    item = ServerObjectParser.ParseCharacterRankObj(GDCDAPAAKAG);
                    this_01.Add(item);
                }
                index = (index) + (1);
            }
            iVar3 = this.KMICKNADODO.Count;
            if ((this.OKANNJAGFLH) != (null))
            {
                this.OKANNJAGFLH.UpdateSlotDatas(iVar3);
                BGPFPBHEKJL = this.HPHCIBKIDLH;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar3) < (1));
                return;
            }
        }, true);
        return;
    }

    public void ClickDropList(int IDMNGAEOCBB)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        DropListSlot pDVar6;
        UIGrid pUVar7;
        int FGNBLEPEEJI;
        UISprite[] pUVar8;
        UISprite this_02;
        GameObject[] pGVar9;
        GameObject pGVar10;
        UIButton[] pUVar11;
        List<EventDelegate> GKMEFHBPPKM;
        UIGrid[] pUVar12;
        ChapterStr[] pGVar13;
        StageStr GStack_2e8;
        StageStr GStack_1f0;
        ChapterStr GStack_f8;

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
                    if ((this.NFJCHGNGFIG.Length) <= (FGNBLEPEEJI))
                    {
                        break;
                    }
                    pGVar13 = this.NFJCHGNGFIG;
                    GStack_f8 = pGVar13[FGNBLEPEEJI];
                    this.SetChapterSlot(GStack_f8, FGNBLEPEEJI);
                    FGNBLEPEEJI = (FGNBLEPEEJI) + (1);
                }
                iVar2 = this.IKBAPMMLKFI.Count;
                if ((this.NFJCHGNGFIG.Length) < (iVar2))
                {
                    iVar4 = this.NFJCHGNGFIG.Length;
                    while (true)
                    {
                        iVar2 = this.IKBAPMMLKFI.Count;
                        if ((iVar2) <= (iVar4))
                        {
                            break;
                        }
                        pDVar6 = this.IKBAPMMLKFI[iVar4];
                        pGVar10 = pDVar6.gameObject;
                        UtilityClass.SetActiveSafe(pGVar10, false);
                        iVar4 = (iVar4) + (1);
                    }
                }
                pUVar8 = this.KKNLALIODLO;
                this_02 = pUVar8[IDMNGAEOCBB];
                pUVar12 = this.MKAFBIPKBEB;
                iVar4 = (int)((this.NFJCHGNGFIG.Length) * (pUVar12[IDMNGAEOCBB].cellHeight));
            }
            else
            {
                iVar4 = 0;
                while (true)
                {
                    iVar2 = this.JDDKHGAKNBH.Count;
                    if ((iVar2) <= (iVar4))
                    {
                        break;
                    }
                    GStack_1f0 = this.JDDKHGAKNBH[iVar4];
                    GStack_2e8 = GStack_1f0;
                    this.SetStageSlot(GStack_2e8, iVar4);
                    iVar4 = (iVar4) + (1);
                }
                iVar2 = this.KNAOIKLBONA.Count;
                iVar3 = this.JDDKHGAKNBH.Count;
                if ((iVar3) < (iVar2))
                {
                    iVar4 = this.JDDKHGAKNBH.Count;
                    while (true)
                    {
                        iVar2 = this.KNAOIKLBONA.Count;
                        if ((iVar2) <= (iVar4))
                        {
                            break;
                        }
                        pDVar6 = this.KNAOIKLBONA[iVar4];
                        pGVar10 = pDVar6.gameObject;
                        UtilityClass.SetActiveSafe(pGVar10, false);
                        iVar4 = (iVar4) + (1);
                    }
                }
                pUVar8 = this.KKNLALIODLO;
                this_02 = pUVar8[IDMNGAEOCBB];
                iVar2 = this.JDDKHGAKNBH.Count;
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
            pUVar6 = pGVar5[1];
            pUVar6 = Instantiate<GameObject>(pUVar6);
            this_00 = pUVar6.AddComponent<DropListSlot>();
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            value = UtilityClass.StrFormat("item_{0}", this.KNAOIKLBONA.Count);
            this_00.name = value;
            pTVar4 = this_00.transform;
            pTVar7 = this.MGDABBANCJN;
            pTVar4.parent = pTVar7[1];
            pTVar4 = this_00.transform;
            value_00 = Vector3.one;
            pTVar4.localScale = value_00;
            this.KNAOIKLBONA.Add(this_00);
        }
        var aiStack_158 = KGLIBNHAPHA;
        iVar1 = this.GBDHEKJGKCI.mID;
        GStack_250 = aiStack_158;
        this_00.Set_1(GStack_250, iVar1, (StageStr JPJMAICOPIE) =>
        {
            GameObject[] pGVar2;
            GameObject pGVar3;
            UIButton[] pUVar4;
            StageStr GStack_128;

            pGVar2 = this.AEIKNLPACNK;
            pGVar3 = pGVar2[1];
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar4 = this.LEFHDBGBKNG;
            pGVar3 = pUVar4[1].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            GStack_128 = JPJMAICOPIE;
            this.SetStage(GStack_128);
            return;
        });
        return;
    }

    public void SetChapterSlot(ChapterStr PGMCCKBHNJN, int FGNBLEPEEJI)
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
        ChapterStr GStack_170;

        iVar1 = this.IKBAPMMLKFI.Count;
        if ((FGNBLEPEEJI) < (iVar1))
        {
            this_00 = this.IKBAPMMLKFI[FGNBLEPEEJI];
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
        }
        else
        {
            pGVar5 = this.APMOJHFCDNK;
            pUVar6 = pGVar5[0];
            pUVar6 = Instantiate<GameObject>(pUVar6);
            this_00 = pUVar6.AddComponent<DropListSlot>();
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            value = UtilityClass.StrFormat("item_{0}", this.IKBAPMMLKFI.Count);
            this_00.name = value;
            pTVar4 = this_00.transform;
            pTVar7 = this.MGDABBANCJN;
            pTVar4.parent = pTVar7[0];
            pTVar4 = this_00.transform;
            value_00 = Vector3.one;
            pTVar4.localScale = value_00;
            this.IKBAPMMLKFI.Add(this_00);
        }
        var aiStack_e8 = PGMCCKBHNJN;
        iVar1 = this.IECNAHFNILP.mID;
        GStack_170 = aiStack_e8;
        this_00.Set(GStack_170, iVar1, (ChapterStr JPJMAICOPIE) =>
        {
            GameObject[] pGVar2;
            GameObject pGVar3;
            UIButton[] pUVar4;
            ChapterStr GStack_b8;

            pGVar2 = this.AEIKNLPACNK;
            pGVar3 = pGVar2[0];
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar4 = this.LEFHDBGBKNG;
            pGVar3 = pUVar4[0].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            GStack_b8 = JPJMAICOPIE;
            this.SetChapter(GStack_b8);
            return;
        });
        return;
    }
}