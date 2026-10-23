using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Trans_Ultimate : BaseSubUI
{
    private UI_PortraitInfo LHALJGKIHAE;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UILabel EELCOFBAMOL;
    private UILabel ONEMJEMEHBD;
    private GameObject GEHGJONFBOD;
    private UISprite EGOILMGHPNI;
    private UIEventTrigger DJPACCILBLH;
    private Transform MGFFOECPGKJ;
    private GameObject ECIECMIDCCO;
    private UI_Char_Enchant_MatSlot BIEPMBNKOLB;
    private UI_Char_Trans_List OKJNIBNOIEH;
    private Material GGNOOIAMCLA;
    private Material NLPOBBCNCJI;
    private UILabel PMMGHCAMOFN;
    private UIButton PJHDLCGEPLD;
    private GameObject HLHFFILNJLI;
    private Effect MOLCDOICJMO;
    private bool APHKNKIECDM;

    public void OffSlotActivation()
    {
        this.BIEPMBNKOLB.SetActivation(false);
        return;
    }

    public struct Material
    {
        public UISprite mSpIcon;
        public UILabel mLbNeedNum;
        public UILabel mLbCurNum_enough;
        public UILabel mLbCurNum_notEnough;
        public UILabel mLbName;
        public Transform mTrPos;
        public UIEventTrigger mEt;
    }

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public TweenAlpha mTa;
    }

    public override void Awake()
    {
        byte bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UILabel pUVar4;
        UISprite pUVar5;
        UIEventTrigger this_01;
        UI_Char_Enchant_MatSlot pUVar6;
        UIManager this_03;
        UI_Char_Trans_List this_04;
        TableManager pTVar8;
        string pSVar9;

        base.Awake();
        pTVar2 = this.LOOBBJGDEEF.Find("Slot/Common_CharacterInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Level/Label_Level/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.EELCOFBAMOL = pUVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Level/Label_Level/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.ONEMJEMEHBD = pUVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Get_Skill");
        pGVar3 = pTVar2.gameObject;
        this.GEHGJONFBOD = pGVar3;
        pTVar2 = pGVar3.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Portrait");
        pUVar5 = pTVar2.GetComponent<UISprite>();
        this.EGOILMGHPNI = pUVar5;
        pTVar2 = this.GEHGJONFBOD.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo");
        this_01 = pTVar2.GetComponent<UIEventTrigger>();
        this.DJPACCILBLH = this_01;
        pTVar2 = this_01.transform;
        pTVar2 = pTVar2.Find("Tooltip_Position");
        this.MGFFOECPGKJ = pTVar2;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Ability");
        pGVar3 = pTVar2.gameObject;
        this.ECIECMIDCCO = pGVar3;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_material/Slot1");
        pGVar3 = pTVar2.gameObject;
        pUVar6 = pGVar3.AddComponent<UI_Char_Enchant_MatSlot>();
        this.BIEPMBNKOLB = pUVar6;
        pUVar6.Init(ShowSelectedMatList, SetNextInfo);
        this_03 = UIManager.Instance;
        this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_List) as UI_Char_Trans_List;
        this.OKJNIBNOIEH = this_04;
        pUVar6 = this.BIEPMBNKOLB;
        this_04.Init(pUVar6, SetNextInfo, UI_Char_Trans_List.eTYPE.ULTIMATE);
        pTVar2 = this.OKJNIBNOIEH.transform;
        var pMVar10 = this.LOOBBJGDEEF;
        pTVar2.parent = pMVar10;
        this.InitMats();
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Cost/Label_Cost");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar4;
        this.InitUltimateBt();
        this.InitEffect();
        this.InitHelp();
        pTVar2 = this.LOOBBJGDEEF.Find("Slot/Frame_Legend");
        pGVar3 = pTVar2.gameObject;
        pGVar3.SetActive(true);
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Level/Label_Level");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0125");
        pUVar4.text = pSVar9;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Level_Up/Label_Name");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0259");
        pUVar4.text = pSVar9;
        if ((this.LOOBBJGDEEF) != (null))
        {
            pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Get_Skill/Label_Name");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("guardianmanage_0161_1");
            pUVar4.text = pSVar9;
            pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Ability/Label_Ability");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("guardianmanage_0054_1");
            pUVar4.text = pSVar9;
            if ((this.LOOBBJGDEEF) != (null))
            {
                pTVar2 = this.LOOBBJGDEEF.Find("Group_Cost/Btn_Evolution/Label_Evolution");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                pTVar8 = TableManager.Instance;
                if ((pTVar8) != (null))
                {
                    pSVar9 = pTVar8.GetDescription("guardianmanage_0202_1");
                    if ((pUVar4) != (null))
                    {
                        pUVar4.text = pSVar9;
                        return;
                    }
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
        this.SetButton();
        return;
    }

    public void InitMats()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UIEventTrigger pUVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.GGNOOIAMCLA.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbNeedNum = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCurNum_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCurNum_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Tooltip_Position");
        this.GGNOOIAMCLA.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        this.GGNOOIAMCLA.mEt = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.NLPOBBCNCJI.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbNeedNum = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbCurNum_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbCurNum_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Tooltip_Position");
        this.NLPOBBCNCJI.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        this.NLPOBBCNCJI.mEt = pUVar4;
        return;
    }

    public void InitUltimateBt()
    {
        Transform pTVar1;
        UIButton pUVar2;
        GameObject pGVar3;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.LOOBBJGDEEF.Find("Group_Cost/Btn_Evolution");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.PJHDLCGEPLD = pUVar2;
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            CommonMessageBox pCVar2;
            TableManager pTVar3;
            string pSVar4;
            Ultimate_Transcendence GStack_78;

            GStack_78 = this.GetNextUltimateTable();
            if (((this.FHKHNNOKAMK.mLevel) == (GStack_78.mMin_level)) && this.IsEnoughMat() && this.IsEnoughGold())
            {
                bVar1 = this.IsEnoughGold();
                if (bVar1)
                {
                    pCVar2 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    pSVar4 = pTVar3.GetDescription("guardianmanage_0249_1");
                    pCVar2.ShowYesNo(pSVar4, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
                    {
                        int EHEHODDFFAB;
                        List<int> this_00;
                        NetworkManager this_01;
                        HttpData_SetCharUltimateTranscendence this_02;
                        CharacterObj GStack_100;

                        if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
                        {
                            this_00 = new();
                            GStack_100 = this.BIEPMBNKOLB.mCharObj;
                            this_00.Add(GStack_100.mUID);
                            this_01 = NetworkManager.Instance;
                            EHEHODDFFAB = this.FHKHNNOKAMK.mUID;
                            this_02 = new(EHEHODDFFAB, this_00);
                            this_01.SendPacket<HttpData_SetCharUltimateTranscendence>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
                            {
                                UIManager this_01;

                                var recv = KPKFOPLHEJN;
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
                                while (true)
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

                                    UI_Char_Trans_Ultimate_c_DisplayClass37_0__InitUltimateBt_b__3(recv);
                                    BGPFPBHEKJL = go;
                                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                                    return;
                                });

                                return;
                            }, true);
                        }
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
                pCVar2 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("guardianmanage_0248_1");
                pCVar2.ShowOk(pSVar4, string.Empty, string.Empty, null);
            }
            return;
        });
        pTVar1 = this.PJHDLCGEPLD.transform;
        pTVar1 = pTVar1.Find("Dimd");
        pGVar3 = pTVar1.gameObject;
        this.HLHFFILNJLI = pGVar3;
        return;
    }

    public void InitEffect()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        ParticleSystem[] pSVar3;
        GameObject BGPFPBHEKJL;
        TweenAlpha pTVar4;
        int uVar6;
        UIPlayTween pUVar7;

        this.MOLCDOICJMO.mPt = null;
        this.MOLCDOICJMO.mTa = null;
        this.MOLCDOICJMO.mPss = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Level/Trans_Play");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.MOLCDOICJMO.mPt = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Level/Trans_Play");
        pSVar3 = pTVar1.GetComponentsInChildren<ParticleSystem>(true);
        pUVar7 = this.MOLCDOICJMO.mPt;
        this.MOLCDOICJMO.mPss = pSVar3;
        BGPFPBHEKJL = pUVar7.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Level/Trans_Play/SunBurst 4");
        pTVar4 = pTVar1.GetComponent<TweenAlpha>();
        pUVar7 = this.MOLCDOICJMO.mPt;
        this.MOLCDOICJMO.mTa = pTVar4;
        var pSVar3_00 = pUVar7.GetComponentsInChildren<UITweener>(true);
        uVar6 = 0;
        while (true)
        {
            if ((pSVar3_00.Length) <= (uVar6))
            {
                return;
            }
            var lVar8 = uVar6;
            if ((pSVar3_00[lVar8]) == (null))
            {
                break;
            }
            uVar6 = (uVar6) + (1);
            pSVar3_00[lVar8].ignoreTimeScale = false;
        }
    }

    public void InitHelp()
    {
        Transform this_00;
        UIButton pUVar1;
        List<EventDelegate> GKMEFHBPPKM;

        this_00 = this.LOOBBJGDEEF.Find("Group_Level/Btn_guide");
        pUVar1 = this_00.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x277a4, false, null);
            return;
        });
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

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        CharacterObj EANLOPNHBIE_00;
        UI_PortraitInfo this_00;
        UI_Char_Trans_List this_01;
        CharacterObj GStack_330;
        CharacterObj GStack_1b0;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this_00 = this.LHALJGKIHAE;
        var auStack_f0 = EANLOPNHBIE;
        GStack_1b0 = auStack_f0;
        EANLOPNHBIE_00 = GStack_1b0;
        this_00.SetData(EANLOPNHBIE_00, GameDefine.EPARTY_TYPE.USER, null);
        this.SetLv();
        this.SetAddValue();
        this_01 = this.OKJNIBNOIEH;
        var auStack_270 = EANLOPNHBIE;
        GStack_330 = auStack_270;
        this_01.SetData(GStack_330);
        this.OKJNIBNOIEH.Hide();
        this.SetMats();
        this.SetPrice();
        this.SetButton();
        return;
    }

    public void SetAddValue()
    {
        int CKNCLBKBLOG;
        TableManager this_01;
        string BGJPPJGAGKJ;
        UISprite AFGHGGHIJIN;
        List<EventDelegate> pLVar3;

        this.GEHGJONFBOD.SetActive(false);
        this.ECIECMIDCCO.SetActive(false);
        var auStack_a8 = this.GetNextUltimateTable();
        if ((auStack_a8.mChain_skill) < (1))
        {
            if ((0) < (auStack_a8.mBonus_stat))
            {
                this.ECIECMIDCCO.SetActive(true);
            }
        }
        else
        {
            CKNCLBKBLOG = this.GetSkillId();
            if ((0) < (CKNCLBKBLOG))
            {
                this.GEHGJONFBOD.SetActive(true);
                this_01 = TableManager.Instance;
                var auStack_a8_00 = this_01.GetSkillTable(CKNCLBKBLOG);
                var skillTable = auStack_a8_00;
                BGJPPJGAGKJ = Inlined.FUN_01b28a60(skillTable, new());
                AFGHGGHIJIN = this.EGOILMGHPNI;
                UIUtilityClass.SetSprite(BGJPPJGAGKJ, AFGHGGHIJIN);
                pLVar3 = this.DJPACCILBLH.onPress;
                EventDelegate.Set(pLVar3, () =>
                {
                    TableManager this_00;
                    UIManager this_01;
                    UI_Popup_Skill_Tooltip this_02;
                    Transform pTVar3;
                    Vector3 value;
                    SkillTableStr GStack_428;

                    this_00 = TableManager.Instance;
                    var auStack_1e0 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
                    var uStack_90 = auStack_1e0;
                    this_01 = UIManager.Instance;
                    this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                    this_02.Init();
                    pTVar3 = this_02.transform;
                    if ((pTVar3) != (null))
                    {
                        pTVar3.parent = this.MGFFOECPGKJ;
                        pTVar3 = this_02.transform;
                        value = Vector3.zero;
                        if ((pTVar3) != (null))
                        {
                            pTVar3.localPosition = value;
                            var uStack_200 = uStack_90;
                            var auStack_300 = skillTable;
                            var auStack_3c0 = uStack_200;
                            GStack_428 = auStack_300;
                            this_02.SetData_1(auStack_3c0, auStack_1e0.mAttackRangeTableID, GStack_428, 1);
                            return;
                        }
                    }
                });
                pLVar3 = this.DJPACCILBLH.onRelease;
                EventDelegate.Set(pLVar3, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
                    return;
                });
            }
        }
        return;
    }

    public void SetButton()
    {
        bool bVar1;
        GameObject this_00;
        Ultimate_Transcendence GStack_68;

        this_00 = this.HLHFFILNJLI;
        GStack_68 = this.GetNextUltimateTable();
        if (((this.FHKHNNOKAMK.mLevel) == (GStack_68.mMin_level)) && this.IsEnoughMat())
        {
            bVar1 = this.IsEnoughGold();
            bVar1 = !bVar1;
        }
        else
        {
            bVar1 = true;
        }
        this_00.SetActive(bVar1);
        return;
    }

    public void SetLv()
    {
        int KLNBJIGCNCJ;
        TableManager this_00;
        string LNENGBAHBKI;
        UILabel pUVar2;
        Ultimate_Transcendence GStack_188;
        CharacterTableStr GStack_140;

        this_00 = TableManager.Instance;
        KLNBJIGCNCJ = this.FHKHNNOKAMK.mID;
        GStack_140 = this_00.GetCharacterTable(KLNBJIGCNCJ);
        pUVar2 = this.EELCOFBAMOL;
        var GStack_140_00 = this.GetNextUltimateTable();
        var auStack_88 = GStack_140_00;
        pUVar2.text = Inlined.FUN_024e61d4(auStack_88.mMin_level);
        pUVar2 = this.ONEMJEMEHBD;
        GStack_188 = this.GetNextUltimateTable();
        auStack_88 = GStack_188;
        LNENGBAHBKI = Inlined.FUN_024e61d4(auStack_88.mMax_level);
        pUVar2.text = LNENGBAHBKI;
        return;
    }

    public void SetMats()
    {
        int iVar1;
        string LNENGBAHBKI;
        int NBFKAKBLABM;
        TableManager pTVar2;
        string pSVar4;
        UIAtlas pUVar5;
        UserInfo pUVar6;
        ItemObj GVar7;
        GameObject pGVar8;
        TableManager this_01;
        UIEventTrigger pUVar11;
        List<EventDelegate> pLVar12;
        UILabel pUVar13;
        UISprite pUVar14;
        CharacterTableStr GStack_148;
        CommonRscStr GStack_90;
        int local_6c;

        var auStack_198 = this.GetNextUltimateTable();
        pTVar2 = TableManager.Instance;
        var GStack_148_00 = pTVar2.GetItemInfo(auStack_198.mLegend_ult_material_1_id);
        var itemTable1 = GStack_148_00;
        pUVar13 = this.GGNOOIAMCLA.mLbNeedNum;
        local_6c = auStack_198.mLegend_ult_material_1_count;
        pSVar4 = UtilityClass.StrFormat("/{0}", local_6c);
        pUVar13.text = pSVar4;
        pUVar13 = this.GGNOOIAMCLA.mLbName;
        pTVar2 = TableManager.Instance;
        pSVar4 = UtilityClass.StrFormat("{0}_enter", itemTable1.mNameDescriptionIDStr);
        pSVar4 = pTVar2.GetDescription(pSVar4);
        pUVar13.text = pSVar4;
        pTVar2 = TableManager.Instance;
        GStack_90 = pTVar2.GetCommonRscInfo(itemTable1.mCommonRscTableId);
        LNENGBAHBKI = GStack_90.mRsc1_Sprite;
        pSVar4 = GStack_90.mRsc1;
        pUVar14 = this.GGNOOIAMCLA.mSpIcon;
        pUVar5 = UIUtilityClass.LoadAtlas(pSVar4);
        pUVar14.atlas = pUVar5;
        pUVar14 = this.GGNOOIAMCLA.mSpIcon;
        pUVar14.spriteName = LNENGBAHBKI;
        pUVar6 = UserInfo.Instance;
        GVar7 = pUVar6.GetItemObj(itemTable1.mTableID);
        pUVar13 = this.GGNOOIAMCLA.mLbCurNum_enough;
        var local_68_4 = GVar7.mCount;
        pSVar4 = Inlined.FUN_024e61d4(local_68_4);
        pUVar13.text = pSVar4;
        pUVar13 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pSVar4 = Inlined.FUN_024e61d4(local_68_4);
        pUVar13.text = pSVar4;
        pUVar13 = this.GGNOOIAMCLA.mLbCurNum_enough;
        pGVar8 = pUVar13.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, (auStack_198.mLegend_ult_material_1_count) <= (local_68_4));
        pUVar13 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pGVar8 = pUVar13.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, (local_68_4) < (auStack_198.mLegend_ult_material_1_count));
        pUVar11 = this.GGNOOIAMCLA.mEt;
        pLVar12 = pUVar11.onPress;
        EventDelegate.Set(pLVar12, () =>
        {
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_d0;

            OHJPMCMDAFE = this.GGNOOIAMCLA.mTrPos;
            var auStack_80 = itemTable1;
            GStack_d0 = auStack_80;
            this.ShowTooltip(OHJPMCMDAFE, GStack_d0);
            return;
        });
        pUVar11 = this.GGNOOIAMCLA.mEt;
        pLVar12 = pUVar11.onRelease;
        EventDelegate.Set(pLVar12, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        pTVar2 = TableManager.Instance;
        iVar1 = this.FHKHNNOKAMK.mUltimate_transcendence_level;
        this_01 = TableManager.Instance;
        GStack_148 = this_01.GetCharacterTable(this.FHKHNNOKAMK.mID);
        NBFKAKBLABM = pTVar2.GetUltimateMat2Id((iVar1) + (1), GStack_148.mAttackRangeTableID);
        pTVar2 = TableManager.Instance;
        var auStack_198_00 = pTVar2.GetItemInfo(NBFKAKBLABM);
        var itemTable2 = auStack_198_00;
        pUVar13 = this.NLPOBBCNCJI.mLbNeedNum;
        local_6c = auStack_198.mLegend_ult_material_2_count;
        pSVar4 = UtilityClass.StrFormat("/{0}", local_6c);
        pUVar13.text = pSVar4;
        pUVar13 = this.NLPOBBCNCJI.mLbName;
        pTVar2 = TableManager.Instance;
        pSVar4 = UtilityClass.StrFormat("{0}_enter", itemTable2.mNameDescriptionIDStr);
        pSVar4 = pTVar2.GetDescription(pSVar4);
        pUVar13.text = pSVar4;
        pTVar2 = TableManager.Instance;
        GStack_90 = pTVar2.GetCommonRscInfo(itemTable2.mCommonRscTableId);
        pUVar14 = this.NLPOBBCNCJI.mSpIcon;
        pUVar5 = UIUtilityClass.LoadAtlas(GStack_90.mRsc1);
        pUVar14.atlas = pUVar5;
        pUVar14 = this.NLPOBBCNCJI.mSpIcon;
        pUVar14.spriteName = GStack_90.mRsc1_Sprite;
        pUVar6 = UserInfo.Instance;
        GVar7 = pUVar6.GetItemObj(itemTable2.mTableID);
        var local_68 = GVar7.mCount;
        pUVar13 = this.NLPOBBCNCJI.mLbCurNum_enough;
        pSVar4 = Inlined.FUN_024e61d4(local_68);
        pUVar13.text = pSVar4;
        pUVar13 = this.NLPOBBCNCJI.mLbCurNum_notEnough;
        pSVar4 = Inlined.FUN_024e61d4(local_68);
        pUVar13.text = pSVar4;
        pUVar13 = this.NLPOBBCNCJI.mLbCurNum_enough;
        pGVar8 = pUVar13.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, (auStack_198.mLegend_ult_material_2_count) <= (local_68));
        pUVar13 = this.NLPOBBCNCJI.mLbCurNum_notEnough;
        pGVar8 = pUVar13.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, (local_68) < (auStack_198.mLegend_ult_material_2_count));
        pUVar11 = this.NLPOBBCNCJI.mEt;
        pLVar12 = pUVar11.onPress;
        EventDelegate.Set(pLVar12, () =>
        {
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_d0;

            OHJPMCMDAFE = this.GGNOOIAMCLA.mTrPos;
            var auStack_80 = itemTable2;
            GStack_d0 = auStack_80;
            this.ShowTooltip(OHJPMCMDAFE, GStack_d0);
            return;
        });
        pUVar11 = this.NLPOBBCNCJI.mEt;
        pLVar12 = pUVar11.onRelease;
        EventDelegate.Set(pLVar12, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        return;
    }

    public void SetPrice()
    {
        string LNENGBAHBKI;
        UILabel this_00;
        Ultimate_Transcendence local_68;

        this_00 = this.PMMGHCAMOFN;
        local_68 = this.GetNextUltimateTable();
        LNENGBAHBKI = Inlined.FUN_024e6208(local_68.mLegend_ult_gold_price, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public Ultimate_Transcendence GetNextUltimateTable()
    {
        TableManager this_00;

        this_00 = TableManager.Instance;
        return this_00.GetUltimateTable((this.FHKHNNOKAMK.mUltimate_transcendence_level) + (1));
    }

    public int GetSkillId()
    {
        int iVar1;
        TableManager this_00;
        CharacterTableStr GStack_1a0;
        CharacterTableStr GStack_e8;

        this_00 = TableManager.Instance;
        GStack_e8 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
        iVar1 = this.FHKHNNOKAMK.mUltimate_transcendence_level;
        GStack_1a0 = GStack_e8;
        iVar1 = UIUtilityClass.GetChainSkillId(GStack_1a0, iVar1);
        return iVar1;
    }

    public bool IsEnoughGold()
    {
        bool bVar1;
        Ultimate_Transcendence GStack_68;

        GStack_68 = this.GetNextUltimateTable();
        bVar1 = UIUtilityClass.IsEnoughGoods(GameDefine.EGAME_GOODS_TYPE.GOLD, GStack_68.mLegend_ult_gold_price);
        return bVar1;
    }

    public bool IsEnoughMat()
    {
        int iVar1;
        int NBFKAKBLABM;
        TableManager pTVar3;
        UserInfo pUVar4;
        ItemObj GVar5;
        TableManager this_00;
        ItemObj GVar6;
        CharacterObj GStack_380;
        ItemTableStr local_2c0;
        CharacterTableStr GStack_270;
        ItemTableStr local_1b8;
        Ultimate_Transcendence GStack_168;

        GStack_168 = this.GetNextUltimateTable();
        pTVar3 = TableManager.Instance;
        local_1b8 = pTVar3.GetItemInfo(GStack_168.mLegend_ult_material_1_id);
        pUVar4 = UserInfo.Instance;
        GVar5 = pUVar4.GetItemObj(local_1b8.mTableID);
        pTVar3 = TableManager.Instance;
        iVar1 = this.FHKHNNOKAMK.mUltimate_transcendence_level;
        this_00 = TableManager.Instance;
        GStack_270 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
        NBFKAKBLABM = pTVar3.GetUltimateMat2Id((iVar1) + (1), GStack_270.mAttackRangeTableID);
        pTVar3 = TableManager.Instance;
        local_2c0 = pTVar3.GetItemInfo(NBFKAKBLABM);
        pUVar4 = UserInfo.Instance;
        GVar6 = pUVar4.GetItemObj(local_2c0.mTableID);
        GStack_380 = this.BIEPMBNKOLB.mCharObj;
        var auStack_120 = GStack_380;
        var bVar2 = auStack_120.Equals(new CharacterObj());
        return GStack_168.mLegend_ult_material_2_count <= GVar6.mCount && GStack_168.mLegend_ult_material_1_count <= GVar5.mCount && !bVar2;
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

    public void UI_Char_Trans_Ultimate_c_DisplayClass37_0__InitUltimateBt_b__3(Dictionary<string, object> recv)
    {
        int iVar1;
        int NBFKAKBLABM;
        TableManager pTVar3;
        UserInfo pUVar4;
        ItemObj GVar5;
        TableManager this_00;
        Dictionary<string, object> DGHADNOFDPD;
        UIManager pUVar6;
        UI_Char_Trans_Finish this_01;
        UI_Char this_02;
        UI_Char_Enchant_MatSlot this_03;
        
        this.APHKNKIECDM = false;
        Time.timeScale = 1.0f;
        var GStack_168 = this.GetNextUltimateTable();
        pTVar3 = TableManager.Instance;
        var GStack_1b8 = pTVar3.GetItemInfo(GStack_168.mLegend_ult_material_1_id);
        pUVar4 = UserInfo.Instance;
        GVar5 = pUVar4.GetItemObj(GStack_1b8.mTableID);
        pUVar4 = UserInfo.Instance;
        pUVar4.UpdateItem(new() { mId = GVar5.mId, mCount = (GVar5.mCount) - (GStack_168.mLegend_ult_material_1_count) });
        pTVar3 = TableManager.Instance;
        iVar1 = this.FHKHNNOKAMK.mUltimate_transcendence_level;
        this_00 = TableManager.Instance;
        var GStack_270 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
        NBFKAKBLABM = pTVar3.GetUltimateMat2Id((iVar1) + (1), GStack_270.mAttackRangeTableID);
        pTVar3 = TableManager.Instance;
        var GStack_2c0 = pTVar3.GetItemInfo(NBFKAKBLABM);
        pUVar4 = UserInfo.Instance;
        GVar5 = pUVar4.GetItemObj(GStack_2c0.mTableID);
        pUVar4 = UserInfo.Instance;
        pUVar4.UpdateItem(new() { mId = GVar5.mId, mCount = (GVar5.mCount) - (GStack_168.mLegend_ult_material_2_count) });
        pUVar4 = UserInfo.Instance;
        DGHADNOFDPD = recv["char_obj"] as Dictionary<string, object>;
        var GStack_380 = pUVar4.UpdateCharacter(DGHADNOFDPD);
        var auStack_120 = GStack_380;
        pUVar6 = UIManager.Instance;
        pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        pUVar6 = UIManager.Instance;
        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_Finish) as UI_Char_Trans_Finish;
        var auStack_440 = auStack_120;
        var GStack_500 = auStack_440;
        this_01.Init(GStack_500, UI_Char_Trans_Finish.eTYPE.ULTIMATE);
        pUVar4 = UserInfo.Instance;
        this_03 = this.BIEPMBNKOLB;
        var GStack_5c0 = this_03.mCharObj;
        pUVar4.RemoveChar(GStack_5c0.mUID);
        pUVar6 = UIManager.Instance;
        this_02 = pUVar6.GetCurrentMainUI() as UI_Char;
        var auStack_680 = auStack_120;
        var GStack_740 = auStack_680;
        this_02.Refresh(GStack_740, false);
        return;
    }
}