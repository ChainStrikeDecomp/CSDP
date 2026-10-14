using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static hive.ResultAPI;
using static UI_TopInfo;

public class UI_Dungeon_Evolution : BaseMainUI
{
    private Transform JJMOAMBLDHO;
    private GameObject KPKEAOOIEAA;
    private GameObject NPKIBFDEFND;
    private GameObject BCENMBJAACG;
    private List<ChapterSlot> IKBAPMMLKFI;
    private UITable CCNBFGLJDCA;
    private Transform ACMMHFCHHGL;
    private UISprite[] FFNLCICBJCC;
    private Vector3 HKPCNIOALNI;
    private Vector3 FJFOBJHDJEH;
    private GameObject PIOLMCOPCBI;
    private EnterCount KEJHEEBNHIM;
    private GameDefine.ChapterStr OCOMJJHPJNL;
    private WaitForFixedUpdate JJFJAOLHCAM;
    private GameObject NELPNOHAGDB;
    private DUNGEON_TYPE PODAIMGPOEC;
    private UIToggle HCNIFIFNGJD;
    private UIToggle LMMDJEAAMBM;
    private GameObject FNMCPDEHIDD;
    private GameObject[] NAMLJCLNEHB;
    private bool CLOICCBEFHP;
    private GameObject[] IMMHFAELCHB;
    private GameObject[] GCHNFLEGCOP;
    private int NOOJDCDIEKI;
    private int OIOFJGHHBFI;
    private int FEDNJABFNDJ;
    private int LEBOOMPDBCD;
    private int GPAFMIEEPHA;

    private class ChapterSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private GameObject BBMIHHJDODE;
        private GameObject MMBHMEIHKKD;
        private GameObject[] LEBKHJPCEJE;
        private UISprite[] PHLKOKIHKLC;
        private GameObject[] BPMBKBIENND;
        private GameObject[] DDNKAFKLMOD;
        private UILabel[] LJGPIBIDCMC;
        private Transform JJGKDMINDIP;
        private UIGrid ONNNCFAMIFI;
        private GameObject LJOOHKJPCLL;
        private List<StageSlot> KNAOIKLBONA;
        private UISprite NPBIKNCCNAE;
        private UISprite PKBLONKONNK;
        private GameDefine.ChapterStr DLOCLEDHCED;
        private Action IKLAHHGLPHD;
        private Action LBEKAJNKGME;
        private bool NHOIOIPDFKI;
        private bool MNGMLLKELKP;
        private int LAKCHBIFDOA;
        private int LEBLAOKLPNN;

        public void Awake()
        {
            UPResourceManager pUVar1;
            Transform pTVar2;
            UIButton pUVar3;
            GameObject pGVar4;
            GameObject[] pGVar5;
            UISprite[] pUVar8;
            UISprite pUVar9;
            UILabel[] pUVar10;
            UILabel pUVar11;
            List<EventDelegate> GKMEFHBPPKM;

            pUVar1 = UPResourceManager.Instance;
            pUVar1.PreLoadBattlePawnResource_SaveData();
            pTVar2 = this.transform;
            this.JJMOAMBLDHO = pTVar2;
            pUVar3 = pTVar2.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar3.onClick;
            EventDelegate.Set(GKMEFHBPPKM, this.ClickButton);
            pTVar2 = this.JJMOAMBLDHO.Find("Lock");
            pGVar4 = pTVar2.gameObject;
            this.BBMIHHJDODE = pGVar4;
            pTVar2 = this.JJMOAMBLDHO.Find("Lock_Dim");
            pGVar4 = pTVar2.gameObject;
            this.MMBHMEIHKKD = pGVar4;
            pGVar5 = new GameObject[2];
            pTVar2 = this.JJMOAMBLDHO.Find("Bar0");
            pGVar4 = pTVar2.gameObject;
            pGVar5[0] = pGVar4;
            pTVar2 = this.JJMOAMBLDHO.Find("Bar1");
            pGVar4 = pTVar2.gameObject;
            pGVar5[1] = pGVar4;
            this.LEBKHJPCEJE = pGVar5;
            pUVar8 = new UISprite[2];
            pTVar2 = this.JJMOAMBLDHO.Find("Bar0/Icon_Get");
            pUVar9 = pTVar2.GetComponent<UISprite>();
            pUVar8[0] = pUVar9;
            pTVar2 = this.JJMOAMBLDHO.Find("Bar1/Icon_Get");
            pUVar9 = pTVar2.GetComponent<UISprite>();
            pUVar8[1] = pUVar9;
            this.PHLKOKIHKLC = pUVar8;
            pGVar5 = new GameObject[2];
            pTVar2 = this.JJMOAMBLDHO.Find("Bar0/Bar/Arrow_Down");
            pGVar4 = pTVar2.gameObject;
            pGVar5[0] = pGVar4;
            pTVar2 = this.JJMOAMBLDHO.Find("Bar1/Bar/Arrow_Down");
            pGVar4 = pTVar2.gameObject;
            pGVar5[1] = pGVar4;
            this.BPMBKBIENND = pGVar5;
            pGVar5 = new GameObject[2];
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar2 = this.JJMOAMBLDHO.Find("Bar0/Bar/Arrow_Up");
                pGVar4 = pTVar2.gameObject;
                pGVar5[0] = pGVar4;
                pTVar2 = this.JJMOAMBLDHO.Find("Bar1/Bar/Arrow_Up");
                pGVar4 = pTVar2.gameObject;
                pGVar5[1] = pGVar4;
                this.DDNKAFKLMOD = pGVar5;
                pUVar10 = new UILabel[2];
                pTVar2 = this.JJMOAMBLDHO.Find("Bar0/Bar/Label");
                pUVar11 = pTVar2.GetComponent<UILabel>();
                pUVar10[0] = pUVar11;
                pTVar2 = this.JJMOAMBLDHO.Find("Bar1/Bar/Label");
                pUVar11 = pTVar2.GetComponent<UILabel>();
                pUVar10[1] = pUVar11;
                this.LJGPIBIDCMC = pUVar10;
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar2 = this.JJMOAMBLDHO.Find("StageList");
                    this.JJGKDMINDIP = pTVar2;
                    var pUVar3_00 = pTVar2.GetComponent<UIGrid>();
                    this.ONNNCFAMIFI = pUVar3_00;
                    pTVar2 = this.JJMOAMBLDHO.Find("StageSlot");
                    pGVar4 = pTVar2.gameObject;
                    this.LJOOHKJPCLL = pGVar4;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pTVar2 = this.JJMOAMBLDHO.Find("Bar0/Bar/Img_Boss");
                    pUVar9 = pTVar2.GetComponent<UISprite>();
                    this.NPBIKNCCNAE = pUVar9;
                    pTVar2 = this.JJMOAMBLDHO.Find("Bar1/Bar/Img_Boss");
                    pUVar9 = pTVar2.GetComponent<UISprite>();
                    this.PKBLONKONNK = pUVar9;
                    pUVar1 = UPResourceManager.Instance;
                    if ((pUVar1) != (null))
                    {
                        pUVar1.PreLoadBattlePawnResource(0x2c31d);
                        pUVar1 = UPResourceManager.Instance;
                        pUVar1.PreLoadBattlePawnResource(0x2c705);
                        pUVar1 = UPResourceManager.Instance;
                        pUVar1.PreLoadBattlePawnResource(0x2caed);
                        pUVar1 = UPResourceManager.Instance;
                        pUVar1.PreLoadBattlePawnResource(0x2ced5);
                        pUVar1 = UPResourceManager.Instance;
                        if ((pUVar1) != (null))
                        {
                            pUVar1.PreLoadBattlePawnResource(0x2d2bd);
                            pUVar1 = UPResourceManager.Instance;
                            if ((pUVar1) != (null))
                            {
                                pUVar1.PreLoadBattlePawnResource(0x2d6a5);
                                return;
                            }
                        }
                    }
                }
            }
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
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;

            if ((this.NHOIOIPDFKI) == (false))
            {
                if ((this.MNGMLLKELKP) != (false))
                {
                    this.CloseStages();
                    return;
                }
                this.OpenStages();
                return;
            }
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("dungeon_popup_txt_02");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }

        public void CloseStages()
        {
            bool bVar2;
            GameObject pGVar3;
            UIManager this_00;
            UI_Dungeon_Evolution this_01;
            GameObject[] pGVar6;

            pGVar3 = this.ONNNCFAMIFI.gameObject;
            bVar2 = pGVar3.activeSelf;
            pGVar3 = this.ONNNCFAMIFI.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            if (bVar2)
            {
                this.LBEKAJNKGME.Invoke();
                this_00 = UIManager.Instance;
                this_01 = this_00.GetCurrentMainUI() as UI_Dungeon_Evolution;
                this_01.SetSpring(-(1));
            }
            pGVar6 = this.BPMBKBIENND;
            this.MNGMLLKELKP = false;
            pGVar3 = pGVar6[this.LAKCHBIFDOA];
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar6 = this.DDNKAFKLMOD;
            UtilityClass.SetActiveSafe(pGVar6[this.LAKCHBIFDOA], true);
            return;
        }

        public void OpenStages()
        {
            GameObject BGPFPBHEKJL;
            UIManager this_00;
            UI_Dungeon_Evolution this_01;
            GameObject[] pGVar4;

            this.IKLAHHGLPHD.Invoke();
            BGPFPBHEKJL = this.ONNNCFAMIFI.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this.LBEKAJNKGME.Invoke();
            pGVar4 = this.BPMBKBIENND;
            this.MNGMLLKELKP = true;
            UtilityClass.SetActiveSafe(pGVar4[this.LAKCHBIFDOA], true);
            pGVar4 = this.DDNKAFKLMOD;
            UtilityClass.SetActiveSafe(pGVar4[this.LAKCHBIFDOA], false);
            this_00 = UIManager.Instance;
            this_01 = this_00.GetCurrentMainUI() as UI_Dungeon_Evolution;
            this_01.SetSpring(this.LEBLAOKLPNN);
            return;
        }

        public void Set(ChapterStr PGMCCKBHNJN, UI_Dungeon_Evolution.DUNGEON_TYPE OMFLOJFMKNO, bool EBBCNNAHCFO, Action MACIPCPBHJN, Action BNECKDDMOAP, int IDMNGAEOCBB)
        {
            string ppSVar1;
            int iVar2;
            bool bVar4;
            int iVar5;
            int iVar6;
            TableManager pTVar8;
            List<RewardTableStr> this_00;
            string pSVar10;
            List<StageStr> this_01;
            StageSlot pDVar11;
            UIGrid pUVar14;
            GameObject[] pGVar15;
            UISprite[] pUVar16;
            GameObject pGVar17;
            UISprite pUVar18;
            UILabel[] pUVar19;
            StageStr GStack_568;
            StageStr GStack_470;
            StageStr GStack_378;
            StageStr GStack_280;
            int iStack_184;
            RewardTableStr GStack_180;
            StageStr GStack_158;

            this.DLOCLEDHCED = PGMCCKBHNJN;
            iVar6 = this.DLOCLEDHCED.mChapter_button;
            this.IKLAHHGLPHD = MACIPCPBHJN;
            this.LBEKAJNKGME = BNECKDDMOAP;
            this.LEBLAOKLPNN = IDMNGAEOCBB;
            this.LAKCHBIFDOA = (iVar6) != (0) ? 1 : 0;
            this.NHOIOIPDFKI = false;
            pGVar17 = this.BBMIHHJDODE;
            UtilityClass.SetActiveSafe(pGVar17, false);
            UtilityClass.SetActiveSafe(this.MMBHMEIHKKD, this.NHOIOIPDFKI);
            pGVar15 = this.LEBKHJPCEJE;
            UtilityClass.SetActiveSafe(pGVar15[0], (this.DLOCLEDHCED.mChapter_button) == (0));
            pGVar15 = this.LEBKHJPCEJE;
            UtilityClass.SetActiveSafe(pGVar15[1], (this.DLOCLEDHCED.mChapter_button) != (0));
            pTVar8 = TableManager.Instance;
            GStack_158 = pTVar8.GetStage(PGMCCKBHNJN.mID, StageIndex.Stage1);
            pTVar8 = TableManager.Instance;
            this_00 = pTVar8.GetRewardTable(GStack_158.mAdditional_reward_1);
            pUVar16 = this.PHLKOKIHKLC;
            pUVar18 = pUVar16[this.LAKCHBIFDOA];
            GStack_180 = this_00[0];
            iStack_184 = GStack_180.mRewardID;
            pSVar10 = UtilityClass.StrFormat("item_{0}", iStack_184);
            pUVar18.spriteName = pSVar10;
            pGVar15 = this.BPMBKBIENND;
            UtilityClass.SetActiveSafe(pGVar15[this.LAKCHBIFDOA], false);
            pGVar15 = this.DDNKAFKLMOD;
            if ((pGVar15) != (null))
            {
                UtilityClass.SetActiveSafe(pGVar15[this.LAKCHBIFDOA], (this.NHOIOIPDFKI) == (false));
                pUVar19 = this.LJGPIBIDCMC;
                if ((pUVar19[this.LAKCHBIFDOA]) != (null))
                {
                    pUVar19[this.LAKCHBIFDOA].text = this.DLOCLEDHCED.mTapNameStr;
                    if ((this.DLOCLEDHCED.mChapter_button) == (0))
                    {
                        pUVar18 = this.NPBIKNCCNAE;
                        ppSVar1 = "ui_dungeon_boss02";
                        if ((OMFLOJFMKNO) != (DUNGEON_TYPE.LEGEND_LAND))
                        {
                            ppSVar1 = "ui_dungeon_boss01";
                        }
                        pSVar10 = ppSVar1;
                    }
                    else
                    {
                        pUVar18 = this.PKBLONKONNK;
                        ppSVar1 = "boss_{0:D3}-1";
                        if ((OMFLOJFMKNO) != (DUNGEON_TYPE.LEGEND_LAND))
                        {
                            ppSVar1 = "boss_{0:D3}";
                        }
                        pSVar10 = ppSVar1;
                        pSVar10 = UtilityClass.StrFormat(pSVar10, IDMNGAEOCBB);
                    }
                    pUVar18.spriteName = pSVar10;
                    pTVar8 = TableManager.Instance;
                    this_01 = pTVar8.GetStageList(this.DLOCLEDHCED.mID);
                    pTVar8 = TableManager.Instance;
                    bVar4 = pTVar8.IsBlockedFunctionControl("201_7_12");
                    if (bVar4)
                    {
                        iVar6 = 0;
                        while (true)
                        {
                            iVar5 = this_01.Count;
                            if ((iVar5) <= (iVar6))
                            {
                                break;
                            }
                            if (EBBCNNAHCFO)
                            {
                                GStack_158 = this_01[iVar6];
                                GStack_568 = GStack_158;
                                this.ChangeStageData(GStack_568, iVar6);
                            }
                            else
                            {
                                GStack_158 = this_01[iVar6];
                                GStack_470 = GStack_158;
                                this.AddStage(GStack_470);
                            }
                            iVar2 = (int)PGMCCKBHNJN.mType;
                            pDVar11 = this.KNAOIKLBONA[iVar6];
                            pGVar17 = pDVar11.gameObject;
                            if (((iVar6) < (3)) || ((iVar2) != (0xf)))
                            {
                                bVar4 = true;
                            }
                            else
                            {
                                bVar4 = false;
                            }
                            UtilityClass.SetActiveSafe(pGVar17, bVar4);
                            iVar6 = (iVar6) + (1);
                        }
                    }
                    else
                    {
                        iVar6 = 0;
                        while (true)
                        {
                            iVar5 = this_01.Count;
                            if ((iVar5) <= (iVar6))
                            {
                                break;
                            }
                            if (EBBCNNAHCFO)
                            {
                                GStack_158 = this_01[iVar6];
                                GStack_378 = GStack_158;
                                this.ChangeStageData(GStack_378, iVar6);
                            }
                            else
                            {
                                GStack_158 = this_01[iVar6];
                                GStack_280 = GStack_158;
                                this.AddStage(GStack_280);
                            }
                            pDVar11 = this.KNAOIKLBONA[iVar6];
                            pGVar17 = pDVar11.gameObject;
                            UtilityClass.SetActiveSafe(pGVar17, true);
                            iVar6 = (iVar6) + (1);
                        }
                        iVar6 = this_01.Count;
                        while (true)
                        {
                            iVar5 = this.KNAOIKLBONA.Count;
                            if ((iVar5) <= (iVar6))
                            {
                                break;
                            }
                            pDVar11 = this.KNAOIKLBONA[iVar6];
                            pGVar17 = pDVar11.gameObject;
                            UtilityClass.SetActiveSafe(pGVar17, false);
                            iVar6 = (iVar6) + (1);
                        }
                    }
                    pUVar14 = this.ONNNCFAMIFI;
                    pUVar14.Reposition();
                    pGVar17 = this.ONNNCFAMIFI.gameObject;
                    bVar4 = this.IsShowStages();
                    UtilityClass.SetActiveSafe(pGVar17, (bVar4) && (EBBCNNAHCFO));
                    return;
                }
            }
        }

        public void SetChapterReady(ChapterStr PGMCCKBHNJN)
        {
            int iVar1;
            StageSlot this_00;
            GameInfo this_01;
            int index;
            StageStr GStack_250;
            StageStr GStack_158;

            if ((this.NHOIOIPDFKI) != (false))
            {
                CommonMessageBox.Instance.ShowOk(TableManager.Instance.GetDescription("dungeon_popup_txt_02"), string.Empty, string.Empty, null);
                return;
            }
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
            pUVar2 = Instantiate<GameObject>(pUVar2);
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

        public void ChangeStageData(StageStr KGLIBNHAPHA, int LCGDOCKGKMG)
        {
            bool JGNLHAHAMGK;
            StageSlot this_00;
            GameInfo this_01;
            StageStr GStack_340;
            ChapterStr GStack_248;

            this_00 = this.KNAOIKLBONA[LCGDOCKGKMG];
            var auStack_c8 = this.DLOCLEDHCED;
            var auStack_1c0 = KGLIBNHAPHA;
            this_01 = GameInfo.Instance;
            JGNLHAHAMGK = this_01.IsClearedStage(KGLIBNHAPHA.mOpen_condition, true);
            GStack_248 = auStack_c8;
            GStack_340 = auStack_1c0;
            this_00.Set(GStack_248, GStack_340, JGNLHAHAMGK);
            return;
        }

        public bool IsShowStages()
        {
            bool bVar1;
            GameObject this_00;
            UIGrid x;

            x = this.ONNNCFAMIFI;
            bVar1 = x != null;
            if (!(bVar1))
            {
                return false;
            }
            this_00 = this.ONNNCFAMIFI.gameObject;
            bVar1 = this_00.activeSelf;
            return bVar1;
        }

        public int StageNumber()
        {
            int iVar1;

            iVar1 = this.KNAOIKLBONA.Count;
            return iVar1;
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
            pTVar1 = this.JJMOAMBLDHO.Find("Left_bg/Label");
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
            return;
        }

        public void ClickButton()
        {
            bool bVar1;
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;

            bVar1 = this.BBMIHHJDODE.activeSelf;
            if (!(bVar1))
            {
                this.OpenReadyUI();
                return;
            }
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("dungeon_popup_txt_01");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }

        public void OpenReadyUI()
        {
            bool bVar2;
            TableManager pTVar3;
            UserInfo this_00;
            CommonMessageBox this_01;
            string NIALLLEJJJA;
            GameInfo pGVar4;
            UIManager pUVar5;
            UI_Ready this_02;
            UI_Dungeon_Evolution this_03;
            DungeonLimitTalbeStr CLGHLNCABKN;
            StageStr GStack_350;
            DungeonEnterLimitLogObj aGStack_258;
            ChapterStr GStack_160;

            pTVar3 = TableManager.Instance;
            CLGHLNCABKN = pTVar3.GetDungeonLimitTable(this.DLOCLEDHCED.mDungeonLimitId);
            this_00 = UserInfo.Instance;
            aGStack_258 = this_00.GetDungeonEnterLimitObj(CLGHLNCABKN.id);
            if ((((aGStack_258.mId) == (0)) || ((aGStack_258.mId) == (10000))) || ((0) < (aGStack_258.mLimitCount)))
            {
                pTVar3 = TableManager.Instance;
                bVar2 = pTVar3.IsBlockedFunctionControlInt("DungeonEvolutionDetail", this.BMLIHKIJGII.mID);
                if (bVar2)
                {
                    this_01 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
                    this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                }
                else
                {
                    pGVar4 = GameInfo.Instance;
                    var auStack_d8 = this.DLOCLEDHCED;
                    GStack_160 = auStack_d8;
                    pGVar4.CurrentChapter = GStack_160;
                    pGVar4 = GameInfo.Instance;
                    var aGStack_258_00 = this.BMLIHKIJGII;
                    GStack_350 = aGStack_258_00;
                    pGVar4.CurrentStage = GStack_350;
                    pGVar4 = GameInfo.Instance;
                    pGVar4.CurrentComplex = this.DLOCLEDHCED.mGrade;
                    pUVar5 = UIManager.Instance;
                    this_02 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Ready) as UI_Ready;
                    this_02.Init();
                }
            }
            else
            {
                pUVar5 = UIManager.Instance;
                this_03 = pUVar5.GetCurrentMainUI() as UI_Dungeon_Evolution;
                this_03.BuyDungeonEnterLimit(CLGHLNCABKN);
            }
            return;
        }

        public void SetStageReady(StageStr KGLIBNHAPHA)
        {
            bool bVar1;
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;

            if ((KGLIBNHAPHA.mID) != (this.BMLIHKIJGII.mID))
            {
                return;
            }
            bVar1 = this.BBMIHHJDODE.activeSelf;
            if (bVar1)
            {
                this_00 = CommonMessageBox.Instance;
                this_01 = TableManager.Instance;
                NIALLLEJJJA = this_01.GetDescription("dungeon_popup_txt_01");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                return;
            }
            this.OpenReadyUI();
            return;
        }

        public void Set(ChapterStr PGMCCKBHNJN, StageStr KGLIBNHAPHA, bool JGNLHAHAMGK)
        {
            GameObject BGPFPBHEKJL;

            this.BMLIHKIJGII = KGLIBNHAPHA;
            this.DLOCLEDHCED = PGMCCKBHNJN;
            BGPFPBHEKJL = this.BBMIHHJDODE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, !JGNLHAHAMGK);
            UtilityClass.SetActiveSafe(this.OLENICHMCMC, !JGNLHAHAMGK);
            this.LJGPIBIDCMC.text = KGLIBNHAPHA.mStage_NameStr;
            return;
        }
    }

    public enum DUNGEON_TYPE
    {
        UNKNOWN_LAND = 0,
        LEGEND_LAND = 1
    }

    public override void Awake()
    {
        bool bVar3;
        int iVar5;
        Transform pTVar6;
        GameObject pGVar7;
        UIScrollView this_00;
        UIButton pUVar8;
        UILabel pUVar10;
        TableManager pTVar11;
        ChapterStr[] pGVar12;
        string pSVar14;
        UISprite[] pUVar15;
        UISprite pUVar16;
        UIButton this_01;
        UIToggle pUVar19;
        UserInfo pPVar20;
        UserInfo this_02;
        UIWidget this_03;
        UIManager this_04;
        UI_ChatBar this_05;
        int puVar25;
        List<EventDelegate> pLVar26;
        GameObject[] pGVar27;
        int fVar28;
        int uVar30;
        GameTableDataStr GVar31;
        Vector3 VVar32;
        Vector3 VStack_70;
        int fStack_64;

        base.Awake();
        pTVar6 = this.transform;
        this.JJMOAMBLDHO = pTVar6;
        pTVar6 = pTVar6.Find("Dungeon_Panel/Scroll View");
        pGVar7 = pTVar6.gameObject;
        this.PIOLMCOPCBI = pGVar7;
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View/ChapterSlot01");
        pGVar7 = pTVar6.gameObject;
        this.KPKEAOOIEAA = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View/ChapterSlot02");
        pGVar7 = pTVar6.gameObject;
        this.NPKIBFDEFND = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View/Table");
        this.ACMMHFCHHGL = pTVar6;
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View");
        this_00 = pTVar6.GetComponent<UIScrollView>();
        this_00.IsSpringContinue = true;
        var pUVar8_00 = this.ACMMHFCHHGL.GetComponent<UITable>();
        this.CCNBFGLJDCA = pUVar8_00;
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Tactics");
        pUVar8 = pTVar6.GetComponent<UIButton>();
        pLVar26 = pUVar8.onClick;
        EventDelegate.Set(pLVar26, this.ClickTactics);
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Reward");
        pUVar8 = pTVar6.GetComponent<UIButton>();
        pLVar26 = pUVar8.onClick;
        EventDelegate.Set(pLVar26, this.ClickReward);
        pTVar6 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar8 = pTVar6.GetComponent<UIButton>();
        pLVar26 = pUVar8.onClick;
        EventDelegate.Set(pLVar26, this.ClickBack);
        pTVar6 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        pUVar10 = pTVar6.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pGVar12 = pTVar11.GetChapters(ChapterType.Evolution_Material);
        pUVar10.text = pGVar12[0].mChapter_NameStr;
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Tactics/Label_Tactics");
        pUVar10 = pTVar6.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar14 = pTVar11.GetDescription("cronous_tower_txt_05");
        pUVar10.text = pSVar14;
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Reward/Label_No");
        pUVar10 = pTVar6.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar14 = pTVar11.GetDescription("cronous_tower_txt_06");
        pUVar10.text = pSVar14;
        pUVar15 = new UISprite[2];
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View/Bg01");
        pUVar16 = pTVar6.GetComponent<UISprite>();
        pUVar15[0] = pUVar16;
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View/Bg02");
        pUVar16 = pTVar6.GetComponent<UISprite>();
        pUVar15[1] = pUVar16;
        this.FFNLCICBJCC = pUVar15;
        fVar28 = 0;
        while (true)
        {
            pGVar27 = this.GCHNFLEGCOP;
            if ((pGVar27.Length) <= (fVar28))
            {
                break;
            }
            pTVar6 = this.JJMOAMBLDHO;
            pSVar14 = string.Format("Dungeon_Panel/Bg{0}", fVar28);
            pTVar6 = pTVar6.Find(pSVar14);
            pGVar7 = pTVar6.gameObject;
            pGVar27[fVar28] = pGVar7;
            pGVar27 = this.GCHNFLEGCOP;
            pGVar7 = pGVar27[fVar28];
            UtilityClass.SetActiveSafe(pGVar7, false);
            pGVar27 = this.IMMHFAELCHB;
            pTVar6 = this.JJMOAMBLDHO;
            fStack_64 = fVar28;
            pSVar14 = string.Format("Dungeon_Panel/Top_Dim/Top_Bg_Img{0}", fStack_64);
            pTVar6 = pTVar6.Find(pSVar14);
            pGVar7 = pTVar6.gameObject;
            pGVar27[fVar28] = pGVar7;
            pGVar27 = this.IMMHFAELCHB;
            UtilityClass.SetActiveSafe(pGVar27[fVar28], (fVar28) == ((int)this.PODAIMGPOEC));
            fVar28 = (fVar28) + (1);
        }
        pGVar7 = pGVar27[0];
        UtilityClass.SetActiveSafe(pGVar7, true);
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View/EnterCount");
        pGVar7 = pTVar6.gameObject;
        this.BCENMBJAACG = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Tab");
        pGVar7 = pTVar6.gameObject;
        pTVar11 = TableManager.Instance;
        bVar3 = pTVar11.IsBlockedFunctionControl("135_9_1");
        UtilityClass.SetActiveSafe(pGVar7, !bVar3);
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Tab/Btn_Tab1");
        pUVar8 = pTVar6.GetComponent<UIButton>();
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Tab/Btn_Tab2");
        this_01 = pTVar6.GetComponent<UIButton>();
        pTVar6 = pUVar8.transform;
        pTVar6 = pTVar6.Find("Background/Label");
        pUVar10 = pTVar6.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar14 = pTVar11.GetDescription("help_161110");
        pUVar10.text = pSVar14;
        pTVar6 = pUVar8.transform;
        pTVar6 = pTVar6.Find("Checkmark/Label");
        pUVar10 = pTVar6.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar14 = pTVar11.GetDescription("help_161110");
        pUVar10.text = pSVar14;
        pTVar6 = this_01.transform;
        pTVar6 = pTVar6.Find("Background/Label");
        pUVar10 = pTVar6.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar14 = pTVar11.GetDescription("chapter_name_0170_1");
        pUVar10.text = pSVar14;
        pTVar6 = this_01.transform;
        pTVar6 = pTVar6.Find("Checkmark/Label");
        pUVar10 = pTVar6.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar14 = pTVar11.GetDescription("chapter_name_0170_1");
        pUVar10.text = pSVar14;
        pGVar7 = pUVar8.gameObject;
        pUVar19 = pGVar7.GetComponent<UIToggle>();
        this.HCNIFIFNGJD = pUVar19;
        pGVar7 = this_01.gameObject;
        pUVar19 = pGVar7.GetComponent<UIToggle>();
        this.LMMDJEAAMBM = pUVar19;
        this.HCNIFIFNGJD.value = (this.PODAIMGPOEC) == DUNGEON_TYPE.UNKNOWN_LAND;
        this.LMMDJEAAMBM.value = (this.PODAIMGPOEC) == DUNGEON_TYPE.LEGEND_LAND;
        pTVar6 = this_01.transform;
        pTVar6 = pTVar6.Find("Background/Lock");
        pGVar7 = pTVar6.gameObject;
        this.FNMCPDEHIDD = pGVar7;
        pGVar27 = new GameObject[2];
        pTVar6 = this_01.transform;
        pTVar6 = pTVar6.Find("Badge");
        pGVar7 = pTVar6.gameObject;
        pGVar27[0] = pGVar7;
        pTVar6 = this_01.transform;
        pTVar6 = pTVar6.Find("Checkmark/Badge");
        pGVar7 = pTVar6.gameObject;
        pGVar27[1] = pGVar7;
        this.NAMLJCLNEHB = pGVar27;
        pPVar20 = UserInfo.Instance;
        var plVar29 = pPVar20.mCheckContents;
        var bVar4 = plVar29.IsOpenContents(ECONTENTS_TYPE.LEGEND_LAND);
        this.CLOICCBEFHP = bVar4;
        UtilityClass.SetActiveSafe(this.FNMCPDEHIDD, !bVar4);
        this_02 = UserInfo.Instance;
        bVar3 = this_02.IsAbleToJoinUltimateEvolution();
        uVar30 = 0;
        while (true)
        {
            if ((this.NAMLJCLNEHB.Length) <= (uVar30))
            {
                break;
            }
            pGVar27 = this.NAMLJCLNEHB;
            pGVar7 = pGVar27[uVar30];
            UtilityClass.SetActiveSafe(pGVar7, bVar3);
            uVar30 = (uVar30) + (1);
        }
        pLVar26 = pUVar8.onClick;
        EventDelegate.Set(pLVar26, () =>
        {
            this.SetDungeonType(DUNGEON_TYPE.UNKNOWN_LAND);
            return;
        });
        pLVar26 = this_01.onClick;
        EventDelegate.Set(pLVar26, () =>
        {
            this.SetDungeonType(DUNGEON_TYPE.LEGEND_LAND);
            return;
        });
        this.Init();
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Scroll View");
        VVar32 = pTVar6.localPosition;
        pGVar7 = this.NPKIBFDEFND;
        this.HKPCNIOALNI.x = VVar32.x;
        this.HKPCNIOALNI.y = VVar32.y;
        this.HKPCNIOALNI.z = VVar32.z;
        this_03 = pGVar7.GetComponent<UIWidget>();
        iVar5 = this_03.height;
        VStack_70 = new(0.0f, (this.OIOFJGHHBFI) + (iVar5), 0.0f);
        pGVar7 = this.PIOLMCOPCBI;
        VVar32 = this.HKPCNIOALNI;
        this.FJFOBJHDJEH.x = VStack_70.x;
        this.FJFOBJHDJEH.y = VStack_70.y;
        this.FJFOBJHDJEH.z = VStack_70.z;
        SpringPanel.Begin(pGVar7, VVar32, 900.0f);
        pTVar6 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Dungeon/Group_Right_Btn/Btn_Tactics");
        pGVar7 = pTVar6.gameObject;
        pTVar11 = TableManager.Instance;
        GVar31 = pTVar11.GetGameInfo(0x927e6, 0);
        UtilityClass.SetActiveSafe(pGVar7, (GVar31.mValue01) == (1));
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Dungeon_Panel/Btn_chat");
        pUVar8 = pTVar6.GetComponent<UIButton>();
        pLVar26 = pUVar8.onClick;
        EventDelegate.Set(pLVar26, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar6 = pUVar8.transform;
        pTVar6 = pTVar6.Find("Background/Badge");
        pGVar7 = pTVar6.gameObject;
        this.NELPNOHAGDB = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        this_04 = UIManager.Instance;
        this_05 = this_04.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar6 = pUVar8.transform;
        this_05.Init_1(pTVar6, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        this_05.SetPanelDepth(4);
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Dungeon_Panel/Group_Dungeon/UI_Dungeon_Evolution_Btn_Material");
        pUVar8 = pTVar6.GetComponent<UIButton>();
        pTVar6 = pUVar8.transform;
        pTVar6 = pTVar6.Find("Label_Tactics");
        pUVar10 = pTVar6.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar14 = pTVar11.GetDescription("guardianmanage_0103");
        pUVar10.text = pSVar14;
        if ((pUVar8) != (null))
        {
            pLVar26 = pUVar8.onClick;
            EventDelegate.Set(pLVar26, () =>
            {
                bool bVar2;
                UIManager this_00;
                UI_Dungeon_Evolution_MaterialPopup pUVar3;
                ChapterType OMFLOJFMKNO;

                this_00 = UIManager.Instance;
                pUVar3 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_Evolution_MaterialPopup) as UI_Dungeon_Evolution_MaterialPopup;
                bVar2 = (this.PODAIMGPOEC) != (0);
                OMFLOJFMKNO = ChapterType.Legend_Material;
                if (!(bVar2))
                {
                    OMFLOJFMKNO = ChapterType.Evolution_Material;
                }
                if ((this_01) != (null))
                {
                    this.SetDungeonType((DUNGEON_TYPE)OMFLOJFMKNO);
                    return;
                }
            });
            return;
        }
    }

    public void Init()
    {
        bool bVar2;
        TableManager pTVar3;
        ChapterStr[] pGVar4;
        EnterCount pEVar5;
        Transform pTVar6;
        UIManager pUVar7;
        UI_TopInfo this_01;
        eGOODS[] MKIHBKGJBNC;
        UserInfo pUVar9;
        ChapterType OMFLOJFMKNO;
        int uVar12;
        GameObject[] pGVar13;
        GameObject pGVar14;
        GameObject pUVar15;
        int HFLBOOGDAIF;
        int HNBCIIJEDDE;
        List<InnerDungeonLimitTalbeStr> this_02;
        DungeonLimitTalbeStr GVar16;
        Vector3 value;
        ChapterStr GStack_138;
        InnerDungeonLimitTalbeStr GStack_b0;
        InnerDungeonLimitTalbeStr GStack_98;

        OMFLOJFMKNO = ChapterType.Evolution_Material;
        if ((this.PODAIMGPOEC) != (0))
        {
            OMFLOJFMKNO = ChapterType.Legend_Material;
        }
        pTVar3 = TableManager.Instance;
        pGVar4 = pTVar3.GetChapters(OMFLOJFMKNO);
        uVar12 = 0;
        while (true)
        {
            if ((pGVar4.Length) <= (uVar12))
            {
                break;
            }
            if ((uVar12) == (1))
            {
                pUVar15 = this.BCENMBJAACG;
                pUVar15 = Instantiate<GameObject>(pUVar15);
                pEVar5 = pUVar15.AddComponent<EnterCount>();
                this.KEJHEEBNHIM = pEVar5;
                pGVar14 = pEVar5.gameObject;
                UtilityClass.SetActiveSafe(pGVar14, true);
                pGVar14 = this.KEJHEEBNHIM.gameObject;
                pTVar6 = pGVar14.transform;
                pTVar6.parent = this.ACMMHFCHHGL;
                pGVar14 = this.KEJHEEBNHIM.gameObject;
                pTVar6 = pGVar14.transform;
                value = Vector3.one;
                pTVar6.localScale = value;
                this.OCOMJJHPJNL = pGVar4[1];
                pTVar3 = TableManager.Instance;
                GVar16 = pTVar3.GetDungeonLimitTable(this.OCOMJJHPJNL.mDungeonLimitId);
                var limitTable = GVar16;
                pUVar9 = UserInfo.Instance;
                var GStack_98_00 = pUVar9.GetDungeonEnterLimitObj(limitTable.id);
                HFLBOOGDAIF = GStack_98_00.mLimitCount;
                pEVar5 = this.KEJHEEBNHIM;
                this_02 = limitTable.list;
                if ((GStack_98_00.mId) == (0))
                {
                    GStack_98 = this_02[0];
                    HFLBOOGDAIF = GStack_98.enterLimit;
                    GStack_b0 = limitTable.list[0];
                    HNBCIIJEDDE = GStack_b0.enterLimit;
                    pEVar5.Set(HFLBOOGDAIF, HNBCIIJEDDE, () => this.BuyDungeonEnterLimit(limitTable));
                }
                else
                {
                    GStack_98 = this_02[0];
                    HNBCIIJEDDE = GStack_98.enterLimit;
                    pEVar5.Set(HFLBOOGDAIF, HNBCIIJEDDE, () => this.BuyDungeonEnterLimit(limitTable));
                }
            }
            GStack_138 = pGVar4[uVar12];
            this.AddChapter(GStack_138, uVar12);
            uVar12 = (uVar12) + (1);
        }
        pUVar7 = UIManager.Instance;
        this_01 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        bVar2 = this_01 == null;
        if (bVar2)
        {
            pUVar7 = UIManager.Instance;
            this_01 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        }
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
        this_01.ShowOtherType(MKIHBKGJBNC);
        pUVar9 = UserInfo.Instance;
        if ((pUVar9) != (null))
        {
            bVar2 = pUVar9.IsAbleToJoinUltimateEvolution();
            uVar12 = 0;
            while (true)
            {
                if ((this.NAMLJCLNEHB.Length) <= (uVar12))
                {
                    return;
                }
                pGVar13 = this.NAMLJCLNEHB;
                if ((pGVar13.Length) <= (uVar12))
                {
                    break;
                }
                pGVar14 = pGVar13[uVar12];
                UtilityClass.SetActiveSafe(pGVar14, bVar2);
                uVar12 = (uVar12) + (1);
            }
        }
    }

    public void Start()
    {
        UPSceneManager this_00;
        SubscribeWhisperBadge this_01;
        GameObject DFHNONAEDNG;

        this.StartCoroutine("repositionTable");
        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        DFHNONAEDNG = this.NELPNOHAGDB;
        this_01 = new(DFHNONAEDNG);
        this.mIWhisper = this_01;
        return;
    }

    public UI_Dungeon_Evolution()
    {
        List<ChapterSlot> this_00;
        WaitForFixedUpdate this_01;
        GameObject[] pGVar1;

        this_00 = new();
        this.IKBAPMMLKFI = this_00;
        this_01 = new();
        this.JJFJAOLHCAM = this_01;
        pGVar1 = new GameObject[2];
        this.IMMHFAELCHB = pGVar1;
        pGVar1 = new GameObject[2];
        this.GCHNFLEGCOP = pGVar1;
        this.FEDNJABFNDJ = 0x6c;
        this.LEBOOMPDBCD = 1;
        this.NOOJDCDIEKI = 0x7f;
        this.OIOFJGHHBFI = 0xf;
        this.GPAFMIEEPHA = 0x2e;
        return;
    }

    public IEnumerator repositionTable()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        int iVar3;
        UI_Dungeon_Evolution.DUNGEON_TYPE OMFLOJFMKNO;
        TableManager this_00;
        GameInfo pGVar4;
        UI_Dungeon_Evolution this_01;
        WaitForFixedUpdate pOVar5;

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
                this_01 = this;
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_01.RepositionTable();
                    this_00 = TableManager.Instance;
                    bVar2 = this_00.IsBlockedFunctionControl("135_9_1");
                    if (!(bVar2))
                    {
                        iVar3 = LocalPlayerData.GetInt(LocalPlayerData.Type.EVOLUTION_DUNGEON_BASIC_TYPE);
                        if ((iVar3) == (1))
                        {
                            OMFLOJFMKNO = (DUNGEON_TYPE) LocalPlayerData.GetInt(LocalPlayerData.Type.EVOLUTION_DUNGEON_BASIC_TYPE);
                            this_01.SetDungeonType(OMFLOJFMKNO);
                        }
                    }
                    pGVar4 = GameInfo.Instance;
                    bVar2 = pGVar4.NeedOpenReady;
                    if (bVar2)
                    {
                        pGVar4 = GameInfo.Instance;
                        pGVar4.NeedOpenReady = false;
                        this_01.SetStage();
                    }
                    pOVar5 = null;
                    iVar3 = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    pOVar5 = this_01.JJFJAOLHCAM;
                    iVar3 = 1;
                }
                bVar2 = true;
                HNDLHAEMIJF = pOVar5;
            }
            DKPPOLODFOJ = iVar3;
            if (bVar2) { yield return HNDLHAEMIJF; continue; } else { yield break; }
        }
    }

    public void AddChapter(ChapterStr PGMCCKBHNJN, int IDMNGAEOCBB)
    {
        DUNGEON_TYPE OMFLOJFMKNO;
        ChapterSlot this_00;
        GameObject BGPFPBHEKJL;
        string value;
        Transform pTVar1;
        GameObject pUVar2;
        Vector3 value_00;
        ChapterStr GStack_178;
        int iStack_64;

        if ((IDMNGAEOCBB) == (0))
        {
            pUVar2 = this.KPKEAOOIEAA;
        }
        else
        {
            pUVar2 = this.NPKIBFDEFND;
        }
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
        OMFLOJFMKNO = this.PODAIMGPOEC;
        GStack_178 = auStack_f0;
        this_00.Set(GStack_178, OMFLOJFMKNO, false, this.CloseAllChapter, this.RepositionTable, IDMNGAEOCBB);
        this.IKBAPMMLKFI.Add(this_00);
        return;
    }

    public void ClickBack()
    {
        ChatManager this_00;
        UIManager this_01;

        this_00 = ChatManager.Instance;
        this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
        this_01 = UIManager.Instance;
        this_01.GoPrevMainUI();
        return;
    }

    public void ClickReward()
    {
        bool bVar2;
        UIManager this_00;
        UI_Dungeon_Evolution_RewardPopup pUVar3;
        ChapterType OMFLOJFMKNO;

        this_00 = UIManager.Instance;
        pUVar3 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_Evolution_RewardPopup) as UI_Dungeon_Evolution_RewardPopup;
        bVar2 = (this.PODAIMGPOEC) != (0);
        OMFLOJFMKNO = ChapterType.Legend_Material;
        if (!(bVar2))
        {
            OMFLOJFMKNO = ChapterType.Evolution_Material;
        }
        pUVar3.SetChapterType(OMFLOJFMKNO);
        return;
    }

    public void ClickTactics()
    {
        bool bVar2;
        UIManager this_00;
        UI_Dungeon_TacticsInfoPopup this_01;
        ChapterType NDJBMIIJLCH;

        NDJBMIIJLCH = ChapterType.Evolution_Material;
        if ((this.PODAIMGPOEC) != (0))
        {
            NDJBMIIJLCH = ChapterType.Legend_Material;
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_TacticsInfoPopup) as UI_Dungeon_TacticsInfoPopup;
        bVar2 = this_01 != null;
        if (!(bVar2))
        {
            return;
        }
        if ((this_01) != (null))
        {
            this_01.Set(NDJBMIIJLCH);
            return;
        }
    }

    public void RepositionTable()
    {
        UITable pUVar1;

        pUVar1 = this.CCNBFGLJDCA;
        pUVar1.Reposition();
        this.SetGroupBGSize();
        return;
    }

    public void SetDungeonType(UI_Dungeon_Evolution.DUNGEON_TYPE OMFLOJFMKNO)
    {
        bool bVar1;
        TableManager pTVar2;
        UserInfo this_00;
        CommonMessageBox this_01;
        string NIALLLEJJJA;
        DUNGEON_TYPE UVar5;
        UIToggle this_02;
        GameObject[] pGVar6;
        GameObject pGVar7;
        int uVar8;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("135_9_1");
        if (bVar1)
        {
            UVar5 = DUNGEON_TYPE.UNKNOWN_LAND;
            this.PODAIMGPOEC = 0;
        }
        else
        {
            UVar5 = this.PODAIMGPOEC;
        }
        if ((OMFLOJFMKNO) == (DUNGEON_TYPE.UNKNOWN_LAND))
        {
            if ((UVar5) != (DUNGEON_TYPE.UNKNOWN_LAND))
            {
                this.HCNIFIFNGJD.value = true;
                this_02 = this.LMMDJEAAMBM;
                this_02.value = false;
                this.PODAIMGPOEC = OMFLOJFMKNO;
                this.ChangeImage();
                this_00 = UserInfo.Instance;
                bVar1 = this_00.IsAbleToJoinUltimateEvolution();
                uVar8 = 0;
                while (true)
                {
                    if ((this.NAMLJCLNEHB.Length) <= (uVar8))
                    {
                        uVar8 = (int)this.PODAIMGPOEC;
                        LocalPlayerData.SetData_3(LocalPlayerData.Type.EVOLUTION_DUNGEON_BASIC_TYPE, uVar8);
                        this.ChangeChapter();
                        this.CloseAllChapter();
                        return;
                    }
                    pGVar6 = this.NAMLJCLNEHB;
                    if ((pGVar6.Length) <= (uVar8))
                    {
                        break;
                    }
                    pGVar7 = pGVar6[uVar8];
                    UtilityClass.SetActiveSafe(pGVar7, bVar1);
                    uVar8 = (uVar8) + (1);
                }
            }
        }
        else if (UVar5 != OMFLOJFMKNO)
        {
            if ((this.CLOICCBEFHP) != (false))
            {
                this.LMMDJEAAMBM.value = true;
                this_02 = this.HCNIFIFNGJD;
                this_02.value = false;
                this.PODAIMGPOEC = OMFLOJFMKNO;
                this.ChangeImage();
                this_00 = UserInfo.Instance;
                bVar1 = this_00.IsAbleToJoinUltimateEvolution();
                uVar8 = 0;
                while (true)
                {
                    if ((this.NAMLJCLNEHB.Length) <= (uVar8))
                    {
                        uVar8 = (int)this.PODAIMGPOEC;
                        LocalPlayerData.SetData_3(LocalPlayerData.Type.EVOLUTION_DUNGEON_BASIC_TYPE, uVar8);
                        this.ChangeChapter();
                        this.CloseAllChapter();
                        return;
                    }
                    pGVar6 = this.NAMLJCLNEHB;
                    if ((pGVar6.Length) <= (uVar8))
                    {
                        break;
                    }
                    pGVar7 = pGVar6[uVar8];
                    UtilityClass.SetActiveSafe(pGVar7, bVar1);
                    uVar8 = (uVar8) + (1);
                }
                return;
            }
            this_01 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("dimensionshift_0002");
            this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            this.LMMDJEAAMBM.value = false;
            this.HCNIFIFNGJD.value = true;
            uVar8 = 0;
            while (true)
            {
                if ((this.NAMLJCLNEHB.Length) <= (uVar8))
                {
                    break;
                }
                pGVar6 = this.NAMLJCLNEHB;
                pGVar7 = pGVar6[uVar8];
                UtilityClass.SetActiveSafe(pGVar7, false);
                uVar8 = (uVar8) + (1);
            }
        }
        return;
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

    public void BuyDungeonEnterLimit(DungeonLimitTalbeStr CLGHLNCABKN)
    {
        int iVar1;
        int iVar2;
        UserInfo this_01;
        CommonMessageBox pCVar3;
        TableManager pTVar4;
        string pSVar5;
        List<InnerDungeonLimitTalbeStr> this_03;
        int iStack_94;
        InnerDungeonLimitTalbeStr GStack_90;

        var limitTable = CLGHLNCABKN;
        this_01 = UserInfo.Instance;
        var auStack_78 = this_01.GetDungeonEnterLimitObj(limitTable.id);
        this_03 = limitTable.list;
        var limitObj = auStack_78;
        iVar1 = limitObj.mPurchaseCount;
        iVar2 = this_03.Count;
        if ((iVar1) < (iVar2))
        {
            var listIndex = limitObj.mPurchaseCount;
            pCVar3 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("dungeon_popup_txt_05");
            var auStack_78_00 = limitTable.list[listIndex];
            var iStack_54 = auStack_78_00.enterLimit;
            GStack_90 = limitTable.list[listIndex];
            var iStack_58 = GStack_90.price;
            iVar2 = limitTable.list.Count;
            iStack_94 = (iVar2) - (limitObj.mPurchaseCount);
            pSVar5 = UtilityClass.StrFormat_2(pSVar5, iStack_54, iStack_58, iStack_94);
            pCVar3.ShowYesNo(pSVar5, string.Empty, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
            {
                bool bVar2;
                TableManager this_00;
                NetworkManager this_01;
                HttpData_SetDungeonEnterLimitReset this_02;
                List<InnerDungeonLimitTalbeStr> pLVar3;
                InnerDungeonLimitTalbeStr GStack_58;

                if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                {
                    pLVar3 = limitTable.list;
                    var auStack_150 = pLVar3[listIndex];
                    var bVar1 = auStack_150.goodsType;
                    pLVar3 = limitTable.list;
                    GStack_58 = pLVar3[listIndex];
                    bVar2 = UIUtilityClass.IsEnoughGoods(bVar1, GStack_58.price);
                    if (bVar2)
                    {
                        this_00 = TableManager.Instance;
                        var auStack_150_00 = this_00.GetStage(this.OCOMJJHPJNL.mID, StageIndex.Stage1);
                        this_01 = NetworkManager.Instance;
                        this_02 = new(auStack_150_00.mID);
                        this_01.SendPacket<HttpData_SetDungeonEnterLimitReset>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
                        {
                            int HFLBOOGDAIF;
                            bool LNENGBAHBKI;
                            UserInfo pUVar1;
                            EnterCount this_00;
                            GameObject BGPFPBHEKJL;
                            GameObject[] pGVar4;
                            int uVar5;
                            List<InnerDungeonLimitTalbeStr> pLVar6;
                            InnerDungeonLimitTalbeStr GStack_80;
                            InnerDungeonLimitTalbeStr GStack_68;

                            pUVar1 = UserInfo.Instance;
                            pUVar1.AddDungeonEnterLimit(KPKFOPLHEJN);
                            pUVar1 = UserInfo.Instance;
                            var GStack_68_00 = pUVar1.GetDungeonEnterLimitObj(limitTable.id);
                            limitObj = GStack_68_00;
                            this_00 = this.KEJHEEBNHIM;
                            if ((limitObj.mId) == (0))
                            {
                                pLVar6 = limitTable.list;
                                GStack_68 = pLVar6[0];
                                pLVar6 = limitTable.list;
                                GStack_80 = pLVar6[0];
                                HFLBOOGDAIF = GStack_68.enterLimit;
                            }
                            else
                            {
                                pLVar6 = limitTable.list;
                                HFLBOOGDAIF = limitObj.mLimitCount;
                                GStack_68 = pLVar6[0];
                                GStack_80.enterLimit = GStack_68.enterLimit;
                            }
                            this_00.Set_1(HFLBOOGDAIF, GStack_80.enterLimit);
                            pUVar1 = UserInfo.Instance;
                            if ((pUVar1) != (null))
                            {
                                LNENGBAHBKI = pUVar1.IsAbleToJoinUltimateEvolution();
                                uVar5 = 0;
                                while (true)
                                {
                                    pGVar4 = this.NAMLJCLNEHB;
                                    if ((pGVar4.Length) <= (uVar5))
                                    {
                                        return;
                                    }
                                    pGVar4 = this.NAMLJCLNEHB;
                                    BGPFPBHEKJL = pGVar4[uVar5];
                                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, LNENGBAHBKI);
                                    uVar5 = (uVar5) + (1);
                                }
                            }
                        }, true);
                    }
                    else
                    {
                        pLVar3 = limitTable.list;
                        auStack_150 = pLVar3[listIndex];
                        UIUtilityClass.ShowNotEnoughGoodsPopup(auStack_150.goodsType, null, null);
                    }
                }
                return;
            });
        }
        else
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("dungeon_popup_txt_23");
            pCVar3.ShowOk(pSVar5, string.Empty, string.Empty, null);
        }
        return;
    }

    public void ChangeChapter()
    {
        DUNGEON_TYPE OMFLOJFMKNO;
        TableManager pTVar1;
        ChapterStr[] pGVar2;
        UserInfo this_01;
        ChapterSlot this_02;
        ChapterType OMFLOJFMKNO_00;
        int index;
        EnterCount this_04;
        int HFLBOOGDAIF;
        int HNBCIIJEDDE;
        List<InnerDungeonLimitTalbeStr> pLVar6;
        DungeonLimitTalbeStr GVar7;
        ChapterStr GStack_188;
        InnerDungeonLimitTalbeStr aGStack_100;
        InnerDungeonLimitTalbeStr GStack_78;

        OMFLOJFMKNO_00 = ChapterType.Evolution_Material;
        if ((this.PODAIMGPOEC) != (0))
        {
            OMFLOJFMKNO_00 = ChapterType.Legend_Material;
        }
        pTVar1 = TableManager.Instance;
        pGVar2 = pTVar1.GetChapters(OMFLOJFMKNO_00);
        index = 0;
        do
        {
            if ((pGVar2.Length) <= (index))
            {
                return;
            }
            if ((index) == (1))
            {
                this.OCOMJJHPJNL = pGVar2[1];
                pTVar1 = TableManager.Instance;
                GVar7 = pTVar1.GetDungeonLimitTable(this.OCOMJJHPJNL.mDungeonLimitId);
                var limitTable = GVar7;
                this_01 = UserInfo.Instance;
                var aGStack_100_00 = this_01.GetDungeonEnterLimitObj(limitTable.id);
                HFLBOOGDAIF = aGStack_100_00.mLimitCount;
                this_04 = this.KEJHEEBNHIM;
                pLVar6 = limitTable.list;
                if ((aGStack_100_00.mId) == (0))
                {
                    aGStack_100 = pLVar6[0];
                    HFLBOOGDAIF = aGStack_100_00.mLimitCount;
                    pLVar6 = limitTable.list;
                    GStack_78 = pLVar6[0];
                    HNBCIIJEDDE = GStack_78.enterLimit;
                    this_04.Set(HFLBOOGDAIF, HNBCIIJEDDE, () =>
                    {
                        this.BuyDungeonEnterLimit(limitTable);
                        return;
                    });
                }
                else
                {
                    aGStack_100 = pLVar6[0];
                    HNBCIIJEDDE = aGStack_100_00.mLimitCount;
                    this_04.Set(HFLBOOGDAIF, HNBCIIJEDDE, () =>
                    {
                        this.BuyDungeonEnterLimit(limitTable);
                        return;
                    });
                }
            }
            this_02 = this.IKBAPMMLKFI[index];
            var aGStack_100_01 = pGVar2[index];
            OMFLOJFMKNO = this.PODAIMGPOEC;
            GStack_188 = aGStack_100_01;
            this_02.Set(GStack_188, OMFLOJFMKNO, true, this.CloseAllChapter, this.RepositionTable, index);
            index = (index) + (1);
        } while (true);
    }

    public void ChangeImage()
    {
        int uVar1;
        GameObject[] pGVar3;
        GameObject BGPFPBHEKJL;
        int uVar4;

        uVar4 = 0;
        while (true)
        {
            if ((this.GCHNFLEGCOP.Length) <= (uVar4))
            {
                return;
            }
            pGVar3 = this.IMMHFAELCHB;
            if ((pGVar3.Length) <= (uVar4))
            {
                break;
            }
            BGPFPBHEKJL = pGVar3[uVar4];
            uVar1 = (int)this.PODAIMGPOEC;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (uVar4) == (uVar1));
            uVar4 = (uVar4) + (1);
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

    public void SetGroupBGSize()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        Transform pTVar6;
        ChapterSlot this_00;
        Transform pTVar7;
        ChapterSlot pUVar8;
        int iVar9;
        UISprite[] pUVar10;
        int iVar11;
        UISprite pUVar12;
        Vector3 VVar13;
        Vector3 VVar14;
        Vector3 VStack_90;
        Vector3 VStack_80;

        pUVar10 = this.FFNLCICBJCC;
        pTVar6 = pUVar10[0].transform;
        this_00 = this.IKBAPMMLKFI[0];
        pTVar7 = this_00.transform;
        VVar13 = pTVar7.localPosition;
        iVar11 = this.NOOJDCDIEKI;
        pTVar7 = this.CCNBFGLJDCA.transform;
        VVar14 = pTVar7.localPosition;
        VStack_80 = new(0.0f, (VVar13.y) + (((iVar11) * (0.5f)) + ((VVar14.y) + (-(15.0f)))), 0.0f);
        VVar13.z = VStack_80.z;
        VVar13.x = VStack_80.x;
        VVar13.y = VStack_80.y;
        pTVar6.localPosition = VVar13;
        pUVar10 = this.FFNLCICBJCC;
        pTVar6 = pUVar10[1].transform;
        pTVar7 = this.KEJHEEBNHIM.transform;
        VVar13 = pTVar7.localPosition;
        iVar11 = this.NOOJDCDIEKI;
        pTVar7 = this.CCNBFGLJDCA.transform;
        VVar14 = pTVar7.localPosition;
        VStack_90 = new(0.0f, (VVar13.y) + (((iVar11) * (0.5f)) + ((-(40.0f)) + ((VVar14.y) + (-(15.0f))))), 0.0f);
        VVar14.z = VStack_90.z;
        VVar14.x = VStack_90.x;
        VVar14.y = VStack_90.y;
        pTVar6.localPosition = VVar14;
        iVar11 = 0;
        iVar9 = -(1);
        while (true)
        {
            iVar3 = this.IKBAPMMLKFI.Count;
            if ((iVar3) <= (iVar11))
            {
                break;
            }
            pUVar8 = this.IKBAPMMLKFI[iVar11];
            bVar2 = pUVar8.IsShowStages();
            iVar1 = iVar11;
            if (!(bVar2))
            {
                iVar1 = iVar9;
            }
            iVar11 = (iVar11) + (1);
            iVar9 = iVar1;
        }
        if ((iVar9) < (0))
        {
            pUVar10 = this.FFNLCICBJCC;
            pUVar12 = pUVar10[0];
            iVar11 = (this.OIOFJGHHBFI) + (this.NOOJDCDIEKI);
        }
        else
        {
            pUVar8 = this.IKBAPMMLKFI[iVar9];
            iVar3 = pUVar8.StageNumber();
            pUVar10 = this.FFNLCICBJCC;
            pUVar12 = pUVar10[0];
            if ((iVar9) != (0))
            {
                pUVar12.height = (this.OIOFJGHHBFI) + (this.NOOJDCDIEKI);
                pUVar10 = this.FFNLCICBJCC;
                pUVar12 = pUVar10[1];
                iVar11 = this.NOOJDCDIEKI;
                iVar9 = this.OIOFJGHHBFI;
                iVar4 = this.IKBAPMMLKFI.Count;
                iVar11 = (this.GPAFMIEEPHA) + ((((iVar4) + (-(1))) * ((iVar9) + (iVar11))) + (((this.LEBOOMPDBCD) + (this.FEDNJABFNDJ)) * (iVar3)));
                pUVar12.height = iVar11;
                return;
            }
            iVar11 = (this.OIOFJGHHBFI) + ((this.NOOJDCDIEKI) + (((this.LEBOOMPDBCD) + (this.FEDNJABFNDJ)) * (iVar3)));
        }
        pUVar12.height = iVar11;
        pUVar10 = this.FFNLCICBJCC;
        pUVar12 = pUVar10[1];
        iVar11 = this.NOOJDCDIEKI;
        iVar9 = this.OIOFJGHHBFI;
        iVar3 = this.IKBAPMMLKFI.Count;
        iVar11 = (this.GPAFMIEEPHA) + (((iVar3) + (-(1))) * ((iVar9) + (iVar11)));
        pUVar12.height = iVar11;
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