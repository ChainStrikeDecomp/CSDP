using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Trans_Legend : BaseSubUI
{
    private UI_PortraitInfo LHALJGKIHAE;
    private UI_Char_Enchant_MatSlot BIEPMBNKOLB;
    private UILabel PMMGHCAMOFN;
    private Effect MOLCDOICJMO;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UI_Char_Trans_List OKJNIBNOIEH;
    private GameObject DNFLBBJKEIA;
    private GameObject EJOBJHPGAKJ;
    private GameObject BEGLGMGFPKJ;
    private UILabel EELCOFBAMOL;
    private UILabel ONEMJEMEHBD;
    private bool APHKNKIECDM;
    private GameObject BOJEDACNLGE;
    private Material BCGEIILAKCJ;

    internal void OffSlotActivation()
    {
        throw new NotImplementedException();
    }

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public TweenAlpha mTa;
    }

    public struct Material
    {
        public UISprite mSpIcon;
        public UILabel mLbNeedNum;
        public UILabel mLbCurNum_enough;
        public UILabel mLbCurNum_notEnough;
        public UILabel mLbName;
        public Transform mTrPos;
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
        UI_Char_Trans_List x;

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
        UIButton pUVar4;
        ParticleSystem[] pSVar5;
        TweenAlpha pTVar6;
        UI_Char_Enchant_MatSlot pUVar8;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UIManager this_02;
        UI_Char_Trans_List this_03;
        UIPlayTween pUVar15;
        int uVar17;
        long lVar18;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/Btn_Slot1/Item/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot/Common_CharacterInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        this.MOLCDOICJMO.mPt = null;
        this.MOLCDOICJMO.mTa = null;
        this.MOLCDOICJMO.mPss = null;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Trans_Play");
        var pUVar4_tw = pTVar2.GetComponent<UIPlayTween>();
        this.MOLCDOICJMO.mPt = pUVar4_tw;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Trans_Play");
        pSVar5 = pTVar2.GetComponentsInChildren<ParticleSystem>(true);
        pUVar15 = this.MOLCDOICJMO.mPt;
        this.MOLCDOICJMO.mPss = pSVar5;
        pGVar3 = pUVar15.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Trans_Play/SunBurst 4");
        pTVar6 = pTVar2.GetComponent<TweenAlpha>();
        pUVar15 = this.MOLCDOICJMO.mPt;
        this.MOLCDOICJMO.mTa = pTVar6;
        var pSVar5_tw = pUVar15.GetComponentsInChildren<UITweener>(true);
        uVar17 = 0;
        while (true)
        {
            if ((pSVar5_tw.Length) <= (uVar17))
            {
                break;
            }
            lVar18 = uVar17;
            uVar17 = (uVar17) + (1);
            pSVar5_tw[lVar18].ignoreTimeScale = false;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/Btn_Slot1");
        pGVar3 = pTVar2.gameObject;
        pUVar8 = pGVar3.AddComponent<UI_Char_Enchant_MatSlot>();
        this.BIEPMBNKOLB = pUVar8;
        pUVar8.Init(ShowSelectedMatList, SetNextInfo);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Label_Cost");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar10;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Enchant/Label_Enchant");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("guardianmanage_0202");
        pUVar10.text = pSVar12;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Enchant");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, ClickTrans);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Enchant/Dimd");
        pGVar3 = pTVar2.gameObject;
        this.DNFLBBJKEIA = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Btn_guide");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x271c8, false, null);
            return;
        });
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_List) as UI_Char_Trans_List;
        this.OKJNIBNOIEH = this_03;
        pUVar8 = this.BIEPMBNKOLB;
        this_03.Init(pUVar8, SetNextInfo, UI_Char_Trans_List.eTYPE.LEGEND);
        pTVar2 = this.OKJNIBNOIEH.transform;
        pTVar2.parent = this.LOOBBJGDEEF;
        pGVar3 = this.OKJNIBNOIEH.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Label_Level");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("guardianmanage_0125");
        pUVar10.text = pSVar12;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_RelicOpen/Slot_Relic/Label_Name");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("guardianmanage_0200_enter");
        pUVar10.text = pSVar12;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_RelicOpen");
        pGVar3 = pTVar2.gameObject;
        this.EJOBJHPGAKJ = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Trans1");
        pGVar3 = pTVar2.gameObject;
        this.BEGLGMGFPKJ = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Label_Level/Label_data");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        this.EELCOFBAMOL = pUVar10;
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Group_Level/Label_Level/Label_data_Next");
            pUVar10 = pTVar2.GetComponent<UILabel>();
            this.ONEMJEMEHBD = pUVar10;
            pTVar2 = this.BEGLGMGFPKJ.transform;
            pTVar2 = pTVar2.Find("Slot_Relic/Label_Name");
            if ((pTVar2) != (null))
            {
                pUVar10 = pTVar2.GetComponent<UILabel>();
                pTVar11 = TableManager.Instance;
                var method_00 = pTVar11.GetDescription("guardianmanage_0259");
                if ((pUVar10) != (null))
                {
                    pUVar10.text = method_00;
                    this.InitMats();
                    return;
                }
            }
        }
    }

    private void ShowSelectedMatList()
    {
        throw new NotImplementedException();
    }

    private void SetNextInfo()
    {
        throw new NotImplementedException();
    }

    private void InitMats()
    {
        throw new NotImplementedException();
    }

    private void ClickTrans()
    {
        throw new NotImplementedException();
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        CharacterObj IHMIKDGIEAD;
        GameObject BGPFPBHEKJL;
        UI_Char_Trans_List this_01;
        UI_PortraitInfo this_02;
        CharacterObj GStack_400;
        CharacterObj GStack_340;
        CharacterObj GStack_1c0;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        BGPFPBHEKJL = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_02 = this.LHALJGKIHAE;
        var auStack_100 = EANLOPNHBIE;
        GStack_1c0 = auStack_100;
        this_02.SetData(GStack_1c0, GameDefine.EPARTY_TYPE.USER, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.BOJEDACNLGE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        this_01 = this.OKJNIBNOIEH;
        var auStack_280 = EANLOPNHBIE;
        GStack_340 = auStack_280;
        IHMIKDGIEAD = GStack_340;
        this_01.SetData(IHMIKDGIEAD);
        this.SetMaterial();
        this.BIEPMBNKOLB.Clear();
        this.OKJNIBNOIEH.Hide();
        this.SetPrice();
        this.SetButtonDimmed();
        GStack_400 = EANLOPNHBIE;
        this.SetTransState(GStack_400);
        return;
    }

    public void SetButtonDimmed()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.DNFLBBJKEIA;
        bVar1 = this.CanTrans();
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar1);
        return;
    }

    public void SetMaterial()
    {
        TableManager pTVar1;
        string pSVar2;
        UserInfo this_00;
        ItemObj GVar3;
        GameObject pGVar4;
        UILabel pUVar5;
        UISprite this_01;
        CommonRscStr GStack_208;
        ItemTableStr local_1e8;
        CharGradeTable GStack_198;
        CharacterTableStr GStack_118;
        int local_58;
        int local_54;

        local_54 = 0;
        pTVar1 = TableManager.Instance;
        GStack_118 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_198 = pTVar1.GetCharGradeTable(GStack_118.mBorn_grade, GStack_118.mGrade, GStack_118.mAttackRangeTableID, GStack_118.mLegendType);
        pUVar5 = this.BCGEIILAKCJ.mLbNeedNum;
        local_58 = GStack_198.mTra_material_count;
        pSVar2 = UtilityClass.StrFormat("/{0}", local_58);
        pUVar5.text = pSVar2;
        pTVar1 = TableManager.Instance;
        local_1e8 = pTVar1.GetItemInfo(GStack_198.mTra_material_id);
        pUVar5 = this.BCGEIILAKCJ.mLbName;
        pTVar1 = TableManager.Instance;
        pSVar2 = UtilityClass.StrFormat("{0}_enter", local_1e8.mNameDescriptionIDStr);
        pSVar2 = pTVar1.GetDescription(pSVar2);
        pUVar5.text = pSVar2;
        this_01 = this.BCGEIILAKCJ.mSpIcon;
        pTVar1 = TableManager.Instance;
        GStack_208 = pTVar1.GetCommonRscInfo(local_1e8.mCommonRscTableId);
        this_01.spriteName = GStack_208.mRsc1_Sprite;
        this_00 = UserInfo.Instance;
        GVar3 = this_00.GetItemObj(local_1e8.mTableID);
        local_54 = GVar3.mCount;
        pUVar5 = this.BCGEIILAKCJ.mLbCurNum_enough;
        pSVar2 = Inlined.FUN_024e61d4(local_54);
        pUVar5.text = pSVar2;
        pUVar5 = this.BCGEIILAKCJ.mLbCurNum_notEnough;
        pSVar2 = Inlined.FUN_024e61d4(local_54);
        pUVar5.text = pSVar2;
        pUVar5 = this.BCGEIILAKCJ.mLbCurNum_enough;
        pGVar4 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, (GStack_198.mTra_material_count) <= (local_54));
        pUVar5 = this.BCGEIILAKCJ.mLbCurNum_notEnough;
        pGVar4 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, (local_54) < (GStack_198.mTra_material_count));
        return;
    }

    public void SetPrice()
    {
        int iVar2;
        int iVar3;
        UserInfo pUVar4;
        string LNENGBAHBKI;
        string ppSVar5;
        UILabel this_00;
        int local_38;
        int local_34;

        iVar2 = this.GetPrice();
        pUVar4 = UserInfo.Instance;
        iVar3 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.SOUL_STONE);
        this_00 = this.PMMGHCAMOFN;
        local_38 = iVar2;
        if ((iVar3) < (iVar2))
        {
            pUVar4 = UserInfo.Instance;
            local_34 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.SOUL_STONE);
            ppSVar5 = "[FF2D50FF]{0}[-]/{1}";
        }
        else
        {
            pUVar4 = UserInfo.Instance;
            local_34 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.SOUL_STONE);
            ppSVar5 = "[9FF21EFF]{0}[-]/{1}";
        }
        LNENGBAHBKI = UtilityClass.StrFormat_1(ppSVar5, local_34, local_38);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetTransState(CharacterObj EANLOPNHBIE)
    {
        TableManager pTVar1;
        string pSVar2;
        CharacterTableStr piVar3;
        UILabel pUVar5;
        CharacterTableStr GStack_3d8;
        CharacterTableStr local_268;

        pTVar1 = TableManager.Instance;
        GStack_3d8 = pTVar1.GetCharacterTable(EANLOPNHBIE.mID);
        var local_f8 = GStack_3d8;
        if ((local_f8.mTranscendence) == (0))
        {
            var aiStack_1b0 = local_f8;
            while (true)
            {
                pTVar1 = TableManager.Instance;
                GStack_3d8 = pTVar1.GetCharacterTable(aiStack_1b0.mCharacterTableID_Upgrade);
                local_268 = GStack_3d8;
                if ((0) < (local_268.mTranscendence))
                {
                    break;
                }
                aiStack_1b0 = local_268;
            }
            this.BEGLGMGFPKJ.SetActive(false);
            this.EJOBJHPGAKJ.SetActive(true);
            pUVar5 = this.EELCOFBAMOL;
            pSVar2 = Inlined.FUN_01241c68(aiStack_1b0.mMaxLevel);
            pUVar5.text = pSVar2;
            pUVar5 = this.ONEMJEMEHBD;
            piVar3 = local_268;
        }
        else
        {
            pTVar1 = TableManager.Instance;
            GStack_3d8 = pTVar1.GetCharacterTable(local_f8.mCharacterTableID_Upgrade);
            var aiStack_320 = GStack_3d8;
            this.EJOBJHPGAKJ.SetActive(false);
            this.BEGLGMGFPKJ.SetActive(true);
            pUVar5 = this.EELCOFBAMOL;
            pSVar2 = Inlined.FUN_01241c68(local_f8.mMaxLevel);
            pUVar5.text = pSVar2;
            pUVar5 = this.ONEMJEMEHBD;
            piVar3 = aiStack_320;
        }
        pSVar2 = Inlined.FUN_01241c68(piVar3.mMaxLevel);
        pUVar5.text = pSVar2;
        return;
    }

    public bool CanTrans()
    {
        TableManager this_00;
        CharacterTableStr GStack_e8;

        if ((this.FHKHNNOKAMK.mID) != (0))
        {
            this_00 = TableManager.Instance;
            GStack_e8 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
            if (((GStack_e8.mIsAwaken) != (false)) && ((4) < (this.FHKHNNOKAMK.mEnchant_level)))
            {
                return (GStack_e8.mMaxLevel) <= (this.FHKHNNOKAMK.mLevel);
            }
        }
        return false;
    }

    public int GetPrice()
    {
        TableManager pTVar1;
        CharGradeTable GStack_178;
        CharacterTableStr GStack_f8;

        pTVar1 = TableManager.Instance;
        GStack_f8 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_178 = pTVar1.GetCharGradeTable(GStack_f8.mBorn_grade, GStack_f8.mGrade, GStack_f8.mAttackRangeTableID, GStack_f8.mLegendType);
        return GStack_178.mLegend_tra_soul_price;
    }
}