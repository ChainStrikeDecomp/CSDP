using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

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
        UIToggle pUVar7;
        GameObject pGVar8;
        UIButton pUVar9;
        GameObject[] pGVar10;
        List<EventDelegate> pLVar13;
        EquipInfo UStack_d0;

        base.Awake();
        base.SetIgnoreTimeScaleFalse();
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
        EventDelegate.Set(pLVar13, () => this.DoEnchant(0));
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
        EventDelegate.Set(pLVar13, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x27290, false, null);
            return;
        });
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

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Enchant);
        return;
    }

    public void ClickStop()
    {
        UIManager this_00;

        this.SetButtonState(false);
        this.HNPCLHNFPLB = 0;
        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }

    public void ClickStreak()
    {
        bool bVar1;
        GameObject this_00;

        this_00 = this.BBDEMLDDPPJ.mGoDropList;
        bVar1 = this_00.activeSelf;
        UtilityClass.SetActiveSafe(this_00, !bVar1);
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
        pTVar2 = pTVar2.Find("Btn_Enchat_Single/Block");
        pGVar3 = pTVar2.gameObject;
        pGVar1[1] = pGVar3;
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Btn_Enchat_Streak/Block");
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

    public void InitEffects()
    {
        Transform pTVar1;
        UIPlayTween[] pSVar2;
        GameObject pGVar4;
        ParticleSystem[] pUVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        Effect pUVar9;
        int uVar10;
        UIPlayTween ppSVar11;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pSVar2 = pTVar1.GetComponentsInChildren<UIPlayTween>(true);
        uVar10 = 0;
        do
        {
            if ((pSVar2.Length) <= (uVar10))
            {
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Base/Group_Enchant/Gauge/Group_Success");
                pGVar4 = pTVar1.gameObject;
                this.OAJBEDDHDBP.mGo = pGVar4;
                pUVar5 = pGVar4.GetComponentsInChildren<ParticleSystem>(true);
                pGVar4 = this.OAJBEDDHDBP.mGo;
                this.OAJBEDDHDBP.mPss = pUVar5;
                pTVar1 = pGVar4.transform;
                pTVar1 = pTVar1.Find("Label_Streak_finish");
                pUVar6 = pTVar1.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("equip_level_up_05");
                pUVar6.text = pSVar8;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Base/Group_Enchant/Gauge/Group_Failed");
                pGVar4 = pTVar1.gameObject;
                this.JGHMIKGHKKL.mGo = pGVar4;
                pUVar5 = pGVar4.GetComponentsInChildren<ParticleSystem>(true);
                pGVar4 = this.JGHMIKGHKKL.mGo;
                this.JGHMIKGHKKL.mPss = pUVar5;
                pTVar1 = pGVar4.transform;
                pTVar1 = pTVar1.Find("Label_Streak_finish");
                pUVar6 = pTVar1.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("equipment0011");
                pUVar6.text = pSVar8;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Base/Group_Enchant/Gauge");
                pGVar4 = pTVar1.gameObject;
                this.OOGFPHLEAHF = pGVar4;
                return;
            }
            ppSVar11 = pSVar2[uVar10];
            if ((ppSVar11.tweenGroup) == (10))
            {
                pUVar9 = this.OAJBEDDHDBP;
                pUVar9.mPt = ppSVar11;
            }
            else
            {
                if ((ppSVar11.tweenGroup) == (0xb))
                {
                    pUVar9 = this.JGHMIKGHKKL;
                    pUVar9.mPt = ppSVar11;
                }
            }
            uVar10 = (uVar10) + (1);
        } while (true);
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
        UIGrid pUVar10;
        UILabel pUVar11;
        UILabel pUVar12;
        UILabel pUVar13;
        GameObject pGVar14;
        UIPlayTween[] pUVar15;
        Stat[] pUVar16;
        string pSVar18;
        UILabel pUVar19;
        UIWidget[] pUVar21;
        UIPlayTween[] pUVar22;
        UITweener[] pSVar23;
        GameObject pGVar24;
        int uVar25;
        int uVar26;
        int uVar27;
        GameObject ppGVar28;
        UIWidget pUVar29;
        int uStack_6c;
        int uStack_68;
        int uStack_64;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Enchant/Item/Item");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Enchant/Enchant Base/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Enchant/Label_Name");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Enchant/Item/Background");
        pUVar6 = pTVar2.GetComponent<UISprite>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Enchant/Item/SetIcon");
        pUVar7 = pTVar2.GetComponent<UISprite>();
        pGVar8 = new GameObject[6];
        uVar26 = 0;
        while (true)
        {
            iVar1 = pGVar8.Length;
            pTVar2 = this.transform;
            if ((iVar1) <= (uVar26))
            {
                break;
            }
            uStack_64 = uVar26;
            pSVar18 = UtilityClass.StrFormat("Base/Group_Enchant/GradeGroup/Grade{0}", uStack_64);
            pTVar2 = pTVar2.Find(pSVar18);
            pGVar14 = pTVar2.gameObject;
            var lVar9 = uVar26;
            uVar26 = (uVar26) + (1);
            pGVar8[lVar9] = pGVar14;
        }
        pTVar2 = pTVar2.Find("Base/Group_Enchant/GradeGroup");
        pUVar10 = pTVar2.GetComponent<UIGrid>();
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
        pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat/Label_stat1/Group_Fx");
        pGVar14 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar14, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat/Label_stat1");
        pUVar15 = pTVar2.GetComponentsInChildren<UIPlayTween>();
        pUVar16 = new Stat[4];
        uVar26 = 0;
        while (true)
        {
            iVar1 = pUVar16.Length;
            pTVar2 = this.transform;
            if ((iVar1) <= (uVar26))
            {
                pTVar2 = pTVar2.Find("Base/Group_Enchant/Item/Icon_WorldBoss");
                pGVar24 = pTVar2.gameObject;
                pGVar24.SetActive(false);
                var __return_storage_ptr__ = new EquipInfo
                {
                    mSpIcon = pUVar3,
                    mStat_subs = pUVar16,
                    mGobjWorldBoss = pGVar24,
                    mLbEnchant = pUVar4,
                    mLbName = pUVar5,
                    mSpBack = pUVar6,
                    mSpSet = pUVar7,
                    mGoGrades = pGVar8,
                    mGridGrade = pUVar10,
                    mLbStat_next = pUVar11,
                    mStat_main = new()
                };
                __return_storage_ptr__.mStat_main.mLbName = pUVar12;
                __return_storage_ptr__.mStat_main.mLbValue = pUVar13;
                __return_storage_ptr__.mStat_main.mPts = pUVar15;
                __return_storage_ptr__.mStat_main.mGoFx = pGVar14;
                return __return_storage_ptr__;
            }
            uVar25 = (uVar26) + (2);
            uStack_64 = uVar25;
            pSVar18 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}", uStack_64);
            pTVar2 = pTVar2.Find(pSVar18);
            pUVar19 = pTVar2.GetComponent<UILabel>();
            pUVar16[uVar26].mLbName = pUVar19;
            pTVar2 = this.transform;
            uStack_68 = uVar25;
            pSVar18 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}/Label_data", uStack_68);
            pTVar2 = pTVar2.Find(pSVar18);
            pUVar19 = pTVar2.GetComponent<UILabel>();
            pUVar16[uVar26].mLbValue = pUVar19;
            pTVar2 = this.transform;
            uStack_6c = uVar25;
            pSVar18 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}/Group_Fx", uStack_6c);
            pTVar2 = pTVar2.Find(pSVar18);
            pGVar24 = pTVar2.gameObject;
            ppGVar28 = pUVar16[uVar26].mGoFx;
            ppGVar28 = pGVar24;
            UtilityClass.SetActiveSafe(pGVar24, false);
            if ((pUVar16.Length) <= (uVar26))
            {
                break;
            }
            pGVar24 = ppGVar28;
            pUVar21 = pGVar24.GetComponentsInChildren<UIWidget>();
            uVar27 = 0;
            while (true)
            {
                if ((pUVar21.Length) <= (uVar27))
                {
                    break;
                }
                pUVar29 = pUVar21[uVar27];
                pUVar29.alpha = 0;
                uVar27 = (uVar27) + (1);
            }
            pTVar2 = this.transform;
            uStack_64 = uVar25;
            pSVar18 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}", uStack_64);
            pTVar2 = pTVar2.Find(pSVar18);
            pUVar22 = pTVar2.GetComponentsInChildren<UIPlayTween>();
            uVar25 = pUVar16.Length;
            pUVar16[uVar26].mPts = pUVar22;
            pSVar23 = pUVar22[0].GetComponentsInChildren<UITweener>(true);
            uVar25 = 0;
            while (true)
            {
                if ((pSVar23.Length) <= (uVar25))
                {
                    break;
                }
                pSVar23[uVar25].enabled = false;
                uVar25 = (uVar25) + (1);
            }
            uVar26 = (uVar26) + (1);
        }
        return new();
    }

    public void InitStreak()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Streak/DropList/Menu0");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, () => this.DoEnchant(1));
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0211");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Streak/DropList/Menu1");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, () => this.DoEnchant(2));
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0212");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Streak/DropList/Menu2");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, () => this.DoEnchant(3));
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0213");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Streak/DropList/Menu3");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, () => this.DoEnchant(15));
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0265");
        pUVar4.text = pSVar6;
        return;
    }

    public void SetButtonState(bool IBEJNDEPHKK)
    {
        GameObject pGVar2;
        bool LNENGBAHBKI;
        UIToggle pUVar3;

        pGVar2 = this.LKGIEOALAFD.gameObject;
        if (IBEJNDEPHKK)
        {
            UtilityClass.SetActiveSafe(pGVar2, true);
            pUVar3 = this.BBDEMLDDPPJ.mTgStreak;
            pGVar2 = pUVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.KCECELGHOIA.gameObject;
            LNENGBAHBKI = false;
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar2, false);
            pUVar3 = this.BBDEMLDDPPJ.mTgStreak;
            pGVar2 = pUVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pGVar2 = this.KCECELGHOIA.gameObject;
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
        this.SetButtonBlock((this.HNPCLHNFPLB) != (0));
        return;
    }

    public void DoEnchant(int BGDICALCJGN)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        int iVar4;
        TableManager this_00;
        NetworkManager this_02;
        HttpData_SetEquipmentEnchant this_03;
        GameObject BGPFPBHEKJL;
        EquipmentObj GStack_d0;
        EquipmentGradeTable GStack_88;

        this_00 = TableManager.Instance;
        GStack_88 = this_00.GetEquipmentGrade(this.IADMJNAMAEE.mGrade, this.IADMJNAMAEE.mEnchantLevel);
        iVar2 = this.IADMJNAMAEE.mEnchantLevel;
        iVar1 = (GStack_88.mEnchant_max_level) - (iVar2);
        if (((iVar2) + (BGDICALCJGN)) <= (GStack_88.mEnchant_max_level))
        {
            iVar1 = BGDICALCJGN;
        }
        this.HNPCLHNFPLB = iVar1;
        GStack_d0 = this.IADMJNAMAEE;
        iVar4 = this.GetCost(GStack_d0);
        bVar3 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar4);
        if (bVar3)
        {
            this_02 = NetworkManager.Instance;
            iVar4 = this.IADMJNAMAEE.mUID;
            this_03 = new(iVar4);
            this_02.SendPacket<HttpData_SetEquipmentEnchant>(this_03, this.ReceiveEnchant, true);
        }
        else
        {
            UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, () => this.SetButtonBlock(false));
            this.SetButtonState(false);
            this.HNPCLHNFPLB = 0;
        }
        BGPFPBHEKJL = this.BBDEMLDDPPJ.mGoDropList;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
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
                if ((ppSVar3.tweenGroup) == (0xb))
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

    public void SetEquipInfo(EquipmentObj DKEENLDPPDI)
    {
        int iVar3;
        bool bVar4;
        TableManager pTVar5;
        string pSVar6;
        UserInfo pUVar9;
        GameObject[] pGVar10;
        Stat[] pUVar11;
        int[] pIVar12;
        UILabel pUVar13;
        GameObject pGVar14;
        UIGrid pUVar15;
        int uVar16;
        EEQUIPMENT_STAT_TYPE[] pGVar18;
        UISprite pUVar19;
        EquipmentOptionStr GVar21;
        CharacterObj GStack_380;
        int uVar17;

        pTVar5 = TableManager.Instance;
        var auStack_2c0 = pTVar5.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pUVar19 = this.DHEDJLPOAMA.mSpSet;
        UIUtilityClass.SetSprite_EquipSetOption(pUVar19, auStack_2c0.mSetType);
        pUVar19 = this.DHEDJLPOAMA.mSpBack;
        pSVar6 = UIUtilityClass.GetSpriteName_EquipBackground(DKEENLDPPDI.mSub_opt_value_list.Length);
        pUVar19.spriteName = pSVar6;
        UIUtilityClass.SetCommonRsc(this.DHEDJLPOAMA.mSpIcon, auStack_2c0.mResource);
        pUVar13 = this.DHEDJLPOAMA.mLbName;
        var GStack_170 = DKEENLDPPDI;
        pSVar6 = UIUtilityClass.GetEquipName(GStack_170);
        pUVar13.text = pSVar6;
        uVar16 = 0;
        while (true)
        {
            pGVar10 = this.DHEDJLPOAMA.mGoGrades;
            if ((pGVar10.Length) <= (uVar16))
            {
                break;
            }
            pGVar10 = this.DHEDJLPOAMA.mGoGrades;
            pGVar14 = pGVar10[uVar16];
            UtilityClass.SetActiveSafe(pGVar14, false);
            uVar16 = (uVar16) + (1);
        }
        if (((auStack_2c0.mSlot) != EEQUIPMENT_SLOT.SET_STONE) && ((0) < (auStack_2c0.mGrade)))
        {
            uVar17 = 0;
            do
            {
                pGVar10 = this.DHEDJLPOAMA.mGoGrades;
                if ((uVar17) < (pGVar10.Length))
                {
                    pGVar10 = this.DHEDJLPOAMA.mGoGrades;
                    pGVar14 = pGVar10[uVar17];
                    UtilityClass.SetActiveSafe(pGVar14, true);
                }
                uVar17 = (uVar17) + (1);
            } while ((auStack_2c0.mGrade) != (uVar17));
        }
        pUVar15 = this.DHEDJLPOAMA.mGridGrade;
        pUVar15.Reposition();
        pUVar13 = this.DHEDJLPOAMA.mLbEnchant;
        pSVar6 = UtilityClass.StrFormat("+{0}", DKEENLDPPDI.mEnchantLevel);
        pUVar13.text = pSVar6;
        var bVar1 = DKEENLDPPDI.mMain_opt_type;
        pUVar13 = this.DHEDJLPOAMA.mStat_main.mLbName;
        if ((bVar1) == (EEQUIPMENT_STAT_TYPE.NONE))
        {
            pGVar14 = pUVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar14, false);
        }
        else
        {
            pSVar6 = UIUtilityClass.GetDescription_StatName(bVar1);
            pUVar13.text = pSVar6;
            pUVar13 = this.DHEDJLPOAMA.mStat_main.mLbValue;
            pSVar6 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mMain_opt_type, DKEENLDPPDI.mMain_opt_value);
            pUVar13.text = pSVar6;
        }
        uVar17 = 0;
        do
        {
            pUVar11 = this.DHEDJLPOAMA.mStat_subs;
            iVar3 = DKEENLDPPDI.mSub_opt_type_list.Length;
            var this_01 = pUVar11[uVar17].mLbName;
            pGVar14 = this_01.gameObject;
            if ((uVar17) < (iVar3))
            {
                UtilityClass.SetActiveSafe(pGVar14, true);
                pUVar11 = this.DHEDJLPOAMA.mStat_subs;
                pGVar18 = DKEENLDPPDI.mSub_opt_type_list;
                pUVar13 = pUVar11[uVar17].mLbName;
                bVar1 = pGVar18[uVar17];
                pSVar6 = UIUtilityClass.GetDescription_StatName(bVar1);
                pUVar13.text = pSVar6;
                pUVar11 = this.DHEDJLPOAMA.mStat_subs;
                pGVar18 = DKEENLDPPDI.mSub_opt_type_list;
                pUVar13 = pUVar11[uVar17].mLbValue;
                pIVar12 = DKEENLDPPDI.mSub_opt_value_list;
                var pMVar8 = UIUtilityClass.GetDescription_StatValue_1(pGVar18[uVar17], pIVar12[uVar17]);
                pUVar13.text = pMVar8;
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar14, false);
            }
            uVar17 = (uVar17) + (1);
        } while ((uVar17) != (4));
        bVar4 = this.IsMaximum();
        if (bVar4)
        {
            pUVar13 = this.DHEDJLPOAMA.mLbStat_next;
            pGVar14 = pUVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar14, false);
            pGVar14 = this.HLJMKALEHPK.gameObject;
            UtilityClass.SetActiveSafe(pGVar14, false);
            pGVar14 = this.EHCIBIPBBDI.gameObject;
        }
        else
        {
            var GStack_1b8 = DKEENLDPPDI;
            this.SetAddOption(GStack_1b8);
            pUVar13 = this.HLJMKALEHPK;
            var GStack_200 = DKEENLDPPDI;
            var iStack_64 = this.GetCost(GStack_200);
            pSVar6 = Inlined.FUN_024e6208(iStack_64, "N0");
            pUVar13.text = pSVar6;
            if ((DKEENLDPPDI.mMain_opt_type) != (0))
            {
                pTVar5 = TableManager.Instance;
                GVar21 = pTVar5.GetEquipmentOption(auStack_2c0.mEnchant_option_id, DKEENLDPPDI.mMain_opt_type);
                iVar3 = DKEENLDPPDI.mMain_opt_value;
                pUVar13 = this.DHEDJLPOAMA.mLbStat_next;
                bVar1 = DKEENLDPPDI.mMain_opt_type;
                pSVar6 = UIUtilityClass.GetDescription_StatValue_1(bVar1, (iVar3) + (GVar21.mValueMin));
                pUVar13.text = pSVar6;
                if ((DKEENLDPPDI.mUse_char_uid) != (0))
                {
                    pUVar9 = UserInfo.Instance;
                    var GStack_128 = pUVar9.GetCharObj(DKEENLDPPDI.mUse_char_uid);
                    var uVar17_00 = Inlined.FUN_01a25264(GStack_128);
                    if (uVar17_00)
                    {
                        pUVar9 = UserInfo.Instance;
                        GStack_380 = GStack_128;
                        pUVar9.UpdateCharDictInfo(GStack_380);
                    }
                }
                pGVar14 = this.DHEDJLPOAMA.mGobjWorldBoss;
                if ((pGVar14) != (null))
                {
                    pGVar14.SetActive((auStack_2c0.mIsWorldBoss) != (false));
                    return;
                }
                return;
            }
            pUVar13 = this.DHEDJLPOAMA.mLbStat_next;
            pGVar14 = pUVar13.gameObject;
        }
        UtilityClass.SetActiveSafe(pGVar14, false);
        if ((DKEENLDPPDI.mUse_char_uid) != (0))
        {
            pUVar9 = UserInfo.Instance;
            var GStack_128 = pUVar9.GetCharObj(DKEENLDPPDI.mUse_char_uid);
            var uVar17_00 = Inlined.FUN_01a25264(GStack_128);
            if (uVar17_00)
            {
                pUVar9 = UserInfo.Instance;
                GStack_380 = GStack_128;
                pUVar9.UpdateCharDictInfo(GStack_380);
            }
        }
        pGVar14 = this.DHEDJLPOAMA.mGobjWorldBoss;
        if ((pGVar14) != (null))
        {
            pGVar14.SetActive((auStack_2c0.mIsWorldBoss) != (false));
            return;
        }
        return;
    }

    public void SetStreakInfo()
    {
        bool bVar2;
        TableManager this_00;
        string pSVar3;
        GameObject pGVar4;
        UILabel pUVar5;
        int iStack_34;

        pGVar4 = this.ABENJEIAPCI.mGo;
        if ((this.HNPCLHNFPLB) < (1))
        {
            UtilityClass.SetActiveSafe(pGVar4, false);
            pUVar5 = this.DHEDJLPOAMA.mLbName;
            pGVar4 = pUVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, true);
            return;
        }
        UtilityClass.SetActiveSafe(pGVar4, true);
        pUVar5 = this.ABENJEIAPCI.mLbInfo;
        bVar2 = pUVar5 != null;
        if (bVar2)
        {
            this_00 = TableManager.Instance;
            pSVar3 = this_00.GetDescription("guardianmanage_0220");
            pUVar5 = this.ABENJEIAPCI.mLbInfo;
            iStack_34 = this.HNPCLHNFPLB;
            pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_34);
            pUVar5.text = pSVar3;
        }
        pUVar5 = this.DHEDJLPOAMA.mLbName;
        pGVar4 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        return;
    }

    public int GetCost(EquipmentObj DKEENLDPPDI)
    {
        TableManager this_00;
        EquipmentGradeTable GStack_78;
        this_00 = TableManager.Instance;
        GStack_78 = this_00.GetEquipmentGrade(DKEENLDPPDI.mGrade, DKEENLDPPDI.mEnchantLevel);
        return GStack_78.mEnchant_price;
    }

    public bool IsMaximum()
    {
        TableManager this_00;
        EquipmentGradeTable GStack_78;

        this_00 = TableManager.Instance;
        GStack_78 = this_00.GetEquipmentGrade(this.IADMJNAMAEE.mGrade, this.IADMJNAMAEE.mEnchantLevel);
        return (this.IADMJNAMAEE.mEnchantLevel) == (GStack_78.mEnchant_max_level);
    }

    public void ReceiveEnchant(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        bool bVar3;
        UserInfo this_00;
        Dictionary<string, object> MGNOGPGEAGL;
        GameObject BGPFPBHEKJL;
        IEnumerator routine;
        
        bVar3 = GDCDAPAAKAG.ContainsKey("equipment");
        if (!(bVar3))
        {
            return;
        }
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
            if ((0) < (this.HNPCLHNFPLB))
            {
                this.SetButtonState(true);
            }
            this.SetButtonBlock(true);
            SoundHelper.Play("se_ui_equipment_reinforce01", 0.0f);
            Time.timeScale = 1.5f;
            if ((iVar1) == (auStack_d8.mEnchantLevel))
            {
                var auStack_170 = uStack_50;
                routine = this.StartEffect_Fail(auStack_170);
            }
            else
            {
                this.HNPCLHNFPLB = (this.HNPCLHNFPLB) + (-(1));
                var auStack_120 = uStack_50;
                routine = this.StartEffect_Success(auStack_120);
            }
            this.StartCoroutine(routine);
            return;
        }
    }

    public void SetAddOption(EquipmentObj DKEENLDPPDI)
    {
        GameObject pGVar2;
        TableManager this_00;
        string LNENGBAHBKI;
        string ppSVar3;
        UILabel this_01;
        int iVar4;

        iVar4 = DKEENLDPPDI.mEnchantLevel;
        if ((((iVar4) + (1)) < (0xf)) && ((((iVar4) + (1)) % (3)) == (0)))
        {
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) < (((iVar4) + (1)) / (3)))
            {
                pGVar2 = this.EHCIBIPBBDI.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
                this_01 = this.EHCIBIPBBDI;
                this_00 = TableManager.Instance;
                ppSVar3 = "guardianmanage_0139";
                LNENGBAHBKI = this_00.GetDescription(ppSVar3);
                if ((this_01) != (null))
                {
                    this_01.text = LNENGBAHBKI;
                    return;
                }
                return;
            }
        }
        if ((((iVar4) + (1)) % (3)) == (0))
        {
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) < (((iVar4) + (1)) / (3)))
            {
                iVar4 = DKEENLDPPDI.mEnchantLevel;
                pGVar2 = this.EHCIBIPBBDI.gameObject;
                if ((iVar4) != (0xe))
                {
                    UtilityClass.SetActiveSafe(pGVar2, false);
                    return;
                }
            }
            else
            {
                pGVar2 = this.EHCIBIPBBDI.gameObject;
            }
        }
        else
        {
            pGVar2 = this.EHCIBIPBBDI.gameObject;
            if ((iVar4) != (0xe))
            {
                UtilityClass.SetActiveSafe(pGVar2, false);
                return;
            }
        }
        UtilityClass.SetActiveSafe(pGVar2, true);
        this_01 = this.EHCIBIPBBDI;
        this_00 = TableManager.Instance;
        ppSVar3 = "guardianmanage_0081";
        LNENGBAHBKI = this_00.GetDescription(ppSVar3);
        if ((this_01) != (null))
        {
            this_01.text = LNENGBAHBKI;
            return;
        }
        return;
    }

    public IEnumerator StartEffect_Fail(EquipmentObj equipObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        WaitForSeconds pWVar3 = null;
        int iVar4 = 0;
        UI_Char_Equip_Enchant this_00;
        GameObject pGVar5;
        UILabel this_01;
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
                        Inlined.FUN_00f062ec(this_00.JGHMIKGHKKL);
                        this_01 = this_00.DHEDJLPOAMA.mLbName;
                        pGVar5 = this_01.gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        pWVar3 = this_00.NDPNAIEOBFH;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar3;
                        yield return HNDLHAEMIJF; continue;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        SoundHelper.Play("se_ui_equipment_reinforce03", 0.0f);
                        var auStack_78 = equipObj;
                        GStack_c0 = auStack_78;
                        this_00.SetCorrection(GStack_c0);
                        pWVar3 = this_00.ILBIGLKBPMH;
                        iVar4 = 2;
                        break;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        pGVar5 = this_00.ABENJEIAPCI.mGo;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        pWVar3 = this_00.ICEPHHFDIFL;
                        iVar4 = 3;
                        break;
                    case 3:
                        DKPPOLODFOJ = -(1);
                        Time.timeScale = 1.0f;
                        auStack_78 = equipObj;
                        GStack_108 = auStack_78;
                        this_00.EndEffect(GStack_108);
                        yield break;
                }
                DKPPOLODFOJ = iVar4;
                HNDLHAEMIJF = pWVar3;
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
        bool bVar2;
        string LNENGBAHBKI;
        TableManager this_00;
        GameObject BGPFPBHEKJL;
        WaitForSeconds pWVar4 = null;
        int iVar5 = 0;
        UI_Char_Equip_Enchant this_01;
        UILabel pUVar6;
        EquipmentObj GStack_200;
        EquipmentGradeTable GStack_1b8;
        EquipmentObj GStack_170;
        EquipmentObj GStack_e0;
        EquipmentObj GStack_98;

        while (true)
        {
            if ((DKPPOLODFOJ) < (5))
            {
                this_01 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        Inlined.FUN_00f062ec(this_01.OAJBEDDHDBP);
                        pUVar6 = this_01.DHEDJLPOAMA.mLbName;
                        BGPFPBHEKJL = pUVar6.gameObject;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                        GStack_98 = this_01.IADMJNAMAEE;
                        GStack_e0 = equipObj;
                        this_01.SetStatEffect(GStack_98, GStack_e0);
                        pWVar4 = this_01.OOBNAMFHKCG;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar4;
                        yield return HNDLHAEMIJF; continue;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        pUVar6 = this_01.DHEDJLPOAMA.mLbEnchant;
                        LNENGBAHBKI = UtilityClass.StrFormat("+{0}", equipObj.mEnchantLevel);
                        pUVar6.text = LNENGBAHBKI;
                        UtilityClass.SetActiveSafe(this_01.ABENJEIAPCI.mGo, false);
                        SoundHelper.Play("se_ui_equipment_reinforce02", 0.0f);
                        pWVar4 = this_01.DGAPLKGJCIN;
                        iVar5 = 2;
                        break;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        var aiStack_128 = equipObj;
                        GStack_170 = aiStack_128;
                        this_01.SetEquipInfo(GStack_170);
                        iVar1 = equipObj.mEnchantLevel;
                        this_00 = TableManager.Instance;
                        GStack_1b8 = this_00.GetEquipmentGrade(this_01.IADMJNAMAEE.mGrade, this_01.IADMJNAMAEE.mEnchantLevel);
                        if ((iVar1) < (GStack_1b8.mEnchant_max_level))
                        {
                            pWVar4 = this_01.OBFDEDGEJIF;
                            iVar5 = 3;
                        }
                        else
                        {
                            pWVar4 = this_01.FBMPCLPPBJE;
                            iVar5 = 4;
                        }
                        break;
                    default:
                        DKPPOLODFOJ = -(1);
                        Time.timeScale = 1.0f;
                        aiStack_128 = equipObj;
                        GStack_200 = aiStack_128;
                        this_01.EndEffect(GStack_200);
                        yield break;
                }
                DKPPOLODFOJ = iVar5;
                HNDLHAEMIJF = pWVar4;
                bVar2 = true;
            }
            else
            {
                bVar2 = false;
            }
            if (bVar2)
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

    public void EndEffect(EquipmentObj DKEENLDPPDI)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Char this_00;
        IEnumerator routine;
        GameObject BGPFPBHEKJL;
        UILabel this_02;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_00.Refresh_1();
        var auStack_98 = DKEENLDPPDI;
        this.SetData(auStack_98);
        bVar2 = this.IsMaximum();
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            var this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken) as UI_Char_Equip_Awaken;
            var MStack_128 = DKEENLDPPDI;
            this_01.SetData(MStack_128);
            routine = this.DeleteThisUi();
            this.StartCoroutine(routine);
        }
        else if (this.HNPCLHNFPLB < 1)
        {
            this.SetButtonState(false);
            this_02 = this.DHEDJLPOAMA.mLbName;
            BGPFPBHEKJL = this_02.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this.SetButtonBlock(false);
        }
        else
        {
            this.DoEnchant(this.HNPCLHNFPLB);
        }
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }

    public void SetStatEffect(EquipmentObj FLDJNIDHDFD, EquipmentObj IOHOELNJJKO)
    {
        GameObject BGPFPBHEKJL;
        GameObject pGVar2;
        UIPlayTween[] pUVar3;
        Stat[] pUVar4;
        int[] pIVar5;
        int uVar6;
        UILabel this_00;
        int[] pIVar7;

        pGVar2 = this.DHEDJLPOAMA.mStat_main.mGoFx;
        UtilityClass.SetActiveSafe(pGVar2, true);
        uVar6 = 0;
        while (true)
        {
            pUVar3 = this.DHEDJLPOAMA.mStat_main.mPts;
            if ((pUVar3.Length) <= (uVar6))
            {
                break;
            }
            pUVar3 = this.DHEDJLPOAMA.mStat_main.mPts;
            pUVar3[uVar6].Play(true);
            uVar6 = (uVar6) + (1);
        }
        if ((FLDJNIDHDFD.mSub_opt_type_list.Length) < (IOHOELNJJKO.mSub_opt_type_list.Length))
        {
            pUVar4 = this.DHEDJLPOAMA.mStat_subs;
            uVar6 = (IOHOELNJJKO.mSub_opt_type_list.Length) - (1);
            this_00 = pUVar4[uVar6].mLbName;
            pUVar3 = pUVar4[uVar6].mPts;
            pGVar2 = pUVar4[uVar6].mGoFx;
            BGPFPBHEKJL = this_00.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this_00.Invalidate(false);
            UtilityClass.SetActiveSafe(pGVar2, true);
            uVar6 = 0;
            while (true)
            {
                if ((pUVar3.Length) <= (uVar6))
                {
                    break;
                }
                pUVar3[uVar6].Play(true);
                uVar6 = (uVar6) + (1);
            }
        }
        uVar6 = 0;
        do
        {
            if ((FLDJNIDHDFD.mSub_opt_value_list.Length) <= (uVar6))
            {
                return;
            }
            pIVar5 = FLDJNIDHDFD.mSub_opt_value_list;
            pIVar7 = IOHOELNJJKO.mSub_opt_value_list;
            if ((pIVar5[uVar6]) != (pIVar7[uVar6]))
            {
                pUVar4 = this.DHEDJLPOAMA.mStat_subs;
                pGVar2 = pUVar4[uVar6].mGoFx;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pUVar4 = this.DHEDJLPOAMA.mStat_subs;
                pUVar3 = pUVar4[uVar6].mPts;
                pUVar3[1].Play(true);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public IEnumerator DeleteThisUi()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        MethodInfo extraout_x1;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Enchant);
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}