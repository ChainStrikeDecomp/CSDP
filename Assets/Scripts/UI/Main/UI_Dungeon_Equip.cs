using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;

public class UI_Dungeon_Equip : BaseMainUI
{
    private Transform JJMOAMBLDHO;
    private GameObject IPCIGFNMKGJ;
    private List<ChapterSlot> IKBAPMMLKFI;
    private UITable CCNBFGLJDCA;
    private Transform ACMMHFCHHGL;
    private Vector3 HKPCNIOALNI;
    private Vector3 FJFOBJHDJEH;
    private GameObject PIOLMCOPCBI;
    private GameObject NELPNOHAGDB;
    private WaitForFixedUpdate JJFJAOLHCAM;

    private class ChapterSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UISprite PKBLONKONNK;
        private UISprite FFNLCICBJCC;
        private UISprite CHKBBKCOKNN;
        private GameObject BPMBKBIENND;
        private GameObject DDNKAFKLMOD;
        private UILabel LJGPIBIDCMC;
        private Transform JJGKDMINDIP;
        private UIGrid ONNNCFAMIFI;
        private GameObject LJOOHKJPCLL;
        private List<StageSlot> KNAOIKLBONA;
        private int LAKCHBIFDOA;
        private GameDefine.ChapterStr DLOCLEDHCED;
        private Action IKLAHHGLPHD;
        private Action LBEKAJNKGME;
        private bool MNGMLLKELKP;

        public void Awake()
        {
            UPResourceManager pUVar1;
            Transform pTVar2;
            UIButton pUVar3;
            UISprite pUVar4;
            GameObject pGVar5;
            UILabel pUVar6;
            List<EventDelegate> GKMEFHBPPKM;

            pUVar1 = UPResourceManager.Instance;
            pUVar1.PreLoadBattlePawnResource_SaveData();
            pTVar2 = this.transform;
            this.JJMOAMBLDHO = pTVar2;
            pTVar2 = pTVar2.Find("Bg_frame/Bg_Img");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar3.onClick;
            EventDelegate.Set(GKMEFHBPPKM, this.ClickButton);
            pTVar2 = this.JJMOAMBLDHO.Find("Cha");
            pUVar4 = pTVar2.GetComponent<UISprite>();
            this.PKBLONKONNK = pUVar4;
            pTVar2 = this.JJMOAMBLDHO.Find("Cha/Light");
            pUVar4 = pTVar2.GetComponent<UISprite>();
            this.CHKBBKCOKNN = pUVar4;
            pTVar2 = this.JJMOAMBLDHO.Find("Bg_frame/Bg_Img");
            pUVar4 = pTVar2.GetComponent<UISprite>();
            this.FFNLCICBJCC = pUVar4;
            pTVar2 = this.JJMOAMBLDHO.Find("Bg_frame/Tit_bg/Arrow_Down");
            pGVar5 = pTVar2.gameObject;
            this.BPMBKBIENND = pGVar5;
            pTVar2 = this.JJMOAMBLDHO.Find("Bg_frame/Tit_bg/Arrow_Up");
            pGVar5 = pTVar2.gameObject;
            this.DDNKAFKLMOD = pGVar5;
            pTVar2 = this.JJMOAMBLDHO.Find("Bg_frame/Tit_bg/Label_Tit");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar6;
            pTVar2 = this.JJMOAMBLDHO.Find("StageList");
            this.JJGKDMINDIP = pTVar2;
            var pUVar3_00 = pTVar2.GetComponent<UIGrid>();
            this.ONNNCFAMIFI = pUVar3_00;
            pTVar2 = this.JJMOAMBLDHO.Find("StageSlot");
            pGVar5 = pTVar2.gameObject;
            this.LJOOHKJPCLL = pGVar5;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pUVar1 = UPResourceManager.Instance;
            pUVar1.PreLoadBattlePawnResource(0x2e645);
            pUVar1 = UPResourceManager.Instance;
            pUVar1.PreLoadBattlePawnResource(0x2e645);
            pUVar1 = UPResourceManager.Instance;
            pUVar1.PreLoadBattlePawnResource(0x2e645);
            return;
        }

        public ChapterSlot()
        {
            List<StageSlot> this_00;

            this_00 = new();
            this.KNAOIKLBONA = this_00;
            return;
        }

        public void ClickButton()
        {
            if ((this.MNGMLLKELKP) != (false))
            {
                this.CloseStages();
                return;
            }
            this.OpenStages();
            return;
        }

        public void CloseStages()
        {
            bool bVar2;
            GameObject pGVar3;
            UIManager this_00;
            UI_Dungeon_Equip this_01;

            pGVar3 = this.ONNNCFAMIFI.gameObject;
            bVar2 = pGVar3.activeSelf;
            pGVar3 = this.ONNNCFAMIFI.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            if (bVar2)
            {
                this.LBEKAJNKGME.Invoke();
                this_00 = UIManager.Instance;
                this_01 = this_00.GetCurrentMainUI() as UI_Dungeon_Equip;
                this_01.SetSpring(-(1));
            }
            this.MNGMLLKELKP = false;
            pGVar3 = this.BPMBKBIENND;
            UtilityClass.SetActiveSafe(pGVar3, false);
            UtilityClass.SetActiveSafe(this.DDNKAFKLMOD, true);
            return;
        }

        public void OpenStages()
        {
            GameObject BGPFPBHEKJL;
            UIManager this_00;
            UI_Dungeon_Equip this_01;

            this.IKLAHHGLPHD.Invoke();
            BGPFPBHEKJL = this.ONNNCFAMIFI.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this.LBEKAJNKGME.Invoke();
            this.MNGMLLKELKP = true;
            UtilityClass.SetActiveSafe(this.BPMBKBIENND, true);
            UtilityClass.SetActiveSafe(this.DDNKAFKLMOD, false);
            this_00 = UIManager.Instance;
            this_01 = this_00.GetCurrentMainUI() as UI_Dungeon_Equip;
            this_01.SetSpring(this.LAKCHBIFDOA);
            return;
        }

        public void Set(ChapterStr PGMCCKBHNJN, Action MACIPCPBHJN, Action BNECKDDMOAP, int IDMNGAEOCBB)
        {
            bool bVar1;
            int iVar2;
            string pSVar4;
            TableManager pTVar5;
            List<StageStr> this_00;
            GameObject BGPFPBHEKJL;
            UIGrid pUVar7;
            int index;
            UISprite pUVar8;
            StageStr GStack_250;
            StageStr GStack_158;
            int iStack_58;
            int iStack_54;

            this.DLOCLEDHCED = PGMCCKBHNJN;
            this.IKLAHHGLPHD = MACIPCPBHJN;
            this.LBEKAJNKGME = BNECKDDMOAP;
            pSVar4 = UtilityClass.StrFormat("UI/Atlas/atlas_dungeon_Boss_{0}_A#Boss_{0}", PGMCCKBHNJN.mID);
            pUVar8 = this.PKBLONKONNK;
            UIUtilityClass.SetSprite(pSVar4, pUVar8);
            iStack_54 = PGMCCKBHNJN.mID;
            pUVar8 = this.FFNLCICBJCC;
            pSVar4 = UtilityClass.StrFormat("ui_boss_bg{0}", iStack_54);
            pUVar8.spriteName = pSVar4;
            iStack_58 = PGMCCKBHNJN.mID;
            pUVar8 = this.CHKBBKCOKNN;
            pSVar4 = UtilityClass.StrFormat("ui_boss_light{0}", iStack_58);
            pUVar8.spriteName = pSVar4;
            UtilityClass.SetActiveSafe(this.BPMBKBIENND, false);
            UtilityClass.SetActiveSafe(this.DDNKAFKLMOD, true);
            this.LJGPIBIDCMC.text = this.DLOCLEDHCED.mTapNameStr;
            pTVar5 = TableManager.Instance;
            this_00 = pTVar5.GetStageList(this.DLOCLEDHCED.mID);
            pTVar5 = TableManager.Instance;
            bVar1 = pTVar5.IsBlockedFunctionControl("DungeonEquipHardHide");
            if (bVar1)
            {
                this_00.RemoveAll((StageStr LGMPNDOONNL) =>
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
            index = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                GStack_158 = this_00[index];
                GStack_250 = GStack_158;
                this.AddStage(GStack_250);
                index = (index) + (1);
            }
            pUVar7 = this.ONNNCFAMIFI;
            pUVar7.Reposition();
            BGPFPBHEKJL = this.ONNNCFAMIFI.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            this.LAKCHBIFDOA = IDMNGAEOCBB;
            return;
        }

        public void SetChapterReady(ChapterStr PGMCCKBHNJN)
        {
            int iVar1;
            StageSlot this_00;
            GameInfo this_01;
            int index;
            StageStr GStack_250;
            StageStr GStack_158;

            if ((PGMCCKBHNJN.mID) == (this.DLOCLEDHCED.mID))
            {
                this.OpenStages();
                index = 0;
                while (true)
                {
                    iVar1 = this.KNAOIKLBONA.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    this_00 = this.KNAOIKLBONA[index];
                    this_01 = GameInfo.Instance;
                    GStack_158 = this_01.CurrentStage;
                    GStack_250 = GStack_158;
                    this_00.SetStageReady(GStack_250);
                    index = (index) + (1);
                }
            }
            return;
        }

        public void AddStage(StageStr KGLIBNHAPHA)
        {
            bool JGNLHAHAMGK;
            GameInfo this_00;
            StageSlot this_01;
            GameObject BGPFPBHEKJL;
            string value;
            Transform pTVar1;
            GameObject pUVar2;
            Vector3 value_00;
            StageStr GStack_368;
            ChapterStr GStack_270;
            int iStack_64;

            this_00 = GameInfo.Instance;
            JGNLHAHAMGK = this_00.IsClearedStage(KGLIBNHAPHA.mOpen_condition, true);
            pUVar2 = this.LJOOHKJPCLL;
            pUVar2 = GameObject.Instantiate<GameObject>(pUVar2);
            this_01 = pUVar2.AddComponent<StageSlot>();
            BGPFPBHEKJL = this_01.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            iStack_64 = this.KNAOIKLBONA.Count;
            value = UtilityClass.StrFormat("item_{0}", iStack_64);
            this_01.name = value;
            pTVar1 = this_01.transform;
            pTVar1.parent = this.JJGKDMINDIP;
            pTVar1 = this_01.transform;
            value_00 = Vector3.one;
            pTVar1.localScale = value_00;
            var auStack_f0 = this.DLOCLEDHCED;
            var auStack_1e8 = KGLIBNHAPHA;
            GStack_270 = auStack_f0;
            GStack_368 = auStack_1e8;
            this_01.Set(GStack_270, GStack_368, JGNLHAHAMGK);
            this.KNAOIKLBONA.Add(this_01);
            return;
        }
    }

    private class StageSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private GameObject BBMIHHJDODE;
        private GameObject OLENICHMCMC;
        private UILabel LJGPIBIDCMC;
        private GameDefine.StageStr BMLIHKIJGII;
        private GameDefine.ChapterStr DLOCLEDHCED;
        private GameObject CMCMKNOHBHI;
        private GameObject PBNCLEENEDM;
        private GameObject FOKNJNJGDFM;
        private GameObject PDJGLNOPJIA;
        private GameObject CIGHKEFNMNE;

        public void Awake()
        {
            Transform pTVar1;
            GameObject pGVar2;
            UILabel pUVar3;
            UIButton pUVar4;
            TableManager this_01;
            string LNENGBAHBKI;
            List<EventDelegate> GKMEFHBPPKM;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pTVar1 = pTVar1.Find("Lock_Icon");
            pGVar2 = pTVar1.gameObject;
            this.BBMIHHJDODE = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Left_bg/Icon_Open/Icon_Closed");
            pGVar2 = pTVar1.gameObject;
            this.OLENICHMCMC = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Label");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn");
            pUVar4 = pTVar1.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar4.onClick;
            EventDelegate.Set(GKMEFHBPPKM, this.ClickButton);
            pTVar1 = this.JJMOAMBLDHO.Find("Btn/Label");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("evolve_dungeon_txt_09");
            pUVar3.text = LNENGBAHBKI;
            pTVar1 = this.JJMOAMBLDHO.Find("Left_bg");
            pGVar2 = pTVar1.gameObject;
            this.CMCMKNOHBHI = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("StageSlot_HighClass");
            pGVar2 = pTVar1.gameObject;
            this.PBNCLEENEDM = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("StageSlot_HighClass/Left_bg_hard/Icon_Open/Icon_Closed");
            pGVar2 = pTVar1.gameObject;
            this.FOKNJNJGDFM = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn/Sprite");
            pGVar2 = pTVar1.gameObject;
            this.PDJGLNOPJIA = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn/Icon_key");
            pGVar2 = pTVar1.gameObject;
            this.CIGHKEFNMNE = pGVar2;
            return;
        }

        public void ClickButton()
        {
            bool bVar1;
            CommonMessageBox pCVar2;
            TableManager pTVar3;
            string pSVar4;
            UserInfo this_00;
            DungeonEnterLimitLogObj GStack_38;

            bVar1 = this.BBMIHHJDODE.activeSelf;
            if (bVar1)
            {
                pCVar2 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                if ((pTVar3) != (null))
                {
                    pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_01");
                    if ((pCVar2) != (null))
                    {
                        pCVar2.ShowOk(pSVar4, string.Empty, string.Empty, null);
                        return;
                    }
                }
            }
            if ((this.BMLIHKIJGII.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
            {
                this_00 = UserInfo.Instance;
                GStack_38 = this_00.GetDungeonEnterLimitObj(21000);
                if (((GStack_38.mId) != (0)) && ((GStack_38.mLimitCount) < (1)))
                {
                    pCVar2 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    if ((pTVar3) != (null))
                    {
                        pSVar4 = pTVar3.GetDescription("advanced_dunegeon_04");
                        if ((pCVar2) != (null))
                        {
                            pCVar2.ShowOk(pSVar4, string.Empty, string.Empty, null);
                            return;
                        }
                    }
                }
            }
            this.OpenReadyUI();
            return;
        }

        public void OpenReadyUI()
        {
            bool bVar2;
            TableManager pTVar3;
            CommonMessageBox this_00;
            string NIALLLEJJJA;
            GameInfo pGVar4;
            UIManager this_01;
            UI_Ready this_02;
            StageStr GStack_350;

            pTVar3 = TableManager.Instance;
            bVar2 = pTVar3.IsBlockedFunctionControlInt("DungeonEquipDetail", this.BMLIHKIJGII.mID);
            if (bVar2)
            {
                this_00 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                return;
            }
            pGVar4 = GameInfo.Instance;
            var auStack_d8 = this.DLOCLEDHCED;
            var GStack_160 = auStack_d8;
            pGVar4.CurrentChapter = GStack_160;
            pGVar4 = GameInfo.Instance;
            var auStack_258 = this.BMLIHKIJGII;
            GStack_350 = auStack_258;
            pGVar4.CurrentStage = GStack_350;
            pGVar4 = GameInfo.Instance;
            pGVar4.CurrentComplex = this.DLOCLEDHCED.mGrade;
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Ready) as UI_Ready;
            this_02.Init();
            return;
        }

        public void SetStageReady(StageStr KGLIBNHAPHA)
        {
            bool bVar1;
            CommonMessageBox pCVar2;
            TableManager pTVar3;
            string pSVar4;
            UserInfo this_00;
            DungeonEnterLimitLogObj GStack_48;

            if ((KGLIBNHAPHA.mID) == (this.BMLIHKIJGII.mID))
            {
                bVar1 = this.BBMIHHJDODE.activeSelf;
                if (bVar1)
                {
                    pCVar2 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    if ((pTVar3) != (null))
                    {
                        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_01");
                        if ((pCVar2) != (null))
                        {
                            pCVar2.ShowOk(pSVar4, string.Empty, string.Empty, null);
                            return;
                        }
                    }
                }
                if ((KGLIBNHAPHA.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
                {
                    this_00 = UserInfo.Instance;
                    GStack_48 = this_00.GetDungeonEnterLimitObj(21000);
                    if (((GStack_48.mId) != (0)) && ((GStack_48.mLimitCount) < (1)))
                    {
                        pCVar2 = CommonMessageBox.Instance;
                        pTVar3 = TableManager.Instance;
                        if ((pTVar3) != (null))
                        {
                            pSVar4 = pTVar3.GetDescription("advanced_dunegeon_04");
                            if ((pCVar2) != (null))
                            {
                                pCVar2.ShowOk(pSVar4, string.Empty, string.Empty, null);
                                return;
                            }
                        }
                    }
                }
                this.OpenReadyUI();
            }
            return;
        }

        public void Set(ChapterStr PGMCCKBHNJN, StageStr KGLIBNHAPHA, bool JGNLHAHAMGK)
        {
            int iVar1;
            TableManager pTVar3;
            string pSVar4;
            bool bVar5;
            string ppSVar6;
            string[] BHHJNHCDMPF;
            UILabel pUVar7;
            GameObject pGVar8;

            this.BMLIHKIJGII = KGLIBNHAPHA;
            this.DLOCLEDHCED = PGMCCKBHNJN;
            pGVar8 = this.BBMIHHJDODE;
            bVar5 = !(JGNLHAHAMGK);
            UtilityClass.SetActiveSafe(pGVar8, bVar5);
            if ((this.BMLIHKIJGII.mTicket_type) == EGAME_GOODS_TYPE.PVE_TICKET)
            {
                pUVar7 = this.LJGPIBIDCMC;
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("stage_floor_name_0");
                BHHJNHCDMPF = KGLIBNHAPHA.mStage_number;
                pSVar4 = UtilityClass.StrFormat_6(pSVar4, BHHJNHCDMPF);
                pUVar7.text = pSVar4;
                UtilityClass.SetActiveSafe(this.CMCMKNOHBHI, true);
                UtilityClass.SetActiveSafe(this.PBNCLEENEDM, false);
                UtilityClass.SetActiveSafe(this.OLENICHMCMC, bVar5);
                UtilityClass.SetActiveSafe(this.PDJGLNOPJIA, true);
                pGVar8 = this.CIGHKEFNMNE;
                bVar5 = false;
            }
            else
            {
                iVar1 = this.BMLIHKIJGII.mID;
                if ((iVar1) == (0x14be))
                {
                    pUVar7 = this.LJGPIBIDCMC;
                    pTVar3 = TableManager.Instance;
                    ppSVar6 = "selectstage_0989";
                }
                else
                {
                    pUVar7 = this.LJGPIBIDCMC;
                    if ((iVar1) == (0x14c8))
                    {
                        pTVar3 = TableManager.Instance;
                        ppSVar6 = "selectstage_0990";
                    }
                    else
                    {
                        pTVar3 = TableManager.Instance;
                        ppSVar6 = "selectstage_0991";
                    }
                }
                pSVar4 = pTVar3.GetDescription(ppSVar6);
                pUVar7.text = pSVar4;
                pGVar8 = this.CMCMKNOHBHI;
                UtilityClass.SetActiveSafe(pGVar8, false);
                UtilityClass.SetActiveSafe(this.PBNCLEENEDM, true);
                UtilityClass.SetActiveSafe(this.FOKNJNJGDFM, bVar5);
                UtilityClass.SetActiveSafe(this.PDJGLNOPJIA, false);
                pGVar8 = this.CIGHKEFNMNE;
                bVar5 = true;
            }
            UtilityClass.SetActiveSafe(pGVar8, bVar5);
            return;
        }
    }

    public override void Awake()
    {
        int iVar4;
        Transform pTVar5;
        GameObject pGVar6;
        UIScrollView this_00;
        UIButton pUVar7;
        UILabel pUVar9;
        TableManager pTVar10;
        ChapterStr[] pGVar11;
        string pSVar13;
        UIWidget this_01;
        UIManager this_02;
        UI_ChatBar this_03;
        List<EventDelegate> pLVar15;
        GameTableDataStr GVar17;
        Vector3 VVar18;
        Vector3 VStack_70;

        base.Awake();
        pTVar5 = this.transform;
        this.JJMOAMBLDHO = pTVar5;
        pTVar5 = pTVar5.Find("Dungeon_Panel/Scroll View");
        pGVar6 = pTVar5.gameObject;
        this.PIOLMCOPCBI = pGVar6;
        this_00 = pGVar6.GetComponent<UIScrollView>();
        this_00.IsSpringContinue = true;
        pTVar5 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View/ChapterSlot");
        pGVar6 = pTVar5.gameObject;
        this.IPCIGFNMKGJ = pGVar6;
        UtilityClass.SetActiveSafe(pGVar6, false);
        pTVar5 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View/Table");
        this.ACMMHFCHHGL = pTVar5;
        var pUVar7_00 = pTVar5.GetComponent<UITable>();
        this.CCNBFGLJDCA = pUVar7_00;
        pTVar5 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Tactics");
        pUVar7 = pTVar5.GetComponent<UIButton>();
        pLVar15 = pUVar7.onClick;
        EventDelegate.Set(pLVar15, this.ClickTactics);
        pTVar5 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Reward");
        pUVar7 = pTVar5.GetComponent<UIButton>();
        pLVar15 = pUVar7.onClick;
        EventDelegate.Set(pLVar15, this.ClickReward);
        pTVar5 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar7 = pTVar5.GetComponent<UIButton>();
        pLVar15 = pUVar7.onClick;
        EventDelegate.Set(pLVar15, this.ClickBack);
        pTVar5 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        pUVar9 = pTVar5.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pGVar11 = pTVar10.GetChapters(ChapterType.Equipment);
        pUVar9.text = pGVar11[0].mChapter_NameStr;
        pTVar5 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Tactics/Label_Tactics");
        pUVar9 = pTVar5.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pSVar13 = pTVar10.GetDescription("cronous_tower_txt_05");
        pUVar9.text = pSVar13;
        pTVar5 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Reward/Label_No");
        pUVar9 = pTVar5.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pUVar9.text = pTVar10.GetDescription("cronous_tower_txt_06");
        this.Init();
        pTVar5 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View");
        VVar18 = pTVar5.localPosition;
        pGVar6 = this.IPCIGFNMKGJ;
        this.HKPCNIOALNI.x = VVar18.x;
        this.HKPCNIOALNI.y = VVar18.y;
        this.HKPCNIOALNI.z = VVar18.z;
        this_01 = pGVar6.GetComponent<UIWidget>();
        iVar4 = this_01.height;
        VStack_70 = new(0.0f, iVar4, 0.0f);
        pGVar6 = this.PIOLMCOPCBI;
        VVar18 = this.HKPCNIOALNI;
        this.FJFOBJHDJEH.x = VStack_70.x;
        this.FJFOBJHDJEH.y = VStack_70.y;
        this.FJFOBJHDJEH.z = VStack_70.z;
        SpringPanel.Begin(pGVar6, VVar18, 900.0f);
        pTVar5 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Tactics");
        pGVar6 = pTVar5.gameObject;
        pTVar10 = TableManager.Instance;
        GVar17 = pTVar10.GetGameInfo(0x927e6, 0);
        UtilityClass.SetActiveSafe(pGVar6, (GVar17.mValue01) == (1));
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Dungeon_Panel/Btn_chat");
        pUVar7 = pTVar5.GetComponent<UIButton>();
        pLVar15 = pUVar7.onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar5 = pUVar7.transform;
        this_03.Init_1(pTVar5, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        this_03.SetPanelDepth(4);
        pTVar5 = pUVar7.transform;
        pTVar5 = pTVar5.Find("Background/Badge");
        pGVar6 = pTVar5.gameObject;
        this.NELPNOHAGDB = pGVar6;
        UtilityClass.SetActiveSafe(pGVar6, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Dungeon_Panel/Group_Dungeon/UI_Dungeon_Equip_Btn_Material");
        pUVar7 = pTVar5.GetComponent<UIButton>();
        pTVar5 = pUVar7.transform;
        pTVar5 = pTVar5.Find("Label_Tactics");
        pUVar9 = pTVar5.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pSVar13 = pTVar10.GetDescription("guardianmanage_0103");
        pUVar9.text = pSVar13;
        pLVar15 = pUVar7.onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_Equip_MaterialPopup);
            return;
        });
        return;
    }

    public void Init()
    {
        bool bVar2;
        TableManager pTVar3;
        ChapterStr[] pGVar4;
        UIManager pUVar5;
        UI_TopInfo this_00;
        eGOODS[] MKIHBKGJBNC;
        int uVar7;
        ChapterStr GStack_d8;

        pTVar3 = TableManager.Instance;
        pGVar4 = pTVar3.GetChapters(ChapterType.Equipment);
        uVar7 = 0;
        while (true)
        {
            if ((pGVar4.Length) <= (uVar7))
            {
                break;
            }
            GStack_d8 = pGVar4[uVar7];
            this.AddChapter(GStack_d8, uVar7);
            uVar7 = (uVar7) + (1);
        }
        this.StartCoroutine("repositionTable");
        pUVar5 = UIManager.Instance;
        this_00 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        bVar2 = this_00 == null;
        if (bVar2)
        {
            pUVar5 = UIManager.Instance;
            this_00 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        }
        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControl("DungeonEquipHardHide");
        if (bVar2)
        {
            MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
            MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
        }
        else
        {
            MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
            uVar7 = MKIHBKGJBNC.Length;
            MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
            MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.EQUIP_CHALLENGE;
        }
        this_00.ShowOtherType(MKIHBKGJBNC);
        return;
    }

    public void Start()
    {
        bool bVar1;
        GameInfo pGVar2;
        UPSceneManager this_00;
        SubscribeWhisperBadge this_01;
        GameObject DFHNONAEDNG;

        pGVar2 = GameInfo.Instance;
        bVar1 = pGVar2.NeedOpenReady;
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pGVar2.NeedOpenReady = false;
            this.SetStage();
        }
        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        DFHNONAEDNG = this.NELPNOHAGDB;
        this_01 = new(DFHNONAEDNG);
        this.mIWhisper = this_01;
        return;
    }

    public UI_Dungeon_Equip()
    {
        List<ChapterSlot> this_00;
        WaitForFixedUpdate this_01;

        this_00 = new();
        this.IKBAPMMLKFI = this_00;
        this_01 = new();
        this.JJFJAOLHCAM = this_01;
        return;
    }

    public IEnumerator repositionTable()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        int iVar3;
        WaitForFixedUpdate pWVar4;
        UI_Dungeon_Equip pUVar5;
        UITable pUVar6;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            bVar2 = false;
            if ((iVar1) == (2))
            {
                iVar3 = -(1);
            }
            else
            {
                pUVar5 = this;
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    pUVar6 = pUVar5.CCNBFGLJDCA;
                    pUVar6.Reposition();
                    pWVar4 = null;
                    iVar3 = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    pWVar4 = pUVar5.JJFJAOLHCAM;
                    iVar3 = 1;
                }
                bVar2 = true;
                HNDLHAEMIJF = pWVar4;
            }
            DKPPOLODFOJ = iVar3;
            if (bVar2) { yield return HNDLHAEMIJF; continue; } else { yield break; }
        }
    }

    public void AddChapter(ChapterStr PGMCCKBHNJN, int IDMNGAEOCBB)
    {
        ChapterSlot this_00;
        GameObject BGPFPBHEKJL;
        string value;
        Transform pTVar1;
        GameObject pUVar2;
        Vector3 value_00;
        ChapterStr GStack_178;
        int iStack_64;

        pUVar2 = this.IPCIGFNMKGJ;
        pUVar2 = Instantiate<GameObject>(pUVar2);
        this_00 = pUVar2.AddComponent<ChapterSlot>();
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        iStack_64 = this.IKBAPMMLKFI.Count;
        value = UtilityClass.StrFormat("item_{0}", iStack_64);
        this_00.name = value;
        pTVar1 = this_00.transform;
        pTVar1.parent = this.ACMMHFCHHGL;
        pTVar1 = this_00.transform;
        value_00 = Vector3.one;
        pTVar1.localScale = value_00;
        var auStack_f0 = PGMCCKBHNJN;
        GStack_178 = auStack_f0;
        this_00.Set(GStack_178, this.CloseAllChapter, this.RepositionTable, IDMNGAEOCBB);
        this.IKBAPMMLKFI.Add(this_00);
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;
        IWhisperBadge pIVar6;

        pIVar6 = this.mIWhisper;
        if ((pIVar6) != (null))
        {
            pIVar6.Unsubscribe();
            this.mIWhisper = null;
        }
        this_00 = UIManager.Instance;
        this_00.GoPrevMainUI();
        return;
    }

    public void ClickReward()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_Equip_RewardPopup);
        return;
    }

    public void ClickTactics()
    {
        bool bVar2;
        UIManager this_00;
        UI_Dungeon_TacticsInfoPopup this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_TacticsInfoPopup) as UI_Dungeon_TacticsInfoPopup;
        bVar2 = this_01 != null;
        if (!(bVar2))
        {
            return;
        }
        if ((this_01) != (null))
        {
            this_01.Set(ChapterType.Equipment);
            return;
        }
    }

    public void SetStage()
    {
        int iVar1;
        ChapterSlot this_00;
        GameInfo this_01;
        int index;
        ChapterStr GStack_170;
        ChapterStr GStack_e8;

        index = 0;
        while (true)
        {
            iVar1 = this.IKBAPMMLKFI.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.IKBAPMMLKFI[index];
            this_01 = GameInfo.Instance;
            if ((this_01) == (null))
            {
                break;
            }
            GStack_e8 = this_01.CurrentChapter;
            GStack_170 = GStack_e8;
            this_00.SetChapterReady(GStack_170);
            index = (index) + (1);
        }
    }

    public void CloseAllChapter()
    {
        int iVar1;
        ChapterSlot this_00;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.IKBAPMMLKFI.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.IKBAPMMLKFI[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.CloseStages();
            index = (index) + (1);
        }
    }

    public void RepositionTable()
    {
        UITable pUVar1;
        pUVar1 = this.CCNBFGLJDCA;
        pUVar1.Reposition();
        return;
    }

    public void SetSpring(int IDMNGAEOCBB)
    {
        GameObject KPABBBGBLAP;
        float fVar1;
        float fVar2;
        float fVar3;
        Vector3 VVar4;
        Vector3 VVar5;

        KPABBBGBLAP = this.PIOLMCOPCBI;
        fVar3 = this.HKPCNIOALNI.x;
        fVar2 = this.HKPCNIOALNI.y;
        fVar1 = this.HKPCNIOALNI.z;
        VVar5 = this.HKPCNIOALNI;
        if ((-(1)) < (IDMNGAEOCBB))
        {
            VVar4 = this.FJFOBJHDJEH;
            VVar4 = VVar4 * IDMNGAEOCBB;
            VVar5 = VVar5 + VVar4;
            fVar1 = VVar5.z;
            fVar2 = VVar5.y;
            fVar3 = VVar5.x;
        }
        VVar5.y = fVar2;
        VVar5.x = fVar3;
        VVar5.z = fVar1;
        SpringPanel.Begin(KPABBBGBLAP, VVar5, 10.0f);
        return;
    }
}