using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Trans : BaseSubUI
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

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public TweenAlpha mTa;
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

    public override void Awake()
    {
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UIPlayTween pUVar4;
        ParticleSystem[] pSVar5;
        TweenAlpha pTVar6;
        UI_Char_Enchant_MatSlot pUVar8;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UIManager this_02;
        UI_Char_Trans_List this_03;
        UIPlayTween pUVar15;
        uint uVar17;
        long lVar18;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/Btn_Slot1/Item/Skill");
        UIUtilityClass.SetTextImageSprite(pTVar2);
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
        pUVar4 = pTVar2.GetComponent<UIPlayTween>();
        this.MOLCDOICJMO.mPt = pUVar4;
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
        var pUVar4_bt = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4_bt.onClick, ClickTrans);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Enchant/Dimd");
        pGVar3 = pTVar2.gameObject;
        this.DNFLBBJKEIA = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Btn_guide");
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
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_List) as UI_Char_Trans_List;
        this.OKJNIBNOIEH = this_03;
        pUVar8 = this.BIEPMBNKOLB;
        this_03.Init(pUVar8, SetNextInfo, UI_Char_Trans_List.eTYPE.NOMAL);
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
                pSVar12 = pTVar11.GetDescription("guardianmanage_0259");
                if ((pUVar10) != (null))
                {
                    pUVar10.text = pSVar12;
                    return;
                }
            }
        }
    }

    public void ClickTrans()
    {
        ushort uVar1;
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
        bVar2 = pTVar3.IsBlockedFunctionControl("CharTrans");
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
        pCVar4.ShowYesNo(pSVar5, string.Empty, string.Empty, (IHDIMAPMCNH) =>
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
                this_01.SendPacket<HttpData_SetCharTranscendence>(this_02, ReceivePacket, true);
            }
            return;
        });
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
        Action onFinish = () =>
        {
            UserInfo pUVar2;
            Dictionary<string, object> DGHADNOFDPD;
            UIManager pUVar3;
            UI_Char_Trans_Finish this_00;
            UI_Char_Enchant_SkillLvUp this_01;
            UI_Char this_02;
            UI_Char_Enchant_MatSlot this_03;
            CharacterObj GStack_888;

            this.APHKNKIECDM = false;
            Time.timeScale = 1.0f;
            pUVar2 = UserInfo.Instance;
            DGHADNOFDPD = receiveData["char_obj"] as Dictionary<string, object>;
            var GStack_1c8 = pUVar2.UpdateCharacter(DGHADNOFDPD);
            var auStack_108 = GStack_1c8;
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_Finish) as UI_Char_Trans_Finish;
            var auStack_288 = auStack_108;
            var GStack_348 = auStack_288;
            this_00.Init(GStack_348, UI_Char_Trans_Finish.eTYPE.TRANS);
            pUVar2 = UserInfo.Instance;
            this_03 = this.BIEPMBNKOLB;
            var GStack_408 = this_03.mCharObj;
            pUVar2.RemoveChar(GStack_408.mUID);
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant_SkillLvUp) as UI_Char_Enchant_SkillLvUp;
            var auStack_4c8 = this.FHKHNNOKAMK;
            var auStack_588 = auStack_108;
            var GStack_648 = auStack_4c8;
            var GStack_708 = auStack_588;
            this_01.SetData(GStack_648, GStack_708);
            pUVar3 = UIManager.Instance;
            this_02 = pUVar3.GetCurrentMainUI() as UI_Char;
            var auStack_7c8 = auStack_108;
            GStack_888 = auStack_7c8;
            this_02.Refresh(GStack_888, false);
            return;
        };
        var param_1 = MOLCDOICJMO;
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
        var go = pGVar1;
        var GKMEFHBPPKM = param_1.mTa.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            GameObject BGPFPBHEKJL;

            onFinish.Invoke();
            BGPFPBHEKJL = go;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        });
        return;
    }

    public bool IsValid()
    {
        bool bVar1;
        int OIBALPNOHPD;
        bool uVar4;
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        string ppSVar6;
        CharacterObj GStack_1b0;

        bVar1 = this.CanTrans();
        if (bVar1)
        {
            GStack_1b0 = this.BIEPMBNKOLB.mCharObj;
            var auStack_f0 = GStack_1b0;
            uVar4 = auStack_f0.Equals(new CharacterObj());
            if (!uVar4)
            {
                OIBALPNOHPD = this.GetPrice();
                bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, OIBALPNOHPD);
                if (!(bVar1))
                {
                    UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                    return false;
                }
                return true;
            }
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            ppSVar6 = "guardianmanage_0250";
        }
        else
        {
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            ppSVar6 = "guardianmanage_0248";
        }
        NIALLLEJJJA = this_01.GetDescription(ppSVar6);
        if ((this_00) != (null))
        {
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return false;
        }
        return false;
    }

    public void SetNextInfo()
    {
        this.OKJNIBNOIEH.UpdateContents();
        return;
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

    public void OffSlotActivation()
    {
        this.BIEPMBNKOLB.SetActivation(false);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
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
        this_01.SetData(GStack_340);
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

    public void SetTransState(CharacterObj EANLOPNHBIE)
    {
        TableManager pTVar1;
        string pSVar2;
        CharacterTableStr piVar3;
        UILabel pUVar5;
        CharacterTableStr GStack_3d8;
        CharacterTableStr local_268;
        CharacterTableStr aiStack_1b0;

        pTVar1 = TableManager.Instance;
        GStack_3d8 = pTVar1.GetCharacterTable(EANLOPNHBIE.mID);
        var local_f8 = GStack_3d8;
        if ((local_f8.mTranscendence) == (0))
        {
            aiStack_1b0 = local_f8;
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
        GStack_178 = pTVar1.GetCharGradeTable(GStack_f8.mBorn_grade, GStack_f8.mGrade, GStack_f8.mAttackRangeTableID, GameDefine.ELEGEND_CHAR_TYPE.NONE);
        return GStack_178.mTra_gold_price;
    }

}