using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Enchant : BaseSubUI
{
    private readonly string KBBGLIBIACA;
    private readonly string KODAMLLJOJH;
    private readonly float BHGAEKJMIKJ;
    private readonly int GGCJILFHJNK;
    private UI_PortraitInfo LHALJGKIHAE;
    private Stat GPMJFCPNEFK;
    private Stat CJEEPMNKMMN;
    private UILabel BCNEHLGKABM;
    private UIProgressBar MEIACEDBGEO;
    private UILabel PMMGHCAMOFN;
    private UILabel FKPECNLGAGK;
    private UILabel KPIMPMHELBO;
    private UILabel EINJCOLMKIC;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private Effect CONNMJNGAJE;
    private Effect AAKPFPHIIKF;
    private List<GameObject> DOHBAIDNADP;
    private GameObject OLINPGCFILG;
    private UI_Char_Enchant_List_Char OKJNIBNOIEH;
    private WaitForSeconds MIENEHMGNBB;
    private WaitForSeconds DBLNJBIJAJA;
    private WaitForSeconds IOKJIAJMDCA;
    private bool APHKNKIECDM;
    private UIButton LBIAMCLLEON;
    private UIButton OMLOBPPLGMG;
    private UIPlayTween GLIIBGMOIIL;
    private UIWidget GLIIFJDJKKO;
    private GameObject BOJEDACNLGE;
    private UIPlayTween FKPLDNJLMAM;
    private UIScrollView AIIJBKIKADN;
    private UIGrid KNLGJKILICE;
    private List<UI_Char_Enchant_MatSlot> GLGNCJHJBIF;
    private UILabel HEMEIBEPEJP;

    public struct Stat
    {
        public Dictionary<GameDefine.ECHAR_STAT_TYPE, UILabel> mDicStats;
        public UILabel mLbEnchantLv;
    }

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public UISpriteAnimation[] mSas;
    }

    public void OffSlotActivation()
    {
        int iVar1;
        UI_Char_Enchant_MatSlot pUVar2;
        GameObject pGVar3;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.GLGNCJHJBIF.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            pUVar2 = this.GLGNCJHJBIF[index];
            pUVar2.SetActivation(false);
            pUVar2 = this.GLGNCJHJBIF[index];
            pUVar2.Clear();
            index = (index) + (1);
        }
        this.SetStats(this.GPMJFCPNEFK, this.FHKHNNOKAMK.mEnchant_level);
        this.SetNextInfo();
        pGVar3 = this.LBIAMCLLEON.gameObject;
        pGVar3.SetActive(true);
        pGVar3 = this.AIIJBKIKADN.gameObject;
        pGVar3.SetActive(false);
        pGVar3 = this.HEMEIBEPEJP.gameObject;
        pGVar3.SetActive(false);
        this.GLIIBGMOIIL.Play(false);
        return;
    }

    public UI_Char_Enchant()
    {
        List<GameObject> this_00;
        WaitForSeconds pWVar1;

        this.KBBGLIBIACA = "9FF21E";
        this.KODAMLLJOJH = "FFFFFF";
        this.BHGAEKJMIKJ = 1.2f;
        this.GGCJILFHJNK = 0x1e;
        this_00 = new();
        this.DOHBAIDNADP = this_00;
        pWVar1 = new(1.0f);
        this.MIENEHMGNBB = pWVar1;
        pWVar1 = new(0.2f);
        this.DBLNJBIJAJA = pWVar1;
        pWVar1 = new(0.3f);
        this.IOKJIAJMDCA = pWVar1;
    }

    public void Update()
    {
        bool bVar1;

        if ((this.APHKNKIECDM) != (false))
        {
            bVar1 = UtilityClass.GetMouseButtonDown();
            if (bVar1)
            {
                this.APHKNKIECDM = false;
                Time.timeScale = 100.0f;
                return;
            }
        }
        return;
    }

    public new void OnDestroy()
    {
        bool bVar1;
        GameObject obj;
        UI_Char_Enchant_List_Char x;

        x = this.OKJNIBNOIEH;
        bVar1 = x != null;
        if (bVar1)
        {
            obj = this.OKJNIBNOIEH.gameObject;
            GameObject.DestroyImmediate(obj);
            return;
        }
        return;
    }

    public override void Awake()
    {
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UILabel pUVar4;
        UILabel pUVar5;
        Dictionary<ECHAR_STAT_TYPE, UILabel> pDVar6;
        TableManager pTVar7;
        string pSVar8;
        List<GameObject> pLVar11;
        LoadingTimeProfiler pLVar12;
        object[] pGVar13;
        UIManager this_01;
        UI_Char_Enchant_List_Char this_02;
        UI_Char_Enchant_MatSlot[] DMIDJLJMOJJ;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/materials/Btn_Slot1/Item/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/materials/Btn_Slot2/Item/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/materials/Btn_Slot3/Item/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/materials/Btn_Slot4/Item/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/materials/Btn_Slot5/Item/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot/Common_CharacterInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot/Frame_Legend");
        pGVar3 = pTVar2.gameObject;
        this.BOJEDACNLGE = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Exp/Gauge");
        var pUVar4_pb = pTVar2.GetComponent<UIProgressBar>();
        this.MEIACEDBGEO = pUVar4_pb;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Exp/Label_per");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.BCNEHLGKABM = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Label_Cost");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Exp/Label_data_Next/Label_data");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.GPMJFCPNEFK.mLbEnchantLv = pUVar5;
        pDVar6 = new();
        this.GPMJFCPNEFK.mDicStats = pDVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat1/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.ATTACK, pUVar4);
        pDVar6 = this.GPMJFCPNEFK.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat2/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.DEFENSE, pUVar4);
        pDVar6 = this.GPMJFCPNEFK.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat3/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.COOP_ATTACK, pUVar4);
        pDVar6 = this.GPMJFCPNEFK.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat4/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.HP, pUVar4);
        pDVar6 = this.GPMJFCPNEFK.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat5/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.CRITICAL_HIT, pUVar4);
        pDVar6 = this.GPMJFCPNEFK.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat6/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, pUVar4);
        pDVar6 = this.GPMJFCPNEFK.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat7/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.SPELL_HIT, pUVar4);
        pDVar6 = this.GPMJFCPNEFK.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat8/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.SPELL_RESISTANCE, pUVar4);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Exp/Label_data_Next");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.CJEEPMNKMMN.mLbEnchantLv = pUVar5;
        pDVar6 = new();
        this.CJEEPMNKMMN.mDicStats = pDVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat1/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.ATTACK, pUVar4);
        pDVar6 = this.CJEEPMNKMMN.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat2/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.DEFENSE, pUVar4);
        pDVar6 = this.CJEEPMNKMMN.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat3/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.COOP_ATTACK, pUVar4);
        pDVar6 = this.CJEEPMNKMMN.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat4/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.HP, pUVar4);
        pDVar6 = this.CJEEPMNKMMN.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat5/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.CRITICAL_HIT, pUVar4);
        pDVar6 = this.CJEEPMNKMMN.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat6/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, pUVar4);
        pDVar6 = this.CJEEPMNKMMN.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat7/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.SPELL_HIT, pUVar4);
        pDVar6 = this.CJEEPMNKMMN.mDicStats;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat8/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pDVar6.Add(ECHAR_STAT_TYPE.SPELL_RESISTANCE, pUVar4);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat1");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1001");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat2");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1002");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat3");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1003");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat4");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1004");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat5");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1005");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat6");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1006");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat7");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1007");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat8");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common1008");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Enchant");
        var pUVar4_bt = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4_bt.onClick, ClickEnchant);
        pTVar2 = pUVar4_bt.transform;
        pTVar2 = pTVar2.Find("Label_Enchant");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("equipment03");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Exp/Btn_guide");
        pUVar4_bt = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4_bt.onClick, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x271c8, false, null);
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Exp/Label_data_Enchant Complete");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.FKPECNLGAGK = pUVar5;
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("guardianmanage_0255");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Exp/Label_data_Enchant Complete/Label_data_Skill");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.KPIMPMHELBO = pUVar5;
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("guardianmanage_0256");
        pUVar5.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Exp/Label_data_Enchant Complete/Label_data_Skill_Complete");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.EINJCOLMKIC = pUVar5;
        pTVar7 = TableManager.Instance;
        var pMVar10 = pTVar7.GetDescription("guardianmanage_0241");
        pUVar5.text = pMVar10;
        this.InitEffects();
        this.InitOpenBt();
        this.InitBundle();
        pLVar11 = this.InitHideUis();
        this.DOHBAIDNADP = pLVar11;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Complete");
        pGVar3 = pTVar2.gameObject;
        this.OLINPGCFILG = pGVar3;
        pTVar2 = pGVar3.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("equip_level_up_05");
        pUVar5.text = pSVar8;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_material/Slot_Fx");
        var pUVar4_tw = pTVar2.GetComponent<UIPlayTween>();
        this.FKPLDNJLMAM = pUVar4_tw;
        pGVar3 = pUVar4_tw.gameObject;
        pMVar10 = null;
        pGVar3.SetActive(false);
        this.InitMatSlots();
        pLVar12 = LoadingTimeProfiler.Instance;
        pGVar13 = Array.Empty<object>();
        pSVar8 = UtilityClass.StrFormat("UI_Char_Enchant_List_Char Create", pGVar13);
        pLVar12.ProfilingLoad(pSVar8);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant_List_Char) as UI_Char_Enchant_List_Char;
        this.OKJNIBNOIEH = this_02;
        DMIDJLJMOJJ = this.GLGNCJHJBIF.ToArray();
        this_02.Init(DMIDJLJMOJJ, SetNextInfo, SetLastPosition);
        pTVar2 = this.OKJNIBNOIEH.transform;
        if ((pTVar2) != (null))
        {
            pTVar2.parent = this.LOOBBJGDEEF;
            pGVar3 = this.OKJNIBNOIEH.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pLVar12 = LoadingTimeProfiler.Instance;
            pGVar13 = Array.Empty<object>();
            pSVar8 = UtilityClass.StrFormat("UI_Char_Enchant_List_Char Create", pGVar13);
            if ((pLVar12) != (null))
            {
                pLVar12.ProfilingLoad(pSVar8);
                return;
            }
        }
    }

    public void InitMatSlots()
    {
        int iVar1;
        Transform pTVar2;
        UIScrollView this_00;
        UIGrid pUVar3;
        List<UI_Char_Enchant_MatSlot> this_01;
        GameObject pGVar4;
        UI_Char_Enchant_MatSlot original;
        UI_Char_Enchant_MatSlot item;
        Transform pTVar5;
        UI_Char_Enchant_MatSlot this_02;
        UILabel this_04;
        int iVar6;
        Vector2 v;
        Vector3 value;

        pTVar2 = this.LOOBBJGDEEF.Find("Group_material/Scroll View");
        this_00 = pTVar2.GetComponent<UIScrollView>();
        this.AIIJBKIKADN = this_00;
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.Find("Grid");
        pUVar3 = pTVar2.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar3;
        this_01 = new();
        this.GLGNCJHJBIF = this_01;
        pTVar2 = this.AIIJBKIKADN.transform;
        pTVar2 = pTVar2.Find("Grid/Btn_Slot");
        pGVar4 = pTVar2.gameObject;
        original = pGVar4.AddComponent<UI_Char_Enchant_MatSlot>();
        this.GLGNCJHJBIF.Add(original);
        if ((1) < (this.GGCJILFHJNK))
        {
            iVar6 = 1;
            do
            {
                item = Instantiate<UI_Char_Enchant_MatSlot>(original);
                pTVar2 = item.transform;
                pTVar5 = original.transform;
                pTVar5 = pTVar5.parent;
                pTVar2.parent = pTVar5;
                pTVar2 = item.transform;
                v = Vector2.one;
                value = v;
                pTVar2.localScale = value;
                this.GLGNCJHJBIF.Add(item);
                iVar6 = (iVar6) + (1);
            } while ((iVar6) < (this.GGCJILFHJNK));
        }
        iVar6 = 0;
        while (true)
        {
            iVar1 = this.GLGNCJHJBIF.Count;
            if ((iVar1) <= (iVar6))
            {
                break;
            }
            this_02 = this.GLGNCJHJBIF[iVar6];
            this_02.Init(null, this.SetNextInfo);
            iVar6 = (iVar6) + (1);
        }
        pGVar4 = this.AIIJBKIKADN.gameObject;
        pGVar4.SetActive(false);
        pTVar2 = this.LOOBBJGDEEF.Find("Group_material/Label_Count");
        this_04 = pTVar2.GetComponent<UILabel>();
        this.HEMEIBEPEJP = this_04;
        pGVar4 = this_04.gameObject;
        pGVar4.SetActive(false);
        return;
    }

    public List<GameObject> InitHideUis()
    {
        List<GameObject> this_00;
        Transform pTVar1;
        GameObject item;

        this_00 = new();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost");
        item = pTVar1.gameObject;
        this_00.Add(item);
        return this_00;
    }

    public void InitBundle()
    {
        Transform pTVar1;
        UIButton this_00;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        UIPlayTween this_04;
        UITweener[] pUVar2;
        UIWidget pUVar4;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar5;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/UI_Char_Enchant_Btn_Enchant_Bundle");
        this_00 = pTVar1.GetComponent<UIButton>();
        this.OMLOBPPLGMG = this_00;
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("Label_Awaken");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("guardianmanage_0268");
        this_01.text = LNENGBAHBKI;
        GKMEFHBPPKM = this.OMLOBPPLGMG.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;
            UI_Char_Enchant_Bundle this_01;
            CharacterObj GStack_1b0;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant_Bundle) as UI_Char_Enchant_Bundle;
            var auStack_f0 = this.FHKHNNOKAMK;
            GStack_1b0 = auStack_f0;
            this_01.Init(GStack_1b0);
            return;
        });
        this_04 = this.OMLOBPPLGMG.GetComponent<UIPlayTween>();
        this.GLIIBGMOIIL = this_04;
        pUVar2 = this_04.GetComponentsInChildren<UITweener>();
        uVar5 = 0;
        while (true)
        {
            if ((pUVar2.Length) <= (uVar5))
            {
                break;
            }
            pUVar2[uVar5].enabled = false;
            uVar5 = (uVar5) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material");
        pUVar4 = pTVar1.GetComponent<UIWidget>();
        this.GLIIFJDJKKO = pUVar4;
        return;
    }

    public void InitOpenBt()
    {
        Transform pTVar1;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Btn_Slot_Open");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.LBIAMCLLEON = pUVar2;
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickOpen);
        return;
    }

    public void InitEffects()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        UITweener[] pSVar3;
        GameObject pGVar4;
        UISpriteAnimation[] pUVar5;
        UIPlayTween pUVar7;
        int uVar8;
        long lVar9;

        this.CONNMJNGAJE.mPt = null;
        this.CONNMJNGAJE.mSas = null;
        this.CONNMJNGAJE.mPss = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Enchant Fx/Group_Gauge Fx");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.CONNMJNGAJE.mPt = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Enchant Fx/Group_Gauge Fx");
        var pSVar3_1 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        pUVar7 = this.CONNMJNGAJE.mPt;
        this.CONNMJNGAJE.mPss = pSVar3_1;
        pSVar3 = pUVar7.GetComponentsInChildren<UITweener>(true);
        uVar8 = 0;
        while (true)
        {
            if ((pSVar3.Length) <= (uVar8))
            {
                break;
            }
            lVar9 = uVar8;
            uVar8 = (uVar8) + (1);
            pSVar3[lVar9].ignoreTimeScale = false;
        }
        pUVar7 = this.CONNMJNGAJE.mPt;
        pGVar4 = pUVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        this.AAKPFPHIIKF.mPt = null;
        this.AAKPFPHIIKF.mSas = null;
        this.AAKPFPHIIKF.mPss = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Enchant Fx/Group_Info Fx");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.AAKPFPHIIKF.mPt = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Enchant Fx/Group_Info Fx");
        pSVar3_1 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        this.AAKPFPHIIKF.mPss = pSVar3_1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Enchant Fx/Group_Info Fx");
        pUVar5 = pTVar1.GetComponentsInChildren<UISpriteAnimation>(true);
        pUVar7 = this.AAKPFPHIIKF.mPt;
        this.AAKPFPHIIKF.mSas = pUVar5;
        pSVar3 = pUVar7.GetComponentsInChildren<UITweener>(true);
        uVar8 = 0;
        while (true)
        {
            if ((pSVar3.Length) <= (uVar8))
            {
                pUVar7 = this.AAKPFPHIIKF.mPt;
                pGVar4 = pUVar7.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
                return;
            }
            lVar9 = uVar8;
            if ((pSVar3[lVar9]) == (null))
            {
                break;
            }
            uVar8 = (uVar8) + (1);
            pSVar3[lVar9].ignoreTimeScale = false;
        }
    }

    public void ClickEnchant()
    {
        int LHKPECKFEBM;
        bool bVar1;
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        CommonMessageBox pCVar5;
        string pSVar6;
        GameObject this_00;
        CharacterObj[] pGVar7;
        UserInfo pUVar8;
        string pSVar12;
        int uVar14;
        EquipmentCostumeStr GStack_88;

        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("CharEnchant");
        if (bVar1)
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar6 = pTVar4.GetDescription("common_msg0052");
        }
        else
        {
            this_00 = this.AIIJBKIKADN.gameObject;
            bVar1 = this_00.activeSelf;
            if (!(bVar1))
            {
                this.ClickOpen();
                return;
            }
            pGVar7 = this.GetMatsToArray();
            if ((pGVar7.Length) != (0))
            {
                pUVar8 = UserInfo.Instance;
                iVar2 = pUVar8.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
                iVar3 = this.GetPrice();
                if ((iVar3) <= (iVar2))
                {
                    pUVar8 = UserInfo.Instance;
                    iVar2 = pUVar8.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
                    iVar3 = this.GetPrice();
                    if ((iVar3) <= (iVar2))
                    {
                        pGVar7 = this.GetMatsToArray();
                        uVar14 = 0;
                        do
                        {
                            if ((pGVar7.Length) <= (uVar14))
                            {
                                this.InnerClickEnchant();
                                return;
                            }
                            pUVar8 = UserInfo.Instance;
                            LHKPECKFEBM = pGVar7[uVar14].mUID;
                            GStack_88 = pUVar8.GetEquipCostumeStr(LHKPECKFEBM);
                            uVar14 = (uVar14) + (1);
                        } while ((GStack_88.mTableID) < (1));
                        pCVar5 = CommonMessageBox.Instance;
                        pTVar4 = TableManager.Instance;
                        pSVar6 = pTVar4.GetDescription("guardianmanage_0263");
                        pSVar12 = String.Empty;
                        pCVar5.ShowYesNo(pSVar6, pSVar12, pSVar12, (IHDIMAPMCNH) =>
                        {
                            if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
                            {
                                this.InnerClickEnchant();
                                return;
                            }
                            return;
                        });
                    }
                    return;
                }
                pTVar4 = TableManager.Instance;
                pSVar6 = pTVar4.GetDescription("common_msg0009");
                pCVar5 = CommonMessageBox.Instance;
                pSVar12 = string.Empty;
                pCVar5.ShowYesNo(pSVar6, pSVar12, pSVar12, (HPKAGJKGDMC) =>
                {
                    UIManager this_00;
                    UI_Shop this_01;
                    if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                    {
                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                        this_01.Init(UI_Shop.TabType.ChargeGoods, false);
                        this_01.SetFocus(1.0f);
                        return;
                    }
                    return;
                });
                return;
            }
            pTVar4 = TableManager.Instance;
            pSVar6 = pTVar4.GetDescription("guardianmanage_0113");
            pCVar5 = CommonMessageBox.Instance;
        }
        pCVar5.ShowOk(pSVar6, string.Empty, string.Empty, null);
        return;
    }

    public void SetLastPosition(int IDMNGAEOCBB)
    {
        int index;
        Vector3 b;
        bool bVar1;
        int iVar2;
        UI_Char_Enchant_MatSlot pDVar3;
        GameObject pGVar4;
        Transform this_00;
        UIScrollView pUVar5;
        UIGrid pUVar6;
        Vector3 VVar7;
        Vector3 other;
        Vector3 VStack_60;

        if (((2) < (IDMNGAEOCBB)) && this.GetLastSlotIndex() == IDMNGAEOCBB)
        {
            iVar2 = this.GLGNCJHJBIF.Count;
            index = (IDMNGAEOCBB) + (1);
            if ((index) < (iVar2))
            {
                pDVar3 = this.GLGNCJHJBIF[index];
                pGVar4 = pDVar3.gameObject;
                bVar1 = pGVar4.activeSelf;
                if (!(bVar1))
                {
                    pDVar3 = this.GLGNCJHJBIF[index];
                    pGVar4 = pDVar3.gameObject;
                    pGVar4.SetActive(true);
                    this_00 = this.KNLGJKILICE.transform;
                    VVar7 = this_00.localPosition;
                    other.x = this.KNLGJKILICE.cellWidth;
                    VStack_60 = new(other.x, 0, 0);
                    b.z = VStack_60.z;
                    b.x = VStack_60.x;
                    b.y = VStack_60.y;
                    VVar7 = VVar7 - b;
                    this_00.localPosition = VVar7;
                }
            }
            pUVar6 = this.KNLGJKILICE;
            pUVar6.Reposition();
            pUVar5 = this.AIIJBKIKADN;
            pUVar5.SetDragAmount(1.0f, 0, false);
        }
        return;
    }

    public void SetNextInfo()
    {
        ELEGEND_CHAR_TYPE FAPCMDDKEON;
        bool bVar4;
        int iVar5;
        TableManager pTVar6;
        string pSVar7;
        bool uVar8;
        UnityEngine.Component pCVar9;
        GameObject pGVar10;
        GameObject pDVar11;
        UIWidget pUVar13;
        UIProgressBar this_00;
        UILabel pUVar14;
        Dictionary<ECHAR_STAT_TYPE, UILabel> pDVar15;
        int iVar16;
        UI_Char_Enchant_List_Char this_01;

        pTVar6 = TableManager.Instance;
        var local_1a0 = pTVar6.GetCharacterTable(this.FHKHNNOKAMK.mID);
        FAPCMDDKEON = local_1a0.mLegendType;
        var bVar3 = local_1a0.mGrade;
        var bVar2 = local_1a0.mBorn_grade;
        if ((this.FHKHNNOKAMK.mEnchant_level) == (5))
        {
            this.MEIACEDBGEO.value = 1.0f;
            pUVar14 = this.BCNEHLGKABM;
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("common0024");
            pUVar14.text = pSVar7;
            pDVar15 = this.CJEEPMNKMMN.mDicStats;
            var local_1a0_1 = pDVar15.GetEnumerator();
            var local_a0 = local_1a0_1;
            uVar8 = local_a0.MoveNext();
            while (uVar8)
            {
                var local_b0 = local_a0.Current;
                pCVar9 = local_b0.Value;
                pGVar10 = pCVar9.gameObject;
                UtilityClass.SetActiveSafe(pGVar10, false);
                uVar8 = local_a0.MoveNext();
            }
            pUVar14 = this.CJEEPMNKMMN.mLbEnchantLv;
            pGVar10 = pUVar14.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, false);
            this.SetPrice();
            this.SetCount_Selected();
            pGVar10 = this.FKPECNLGAGK.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, true);
            var GStack_260 = this.FHKHNNOKAMK;
            bVar4 = UIUtilityClass.IsMaxSkillLv(GStack_260);
            pGVar10 = this.EINJCOLMKIC.gameObject;
            if (bVar4)
            {
                UtilityClass.SetActiveSafe(pGVar10, true);
                pGVar10 = this.KPIMPMHELBO.gameObject;
                UtilityClass.SetActiveSafe(pGVar10, false);
                iVar16 = 0;
                while (true)
                {
                    iVar5 = this.DOHBAIDNADP.Count;
                    if ((iVar5) <= (iVar16))
                    {
                        break;
                    }
                    pDVar11 = this.DOHBAIDNADP[iVar16];
                    UtilityClass.SetActiveSafe(pDVar11, false);
                    iVar16 = (iVar16) + (1);
                }
                pGVar10 = this.OLINPGCFILG;
                UtilityClass.SetActiveSafe(pGVar10, true);
                pUVar13 = this.GLIIFJDJKKO;
                pUVar13.alpha = 0;
                this.HideMatList();
                this.OKJNIBNOIEH.UpdateContents();
                return;
            }
            UtilityClass.SetActiveSafe(pGVar10, false);
            pGVar10 = this.KPIMPMHELBO.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, true);
            iVar16 = 0;
            while (true)
            {
                iVar5 = this.DOHBAIDNADP.Count;
                if ((iVar5) <= (iVar16))
                {
                    break;
                }
                pDVar11 = this.DOHBAIDNADP[iVar16];
                UtilityClass.SetActiveSafe(pDVar11, true);
                iVar16 = (iVar16) + (1);
            }
        }
        else
        {
            int local_68 = 0;
            int local_68_4 = 0;
            iVar16 = local_1a0.mAttackRangeTableID;
            this_01 = this.OKJNIBNOIEH;
            var GStack_320 = this.FHKHNNOKAMK;
            this_01.GetNextEnchant_RemainExp(GStack_320, ref local_68_4, ref local_68);
            pTVar6 = TableManager.Instance;
            var local_3a0 = pTVar6.GetCharGradeTable(bVar2, bVar3, iVar16, FAPCMDDKEON);
            this_00 = this.MEIACEDBGEO;
            if ((this.FHKHNNOKAMK.mEnchant_level) < (local_68_4))
            {
                this_00.value = 1.0f;
            }
            else
            {
                this_00.value = (local_68) / ((float)local_3a0.mEnchant_total_exp);
            }
            pUVar14 = this.BCNEHLGKABM;
            pSVar7 = UtilityClass.StrFormat("{0:F2}%", (((local_68) / ((float)local_3a0.mEnchant_total_exp)) + ((local_68_4) - (this.FHKHNNOKAMK.mEnchant_level))) * (100.0f));
            pUVar14.text = pSVar7;
            pUVar14 = this.CJEEPMNKMMN.mLbEnchantLv;
            this.SetStats(this.CJEEPMNKMMN, local_68_4);
            this.SetStatColor(local_68_4);
            this.SetPrice();
            this.SetCount_Selected();
            pDVar15 = this.CJEEPMNKMMN.mDicStats;
            var local_1a0_1 = pDVar15.GetEnumerator();
            var local_e0 = local_1a0_1;
            uVar8 = local_e0.MoveNext();
            while (uVar8)
            {
                var local_b0 = local_e0.Current;
                pCVar9 = local_b0.Value;
                pGVar10 = pCVar9.gameObject;
                UtilityClass.SetActiveSafe(pGVar10, true);
                uVar8 = local_e0.MoveNext();
            }
            pUVar14 = this.CJEEPMNKMMN.mLbEnchantLv;
            pGVar10 = pUVar14.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, true);
            pGVar10 = this.FKPECNLGAGK.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, false);
            iVar16 = 0;
            while (true)
            {
                iVar5 = this.DOHBAIDNADP.Count;
                if ((iVar5) <= (iVar16))
                {
                    break;
                }
                pDVar11 = this.DOHBAIDNADP[iVar16];
                UtilityClass.SetActiveSafe(pDVar11, true);
                iVar16 = (iVar16) + (1);
            }
        }
        pGVar10 = this.OLINPGCFILG;
        UtilityClass.SetActiveSafe(pGVar10, false);
        pUVar13 = this.GLIIFJDJKKO;
        pUVar13.alpha = 1;
        this.OKJNIBNOIEH.UpdateContents();
        return;
    }

    public void ClickOpen()
    {
        GameObject pGVar1;

        pGVar1 = this.LBIAMCLLEON.gameObject;
        pGVar1.SetActive(false);
        pGVar1 = this.AIIJBKIKADN.gameObject;
        pGVar1.SetActive(true);
        pGVar1 = this.HEMEIBEPEJP.gameObject;
        pGVar1.SetActive(true);
        this.ShowSelectedMatList();
        this.SetDefaultPos_SelectedSlot();
        this.GLIIBGMOIIL.Play(true);
        return;
    }

    public int GetLastSlotIndex()
    {
        int index;
        UI_Char_Enchant_MatSlot this_00;
        bool uVar3;

        index = this.GLGNCJHJBIF.Count;
        while (true)
        {
            index = (index) + (-(1));
            if ((index) < (0))
            {
                return 0;
            }
            this_00 = this.GLGNCJHJBIF[index];
            var GStack_1d0 = this_00.mCharObj;
            var auStack_110 = GStack_1d0;
            uVar3 = auStack_110.Equals(new CharacterObj());
            if (!uVar3)
            {
                return index;
            }
        }
    }

    public CharacterObj[] GetMatsToArray()
    {
        bool bVar1;
        int iVar2;
        List<CharacterObj> this_00;
        UI_Char_Enchant_MatSlot pUVar3;
        CharacterObj[] pGVar4;
        int index;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        this_00 = new();
        index = 0;
        while (true)
        {
            iVar2 = this.GLGNCJHJBIF.Count;
            if ((iVar2) <= (index))
            {
                pGVar4 = this_00.ToArray();
                return pGVar4;
            }
            pUVar3 = this.GLGNCJHJBIF[index];
            if ((pUVar3) == (null))
            {
                break;
            }
            GStack_110 = pUVar3.mCharObj;
            GStack_1d0 = GStack_110;
            bVar1 = this.IsEmptyCharObj(GStack_1d0);
            if (!(bVar1))
            {
                pUVar3 = this.GLGNCJHJBIF[index];
                GStack_290 = pUVar3.mCharObj;
                GStack_110 = GStack_290;
                this_00.Add(GStack_110);
            }
            index = (index) + (1);
        }
        return null;
    }

    public int GetPrice()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        UI_Char_Enchant_MatSlot this_00;
        int iVar5;
        int index;
        CharacterObj GStack_250;
        CharGradeTable GStack_d0;

        pTVar4 = TableManager.Instance;
        var auStack_190 = pTVar4.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar4 = TableManager.Instance;
        GStack_d0 = pTVar4.GetCharGradeTable(auStack_190.mBorn_grade, auStack_190.mGrade, auStack_190.mAttackRangeTableID, auStack_190.mLegendType);
        index = 0;
        iVar5 = 0;
        while (true)
        {
            iVar3 = this.GLGNCJHJBIF.Count;
            if ((iVar3) <= (index))
            {
                return iVar5;
            }
            this_00 = this.GLGNCJHJBIF[index];
            if ((this_00) == (null))
            {
                break;
            }
            var auStack_190_1 = this_00.mCharObj;
            GStack_250 = auStack_190_1;
            bVar2 = this.IsEmptyCharObj(GStack_250);
            iVar1 = 0;
            if (!(bVar2))
            {
                iVar1 = GStack_d0.mEnchant_gold_price;
            }
            iVar5 = (iVar1) + (iVar5);
            index = (index) + (1);
        }
        return 0;
    }

    public void HideMatList()
    {
        this.OKJNIBNOIEH.Hide();
        return;
    }

    public void InnerClickEnchant()
    {
        int iVar1;
        bool bVar2;
        TableManager pTVar3;
        string pSVar5;
        CommonMessageBox this_01;
        string AACDGMKJPIM;

        iVar1 = this.FHKHNNOKAMK.mEnchant_level;
        if ((iVar1) < (5))
        {
            pTVar3 = TableManager.Instance;
            var pOVar4 = pTVar3.GetDescription("guardianmanage_0040");
            var str0 = pOVar4;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("guardianmanage_0042");
            var str1 = pSVar5;
            bVar2 = this.IsOverGradeInMats();
            if (!(bVar2))
            {
                pOVar4 = str0;
                pSVar5 = str1;
                bVar2 = this.IsEquipItemMats();
                this.SendEnchant_1(pOVar4, pSVar5, bVar2);
                return;
            }
            this_01 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("guardianmanage_0262");
            AACDGMKJPIM = String.Empty;
            this_01.ShowYesNo(pSVar5, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
            {
                bool FAIGHOOBEDC;
                string CMKHKALAPOC;
                string IMFGPNKLODN;
                if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                IMFGPNKLODN = str1;
                CMKHKALAPOC = str0;
                FAIGHOOBEDC = this.IsEquipItemMats();
                this.SendEnchant_1(CMKHKALAPOC, IMFGPNKLODN, FAIGHOOBEDC);
                return;
            });
            return;
        }
        else
        {
            if ((iVar1) != (5))
            {
                return;
            }
            pTVar3 = TableManager.Instance;
            var pOVar4 = pTVar3.GetDescription("guardianmanage_0041");
            var str0 = pOVar4;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("guardianmanage_0042");
            var str1 = pSVar5;
            bVar2 = this.IsOverGradeInMats();
            if (!(bVar2))
            {
                pOVar4 = str0;
                pSVar5 = str1;
                bVar2 = this.IsEquipItemMats();
                this.SendEnchant_1(pOVar4, pSVar5, bVar2);
                return;
            }
            this_01 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("guardianmanage_0262");
            AACDGMKJPIM = String.Empty;
            this_01.ShowYesNo(pSVar5, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
            {
                bool FAIGHOOBEDC;
                string CMKHKALAPOC;
                string IMFGPNKLODN;
                if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                IMFGPNKLODN = str1;
                CMKHKALAPOC = str0;
                FAIGHOOBEDC = this.IsEquipItemMats();
                this.SendEnchant_1(CMKHKALAPOC, IMFGPNKLODN, FAIGHOOBEDC);
                return;
            });
            return;
        }
    }

    public void SetCount_Selected()
    {
        bool bVar1;
        int iVar2;
        UI_Char_Enchant_MatSlot this_00;
        string LNENGBAHBKI;
        int index;
        UILabel this_02;
        int iVar3;
        CharacterObj GStack_1d0;
        CharacterObj local_110;
        int local_44;

        index = 0;
        iVar3 = 0;
        while (true)
        {
            iVar2 = this.GLGNCJHJBIF.Count;
            if ((iVar2) <= (index))
            {
                this_02 = this.HEMEIBEPEJP;
                local_44 = this.GGCJILFHJNK;
                LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", iVar3, local_44);
                this_02.text = LNENGBAHBKI;
                return;
            }
            this_00 = this.GLGNCJHJBIF[index];
            if ((this_00) == (null))
            {
                break;
            }
            local_110 = this_00.mCharObj;
            GStack_1d0 = local_110;
            bVar1 = this.IsEmptyCharObj(GStack_1d0);
            iVar3 = (iVar3) + (!bVar1 ? 1 : 0);
            index = (index) + (1);
        }
    }

    public void SetPrice()
    {
        string LNENGBAHBKI;
        UILabel this_00;
        int local_24;

        this_00 = this.PMMGHCAMOFN;
        local_24 = this.GetPrice();
        LNENGBAHBKI = Inlined.FUN_024e6208(local_24, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetStatColor(int KPKDBPGBMGJ)
    {
        int iVar1;
        UILabel pUVar2;
        Dictionary<ECHAR_STAT_TYPE, UILabel> pDVar3;
        ObscuredInt value;

        iVar1 = this.FHKHNNOKAMK.mID;
        var local_100 = UtilityClass.GetStat_Enchant_For_UI(iVar1, KPKDBPGBMGJ);
        this.SetColor(this.CJEEPMNKMMN.mLbEnchantLv, (KPKDBPGBMGJ) - (this.FHKHNNOKAMK.mEnchant_level));
        pDVar3 = this.CJEEPMNKMMN.mDicStats;
        pUVar2 = pDVar3[ECHAR_STAT_TYPE.ATTACK];
        iVar1 = (local_100.mAttackValue);
        this.SetColor(pUVar2, iVar1);
        pDVar3 = this.CJEEPMNKMMN.mDicStats;
        pUVar2 = pDVar3[ECHAR_STAT_TYPE.DEFENSE];
        iVar1 = (local_100.mDefenseValue);
        this.SetColor(pUVar2, iVar1);
        pDVar3 = this.CJEEPMNKMMN.mDicStats;
        pUVar2 = pDVar3[ECHAR_STAT_TYPE.COOP_ATTACK];
        iVar1 = (local_100.mCoopAttackValue);
        this.SetColor(pUVar2, iVar1);
        pDVar3 = this.CJEEPMNKMMN.mDicStats;
        pUVar2 = pDVar3[ECHAR_STAT_TYPE.HP];
        value = local_100.mHPValue;
        iVar1 = (value);
        this.SetColor(pUVar2, iVar1);
        pDVar3 = this.CJEEPMNKMMN.mDicStats;
        pUVar2 = pDVar3[ECHAR_STAT_TYPE.CRITICAL_HIT];
        value = local_100.mCriticalRate;
        iVar1 = (value);
        this.SetColor(pUVar2, iVar1);
        pDVar3 = this.CJEEPMNKMMN.mDicStats;
        pUVar2 = pDVar3[ECHAR_STAT_TYPE.CRITICAL_DAMAGE];
        value = local_100.mCriticalDamageRate;
        iVar1 = (value);
        this.SetColor(pUVar2, iVar1);
        pDVar3 = this.CJEEPMNKMMN.mDicStats;
        pUVar2 = pDVar3[ECHAR_STAT_TYPE.SPELL_HIT];
        value = local_100.mSpellHitRate;
        iVar1 = (value);
        this.SetColor(pUVar2, iVar1);
        pDVar3 = this.CJEEPMNKMMN.mDicStats;
        pUVar2 = pDVar3[ECHAR_STAT_TYPE.SPELL_RESISTANCE];
        value = local_100.mSpellResistanceRate;
        iVar1 = (value);
        this.SetColor(pUVar2, iVar1);
        return;
    }

    public void SetStats(Stat MANPOHAALAB, int LCJDFEAGDEO)
    {
        int uVar1;
        string LNENGBAHBKI;

        int local_64;
        local_64 = LCJDFEAGDEO;
        LNENGBAHBKI = UtilityClass.StrFormat("+{0}", local_64);
        MANPOHAALAB.mLbEnchantLv.text = LNENGBAHBKI;
        var local_108 = UtilityClass.GetStat_Normal(this.FHKHNNOKAMK.mID, this.FHKHNNOKAMK.mLevel, LCJDFEAGDEO, this.FHKHNNOKAMK.mUltimate_transcendence_level);
        uVar1 = (local_108.mAttackValue);
        this.SetStat(MANPOHAALAB, ECHAR_STAT_TYPE.ATTACK, uVar1);
        uVar1 = (local_108.mDefenseValue);
        this.SetStat(MANPOHAALAB, ECHAR_STAT_TYPE.DEFENSE, uVar1);
        uVar1 = (local_108.mCoopAttackValue);
        this.SetStat(MANPOHAALAB, ECHAR_STAT_TYPE.COOP_ATTACK, uVar1);
        uVar1 = (local_108.mHPValue);
        this.SetStat(MANPOHAALAB, ECHAR_STAT_TYPE.HP, uVar1);
        uVar1 = (local_108.mCriticalRate);
        this.SetStat(MANPOHAALAB, ECHAR_STAT_TYPE.CRITICAL_HIT, uVar1);
        uVar1 = (local_108.mCriticalDamageRate);
        this.SetStat(MANPOHAALAB, ECHAR_STAT_TYPE.CRITICAL_DAMAGE, uVar1);
        uVar1 = (local_108.mSpellHitRate);
        this.SetStat(MANPOHAALAB, ECHAR_STAT_TYPE.SPELL_HIT, uVar1);
        uVar1 = (local_108.mSpellResistanceRate);
        this.SetStat(MANPOHAALAB, ECHAR_STAT_TYPE.SPELL_RESISTANCE, uVar1);
        return;
    }

    public bool IsEmptyCharObj(CharacterObj EANLOPNHBIE)
    {
        var bVar1 = EANLOPNHBIE.Equals(new CharacterObj());
        return bVar1;
    }

    public bool IsEquipItemMats()
    {
        int iVar1;
        CharacterObj[] pGVar2;
        UserInfo this_00;
        List<EquipmentObj> this_01;
        int uVar4;

        pGVar2 = this.GetMatsToArray();
        uVar4 = 0;
        while (true)
        {
            if ((pGVar2.Length) <= (uVar4))
            {
                return false;
            }
            this_00 = UserInfo.Instance;
            this_01 = this_00.GetInstalledEquips(pGVar2[uVar4].mUID);
            if ((this_01) == (null))
            {
                break;
            }
            iVar1 = this_01.Count;
            uVar4 = (uVar4) + (1);
            if ((0) < (iVar1))
            {
                return true;
            }
        }
        return false;
    }

    public bool IsOverGradeInMats()
    {
        CharacterObj[] pGVar1;
        TableManager this_00;
        int uVar3;
        CharacterTableStr GStack_108;

        pGVar1 = this.GetMatsToArray();
        uVar3 = 0;
        do
        {
            if ((pGVar1.Length) <= (uVar3))
            {
                return false;
            }
            this_00 = TableManager.Instance;
            GStack_108 = this_00.GetCharacterTable(pGVar1[uVar3].mID);
            uVar3 = (uVar3) + (1);
        } while ((((GStack_108.mGrade) < (4)) || ((GStack_108.mMaterial_type) == EMATERIAL_TYPE.AWAKEN_FLORA)) || ((GStack_108.mMaterial_type) == EMATERIAL_TYPE.ENCHANT));
        return true;
    }

    public void SetColor(UILabel EPJCBLKHBGN, int GJFGDJHLAGM)
    {
        string ppSVar1;
        string IBCMBJBAJOD;
        string pSVar2;

        ppSVar1 = this.KODAMLLJOJH;
        if ((GJFGDJHLAGM) != (0))
        {
            ppSVar1 = this.KBBGLIBIACA;
        }
        pSVar2 = ppSVar1;
        IBCMBJBAJOD = EPJCBLKHBGN.text;
        pSVar2 = UtilityClass.StrFormat_1("[{0}]{1}[-]", pSVar2, IBCMBJBAJOD);
        EPJCBLKHBGN.text = pSVar2;
        return;
    }

    public void SetDefaultPos_SelectedSlot()
    {
        int iVar1;
        UI_Char_Enchant_MatSlot this_00;
        GameObject this_01;
        int index;

        this.AIIJBKIKADN.ResetPosition();
        index = 5;
        while (true)
        {
            iVar1 = this.GLGNCJHJBIF.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.GLGNCJHJBIF[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_01 = this_00.gameObject;
            this_01.SetActive(false);
            index = (index) + (1);
        }
    }

    public void SetStat(Stat MANPOHAALAB, GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD, int GJFGDJHLAGM)
    {
        UILabel this_00;
        string pSVar1;
        Dictionary<ECHAR_STAT_TYPE, UILabel> this_01;

        this_01 = MANPOHAALAB.mDicStats;
        this_00 = this_01[HFGKJGGEGHD];
        pSVar1 = UIUtilityClass.GetDescription_StatValue(HFGKJGGEGHD, GJFGDJHLAGM);
        pSVar1 = UtilityClass.StrFormat("{0}", pSVar1);
        this_00.text = pSVar1;
        return;
    }

    public void ShowSelectedMatList()
    {
        bool bVar1;
        int iVar2;
        UI_Char_Enchant_MatSlot this_00;
        int index;

        bVar1 = this.OKJNIBNOIEH.Show();
        if (bVar1)
        {
            this.SetNextInfo();
            index = 0;
            while (true)
            {
                iVar2 = this.GLGNCJHJBIF.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_00 = this.GLGNCJHJBIF[index];
                this_00.SetActivation(true);
                index = (index) + (1);
            }
        }
        return;
    }

    public void SendEnchant_1(string CMKHKALAPOC, string IMFGPNKLODN, bool FAIGHOOBEDC)
    {
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;

        var strMsg_body = CMKHKALAPOC;
        var strMsg_text = IMFGPNKLODN;
        if (!(FAIGHOOBEDC))
        {
            this.SendEnchant(strMsg_body, IMFGPNKLODN);
            return;
        }
        this_01 = CommonMessageBox.Instance;
        this_02 = TableManager.Instance;
        NIALLLEJJJA = this_02.GetDescription("guardianmanage_0263");
        this_01.ShowYesNo(NIALLLEJJJA, string.Empty, string.Empty, (HPKAGJKGDMC) =>
        {
            if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this.SendEnchant(strMsg_body, strMsg_text);
            return;
        });
        return;
    }

    public void SendEnchant(string CMKHKALAPOC, string IMFGPNKLODN)
    {
        CommonMessageBox this_00;

        this_00 = CommonMessageBox.Instance;
        this_00.ShowYesNo(CMKHKALAPOC, IMFGPNKLODN, string.Empty, (HPKAGJKGDMC) =>
        {
            int AGDONBEFDEF;
            NetworkManager this_00;
            CharacterObj[] MAFKMGBFGNA;
            HttpData_SetCharEnchant this_01;

            if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            AGDONBEFDEF = this.FHKHNNOKAMK.mUID;
            MAFKMGBFGNA = this.GetMatsToArray();
            this_01 = new(AGDONBEFDEF, MAFKMGBFGNA);
            this_00.SendPacket<HttpData_SetCharEnchant>(this_01, this.ReceiveEnchant, true);
            return;
        });
        return;
    }

    public void ReceiveEnchant(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        CharacterObj[] pGVar2;
        UserInfo this_00;
        int uVar4;

        var method_00 = this.PlayEffect(GDCDAPAAKAG);
        this.StartCoroutine(method_00);
        pGVar2 = this.GetMatsToArray();
        uVar4 = 0;
        while (true)
        {
            if ((pGVar2.Length) <= (uVar4))
            {
                break;
            }
            this_00 = UserInfo.Instance;
            this_00.RemoveChar(pGVar2[uVar4].mUID);
            uVar4 = (uVar4) + (1);
        }
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            MarketAnalytics.SendEvent(MarketAnalytics.Event.First_Power_Up);
            return;
        }
        return;
    }

    public IEnumerator PlayEffect(Dictionary<string, object> receiveData)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        CharacterObj pGVar1;
        int iVar2;
        bool bVar4;
        UIManager pUVar5;
        IEnumerator pIVar6;
        UserInfo this_00;
        Dictionary<string, object> DGHADNOFDPD;
        UI_Char_Enchant_SkillLvUp this_01;
        UI_Char this_02;
        Coroutine pCVar8;
        WaitForSeconds pWVar10;
        UI_Char_Enchant this_03;
        CharacterObj GStack_588;
        CharacterObj GStack_408;
        CharacterObj GStack_348;
        CharacterObj GStack_288;
        CharacterObj GStack_108;

        CharacterObj PNAHOLDGPHM = new();

        while (true)
        {
            iVar2 = DKPPOLODFOJ;
            this_03 = this;
            if ((iVar2) == (2))
            {
                DKPPOLODFOJ = -(1);
                pUVar5 = UIManager.Instance;
                this_01 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant_SkillLvUp) as UI_Char_Enchant_SkillLvUp;
                GStack_108 = this_03.FHKHNNOKAMK;
                pGVar1 = PNAHOLDGPHM;
                var auStack_1c8_1 = pGVar1;
                GStack_348 = GStack_108;
                GStack_408 = auStack_1c8_1;
                this_01.SetData(GStack_348, GStack_408);
                pUVar5 = UIManager.Instance;
                this_02 = pUVar5.GetCurrentMainUI() as UI_Char;
                var auStack_4c8 = pGVar1;
                GStack_588 = auStack_4c8;
                this_02.Refresh(GStack_588, false);
                pGVar1 = new();
                this_03.APHKNKIECDM = false;
                Time.timeScale = 1.0f;
                pUVar5 = UIManager.Instance;
                pUVar5.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                yield break;
            }
            if ((iVar2) != (1))
            {
                if ((iVar2) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                if ((this_03) != (null))
                {
                    this_03.APHKNKIECDM = true;
                    pUVar5 = UIManager.Instance;
                    pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    pIVar6 = this_03.PlayEffect_Mats();
                    this_03.StartCoroutine(pIVar6);
                    pWVar10 = this_03.MIENEHMGNBB;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar10;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            DKPPOLODFOJ = -(1);
            bVar4 = receiveData.ContainsKey("char");
            if (!(bVar4))
            {
                this_03.APHKNKIECDM = false;
                Time.timeScale = 1.0f;
                pUVar5 = UIManager.Instance;
                pUVar5.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                yield break;
            }
            this_00 = UserInfo.Instance;
            DGHADNOFDPD = receiveData["char"] as Dictionary<string, object>;
            GStack_108 = this_00.UpdateCharacter(DGHADNOFDPD);
            PNAHOLDGPHM = GStack_108;
            var auStack_1c8 = GStack_108;
            GStack_288 = auStack_1c8;
            pIVar6 = this_03.PlayEffect_Progress(GStack_288);
            pCVar8 = this_03.StartCoroutine(pIVar6);
            HNDLHAEMIJF = pCVar8;
            DKPPOLODFOJ = 2;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator PlayEffect_Mats()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        GameObject this_00;
        WaitForSeconds this_01;
        UI_Char_Enchant_MatSlot this_02;
        int index;
        UI_Char_Enchant pUVar2;

        while (true)
        {
            pUVar2 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                index = 0;
                while (true)
                {
                    iVar1 = pUVar2.GLGNCJHJBIF.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    this_02 = pUVar2.GLGNCJHJBIF[index];
                    this_02.SetActive_CharIcon(false);
                    index = (index) + (1);
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = pUVar2.FKPLDNJLMAM.gameObject;
                this_00.SetActive(true);
                if ((pUVar2.FKPLDNJLMAM) != (null))
                {
                    pUVar2.FKPLDNJLMAM.Play(true);
                    this_01 = new(0.2f);
                    HNDLHAEMIJF = this_01;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator PlayEffect_Progress(CharacterObj enchantedCharObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        int iVar3;
        bool bVar4;
        string pSVar6;
        TableManager pTVar7;
        object IPJKHGDPJFJ;
        IEnumerator pIVar8;
        Coroutine pCVar9;
        WaitForSeconds pWVar12;
        UI_Char_Enchant this_00;
        int iVar13 = 0;
        int piVar14;
        UIProgressBar this_01;
        UILabel pUVar15;
        int piVar16;
        UIProgressBar ppUVar17;
        int iVar18;
        float fVar19;
        float fVar20;
        CharacterObj GStack_4e0;
        CharacterTableStr GStack_420;
        Effect UStack_360;
        Effect UStack_280;
        Effect UStack_260;
        CharGradeTable GStack_240;
        CharGradeTable GStack_100;

        int EHDEBAJAFOO = 0;
        int CGJOJMAFMHB = 0;
        int DEPJHIELHOM = 0;
        int FFBBHGPGEPP = 0;
        int KFKABKCFMCH = 0;
        float FJNFIIFNKDN = 0;

        while (true)
        {
            if ((4) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_00 = this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    iVar13 = enchantedCharObj.mEnchant_exp;
                    iVar1 = enchantedCharObj.mEnchant_level;
                    DKPPOLODFOJ = -(1);
                    EHDEBAJAFOO = iVar1;
                    CGJOJMAFMHB = iVar13;
                    iVar18 = this_00.FHKHNNOKAMK.mEnchant_exp;
                    iVar13 = this_00.FHKHNNOKAMK.mEnchant_level;
                    DEPJHIELHOM = iVar13;
                    FFBBHGPGEPP = iVar13;
                    pTVar7 = TableManager.Instance;
                    fVar19 = iVar18;
                    GStack_420 = pTVar7.GetCharacterTable(this_00.FHKHNNOKAMK.mID);
                    pTVar7 = TableManager.Instance;
                    GStack_100 = pTVar7.GetCharGradeTable(GStack_420.mBorn_grade, GStack_420.mGrade, GStack_420.mAttackRangeTableID, GStack_420.mLegendType);
                    KFKABKCFMCH = GStack_100.mEnchant_total_exp;
                    iVar18 = this_00.FHKHNNOKAMK.mEnchant_level;
                    pTVar7 = TableManager.Instance;
                    var uStack_1c0_1 = pTVar7.GetCharacterTable(enchantedCharObj.mID);
                    iVar3 = enchantedCharObj.mEnchant_exp;
                    iVar2 = enchantedCharObj.mEnchant_level;
                    pTVar7 = TableManager.Instance;
                    GStack_240 = pTVar7.GetCharGradeTable(uStack_1c0_1.mBorn_grade, uStack_1c0_1.mGrade, uStack_1c0_1.mAttackRangeTableID, uStack_1c0_1.mLegendType);
                    FJNFIIFNKDN = (((iVar3) / ((float)GStack_240.mEnchant_total_exp)) + (iVar2)) - (((fVar19) / ((float)GStack_100.mEnchant_total_exp)) + (iVar18));
                    var pUVar15_1 = this_00.MEIACEDBGEO;
                    pUVar15_1.value = (fVar19) / (KFKABKCFMCH);
                    iVar13 = enchantedCharObj.mEnchant_level;
                    break;
                case 1:
                    DKPPOLODFOJ = -(1);
                    fVar20 = FJNFIIFNKDN;
                    fVar19 = Time.deltaTime;
                    piVar14 = DEPJHIELHOM;
                    fVar19 = ((fVar20) * (fVar19)) / (this_00.BHGAEKJMIKJ);
                    piVar16 = EHDEBAJAFOO;
                    if ((piVar14) == (piVar16))
                    {
                        iVar18 = CGJOJMAFMHB;
                        iVar3 = KFKABKCFMCH;
                        fVar20 = this_00.MEIACEDBGEO.value;
                        fVar19 = Mathf.Min(((iVar18) / ((float)iVar3)) - (fVar20), fVar19);
                    }
                    ppUVar17 = this_00.MEIACEDBGEO;
                    this_01 = ppUVar17;
                    fVar20 = this_01.value;
                    this_01.value = (fVar19) + (fVar20);
                    pUVar15 = this_00.BCNEHLGKABM;
                    pSVar6 = UtilityClass.StrFormat("{0:F2}%", (this_00.MEIACEDBGEO.value) * (100.0f));
                    pUVar15.text = pSVar6;
                    if ((this_00.APHKNKIECDM) == (false))
                    {
                        DEPJHIELHOM = EHDEBAJAFOO;
                        ppUVar17.value = (CGJOJMAFMHB) / ((float)KFKABKCFMCH);
                        pUVar15 = this_00.BCNEHLGKABM;
                        pSVar6 = UtilityClass.StrFormat("{0:F2}%", (this_00.MEIACEDBGEO.value) * (100.0f));
                        pUVar15.text = pSVar6;
                    }
                    else
                    {
                        var pUVar15_2 = ppUVar17;
                        fVar19 = pUVar15_2.value;
                        if ((fVar19) < (1.0))
                        {
                            if ((piVar14) != (piVar16))
                            {
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 1;
                                yield return HNDLHAEMIJF; continue;
                            }
                            var fStack_74 = (CGJOJMAFMHB) / ((float)KFKABKCFMCH);
                            fVar19 = ppUVar17.value;
                            bVar4 = Inlined.CompareFloat(fStack_74, fVar19);
                            if (!(bVar4))
                            {
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 1;
                                yield return HNDLHAEMIJF; continue;
                            }
                        }
                        else
                        {
                            UStack_260.mSas = this_00.CONNMJNGAJE.mSas;
                            UStack_260.mPt = this_00.CONNMJNGAJE.mPt;
                            UStack_260.mPss = this_00.CONNMJNGAJE.mPss;
                            this.PlayEffect_1(UStack_260);
                        }
                    }
                    iVar18 = piVar14;
                    if ((iVar18) < (piVar16))
                    {
                        DEPJHIELHOM = (iVar18) + (1);
                        UStack_280.mSas = this_00.AAKPFPHIIKF.mSas;
                        UStack_280.mPt = this_00.AAKPFPHIIKF.mPt;
                        UStack_280.mPss = this_00.AAKPFPHIIKF.mPss;
                        this.PlayEffect_1(UStack_280);
                        var auStack_340 = enchantedCharObj;
                        pIVar8 = this_00.StartSetPortrait(auStack_340);
                        this_00.StartCoroutine(pIVar8);
                        pTVar7 = TableManager.Instance;
                        pSVar6 = pTVar7.GetDescription("guardianmanage_0035");
                        pUVar15 = this_00.GPMJFCPNEFK.mLbEnchantLv;
                        IPJKHGDPJFJ = Inlined.FUN_024e61d4(piVar14);
                        pSVar6 = UtilityClass.StrFormat(pSVar6, IPJKHGDPJFJ);
                        pUVar15.text = pSVar6;
                        if ((piVar14) != (5))
                        {
                            ppUVar17.value = 0.0f;
                            SoundHelper.Play("se_ui_reinforce", 0.0f);
                            iVar13 = 2;
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = iVar13;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                    else if (iVar18 != piVar16)
                    {
                        iVar13 = 2;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = iVar13;
                        yield return HNDLHAEMIJF; continue;
                    }
                    goto _next;
                case 2:
                    iVar13 = enchantedCharObj.mEnchant_level;
                    DKPPOLODFOJ = -(1);
                    break;
                case 3:
                    DKPPOLODFOJ = -(1);
                    pWVar12 = this_00.IOKJIAJMDCA;
                    DKPPOLODFOJ = 4;
                    HNDLHAEMIJF = pWVar12;
                    yield return HNDLHAEMIJF; continue;
                case 4:
                    DKPPOLODFOJ = -(1);
                    yield break;
            }
            if (((iVar13) != (this_00.FHKHNNOKAMK.mEnchant_level)) || ((enchantedCharObj.mEnchant_exp) != (this_00.FHKHNNOKAMK.mEnchant_exp)))
            {
                SoundHelper.Play("se_ui_reinforce_gauge", 0.0f);
                fVar20 = FJNFIIFNKDN;
                fVar19 = Time.deltaTime;
                piVar14 = DEPJHIELHOM;
                fVar19 = ((fVar20) * (fVar19)) / (this_00.BHGAEKJMIKJ);
                piVar16 = EHDEBAJAFOO;
                if ((piVar14) == (piVar16))
                {
                    iVar18 = CGJOJMAFMHB;
                    iVar3 = KFKABKCFMCH;
                    fVar20 = this_00.MEIACEDBGEO.value;
                    fVar19 = Mathf.Min(((iVar18) / ((float)iVar3)) - (fVar20), fVar19);
                }
                ppUVar17 = this_00.MEIACEDBGEO;
                this_01 = ppUVar17;
                fVar20 = this_01.value;
                this_01.value = (fVar19) + (fVar20);
                pUVar15 = this_00.BCNEHLGKABM;
                pSVar6 = UtilityClass.StrFormat("{0:F2}%", (this_00.MEIACEDBGEO.value) * (100.0f));
                pUVar15.text = pSVar6;
                if ((this_00.APHKNKIECDM) == (false))
                {
                    DEPJHIELHOM = EHDEBAJAFOO;
                    ppUVar17.value = (CGJOJMAFMHB) / ((float)KFKABKCFMCH);
                    pUVar15 = this_00.BCNEHLGKABM;
                    pSVar6 = UtilityClass.StrFormat("{0:F2}%", (this_00.MEIACEDBGEO.value) * (100.0f));
                    pUVar15.text = pSVar6;
                }
                else
                {
                    var pUVar15_1 = ppUVar17;
                    fVar19 = pUVar15_1.value;
                    if ((fVar19) < (1.0))
                    {
                        if ((piVar14) != (piVar16))
                        {
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        var fStack_74 = (CGJOJMAFMHB) / ((float)KFKABKCFMCH);
                        fVar19 = ppUVar17.value;
                        bVar4 = Inlined.CompareFloat(fStack_74, fVar19);
                        if (!(bVar4))
                        {
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                    else
                    {
                        UStack_260.mSas = this_00.CONNMJNGAJE.mSas;
                        UStack_260.mPt = this_00.CONNMJNGAJE.mPt;
                        UStack_260.mPss = this_00.CONNMJNGAJE.mPss;
                        this.PlayEffect_1(UStack_260);
                    }
                }
                iVar18 = piVar14;
                if ((iVar18) < (piVar16))
                {
                    DEPJHIELHOM = (iVar18) + (1);
                    UStack_280.mSas = this_00.AAKPFPHIIKF.mSas;
                    UStack_280.mPt = this_00.AAKPFPHIIKF.mPt;
                    UStack_280.mPss = this_00.AAKPFPHIIKF.mPss;
                    this.PlayEffect_1(UStack_280);
                    var auStack_340 = enchantedCharObj;
                    pIVar8 = this_00.StartSetPortrait(auStack_340);
                    this_00.StartCoroutine(pIVar8);
                    pTVar7 = TableManager.Instance;
                    pSVar6 = pTVar7.GetDescription("guardianmanage_0035");
                    pUVar15 = this_00.GPMJFCPNEFK.mLbEnchantLv;
                    IPJKHGDPJFJ = Inlined.FUN_024e61d4(piVar14);
                    pSVar6 = UtilityClass.StrFormat(pSVar6, IPJKHGDPJFJ);
                    pUVar15.text = pSVar6;
                    if ((piVar14) != (5))
                    {
                        ppUVar17.value = 0.0f;
                        SoundHelper.Play("se_ui_reinforce", 0.0f);
                        iVar13 = 2;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = iVar13;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
                else if (iVar18 != piVar16)
                {
                    iVar13 = 2;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar13;
                    yield return HNDLHAEMIJF; continue;
                }
            }
        _next:
            if ((FFBBHGPGEPP) == (EHDEBAJAFOO))
            {
                yield break;
            }
            UStack_360.mSas = this_00.AAKPFPHIIKF.mSas;
            UStack_360.mPt = this_00.AAKPFPHIIKF.mPt;
            UStack_360.mPss = this_00.AAKPFPHIIKF.mPss;
            var uStack_1c0 = UStack_360;
            this.PlayEffect_1(UStack_360);
            GStack_4e0 = enchantedCharObj;
            pIVar8 = this_00.StartSetPortrait(GStack_4e0);
            pCVar9 = this_00.StartCoroutine(pIVar8);
            HNDLHAEMIJF = pCVar9;
            iVar13 = 3;
            DKPPOLODFOJ = iVar13;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void PlayEffect_1(Effect FIKNACCLJFO)
    {
        GameObject BGPFPBHEKJL;
        ParticleSystem[] pPVar2;
        UISpriteAnimation[] pUVar3;
        int uVar4;

        BGPFPBHEKJL = FIKNACCLJFO.mPt.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        FIKNACCLJFO.mPt.Play(true);
        pPVar2 = FIKNACCLJFO.mPss;
        if ((pPVar2) != (null))
        {
            uVar4 = 0;
            while (true)
            {
                if ((pPVar2.Length) <= (uVar4))
                {
                    break;
                }
                pPVar2 = FIKNACCLJFO.mPss;
                pPVar2[uVar4].Play();
                pPVar2 = FIKNACCLJFO.mPss;
                uVar4 = (uVar4) + (1);
            }
        }
        pUVar3 = FIKNACCLJFO.mSas;
        if ((pUVar3) != (null))
        {
            uVar4 = 0;
            while (true)
            {
                if ((pUVar3.Length) <= (uVar4))
                {
                    break;
                }
                pUVar3 = FIKNACCLJFO.mSas;
                pUVar3[uVar4].Play();
                pUVar3 = FIKNACCLJFO.mSas;
                uVar4 = (uVar4) + (1);
            }
        }
        return;
    }

    public IEnumerator StartSetPortrait(CharacterObj charObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar1;
        UI_Char_Enchant pUVar2;
        UI_PortraitInfo this_00;
        CharacterObj GStack_1b0;

        pUVar2 = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = pUVar2.LHALJGKIHAE;
                var auStack_f0 = charObj;
                GStack_1b0 = auStack_f0;
                this_00.SetData(GStack_1b0, GameDefine.EPARTY_TYPE.USER, null);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((pUVar2) != (null))
                {
                    pWVar1 = pUVar2.DBLNJBIJAJA;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        UI_Char_Enchant_MatSlot this_01;
        int index;
        GameObject BGPFPBHEKJL;
        UI_Char_Enchant_List_Char this_02;
        UI_PortraitInfo this_03;
        CharacterObj GStack_350;
        CharacterObj GStack_1d0;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        BGPFPBHEKJL = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_03 = this.LHALJGKIHAE;
        var auStack_110 = EANLOPNHBIE;
        GStack_1d0 = auStack_110;
        this_03.SetData(GStack_1d0, GameDefine.EPARTY_TYPE.USER, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.BOJEDACNLGE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        this_02 = this.OKJNIBNOIEH;
        var auStack_290 = EANLOPNHBIE;
        GStack_350 = auStack_290;
        this_02.SetData(GStack_350);
        index = 0;
        while (true)
        {
            iVar1 = this.GLGNCJHJBIF.Count;
            if ((iVar1) <= (index))
            {
                this.SetStats(this.GPMJFCPNEFK, EANLOPNHBIE.mEnchant_level);
                this.SetNextInfo();
                this.SetDefaultPos_SelectedSlot();
                return;
            }
            this_01 = this.GLGNCJHJBIF[index];
            if ((this_01) == (null))
            {
                break;
            }
            this_01.Clear();
            index = (index) + (1);
        }
    }
}