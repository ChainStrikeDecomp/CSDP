using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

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
        EventDelegate.Set(pLVar10, () => this.DoAwaken(false));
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
        EventDelegate.Set(pLVar10, () => this.DoAwaken(true));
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
        EventDelegate.Set(pLVar10, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x27290, false, null);
            return;
        });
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

    public void ClickStop()
    {
        UIManager this_00;

        this.SetButtonState(false);
        this.GIHIFJAEJAF = false;
        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }

    public GameObject[] InitBlocks()
    {
        GameObject[] pGVar1;
        Transform pTVar2;
        GameObject pGVar3;

        pGVar1 = new GameObject[4];
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_x/Block");
        pGVar3 = pTVar2.gameObject;
        pGVar1[0] = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Awaken_Single/Block");
        pGVar3 = pTVar2.gameObject;
        pGVar1[1] = pGVar3;
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Btn_Awaken_Streak/Block");
            pGVar3 = pTVar2.gameObject;
            pGVar1[2] = pGVar3;
            pTVar2 = this.transform;
            if ((pTVar2) != (null))
            {
                pTVar2 = pTVar2.Find("Btn_guide/Block");
                pGVar3 = pTVar2.gameObject;
                if ((3) < (pGVar1.Length))
                {
                    pGVar1[3] = pGVar3;
                    return pGVar1;
                }
            }
        }
        return null;
    }

    public EquipInfo InitEquipInfo()
    {
        int iVar1;
        Transform pTVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        UILabel pUVar5;
        UISprite pUVar6;
        UISprite pUVar7;
        GameObject[] pGVar8;
        int lVar9;
        UIButton pUVar10;
        UILabel pUVar11;
        UILabel pUVar12;
        UILabel pUVar13;
        UIPlayTween[] pUVar14;
        Stat[] pUVar15;
        string pSVar17;
        UILabel pUVar18;
        UIPlayTween[] pUVar20;
        UITweener[] pSVar21;
        GameObject pGVar22;
        int uVar23;
        int uVar24;
        int uStack_6c;
        int uStack_68;
        int uStack_64;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Awaken/Item/Item");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Awaken/Enchant Base/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Awaken/Label_Name");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Awaken/Item/Background");
        pUVar6 = pTVar2.GetComponent<UISprite>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Awaken/Item/SetIcon");
        pUVar7 = pTVar2.GetComponent<UISprite>();
        pGVar8 = new GameObject[6];
        uVar23 = 0;
        while (true)
        {
            iVar1 = pGVar8.Length;
            pTVar2 = this.transform;
            if ((iVar1) <= (uVar23))
            {
                break;
            }
            uStack_64 = uVar23;
            pSVar17 = UtilityClass.StrFormat("Base/Group_Awaken/GradeGroup/Grade{0}", uStack_64);
            pTVar2 = pTVar2.Find(pSVar17);
            pGVar22 = pTVar2.gameObject;
            lVar9 = uVar23;
            uVar23 = (uVar23) + (1);
            pGVar8[lVar9] = pGVar22;
        }
        pTVar2 = pTVar2.Find("Base/Group_Awaken/GradeGroup");
        var pUVar10_00 = pTVar2.GetComponent<UIGrid>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat/Label_stat1/Label_data_Next");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat/Label_stat1");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat/Label_stat1/Label_data");
        pUVar13 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat/Label_stat1");
        pUVar14 = pTVar2.GetComponentsInChildren<UIPlayTween>();
        pUVar15 = new Stat[4];
        uVar23 = 0;
        while (true)
        {
            iVar1 = pUVar15.Length;
            pTVar2 = this.transform;
            if ((iVar1) <= (uVar23))
            {
                pTVar2 = pTVar2.Find("Base/Group_Awaken/Item/Icon_WorldBoss");
                pGVar22 = pTVar2.gameObject;
                pGVar22.SetActive(false);
                var __return_storage_ptr__ = new EquipInfo
                {
                    mSpIcon = pUVar3,
                    mGobjWorldBoss = pGVar22,
                    mLbEnchant = pUVar4,
                    mLbName = pUVar5,
                    mSpBack = pUVar6,
                    mSpSet = pUVar7,
                    mGoGrades = pGVar8,
                    mGridGrade = pUVar10_00,
                    mLbStat_next = pUVar11,
                    mStat_main = new()
                };
                __return_storage_ptr__.mStat_main.mLbName = pUVar12;
                __return_storage_ptr__.mStat_main.mLbValue = pUVar13;
                __return_storage_ptr__.mStat_main.mPts = pUVar14;
                __return_storage_ptr__.mStat_subs = pUVar15;
                return __return_storage_ptr__;
            }
            uVar24 = (uVar23) + (2);
            uStack_64 = uVar24;
            pSVar17 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}", uStack_64);
            pTVar2 = pTVar2.Find(pSVar17);
            pUVar18 = pTVar2.GetComponent<UILabel>();
            pUVar15[uVar23].mLbName = pUVar18;
            pTVar2 = this.transform;
            uStack_68 = uVar24;
            pSVar17 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}/Label_data", uStack_68);
            pTVar2 = pTVar2.Find(pSVar17);
            pUVar18 = pTVar2.GetComponent<UILabel>();
            pUVar15[uVar23].mLbValue = pUVar18;
            pTVar2 = this.transform;
            uStack_6c = uVar24;
            pSVar17 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}", uStack_6c);
            pTVar2 = pTVar2.Find(pSVar17);
            pUVar20 = pTVar2.GetComponentsInChildren<UIPlayTween>();
            pUVar15[uVar23].mPts = pUVar20;
            if ((pUVar20) == (null))
            {
                break;
            }
            pSVar21 = pUVar20[0].GetComponentsInChildren<UITweener>(true);
            uVar24 = 0;
            while (true)
            {
                if ((pSVar21.Length) <= (uVar24))
                {
                    break;
                }
                pSVar21[uVar24].enabled = false;
                uVar24 = (uVar24) + (1);
            }
            uVar23 = (uVar23) + (1);
        }
        return new();
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken);
        return;
    }

    public void InitEffects()
    {
        Transform pTVar1;
        UIPlayTween[] pSVar2;
        GameObject pGVar4;
        ParticleSystem[] pUVar5;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        Effect pUVar6;
        int uVar7;
        UIPlayTween ppSVar8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pSVar2 = pTVar1.GetComponentsInChildren<UIPlayTween>(true);
        uVar7 = 0;
        do
        {
            if ((pSVar2.Length) <= (uVar7))
            {
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Base/Group_Awaken/Gauge/Group_Success");
                pGVar4 = pTVar1.gameObject;
                this.OAJBEDDHDBP.mGo = pGVar4;
                pUVar5 = pGVar4.GetComponentsInChildren<ParticleSystem>(true);
                this.OAJBEDDHDBP.mPss = pUVar5;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Base/Group_Awaken/Gauge/Group_Failed");
                pGVar4 = pTVar1.gameObject;
                this.JGHMIKGHKKL.mGo = pGVar4;
                pUVar5 = pGVar4.GetComponentsInChildren<ParticleSystem>(true);
                this.JGHMIKGHKKL.mPss = pUVar5;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Base/Group_Awaken/Gauge");
                pGVar4 = pTVar1.gameObject;
                this.OOGFPHLEAHF = pGVar4;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Base/Group_Awaken/Gauge/Group_Failed/Label_Streak_finish");
                this_00 = pTVar1.GetComponent<UILabel>();
                this_01 = TableManager.Instance;
                LNENGBAHBKI = this_01.GetDescription("guardianmanage_0243");
                this_00.text = LNENGBAHBKI;
                return;
            }
            ppSVar8 = pSVar2[uVar7];
            if ((ppSVar8.tweenGroup) == (10))
            {
                pUVar6 = this.OAJBEDDHDBP;
                pUVar6.mPt = ppSVar8;
            }
            else
            {
                if ((ppSVar8.tweenGroup) == (0xb))
                {
                    pUVar6 = this.JGHMIKGHKKL;
                    pUVar6.mPt = ppSVar8;
                }
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public void SetButtonState(bool OEKMJLGCJHA)
    {
        GameObject pGVar2;
        bool LNENGBAHBKI;

        pGVar2 = this.LKGIEOALAFD.gameObject;
        if (OEKMJLGCJHA)
        {
            UtilityClass.SetActiveSafe(pGVar2, true);
            pGVar2 = this.DBDMDKCJKFJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.KDCJCHJBHCG.gameObject;
            LNENGBAHBKI = false;
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.DBDMDKCJKFJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pGVar2 = this.KDCJCHJBHCG.gameObject;
            LNENGBAHBKI = true;
        }
        UtilityClass.SetActiveSafe(pGVar2, LNENGBAHBKI);
        return;
    }

    public void SetData(EquipmentObj DKEENLDPPDI)
    {
        GameObject BGPFPBHEKJL;
        EquipmentObj GStack_c0;

        this.IADMJNAMAEE = DKEENLDPPDI;
        var auStack_78 = DKEENLDPPDI;
        var pMVar1 = auStack_78;
        this.SetEquipInfo(pMVar1);
        this.SetStreakInfo();
        BGPFPBHEKJL = this.OAJBEDDHDBP.mGo;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UtilityClass.SetActiveSafe(this.JGHMIKGHKKL.mGo, false);
        this.RefreshEffects();
        GStack_c0 = DKEENLDPPDI;
        this.SetCorrection(GStack_c0);
        this.SetButtonBlock(false);
        return;
    }

    public void SetStreakInfo()
    {
        bool LNENGBAHBKI;
        UILabel pUVar2;
        GameObject pGVar3;

        pGVar3 = this.ABENJEIAPCI.mGo;
        if ((this.GIHIFJAEJAF) == (false))
        {
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar2 = this.DHEDJLPOAMA.mLbName;
            pGVar3 = pUVar2.gameObject;
            LNENGBAHBKI = true;
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar3, true);
            pUVar2 = this.DHEDJLPOAMA.mLbName;
            pGVar3 = pUVar2.gameObject;
            LNENGBAHBKI = false;
        }
        UtilityClass.SetActiveSafe(pGVar3, LNENGBAHBKI);
        return;
    }

    public void RefreshEffects()
    {
        UITweener[] pSVar1;
        GameObject BGPFPBHEKJL;
        UIPlayTween this_00;
        UITweener ppSVar3;
        int uVar4;

        this_00 = this.OAJBEDDHDBP.mPt;
        pSVar1 = this_00.GetComponentsInChildren<UITweener>(true);
        uVar4 = 0;
        do
        {
            if ((pSVar1.Length) <= (uVar4))
            {
                BGPFPBHEKJL = this.OOGFPHLEAHF;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            }
            ppSVar3 = pSVar1[uVar4];
            if ((ppSVar3.tweenGroup) == (10))
            {
                ppSVar3.enabled = false;
            }
            else
            {
                if ((ppSVar3.tweenGroup) == (11))
                {
                    ppSVar3.enabled = false;
                }
            }
            uVar4 = (uVar4) + (1);
        } while (true);
    }

    public void SetButtonBlock(bool CEJLANJECOD)
    {
        GameObject[] pGVar2;
        GameObject BGPFPBHEKJL;
        int uVar3;

        uVar3 = 0;
        while (true)
        {
            if ((this.JGDKIPGJKKE.Length) <= (uVar3))
            {
                return;
            }
            pGVar2 = this.JGDKIPGJKKE;
            if ((pGVar2.Length) <= (uVar3))
            {
                break;
            }
            BGPFPBHEKJL = pGVar2[uVar3];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, CEJLANJECOD);
            uVar3 = (uVar3) + (1);
        }
    }

    public void DoAwaken(bool ODBFNJBDBCE)
    {
        bool bVar1;
        int iVar2;
        NetworkManager this_01;
        HttpData_SetEquipmentAwaken this_02;
        EquipmentObj GStack_78;

        this.GIHIFJAEJAF = ODBFNJBDBCE;
        GStack_78 = this.IADMJNAMAEE;
        iVar2 = this.GetPrice(GStack_78);
        bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar2);
        if (!(bVar1))
        {
            UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
            this.SetButtonState(false);
            this.GIHIFJAEJAF = false;
            return;
        }
        this_01 = NetworkManager.Instance;
        iVar2 = this.IADMJNAMAEE.mUID;
        this_02 = new(iVar2);
        this_01.SendPacket<HttpData_SetEquipmentAwaken>(this_02, this.ReceiveAwaken, true);
        return;
    }

    public void SetEquipInfo(EquipmentObj DKEENLDPPDI)
    {
        int iVar3;
        TableManager pTVar4;
        string pSVar5;
        GameObject[] pGVar7;
        Stat[] pUVar8;
        int[] pIVar9;
        UILabel pUVar10;
        GameObject pGVar11;
        UIGrid pUVar12;
        int uVar13;
        EEQUIPMENT_STAT_TYPE[] pGVar15;
        UISprite pUVar16;
        EquipmentOptionStr GVar18;
        EquipmentObj GStack_160;
        EquipmentObj GStack_118;
        EquipmentMainStr GStack_d0;
        int iStack_64;

        iStack_64 = 0;
        pTVar4 = TableManager.Instance;
        GStack_d0 = pTVar4.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pUVar16 = this.DHEDJLPOAMA.mSpSet;
        UIUtilityClass.SetSprite_EquipSetOption(pUVar16, GStack_d0.mSetType);
        pUVar16 = this.DHEDJLPOAMA.mSpBack;
        pSVar5 = UIUtilityClass.GetSpriteName_EquipBackground(DKEENLDPPDI.mSub_opt_value_list.Length);
        pUVar16.spriteName = pSVar5;
        UIUtilityClass.SetCommonRsc(this.DHEDJLPOAMA.mSpIcon, GStack_d0.mResource);
        pUVar10 = this.DHEDJLPOAMA.mLbName;
        GStack_118 = DKEENLDPPDI;
        pSVar5 = UIUtilityClass.GetEquipName(GStack_118);
        pUVar10.text = pSVar5;
        uVar13 = 0;
        while (true)
        {
            pGVar7 = this.DHEDJLPOAMA.mGoGrades;
            if ((pGVar7.Length) <= (uVar13))
            {
                break;
            }
            pGVar7 = this.DHEDJLPOAMA.mGoGrades;
            pGVar11 = pGVar7[uVar13];
            UtilityClass.SetActiveSafe(pGVar11, false);
            uVar13 = (uVar13) + (1);
        }
        var uVar14 = 0;
        if ((0) < (GStack_d0.mGrade))
        {
            uVar14 = 0;
            do
            {
                pGVar7 = this.DHEDJLPOAMA.mGoGrades;
                if ((uVar14) < (pGVar7.Length))
                {
                    pGVar7 = this.DHEDJLPOAMA.mGoGrades;
                    pGVar11 = pGVar7[uVar14];
                    UtilityClass.SetActiveSafe(pGVar11, true);
                }
                uVar14 = (uVar14) + (1);
            } while ((GStack_d0.mGrade) != (uVar14));
        }
        pUVar12 = this.DHEDJLPOAMA.mGridGrade;
        pUVar12.Reposition();
        pUVar10 = this.DHEDJLPOAMA.mLbEnchant;
        pSVar5 = UtilityClass.StrFormat("+{0}", DKEENLDPPDI.mEnchantLevel);
        pUVar10.text = pSVar5;
        var bVar1 = DKEENLDPPDI.mMain_opt_type;
        pUVar10 = this.DHEDJLPOAMA.mStat_main.mLbName;
        if ((bVar1) == (EEQUIPMENT_STAT_TYPE.NONE))
        {
            pGVar11 = pUVar10.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, false);
        }
        else
        {
            pSVar5 = UIUtilityClass.GetDescription_StatName(bVar1);
            pUVar10.text = pSVar5;
            pUVar10 = this.DHEDJLPOAMA.mStat_main.mLbValue;
            pSVar5 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mMain_opt_type, DKEENLDPPDI.mMain_opt_value);
            pUVar10.text = pSVar5;
        }
        uVar14 = 0;
        do
        {
            pUVar8 = this.DHEDJLPOAMA.mStat_subs;
            iVar3 = DKEENLDPPDI.mSub_opt_type_list.Length;
            var this_01 = pUVar8[uVar14].mLbName;
            pGVar11 = this_01.gameObject;
            if ((uVar14) < (iVar3))
            {
                UtilityClass.SetActiveSafe(pGVar11, true);
                pUVar8 = this.DHEDJLPOAMA.mStat_subs;
                pGVar15 = DKEENLDPPDI.mSub_opt_type_list;
                pUVar10 = pUVar8[uVar14].mLbName;
                bVar1 = pGVar15[uVar14];
                pSVar5 = UIUtilityClass.GetDescription_StatName(bVar1);
                pUVar10.text = pSVar5;
                pUVar8 = this.DHEDJLPOAMA.mStat_subs;
                pGVar15 = DKEENLDPPDI.mSub_opt_type_list;
                pUVar10 = pUVar8[uVar14].mLbValue;
                pIVar9 = DKEENLDPPDI.mSub_opt_value_list;
                pSVar5 = UIUtilityClass.GetDescription_StatValue_1(pGVar15[uVar14], pIVar9[uVar14]);
                pUVar10.text = pSVar5;
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar11, false);
            }
            uVar14 = (uVar14) + (1);
            if ((uVar14) == (4))
            {
                pUVar10 = this.PMMGHCAMOFN;
                GStack_160 = DKEENLDPPDI;
                iStack_64 = this.GetPrice(GStack_160);
                pSVar5 = Inlined.FUN_024e6208(iStack_64, "N0");
                pUVar10.text = pSVar5;
                if ((DKEENLDPPDI.mMain_opt_type) == (0))
                {
                    pUVar10 = this.DHEDJLPOAMA.mLbStat_next;
                    pGVar11 = pUVar10.gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, false);
                }
                else
                {
                    pTVar4 = TableManager.Instance;
                    GVar18 = pTVar4.GetEquipmentOption(GStack_d0.mAwaken_option_id, DKEENLDPPDI.mMain_opt_type);
                    iVar3 = DKEENLDPPDI.mMain_opt_value;
                    pUVar10 = this.DHEDJLPOAMA.mLbStat_next;
                    bVar1 = DKEENLDPPDI.mMain_opt_type;
                    pSVar5 = UIUtilityClass.GetDescription_StatValue_1(bVar1, (iVar3) + (GVar18.mValueMin));
                    pUVar10.text = pSVar5;
                }
                pGVar11 = this.DHEDJLPOAMA.mGobjWorldBoss;
                pGVar11.SetActive((GStack_d0.mIsWorldBoss) != (false));
                return;
            }
        } while (true);
    }

    public void SetCorrection(EquipmentObj DKEENLDPPDI)
    {
        TableManager this_00;
        string pSVar1;
        UILabel this_01;
        float fStack_24;

        this_01 = this.PAMGKJNJJNM;
        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription("guild_default_29");
        fStack_24 = (DKEENLDPPDI.mEnchant_correction) / (100.0f);
        pSVar1 = UtilityClass.StrFormat(pSVar1, fStack_24);
        this_01.text = pSVar1;
        return;
    }

    public int GetPrice(EquipmentObj DKEENLDPPDI)
    {
        TableManager pTVar1;
        EquipmentGradeTable GStack_e0;
        EquipmentMainStr GStack_98;
        pTVar1 = TableManager.Instance;
        GStack_98 = pTVar1.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar1 = TableManager.Instance;
        GStack_e0 = pTVar1.GetEquipmentGrade(GStack_98.mGrade, DKEENLDPPDI.mEnchantLevel);
        return GStack_e0.mAwaken_price;
    }

    public void ReceiveAwaken(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        UserInfo this_00;
        Dictionary<string, object> MGNOGPGEAGL;
        GameObject BGPFPBHEKJL;
        IEnumerator routine;

        this_00 = UserInfo.Instance;
        MGNOGPGEAGL = GDCDAPAAKAG["equipment"] as Dictionary<string, object>;
        var auStack_d8 = this_00.UpdateEquipment(MGNOGPGEAGL);
        var uStack_50 = auStack_d8;
        iVar1 = this.IADMJNAMAEE.mEnchantLevel;
        if ((this.OOGFPHLEAHF) != (null))
        {
            BGPFPBHEKJL = this.OOGFPHLEAHF.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this.SetStreakInfo();
            if ((this.GIHIFJAEJAF) != (false))
            {
                this.SetButtonState(true);
            }
            this.SetButtonBlock(true);
            SoundHelper.Play("se_ui_equipment_reinforce04", 0.0f);
            Time.timeScale = 1.5f;
            if ((iVar1) == (auStack_d8.mEnchantLevel))
            {
                var auStack_170 = uStack_50;
                routine = this.StartEffect_Fail(auStack_170);
            }
            else
            {
                this.GIHIFJAEJAF = false;
                var auStack_120 = uStack_50;
                routine = this.StartEffect_Success(auStack_120);
            }
            this.StartCoroutine(routine);
            return;
        }
    }

    public IEnumerator StartEffect_Fail(EquipmentObj equipObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        WaitForSeconds pWVar2 = null;
        int iVar3 = 0;
        UI_Char_Equip_Awaken this_00;
        UILabel this_01;
        GameObject pGVar4;
        EquipmentObj GStack_108;
        EquipmentObj GStack_c0;

        while (true)
        {
            if ((DKPPOLODFOJ) < (4))
            {
                this_00 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        this_01 = this_00.DHEDJLPOAMA.mLbName;
                        pGVar4 = this_01.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, false);
                        Inlined.FUN_00effca0(this_00.JGHMIKGHKKL);
                        pWVar2 = this_00.NDPNAIEOBFH;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar2;
                        yield return HNDLHAEMIJF; continue;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        SoundHelper.Play("se_ui_equipment_reinforce03", 0.0f);
                        var auStack_78 = equipObj;
                        GStack_c0 = auStack_78;
                        this_00.SetCorrection(GStack_c0);
                        pWVar2 = this_00.ILBIGLKBPMH;
                        iVar3 = 2;
                        break;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        pGVar4 = this_00.ABENJEIAPCI.mGo;
                        UtilityClass.SetActiveSafe(pGVar4, false);
                        pWVar2 = this_00.ICEPHHFDIFL;
                        iVar3 = 3;
                        break;
                    case 3:
                        DKPPOLODFOJ = -(1);
                        Time.timeScale = 1.0f;
                        auStack_78 = equipObj;
                        GStack_108 = auStack_78;
                        this_00.EndEffect(GStack_108, false);
                        yield break;
                }
                DKPPOLODFOJ = iVar3;
                HNDLHAEMIJF = pWVar2;
                bVar1 = true;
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

    public IEnumerator StartEffect_Success(EquipmentObj equipObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar3;
        UIManager this_00;
        UI_Char_Equip_Awaken_Result this_01;
        WaitForSeconds pWVar6;
        UI_Char_Equip_Awaken this_02;
        EquipmentObj GStack_118;
        EquipmentObj GStack_d0;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_02 = this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
                Time.timeScale = 1.0f;
                var auStack_88 = equipObj;
                GStack_118 = auStack_88;
                this_02.EndEffect(GStack_118, true);
                bVar3 = false;
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken_Result) as UI_Char_Equip_Awaken_Result;
                    var auStack_88 = equipObj;
                    GStack_d0 = auStack_88;
                    this_01.SetData(GStack_d0);
                    pWVar6 = this_02.DGAPLKGJCIN;
                    DKPPOLODFOJ = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    Inlined.FUN_00effca0(this_02.OAJBEDDHDBP);
                    SoundHelper.Play("se_ui_evolve_02", 190.0f);
                    pWVar6 = this_02.OOBNAMFHKCG;
                    DKPPOLODFOJ = 1;
                }
                bVar3 = true;
                HNDLHAEMIJF = pWVar6;
            }
            if (bVar3)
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

    public void EndEffect(EquipmentObj DKEENLDPPDI, bool EOIOGMPDNMO)
    {
        UIManager pUVar2;
        UI_Char this_00;
        GameObject BGPFPBHEKJL;
        UILabel this_01;
        EquipmentObj GStack_98;

        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.GetCurrentMainUI() as UI_Char;
        this_00.Refresh_1();
        if (EOIOGMPDNMO)
        {
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken);
        }
        else
        {
            GStack_98 = DKEENLDPPDI;
            this.SetData(GStack_98);
            if ((this.GIHIFJAEJAF) == (false))
            {
                this.SetButtonState(false);
                this_01 = this.DHEDJLPOAMA.mLbName;
                BGPFPBHEKJL = this_01.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                this.SetButtonBlock(false);
            }
            else
            {
                this.DoAwaken(true);
            }
        }
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }
}