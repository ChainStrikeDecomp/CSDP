using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static GameDefine;

public class UI_Dimension_Shift : BaseMainUI
{
    private eTAB NIICBCJDHLG;
    private GameObject GEPFKEKGALG;
    private GameObject EHICOBKJMPL;
    private GameObject FPFJGECDPND;
    private UISprite JBJPPBKHBLI;
    public bool CanBack;
    private List<GameObject> AAPAIAENOOG;
    private UI_TopInfo HEFEKHLDEBK;
    private readonly int HOOOFMGOLPL;
    private List<UI_Dimension_Shift_Char_MatSlot> JMFPIJDGNEA;
    private List<EffectTween> BBJLLBICCBJ;
    private UILabel PCIJEJENODB;
    private UIButton ANBEFCLBNAK;
    private UI_Dimension_Shift_Effect NBENJNMACLF;
    private UI_Dimension_Shift_Result CEJPFAJGPNH;
    private UIButton NHFHOFODOOA;
    private UIButton HBBMLCICFJF;
    private WaitForSeconds JLGHPOEHHBE;
    private Dictionary<eTAB, List<int>> CPKKLFIDDHJ;
    private Dictionary<eTAB, List<int>> NLKLNLBHBAC;
    private UILabel EMNFPMFKFNP;
    private UILabel NEJNHJGKNPI;
    private UILabel EOHDOJFENCG;
    private UILabel AOJLINJPHDG;
    private UILabel JKCOELPPAEG;
    private UILabel PEEJKKMMAEC;
    private GameObject JHEIBKKKPIG;
    private GameObject JOGFCNLKPKN;
    private GameObject JBFDONAKNEJ;
    private UI_Dimension_Shift_BornList BHMIHHGOHPK;
    private UI_Dimension_Shift_NormalList MLKDHDMJAIE;
    private UI_Dimension_Shift_NormalList GNGIHNBMCJE;
    private List<GameDefine.DimensionShiftTableDataStr> PMFCLPCNAAF;
    private UI_Dimension_Shift_List NOGKKOEONBF;
    private GameDefine.DimensionShiftTableDataStr HFICJDJFLMA;
    private GameDefine.DimensionShiftTableDataStr CLFAGHDENNC;
    private GameDefine.CharacterObj _JPPNLNBIKBJ_k__BackingField;
    private UI_Dimension_Shift_SelectListSlot_Normal[] BKEFBFCFIDH;
    private GameObject AKINECPBCHN;
    private GameObject OCFFAONOPLP;
    private GameObject FPIHAFHGGAB;
    private UIEventTrigger DDGDNGOMOBJ;
    private UIEventTrigger EPPLAFEEOKE;
    private UIProgressBar FAEEHLGHCHL;
    private UILabel PPDEOIMLEMD;
    private GameObject JAPNOIAKFPK;
    private GameObject NELPNOHAGDB;
    private GameObject BKBIIPNCNAG;
    private GameObject MDCGHGFBGFK;
    private UILabel MHPGADLEMLK;
    private DateTime DKCCNGAEHIF;
    private UILabel NDBIDPJNDAK;
    private GameObject KBLCPOFANKO;
    private GameObject LFHPCBKLGKL;
    private GameObject GKEBBNHJNBO;
    private bool INMMAMIBJDA;
    public bool Test;

    public struct EffectTween
    {
        public GameObject mGobj;
        public TweenAlpha[] mTaFxArray;
        public TweenScale[] mTsFxArray;
        public TweenPosition[] mTpFxArray;
        public TweenFill[] mTfFxArray;
        public TweenColor[] mTcFxArray;
    }

    public enum eTAB
    {
        BORN_LEGEND = 0,
        NORMAL_LEGEND = 1,
        MATERIAL_LEGEND = 2,
        MAX = 3
    }

    public override void Awake()
    {
        int iVar1;
        int ALDBJDMLJFN;
        int iVar4;
        bool bVar3;
        TableManager pTVar5;
        List<int> this_01;
        List<DimensionShiftTableDataStr> pLVar6;
        UIManager pUVar7;
        UI_TopInfo this_02;
        UI_TopInfo.eGOODS[] MKIHBKGJBNC;
        Transform pTVar9;
        UIButton pUVar10;
        UILabel pUVar12;
        string pSVar13;
        GameObject pGVar14;
        UI_ChatBar pUVar15;
        List<UIToggle> pLVar16;
        UIToggle this_04;
        UIToggle pDVar19;
        UISprite this_05;
        UIButton pUVar20;
        UI_Dimension_Shift_Result this_06;
        UI_Dimension_Shift_Effect pUVar21;
        List<UI_Dimension_Shift_Char_MatSlot> this_07;
        List<EffectTween> this_09;
        Transform pTVar22;
        TweenAlpha[]pTVar23;
        TweenScale[] pTVar24;
        TweenPosition[] pTVar25;
        TweenFill[] pTVar26;
        TweenColor[] pTVar27;
        SubscribeWhisperBadgeTypeSec this_10;
        CheckUITabType this_11;
        List<DefaultLegendaryListStr> this_12;
        DateTime DVar28;
        UserInfo pPVar29;
        UserInfo pPVar30;
        Component this_13;
        List<EventDelegate> pLVar36;
        GameObject FJPKOIIGKJP;
        int iVar37;

        this.DataSetting();
        pTVar5 = TableManager.Instance;
        this_01 = this.CPKKLFIDDHJ[0];
        iVar4 = this_01[0];
        pLVar6 = pTVar5.GetDimensionShiftTableInfo_1(iVar4);
        this.PMFCLPCNAAF = pLVar6;
        base.Awake();
        pUVar7 = UIManager.Instance;
        this_02 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        this.HEFEKHLDEBK = this_02;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_02.ShowOtherType(MKIHBKGJBNC);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("UI_Dimension_Shift_Btn_Collect");
        pUVar10 = pTVar9.GetComponent<UIButton>();
        this.ANBEFCLBNAK = pUVar10;
        pLVar36 = pUVar10.onClick;
        EventDelegate.Set(pLVar36, this.ClickCollect);
        pTVar9 = this.ANBEFCLBNAK.transform;
        pTVar9 = pTVar9.Find("Label_UI_Dimension_Shift_Collect");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0011");
        pUVar12.text = pSVar13;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("UI_Dimension_Shift_Btn_chat");
        pUVar10 = pTVar9.GetComponent<UIButton>();
        this.NHFHOFODOOA = pUVar10;
        pLVar36 = pUVar10.onClick;
        EventDelegate.Set(pLVar36, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar9 = this.NHFHOFODOOA.transform;
        pTVar9 = pTVar9.Find("Background/Badge");
        pGVar14 = pTVar9.gameObject;
        this.NELPNOHAGDB = pGVar14;
        UtilityClass.SetActiveSafe(pGVar14, false);
        pUVar7 = UIManager.Instance;
        pUVar15 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar9 = this.NHFHOFODOOA.transform;
        pUVar15.Init_1(pTVar9, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("UI_Dimension_Shift_Btn_chat02");
        pUVar10 = pTVar9.GetComponent<UIButton>();
        this.HBBMLCICFJF = pUVar10;
        pLVar36 = pUVar10.onClick;
        EventDelegate.Set(pLVar36, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar9 = this.HBBMLCICFJF.transform;
        pTVar9 = pTVar9.Find("Background/Badge");
        pGVar14 = pTVar9.gameObject;
        this.BKBIIPNCNAG = pGVar14;
        UtilityClass.SetActiveSafe(pGVar14, false);
        pUVar7 = UIManager.Instance;
        pUVar15 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar9 = this.HBBMLCICFJF.transform;
        pUVar15.Init_1(pTVar9, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pLVar16 = new();
        iVar37 = 0;
        do
        {
            pTVar9 = this.transform;
            iVar1 = (iVar37) + (1);
            pSVar13 = UtilityClass.StrFormat("UI_Tab/UI_Dimension_Shift_Btn_Tab{0}", iVar1);
            pTVar9 = pTVar9.Find(pSVar13);
            var pOVar18 = pTVar9.GetComponent<UIToggle>();
            // pOVar18, iVar37
            EventDelegate.Add(pOVar18.onChange, () =>
            {
                bool bVar1;

                bVar1 = pOVar18.value;
                if (!(bVar1))
                {
                    return;
                }
                this.SetTab((eTAB)iVar37);
                return;
            });
            pLVar16.Add(pOVar18);
            iVar37 = iVar1;
        } while ((iVar1) != (3));
        iVar4 = LocalPlayerData.GetInt(LocalPlayerData.Type.DIMENSION_SHIFT_TAB_INDEX);
        this_04 = pLVar16[iVar4];
        this_04.value = true;
        pDVar19 = pLVar16[0];
        pTVar9 = pDVar19.transform;
        pTVar9 = pTVar9.Find("Background/Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0003");
        pUVar12.text = pSVar13;
        pDVar19 = pLVar16[0];
        pTVar9 = pDVar19.transform;
        pTVar9 = pTVar9.Find("Checkmark/Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0003");
        pUVar12.text = pSVar13;
        pDVar19 = pLVar16[1];
        pTVar9 = pDVar19.transform;
        pTVar9 = pTVar9.Find("Background/Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0004");
        pUVar12.text = pSVar13;
        pDVar19 = pLVar16[1];
        pTVar9 = pDVar19.transform;
        pTVar9 = pTVar9.Find("Checkmark/Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0004");
        pUVar12.text = pSVar13;
        pDVar19 = pLVar16[2];
        pTVar9 = pDVar19.transform;
        pTVar9 = pTVar9.Find("Background/Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0005");
        pUVar12.text = pSVar13;
        pDVar19 = pLVar16[2];
        pTVar9 = pDVar19.transform;
        pTVar9 = pTVar9.Find("Checkmark/Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0005");
        pUVar12.text = pSVar13;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Base");
        pGVar14 = pTVar9.gameObject;
        this.GEPFKEKGALG = pGVar14;
        pTVar9 = pGVar14.transform;
        pTVar9 = pTVar9.Find("Panel/2DChar");
        this_05 = pTVar9.GetComponent<UISprite>();
        this.JBJPPBKHBLI = this_05;
        pGVar14 = this_05.gameObject;
        pGVar14.SetActive(false);
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Top/Btn_Back");
        pUVar20 = pTVar9.GetComponent<UIButton>();
        pLVar36 = pUVar20.onClick;
        EventDelegate.Set(pLVar36, this.ClickBack);
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Top/Label_Title");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0001");
        pUVar12.text = pSVar13;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Result");
        pGVar14 = pTVar9.gameObject;
        this.EHICOBKJMPL = pGVar14;
        pTVar9 = pGVar14.transform;
        pTVar9 = pTVar9.Find("UI_Dimension_Shift_Result");
        pGVar14 = pTVar9.gameObject;
        this_06 = pGVar14.AddComponent<UI_Dimension_Shift_Result>();
        this.CEJPFAJGPNH = this_06;
        this_06.SetMainUI(this);
        pGVar14 = this.EHICOBKJMPL;
        UtilityClass.SetActiveSafe(pGVar14, false);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("UI_Dimension_Shift_Model/UI_Dimension_Shift_Effect");
        pGVar14 = pTVar9.gameObject;
        pUVar21 = pGVar14.GetComponent<UI_Dimension_Shift_Effect>();
        this.NBENJNMACLF = pUVar21;
        pUVar21.OFNAAPICEEA = this;
        var pLVar16_1 = new List<GameObject>();
        this.AAPAIAENOOG = pLVar16_1;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Scrollview_Born");
        var pDVar19_1 = pTVar9.gameObject;
        pLVar16_1.Add(pDVar19_1);
        pLVar16_1 = this.AAPAIAENOOG;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Scrollview_Normal");
        pDVar19_1 = pTVar9.gameObject;
        pLVar16_1.Add(pDVar19_1);
        pLVar16_1 = this.AAPAIAENOOG;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Scrollview_Material");
        pDVar19_1 = pTVar9.gameObject;
        pLVar16_1.Add(pDVar19_1);
        iVar37 = 0;
        while (true)
        {
            iVar4 = this.AAPAIAENOOG.Count;
            if ((iVar4) <= (iVar37))
            {
                break;
            }
            pDVar19_1 = this.AAPAIAENOOG[iVar37];
            pDVar19_1.SetActive(false);
            iVar37 = (iVar37) + (1);
        }
        this_07 = new();
        this.JMFPIJDGNEA = this_07;
        if ((0) < (this.HOOOFMGOLPL))
        {
            iVar37 = 0;
            while (true)
            {
                pTVar9 = this.GEPFKEKGALG.transform;
                iVar1 = (iVar37) + (1);
                pSVar13 = UtilityClass.StrFormat("{0}{1}", "Group_Slot/UI_Dimension_Shift_Btn_", iVar1);
                pTVar9 = pTVar9.Find(pSVar13);
                pGVar14 = pTVar9.gameObject;
                var pDVar19_2 = pGVar14.AddComponent<UI_Dimension_Shift_Char_MatSlot>();
                this_07.Add(pDVar19_2);
                pDVar19_2 = this.JMFPIJDGNEA[iVar37];
                pDVar19_2.PACMHOMAIBI = this.ShowSelectedMatList;
                pDVar19_2.NGCIOJIIDHO = iVar37;
                if ((this.HOOOFMGOLPL) <= (iVar1))
                {
                    break;
                }
                this_07 = this.JMFPIJDGNEA;
                iVar37 = iVar1;
            }
        }
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Fx");
        this_09 = new();
        this.BBJLLBICCBJ = this_09;
        if ((0) < (this.HOOOFMGOLPL))
        {
            iVar37 = 0;
            do
            {
                iVar1 = (iVar37) + (1);
                pSVar13 = UtilityClass.StrFormat("Group_Fx_{0}", iVar1);
                pTVar22 = pTVar9.Find(pSVar13);
                pGVar14 = pTVar22.gameObject;
                pTVar22 = pGVar14.transform;
                pTVar23 = pTVar22.GetComponentsInChildren<TweenAlpha>();
                pTVar22 = pGVar14.transform;
                pTVar24 = pTVar22.GetComponentsInChildren<TweenScale>();
                pTVar22 = pGVar14.transform;
                pTVar25 = pTVar22.GetComponentsInChildren<TweenPosition>();
                pTVar22 = pGVar14.transform;
                pTVar26 = pTVar22.GetComponentsInChildren<TweenFill>();
                pTVar22 = pGVar14.transform;
                pTVar27 = pTVar22.GetComponentsInChildren<TweenColor>();
                var auStack_160 = new EffectTween()
                {
                    mGobj = pGVar14,
                    mTaFxArray = pTVar23,
                    mTcFxArray = pTVar27,
                    mTfFxArray = pTVar26,
                    mTpFxArray = pTVar25,
                    mTsFxArray = pTVar24
                };
                this.BBJLLBICCBJ.Add(auStack_160);
                var pUVar35_2 = this.BBJLLBICCBJ;
                auStack_160 = pUVar35_2[iVar37];
                var UStack_a0 = auStack_160;
                this.FxTweenInit(UStack_a0);
                iVar37 = iVar1;
            } while ((iVar1) < (this.HOOOFMGOLPL));
        }
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/UI_Dimension_Shift_Btn_Summon");
        pUVar20 = pTVar9.GetComponent<UIButton>();
        pLVar36 = pUVar20.onClick;
        EventDelegate.Set(pLVar36, this.ClickSummon);
        pTVar9 = pUVar20.transform;
        pTVar9 = pTVar9.Find("Label_Summon");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0010");
        pUVar12.text = pSVar13;
        pTVar9 = pUVar20.transform;
        pTVar9 = pTVar9.Find("Label_Cost");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        this.PCIJEJENODB = pUVar12;
        pUVar12.text = "0";
        pTVar9 = pUVar20.transform;
        pTVar9 = pTVar9.Find("Dimmed");
        pGVar14 = pTVar9.gameObject;
        pGVar14.SetActive(false);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("UI_Tab");
        pGVar14 = pTVar9.gameObject;
        this.FPFJGECDPND = pGVar14;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Label_ChooseCharacter");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        this.EMNFPMFKFNP = pUVar12;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Scrollview_Born/Img_Random/Label_Random");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0024");
        pUVar12.text = pSVar13;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Info/Group_Condition1/Label_Condition");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0007");
        pUVar12.text = pSVar13;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Info/Group_Condition1/Condition1");
        pGVar14 = pTVar9.gameObject;
        this.JHEIBKKKPIG = pGVar14;
        pTVar9 = pGVar14.transform;
        pTVar9 = pTVar9.Find("Label_Condition");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        this.EOHDOJFENCG = pUVar12;
        pTVar9 = pUVar12.transform;
        pTVar9 = pTVar9.parent;
        pTVar9 = pTVar9.Find("Label_SubTitle");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        this.NEJNHJGKNPI = pUVar12;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Info/Group_Condition1/Condition2");
        pGVar14 = pTVar9.gameObject;
        this.JOGFCNLKPKN = pGVar14;
        pTVar9 = pGVar14.transform;
        pTVar9 = pTVar9.Find("Label_Condition");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        this.JKCOELPPAEG = pUVar12;
        pTVar9 = pUVar12.transform;
        pTVar9 = pTVar9.parent;
        pTVar9 = pTVar9.Find("Label_SubTitle");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        this.AOJLINJPHDG = pUVar12;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Group_Info/Group_Condition1/Condition_None");
        pGVar14 = pTVar9.gameObject;
        this.JBFDONAKNEJ = pGVar14;
        pTVar9 = pGVar14.transform;
        pTVar9 = pTVar9.Find("Label_SubTitle");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        this.PEEJKKMMAEC = pUVar12;
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0023");
        pSVar13 = UtilityClass.StrFormat("FBFF00FF{0}[-]  {1}", pSVar13, "0/3");
        pUVar12.text = pSVar13;
        pTVar9 = this.GEPFKEKGALG.transform;
        pTVar9 = pTVar9.Find("Group_Bottom/Base/UI_Dimension_Shift_Btn_Help");
        pUVar20 = pTVar9.GetComponent<UIButton>();
        pLVar36 = pUVar20.onClick;
        EventDelegate.Set(pLVar36, this.ClickHelp);
        this.CreateBornSelectList();
        this.CreateNormalSelectList();
        this.CreateMaterialSelectList();
        this.CreateMaterialList();
        pGVar14 = this.NOGKKOEONBF.gameObject;
        pGVar14.SetActive(false);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Skip");
        pGVar14 = pTVar9.gameObject;
        this.AKINECPBCHN = pGVar14;
        pGVar14.SetActive(false);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Summonpoint");
        pGVar14 = pTVar9.gameObject;
        this.OCFFAONOPLP = pGVar14;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Skip/UI_Dimension_Shift_Btn_Skip");
        pUVar20 = pTVar9.GetComponent<UIButton>();
        pLVar36 = pUVar20.onClick;
        EventDelegate.Set(pLVar36, this.ClickSkip);
        pTVar9 = pUVar20.transform;
        pTVar9 = pTVar9.Find("Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("common0065");
        pUVar12.text = pSVar13;
        pTVar9 = this.OCFFAONOPLP.transform;
        pTVar9 = pTVar9.Find("UI_Dimension_Shift_Btn_Item");
        pUVar20 = pTVar9.GetComponent<UIButton>();
        pTVar9 = pUVar20.transform;
        pTVar9 = pTVar9.Find("Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("letter_sys_007");
        pUVar12.text = pSVar13;
        pLVar36 = pUVar20.onClick;
        EventDelegate.Set(pLVar36, () =>
        {
            TableManager this_00;
            UserInfo pPVar1;
            NetworkManager this_01;
            HttpData_GetLegendCombinationPointReward this_02;
            GameTableDataStr GVar3;

            this_00 = TableManager.Instance;
            GVar3 = this_00.GetGameInfo(0xc3578, 0);
            pPVar1 = UserInfo.Instance;
            if (pPVar1.mLegendarySelectPoint < (GVar3.mValue01))
            {
                return;
            }
            this_01 = NetworkManager.Instance;
            this_02 = new(HttpData_GetLegendCombinationPointReward.eTYPE.SELECT_LEGEND);
            this_01.SendPacket<HttpData_GetLegendCombinationPointReward>(this_02, this.OnReceiveGetLegendCombinationPointReward, true);
            return;
        });
        pTVar9 = pUVar20.transform;
        pTVar9 = pTVar9.Find("Fx_ChapterReward");
        pGVar14 = pTVar9.gameObject;
        this.FPIHAFHGGAB = pGVar14;
        pGVar14.SetActive(false);
        pTVar9 = this.OCFFAONOPLP.transform;
        pTVar9 = pTVar9.Find("Background");
        var pUVar20_1 = pTVar9.GetComponent<UIProgressBar>();
        this.FAEEHLGHCHL = pUVar20_1;
        pTVar9 = this.OCFFAONOPLP.transform;
        pTVar9 = pTVar9.Find("Textbar/UI_Dimension_Shift_Label_Description");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0036");
        pUVar12.text = pSVar13;
        pTVar9 = this.FAEEHLGHCHL.transform;
        pTVar9 = pTVar9.Find("UI_Summon_gauge_Label_Count");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        this.PPDEOIMLEMD = pUVar12;
        pTVar9 = this.FAEEHLGHCHL.transform;
        pTVar9 = pTVar9.Find("Full");
        pGVar14 = pTVar9.gameObject;
        this.JAPNOIAKFPK = pGVar14;
        pGVar14 = this.NELPNOHAGDB;
        FJPKOIIGKJP = this.BKBIIPNCNAG;
        this_10 = new(pGVar14, FJPKOIIGKJP);
        this.mIWhisper = this_10;
        this_11 = new((int)this.NIICBCJDHLG);
        this.mIUiTabType = this_11;
        SoundHelper.Play("bgm_menu01", 0.0f);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("UI_Dimension_Shift_Btn_Event");
        pGVar14 = pTVar9.gameObject;
        this.MDCGHGFBGFK = pGVar14;
        pTVar9 = pGVar14.transform;
        pTVar9 = pTVar9.Find("Button");
        pUVar20 = pTVar9.GetComponent<UIButton>();
        pLVar36 = pUVar20.onClick;
        EventDelegate.Set(pLVar36, this.ClickEvent);
        pTVar9 = pUVar20.transform;
        pTVar9 = pTVar9.Find("Label");
        var pUVar35_1 = pTVar9.GetComponent<UILabel>();
        this.MHPGADLEMLK = pUVar35_1;
        bVar3 = this.GetLegendCombinationEvent();
        if (bVar3)
        {
            pTVar5 = TableManager.Instance;
            this_12 = pTVar5.GetDefaultLegendaryListEventStrList();
            var auStack_160_3 = this_12[0];
            iVar4 = auStack_160_3.mEventStartDate;
            DVar28 = UtilityClass.GetDateTime(iVar4);
            this.DKCCNGAEHIF = DVar28;
            this.InvokeRepeating("ShowEventTime", 0.0f, 1.0f);
        }
        else
        {
            pGVar14 = pUVar20.gameObject;
            pGVar14.SetActive(false);
        }
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Right_Reward");
        pGVar14 = pTVar9.gameObject;
        this.KBLCPOFANKO = pGVar14;
        pTVar22 = pTVar9.Find("Badge");
        pGVar14 = pTVar22.gameObject;
        this.GKEBBNHJNBO = pGVar14;
        pTVar22 = pTVar9.Find("Box_Event");
        pGVar14 = pTVar22.gameObject;
        var mGobjRewardTooltipBox = pGVar14;
        pTVar22 = pTVar9.Find("UI_Dimension_Shift_Btn_Clear_Reward_Icon");
        var pUVar20_2 = pTVar22.GetComponent<UIToggle>();
        pLVar36 = pUVar20_2.onChange;
        var mTgRewardIcon = pUVar20_2;
        EventDelegate.Set(pLVar36, () =>
        {
            bool value;
            GameObject this_00;
            this_00 = mGobjRewardTooltipBox;
            value = mTgRewardIcon.value;
            this_00.SetActive(value);
            return;
        });
        this_13 = mTgRewardIcon;
        pTVar22 = this_13.transform;
        pTVar22 = pTVar22.Find("Img_Text_Bg/Label_Num");
        pUVar12 = pTVar22.GetComponent<UILabel>();
        this.NDBIDPJNDAK = pUVar12;
        pTVar9 = pTVar9.Find("UI_Dimension_Shift_Btn_Clear_Reward_Item");
        pUVar20 = pTVar9.GetComponent<UIButton>();
        pLVar36 = pUVar20.onClick;
        EventDelegate.Set(pLVar36, this.ClickReward);
        pGVar14 = pUVar20.gameObject;
        this.LFHPCBKLGKL = pGVar14;
        pTVar9 = pUVar20.transform;
        pTVar9 = pTVar9.Find("Label");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("scenario_sclass_reward2");
        pUVar12.text = pSVar13;
        pGVar14 = mGobjRewardTooltipBox;
        pTVar9 = pGVar14.transform;
        pTVar9 = pTVar9.Find("Label_Description");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar13 = pTVar5.GetDescription("dimensionshift_0032");
        pUVar12.text = pSVar13;
        pGVar14 = mGobjRewardTooltipBox;
        pTVar9 = pGVar14.transform;
        pTVar9 = pTVar9.Find("Label_Title");
        pUVar12 = pTVar9.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        var pMVar31 = pTVar5.GetDescription("scenario_sclass_reward1");
        pUVar12.text = pMVar31;
        this.UpdateSummonPoint();
        pPVar29 = UserInfo.Instance;
        if (pPVar29.mLegendCombinationInfoObj.mIsBornCombinationing == false)
        {
            return;
        }
        iVar4 = LocalPlayerData.GetInt(LocalPlayerData.Type.DIMENSION_SHIFT_RESULT_CHARACTER_ID);
        if ((iVar4) != (0))
        {
            pPVar29 = UserInfo.Instance;
            bVar3 = pPVar29.mLegendCombinationInfoObj.mAcquiredCharIDList.Contains(iVar4);
            if (bVar3)
            {
                pPVar29 = UserInfo.Instance;
                pPVar29.mDimensionShiftSelectCharacterID = iVar4;
                var OJONMFMKKMO_01 = -1;
                UIToggle pUVar20_5;
                do
                {
                    if ((2) < (OJONMFMKKMO_01 + 1))
                    {
                        pPVar29 = UserInfo.Instance;
                        if ((pPVar29) != (null))
                        {
                            ALDBJDMLJFN = pPVar29.mDimensionShiftSelectCharacterID;
                            var auStack_160_c = UtilityClass.ChangeToInitCharObj(ALDBJDMLJFN, 1);
                            this._JPPNLNBIKBJ_k__BackingField = auStack_160_c;
                            this.BaseShow(false);
                            this.ClickSkip();
                            return;
                        }
                        return;
                    }
                    pTVar9 = this.transform;
                    var auStack_160_2 = OJONMFMKKMO_01 + 2;
                    pSVar13 = UtilityClass.StrFormat("UI_Tab/UI_Dimension_Shift_Btn_Tab{0}", auStack_160_2);
                    pMVar31 = null;
                    pTVar9 = pTVar9.Find(pSVar13);
                    pUVar20_5 = pTVar9.GetComponent<UIToggle>();
                    OJONMFMKKMO_01 = (OJONMFMKKMO_01) + 1;
                } while (pUVar20_5.startsActive == false);
                this.SetTab((eTAB)OJONMFMKKMO_01);
                pPVar29 = UserInfo.Instance;
                if ((pPVar29) != (null))
                {
                    ALDBJDMLJFN = pPVar29.mDimensionShiftSelectCharacterID;
                    var auStack_160_c = UtilityClass.ChangeToInitCharObj(ALDBJDMLJFN, 1);
                    this._JPPNLNBIKBJ_k__BackingField = auStack_160_c;
                    this.BaseShow(false);
                    this.ClickSkip();
                    return;
                }
                return;
            }
        }
        pPVar29 = UserInfo.Instance;
        pPVar30 = UserInfo.Instance;
        iVar4 = pPVar30.mLegendCombinationInfoObj.mAcquiredCharIDList[0];
        pPVar29.mDimensionShiftSelectCharacterID = iVar4;
        pPVar29 = UserInfo.Instance;
        iVar4 = pPVar29.mDimensionShiftSelectCharacterID;
        LocalPlayerData.SetData_3(LocalPlayerData.Type.DIMENSION_SHIFT_RESULT_CHARACTER_ID, iVar4);
        var OJONMFMKKMO_00 = -1;
        UIToggle pUVar20_4;
        do
        {
            if ((2) < (OJONMFMKKMO_00 + 1))
            {
                pPVar29 = UserInfo.Instance;
                if ((pPVar29) != (null))
                {
                    ALDBJDMLJFN = pPVar29.mDimensionShiftSelectCharacterID;
                    var auStack_160_c = UtilityClass.ChangeToInitCharObj(ALDBJDMLJFN, 1);
                    this._JPPNLNBIKBJ_k__BackingField = auStack_160_c;
                    this.BaseShow(false);
                    this.ClickSkip();
                    return;
                }
                return;
            }
            pTVar9 = this.transform;
            var auStack_160_2 = OJONMFMKKMO_00 + 2;
            pSVar13 = UtilityClass.StrFormat("UI_Tab/UI_Dimension_Shift_Btn_Tab{0}", auStack_160_2);
            pMVar31 = null;
            pTVar9 = pTVar9.Find(pSVar13);
            pUVar20_4 = pTVar9.GetComponent<UIToggle>();
            OJONMFMKKMO_00 = (OJONMFMKKMO_00) + 1;
        } while (pUVar20_4.startsActive == false);
        this.SetTab((eTAB)OJONMFMKKMO_00);
        pPVar29 = UserInfo.Instance;
        if ((pPVar29) != (null))
        {
            ALDBJDMLJFN = pPVar29.mDimensionShiftSelectCharacterID;
            var auStack_160_c = UtilityClass.ChangeToInitCharObj(ALDBJDMLJFN, 1);
            this._JPPNLNBIKBJ_k__BackingField = auStack_160_c;
            this.BaseShow(false);
            this.ClickSkip();
            return;
        }
        return;
    }

    private void OnReceiveGetLegendCombinationPointReward(Dictionary<string, object> dictionary)
    {
        throw new NotImplementedException();
    }

    private void UpdateSummonPoint()
    {
        throw new NotImplementedException();
    }

    private void CreateMaterialList()
    {
        throw new NotImplementedException();
    }

    private void CreateMaterialSelectList()
    {
        throw new NotImplementedException();
    }

    private void CreateNormalSelectList()
    {
        throw new NotImplementedException();
    }

    private void CreateBornSelectList()
    {
        throw new NotImplementedException();
    }

    private void DataSetting()
    {
        throw new NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        GameObject this_00;
        CommonMessageBox this_01;
        TableManager pTVar2;
        string NIALLLEJJJA;
        string AACDGMKJPIM;
        string AHFAENKFOJE;

        bVar1 = this.AKINECPBCHN.activeSelf;
        if (bVar1)
        {
            this.ClickSkip();
            return;
        }
        if ((this.CanBack) != (false))
        {
            bVar1 = this.EHICOBKJMPL.activeSelf;
            if (!(bVar1))
            {
                this.ClickBack();
                return;
            }
            if ((this.NIICBCJDHLG) == (0))
            {
                this_01 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("selectionsummon_01_1");
                pTVar2 = TableManager.Instance;
                AACDGMKJPIM = pTVar2.GetDescription("selectionsummon_01_2");
                pTVar2 = TableManager.Instance;
                AHFAENKFOJE = pTVar2.GetDescription("common0003");
                this_01.ShowYesNo_Move(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, "common0001", "common0008", (IHDIMAPMCNH) =>
                {
                    if ((IHDIMAPMCNH) == (UI_MessageBox_Move.Action.Yes))
                    {
                        this.ClickBack();
                        return;
                    }
                    return;
                });
                return;
            }
            this_00 = this.CEJPFAJGPNH.gameObject;
            bVar1 = this_00.activeSelf;
            if (bVar1)
            {
                this.CEJPFAJGPNH.ClickOK();
                return;
            }
        }
        return;
    }

    private void ClickBack()
    {
        throw new NotImplementedException();
    }

    private void ClickSkip()
    {
        throw new NotImplementedException();
    }

    private void ClickCollect()
    {
        throw new NotImplementedException();
    }

    private void ClickSummon()
    {
        throw new NotImplementedException();
    }

    private void ClickHelp()
    {
        throw new NotImplementedException();
    }

    private void ClickEvent()
    {
        throw new NotImplementedException();
    }

    private void ClickReward()
    {
        throw new NotImplementedException();
    }

    private void BaseShow(bool CLLNOKNDDHH) 
    {
        throw new NotImplementedException();
    }

    private void FxTweenInit(EffectTween GNIKHPPDOMG)
    {
        throw new NotImplementedException();
    }

    private bool GetLegendCombinationEvent()
    {
        throw new NotImplementedException();
    }

    private void SetTab(eTAB OJONMFMKKMO)
    {
        throw new NotImplementedException();
    }

    private void ShowSelectedMatList(int GHJGDCNMEFO)
    {
        throw new NotImplementedException();
    }

    public override int GetTabType()
    {
        int iVar1;
        ICheckUITabType pIVar7;

        pIVar7 = this.mIUiTabType;
        if ((pIVar7) == (null))
        {
            return -(100);
        }
        iVar1 = pIVar7.GetTabType();
        return iVar1;
    }


    public UI_Dimension_Shift()
    {
        WaitForSeconds this_00;
        Dictionary<eTAB, List<int>> pDVar1;

        this.NIICBCJDHLG = eTAB.MAX;
        this.HOOOFMGOLPL = 3;
        this_00 = new(2.0f);
        this.JLGHPOEHHBE = this_00;
        pDVar1 = new();
        this.CPKKLFIDDHJ = pDVar1;
        pDVar1 = new();
        this.NLKLNLBHBAC = pDVar1;
        return;
    }

    public void ClickResultOK()
    {
        int iVar1;
        UI_Dimension_Shift_Char_MatSlot pUVar2;
        int index;
        int index_00;
        List<EffectTween> this_00;
        EffectTween UStack_a0;
        EffectTween UStack_70;

        this.UpdateSummonPoint();
        this.NBENJNMACLF.EffectInit();
        this.BaseShow(true);
        index = 0;
        while (true)
        {
            iVar1 = this.JMFPIJDGNEA.Count;
            if ((iVar1) <= (index))
            {
                index_00 = 0;
                while (true)
                {
                    iVar1 = this.BBJLLBICCBJ.Count;
                    if ((iVar1) <= (index_00))
                    {
                        break;
                    }
                    this_00 = this.BBJLLBICCBJ;
                    UStack_70 = this_00[index_00];
                    UStack_a0.mTpFxArray = UStack_70.mTpFxArray;
                    UStack_a0.mTsFxArray = UStack_70.mTsFxArray;
                    UStack_a0.mTcFxArray = UStack_70.mTcFxArray;
                    UStack_a0.mTfFxArray = UStack_70.mTfFxArray;
                    UStack_a0.mTaFxArray = UStack_70.mTaFxArray;
                    UStack_a0.mGobj = UStack_70.mGobj;
                    this.FxTweenInit(UStack_a0);
                    index_00 = (index_00) + (1);
                }
                this.RefleshCondition();
                this.EHICOBKJMPL.SetActive(false);
                this.CanBack = true;
                return;
            }
            pUVar2 = this.JMFPIJDGNEA[index];
            pUVar2.Clear();
            pUVar2 = this.JMFPIJDGNEA[index];
            if ((pUVar2) == (null))
            {
                break;
            }
            pUVar2.ShowSelect(false);
            index = (index) + (1);
        }
    }

    private void RefleshCondition()
    {
        throw new NotImplementedException();
    }
}