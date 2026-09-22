using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Char_Equip_Enchant : BaseSubUI
{
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private EquipInfo DHEDJLPOAMA;
    private UILabel EHCIBIPBBDI;
    private UILabel HLJMKALEHPK;
    private StreakButton BBDEMLDDPPJ;
    private UIButton KCECELGHOIA;
    private UIButton LKGIEOALAFD;
    private StreakInfo ABENJEIAPCI;
    private int HNPCLHNFPLB;
    private Effect OAJBEDDHDBP;
    private Effect JGHMIKGHKKL;
    private GameObject OOGFPHLEAHF;
    private UIButton LOBCFOFCFFH;
    private GameObject[] JGDKIPGJKKE;
    private UILabel PAMGKJNJJNM;
    private WaitForSeconds OOBNAMFHKCG;
    private WaitForSeconds DGAPLKGJCIN;
    private WaitForSeconds OBFDEDGEJIF;
    private WaitForSeconds FBMPCLPPBJE;
    private WaitForSeconds NDPNAIEOBFH;
    private WaitForSeconds ILBIGLKBPMH;
    private WaitForSeconds ICEPHHFDIFL;

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
        public UIPlayTween[] mPts;
        public GameObject mGoFx;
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

    public struct StreakButton
    {
        public UIToggle mTgStreak;
        public GameObject mGoDropList;
    }

    public struct StreakInfo
    {
        public GameObject mGo;
        public UILabel mLbInfo;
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
        Callback pEVar6;
        UIToggle pUVar7;
        GameObject pGVar8;
        UIButton pUVar9;
        GameObject[] pGVar10;
        List<EventDelegate> pLVar13;
        EquipInfo UStack_d0;

        base.Awake();
        this.SetIgnoreTimeScaleFalse();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0080");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.LOBCFOFCFFH = pUVar5;
        pLVar13 = pUVar5.onClick;
        EventDelegate.Set(pLVar13, this.ClickClose);
        UStack_d0 = this.InitEquipInfo();
        this.DHEDJLPOAMA = UStack_d0;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Label_data_Notice");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.EHCIBIPBBDI = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Cost/Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HLJMKALEHPK = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Single");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.KCECELGHOIA = pUVar5;
        pLVar13 = pUVar5.onClick;
        EventDelegate.Set(pLVar13, UI_Char_Equip_Enchant__Awake_b__27_0);
        pTVar1 = this.KCECELGHOIA.transform;
        pTVar1 = pTVar1.Find("Label_Enchant");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0083");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Streak");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        this.BBDEMLDDPPJ.mTgStreak = pUVar7;
        pLVar13 = pUVar7.onChange;
        EventDelegate.Set(pLVar13, this.ClickStreak);
        pUVar7 = this.BBDEMLDDPPJ.mTgStreak;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Label_Enchant");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0210");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Streak/DropList");
        pGVar8 = pTVar1.gameObject;
        this.BBDEMLDDPPJ.mGoDropList = pGVar8;
        this.InitStreak();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Stop");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        this.LKGIEOALAFD = pUVar5;
        pLVar13 = pUVar5.onClick;
        EventDelegate.Set(pLVar13, this.ClickStop);
        pTVar1 = this.LKGIEOALAFD.transform;
        pTVar1 = pTVar1.Find("Label_Enchant");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0086");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Enchant/Label_Streak");
        pGVar8 = pTVar1.gameObject;
        this.ABENJEIAPCI.mGo = pGVar8;
        pUVar2 = pGVar8.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0219");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Enchant/Label_Streak/Label_Streak");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.ABENJEIAPCI.mLbInfo = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_guide");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        pLVar13 = pUVar9.onClick;
        EventDelegate.Set(pLVar13, UI_Char_Equip_Enchant_c__Awake_b__27_1);
        pTVar1 = this.LOOBBJGDEEF.Find("Base/Group_Enchant/Label_Percent");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.PAMGKJNJJNM = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Base/Group_Enchant/Label_Success");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        var pMVar11 = pTVar3.GetDescription("guardianmanage_0514_2");
        pUVar2.text = pMVar11;
        this.InitEffects();
        pGVar10 = this.InitBlocks();
        this.JGDKIPGJKKE = pGVar10;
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
        UIManager pUVar3;
        BaseSubUI x;
        UI_Char this_00;

        pUVar3 = UIManager.Instance;
        x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken);
        bVar2 = x != null;
        if (bVar2)
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetCurrentMainUI() as UI_Char;
        bVar2 = this_00 != null;
        if (!(bVar2))
        {
            return;
        }
        this_00.ShowEquipChatUI(false);
        return;
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        GameObject[] pGVar3;

        pGVar3 = this.JGDKIPGJKKE;
        if (((pGVar3) != (null)) && ((pGVar3.Length) != (0)))
        {
            bVar1 = pGVar3[0].activeInHierarchy;
            if (!(bVar1))
            {
                this.ClickClose();
                return;
            }
        }
        return;
    }

    public UI_Char_Equip_Enchant()
    {
        WaitForSeconds pWVar1;

        pWVar1 = new(1.5f);
        this.OOBNAMFHKCG = pWVar1;
        pWVar1 = new(0.4f);
        this.DGAPLKGJCIN = pWVar1;
        pWVar1 = new(1.3f);
        this.OBFDEDGEJIF = pWVar1;
        pWVar1 = new(1.2f);
        this.FBMPCLPPBJE = pWVar1;
        pWVar1 = new(1.45f);
        this.NDPNAIEOBFH = pWVar1;
        pWVar1 = new(0.2f);
        this.ILBIGLKBPMH = pWVar1;
        pWVar1 = new(0.7f);
        this.ICEPHHFDIFL = pWVar1;
        return;
    }
}