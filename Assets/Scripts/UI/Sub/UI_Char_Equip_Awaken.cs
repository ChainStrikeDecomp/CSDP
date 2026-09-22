using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Char_Equip_Awaken : BaseSubUI
{
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private EquipInfo DHEDJLPOAMA;
    private UILabel PMMGHCAMOFN;
    private UIButton KDCJCHJBHCG;
    private UIButton DBDMDKCJKFJ;
    private UIButton LKGIEOALAFD;
    private StreakInfo ABENJEIAPCI;
    private bool GIHIFJAEJAF;
    private Effect OAJBEDDHDBP;
    private Effect JGHMIKGHKKL;
    private GameObject OOGFPHLEAHF;
    private UIButton LOBCFOFCFFH;
    private GameObject[] JGDKIPGJKKE;
    private UILabel PAMGKJNJJNM;
    private WaitForSeconds OOBNAMFHKCG;
    private WaitForSeconds DGAPLKGJCIN;
    private WaitForSeconds NDPNAIEOBFH;
    private WaitForSeconds ILBIGLKBPMH;
    private WaitForSeconds ICEPHHFDIFL;

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
        public UIPlayTween[] mPts;
    }

    public struct EquipInfo
    {
        public UISprite mSpIcon;
        public UILabel mLbEnchant;
        public UILabel mLbName;
        public UISprite mSpBack;
        public UISprite mSpSet;
        public GameObject[] mGoGrades;
        public UIGrid mGridGrade;
        public UILabel mLbStat_next;
        public Stat mStat_main;
        public Stat[] mStat_subs;
        public GameObject mGobjWorldBoss;
    }

    public struct StreakInfo
    {
        public GameObject mGo;
    }

    public struct Effect
    {
        public UIPlayTween mPt;
        public GameObject mGo;
        public ParticleSystem[] mPss;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        GameObject this_00;
        UIButton pUVar7;
        GameObject[] pGVar8;
        List<EventDelegate> pLVar10;
        EquipInfo UStack_c8;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0140");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.LOBCFOFCFFH = pUVar5;
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, this.ClickClose);
        UStack_c8 = this.InitEquipInfo();
        this.DHEDJLPOAMA = UStack_c8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Label_data_Notice");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0141");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Cost/Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Awaken_Single");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.KDCJCHJBHCG = pUVar5;
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, UI_Char_Equip_Awaken__Awake_b__23_0);
        pTVar1 = this.KDCJCHJBHCG.transform;
        pTVar1 = pTVar1.Find("Label_Awaken");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0083");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Awaken_Streak");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.DBDMDKCJKFJ = pUVar5;
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, UI_Char_Equip_Awaken__Awake_b__23_1);
        pTVar1 = this.DBDMDKCJKFJ.transform;
        pTVar1 = pTVar1.Find("Label_Awaken");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0210");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Stop");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.LKGIEOALAFD = pUVar5;
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, this.ClickStop);
        pTVar1 = this.LKGIEOALAFD.transform;
        pTVar1 = pTVar1.Find("Label_Enchant");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0086");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Awaken/Label_Streak");
        this_00 = pTVar1.gameObject;
        this.ABENJEIAPCI.mGo = this_00;
        pUVar2 = this_00.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0242");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_guide");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar7.onClick;
        EventDelegate.Set(pLVar10, UI_Char_Equip_Awaken_c__Awake_b__23_2);
        pTVar1 = this.LOOBBJGDEEF.Find("Base/Group_Awaken/Label_Percent");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.PAMGKJNJJNM = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Base/Group_Awaken/Label_Success");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        var method_00 = pTVar3.GetDescription("guardianmanage_0514_2");
        pUVar2.text = method_00;
        this.InitEffects();
        pGVar8 = this.InitBlocks();
        this.JGDKIPGJKKE = pGVar8;
        this.SetButtonState(false);
        return;
    }

    public void OnEnable()
    {
        bool bVar2;
        UIManager this_00;
        UI_Char this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetCurrentMainUI() as UI_Char;
        bVar2 = this_01 != null;
        if (!(bVar2))
        {
            return;
        }
        if ((this_01) != (null))
        {
            this_01.ShowEquipChatUI(true);
            return;
        }
    }

    public void OnDisable()
    {
        bool bVar2;
        UIManager this_00;
        UI_Char this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetCurrentMainUI() as UI_Char;
        bVar2 = this_01 != null;
        if (!(bVar2))
        {
            return;
        }
        if ((this_01) != (null))
        {
            this_01.ShowEquipChatUI(false);
            return;
        }
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        GameObject[] pGVar3;

        pGVar3 = this.JGDKIPGJKKE;
        if (((pGVar3) != (null)) && ((pGVar3.Length) != (0)))
        {
            bVar1 = pGVar3[0].activeInHierarchy;
            if ((!(bVar1)) && ((this.GIHIFJAEJAF) == (false)))
            {
                this.ClickClose();
                return;
            }
        }
        return;
    }

    public UI_Char_Equip_Awaken()
    {
        WaitForSeconds pWVar1;

        pWVar1 = new(1.7f);
        this.OOBNAMFHKCG = pWVar1;
        pWVar1 = new(0.1f);
        this.DGAPLKGJCIN = pWVar1;
        pWVar1 = new(1.5f);
        this.NDPNAIEOBFH = pWVar1;
        pWVar1 = new(0.2f);
        this.ILBIGLKBPMH = pWVar1;
        pWVar1 = new(1.1f);
        this.ICEPHHFDIFL = pWVar1;
        return;
    }

}