using Goto;
using hive;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Summon : BaseMainUI
{
    public static int EVENT_SUMMON_ID;
    public static int EVENT_SUMMON_ID_2;
    private List<GameDefine.RewardItemObj> INIJGPALDPI;
    public List<GameDefine.CharacterObj> JPHHCOEDFDC;
    private GameDefine.SummonInfoStr PMKAFBJIKHL;
    private UIButton IPMDKPBCBPI;
    private UI_TopInfo HEFEKHLDEBK;
    private UIScrollView GDNBJHLMNDJ;
    private UIGrid CMKDFIGDPEC;
    private UI_Summon_Slot LJHOJOEBDAM;
    private List<UI_Summon_Slot> AJKPJKDJLNF;
    private UIButton NIOCHJFEPMK;
    private GameObject EMLMJMLADAE;
    private UIPlayTween OBJAHOODKLE;
    private GameObject NGOBMOFNBOF;
    private GameObject IHAOIDPABBM;
    private UILabel EFCGBMPCEIJ;
    private UILabel GNEKNDNNDDH;
    private UILabel AAFPOLIPCLM;
    private UILabel CJLGLHEFNMM;
    private GameObject CFPKGFEAFNK;
    private GameObject MONIHIHGKFG;
    private GameObject KBEGGFPEGCF;
    private GameObject KBEOONPONBA;
    private UI_Summon_Effect NMMNACPFMMD;
    public UI_Summon_Result BFKKEOBPMAG;
    private List<TweenPosition> JBADLGFEKCK;
    private int NNIIDFPBGHL;
    public bool CCBIOOCMKIA;
    private WaitForSeconds MHGPNDECLLJ;
    private WaitForSeconds HOLEBPPPJCK;
    private WaitForSeconds NHIGPMDHGIA;
    private WaitForSeconds DGKACMPJOCH;
    private UI_CrystalRotation BPAMIBLGAGK;
    private GameObject OFJIGIGJKGP;
    private UIButton LOPIGILPKJB;
    private UIButton NHFHOFODOOA;
    private GameObject OCFFAONOPLP;
    private GameObject FPIHAFHGGAB;
    private UIEventTrigger DDGDNGOMOBJ;
    private UIEventTrigger EPPLAFEEOKE;
    private UIProgressBar FAEEHLGHCHL;
    private GameObject ENPNBAMLBFF;
    private UILabel PPDEOIMLEMD;
    private GameObject JAPNOIAKFPK;
    private UI_ChatBar ILMJFPBPIMB;
    private GameObject NELPNOHAGDB;
    private bool _FLEHEELEPEJ_k__BackingField;
    public bool _BBCOFHDGEGI_k__BackingField;
    private UI_Summon_Event_Button FFIDDOIBLGK;
    private bool LHCLGJFJADH;

    static UI_Summon()
    {
        EVENT_SUMMON_ID = 1010;
        EVENT_SUMMON_ID_2 = 1016;
    }

    public override void Awake()
    {
        bool bVar2;
        int iVar3;
        SystemOption this_00;
        Transform pTVar4;
        GameObject pGVar5;
        UILabel pUVar6;
        UILabel CAEALONCJBN;
        UPResourceManager pUVar7;
        GameInfo pGVar8;
        string pSVar9;
        string b;
        UIButton pUVar12;
        UIManager this_01;
        UI_ChatBar pUVar13;
        TableManager pTVar14;
        UIButton pUVar15;
        UI_Summon this_02;
        UIButton pUVar16;
        UI_Summon_Event_Button pUVar17;
        List<EventDelegate> pLVar19;
        ChapterStr GStack_178;

        base.Awake();
        this.CCBIOOCMKIA = false;
        this._FLEHEELEPEJ_k__BackingField = false;
        this_00 = SystemOption.Instance;
        this_00.SetGraphicQualityShader(GameDefine.EGRAPHIC_QUALITY_TYPE.HIGH, -(1));
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Font_Test/Label_Bold");
        pGVar5 = pTVar4.gameObject;
        pUVar6 = pGVar5.GetComponent<UILabel>();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Font_Test/Label_Medium");
        pGVar5 = pTVar4.gameObject;
        CAEALONCJBN = pGVar5.GetComponent<UILabel>();
        pUVar7 = UPResourceManager.Instance;
        pUVar7.AddRebuildFont(pUVar6);
        pUVar7 = UPResourceManager.Instance;
        pUVar7.ResetRebuildFont(pUVar6);
        pGVar8 = GameInfo.Instance;
        pSVar9 = pGVar8.CurrentLanguage;
        b = ELANGUAGE_TYPE.Japanese.ToString();
        bVar2 = pSVar9 != b;
        if (bVar2)
        {
            pUVar7 = UPResourceManager.Instance;
            pUVar7.ResetRebuildFont(CAEALONCJBN);
            pUVar7 = UPResourceManager.Instance;
            pUVar7.AddRebuildFont(CAEALONCJBN);
        }
        SoundHelper.Play("bgm_menu01", 0.0f);
        pGVar8 = GameInfo.Instance;
        iVar3 = pGVar8.ContentsSceneChangedCount;
        pGVar8.ContentsSceneChangedCount = (iVar3) + (1);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_chat");
        pUVar12 = pTVar4.GetComponent<UIButton>();
        this.NHFHOFODOOA = pUVar12;
        pLVar19 = pUVar12.onClick;
        EventDelegate.Set(pLVar19, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar4 = this.NHFHOFODOOA.transform;
        pTVar4 = pTVar4.Find("Background/Badge");
        pGVar5 = pTVar4.gameObject;
        this.NELPNOHAGDB = pGVar5;
        UtilityClass.SetActiveSafe(pGVar5, false);
        this_01 = UIManager.Instance;
        pUVar13 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        this.ILMJFPBPIMB = pUVar13;
        pTVar4 = this.NHFHOFODOOA.transform;
        pUVar13.Init_1(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pUVar13 = this.ILMJFPBPIMB;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Base/Group_Left/Btn_Per");
        pUVar13.SetLeftAnchor(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_A, 1);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Cherins");
        pGVar5 = pTVar4.gameObject;
        this.KBEOONPONBA = pGVar5;
        pTVar4 = pGVar5.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar6 = pTVar4.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar9 = pTVar14.GetDescription("5star_select_15");
        pUVar6.text = pSVar9;
        pUVar15 = this.KBEOONPONBA.GetComponent<UIButton>();
        var GKMEFHBPPKM = pUVar15.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickCherinsTuto);
        pGVar5 = this.KBEOONPONBA;
        bVar2 = this.IsShowCherinsIcon();
        UtilityClass.SetActiveSafe(pGVar5, bVar2);
        pGVar8 = GameInfo.Instance;
        GStack_178 = new();
        pGVar8.CurrentChapter = GStack_178;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Base/Group_Summonpoint");
        pGVar5 = pTVar4.gameObject;
        this.OCFFAONOPLP = pGVar5;
        pTVar4 = pGVar5.transform;
        pTVar4 = pTVar4.Find("Group_Summonpoint_Btn_Item");
        pUVar16 = pTVar4.GetComponent<UIButton>();
        pTVar4 = pUVar16.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar6 = pTVar4.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar9 = pTVar14.GetDescription("letter_sys_007");
        pUVar6.text = pSVar9;
        pLVar19 = pUVar16.onClick;
        EventDelegate.Set(pLVar19, () =>
        {
            int iVar1;
            TableManager this_00;
            UserInfo pPVar2;
            NetworkManager this_01;
            HttpData_GetSummonPointReward BMNGCPCMGPJ;
            GameTableDataStr GVar4;

            this_00 = TableManager.Instance;
            GVar4 = this_00.GetGameInfo(0xc3564, 0);
            pPVar2 = UserInfo.Instance;
            iVar1 = pPVar2.mSummonPoint;
            if ((iVar1) < (GVar4.mValue01))
            {
                return;
            }
            this_01 = NetworkManager.Instance;
            BMNGCPCMGPJ = new();
            this_01.SendPacket<HttpData_GetSummonPointReward>(BMNGCPCMGPJ, this.OnReceiveGetSummonPointReward, true);
            return;
        });
        pTVar4 = pUVar16.transform;
        pTVar4 = pTVar4.Find("Fx_ChapterReward");
        pGVar5 = pTVar4.gameObject;
        this.FPIHAFHGGAB = pGVar5;
        pGVar5.SetActive(false);
        pTVar4 = this.OCFFAONOPLP.transform;
        pTVar4 = pTVar4.Find("Background");
        var pUVar16_1 = pTVar4.GetComponent<UIProgressBar>();
        this.FAEEHLGHCHL = pUVar16_1;
        if ((this.OCFFAONOPLP) != (null))
        {
            pTVar4 = this.OCFFAONOPLP.transform;
            pTVar4 = pTVar4.Find("Textbar/Group_Summonpoint_Label_Description");
            pUVar6 = pTVar4.GetComponent<UILabel>();
            pTVar14 = TableManager.Instance;
            pSVar9 = pTVar14.GetDescription("summon_point_04");
            pUVar6.text = pSVar9;
            pTVar4 = this.FAEEHLGHCHL.transform;
            pTVar4 = pTVar4.Find("UI_Summon_gauge_Label_Count");
            pUVar6 = pTVar4.GetComponent<UILabel>();
            this.PPDEOIMLEMD = pUVar6;
            pTVar4 = this.FAEEHLGHCHL.transform;
            pTVar4 = pTVar4.Find("Full");
            pGVar5 = pTVar4.gameObject;
            this.JAPNOIAKFPK = pGVar5;
            pTVar4 = this.OCFFAONOPLP.transform;
            pTVar4 = pTVar4.Find("Group_Summonpoint_Btn_ItemInfo");
            pUVar16 = pTVar4.GetComponent<UIButton>();
            pLVar19 = pUVar16.onClick;
            EventDelegate.Set(pLVar19, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_Summon_PointGuide);
                return;
            });
            pTVar4 = this.OCFFAONOPLP.transform;
            pTVar4 = pTVar4.Find("Group_Summonpoint_Btn_guide");
            if ((pTVar4) != (null))
            {
                pUVar16 = pTVar4.GetComponent<UIButton>();
                pLVar19 = pUVar16.onClick;
                EventDelegate.Set(pLVar19, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.CreateSubUI(UIManager.eSUB_UI.UI_Summon_PointGuide);
                    return;
                });
                this.UpdateSummonPoint();
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Btn_Event");
                pGVar5 = pTVar4.gameObject;
                if ((pGVar5) != (null))
                {
                    pUVar17 = pGVar5.AddComponent<UI_Summon_Event_Button>();
                    this.FFIDDOIBLGK = pUVar17;
                    return;
                }
            }
        }
    }


    public void OnDestroy()
    {
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM;
        SystemOption this_00;
        if ((this.INIJGPALDPI) != (null))
        {
            this.INIJGPALDPI.Clear();
        }
        if ((this.JPHHCOEDFDC) != (null))
        {
            this.JPHHCOEDFDC.Clear();
        }
        if ((this.AJKPJKDJLNF) != (null))
        {
            this.AJKPJKDJLNF.Clear();
        }
        this.HOLEBPPPJCK = null;
        this.NHIGPMDHGIA = null;
        this.MHGPNDECLLJ = null;
        EODEHPPLFGM = (EGRAPHIC_QUALITY_TYPE)LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        this_00 = SystemOption.Instance;
        this_00.SetGraphicQualityShader(EODEHPPLFGM, -(1));
        return;
    }


    public void Start()
    {
        bool LNENGBAHBKI;
        int iVar2;
        UIManager pUVar3;
        UI_TopInfo this_00;
        UI_TopInfo.eGOODS[] MKIHBKGJBNC;
        Transform pTVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        UPResourceManager this_01;
        GameObject this_02;
        Transform pTVar9;
        GameObject pGVar10;
        UI_Summon_Effect pUVar11;
        UI_Summon_Result pUVar12;
        List<TweenPosition> pLVar13;
        TweenPosition pUVar14;
        UITweener this_03;
        TweenPosition pDVar15;
        UIButton pUVar17;
        UIPlayTween pUVar18;
        UIScrollView pUVar19;
        UPSceneManager this_04;
        Action this_05;
        UI_Summon this_06;
        SubscribeWhisperBadge this_07;
        int index;
        List<EventDelegate> pLVar22;
        Vector3 VVar25;
        Vector2 VVar26;
        Vector3 VStack_a0;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        this.HEFEKHLDEBK = this_00;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_00.ShowOtherType(MKIHBKGJBNC);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/Group_Top/Label_Title");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("lobby_0002");
        pUVar6.text = pSVar8;
        this_01 = UPResourceManager.Instance;
        this_02 = this_01.LoadResource<GameObject>("UI/Prefab/UI_Summon_3D_Model", null, -(1), null, UPSoundManager.Type.None);
        this.CFPKGFEAFNK = this_02;
        pTVar5 = this_02.transform;
        pTVar9 = this.transform;
        pTVar5.parent = pTVar9;
        pTVar5 = this.CFPKGFEAFNK.transform;
        pTVar5 = pTVar5.Find("UI_Summon_Effect");
        pGVar10 = pTVar5.gameObject;
        pUVar11 = pGVar10.GetComponent<UI_Summon_Effect>();
        this.NMMNACPFMMD = pUVar11;
        pUVar11.CAGAMGOHHOE = this;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Result");
        pGVar10 = pTVar5.gameObject;
        this.MONIHIHGKFG = pGVar10;
        pTVar5 = pGVar10.transform;
        pTVar5 = pTVar5.Find("UI_Summon_Result");
        pGVar10 = pTVar5.gameObject;
        pUVar12 = pGVar10.AddComponent<UI_Summon_Result>();
        this.BFKKEOBPMAG = pUVar12;
        pUVar12.CAGAMGOHHOE = this;
        pGVar10 = this.MONIHIHGKFG;
        UtilityClass.SetActiveSafe(pGVar10, false);
        pLVar13 = new();
        this.JBADLGFEKCK = pLVar13;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/Group_Left");
        pUVar14 = pTVar5.GetComponent<TweenPosition>();
        pLVar13.Add(pUVar14);
        pLVar13 = this.JBADLGFEKCK;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/Group_Top");
        pUVar14 = pTVar5.GetComponent<TweenPosition>();
        pLVar13.Add(pUVar14);
        pLVar13 = this.JBADLGFEKCK;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List");
        pUVar14 = pTVar5.GetComponent<TweenPosition>();
        pLVar13.Add(pUVar14);
        pLVar13 = this.JBADLGFEKCK;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_Event/Button");
        pUVar14 = pTVar5.GetComponent<TweenPosition>();
        pLVar13.Add(pUVar14);
        index = 0;
        while (true)
        {
            iVar2 = this.JBADLGFEKCK.Count;
            pLVar13 = this.JBADLGFEKCK;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_03 = pLVar13[index];
            this_03.ResetToBeginning();
            index = (index) + (1);
        }
        pDVar15 = pLVar13[0];
        pLVar22 = pDVar15.onFinished;
        EventDelegate.Set(pLVar22, () =>
        {
            Vector3 rhs;
            bool bVar1;
            TweenPosition pDVar2;
            Transform this_00;
            GameObject this_01;
            Vector3 lhs;

            pDVar2 = this.JBADLGFEKCK[0];
            this_00 = pDVar2.transform;
            lhs = this_00.localPosition;
            pDVar2 = this.JBADLGFEKCK[0];
            rhs = pDVar2.from;
            bVar1 = lhs == rhs;
            if (!(bVar1))
            {
                return;
            }
            this_01 = this.NHFHOFODOOA.gameObject;
            this_01.SetActive(true);
            this.UpdateSummonPoint();
            this.OCFFAONOPLP.SetActive(true);
            return;
        });
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/Group_Top/Btn_Back");
        pUVar17 = pTVar5.GetComponent<UIButton>();
        this.IPMDKPBCBPI = pUVar17;
        pLVar22 = pUVar17.onClick;
        EventDelegate.Set(pLVar22, this.ClickBack);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/Group_Left/Btn_Per");
        var pUVar14_1 = pTVar5.GetComponent<UIButton>();
        pLVar22 = pUVar14_1.onClick;
        EventDelegate.Set(pLVar22, this.ClickProbability);
        pTVar5 = pUVar14_1.transform;
        pTVar5 = pTVar5.Find("Label");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common2014");
        pUVar6.text = pSVar8;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/Group_Skip");
        pGVar10 = pTVar5.gameObject;
        this.KBEGGFPEGCF = pGVar10;
        pTVar5 = pGVar10.transform;
        pTVar5 = pTVar5.Find("Btn_Skip");
        pUVar14_1 = pTVar5.GetComponent<UIButton>();
        pLVar22 = pUVar14_1.onClick;
        EventDelegate.Set(pLVar22, this.ClickSkip);
        pTVar5 = this.KBEGGFPEGCF.transform;
        pTVar5 = pTVar5.Find("Btn_Skip/Label");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common0065");
        pUVar6.text = pSVar8;
        pTVar5 = this.KBEGGFPEGCF.transform;
        pTVar5 = pTVar5.Find("Btn_Skip_Whole");
        pUVar14_1 = pTVar5.GetComponent<UIButton>();
        pLVar22 = pUVar14_1.onClick;
        EventDelegate.Set(pLVar22, this.ClickSkipWhole);
        pGVar10 = this.KBEGGFPEGCF;
        UtilityClass.SetActiveSafe(pGVar10, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Group_Select");
        pGVar10 = pTVar5.gameObject;
        this.EMLMJMLADAE = pGVar10;
        UtilityClass.SetActiveSafe(pGVar10, false);
        pUVar18 = this.EMLMJMLADAE.GetComponent<UIPlayTween>();
        this.OBJAHOODKLE = pUVar18;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Scroll View");
        pUVar19 = pTVar5.GetComponent<UIScrollView>();
        this.GDNBJHLMNDJ = pUVar19;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Scroll View/Grid");
        var pUVar14_2 = pTVar5.GetComponent<UIGrid>();
        this.CMKDFIGDPEC = pUVar14_2;
        pUVar3 = UIManager.Instance;
        VVar26 = pUVar3.GetFullScreenSize();
        pTVar5 = this.EMLMJMLADAE.transform;
        pTVar9 = this.CMKDFIGDPEC.GetChild(0);
        pTVar9 = pTVar9.transform;
        VVar25 = pTVar9.position;
        pTVar5.position = VVar25;
        pUVar19 = this.GDNBJHLMNDJ;
        pTVar5 = this.EMLMJMLADAE.transform;
        VVar25 = pTVar5.localPosition;
        VStack_a0 = new(-(((VVar26.x) * (0.5f)) + ((-(110.0f)) + (VVar25.x))), 0, 0);
        pUVar19.MoveRelative(VStack_a0);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Btn_Summon");
        pUVar17 = pTVar5.GetComponent<UIButton>();
        this.NIOCHJFEPMK = pUVar17;
        pLVar22 = pUVar17.onClick;
        EventDelegate.Set(pLVar22, this.ClickSummon);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Btn_Summon");
        pGVar10 = pTVar5.gameObject;
        this.NGOBMOFNBOF = pGVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Btn_Summon/Dimmed");
        pGVar10 = pTVar5.gameObject;
        this.IHAOIDPABBM = pGVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Btn_Summon/Type1_Label");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        this.EFCGBMPCEIJ = pUVar6;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Btn_Summon/Type1_Label/Label_Item");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        this.GNEKNDNNDDH = pUVar6;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Btn_Summon/Type2_Label");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        this.AAFPOLIPCLM = pUVar6;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/List_Anchor/Group_List/Item_Info/Label_Info");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        this.CJLGLHEFNMM = pUVar6;
        pGVar10 = this.NGOBMOFNBOF.gameObject;
        UtilityClass.SetActiveSafe(pGVar10, false);
        pUVar6 = this.EFCGBMPCEIJ;
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("lobby_0002");
        pUVar6.text = pSVar8;
        pUVar6 = this.AAFPOLIPCLM;
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("lobby_0002");
        pUVar6.text = pSVar8;
        pUVar6 = this.CJLGLHEFNMM;
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("summon_0115");
        pUVar6.text = pSVar8;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/Group_Left/Btn_Summonlist");
        pGVar10 = pTVar5.gameObject;
        this.OFJIGIGJKGP = pGVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Base/Group_Left/Btn_Summonlist");
        pUVar17 = pTVar5.GetComponent<UIButton>();
        this.LOPIGILPKJB = pUVar17;
        pTVar5 = pUVar17.transform;
        pTVar5 = pTVar5.Find("Label");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        var pMVar20 = pTVar7.GetDescription("summon_0133");
        pUVar6.text = pMVar20;
        ToMove.Clear();
        this.CreateSummonInfos();
        this_04 = UPSceneManager.Instance;
        this_04.EndFade(() => _FLEHEELEPEJ_k__BackingField = true, 0.5f);
        this.GDNBJHLMNDJ.enabled = true;
        pGVar10 = this.gameObject;
        var this_06_1 = pGVar10.AddComponent<UI_CrystalRotation>();
        pGVar10 = this.KBEOONPONBA;
        this.BPAMIBLGAGK = this_06_1;
        LNENGBAHBKI = this.IsShowCherinsIcon();
        UtilityClass.SetActiveSafe(pGVar10, LNENGBAHBKI);
        this._BBCOFHDGEGI_k__BackingField = false;
        pGVar10 = this.NELPNOHAGDB;
        this_07 = new(pGVar10);
        this.mIWhisper = this_07;
        return;
    }

    public void LateUpdate()
    {
        bool bVar1;
        Transform this_00;
        Transform this_01;
        UI_Summon_Slot x;
        Vector3 value;

        x = this.LJHOJOEBDAM;
        bVar1 = x == null;
        if (!(bVar1))
        {
            bVar1 = this.EMLMJMLADAE.activeInHierarchy;
            if (bVar1)
            {
                this_00 = this.EMLMJMLADAE.transform;
                this_01 = this.LJHOJOEBDAM.transform;
                value = this_01.position;
                this_00.position = value;
                this.RefreshSummonButton(false);
                return;
            }
        }
        return;
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        TableManager this_00;
        GameObject this_01;
        GameObject pOVar3;

        if ((this._FLEHEELEPEJ_k__BackingField) != (false))
        {
            pOVar3 = this.KBEGGFPEGCF;
            bVar1 = pOVar3 == null;
            if (!(bVar1))
            {
                pOVar3 = this.MONIHIHGKFG;
                bVar1 = pOVar3 == null;
                if (!(bVar1))
                {
                    this_00 = TableManager.Instance;
                    bVar1 = this_00.IsBlockedFunctionControl("9005");
                    if ((bVar1) || ((this._BBCOFHDGEGI_k__BackingField) == (false)))
                    {
                        bVar1 = this.KBEGGFPEGCF.activeInHierarchy;
                        if (bVar1)
                        {
                            this.ClickSkip();
                            return;
                        }
                        bVar1 = this.MONIHIHGKFG.activeSelf;
                        if (!(bVar1))
                        {
                            this.ClickBack();
                            return;
                        }
                        this_01 = this.BFKKEOBPMAG.gameObject;
                        bVar1 = this_01.activeSelf;
                        if (bVar1)
                        {
                            this.BFKKEOBPMAG.BackFunction();
                            return;
                        }
                    }
                }
            }
        }
        return;
    }

    public UI_Summon()
    {
        List<RewardItemObj> this_00;
        List<CharacterObj> this_01;
        List<UI_Summon_Slot> this_02;
        WaitForSeconds pWVar1;

        this_00 = new();
        this.INIJGPALDPI = this_00;
        this_01 = new();
        this.JPHHCOEDFDC = this_01;
        this_02 = new();
        this.AJKPJKDJLNF = this_02;
        pWVar1 = new(0.5f);
        this.MHGPNDECLLJ = pWVar1;
        pWVar1 = new(0.1f);
        this.HOLEBPPPJCK = pWVar1;
        pWVar1 = new(0.3f);
        this.NHIGPMDHGIA = pWVar1;
        pWVar1 = new(0.3f);
        this.DGKACMPJOCH = pWVar1;
        return;
    }

    public void ClickBack()
    {
        UPSceneManager this_00;

        this_00 = UPSceneManager.Instance;
        this_00.BeginFade(() =>
        {
            ChatManager this_00;
            UPSceneManager this_01;

            this_00 = ChatManager.Instance;
            this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
            this_01 = UPSceneManager.Instance;
            this_01.LoadSceneLobbyOther("Lobby", null);
            return;
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void ClickCherinsTuto()
    {
        UIManager this_00;
        UI_Tutorial_Select_Character_Popup this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Tutorial_Select_Character_Popup) as UI_Tutorial_Select_Character_Popup;
        this_01.Init();
        return;
    }

    public void ClickProbability()
    {
        HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.SummonProbability, PromotionCustomType.VIEW);
        return;
    }

    public void ClickSkip()
    {
        int iVar1;
        TableManager pTVar2;
        int index;
        CharacterTableStr GStack_1d8;
        CharacterObj GStack_120;

        if ((this.PMKAFBJIKHL.mButtonRepeatValue) == (1))
        {
            if ((this.NMMNACPFMMD) != (null))
            {
                this.NMMNACPFMMD.PlayAnimationCamera(UI_Summon_Effect.ECAMERA_STATE.END);
                return;
            }
        }
        this.LHCLGJFJADH = true;
        pTVar2 = TableManager.Instance;
        GStack_120 = this.JPHHCOEDFDC[this.NNIIDFPBGHL];
        GStack_1d8 = pTVar2.GetCharacterTable(GStack_120.mID);
        if ((GStack_1d8.mGrade) < (4))
        {
            index = 0;
            while (true)
            {
                iVar1 = this.JPHHCOEDFDC.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                if ((this.NNIIDFPBGHL) < (index))
                {
                    pTVar2 = TableManager.Instance;
                    GStack_120 = this.JPHHCOEDFDC[index];
                    GStack_1d8 = pTVar2.GetCharacterTable(GStack_120.mID);
                    if ((3) < (GStack_1d8.mGrade))
                    {
                        if ((-(1)) < (index))
                        {
                            this.NNIIDFPBGHL = index;
                            if ((this.NMMNACPFMMD) != (null))
                            {
                                this.NMMNACPFMMD.ResetSummonVideo();
                                this.ClickOKResult_Once();
                                return;
                            }
                        }
                        break;
                    }
                }
                index = (index) + (1);
            }
            this.NNIIDFPBGHL = this.PMKAFBJIKHL.mButtonRepeatValue;
            this.NMMNACPFMMD.PlayAnimationCamera(UI_Summon_Effect.ECAMERA_STATE.END);
        }
        else
        {
            this.ClickSkipWhole();
        }
        return;
    }

    public void ClickSkipWhole()
    {
        this.NMMNACPFMMD.PlayAnimationCamera(UI_Summon_Effect.ECAMERA_STATE.END);
        return;
    }

    public void ClickSummon()
    {
        EGAME_GOODS_TYPE bVar1;
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager pUVar4;
        UI_Summon_Select_Character this_01;
        SummonInfoStr pGVar7;
        SummonInfoStr GStack_4b0;

        pTVar3 = TableManager.Instance;
        pGVar7 = this.PMKAFBJIKHL;
        bVar2 = pTVar3.IsBlockedFunctionControlInt("SummonTab", pGVar7.mId);
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            if ((pTVar3) != (null))
            {
                NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
                if ((this_00) != (null))
                {
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                }
            }
        }
        bVar2 = this.NotEnoughGoodsCheck();
        if (bVar2)
        {
            return;
        }
        bVar1 = this.PMKAFBJIKHL.mPriceType;
        if ((bVar1) < EGAME_GOODS_TYPE.FOURSTAR_SELECT_SUMMON_TICKET)
        {
            if ((bVar1) == EGAME_GOODS_TYPE.ELYON)
            {
                this.ElyonUsePopup();
                return;
            }
            if ((bVar1) != EGAME_GOODS_TYPE.FIVESTAR_SELECT_SUMMON_TICKET)
            {
                GStack_4b0 = pGVar7;
                this.StartSummon(GStack_4b0);
                return;
            }
            pUVar4 = UIManager.Instance;
            this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Summon_Select_Character) as UI_Summon_Select_Character;
        }
        else if (bVar1 == EGAME_GOODS_TYPE.FOURSTAR_SELECT_SUMMON_TICKET)
        {
            pUVar4 = UIManager.Instance;
            this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Summon_Select_Character) as UI_Summon_Select_Character;
        }
        else
        {
            if ((bVar1) != EGAME_GOODS_TYPE.LEGEND_SELECT_SUMMON_TICKET)
            {
                GStack_4b0 = pGVar7;
                this.StartSummon(GStack_4b0);
                return;
            }
            pUVar4 = UIManager.Instance;
            this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Summon_Select_Character) as UI_Summon_Select_Character;
        }
        this_01.Init(pGVar7, this);
        return;
    }

    public void ClickSummonSlot(UI_Summon_Slot KJHPPCOHEEI)
    {
        string ppSVar1;
        int iVar2;
        bool bVar3;
        UIManager this_00;
        Transform pTVar4;
        Transform this_01;
        GameObject pGVar5;
        UIScrollView pUVar6;
        UI_ChatBar this_03;
        List<EventDelegate> GKMEFHBPPKM;
        float fVar13;
        Vector3 VVar14;
        Vector2 VVar15;

        this.LJHOJOEBDAM = KJHPPCOHEEI;
        var auStack_110 = KJHPPCOHEEI.mSummonInfo;
        this.PMKAFBJIKHL = auStack_110;
        pGVar5 = this.EMLMJMLADAE;
        UtilityClass.SetActiveSafe(pGVar5, true);
        this.OBJAHOODKLE.resetOnPlay = true;
        this.OBJAHOODKLE.Play(true);
        UtilityClass.SetActiveSafe(this.NGOBMOFNBOF, true);
        this_00 = UIManager.Instance;
        VVar15 = this_00.GetFullScreenSize();
        pTVar4 = this.EMLMJMLADAE.transform;
        this_01 = this.LJHOJOEBDAM.transform;
        VVar14 = this_01.position;
        pTVar4.position = VVar14;
        fVar13 = ((VVar15.x) * (0.5f)) + (-(110.0f));
        pTVar4 = this.EMLMJMLADAE.transform;
        VVar14 = pTVar4.localPosition;
        if ((-(fVar13)) <= (VVar14.x))
        {
            pTVar4 = this.EMLMJMLADAE.transform;
            VVar14 = pTVar4.localPosition;
            if ((VVar14.x) <= (fVar13))
            {
                this.RefreshSummonButton(true);
                this.CJLGLHEFNMM.text = this.PMKAFBJIKHL.mTitleStr;
                iVar2 = this.PMKAFBJIKHL.mId;
                pGVar5 = this.OFJIGIGJKGP;
                UtilityClass.SetActiveSafe(pGVar5, iVar2 >= 3000 && ((iVar2) - (3000)) < (5));
                this_03 = this.ILMJFPBPIMB;
                pTVar4 = this.transform;
                bVar3 = this.OFJIGIGJKGP.activeSelf;
                ppSVar1 = "Group_Base/Group_Left/Btn_Summonlist";
                if (!(bVar3))
                {
                    ppSVar1 = "Group_Base/Group_Left/Btn_Per";
                }
                pTVar4 = pTVar4.Find(ppSVar1);
                this_03.SetLeftAnchor(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_A, 1);
                bVar3 = this.OFJIGIGJKGP.activeSelf;
                if (bVar3)
                {
                    GKMEFHBPPKM = this.LOPIGILPKJB.onClick;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        UIManager this_00;
                        UI_Summon_List this_01;

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Summon_List) as UI_Summon_List;
                        this_01.Init(this.PMKAFBJIKHL.mId);
                        return;
                    });
                }
                return;
            }
            pUVar6 = this.GDNBJHLMNDJ;
            pTVar4 = this.EMLMJMLADAE.transform;
            VVar14 = pTVar4.localPosition;
            fVar13 = (VVar14.x) - (fVar13);
        }
        else
        {
            pUVar6 = this.GDNBJHLMNDJ;
            pTVar4 = this.EMLMJMLADAE.transform;
            VVar14 = pTVar4.localPosition;
            fVar13 = (fVar13) + (VVar14.x);
        }
        var auStack_110_1 = new Vector3(-fVar13, 0, 0);
        pUVar6.MoveRelative(auStack_110_1);
        this.RefreshSummonButton(true);
        this.CJLGLHEFNMM.text = this.PMKAFBJIKHL.mTitleStr;
        iVar2 = this.PMKAFBJIKHL.mId;
        pGVar5 = this.OFJIGIGJKGP;
        UtilityClass.SetActiveSafe(pGVar5, iVar2 >= 3000 && ((iVar2) - (3000)) < (5));
        this_03 = this.ILMJFPBPIMB;
        pTVar4 = this.transform;
        bVar3 = this.OFJIGIGJKGP.activeSelf;
        ppSVar1 = "Group_Base/Group_Left/Btn_Summonlist";
        if (!(bVar3))
        {
            ppSVar1 = "Group_Base/Group_Left/Btn_Per";
        }
        pTVar4 = pTVar4.Find(ppSVar1);
        this_03.SetLeftAnchor(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_A, 1);
        bVar3 = this.OFJIGIGJKGP.activeSelf;
        if (bVar3)
        {
            GKMEFHBPPKM = this.LOPIGILPKJB.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                UIManager this_00;
                UI_Summon_List this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Summon_List) as UI_Summon_List;
                this_01.Init(this.PMKAFBJIKHL.mId);
                return;
            });
        }
        return;
    }

    public void CreateSummonInfos()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        Dictionary<int, SummonInfoStr> this_00;
        List<SummonInfoStr> this_01;
        bool uVar5;
        UserInfo pUVar6;
        Transform pTVar7;
        GameObject original;
        GameObject pUVar8;
        Transform pTVar9;
        UI_Summon_Slot pUVar10;
        string pSVar11;
        string OOOLKEIFGEB;
        GameObject this_02;
        UIGrid pUVar14;
        UI_Summon_Slot pUVar15;
        UI_Summon_Event_Button this_04;
        int iVar16;
        List<UI_Summon_Slot> this_05;
        Vector3 value;
        SummonInfoStr GStack_710;
        SummonInfoStr GStack_670;
        SummonInfoStr GStack_5d0;

        pTVar4 = TableManager.Instance;
        this_00 = pTVar4.GetSummonTableInfo();
        this_01 = new();
        var iStack_348 = this_00.GetEnumerator();
        var auStack_140 = iStack_348;
        uVar5 = auStack_140.MoveNext();
        while (uVar5)
        {
            pTVar4 = TableManager.Instance;
            var iStack_348_1 = auStack_140.Current;
            var auStack_1e8 = iStack_348_1;
            var GStack_490 = auStack_1e8.Value;
            bVar2 = pTVar4.IsBlockedEventSummon(GStack_490.mId);
            if (!(bVar2))
            {
                iStack_348_1 = auStack_140.Current;
                auStack_1e8 = iStack_348_1;
                GStack_490 = auStack_1e8.Value;
                if ((8999) < (GStack_490.mId))
                {
                    iStack_348_1 = auStack_140.Current;
                    auStack_1e8 = iStack_348_1;
                    GStack_490 = auStack_1e8.Value;
                    if ((GStack_490.mId) < (0x232f))
                    {
                        uVar5 = auStack_140.MoveNext();
                        continue;
                    }
                }
                iStack_348_1 = auStack_140.Current;
                auStack_1e8 = iStack_348_1;
                GStack_490 = auStack_1e8.Value;
                if ((GStack_490.mHide) == (1))
                {
                    pUVar6 = UserInfo.Instance;
                    iStack_348_1 = auStack_140.Current;
                    auStack_1e8 = iStack_348_1;
                    GStack_490 = auStack_1e8.Value;
                    iVar3 = pUVar6.GetGoodsCount(GStack_490.mPriceType);
                    var auStack_530 = auStack_1e8.Value;
                    if ((iVar3) < (auStack_530.mPriceValue))
                    {
                        uVar5 = auStack_140.MoveNext();
                        continue;
                    }
                }
                else
                {
                    iStack_348_1 = auStack_140.Current;
                    auStack_1e8 = iStack_348_1;
                    GStack_490 = auStack_1e8.Value;
                    if ((GStack_490.mHide) == (2))
                    {
                        pUVar6 = UserInfo.Instance;
                        iStack_348_1 = auStack_140.Current;
                        auStack_1e8 = iStack_348_1;
                        GStack_490 = auStack_1e8.Value;
                        iVar3 = pUVar6.GetGoodsCount(GStack_490.mPriceType);
                        if ((iVar3) < (1))
                        {
                            uVar5 = auStack_140.MoveNext();
                            continue;
                        }
                    }
                }
                iStack_348_1 = auStack_140.Current;
                auStack_1e8 = iStack_348_1;
                GStack_490 = auStack_1e8.Value;
                GStack_5d0 = GStack_490;
                bVar2 = this.IsSatisfiedTime(GStack_5d0);
                if (bVar2)
                {
                    var aiStack_3e8 = auStack_1e8.Value;
                    GStack_490 = aiStack_3e8;
                    this_01.Add(GStack_490);
                }
            }
            uVar5 = auStack_140.MoveNext();
        }
        this_01.Sort((SummonInfoStr KPGCIHHGICF, SummonInfoStr FGFCINALKLI) =>
        {
            int iVar1;
            iVar1 = Inlined.FUN_024e6118(KPGCIHHGICF.mOrder, FGFCINALKLI.mOrder);
            return iVar1;
        });
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Group_Base/List_Anchor/Group_List/Scroll View/Grid/Bar_1");
        original = pTVar7.gameObject;
        original.AddComponent<UI_Summon_Slot>();
        pUVar8 = GameObject.Instantiate<GameObject>(original);
        this.ENPNBAMLBFF = pUVar8;
        pTVar7 = pUVar8.transform;
        pTVar9 = original.transform;
        pTVar9 = pTVar9.parent;
        pTVar9 = pTVar9.parent;
        pTVar7.parent = pTVar9;
        this.ENPNBAMLBFF.SetActive(false);
        iVar16 = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (iVar16))
            {
                break;
            }
            pUVar8 = original;
            if ((iVar16) != (0))
            {
                pUVar8 = GameObject.Instantiate<GameObject>(original);
            }
            var iStack_348_1 = this_01[iVar16];
            pSVar11 = UtilityClass.StrFormat("Bar{0:00}", iStack_348_1.mId);
            pUVar8.name = pSVar11;
            pTVar7 = pUVar8.transform;
            pTVar9 = original.transform;
            pTVar9 = pTVar9.parent;
            pTVar7.parent = pTVar9;
            pTVar7 = pUVar8.transform;
            pTVar9 = original.transform;
            value = pTVar9.localScale;
            pTVar7.localScale = value;
            pUVar15 = pUVar8.GetComponent<UI_Summon_Slot>();
            var GStack_490 = this_01[iVar16];
            GStack_670 = GStack_490;
            pUVar15.SetData(this, GStack_670);
            this_05 = this.AJKPJKDJLNF;
            var item_00 = pUVar8.GetComponent<UI_Summon_Slot>();
            this_05.Add(item_00);
            iVar16 = (iVar16) + (1);
        }
        pUVar14 = this.CMKDFIGDPEC;
        pUVar14.Reposition();
        iVar16 = 0;
        pUVar15 = null;
        do
        {
            iVar3 = this.AJKPJKDJLNF.Count;
            if ((iVar3) <= (iVar16))
            {
                bVar2 = pUVar15 != null;
                this_02 = this.FFIDDOIBLGK.gameObject;
                if (bVar2)
                {
                    this_02.SetActive(true);
                    this_04 = this.FFIDDOIBLGK;
                    var iStack_348_2 = pUVar15.mSummonInfo;
                    GStack_710 = iStack_348_2;
                    this_04.SetData(this, GStack_710);
                }
                else
                {
                    this_02.SetActive(false);
                }
                return;
            }
            pUVar10 = this.AJKPJKDJLNF[iVar16];
            var iStack_348_3 = pUVar10.mSummonInfo;
            iVar1 = iStack_348_3.mId;
            if ((iVar1) == (UI_Summon.EVENT_SUMMON_ID))
            {
                pUVar10 = this.AJKPJKDJLNF[iVar16];
                iStack_348_3 = pUVar10.mSummonInfo;
                var auStack_288 = iStack_348_3;
                pSVar11 = Inlined.FUN_024e61d4(auStack_288.mStartDate);
                pUVar10 = this.AJKPJKDJLNF[iVar16];
                var GStack_490 = pUVar10.mSummonInfo;
                auStack_288 = GStack_490;
                OOOLKEIFGEB = Inlined.FUN_024e61d4(auStack_288.mEndDate);
                bVar2 = UtilityClass.IsValidCurrTime(pSVar11, OOOLKEIFGEB);
                if (bVar2)
                {
                    pUVar15 = this.AJKPJKDJLNF[iVar16];
                }
            }
            else
            {
                pUVar10 = this.AJKPJKDJLNF[iVar16];
                iStack_348_3 = pUVar10.mSummonInfo;
                iVar1 = iStack_348_3.mId;
                if ((iVar1) == (UI_Summon.EVENT_SUMMON_ID_2))
                {
                    pUVar10 = this.AJKPJKDJLNF[iVar16];
                    iStack_348_3 = pUVar10.mSummonInfo;
                    var auStack_288 = iStack_348_3;
                    pSVar11 = Inlined.FUN_024e61d4(auStack_288.mStartDate);
                    pUVar10 = this.AJKPJKDJLNF[iVar16];
                    var GStack_490 = pUVar10.mSummonInfo;
                    auStack_288 = GStack_490;
                    OOOLKEIFGEB = Inlined.FUN_024e61d4(auStack_288.mEndDate);
                    bVar2 = UtilityClass.IsValidCurrTime(pSVar11, OOOLKEIFGEB);
                    if (bVar2)
                    {
                        pUVar15 = this.AJKPJKDJLNF[iVar16];
                    }
                }
            }
            iVar16 = (iVar16) + (1);
        } while (true);
    }

    public UI_Summon_Slot GetSeletedSummonSlot()
    {
        return this.LJHOJOEBDAM;
    }

    public bool IsShowCherinsIcon()
    {
        bool bVar1;
        bool bVar2;
        int iVar3;
        UPTutorialManager pUVar4;

        pUVar4 = UPTutorialManager.Instance;
        bVar1 = pUVar4.IsCleared(0x5dd);
        if (!(bVar1))
        {
            pUVar4 = UPTutorialManager.Instance;
            bVar1 = pUVar4.IsCleared(0x5de);
            if (!(bVar1))
            {
                pUVar4 = UPTutorialManager.Instance;
                bVar1 = pUVar4.IsCleared(0x5df);
                pUVar4 = UPTutorialManager.Instance;
                bVar2 = pUVar4.IsCleared(0xa5);
                if (bVar2)
                {
                    pUVar4 = UPTutorialManager.Instance;
                    bVar2 = pUVar4.IsRunning;
                    if (bVar2)
                    {
                        pUVar4 = UPTutorialManager.Instance;
                        iVar3 = pUVar4.CurrentID;
                        if ((iVar3) == (0x57a))
                        {
                            return true;
                        }
                    }
                    bVar1 = (bVar1) == (false);
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            }
        }
        bVar1 = true;
        pUVar4 = UPTutorialManager.Instance;
        bVar2 = pUVar4.IsCleared(0xa5);
        if (bVar2)
        {
            pUVar4 = UPTutorialManager.Instance;
            bVar2 = pUVar4.IsRunning;
            if (bVar2)
            {
                pUVar4 = UPTutorialManager.Instance;
                iVar3 = pUVar4.CurrentID;
                if ((iVar3) == (0x57a))
                {
                    return true;
                }
            }
            bVar1 = (bVar1) == (false);
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void RefreshSummonButton(bool MFBNKMFDANN)
    {
        int iVar1;
        bool bVar3;
        int iVar4;
        UserInfo pUVar5;
        TableManager this_00;
        string pSVar6;
        string ppSVar7;
        UILabel pUVar8;
        UI_Summon_Effect this_01;
        GameObject pGVar9;
        Color CVar14;
        SummonInfoStr GStack_250;
        SummonInfoStr GStack_1b0;

        pUVar5 = UserInfo.Instance;
        var aCStack_110 = this.PMKAFBJIKHL;
        GStack_1b0 = aCStack_110;
        bVar3 = pUVar5.CheckSummonOfferWallTime(GStack_1b0);
        if (bVar3)
        {
            pGVar9 = this.IHAOIDPABBM;
            UtilityClass.SetActiveSafe(pGVar9, false);
            if (!(MFBNKMFDANN))
            {
                goto LAB_01c097a4;
            }
            this_01 = this.NMMNACPFMMD;
            if ((this.CCBIOOCMKIA) != (false))
            {
                bVar3 = false;
            }
            else
            {
                bVar3 = true;
            }
        }
        else
        {
            pUVar5 = UserInfo.Instance;
            iVar4 = pUVar5.GetGoodsCount(this.PMKAFBJIKHL.mPriceType);
            if ((this.PMKAFBJIKHL.mPriceValue) <= (iVar4))
            {
                pUVar5 = UserInfo.Instance;
                iVar4 = pUVar5.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                if ((this.PMKAFBJIKHL.mGoldValue) <= (iVar4))
                {
                    pGVar9 = this.IHAOIDPABBM;
                    UtilityClass.SetActiveSafe(pGVar9, false);
                    if (!(MFBNKMFDANN))
                    {
                        goto LAB_01c097a4;
                    }
                    this_01 = this.NMMNACPFMMD;
                    if ((this.CCBIOOCMKIA) != (false))
                    {
                        bVar3 = false;
                    }
                    else
                    {
                        bVar3 = true;
                    }
                }
                else
                {
                    pGVar9 = this.IHAOIDPABBM;
                    UtilityClass.SetActiveSafe(pGVar9, true);
                    if (!(MFBNKMFDANN))
                    {
                        goto LAB_01c097a4;
                    }
                    this_01 = this.NMMNACPFMMD;
                    bVar3 = false;
                }
            }
            else
            {
                pGVar9 = this.IHAOIDPABBM;
                UtilityClass.SetActiveSafe(pGVar9, true);
                if (!(MFBNKMFDANN))
                {
                    goto LAB_01c097a4;
                }
                this_01 = this.NMMNACPFMMD;
                bVar3 = false;
            }
        }
        this_01.ShowCrystalIdleEffect(bVar3);
    LAB_01c097a4:
        pUVar5 = UserInfo.Instance;
        aCStack_110 = this.PMKAFBJIKHL;
        GStack_250 = aCStack_110;
        bVar3 = pUVar5.CheckSummonOfferWallTime(GStack_250);
        if (bVar3)
        {
            pGVar9 = this.EFCGBMPCEIJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, false);
            pGVar9 = this.AAFPOLIPCLM.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pUVar8 = this.AAFPOLIPCLM;
            this_00 = TableManager.Instance;
            ppSVar7 = "summon_0117";
        }
        else
        {
            iVar1 = this.PMKAFBJIKHL.mGoldValue;
            pGVar9 = this.EFCGBMPCEIJ.gameObject;
            if ((iVar1) != (0))
            {
                UtilityClass.SetActiveSafe(pGVar9, true);
                pGVar9 = this.AAFPOLIPCLM.gameObject;
                UtilityClass.SetActiveSafe(pGVar9, false);
                pUVar8 = this.GNEKNDNNDDH;
                pSVar6 = UtilityClass.StrFormat("x {0}", this.PMKAFBJIKHL.mGoldValue);
                pUVar8.text = pSVar6;
                pUVar5 = UserInfo.Instance;
                if ((pUVar5) != (null))
                {
                    iVar4 = pUVar5.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                    pUVar8 = this.GNEKNDNNDDH;
                    if ((iVar4) < (this.PMKAFBJIKHL.mGoldValue))
                    {
                        CVar14 = new(1.0f, 0.15f, 0.15f, 1.0f);
                    }
                    else
                    {
                        CVar14 = Color.white;
                    }
                    pUVar8.color = CVar14;
                    return;
                }
            }
            UtilityClass.SetActiveSafe(pGVar9, false);
            pGVar9 = this.AAFPOLIPCLM.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pUVar8 = this.AAFPOLIPCLM;
            this_00 = TableManager.Instance;
            ppSVar7 = "lobby_0002";
        }
        pSVar6 = this_00.GetDescription(ppSVar7);
        if ((pUVar8) != (null))
        {
            pUVar8.text = pSVar6;
            return;
        }
    }

    public void UpdateSummonPoint()
    {
        int iVar1;
        int GJFGDJHLAGM;
        int GJFGDJHLAGM_00;
        TableManager this_00;
        UserInfo pPVar2;
        string pSVar3;
        bool value;
        UIProgressBar this_01;
        UILabel pUVar6;
        GameObject pGVar7;
        int iVar8;
        float fVar9;
        GameTableDataStr GVar10;

        this_00 = TableManager.Instance;
        GVar10 = this_00.GetGameInfo(0xc3564, 0);
        pPVar2 = UserInfo.Instance;
        iVar8 = pPVar2.mSummonPoint;
        pGVar7 = this.FPIHAFHGGAB;
        fVar9 = GVar10.mValue01;
        if ((fVar9) <= (iVar8))
        {
            pGVar7.SetActive(true);
            this.FAEEHLGHCHL.value = 1.0f;
            pUVar6 = this.PPDEOIMLEMD;
            pPVar2 = UserInfo.Instance;
            GJFGDJHLAGM_00 = pPVar2.mSummonPoint;
            pSVar3 = UtilityClass.ChangeNumber(GJFGDJHLAGM_00);
            pSVar3 = UtilityClass.StrFormat("{0}/{1}", pSVar3, (int)fVar9);
            pUVar6.text = pSVar3;
            pGVar7 = this.JAPNOIAKFPK;
            value = true;
        }
        else
        {
            pGVar7.SetActive(false);
            this_01 = this.FAEEHLGHCHL;
            pPVar2 = UserInfo.Instance;
            iVar1 = pPVar2.mSummonPoint;
            this_01.value = (iVar1) / (fVar9);
            pUVar6 = this.PPDEOIMLEMD;
            pPVar2 = UserInfo.Instance;
            GJFGDJHLAGM = pPVar2.mSummonPoint;
            pSVar3 = UtilityClass.ChangeNumber(GJFGDJHLAGM);
            pSVar3 = UtilityClass.StrFormat("[FF2626]{0}/{1}[-]", pSVar3, (int)fVar9);
            pUVar6.text = pSVar3;
            pGVar7 = this.JAPNOIAKFPK;
            value = false;
        }
        pGVar7.SetActive(value);
        this.StartCoroutine("GaugePosition");
        return;
    }

    public void ClickOKResult_Tuto()
    {
        bool bVar1;
        int iVar2;
        UITweener this_01;
        TableManager this_02;
        Dictionary<int, SummonInfoStr> this_03;
        UI_Summon_Slot this_05;
        string message;
        SummonInfoStr KDKDABOMHEC;
        int index;
        GameObject pGVar4;
        List<UI_Summon_Slot> this_06;
        UI_Summon_Slot this_07;
        SummonInfoStr GStack_190;
        SummonInfoStr GStack_f0;

        this._BBCOFHDGEGI_k__BackingField = false;
        this.NMMNACPFMMD.ResetSummonEffectInfo();
        index = 0;
        while (true)
        {
            iVar2 = this.JBADLGFEKCK.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_01 = this.JBADLGFEKCK[index];
            this_01.PlayReverse();
            index = (index) + (1);
        }
        this.HEFEKHLDEBK.ShowTweenPosition(true, 0.5f);
        pGVar4 = this.MONIHIHGKFG;
        UtilityClass.SetActiveSafe(pGVar4, false);
        this_02 = TableManager.Instance;
        this_03 = this_02.GetSummonTableInfo();
        GStack_f0 = this_03[1000];
        this_06 = this.AJKPJKDJLNF;
        // 0, GStack_f0
        this_05 = this_06.Find((LGMPNDOONNL) => LGMPNDOONNL.mSummonInfo.mId == GStack_f0.mId);
        bVar1 = this_05 != null;
        if (bVar1)
        {
            this.ClickSummonSlot(this_05);
            this_07 = this.LJHOJOEBDAM;
            GStack_f0 = this_05.mSummonInfo;
            GStack_190 = GStack_f0;
            KDKDABOMHEC = GStack_190;
            this_07.SetData(this, KDKDABOMHEC);
        }
        else
        {
            GStack_f0 = this_05.mSummonInfo;
            var auStack_230 = GStack_f0;
            message = string.Concat("error ", auStack_230.mId);
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        this.NMMNACPFMMD.PlayAnimationCamera(UI_Summon_Effect.ECAMERA_STATE.READY);
        this.NMMNACPFMMD.ResetSummonEffectInfo();
        this.CCBIOOCMKIA = false;
        this.RefreshSummonButton(true);
        this.BPAMIBLGAGK.CrystalSetting();
        pGVar4 = this.KBEOONPONBA;
        UtilityClass.SetActiveSafe(pGVar4, false);
        return;
    }

    public void ClickOKResult_Ten()
    {
        string ppSVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        UITweener this_00;
        GameObject obj;
        TableManager this_01;
        string LNENGBAHBKI;
        UserInfo pUVar5;
        UI_Summon_Slot pDVar6;
        UIManager pUVar7;
        Transform pTVar8;
        Transform pTVar9;
        SummonInfoStr KDKDABOMHEC;
        GameObject pGVar11;
        UI_Summon_Slot pUVar12;
        UI_CrystalRotation this_02;
        UI_ChatBar this_03;
        UIGrid pUVar13;
        UILabel this_04;
        UIScrollView pUVar14;
        Vector3 VVar18;
        Vector2 VVar19;
        SummonInfoStr GStack_270;
        SummonInfoStr GStack_1d0;

        this.StopShowSkip();
        iVar4 = 0;
        while (true)
        {
            iVar3 = this.JBADLGFEKCK.Count;
            if ((iVar3) <= (iVar4))
            {
                break;
            }
            this_00 = this.JBADLGFEKCK[iVar4];
            this_00.PlayReverse();
            iVar4 = (iVar4) + (1);
        }
        this.HEFEKHLDEBK.ShowTweenPosition(true, 0.5f);
        pGVar11 = this.MONIHIHGKFG;
        UtilityClass.SetActiveSafe(pGVar11, false);
        pUVar12 = this.LJHOJOEBDAM;
        var auStack_130 = this.PMKAFBJIKHL;
        GStack_1d0 = auStack_130;
        KDKDABOMHEC = GStack_1d0;
        pUVar12.SetData(this, KDKDABOMHEC);
        iVar4 = this.AJKPJKDJLNF.Count;
        while(true)
        {
        _start:
            do
            {
                iVar4 = (iVar4) + (-(1));
                if ((iVar4) < (0))
                {
                    this.NMMNACPFMMD.PlayAnimationCamera(UI_Summon_Effect.ECAMERA_STATE.READY);
                    this.NMMNACPFMMD.ResetSummonEffectInfo();
                    this.CCBIOOCMKIA = false;
                    this.RefreshSummonButton(true);
                    this_02 = this.BPAMIBLGAGK;
                    this_02.CrystalSetting();
                    pGVar11 = this.KBEOONPONBA;
                    bVar2 = this.IsShowCherinsIcon();
                    UtilityClass.SetActiveSafe(pGVar11, bVar2);
                    return;
                }
                pUVar12 = this.AJKPJKDJLNF[iVar4];
                pUVar12.RefreshData();
                pUVar12 = this.AJKPJKDJLNF[iVar4];
                auStack_130 = pUVar12.mSummonInfo;
                if ((auStack_130.mHide) != (1))
                {
                    pUVar12 = this.AJKPJKDJLNF[iVar4];
                    auStack_130 = pUVar12.mSummonInfo;
                    if ((auStack_130.mHide) == (2))
                    {
                        pUVar5 = UserInfo.Instance;
                        pUVar12 = this.AJKPJKDJLNF[iVar4];
                        auStack_130 = pUVar12.mSummonInfo;
                        iVar3 = pUVar5.GetGoodsCount(auStack_130.mPriceType);
                        if ((iVar3) < (1))
                        {
                            pUVar12 = this.LJHOJOEBDAM;
                            pDVar6 = this.AJKPJKDJLNF[iVar4];
                            bVar2 = pUVar12 == pDVar6;
                            if (bVar2)
                            {
                                pUVar7 = UIManager.Instance;
                                VVar19 = pUVar7.GetFullScreenSize();
                                pTVar8 = this.EMLMJMLADAE.transform;
                                pTVar9 = this.CMKDFIGDPEC.GetChild(0);
                                pTVar9 = pTVar9.transform;
                                VVar18 = pTVar9.position;
                                pTVar8.position = VVar18;
                                pUVar14 = this.GDNBJHLMNDJ;
                                pTVar8 = this.EMLMJMLADAE.transform;
                                VVar18 = pTVar8.localPosition;
                                var auStack_130_2 = new Vector3(-(((VVar19.x) * (0.5f)) + ((-(110.0f)) + (VVar18.x))), 0, 0);
                                pUVar14.MoveRelative(auStack_130_2);
                                bVar2 = this.OFJIGIGJKGP.activeSelf;
                                if (bVar2)
                                {
                                    pGVar11 = this.OFJIGIGJKGP;
                                    pUVar12 = this.AJKPJKDJLNF[iVar4];
                                    auStack_130 = pUVar12.mSummonInfo;
                                    if ((auStack_130.mId) < (3000))
                                    {
                                        bVar2 = true;
                                    }
                                    else
                                    {
                                        pUVar12 = this.AJKPJKDJLNF[iVar4];
                                        auStack_130 = pUVar12.mSummonInfo;
                                        bVar2 = (0xbbc) < (auStack_130.mId);
                                    }
                                    UtilityClass.SetActiveSafe(pGVar11, bVar2);
                                }
                                this_03 = this.ILMJFPBPIMB;
                                pTVar8 = this.transform;
                                bVar2 = this.OFJIGIGJKGP.activeSelf;
                                ppSVar1 = "Group_Base/Group_Left/Btn_Summonlist";
                                if (!(bVar2))
                                {
                                    ppSVar1 = "Group_Base/Group_Left/Btn_Per";
                                }
                                pTVar8 = pTVar8.Find(ppSVar1);
                                this_03.SetLeftAnchor(pTVar8, UI_ChatBar.eCHAT_TYPE.TYPE_A, 1);
                            }
                            pDVar6 = this.AJKPJKDJLNF[iVar4];
                            obj = pDVar6.gameObject;
                            DestroyImmediate(obj);
                            this.AJKPJKDJLNF.RemoveAt(iVar4);
                            pUVar13 = this.CMKDFIGDPEC;
                            pUVar13.Reposition();
                            pGVar11 = this.EMLMJMLADAE;
                            UtilityClass.SetActiveSafe(pGVar11, false);
                            pGVar11 = this.NIOCHJFEPMK.gameObject;
                            UtilityClass.SetActiveSafe(pGVar11, false);
                            this_04 = this.CJLGLHEFNMM;
                            this_01 = TableManager.Instance;
                            LNENGBAHBKI = this_01.GetDescription("summon_0115");
                            this_04.text = LNENGBAHBKI;
                        }
                    }
                    goto _start;
                }
                pUVar5 = UserInfo.Instance;
                pUVar12 = this.AJKPJKDJLNF[iVar4];
                auStack_130 = pUVar12.mSummonInfo;
                iVar3 = pUVar5.GetGoodsCount(auStack_130.mPriceType);
                pUVar12 = this.AJKPJKDJLNF[iVar4];
                GStack_270 = pUVar12.mSummonInfo;
            } while ((GStack_270.mPriceValue) <= (iVar3));
            pUVar12 = this.LJHOJOEBDAM;
            pDVar6 = this.AJKPJKDJLNF[iVar4];
            bVar2 = pUVar12 == pDVar6;
            if (bVar2)
            {
                pUVar7 = UIManager.Instance;
                VVar19 = pUVar7.GetFullScreenSize();
                pTVar8 = this.EMLMJMLADAE.transform;
                pTVar9 = this.CMKDFIGDPEC.GetChild(0);
                pTVar9 = pTVar9.transform;
                VVar18 = pTVar9.position;
                pTVar8.position = VVar18;
                pUVar14 = this.GDNBJHLMNDJ;
                pTVar8 = this.EMLMJMLADAE.transform;
                VVar18 = pTVar8.localPosition;
                var auStack_130_1 = new Vector3(-(((VVar19.x) * (0.5f)) + ((-(110.0f)) + (VVar18.x))), 0, 0);
                pUVar14.MoveRelative(auStack_130_1);
                bVar2 = this.OFJIGIGJKGP.activeSelf;
                if (bVar2)
                {
                    pGVar11 = this.OFJIGIGJKGP;
                    pUVar12 = this.AJKPJKDJLNF[iVar4];
                    auStack_130 = pUVar12.mSummonInfo;
                    if ((auStack_130.mId) < (3000))
                    {
                        bVar2 = true;
                    }
                    else
                    {
                        pUVar12 = this.AJKPJKDJLNF[iVar4];
                        auStack_130 = pUVar12.mSummonInfo;
                        bVar2 = (0xbbc) < (auStack_130.mId);
                    }
                    UtilityClass.SetActiveSafe(pGVar11, bVar2);
                    this_03 = this.ILMJFPBPIMB;
                    pTVar8 = this.transform;
                    bVar2 = this.OFJIGIGJKGP.activeSelf;
                    ppSVar1 = "Group_Base/Group_Left/Btn_Summonlist";
                    if (!(bVar2))
                    {
                        ppSVar1 = "Group_Base/Group_Left/Btn_Per";
                    }
                    pTVar8 = pTVar8.Find(ppSVar1);
                    this_03.SetLeftAnchor(pTVar8, UI_ChatBar.eCHAT_TYPE.TYPE_A, 1);
                    pDVar6 = this.AJKPJKDJLNF[iVar4];
                    obj = pDVar6.gameObject;
                    DestroyImmediate(obj);
                    this.AJKPJKDJLNF.RemoveAt(iVar4);
                    pUVar13 = this.CMKDFIGDPEC;
                    pUVar13.Reposition();
                    pGVar11 = this.EMLMJMLADAE;
                    UtilityClass.SetActiveSafe(pGVar11, false);
                    pGVar11 = this.NIOCHJFEPMK.gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, false);
                    this_04 = this.CJLGLHEFNMM;
                    this_01 = TableManager.Instance;
                    LNENGBAHBKI = this_01.GetDescription("summon_0115");
                    this_04.text = LNENGBAHBKI;
                    continue;
                }
                this_03 = this.ILMJFPBPIMB;
                pTVar8 = this.transform;
                bVar2 = this.OFJIGIGJKGP.activeSelf;
                ppSVar1 = "Group_Base/Group_Left/Btn_Summonlist";
                if (!(bVar2))
                {
                    ppSVar1 = "Group_Base/Group_Left/Btn_Per";
                }
                pTVar8 = pTVar8.Find(ppSVar1);
                this_03.SetLeftAnchor(pTVar8, UI_ChatBar.eCHAT_TYPE.TYPE_A, 1);
                pDVar6 = this.AJKPJKDJLNF[iVar4];
                obj = pDVar6.gameObject;
                DestroyImmediate(obj);
                this.AJKPJKDJLNF.RemoveAt(iVar4);
                pUVar13 = this.CMKDFIGDPEC;
                pUVar13.Reposition();
                pGVar11 = this.EMLMJMLADAE;
                UtilityClass.SetActiveSafe(pGVar11, false);
                pGVar11 = this.NIOCHJFEPMK.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, false);
                this_04 = this.CJLGLHEFNMM;
                this_01 = TableManager.Instance;
                LNENGBAHBKI = this_01.GetDescription("summon_0115");
                this_04.text = LNENGBAHBKI;
                continue;
            }
            pDVar6 = this.AJKPJKDJLNF[iVar4];
            obj = pDVar6.gameObject;
            DestroyImmediate(obj);
            this.AJKPJKDJLNF.RemoveAt(iVar4);
            pUVar13 = this.CMKDFIGDPEC;
            pUVar13.Reposition();
            pGVar11 = this.EMLMJMLADAE;
            UtilityClass.SetActiveSafe(pGVar11, false);
            pGVar11 = this.NIOCHJFEPMK.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, false);
            this_04 = this.CJLGLHEFNMM;
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("summon_0115");
            this_04.text = LNENGBAHBKI;
            continue;
        }
    }

    public void ClickOKResult_Once()
    {
        int iVar1;
        TableManager this_00;
        IEnumerator pIVar2;
        int iVar4;
        GameObject pGVar5;
        CharacterTableStr GStack_1d8;
        CharacterObj GStack_120;

        iVar4 = this.PMKAFBJIKHL.mButtonRepeatValue;
        if ((iVar4) == (1))
        {
            if ((this.NMMNACPFMMD) != (null))
            {
                this.NMMNACPFMMD.ResetSummonEffectInfo();
                this.ClickOKResult_Ten();
                return;
            }
        }
        if ((iVar4) <= (this.NNIIDFPBGHL))
        {
            iVar4 = (this.NNIIDFPBGHL) + (1);
            this.NNIIDFPBGHL = iVar4;
            if ((this.BFKKEOBPMAG) != (null))
            {
                this.BFKKEOBPMAG.EndSummonResult(iVar4, false);
                return;
            }
        }
        if ((this.LHCLGJFJADH) == (false))
        {
            this.NMMNACPFMMD.ResetSummonEffectInfo();
            pGVar5 = this.MONIHIHGKFG;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pIVar2 = this.CoroutineShowSkip(this.HOLEBPPPJCK);
            this.StartCoroutine(pIVar2);
            if ((this.NMMNACPFMMD) != (null))
            {
                this.NMMNACPFMMD.PlayAnimationCamera(UI_Summon_Effect.ECAMERA_STATE.RESTART);
                return;
            }
        }
        iVar4 = 0;
        do
        {
            iVar1 = this.JPHHCOEDFDC.Count;
            if ((iVar1) <= (iVar4))
            {
                if ((this.BFKKEOBPMAG) != (null))
                {
                    this.BFKKEOBPMAG.EndSummonResult(this.NNIIDFPBGHL, true);
                    return;
                }
            }
            if ((this.NNIIDFPBGHL) <= (iVar4))
            {
                this_00 = TableManager.Instance;
                GStack_120 = this.JPHHCOEDFDC[iVar4];
                GStack_1d8 = this_00.GetCharacterTable(GStack_120.mID);
                if ((3) < (GStack_1d8.mGrade))
                {
                    if ((-(1)) < (iVar4))
                    {
                        this.NNIIDFPBGHL = iVar4;
                        this.NMMNACPFMMD.ResetSummonEffectInfo();
                        pGVar5 = this.MONIHIHGKFG;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        pIVar2 = this.CoroutineShowSkip(this.HOLEBPPPJCK);
                        this.StartCoroutine(pIVar2);
                        if ((this.NMMNACPFMMD) != (null))
                        {
                            this.NMMNACPFMMD.PlayAnimationCamera(UI_Summon_Effect.ECAMERA_STATE.RESTART);
                            return;
                        }
                    }
                    if ((this.BFKKEOBPMAG) != (null))
                    {
                        this.BFKKEOBPMAG.EndSummonResult(this.NNIIDFPBGHL, true);
                        return;
                    }
                }
            }
            iVar4 = (iVar4) + (1);
        } while (true);
    }

    public void ElyonUsePopup()
    {
        int iVar1;
        bool bVar3;
        TableManager pTVar4;
        string pSVar5;
        string pSVar6;
        UserInfo pUVar7;
        CommonMessageBox this_00;
        string ppSVar8;
        string AHFAENKFOJE;
        SummonInfoStr GStack_1a8;

        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("summon_0006");
        iVar1 = this.PMKAFBJIKHL.mId;
        if ((iVar1) == (UI_Summon.EVENT_SUMMON_ID))
        {
            pTVar4 = TableManager.Instance;
            ppSVar8 = "summon_0151";
        }
        else
        {
            pTVar4 = TableManager.Instance;
            ppSVar8 = "summon_0104";
        }
        pSVar6 = pTVar4.GetDescription(ppSVar8);
        pSVar5 = UtilityClass.StrFormat(pSVar5, pSVar6);
        pSVar6 = this.PMKAFBJIKHL.mHavePriceTypeTextStr;
        pUVar7 = UserInfo.Instance;
        pSVar6 = UtilityClass.StrFormat("{0}: {1}/{2}", pSVar6, pUVar7.GetGoodsCount(this.PMKAFBJIKHL.mPriceType), this.PMKAFBJIKHL.mPriceValue);
        pUVar7 = UserInfo.Instance;
        var auStack_108 = this.PMKAFBJIKHL;
        GStack_1a8 = auStack_108;
        bVar3 = pUVar7.CheckSummonOfferWallTime(GStack_1a8);
        if (bVar3)
        {
            pTVar4 = TableManager.Instance;
            pSVar6 = pTVar4.GetDescription("summon_0114");
        }
        this_00 = CommonMessageBox.Instance;
        AHFAENKFOJE = String.Empty;
        this_00.ShowYesNo(pSVar5, pSVar6, AHFAENKFOJE, (IBBPOMENDNK) =>
        {
            SummonInfoStr GStack_c0;

            if ((IBBPOMENDNK) == (UI_MessageBox.Action.Yes))
            {
                GStack_c0 = this.PMKAFBJIKHL;
                this.StartSummon(GStack_c0);
            }
            return;
        });
        return;
    }

    public void EndSummon()
    {
        GameObject BGPFPBHEKJL;

        this.NNIIDFPBGHL = (this.NNIIDFPBGHL) + (1);
        BGPFPBHEKJL = this.KBEOONPONBA;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UtilityClass.SetActiveSafe(this.KBEGGFPEGCF, false);
        UtilityClass.SetActiveSafe(this.MONIHIHGKFG, true);
        this.BFKKEOBPMAG.EndSummonResult(this.NNIIDFPBGHL, false);
        return;
    }

    public void EndSummonTuto()
    {
        int DCLKGHADMFN;
        GameObject BGPFPBHEKJL;
        UI_Summon_Result this_01;

        this.NNIIDFPBGHL = (this.NNIIDFPBGHL) + (1);
        BGPFPBHEKJL = this.KBEOONPONBA;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UtilityClass.SetActiveSafe(this.KBEGGFPEGCF, false);
        UtilityClass.SetActiveSafe(this.MONIHIHGKFG, true);
        this_01 = this.BFKKEOBPMAG;
        DCLKGHADMFN = this.NNIIDFPBGHL;
        this_01.EndSummonTuto_Result(DCLKGHADMFN, () => CCBIOOCMKIA = false);
        return;
    }

    public bool IsSatisfiedTime(SummonInfoStr HHHAAPFAKPI)
    {
        int FKBGDKBAFOL;
        bool bVar1;
        DateTime t1;
        DateTime DVar2;
        DateTime t2;

        FKBGDKBAFOL = HHHAAPFAKPI.mEndDate;
        if ((HHHAAPFAKPI.mStartDate) == (0))
        {
            if ((FKBGDKBAFOL) != (0))
            {
                DVar2 = this.GetDateTime(FKBGDKBAFOL);
                t1 = ServerTimeInfo.GetServerCurrentTime(true);
                bVar1 = t1 < DVar2;
                return bVar1;
            }
            bVar1 = true;
        }
        else
        {
            t1 = this.GetDateTime(HHHAAPFAKPI.mStartDate);
            if ((FKBGDKBAFOL) == (0))
            {
                DVar2 = ServerTimeInfo.GetServerCurrentTime(true);
                bVar1 = t1 < DVar2;
                return bVar1;
            }
            DVar2 = this.GetDateTime(HHHAAPFAKPI.mEndDate);
            t2 = ServerTimeInfo.GetServerCurrentTime(true);
            bVar1 = t1 < t2;
            if (bVar1)
            {
                bVar1 = t2 < DVar2;
                if (bVar1)
                {
                    return true;
                }
            }
            bVar1 = false;
        }
        return bVar1;
    }

    public bool NotEnoughGoodsCheck()
    {
        bool bVar1;
        int iVar2;
        UserInfo pUVar3;
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        EGAME_GOODS_TYPE JJCBDGAEEIK;
        string AACDGMKJPIM;

        pUVar3 = UserInfo.Instance;
        var GStack_1b8 = this.PMKAFBJIKHL;
        var GStack_f0 = GStack_1b8;
        bVar1 = pUVar3.CheckSummonOfferWallTime(GStack_f0);
        if (bVar1)
        {
            pUVar3 = UserInfo.Instance;
            var GStack_1b8_1 = pUVar3.UserInfoObj;
            pUVar3 = UserInfo.Instance;
            iVar2 = pUVar3.GetCharCount();
            if ((this.PMKAFBJIKHL.mButtonRepeatValue) <= ((GStack_1b8_1.mCharSlotNum) - (iVar2)))
            {
                return false;
            }
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("common_msg0013");
            AACDGMKJPIM = String.Empty;
            this_00.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
            {
                UPSceneManager this_00;

                if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = UPSceneManager.Instance;
                this_00.BeginFade(() =>
                {
                    UPSceneManager this_00;
                    ToMove.Excute(Goto.Type.Char, false, 0, 0);
                    this_00 = UPSceneManager.Instance;
                    this_00.LoadSceneLobbyOther("Lobby", null);
                    return;
                }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                return;
            });
        }
        else
        {
            pUVar3 = UserInfo.Instance;
            iVar2 = pUVar3.GetGoodsCount(this.PMKAFBJIKHL.mPriceType);
            if ((iVar2) < (this.PMKAFBJIKHL.mPriceValue))
            {
                JJCBDGAEEIK = this.PMKAFBJIKHL.mPriceType;
            }
            else
            {
                pUVar3 = UserInfo.Instance;
                iVar2 = pUVar3.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
                if ((this.PMKAFBJIKHL.mGoldValue) <= (iVar2))
                {
                    pUVar3 = UserInfo.Instance;
                    var GStack_1b8_1 = pUVar3.UserInfoObj;
                    pUVar3 = UserInfo.Instance;
                    iVar2 = pUVar3.GetCharCount();
                    if ((this.PMKAFBJIKHL.mButtonRepeatValue) <= ((GStack_1b8_1.mCharSlotNum) - (iVar2)))
                    {
                        return false;
                    }
                    this_00 = CommonMessageBox.Instance;
                    this_01 = TableManager.Instance;
                    NIALLLEJJJA = this_01.GetDescription("common_msg0013");
                    AACDGMKJPIM = String.Empty;
                    this_00.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
                    {
                        UPSceneManager this_00;

                        if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = UPSceneManager.Instance;
                        this_00.BeginFade(() =>
                        {
                            UPSceneManager this_00;
                            ToMove.Excute(Goto.Type.Char, false, 0, 0);
                            this_00 = UPSceneManager.Instance;
                            this_00.LoadSceneLobbyOther("Lobby", null);
                            return;
                        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                        return;
                    });
                    return true;
                }
                JJCBDGAEEIK = GameDefine.EGAME_GOODS_TYPE.GOLD;
            }
            UIUtilityClass.ShowNotEnoughGoodsPopup(JJCBDGAEEIK, null, null);
        }
        return true;
    }

    public void OnReceiveGetSummonPointReward(Dictionary<string, object> GDCDAPAAKAG)
    {
        SummonInfoStr pOVar1;
        bool bVar3;
        int iVar4;
        Dictionary<string, object> GDCDAPAAKAG_00;
        object value;
        UserInfo pPVar5;
        UIManager this_01;
        UI_Popup_Reward this_02;
        TableManager pTVar6;
        string pSVar7;
        string GAFAKDPMIEG;
        Dictionary<int, SummonInfoStr> this_03;
        UI_Summon_Slot pUVar9;
        Transform pTVar10;
        Transform this_05;
        GameObject pUVar12;
        List<UI_Summon_Slot> pLVar13;
        UIGrid pUVar14;
        UIGrid ppUVar15;
        RewardItemObj LDINNJBBFJJ;
        Vector3 value_00;
        SummonInfoStr GStack_208;
        SummonInfoStr GStack_168;
        GoodsStr GStack_c8;

        GDCDAPAAKAG_00 = GDCDAPAAKAG["reward_obj"] as Dictionary<string, object>;
        LDINNJBBFJJ = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG_00, false);
        bVar3 = GDCDAPAAKAG.ContainsKey("summon_point");
        if (bVar3)
        {
            pPVar5 = UserInfo.Instance;
            value = GDCDAPAAKAG["summon_point"];
            iVar4 = Convert.ToInt32(value);
            pPVar5.mSummonPoint = iVar4;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
        pTVar6 = TableManager.Instance;
        GStack_c8 = pTVar6.GetGoodsTable(LDINNJBBFJJ.mItemType);
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("letter_present_accept_01");
        pSVar7 = UtilityClass.StrFormat(pSVar7, GStack_c8.mNameDesStr);
        pTVar6 = TableManager.Instance;
        GAFAKDPMIEG = pTVar6.GetDescription("letter_sys_007");
        this_02.Init(GAFAKDPMIEG, pSVar7, LDINNJBBFJJ, null, 0, string.Empty);
        this_02.Show(true, null);
        pTVar6 = TableManager.Instance;
        this_03 = pTVar6.GetSummonTableInfo();
        GStack_168 = this_03[0x3ef];
        pOVar1 = GStack_168;
        pLVar13 = this.AJKPJKDJLNF;
        pUVar9 = pLVar13.Find((LGMPNDOONNL) => LGMPNDOONNL.mSummonInfo.mId == pOVar1.mId);
        bVar3 = pUVar9 == null;
        if (bVar3)
        {
            this.ENPNBAMLBFF.SetActive(true);
            pUVar12 = this.ENPNBAMLBFF;
            pUVar12 = Instantiate<GameObject>(pUVar12);
            this.ENPNBAMLBFF.SetActive(false);
            pSVar7 = UtilityClass.StrFormat("Bar{0:00}", 0);
            pUVar12.name = pSVar7;
            ppUVar15 = this.CMKDFIGDPEC;
            pUVar14 = ppUVar15;
            pTVar10 = pUVar12.transform;
            pUVar14.AddChild(pTVar10);
            pTVar10 = pUVar12.transform;
            this_05 = ppUVar15.GetChild(0);
            value_00 = this_05.localScale;
            pTVar10.localScale = value_00;
            pTVar10 = pUVar12.transform;
            pTVar10.SetAsFirstSibling();
            pUVar9 = pUVar12.GetComponent<UI_Summon_Slot>();
            GStack_168 = pOVar1;
            GStack_208 = GStack_168;
            pUVar9.SetData(this, GStack_208);
            pLVar13 = this.AJKPJKDJLNF;
            var method_00 = pUVar12.GetComponent<UI_Summon_Slot>();
            pLVar13.Insert(0, method_00);
            pUVar14 = ppUVar15;
            pUVar14.Reposition();
            pUVar9 = pUVar12.GetComponent<UI_Summon_Slot>();
        }
        this.ClickSummonSlot(pUVar9);
        this.UpdateSummonPoint();
        return;
    }

    public void Resummon()
    {
        this.CCBIOOCMKIA = true;
        if ((this.PMKAFBJIKHL.mPriceType) == EGAME_GOODS_TYPE.ELYON)
        {
            this.ElyonUsePopup();
            return;
        }
        this.NMMNACPFMMD.ResetSummonEffectInfo();
        this.ResummonSetting();
        this.ClickSummon();
        return;
    }

    public void StartSummon(SummonInfoStr KDKDABOMHEC)
    {
        int JCCKOJJLIHL;
        NetworkManager this_00;
        HttpData_GetCharSummon this_01;

        this.LHCLGJFJADH = false;
        this.PMKAFBJIKHL = KDKDABOMHEC;
        this.NNIIDFPBGHL = 0;
        this_00 = NetworkManager.Instance;
        JCCKOJJLIHL = KDKDABOMHEC.mId;
        this_01 = new(JCCKOJJLIHL, 0);
        this_00.SendPacket<HttpData_GetCharSummon>(this_01, this.OnReceiveGetCharSummon, true);
        return;
    }

    public CharacterObj GetCurCharacterObj()
    {
        return this.JPHHCOEDFDC[this.NNIIDFPBGHL];
    }

    public void ResummonSetting()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.MONIHIHGKFG;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this.NMMNACPFMMD.ResetSummonEffectInfo();
        return;
    }

    public void StopShowSkip()
    {
        GameObject BGPFPBHEKJL;

        this.StopCoroutine("CoroutineShowSkip");
        BGPFPBHEKJL = this.KBEGGFPEGCF;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public IEnumerator CoroutineShowSkip(WaitForSeconds wait)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject BGPFPBHEKJL;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                BGPFPBHEKJL = this.KBEGGFPEGCF;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = wait;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public DateTime GetDateTime(int FKBGDKBAFOL)
    {
        int iVar1;
        int iVar2;
        DateTime uStack_18;

        iVar1 = Mathf.FloorToInt((FKBGDKBAFOL) + (Mathf.FloorToInt(FKBGDKBAFOL * 0.0001f) * -10000));
        iVar2 = Mathf.FloorToInt((iVar1) * (0.01f));
        uStack_18 = new();
        Inlined.FUN_013a39e8(ref uStack_18, Mathf.FloorToInt((FKBGDKBAFOL) * (0.0001f)), iVar2, (iVar1) + ((iVar2) * (-(100))));
        return uStack_18;
    }

    public void OnReceiveGetCharSummon(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        bool bVar3;
        int iVar4;
        object pUVar5;
        UserInfo pUVar6;
        long GJFGDJHLAGM;
        UserInfo pPVar7;
        List<object> this_00;
        Dictionary<string, object> GDCDAPAAKAG_00;
        UITweener this_01;
        GameObject pGVar8;
        IEnumerator routine;
        UPTutorialManager pUVar9;
        string ppSVar11;
        UI_Summon_Result pUVar12;
        int iVar13;
        List<CharacterObj> this_02;
        List<TweenPosition> this_03;
        RewardItemObj GVar14;
        RewardItemObj.Item GStack_5b0;
        CharacterObj GStack_478;
        RewardItemObj.Item GStack_2f8;
        SummonInfoStr GStack_1c0;
        CharacterObj GStack_120;

        if ((GDCDAPAAKAG) == (null))
        {
            ppSVar11 = "Summon receiveData Data error";
        }
        else
        {
            if ((this.CCBIOOCMKIA) != (false))
            {
                this.BFKKEOBPMAG.ResummonSetting();
                this.NMMNACPFMMD.ResetSummonEffectInfo();
                this.ResummonSetting();
            }
            this.BPAMIBLGAGK.CrystalStop();
            bVar2 = GDCDAPAAKAG.ContainsKey("free_summon_check");
            if (bVar2)
            {
                pUVar5 = GDCDAPAAKAG["free_summon_check"];
                iVar4 = Convert.ToInt32(pUVar5);
                bVar2 = Convert.ToBoolean(iVar4);
                if (bVar2)
                {
                    bVar3 = GDCDAPAAKAG.ContainsKey("free_summon_time");
                    if (!(bVar3))
                    {
                        ppSVar11 = "Summon free_summon_time error";
                        LogClass.DebugLogWarning(ppSVar11, null);
                        return;
                    }
                    pUVar6 = UserInfo.Instance;
                    iVar4 = this.PMKAFBJIKHL.mId;
                    pUVar5 = GDCDAPAAKAG["free_summon_time"];
                    GJFGDJHLAGM = Convert.ToInt64(pUVar5);
                    pUVar6.AddSummonOfferWallTime(iVar4, GJFGDJHLAGM);
                    var pPVar7_1 = PushManager.Instance;
                    var GStack_2f8_1 = this.PMKAFBJIKHL;
                    GStack_1c0 = GStack_2f8_1;
                    pPVar7_1.UpdateSummonLocalPush(GStack_1c0);
                }
                bVar3 = GDCDAPAAKAG.ContainsKey("reward_list");
                if (!(bVar3))
                {
                    ppSVar11 = "Summon reward_list error";
                    LogClass.DebugLogWarning(ppSVar11, null);
                    return;
                }
                this_00 = GDCDAPAAKAG["reward_list"] as List<object>;
                if ((this_00) != (null))
                {
                    iVar4 = this_00.Count;
                    if ((iVar4) < (1))
                    {
                        ppSVar11 = "Summon jsonAllRewards Size error";
                    }
                    else
                    {
                        this.INIJGPALDPI.Clear();
                        this.JPHHCOEDFDC.Clear();
                        iVar4 = this_00.Count;
                        if ((0) < (iVar4))
                        {
                            iVar13 = 0;
                            do
                            {
                                GDCDAPAAKAG_00 = this_00[iVar13] as Dictionary<string, object>;
                                GVar14 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG_00, true);
                                this.INIJGPALDPI.Add(GVar14);
                                iVar13 = (iVar13) + (1);
                                iVar4 = this_00.Count;
                            } while ((iVar13) < (iVar4));
                        }
                        iVar4 = this.INIJGPALDPI.Count;
                        if ((0) < (iVar4))
                        {
                            iVar13 = 0;
                            do
                            {
                                iVar4 = this.INIJGPALDPI.Count;
                                if ((iVar4) <= (iVar13))
                                {
                                    Flag.IsSummonSuccess = true;
                                    pUVar6 = UserInfo.Instance;
                                    pUVar6.SetCollectionStoryRewardCount(GDCDAPAAKAG);
                                    this_03 = this.JBADLGFEKCK;
                                    if ((this_03) != (null))
                                    {
                                        iVar13 = 0;
                                        while (true)
                                        {
                                            iVar4 = this_03.Count;
                                            if ((iVar4) <= (iVar13))
                                            {
                                                break;
                                            }
                                            this_01 = this.JBADLGFEKCK[iVar13];
                                            this_01.PlayForward();
                                            this_03 = this.JBADLGFEKCK;
                                            iVar13 = (iVar13) + (1);
                                        }
                                    }
                                    this.HEFEKHLDEBK.ShowTweenPosition(false, 0.5f);
                                    pGVar8 = this.NHFHOFODOOA.gameObject;
                                    pGVar8.SetActive(false);
                                    this.OCFFAONOPLP.SetActive(false);
                                    pGVar8 = this.KBEOONPONBA;
                                    UtilityClass.SetActiveSafe(pGVar8, false);
                                    this.RefreshSummonButton(true);
                                    pUVar12 = this.BFKKEOBPMAG;
                                    var GStack_2f8_2 = this.PMKAFBJIKHL;
                                    pUVar12.PMKAFBJIKHL = GStack_2f8_2;
                                    var pMVar10_00 = this.CoroutineStartSummonEffect();
                                    this.StartCoroutine(pMVar10_00);
                                    routine = this.CoroutineBlock();
                                    this.StartCoroutine(routine);
                                    pUVar9 = UPTutorialManager.Instance;
                                    bVar3 = pUVar9.IsRunning;
                                    if (bVar3)
                                    {
                                        pUVar9 = UPTutorialManager.Instance;
                                        bVar3 = pUVar9.IsCleared(0xa5);
                                        if (!(bVar3))
                                        {
                                            goto LAB_01c10398;
                                        }
                                    }
                                    var method_00_00 = this.CoroutineShowSkip(this.NHIGPMDHGIA);
                                    this.StartCoroutine(method_00_00);
                                LAB_01c10398:
                                    this.BFKKEOBPMAG.PreLoadCreateViewPawn();
                                    bVar3 = EditorGameOption.IsValid_HiveModule;
                                    if ((((bVar3) && ((!(bVar2)) && ((this.PMKAFBJIKHL.mTutorialFlag) != (1)))) && (PMKAFBJIKHL.mPriceType == EGAME_GOODS_TYPE.ELYON || PMKAFBJIKHL.mPriceType == EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET || PMKAFBJIKHL.mPriceType == EGAME_GOODS_TYPE.LEGEND_SUMMON_TICKET)))
                                    {
                                        MarketAnalytics.SendEvent(MarketAnalytics.Event.First_Self_Summon);
                                    }
                                    bVar2 = GDCDAPAAKAG.ContainsKey("summon_point");
                                    if (bVar2)
                                    {
                                        pPVar7 = UserInfo.Instance;
                                        pUVar5 = GDCDAPAAKAG["summon_point"];
                                        iVar4 = Convert.ToInt32(pUVar5);
                                        pPVar7.mSummonPoint = iVar4;
                                    }
                                    SoundHelper.Play("se_ui_smon_start", 0.0f);
                                    return;
                                }
                                GVar14 = this.INIJGPALDPI[iVar13];
                                if (GVar14.mItemType != EGAME_GOODS_TYPE.CHAR)
                                {
                                    ppSVar11 = "Summon mRewardItemObjs mItemType error";
                                    LogClass.DebugLogWarning(ppSVar11, null);
                                    return;
                                }
                                GVar14 = this.INIJGPALDPI[iVar13];
                                iVar4 = GVar14.mReward_item_obj_list.Count;
                                if ((iVar4) != (1))
                                {
                                    ppSVar11 = "Summon mRewardItemObjs Count error";
                                    LogClass.DebugLogWarning(ppSVar11, null);
                                    return;
                                }
                                pUVar6 = UserInfo.Instance;
                                GVar14 = this.INIJGPALDPI[iVar13];
                                GStack_2f8 = GVar14.mReward_item_obj_list[0];
                                var auStack_3b8 = GStack_2f8;
                                GStack_478 = auStack_3b8.mCharObj;
                                pUVar6.AddNewChar(GStack_478);
                                this_02 = this.JPHHCOEDFDC;
                                GVar14 = this.INIJGPALDPI[iVar13];
                                GStack_5b0 = GVar14.mReward_item_obj_list[0];
                                var auStack_670 = GStack_5b0;
                                GStack_120 = auStack_670.mCharObj;
                                this_02.Add(GStack_120);
                                iVar13 = (iVar13) + (1);
                            } while (true);
                        }
                        ppSVar11 = "Summon mRewardItemObjs Size error";
                    }
                    LogClass.DebugLogWarning(ppSVar11, null);
                    return;
                }
            }
            ppSVar11 = "Summon free_summon_check error";
        }
        LogClass.DebugLogWarning(ppSVar11, null);
        return;
    }

    public IEnumerator CoroutineBlock()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager pUVar1;
        WaitForSeconds pWVar2;
        UI_Summon pUVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar1 = UIManager.Instance;
                pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar3 = this;
                pUVar1 = UIManager.Instance;
                if ((pUVar1) != (null))
                {
                    pUVar1.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    if ((pUVar3) != (null))
                    {
                        pWVar2 = pUVar3.MHGPNDECLLJ;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar2;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator CoroutineStartSummonEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UI_Summon_Effect this_00;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = this.NMMNACPFMMD;
                this_00.StartSummonEffect();
                bVar1 = false;
            }
            else if (DKPPOLODFOJ == 0)
            {
                bVar1 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            else
            {
                bVar1 = false;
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

    public void Summon_Tutorial(int HMLBBCBOGAL)
    {
        UIManager this_00;
        NetworkManager this_01;
        UserInfo this_02;
        HttpData_SetTutorial this_03;
        UserInfoObj GStack_108;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Tutorial_Select_Character_Popup);
        this.NNIIDFPBGHL = 0;
        this.BPAMIBLGAGK.CrystalStop();
        this.NMMNACPFMMD.ShowCrystalIdleEffect(false);
        this.INIJGPALDPI.Clear();
        this.JPHHCOEDFDC.Clear();
        this_01 = NetworkManager.Instance;
        this_02 = UserInfo.Instance;
        GStack_108 = this_02.UserInfoObj;
        this_03 = new(GStack_108.mUserId, HMLBBCBOGAL, 1);
        this_01.SendPacket<HttpData_SetTutorial>(this_03, this.OnRecieveTutorialPacket, false);
        return;
    }

    public void OnRecieveTutorialPacket(Dictionary<string, object> KPKFOPLHEJN)
    {
        byte bVar1;
        int iVar2;
        Dictionary<string, object> this_00;
        List<RewardItemObj.Item> pLVar3;
        object value;
        Dictionary<string, object> GDCDAPAAKAG;
        UserInfo pUVar4;
        UPTutorialManager pUVar5;
        UITweener this_01;
        GameObject pGVar6;
        int index;
        List<TweenPosition> this_02;
        List<CharacterObj> this_03;
        RewardItemObj GVar8;

        this_00 = KPKFOPLHEJN["reward_item"] as Dictionary<string, object>;
        pLVar3 = new();
        value = this_00["item_type"];
        // ?? Convert.ToInt32(value);
        GDCDAPAAKAG = KPKFOPLHEJN["reward_item"] as Dictionary<string, object>;
        GVar8 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, true);
        pLVar3 = GVar8.mReward_item_obj_list;
        pUVar4 = UserInfo.Instance;
        var GStack_248 = pLVar3[0];
        var auStack_308 = GStack_248;
        var GStack_3c8 = auStack_308;
        pUVar4.AddNewChar(GStack_3c8.mCharObj);
        this_03 = this.JPHHCOEDFDC;
        var GStack_500 = pLVar3[0];
        var auStack_5c0 = GStack_500;
        var GStack_110 = auStack_5c0;
        this_03.Add(GStack_110.mCharObj);
        pUVar5 = UPTutorialManager.Instance;
        pUVar5.SetClear(0x5dd, true);
        pUVar5 = UPTutorialManager.Instance;
        pUVar5.SetClear(0x5de, true);
        pUVar5 = UPTutorialManager.Instance;
        pUVar5.SetClear(0x5df, true);
        this._BBCOFHDGEGI_k__BackingField = true;
        pUVar4 = UserInfo.Instance;
        pUVar4.SetCollectionStoryRewardCount(KPKFOPLHEJN);
        this_02 = this.JBADLGFEKCK;
        if ((this_02) != (null))
        {
            index = 0;
            while (true)
            {
                iVar2 = this_02.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_01 = this.JBADLGFEKCK[index];
                this_01.PlayForward();
                this_02 = this.JBADLGFEKCK;
                index = (index) + (1);
            }
        }
        this.HEFEKHLDEBK.ShowTweenPosition(false, 0.5f);
        if ((this.NHFHOFODOOA) != (null))
        {
            pGVar6 = this.NHFHOFODOOA.gameObject;
            pGVar6.SetActive(false);
            if ((this.OCFFAONOPLP) != (null))
            {
                this.OCFFAONOPLP.SetActive(false);
                pGVar6 = this.KBEOONPONBA;
                UtilityClass.SetActiveSafe(pGVar6, false);
                var pMVar7 = this.CoroutineStartSummonEffect();
                this.StartCoroutine(pMVar7);
                pMVar7 = this.CoroutineBlock();
                this.StartCoroutine(pMVar7);
                if ((this.BFKKEOBPMAG) != (null))
                {
                    this.BFKKEOBPMAG.PreLoadCreateViewPawn();
                    SoundHelper.Play("se_ui_smon_start", 0.0f);
                    return;
                }
            }
        }
    }

    public void StartSummonBySelectTicket(SummonInfoStr KDKDABOMHEC, int LNNEJFGDNIM)
    {
        int JCCKOJJLIHL;
        NetworkManager this_00;
        HttpData_GetCharSummon this_01;
        Action<Transform> this_02;

        this.LHCLGJFJADH = false;
        this.PMKAFBJIKHL = KDKDABOMHEC;
        this.NNIIDFPBGHL = 0;
        this_00 = NetworkManager.Instance;
        JCCKOJJLIHL = KDKDABOMHEC.mId;
        this_01 = new(JCCKOJJLIHL, LNNEJFGDNIM);
        this_00.SendPacket<HttpData_GetCharSummon>(this_01, this.OnReceiveGetCharSummon, true);
        return;
    }

    public IEnumerator GaugePosition()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        UIProgressBar pUVar1;
        UI_Summon pUVar2;
        float fVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar2 = this;
                DKPPOLODFOJ = -(1);
                pUVar1 = pUVar2.FAEEHLGHCHL;
                fVar3 = pUVar1.value;
                pUVar1.value = (fVar3) + (-(1e-07f));
                pUVar1 = pUVar2.FAEEHLGHCHL;
                fVar3 = pUVar1.value;
                pUVar1.value = fVar3;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new(0.01f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}