using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Relic_Trans : BaseSubUI
{
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private Mat GGNOOIAMCLA;
    private Mat NLPOBBCNCJI;
    private GameObject[] BPBCGCCPDHF;
    private UILabel IJNGANLJIPE;
    private Effect GCLJANJBAHG;
    private GameObject[] LDJIHFENCFO;
    private Effect OAJBEDDHDBP;
    private Effect JGHMIKGHKKL;
    private Effect EMMJHCHNBKF;
    private GameObject[] JOLIJLEFPIC;
    private TweenAlpha PGGAKAFLKFK;
    private TweenAlpha KPHKGAHIIDK;
    private Stat[] OGELHBGPHBJ;
    private UILabel PMMGHCAMOFN;
    private GameObject DNFLBBJKEIA;
    private bool AONKEDEMDPK;

    public enum eSTATE
    {
        SUCCESS = 0,
        FAIL = 1
    }

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public struct Mat
    {
        public UILabel mLbNeed;
        public UILabel mLbCur_enough;
        public UILabel mLbCur_notEnough;
        public UISprite mSpIcon;
        public UILabel mLbName;
        public Transform mTooltipPos;
        public UIEventTrigger mEt;
    }

    public struct Effect
    {
        public UIPlayTween mPt;
        public ParticleSystem[] mPss;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        GameObject pGVar7;
        List<EventDelegate> pLVar9;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0214");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Trans");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickEnchant);
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label_Trans");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0202");
        pUVar2.text = pSVar4;
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Dimmed");
        pGVar7 = pTVar1.gameObject;
        this.DNFLBBJKEIA = pGVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_guide");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x272f4, false, null);
            return;
        });
        this.InitEnchantInfo();
        this.InitStats();
        this.InitEffects();
        this.InitMats();
        this.InitInfo();
        return;
    }

    public override void CustomBackFunction()
    {
        if ((this.AONKEDEMDPK) != (false))
        {
            return;
        }
        this.ClickClose();
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Relic_Trans);
        return;
    }

    public void ClickEnchant()
    {
        int CFGEJKFCILB;
        int NBFKAKBLABM;
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox pCVar3;
        string pSVar4;
        ItemTableStr GStack_108;

        pTVar2 = TableManager.Instance;
        CFGEJKFCILB = this.IADMJNAMAEE.mEnchantLevel;
        var auStack_b8 = pTVar2.GetEquipmentRelicTable(this.IADMJNAMAEE.mID, CFGEJKFCILB);
        NBFKAKBLABM = auStack_b8.mBase_core_id;
        var auStack_68 = auStack_b8;
        bVar1 = this.IsEnoughMats(auStack_68);
        if (bVar1)
        {
            pTVar2 = TableManager.Instance;
            var auStack_b8_00 = pTVar2.GetEquipmentGrade(this.IADMJNAMAEE.mGrade, this.IADMJNAMAEE.mEnchantLevel);
            bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, auStack_b8_00.mEnchant_price);
            if (bVar1)
            {
                pTVar2 = TableManager.Instance;
                var auStack_b8_01 = pTVar2.GetItemInfo(NBFKAKBLABM);
                var itemTable1 = auStack_b8_01;
                pTVar2 = TableManager.Instance;
                GStack_108 = pTVar2.GetItemInfo(auStack_b8_01.mCommonRscTableId);
                var itemTable2 = GStack_108;
                pCVar3 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                pSVar4 = pTVar2.GetDescription("guardianmanage_0218");
                pCVar3.ShowYesNo(pSVar4, string.Empty, string.Empty, (IHDIMAPMCNH) =>
                {
                    int JAGHDFJPDEE;
                    int EOLNKLFFCAM;
                    int GLDIJOFMHKN;
                    NetworkManager this_00;
                    HttpData_SetEquipmentRelicEnchant this_01;

                    if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = NetworkManager.Instance;
                    JAGHDFJPDEE = itemTable1.mTableID;
                    EOLNKLFFCAM = itemTable2.mTableID;
                    GLDIJOFMHKN = this.IADMJNAMAEE.mUID;
                    this_01 = new(JAGHDFJPDEE, EOLNKLFFCAM, GLDIJOFMHKN);
                    this_00.SendPacket<HttpData_SetEquipmentRelicEnchant>(this_01, this.ReceiveSetEquipmentRelicEnchant, true);
                    return;
                });
            }
            else
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
            }
        }
        else
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription("guardianmanage_0217");
            pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, null);
        }
        return;
    }

    public void InitEffects()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        ParticleSystem[] pUVar3;
        GameObject[] pGVar4;
        string pSVar6;
        GameObject pGVar7;
        TweenAlpha pTVar10;
        int uVar11;
        int iStack_68;
        int iStack_64;

        this.GCLJANJBAHG.mPt = null;
        this.GCLJANJBAHG.mPss = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Base/Fx_Empty");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.GCLJANJBAHG.mPt = pUVar2;
        pUVar3 = pUVar2.GetComponentsInChildren<ParticleSystem>();
        this.GCLJANJBAHG.mPss = pUVar3;
        this.OAJBEDDHDBP.mPt = null;
        this.OAJBEDDHDBP.mPss = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Base/Fx_Playing");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.OAJBEDDHDBP.mPt = pUVar2;
        pUVar3 = pUVar2.GetComponentsInChildren<ParticleSystem>();
        this.OAJBEDDHDBP.mPss = pUVar3;
        pGVar4 = new GameObject[3];
        this.LDJIHFENCFO = pGVar4;
        uVar11 = 0;
        while (true)
        {
            if ((pGVar4.Length) <= (uVar11))
            {
                break;
            }
            pGVar4 = this.LDJIHFENCFO;
            pTVar1 = this.transform;
            iStack_64 = (uVar11) + (1);
            pSVar6 = UtilityClass.StrFormat("Base/Group_Trans/Base/Fx_Empty/Slot {0}", iStack_64);
            pTVar1 = pTVar1.Find(pSVar6);
            pGVar7 = pTVar1.gameObject;
            pGVar4[uVar11] = pGVar7;
            pGVar4 = this.LDJIHFENCFO;
            uVar11 = (uVar11) + (1);
        }
        pGVar4 = new GameObject[3];
        this.JOLIJLEFPIC = pGVar4;
        uVar11 = 0;
        while (true)
        {
            if ((pGVar4.Length) <= (uVar11))
            {
                break;
            }
            pGVar4 = this.JOLIJLEFPIC;
            pTVar1 = this.transform;
            iStack_68 = (uVar11) + (1);
            pSVar6 = UtilityClass.StrFormat("Base/Group_Trans/Base/Fx_Playing/Slot {0}", iStack_68);
            pTVar1 = pTVar1.Find(pSVar6);
            pGVar7 = pTVar1.gameObject;
            pGVar4[uVar11] = pGVar7;
            pGVar4 = this.JOLIJLEFPIC;
            uVar11 = (uVar11) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Base/Fx_Playing/Ring");
        pTVar10 = pTVar1.GetComponent<TweenAlpha>();
        this.PGGAKAFLKFK = pTVar10;
        this.JGHMIKGHKKL.mPt = null;
        this.JGHMIKGHKKL.mPss = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Base/Fx_Playing_Failed");
        if ((pTVar1) != (null))
        {
            pUVar2 = pTVar1.GetComponent<UIPlayTween>();
            this.JGHMIKGHKKL.mPt = pUVar2;
            pUVar3 = pUVar2.GetComponentsInChildren<ParticleSystem>();
            this.JGHMIKGHKKL.mPss = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Base/Group_Trans/Base/Fx_Playing_Failed/SunBurst 4");
            pTVar10 = pTVar1.GetComponent<TweenAlpha>();
            this.KPHKGAHIIDK = pTVar10;
            this.EMMJHCHNBKF.mPt = null;
            this.EMMJHCHNBKF.mPss = null;
            pTVar1 = this.transform;
            if ((pTVar1) != (null))
            {
                pTVar1 = pTVar1.Find("Base/Group_Trans/Base/Fx_Playing_Failed-End");
                pUVar2 = pTVar1.GetComponent<UIPlayTween>();
                this.EMMJHCHNBKF.mPt = pUVar2;
                if ((pUVar2) != (null))
                {
                    pUVar3 = pUVar2.GetComponentsInChildren<ParticleSystem>();
                    this.EMMJHCHNBKF.mPss = pUVar3;
                    return;
                }
            }
        }
    }

    public void InitEnchantInfo()
    {
        GameObject[] pGVar1;
        Transform pTVar2;
        string n;
        GameObject pGVar3;
        int uVar6;
        int iStack_54;

        pGVar1 = new GameObject[3];
        this.BPBCGCCPDHF = pGVar1;
        uVar6 = 0;
        while (true)
        {
            if ((pGVar1.Length) <= (uVar6))
            {
                return;
            }
            pGVar1 = this.BPBCGCCPDHF;
            pTVar2 = this.transform;
            iStack_54 = (uVar6) + (1);
            n = UtilityClass.StrFormat("Base/Group_Trans/Base/{0}", iStack_54);
            pTVar2 = pTVar2.Find(n);
            pGVar3 = pTVar2.gameObject;
            if ((pGVar1) == (null))
            {
                break;
            }
            pGVar1[uVar6] = pGVar3;
            pGVar1 = this.BPBCGCCPDHF;
            uVar6 = (uVar6) + (1);
        }
    }

    public void InitInfo()
    {
        Transform pTVar1;
        UILabel pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Label_data_Notice");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.IJNGANLJIPE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Cost/Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar2;
        return;
    }

    public void InitMats()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager this_00;
        string LNENGBAHBKI;
        UISprite pUVar3;
        UIEventTrigger pUVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot1/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("guardianmanage_0215");
        pUVar2.text = LNENGBAHBKI;
        this.GGNOOIAMCLA.mEt = null;
        this.GGNOOIAMCLA.mTooltipPos = null;
        this.GGNOOIAMCLA.mLbName = null;
        this.GGNOOIAMCLA.mSpIcon = null;
        this.GGNOOIAMCLA.mLbCur_notEnough = null;
        this.GGNOOIAMCLA.mLbCur_enough = null;
        this.GGNOOIAMCLA.mLbNeed = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot1/Label_data/Label_data2");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCur_enough = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot1/Label_data/Label_data3");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCur_notEnough = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot1/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbName = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot1/Label_data");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbNeed = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot1/Item");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.GGNOOIAMCLA.mSpIcon = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot1/TooltipPos");
        this.GGNOOIAMCLA.mTooltipPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot1");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        this.GGNOOIAMCLA.mEt = pUVar4;
        this.NLPOBBCNCJI.mEt = null;
        this.NLPOBBCNCJI.mSpIcon = null;
        this.NLPOBBCNCJI.mLbCur_notEnough = null;
        this.NLPOBBCNCJI.mTooltipPos = null;
        this.NLPOBBCNCJI.mLbName = null;
        this.NLPOBBCNCJI.mLbCur_enough = null;
        this.NLPOBBCNCJI.mLbNeed = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot2/Label_data/Label_data2");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbCur_enough = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot2/Label_data/Label_data3");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbCur_notEnough = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot2/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbName = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot2/Label_data");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbNeed = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot2/Item");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.NLPOBBCNCJI.mSpIcon = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot2/TooltipPos");
        this.NLPOBBCNCJI.mTooltipPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Trans/Slot2");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        this.NLPOBBCNCJI.mEt = pUVar4;
        return;
    }

    public void InitStats()
    {
        Stat[] pUVar1;
        Transform pTVar2;
        string n;
        UILabel pUVar3;
        GameObject BGPFPBHEKJL;
        int uVar5;
        int iStack_64;

        pUVar1 = new Stat[4];
        this.OGELHBGPHBJ = pUVar1;
        uVar5 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar5))
            {
                return;
            }
            pUVar1 = this.OGELHBGPHBJ;
            pTVar2 = this.transform;
            iStack_64 = (uVar5) + (1);
            n = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}", iStack_64);
            pTVar2 = pTVar2.Find(n);
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar5].mLbName = pUVar3;
            pUVar1 = this.OGELHBGPHBJ;
            if ((pUVar1.Length) <= (uVar5))
            {
                break;
            }
            pUVar3 = pUVar1[uVar5].mLbName;
            pTVar2 = pUVar3.transform;
            pTVar2 = pTVar2.Find("Label_data");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar5].mLbValue = pUVar3;
            pUVar1 = this.OGELHBGPHBJ;
            pUVar3 = pUVar1[uVar5].mLbName;
            BGPFPBHEKJL = pUVar3.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            pUVar1 = this.OGELHBGPHBJ;
            uVar5 = (uVar5) + (1);
        }
    }

    public void SetData(EquipmentObj DKEENLDPPDI)
    {
        bool bVar1;
        TableManager this_00;
        EquipmentObj pGVar3;
        UIPlayTween this_01;
        GameObject pGVar6;
        GameObject[] pGVar7;
        EquipmentObj GStack_1a0;
        EquipmentRelicTable GStack_158;
        Mat UStack_100;
        EquipmentRelicTable GStack_c0;
        EquipmentObj GStack_a8;

        this.IADMJNAMAEE = DKEENLDPPDI;
        GStack_a8 = DKEENLDPPDI;
        pGVar3 = GStack_a8;
        this.SetEnchant(pGVar3);
        this.SetStats(pGVar3);
        this_00 = TableManager.Instance;
        pGVar3 = DKEENLDPPDI;
        GStack_c0 = this_00.GetEquipmentRelicTable(DKEENLDPPDI.mID, DKEENLDPPDI.mEnchantLevel);
        UStack_100.mEt = this.GGNOOIAMCLA.mEt;
        UStack_100.mTooltipPos = this.GGNOOIAMCLA.mTooltipPos;
        UStack_100.mLbName = this.GGNOOIAMCLA.mLbName;
        UStack_100.mSpIcon = this.GGNOOIAMCLA.mSpIcon;
        UStack_100.mLbCur_notEnough = this.GGNOOIAMCLA.mLbCur_notEnough;
        UStack_100.mLbCur_enough = this.GGNOOIAMCLA.mLbCur_enough;
        UStack_100.mLbNeed = this.GGNOOIAMCLA.mLbNeed;
        this.SetMat(pGVar3, UStack_100, GStack_c0.mBase_core_id, GStack_c0.mBase_core_count);
        var auStack_140 = this.NLPOBBCNCJI;
        this.SetMat(pGVar3, auStack_140, GStack_c0.mAdditional_item_id, GStack_c0.mAdditional_item_count);
        pGVar6 = this.DNFLBBJKEIA;
        GStack_158.mId = GStack_c0.mId;
        GStack_158.mBase_relic_option_count = GStack_c0.mBase_relic_option_count;
        GStack_158.mBase_core_id = GStack_c0.mBase_core_id;
        GStack_158.mBase_core_count = GStack_c0.mBase_core_count;
        GStack_158.mAdditional_item_id = GStack_c0.mAdditional_item_id;
        GStack_158.mAdditional_item_count = GStack_c0.mAdditional_item_count;
        bVar1 = this.IsEnoughMats(GStack_158);
        pGVar6.SetActive(!bVar1);
        GStack_1a0 = DKEENLDPPDI;
        this.SetInfo(GStack_1a0);
        this.OffAll(this.LDJIHFENCFO);
        pGVar7 = this.LDJIHFENCFO;
        var pUVar5 = pGVar7[DKEENLDPPDI.mEnchantLevel];
        UtilityClass.SetActiveSafe(pUVar5, true);
        this.StartEffect(this.GCLJANJBAHG);
        this.OffAll(this.JOLIJLEFPIC);
        this_01 = this.OAJBEDDHDBP.mPt;
        pGVar6 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, false);
        return;
    }

    public bool IsEnoughMats(EquipmentRelicTable DEADIONBNAE)
    {
        int JCCKOJJLIHL;
        bool bVar1;
        TableManager pTVar2;
        UserInfo pUVar3;
        ItemObj GVar4;
        ItemTableStr GStack_a0;

        pTVar2 = TableManager.Instance;
        GStack_a0 = pTVar2.GetItemInfo(DEADIONBNAE.mBase_core_id);
        JCCKOJJLIHL = GStack_a0.mTableID;
        pUVar3 = UserInfo.Instance;
        GVar4 = pUVar3.GetItemObj(JCCKOJJLIHL);
        if ((GVar4.mCount) < (DEADIONBNAE.mBase_core_count))
        {
            bVar1 = false;
        }
        else
        {
            pTVar2 = TableManager.Instance;
            GStack_a0 = pTVar2.GetItemInfo(DEADIONBNAE.mAdditional_item_id);
            pUVar3 = UserInfo.Instance;
            GVar4 = pUVar3.GetItemObj(GStack_a0.mTableID);
            bVar1 = (DEADIONBNAE.mAdditional_item_count) <= (GVar4.mCount);
        }
        return bVar1;
    }

    public void OffAll(GameObject[] FJAHFJJEFHD)
    {
        GameObject BGPFPBHEKJL;
        int uVar2;

        uVar2 = 0;
        while (true)
        {
            if ((FJAHFJJEFHD.Length) <= (uVar2))
            {
                break;
            }
            BGPFPBHEKJL = FJAHFJJEFHD[uVar2];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            uVar2 = (uVar2) + (1);
        }
        return;
    }

    public void SetEnchant(EquipmentObj DKEENLDPPDI)
    {
        int iVar1;
        GameObject[] pGVar3;
        GameObject BGPFPBHEKJL;
        int uVar4;

        uVar4 = 0;
        while (true)
        {
            if ((this.BPBCGCCPDHF.Length) <= (uVar4))
            {
                return;
            }
            pGVar3 = this.BPBCGCCPDHF;
            if ((pGVar3.Length) <= (uVar4))
            {
                break;
            }
            BGPFPBHEKJL = pGVar3[uVar4];
            iVar1 = DKEENLDPPDI.mEnchantLevel;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (uVar4) < (iVar1));
            uVar4 = (uVar4) + (1);
        }
    }

    public void SetInfo(EquipmentObj DKEENLDPPDI)
    {
        TableManager pTVar2;
        string pSVar3;
        string ppSVar4;
        UILabel pUVar5;
        EquipmentGradeTable GStack_c0;

        if ((DKEENLDPPDI.mEnchantLevel) == (2))
        {
            pUVar5 = this.IJNGANLJIPE;
            pTVar2 = TableManager.Instance;
            ppSVar4 = "equipment08";
        }
        else
        {
            pUVar5 = this.IJNGANLJIPE;
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) < (4))
            {
                pTVar2 = TableManager.Instance;
                ppSVar4 = "guardianmanage_0139";
            }
            else
            {
                pTVar2 = TableManager.Instance;
                ppSVar4 = "guardianmanage_0216";
            }
        }
        pSVar3 = pTVar2.GetDescription(ppSVar4);
        pUVar5.text = pSVar3;
        pTVar2 = TableManager.Instance;
        GStack_c0 = pTVar2.GetEquipmentGrade(DKEENLDPPDI.mGrade, DKEENLDPPDI.mEnchantLevel);
        var auStack_78 = GStack_c0;
        pUVar5 = this.PMMGHCAMOFN;
        pSVar3 = Inlined.FUN_024e6208(auStack_78.mEnchant_price, "N0");
        pUVar5.text = pSVar3;
        return;
    }

    public void SetMat(EquipmentObj DKEENLDPPDI, Mat JKOLEPDJMCF, int FHNACPOCGOJ, int KIKALIEIIHM)
    {
        TableManager pTVar1;
        UIAtlas LNENGBAHBKI;
        UserInfo this_01;
        GameObject pGVar2;
        UIEventTrigger pUVar5;
        List<EventDelegate> pLVar6;
        UILabel pUVar7;
        UISprite pUVar8;
        string pSVar9;
        CommonRscStr GStack_100;
        ItemTableStr GStack_e0;
        ItemObj GStack_58;
        int iStack_44;

        iStack_44 = KIKALIEIIHM;
        GStack_58.mId = 0;
        GStack_58.mCount = 0;
        var pUStack_60 = JKOLEPDJMCF;
        var mat = pUStack_60;
        pTVar1 = TableManager.Instance;
        GStack_e0 = pTVar1.GetItemInfo(FHNACPOCGOJ);
        var itemTable = GStack_e0;
        pUVar7 = mat.mLbName;
        pTVar1 = TableManager.Instance;
        pSVar9 = itemTable.mNameDescriptionIDStr;
        pSVar9 = UtilityClass.StrFormat("{0}_enter", pSVar9);
        pSVar9 = pTVar1.GetDescription(pSVar9);
        pUVar7.text = pSVar9;
        pTVar1 = TableManager.Instance;
        GStack_100 = pTVar1.GetCommonRscInfo(itemTable.mCommonRscTableId);
        pUVar8 = mat.mSpIcon;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_100.mRsc1);
        pUVar8.atlas = LNENGBAHBKI;
        pUVar8 = mat.mSpIcon;
        pUVar8.spriteName = GStack_100.mRsc1_Sprite;
        pUVar7 = mat.mLbNeed;
        var IPJKHGDPJFJ = Inlined.FUN_024e6208(iStack_44, "N0");
        pSVar9 = UtilityClass.StrFormat("/{0}", IPJKHGDPJFJ);
        pUVar7.text = pSVar9;
        this_01 = UserInfo.Instance;
        GStack_58 = this_01.GetItemObj(itemTable.mTableID);
        pUVar7 = mat.mLbCur_enough;
        pSVar9 = Inlined.FUN_024e6208(GStack_58.mCount, "N0");
        pUVar7.text = pSVar9;
        pUVar7 = mat.mLbCur_notEnough;
        pSVar9 = Inlined.FUN_024e6208(GStack_58.mCount, "N0");
        pUVar7.text = pSVar9;
        pUVar7 = mat.mLbCur_enough;
        pGVar2 = pUVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, (iStack_44) <= (GStack_58.mCount));
        pUVar7 = mat.mLbCur_notEnough;
        pGVar2 = pUVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, (GStack_58.mCount) < (iStack_44));
        pUVar5 = mat.mEt;
        pLVar6 = pUVar5.onPress;
        EventDelegate.Set(pLVar6, () =>
        {
            UIManager this_00;
            UI_Popup_Material_Tooltip_Location this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location) as UI_Popup_Material_Tooltip_Location;
            this_01.Set_1(mat.mTooltipPos, itemTable.mNameStr, itemTable.mDrop_infoStr);
            return;
        });
        pUVar5 = mat.mEt;
        pLVar6 = pUVar5.onRelease;
        EventDelegate.Set(pLVar6, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        return;
    }

    public void SetStats(EquipmentObj DKEENLDPPDI)
    {
        GameObject BGPFPBHEKJL;
        string pSVar3;
        Stat[] pUVar4;
        UILabel pUVar5;
        EEQUIPMENT_STAT_TYPE[] pGVar6;
        int uVar7;
        int[] pIVar9;

        uVar7 = 0;
        while (true)
        {
            pGVar6 = this.IADMJNAMAEE.mSub_opt_type_list;
            if ((pGVar6.Length) <= (uVar7))
            {
                return;
            }
            pUVar4 = this.OGELHBGPHBJ;
            var lVar8 = uVar7;
            pUVar5 = pUVar4[lVar8].mLbName;
            BGPFPBHEKJL = pUVar5.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            pUVar4 = this.OGELHBGPHBJ;
            pGVar6 = this.IADMJNAMAEE.mSub_opt_type_list;
            pUVar5 = pUVar4[lVar8].mLbName;
            var bVar1 = pGVar6[lVar8];
            pSVar3 = UIUtilityClass.GetDescription_StatName(bVar1);
            pUVar5.text = pSVar3;
            pUVar4 = this.OGELHBGPHBJ;
            pGVar6 = this.IADMJNAMAEE.mSub_opt_type_list;
            pUVar5 = pUVar4[lVar8].mLbValue;
            pIVar9 = this.IADMJNAMAEE.mSub_opt_value_list;
            if ((pIVar9.Length) <= (uVar7))
            {
                break;
            }
            pSVar3 = UIUtilityClass.GetDescription_StatValue_1(pGVar6[lVar8], pIVar9[lVar8]);
            pUVar5.text = pSVar3;
            uVar7 = (uVar7) + (1);
        }
    }

    public void StartEffect(Effect FIKNACCLJFO)
    {
        GameObject BGPFPBHEKJL;
        UIPlayTween this_00;
        ParticleSystem[] pPVar2;
        int uVar3;

        pPVar2 = FIKNACCLJFO.mPss;
        this_00 = FIKNACCLJFO.mPt;
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00.Play(true);
        uVar3 = 0;
        while (true)
        {
            if ((pPVar2.Length) <= (uVar3))
            {
                return;
            }
            if ((pPVar2[uVar3]) == (null))
            {
                break;
            }
            pPVar2[uVar3].Play();
            uVar3 = (uVar3) + (1);
        }
    }

    public void ReceiveSetEquipmentRelicEnchant(Dictionary<string, object> GDCDAPAAKAG)
    {
        Dictionary<string, object> GDCDAPAAKAG_00;
        UserInfo this_00;
        EquipmentObj GLFAFGOKOPP;
        UI_Char_Equip_Relic_Trans.eSTATE DJGCFHHJPLL;

        if ((GDCDAPAAKAG) != (null))
        {
            GDCDAPAAKAG_00 = GDCDAPAAKAG["equipment_obj"] as Dictionary<string, object>;
            var auStack_e0 = ServerObjectParser.ParseEquipmentObj(GDCDAPAAKAG_00);
            var uStack_50 = auStack_e0;
            if ((this.IADMJNAMAEE.mEnchantLevel) < (auStack_e0.mEnchantLevel))
            {
                this_00 = UserInfo.Instance;
                var auStack_140 = uStack_50;
                this_00.UpdateEquipment_1(auStack_140);
                SoundHelper.Play("se_ui_relic_reinforce", 0.0f);
                var auStack_190 = uStack_50;
                GLFAFGOKOPP = auStack_190;
                DJGCFHHJPLL = eSTATE.SUCCESS;
            }
            else
            {
                DJGCFHHJPLL = eSTATE.FAIL;
                var auStack_1e0 = auStack_e0;
                GLFAFGOKOPP = auStack_1e0;
            }
            this.StartEffect_1(GLFAFGOKOPP, DJGCFHHJPLL);
            return;
        }
    }

    public void StartEffect_1(EquipmentObj GLFAFGOKOPP, UI_Char_Equip_Relic_Trans.eSTATE DJGCFHHJPLL)
    {
        int uVar1;
        UIManager pUVar4;
        TableManager pTVar5;
        List<EventDelegate> GKMEFHBPPKM;
        GameObject[] pGVar8;

        var aGStack_88 = GLFAFGOKOPP;
        var resultEquipObj = aGStack_88;
        this.AONKEDEMDPK = true;
        this.OffAll(this.LDJIHFENCFO);
        pGVar8 = this.JOLIJLEFPIC;
        uVar1 = resultEquipObj.mEnchantLevel;
        if ((pGVar8) != (null))
        {
            if ((DJGCFHHJPLL) == (eSTATE.SUCCESS))
            {
                var pUVar2 = pGVar8[(uVar1) - (1)];
                UtilityClass.SetActiveSafe(pUVar2, true);
                this.StartEffect(this.OAJBEDDHDBP);
                pUVar4 = UIManager.Instance;
                pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                pTVar5 = TableManager.Instance;
                var aGStack_88_00 = pTVar5.GetEquipmentRelicTable(this.IADMJNAMAEE.mID, this.IADMJNAMAEE.mEnchantLevel);
                this.UpdateMat(aGStack_88_00.mBase_core_id, aGStack_88_00.mBase_core_count);
                this.UpdateMat(aGStack_88_00.mAdditional_item_id, aGStack_88_00.mAdditional_item_count);
                GKMEFHBPPKM = this.PGGAKAFLKFK.onFinished;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;
                    EquipmentObj GStack_b0;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    var auStack_68 = resultEquipObj;
                    GStack_b0 = auStack_68;
                    this.EndEffect(GStack_b0);
                    return;
                });
                return;
            }
            else
            {
                var pUVar2 = pGVar8[uVar1];
                UtilityClass.SetActiveSafe(pUVar2, true);
                this.StartEffect(this.JGHMIKGHKKL);
                pUVar4 = UIManager.Instance;
                pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                pTVar5 = TableManager.Instance;
                var aGStack_88_00 = pTVar5.GetEquipmentRelicTable(this.IADMJNAMAEE.mID, this.IADMJNAMAEE.mEnchantLevel);
                this.UpdateMat(aGStack_88_00.mBase_core_id, aGStack_88_00.mBase_core_count);
                this.UpdateMat(aGStack_88_00.mAdditional_item_id, aGStack_88_00.mAdditional_item_count);
                GKMEFHBPPKM = this.KPHKGAHIIDK.onFinished;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar1;
                    GameObject pGVar2;
                    TableManager this_00;
                    UIPlayTween pUVar4;
                    List<EventDelegate> GKMEFHBPPKM;
                    EquipmentObj pGVar5;
                    
                    this.StartEffect(this.EMMJHCHNBKF);
                    pUVar4 = this.JGHMIKGHKKL.mPt;
                    pGVar2 = pUVar4.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, false);
                    this_00 = TableManager.Instance;
                    pGVar5 = resultEquipObj;
                    var GStack_78 = this_00.GetEquipmentRelicTable(pGVar5.mID, resultEquipObj.mEnchantLevel);
                    var auStack_c0 = pGVar5;
                    var pUStack_d0 = this.GGNOOIAMCLA;
                    var GStack_148 = auStack_c0;
                    var UStack_180 = pUStack_d0;
                    this.SetMat(GStack_148, UStack_180, GStack_78.mBase_core_id, GStack_78.mBase_core_count);
                    var auStack_1c8 = pGVar5;
                    var pUStack_1d0 = this.NLPOBBCNCJI;
                    var GStack_248 = auStack_1c8;
                    var UStack_280 = pUStack_1d0;
                    this.SetMat(GStack_248, UStack_280, GStack_78.mAdditional_item_id, GStack_78.mAdditional_item_count);
                    pGVar2 = this.DNFLBBJKEIA;
                    var GStack_298 = GStack_78;
                    bVar1 = this.IsEnoughMats(GStack_298);
                    pGVar2.SetActive(!bVar1);
                    pUVar4 = this.EMMJHCHNBKF.mPt;
                    GKMEFHBPPKM = pUVar4.onFinished;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        UIManager pUVar2;
                        GameObject BGPFPBHEKJL;
                        UI_Char this_00;
                        UIPlayTween this_01;
                        EquipmentObj GStack_c0;

                        pUVar2 = UIManager.Instance;
                        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                        this_01 = this.EMMJHCHNBKF.mPt;
                        BGPFPBHEKJL = this_01.gameObject;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                        var auStack_78 = resultEquipObj;
                        GStack_c0 = auStack_78;
                        this.SetData(GStack_c0);
                        pUVar2 = UIManager.Instance;
                        this_00 = pUVar2.GetCurrentMainUI() as UI_Char;
                        this_00.Refresh_1();
                        return;
                    });
                    return;
                });
                return;
            }
        }
    }

    public void UpdateMat(int FHNACPOCGOJ, int KIKALIEIIHM)
    {
        TableManager this_00;
        UserInfo pUVar1;
        ItemObj GVar2;
        ItemTableStr GStack_80;
        this_00 = TableManager.Instance;
        GStack_80 = this_00.GetItemInfo(FHNACPOCGOJ);
        pUVar1 = UserInfo.Instance;
        GVar2 = pUVar1.GetItemObj(GStack_80.mTableID);
        pUVar1 = UserInfo.Instance;
        pUVar1.UpdateItem(new() { mId = GVar2.mId, mCount = GVar2.mCount - KIKALIEIIHM });
        return;
    }

    public void EndEffect(EquipmentObj GLFAFGOKOPP)
    {
        UIManager pUVar2;
        UI_Char this_01;
        EquipmentObj GStack_1b8;
        EquipmentObj GStack_170;

        pUVar2 = UIManager.Instance;
        var this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Relic_Trans_Result) as UI_Char_Equip_Relic_Trans_Result;
        var auStack_98 = GLFAFGOKOPP;
        var auStack_128 = auStack_98;
        GStack_170 = this.IADMJNAMAEE;
        this_00.SetData(auStack_128, GStack_170);
        this.AONKEDEMDPK = false;
        if ((GLFAFGOKOPP.mEnchantLevel) < (3))
        {
            GStack_1b8 = GLFAFGOKOPP;
            this.SetData(GStack_1b8);
        }
        else
        {
            this_00.ClickClose();
        }
        pUVar2 = UIManager.Instance;
        this_01 = pUVar2.GetCurrentMainUI() as UI_Char;
        this_01.Refresh_1();
        return;
    }
}