using System;
using System.Collections.Generic;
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

    internal void OffSlotActivation()
    {
        throw new NotImplementedException();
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
        pTVar2 = pUVar4.transform;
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

    private void InitMatSlots()
    {
        throw new NotImplementedException();
    }

    private List<GameObject> InitHideUis()
    {
        throw new NotImplementedException();
    }

    private void InitBundle()
    {
        throw new NotImplementedException();
    }

    private void InitOpenBt()
    {
        throw new NotImplementedException();
    }

    private void InitEffects()
    {
        throw new NotImplementedException();
    }

    private void ClickEnchant()
    {
        throw new NotImplementedException();
    }

    private void SetLastPosition(int IDMNGAEOCBB)
    {
        throw new NotImplementedException();
    }

    private void SetNextInfo()
    {
        throw new NotImplementedException();
    }
}