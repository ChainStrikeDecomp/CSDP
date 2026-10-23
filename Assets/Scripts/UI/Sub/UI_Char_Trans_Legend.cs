using System;
using System.Collections.Generic;
using System.Linq;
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

    public void OffSlotActivation()
    {
        this.BIEPMBNKOLB.SetActivation(false);
        return;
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

    public void ShowSelectedMatList()
    {
        bool bVar1;

        bVar1 = this.OKJNIBNOIEH.Show();
        if (bVar1)
        {
            this.SetNextInfo();
            this.BIEPMBNKOLB.SetActivation(true);
            return;
        }
        return;
    }

    public void SetNextInfo()
    {
        this.OKJNIBNOIEH.UpdateContents();
        return;
    }

    public void InitMats()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UIEventTrigger pUVar4;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.BCGEIILAKCJ.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BCGEIILAKCJ.mLbNeedNum = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BCGEIILAKCJ.mLbCurNum_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BCGEIILAKCJ.mLbCurNum_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BCGEIILAKCJ.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Tooltip_Position");
        this.BCGEIILAKCJ.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            TableManager pTVar1;
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_228;
            ItemTableStr GStack_1d8;
            CharGradeTable GStack_188;
            CharacterTableStr GStack_108;

            pTVar1 = TableManager.Instance;
            GStack_108 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
            pTVar1 = TableManager.Instance;
            GStack_188 = pTVar1.GetCharGradeTable(GStack_108.mBorn_grade, GStack_108.mGrade, GStack_108.mAttackRangeTableID, GStack_108.mLegendType);
            pTVar1 = TableManager.Instance;
            GStack_1d8 = pTVar1.GetItemInfo(GStack_188.mTra_material_id);
            OHJPMCMDAFE = this.BCGEIILAKCJ.mTrPos;
            GStack_228 = GStack_1d8;
            this.ShowTooltip(OHJPMCMDAFE, GStack_228);
            return;
        });
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        return;
    }

    public void ClickTrans()
    {
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox pCVar4;
        string pSVar5;

        bVar2 = this.IsValid();
        if (!(bVar2))
        {
            return;
        }
        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControl("CharTransLegend");
        if (bVar2)
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("common_msg0052");
            pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
            return;
        }
        pCVar4 = CommonMessageBox.Instance;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("guardianmanage_0249");
        pCVar4.ShowYesNo(pSVar5, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
        {
            int GIJEBHDJGDL;
            List<int> this_00;
            NetworkManager this_01;
            HttpData_SetCharTranscendence this_02;
            CharacterObj GStack_100;

            if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
            {
                this_00 = new();
                GStack_100 = this.BIEPMBNKOLB.mCharObj;
                this_00.Add(GStack_100.mUID);
                this_01 = NetworkManager.Instance;
                GIJEBHDJGDL = this.FHKHNNOKAMK.mUID;
                this_02 = new(GIJEBHDJGDL, this_00);
                this_01.SendPacket<HttpData_SetCharTranscendence>(this_02, this.ReceivePacket, true);
            }
            return;
        });
        return;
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

    public bool IsValid()
    {
        bool bVar1;
        int OIBALPNOHPD;
        CommonMessageBox this_00;
        TableManager pTVar6;
        string NIALLLEJJJA;
        UserInfo this_01;
        ItemObj GVar7;
        string ppSVar8;
        CharGradeTable GStack_290;

        bVar1 = this.CanTrans();
        if (bVar1)
        {
            var local_1d0 = this.BIEPMBNKOLB.mCharObj;
            var auStack_110 = local_1d0;
            var uVar4 = auStack_110.Equals(new CharacterObj());
            if (!uVar4)
            {
                OIBALPNOHPD = this.GetPrice();
                bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.SOUL_STONE, OIBALPNOHPD);
                if (bVar1)
                {
                    pTVar6 = TableManager.Instance;
                    var local_1d0_00 = pTVar6.GetCharacterTable(this.FHKHNNOKAMK.mID);
                    pTVar6 = TableManager.Instance;
                    GStack_290 = pTVar6.GetCharGradeTable(local_1d0_00.mBorn_grade, local_1d0_00.mGrade, local_1d0_00.mAttackRangeTableID, local_1d0_00.mLegendType);
                    if ((GStack_290.mTra_material_id) != (0))
                    {
                        pTVar6 = TableManager.Instance;
                        var local_1d0_01 = pTVar6.GetItemInfo(GStack_290.mTra_material_id);
                        this_01 = UserInfo.Instance;
                        GVar7 = this_01.GetItemObj(local_1d0_01.mTableID);
                        if ((GVar7.mCount) < (GStack_290.mTra_material_count))
                        {
                            this_00 = CommonMessageBox.Instance;
                            pTVar6 = TableManager.Instance;
                            ppSVar8 = "guardianmanage_0292";
                            NIALLLEJJJA = pTVar6.GetDescription(ppSVar8);
                            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                            return false;
                        }
                    }
                    return true;
                }
                this_00 = CommonMessageBox.Instance;
                pTVar6 = TableManager.Instance;
                ppSVar8 = "guardianmanage_0293";
            }
            else
            {
                this_00 = CommonMessageBox.Instance;
                pTVar6 = TableManager.Instance;
                ppSVar8 = "guardianmanage_0250";
            }
        }
        else
        {
            this_00 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            ppSVar8 = "guardianmanage_0248";
        }
        NIALLLEJJJA = pTVar6.GetDescription(ppSVar8);
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return false;
    }

    public void ShowTooltip(Transform OHJPMCMDAFE, ItemTableStr IEKHCBHNJPG)
    {
        UIManager this_00;
        UI_Popup_Material_Tooltip_Location this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location) as UI_Popup_Material_Tooltip_Location;
        this_01.Set_1(OHJPMCMDAFE, IEKHCBHNJPG.mNameStr, IEKHCBHNJPG.mDrop_infoStr);
        return;
    }

    public void ReceivePacket(Dictionary<string, object> GDCDAPAAKAG)
    {
        UIManager this_01;

        var receiveData = GDCDAPAAKAG;
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this.OKJNIBNOIEH.Hide();
        SoundHelper.Play("se_ui_evolve_01", 100.0f);
        SoundHelper.Play("se_ui_evolve_02", 350.0f);
        this.APHKNKIECDM = true;

        var param_1 = this.MOLCDOICJMO;

        var pGVar1 = param_1.mPt.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        param_1.mPt.Play(true);
        var uVar4 = 0;
        while(true)
        {
            if (param_1.mPss.Length <= uVar4) break;
            var pPVar3 = param_1.mPss;
            pPVar3[uVar4].Play(false);
            uVar4 += 1;
        }

        pGVar1 = param_1.mPt.gameObject;
        var go = pGVar1;
        EventDelegate.Set(param_1.mTa.onFinished, () =>
        {
            GameObject BGPFPBHEKJL;

            UI_Char_Trans_Legend_c_DisplayClass28_0__ReceivePacket_b__0(receiveData);
            BGPFPBHEKJL = go;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        });

        return;
    }

    public void UI_Char_Trans_Legend_c_DisplayClass28_0__ReceivePacket_b__0(Dictionary<string, object> receiveData)
    {
        TableManager pTVar2;
        UserInfo pUVar3;
        ItemObj GVar4;
        Dictionary<string, object> DGHADNOFDPD;
        UIManager pUVar5;
        UI_Char_Trans_Finish this_00;
        UI_Char_Enchant_SkillLvUp this_01;
        UI_Char this_02;
        UI_Char_Enchant_MatSlot this_03;

        this.APHKNKIECDM = false;
        Time.timeScale = 1.0f;
        pTVar2 = TableManager.Instance;
        var auStack_1e0 = pTVar2.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar2 = TableManager.Instance;
        var GStack_2a0 = pTVar2.GetCharGradeTable(auStack_1e0.mBorn_grade, auStack_1e0.mGrade, auStack_1e0.mAttackRangeTableID, auStack_1e0.mLegendType);
        if ((GStack_2a0.mTra_material_id) != (0))
        {
            pTVar2 = TableManager.Instance;
            var auStack_1e0_00 = pTVar2.GetItemInfo(GStack_2a0.mTra_material_id);
            pUVar3 = UserInfo.Instance;
            GVar4 = pUVar3.GetItemObj(auStack_1e0_00.mTableID);
            pUVar3 = UserInfo.Instance;
            pUVar3.UpdateItem(new() { mId = GVar4.mId, mCount = (GVar4.mCount) - (GStack_2a0.mTra_material_count) });
        }
        pUVar3 = UserInfo.Instance;
        DGHADNOFDPD = receiveData["char_obj"] as Dictionary<string, object>;
        var auStack_1e0_01 = pUVar3.UpdateCharacter(DGHADNOFDPD);
        var auStack_120 = auStack_1e0_01;
        pUVar5 = UIManager.Instance;
        pUVar5.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        pUVar5 = UIManager.Instance;
        this_00 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_Finish) as UI_Char_Trans_Finish;
        var GStack_360 = auStack_120;
        this_00.Init(GStack_360, UI_Char_Trans_Finish.eTYPE.TRANS_LEGEND);
        pUVar3 = UserInfo.Instance;
        this_03 = this.BIEPMBNKOLB;
        var GStack_420 = this_03.mCharObj;
        pUVar3.RemoveChar(GStack_420.mUID);
        pUVar5 = UIManager.Instance;
        this_01 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant_SkillLvUp) as UI_Char_Enchant_SkillLvUp;
        var auStack_4e0 = this.FHKHNNOKAMK;
        var auStack_5a0 = auStack_120;
        var GStack_660 = auStack_4e0;
        var GStack_720 = auStack_5a0;
        this_01.SetData(GStack_660, GStack_720);
        pUVar5 = UIManager.Instance;
        this_02 = pUVar5.GetCurrentMainUI() as UI_Char;
        var auStack_7e0 = auStack_120;
        var GStack_8a0 = auStack_7e0;
        this_02.Refresh(GStack_8a0, false);
        return;
    }
}