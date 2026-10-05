using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Event_Char : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private UILabel INEJCLDLMMF;
    private UILabel BFJFKNLDFAM;
    private UILabel KPCNFLNLPAL;
    private UISprite ADPGKHJFOIO;
    private UISprite EOOECADEAKJ;
    private GameObject NANAKACEOAG;
    private GameObject MKFFCNENKOP;
    private UIButton PEIPPIGHJBH;
    private UISprite ENIKKAFHKHM;
    private GameObject[] JELGGNOFAIK;
    private GameObject[] NNACALIEOAP;
    private GameObject[] AHGELECEMKH;
    private GameObject[] AOFDLNLHJBD;
    private GameObject[] AIIKKNMEJIP;
    private UIToggle[] CCIHHGADNCH;
    private List<GameDefine.GuardianMissionStr> IENANJHPMPM;
    private eDayOrder BLNJNJNMDEH;
    private Coroutine KEAOCDMJEHC;
    private WaitForSeconds HFLKGEIGGDM;

    public enum eDayOrder
    {
        Day1 = 1,
        Day2 = 2,
        Day3 = 3,
        Day4 = 4,
        Day5 = 5,
        Day6 = 6,
        Day7 = 7,
        MAX = 8
    }

    public override void Awake()
    {
        int uVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIButton pUVar6;
        Transform pTVar8;
        UISprite pUVar9;
        GameObject pGVar10;
        UIButton pUVar11;
        string pSVar15;
        List<EventDelegate> pLVar17;
        UIToggle[] pUVar18;
        GameObject[] pGVar19;
        int iVar20;
        Color CVar21;
        int iStack_8c;
        int iStack_88;
        int iStack_84;

        base.Awake();
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Title/UI_Popup_Event_char_Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardian_mission_001");
        pUVar3.text = pSVar5;
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Background_Label_Info");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardian_mission_002");
        pUVar3.text = pSVar5;
        pTVar2 = this.LOOBBJGDEEF.Find("Background/UI_Popup_Event_char_Button_X");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar17 = pUVar6.onClick;
        EventDelegate.Set(pLVar17, this.OnClickEvent_Close);
        pTVar2 = this.LOOBBJGDEEF.Find("Background/UI_Popup_Event_char_Btn_Guide");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar17 = pUVar6.onClick;
        EventDelegate.Set(pLVar17, this.OnClickEvent_Help);
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Reward_Info");
        pTVar8 = pTVar2.Find("Character_Portrait");
        pUVar9 = pTVar8.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar9;
        pTVar8 = pTVar2.Find("Character_Portrait/UI_Popup_Event_char_Character_Label_Week");
        pUVar3 = pTVar8.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardian_mission_005");
        pUVar3.text = pSVar5;
        pTVar8 = pTVar2.Find("Character_Portrait/UI_Popup_Event_char_Character_Label_Week/UI_Popup_Event_char_Character_Label_Char");
        pUVar3 = pTVar8.GetComponent<UILabel>();
        this.BFJFKNLDFAM = pUVar3;
        pUVar3.text = String.Empty;
        pTVar8 = pTVar2.Find("UI_Popup_Event_char_Reward_Info_Label_Title");
        pUVar3 = pTVar8.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardian_mission_003");
        pUVar3.text = pSVar5;
        pTVar8 = pTVar2.Find("UI_Popup_Event_char_Reward_Info_Label_Title/UI_Popup_Event_char_Reward_Info_Label_Time");
        pUVar3 = pTVar8.GetComponent<UILabel>();
        this.INEJCLDLMMF = pUVar3;
        pUVar3.text = String.Empty;
        pTVar8 = pTVar2.Find("Reward_Info_Group_Gauge/Reward_Info_Group_Gauge_Label_Point");
        pUVar3 = pTVar8.GetComponent<UILabel>();
        this.KPCNFLNLPAL = pUVar3;
        if ((pTVar2) != (null))
        {
            pTVar8 = pTVar2.Find("Reward_Info_Group_Gauge/Reward_Info_Group_Gauge_Label_Point/Reward_Info_Group_Gauge_Label_Title");
            pUVar3 = pTVar8.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("guardian_mission_008");
            pUVar3.text = pSVar5;
            pTVar8 = pTVar2.Find("Reward_Info_Group_Gauge/Gauge");
            pUVar9 = pTVar8.GetComponent<UISprite>();
            this.EOOECADEAKJ = pUVar9;
            pUVar9.fillAmount = 0.0f;
            pTVar8 = pTVar2.Find("Reward_Info_Group_Gauge/Gauge_Full");
            pGVar10 = pTVar8.gameObject;
            this.NANAKACEOAG = pGVar10;
            pGVar10.SetActive(false);
            pTVar8 = pTVar2.Find("Reward_Info_Group_Gauge/Gauge_Full_Cleared");
            pGVar10 = pTVar8.gameObject;
            this.MKFFCNENKOP = pGVar10;
            pGVar10.SetActive(false);
            pTVar8 = pTVar2.Find("Reward_Info_Group_Gauge/Reward_Info_Group_Gauge_Button_Get");
            pUVar11 = pTVar8.GetComponent<UIButton>();
            this.PEIPPIGHJBH = pUVar11;
            CVar21 = Color.white;
            pUVar11.disabledColor.r = CVar21.r;
            pUVar11.disabledColor.g = CVar21.g;
            pUVar11.disabledColor.b = CVar21.b;
            pUVar11.disabledColor.a = CVar21.a;
            pLVar17 = this.PEIPPIGHJBH.onClick;
            EventDelegate.Set(pLVar17, this.OnClickEvent_Reward);
            pTVar8 = pTVar2.Find("Reward_Info_Group_Gauge/Reward_Info_Group_Gauge_Button_Get/Background");
            pUVar9 = pTVar8.GetComponent<UISprite>();
            this.ENIKKAFHKHM = pUVar9;
            this.SetRewardButtonStatus(false);
            pTVar2 = pTVar2.Find("Reward_Info_Group_Gauge/Reward_Info_Group_Gauge_Button_Get/Reward_Info_Group_Gauge_Button_Get_Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("guardian_mission_006");
            pUVar3.text = pSVar5;
            iVar20 = 1;
            while (true)
            {
                iStack_84 = iVar20;
                pSVar5 = UtilityClass.StrFormat("Background/Group_Btn_Tab/Btn_Tab{0}", iStack_84);
                pTVar2 = this.LOOBBJGDEEF.Find(pSVar5);
                var pOVar13 = pTVar2.GetComponent<UIToggle>();
                var tg = pOVar13;
                var page = iVar20;
                var GKMEFHBPPKM = tg.onChange;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar1;

                    bVar1 = tg.value;
                    if (bVar1)
                    {
                        this.SetPage((eDayOrder)page);
                        return;
                    }
                    return;
                });
                pUVar18 = this.CCIHHGADNCH;
                uVar1 = page;
                pOVar13 = tg;
                pUVar18[uVar1] = pOVar13;
                pTVar2 = this.LOOBBJGDEEF;
                pSVar15 = UtilityClass.StrFormat("{0}/Background/Label", pSVar5);
                pTVar2 = pTVar2.Find(pSVar15);
                pUVar3 = pTVar2.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                pSVar15 = pTVar4.GetDescription("guardian_mission_007");
                iStack_88 = iVar20;
                pSVar15 = UtilityClass.StrFormat(pSVar15, iStack_88);
                pUVar3.text = pSVar15;
                pGVar19 = this.AOFDLNLHJBD;
                uVar1 = page;
                pGVar10 = pUVar3.gameObject;
                pGVar19[uVar1] = pGVar10;
                pTVar2 = this.LOOBBJGDEEF;
                pSVar15 = UtilityClass.StrFormat("{0}/Checkmark/Label", pSVar5);
                pTVar2 = pTVar2.Find(pSVar15);
                pUVar3 = pTVar2.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                pSVar15 = pTVar4.GetDescription("guardian_mission_007");
                iStack_8c = iVar20;
                pSVar15 = UtilityClass.StrFormat(pSVar15, iStack_8c);
                pUVar3.text = pSVar15;
                pGVar19 = this.AIIKKNMEJIP;
                uVar1 = page;
                pGVar10 = pUVar3.gameObject;
                pGVar19[uVar1] = pGVar10;
                pGVar19 = this.JELGGNOFAIK;
                uVar1 = page;
                pTVar2 = this.LOOBBJGDEEF;
                pSVar15 = UtilityClass.StrFormat("{0}/Badge", pSVar5);
                pTVar2 = pTVar2.Find(pSVar15);
                pGVar10 = pTVar2.gameObject;
                pGVar19[uVar1] = pGVar10;
                pGVar19 = this.JELGGNOFAIK;
                pGVar19[page].SetActive(false);
                pGVar19 = this.AHGELECEMKH;
                uVar1 = page;
                pTVar2 = this.LOOBBJGDEEF;
                pSVar15 = UtilityClass.StrFormat("{0}/Clear", pSVar5);
                pTVar2 = pTVar2.Find(pSVar15);
                pGVar10 = pTVar2.gameObject;
                pGVar19[uVar1] = pGVar10;
                pGVar19 = this.AHGELECEMKH;
                pGVar19[page].SetActive(false);
                pGVar19 = this.NNACALIEOAP;
                uVar1 = page;
                pTVar2 = this.LOOBBJGDEEF;
                pSVar5 = UtilityClass.StrFormat("{0}/Lock", pSVar5);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar10 = pTVar2.gameObject;
                pGVar19[uVar1] = pGVar10;
                pGVar19 = this.NNACALIEOAP;
                if ((pGVar19) == (null))
                {
                    break;
                }
                pGVar19[page].SetActive(false);
                iVar20 = (iVar20) + (1);
                if ((iVar20) == (8))
                {
                    pTVar2 = this.LOOBBJGDEEF.Find("Background/List/Scroll View/Grid");
                    if ((pTVar2) != (null))
                    {
                        var pUVar6_00 = pTVar2.GetComponent<UI_UPGridReuse>();
                        this.OKANNJAGFLH = pUVar6_00;
                        return;
                    }
                }
            }
        }
    }

    public void Start()
    {
        UserInfo pPVar1;

        pPVar1 = UserInfo.Instance;
        this.UpdateMissionInfo((eDayOrder)pPVar1.mGuardianMissionInfo.mCurrentDay);
        return;
    }

    public new void OnDestroy()
    {
        this.StopAllCoroutines();
        return;
    }

    public override void UpdateTarget()
    {
        int HHHAAPFAKPI;
        int iVar1;
        UserInfo pPVar2;

        pPVar2 = UserInfo.Instance;
        HHHAAPFAKPI = pPVar2.mGuardianMissionInfo.mSetID;
        iVar1 = LocalPlayerData.GetInt(LocalPlayerData.Type.GUARDIAN_MISSION_SET_ID);
        if ((iVar1) != (HHHAAPFAKPI))
        {
            LocalPlayerData.SetData_3(LocalPlayerData.Type.GUARDIAN_MISSION_SET_ID, HHHAAPFAKPI);
            if ((iVar1) != (0))
            {
                this.BLNJNJNMDEH = eDayOrder.Day1;
            }
        }
        this.UpdateMissionInfo(this.BLNJNJNMDEH);
        return;
    }

    public UI_Popup_Event_Char()
    {
        GameObject[] pGVar1;
        UIToggle[] pUVar2;
        List<GuardianMissionStr> this_00;
        WaitForSeconds this_01;

        pGVar1 = new GameObject[8];
        this.JELGGNOFAIK = pGVar1;
        pGVar1 = new GameObject[8];
        this.NNACALIEOAP = pGVar1;
        pGVar1 = new GameObject[8];
        this.AHGELECEMKH = pGVar1;
        pGVar1 = new GameObject[8];
        this.AOFDLNLHJBD = pGVar1;
        pGVar1 = new GameObject[8];
        this.AIIKKNMEJIP = pGVar1;
        pUVar2 = new UIToggle[8];
        this.CCIHHGADNCH = pUVar2;
        this_00 = new();
        this.IENANJHPMPM = this_00;
        this.BLNJNJNMDEH = eDayOrder.Day1;
        this_01 = new(1.0f);
        this.HFLKGEIGGDM = this_01;
        return;
    }

    public void OnClickEvent_Help()
    {
        UIManager this_00;
        UI_Settings_Help this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        this_01.Init(0x278d0, false, null);
        return;
    }

    public void SetRewardButtonStatus(bool HBNJHJGDBHA)
    {
        bool bVar2;
        BoxCollider x;
        string ppSVar3;
        UISprite this_00;

        x = this.PEIPPIGHJBH.GetComponent<BoxCollider>();
        if (HBNJHJGDBHA)
        {
            bVar2 = x != null;
            if (bVar2)
            {
                x.enabled = true;
            }
            this_00 = this.ENIKKAFHKHM;
            ppSVar3 = "ui_btn_3";
        }
        else
        {
            bVar2 = x != null;
            if (bVar2)
            {
                x.enabled = false;
            }
            this_00 = this.ENIKKAFHKHM;
            ppSVar3 = "ui_btn_1";
        }
        this_00.spriteName = ppSVar3;
        return;
    }

    public void UpdateMissionInfo(UI_Popup_Event_Char.eDayOrder APNKAKHFLEH)
    {
        bool bVar1;
        int iVar2;
        UserInfo pPVar3;
        TableManager pTVar5;
        string LNENGBAHBKI;
        List<RewardTableStr> this_00;
        Coroutine pCVar6;
        List<EventDelegate> GKMEFHBPPKM;
        UILabel this_01;
        UISprite pUVar8;
        UIToggle[] pUVar9;
        UIToggle pUVar10;
        CharRscTableStr GStack_270;
        RewardTableStr GStack_130;
        CharacterTableStr GStack_108;

        pPVar3 = UserInfo.Instance;
        iVar2 = pPVar3.mGuardianMissionInfo.mRewardID;
        if ((int)(APNKAKHFLEH - 1) < (7))
        {
            pUVar9 = this.CCIHHGADNCH;
            pUVar10 = pUVar9[(int)APNKAKHFLEH];
            bVar1 = pUVar10 != null;
            if (bVar1)
            {
                pUVar9 = this.CCIHHGADNCH;
                bVar1 = pUVar9[(int)APNKAKHFLEH].value;
                pUVar9 = this.CCIHHGADNCH;
                pUVar10 = pUVar9[(int)APNKAKHFLEH];
                if (bVar1)
                {
                    GKMEFHBPPKM = pUVar10.onChange;
                    EventDelegate.Execute(GKMEFHBPPKM);
                }
                else
                {
                    pUVar10.Set(true, true);
                }
            }
        }
        pTVar5 = TableManager.Instance;
        var auStack_1e8 = pTVar5.GetGuardianMissionReward(iVar2);
        this_01 = this.BFJFKNLDFAM;
        pTVar5 = TableManager.Instance;
        LNENGBAHBKI = pTVar5.GetDescription(auStack_1e8.mTitle);
        this_01.text = LNENGBAHBKI;
        pTVar5 = TableManager.Instance;
        this_00 = pTVar5.GetRewardTable(auStack_1e8.mRewardID);
        if (((this_00) != (null)) && 0 < this_00.Count)
        {
            var auStack_1e8_00 = this_00[0];
            if (auStack_1e8_00.mType == EGAME_GOODS_TYPE.CHAR)
            {
                pTVar5 = TableManager.Instance;
                GStack_130 = this_00[0];
                var auStack_1e8_01 = pTVar5.GetCharacterTable(GStack_130.mRewardID);
                GStack_108 = auStack_1e8_01;
                pTVar5 = TableManager.Instance;
                iVar2 = Inlined.FUN_01a25718(GStack_108);
                GStack_270 = pTVar5.GetCharResourceTable(iVar2);
                pUVar8 = this.ADPGKHJFOIO;
                UIUtilityClass.SetSprite(GStack_270.mPortraitIngame, pUVar8);
            }
        }
        pUVar8 = this.ADPGKHJFOIO;
        pUVar8.MakePixelPerfect();
        if ((this.KEAOCDMJEHC) != (null))
        {
            this.StopCoroutine(this.KEAOCDMJEHC);
            this.KEAOCDMJEHC = null;
        }
        var pMVar7 = this.UpdateTime();
        pCVar6 = this.StartCoroutine(pMVar7);
        this.KEAOCDMJEHC = pCVar6;
        this.UpdateTabInfo();
        this.UpdatePoint();
        return;
    }

    public void OnClickEvent_Close()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Event_Char);
        return;
    }

    public void OnClickEvent_Reward()
    {
        bool bVar1;
        int iVar2;
        UserInfo pPVar3;
        TableManager pTVar5;
        List<RewardTableStr> this_00;
        NetworkManager this_01;
        HttpData_GetGuardianMissionReward this_02;
        CommonMessageBox this_03;
        string NIALLLEJJJA;
        string AACDGMKJPIM;

        pPVar3 = UserInfo.Instance;
        var pMStack_70 = pPVar3.mGuardianMissionInfo;
        var uVar4 = Inlined.FUN_01a26d18(pMStack_70);
        if (uVar4)
        {
            pTVar5 = TableManager.Instance;
            this_00 = pTVar5.GetRewardTable(pMStack_70.mRewardID);
            if ((((this_00) != (null)) && 0 < this_00.Count && this_00[0].mType == EGAME_GOODS_TYPE.CHAR))
            {
                bVar1 = UIUtilityClass.IsEnoughSlot(1);
                if (!(bVar1))
                {
                    this_03 = CommonMessageBox.Instance;
                    pTVar5 = TableManager.Instance;
                    NIALLLEJJJA = pTVar5.GetDescription("common_msg0013");
                    AACDGMKJPIM = String.Empty;
                    if ((this_03) != (null))
                    {
                        this_03.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action IHDIMAPMCNH) =>
                        {
                            UPSceneManager this_00;

                            if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }
                            this_00 = UPSceneManager.Instance;
                            this_00.BeginFade(() =>
                            {
                                ToMove.Excute(Goto.Type.Char, false, 0, 0);
                                return;
                            }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                            return;
                        });
                        return;
                    }
                }
            }
            this_01 = NetworkManager.Instance;
            iVar2 = pMStack_70.mRewardID;
            this_02 = new(iVar2);
            this_01.SendPacket<HttpData_GetGuardianMissionReward>(this_02, (Dictionary<string, object> GDCDAPAAKAG) =>
            {
                bool bVar2;
                int iVar3;
                Dictionary<string, object> pDVar4;
                UIManager this_01;
                UI_Popup_Reward this_02;
                TableManager pTVar5;
                string GAFAKDPMIEG;
                string JOPFAMBEBEI;
                UserInfo pUVar6;
                List<RewardItemObj.Item> pLVar7;
                CharacterObj GStack_318;

                if ((GDCDAPAAKAG) == (null))
                {
                    return;
                }
                bVar2 = GDCDAPAAKAG.ContainsKey("reward_obj");
                if (!(bVar2))
                {
                    return;
                }
                pDVar4 = GDCDAPAAKAG["reward_obj"] as Dictionary<string, object>;
                var OVar8 = ServerObjectParser.ParseRewardItemObj(pDVar4, false);
                var rewardObj = OVar8;
                if ((OVar8.mReward_item_obj_list) == (null))
                {
                    return;
                }
                pLVar7 = rewardObj.mReward_item_obj_list;
                iVar3 = pLVar7.Count;
                if ((iVar3) == (0))
                {
                    return;
                }
                this_01 = UIManager.Instance;
                this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                bVar2 = this_02 != null;
                if (bVar2)
                {
                    pTVar5 = TableManager.Instance;
                    GAFAKDPMIEG = pTVar5.GetDescription("quest_btn_0003");
                    pTVar5 = TableManager.Instance;
                    JOPFAMBEBEI = pTVar5.GetDescription("quest_txt_0007");
                    OVar8 = rewardObj;
                    this_02.Init(GAFAKDPMIEG, JOPFAMBEBEI, OVar8, () =>
                    {
                        UIManager this_00;
                        UI_Popup_PlayerInfo this_01;

                        if ((rewardObj.mItemType) == EGAME_GOODS_TYPE.CHAR)
                        {
                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                            var this_02 = rewardObj.mReward_item_obj_list;
                            var auStack_188 = this_02[0];
                            var auStack_2f8 = auStack_188.mCharObj;
                            this_01.Init(auStack_188.mCharObj.mID, auStack_188.mCharObj.mLevel, false, auStack_2f8);
                        }
                        return;
                    }, 0, string.Empty);
                }
                pUVar6 = UserInfo.Instance;
                pLVar7 = rewardObj.mReward_item_obj_list;
                var GStack_198 = pLVar7[0];
                var auStack_258 = GStack_198;
                GStack_318 = auStack_258.mCharObj;
                pUVar6.AddNewChar(GStack_318);
                bVar2 = GDCDAPAAKAG.ContainsKey("guardian_mission_info");
                if (!(bVar2))
                {
                    return;
                }
                pUVar6 = UserInfo.Instance;
                pDVar4 = GDCDAPAAKAG["guardian_mission_info"] as Dictionary<string, object>;
                pUVar6.ParseGuardianMissionInfo(pDVar4);
                return;
            }, false);
        }
        return;
    }

    public void SetPage(eDayOrder KAGLLNMMLAM)
    {
        int iVar1;
        UserInfo pPVar2;
        TableManager this_00;
        List<GuardianMissionStr> pLVar3;
        List<GuardianMissionObj> this_04;
        UI_UPGridReuse pUVar5;
        int index;
        GuardianMissionObj GStack_d8;
        GuardianMissionObj GStack_c0;
        GuardianMissionStr GStack_a8;

        pPVar2 = UserInfo.Instance;
        iVar1 = pPVar2.mGuardianMissionInfo.mSetID;
        this_04 = pPVar2.mGuardianMissionInfo.mMissions;
        this.BLNJNJNMDEH = KAGLLNMMLAM;
        if ((this.IENANJHPMPM) != (null))
        {
            this.IENANJHPMPM.Clear();
            this.IENANJHPMPM = null;
        }
        this_00 = TableManager.Instance;
        pLVar3 = this_00.GetGurardianMissionList(iVar1, (int)KAGLLNMMLAM);
        this.IENANJHPMPM = pLVar3;
        if ((this_04) != (null))
        {
            index = 0;
            while (true)
            {
                iVar1 = pLVar3.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                GStack_a8 = this.IENANJHPMPM[index];
                var item = GStack_a8;
                iVar1 = this_04.FindIndex((GuardianMissionObj LBMMGPPOFME) =>
                {
                    return (LBMMGPPOFME.mID) == (item.mID);
                });
                if ((iVar1) != (-(1)))
                {
                    GStack_c0 = this_04[iVar1];
                    item.mProgressValueToServer = GStack_c0.mConditionValue;
                    GStack_d8 = this_04[iVar1];
                    item.mRewardIdToServer = GStack_d8.mRewardID;
                    pLVar3 = this.IENANJHPMPM;
                    var auStack_120 = item;
                    GStack_a8 = auStack_120;
                    pLVar3[index] = GStack_a8;
                }
                pLVar3 = this.IENANJHPMPM;
                index = (index) + (1);
            }
            pLVar3 = this.IENANJHPMPM;
        }
        if ((pLVar3) != (null))
        {
            pLVar3.Sort((GuardianMissionStr FJEDBJAPJOF, GuardianMissionStr OIHJFBFCPOI) =>
            {
                bool uVar1;
                int iVar2;

                var abStack_24 = Inlined.FUN_01a273b4(FJEDBJAPJOF);
                uVar1 = Inlined.FUN_01a273b4(OIHJFBFCPOI);
                var uVar3 = Inlined.FUN_012402dc(abStack_24, uVar1);
                if (!uVar3)
                {
                    abStack_24 = Inlined.FUN_01a273b4(FJEDBJAPJOF);
                    uVar1 = Inlined.FUN_01a273b4(OIHJFBFCPOI);
                    iVar2 = Inlined.FUN_012403e4(abStack_24, uVar1);
                    iVar2 = -(iVar2);
                }
                else
                {
                    abStack_24 = Inlined.FUN_01a27404(FJEDBJAPJOF);
                    uVar1 = Inlined.FUN_01a27404(OIHJFBFCPOI);
                    uVar3 = Inlined.FUN_012402dc(abStack_24, uVar1);
                    if (!uVar3)
                    {
                        abStack_24 = Inlined.FUN_01a27404(FJEDBJAPJOF);
                        uVar1 = Inlined.FUN_01a27404(OIHJFBFCPOI);
                        iVar2 = Inlined.FUN_012403e4(abStack_24, uVar1);
                    }
                    else
                    {
                        uVar3 = Inlined.FUN_024e61bc(FJEDBJAPJOF.mID, OIHJFBFCPOI.mID);
                        if (!uVar3)
                        {
                            iVar2 = Inlined.FUN_024e6118(FJEDBJAPJOF.mID, OIHJFBFCPOI.mID);
                        }
                        else
                        {
                            iVar2 = 0;
                        }
                    }
                }
                return iVar2;
            });
            pUVar5 = this.OKANNJAGFLH;
            pUVar5.InitSlots<UI_Popup_Event_Char_Slot>(this.InitSlot_TimeLimited);
            pUVar5 = this.OKANNJAGFLH;
            iVar1 = this.IENANJHPMPM.Count;
            pUVar5.UpdateSlotDatas(iVar1);
        }
        return;
    }

    public void UpdatePoint()
    {
        UserInfo pPVar2;
        string LNENGBAHBKI;
        UILabel this_00;
        GameObject this_01;
        bool value;
        float fVar3;

        pPVar2 = UserInfo.Instance;
        var uStack_70 = pPVar2.mGuardianMissionInfo;
        this_00 = this.KPCNFLNLPAL;
        var iStack_34 = uStack_70.mCurrentPoint;
        var iStack_38 = uStack_70.mRewardPoint;
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", iStack_34, iStack_38);
        this_00.text = LNENGBAHBKI;
        if ((uStack_70.mMaxPoint) == (0))
        {
            fVar3 = 0.0f;
        }
        else
        {
            fVar3 = (uStack_70.mCurrentPoint) / ((float)uStack_70.mMaxPoint);
        }
        this.EOOECADEAKJ.fillAmount = fVar3;
        this_01 = this.NANAKACEOAG;
        fVar3 = this.EOOECADEAKJ.fillAmount;
        if ((this_01) != (null))
        {
            this_01.SetActive((1.0f) <= (fVar3));
            if ((uStack_70.mCanReward) == (false))
            {
                value = (uStack_70.mMaxPoint) <= (uStack_70.mCurrentPoint);
            }
            else
            {
                value = false;
            }
            this.MKFFCNENKOP.SetActive(value);
            var bVar1 = Inlined.FUN_01a26d18(uStack_70);
            this.SetRewardButtonStatus(bVar1);
            return;
        }
    }

    public void UpdateTabInfo()
    {
        int iVar1;
        int EGLHNEONNIE;
        int iVar2;
        int uVar3;
        bool bVar4;
        int iVar5;
        int iVar6;
        UserInfo pPVar7;
        TableManager pTVar8;
        List<GuardianMissionStr> pLVar9;
        List<GuardianMissionObj> this_02;
        List<GuardianMissionObj> this_03;
        GameObject[] pGVar12;
        GameObject pGVar13;

        pPVar7 = UserInfo.Instance;
        EGLHNEONNIE = pPVar7.mGuardianMissionInfo.mSetID;
        this_03 = pPVar7.mGuardianMissionInfo.mMissions;
        iVar2 = pPVar7.mGuardianMissionInfo.mCurrentDay;
        var o = 1;
        do
        {
            pTVar8 = TableManager.Instance;
            pLVar9 = pTVar8.GetGurardianMissionList(EGLHNEONNIE, o);
            if ((pLVar9) != (null))
            {
                pGVar12 = this.NNACALIEOAP;
                uVar3 = o;
                pGVar12[uVar3].SetActive((iVar2) < (uVar3));
                pGVar12 = this.AOFDLNLHJBD;
                pGVar12[o].SetActive((uVar3) <= (iVar2));
                pGVar12 = this.AIIKKNMEJIP;
                pGVar12[o].SetActive((uVar3) <= (iVar2));
                if (((this_03) == (null)) || ((iVar2) < (uVar3)))
                {
                    pGVar12 = this.JELGGNOFAIK;
                    pGVar13 = pGVar12[o];
                    bVar4 = false;
                }
                else
                {
                    iVar5 = this_03.FindIndex((GuardianMissionObj LBMMGPPOFME) =>
                    {
                        bool bVar1;
                        TableManager this_00;
                        GuardianMissionStr GStack_78;

                        this_00 = TableManager.Instance;
                        GStack_78 = this_00.GetGuardianMission(LBMMGPPOFME.mID);
                        if (((LBMMGPPOFME.mRewardID) == (0)) && ((LBMMGPPOFME.mGroupID) == (o)))
                        {
                            bVar1 = (GStack_78.mConditionValue) <= (LBMMGPPOFME.mConditionValue);
                        }
                        else
                        {
                            bVar1 = false;
                        }
                        return bVar1;
                    });
                    pGVar12 = this.JELGGNOFAIK;
                    pGVar13 = pGVar12[o];
                    bVar4 = (iVar5) != (-(1));
                }
                pGVar13.SetActive(bVar4);
                pTVar8 = TableManager.Instance;
                bVar4 = pTVar8.IsBlockedFunctionControl("9004");
                if (!(bVar4))
                {
                    pLVar9 = pLVar9.FindAll((GuardianMissionStr LGMPNDOONNL) =>
                    {
                        return (LGMPNDOONNL.mGroupID) == (o);
                    });
                    iVar5 = pLVar9.Count;
                    this_02 = this_03.FindAll((GuardianMissionObj LGMPNDOONNL) =>
                    {
                        if ((LGMPNDOONNL.mRewardID) != (0))
                        {
                            return (LGMPNDOONNL.mGroupID) == (o);
                        }
                        return false;
                    });
                    iVar6 = this_02.Count;
                    pGVar12 = this.AHGELECEMKH;
                    pGVar13 = pGVar12[o];
                    if ((iVar6) == (iVar5))
                    {
                        pGVar12 = this.JELGGNOFAIK;
                        bVar4 = pGVar12[o].activeSelf;
                        if (bVar4)
                        {
                            bVar4 = false;
                        }
                        else
                        {
                            pGVar12 = this.NNACALIEOAP;
                            bVar4 = pGVar12[o].activeSelf;
                            bVar4 = !bVar4;
                        }
                    }
                    else
                    {
                        bVar4 = false;
                    }
                    UtilityClass.SetActiveSafe(pGVar13, bVar4);
                }
            }
            iVar1 = (o) + (1);
            o = iVar1;
            if ((7) < (iVar1))
            {
                return;
            }
        } while (true);
    }

    public IEnumerator UpdateTime()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UserInfo pPVar1;
        DateTime d1;
        DateTime d2;
        TableManager this_00;
        string pSVar2;
        NetworkManager this_01;
        HttpData_GetGuardianMissionInfo BMNGCPCMGPJ;
        WaitForSeconds pWVar4;
        UILabel this_02;
        UI_Popup_Event_Char pUVar5;
        double dVar6;
        TimeSpan TStack_48;

        bool BLOJAADLLBK = false;

        while (true)
        {
            pUVar5 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((BLOJAADLLBK) != (false))
                {
                    yield break;
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                BLOJAADLLBK = false;
                DKPPOLODFOJ = -(1);
            }
            pPVar1 = UserInfo.Instance;
            var POLJIIDCPPP = pPVar1.mGuardianMissionInfo.mRemainTime;
            d1 = ServerTimeInfo.GetTimeStamp(POLJIIDCPPP, true);
            d2 = ServerTimeInfo.GetServerCurrentTime(true);
            TStack_48 = d1 - d2;
            dVar6 = TStack_48.Ticks;
            if ((dVar6) <= (0.0f))
            {
                BLOJAADLLBK = true;
                pUVar5.INEJCLDLMMF.text = String.Empty;
                this_01 = NetworkManager.Instance;
                BMNGCPCMGPJ = new();
                this_01.SendPacket<HttpData_GetGuardianMissionInfo>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                {
                    UserInfo this_00;
                    this_00 = UserInfo.Instance;
                    this_00.ParseGuardianMissionInfo(KPKFOPLHEJN);
                    return;
                }, false);
            }
            else
            {
                this_02 = pUVar5.INEJCLDLMMF;
                this_00 = TableManager.Instance;
                pSVar2 = this_00.GetDescription("guardian_mission_004");
                var uStack_54 = Inlined.FUN_00fafb4c(TStack_48);
                var uStack_58 = Inlined.FUN_00fafb78(TStack_48);
                var uStack_5c = Inlined.FUN_00fafbc0(TStack_48);
                pSVar2 = UtilityClass.StrFormat_2(pSVar2, uStack_54, uStack_58, uStack_5c);
                this_02.text = pSVar2;
            }
            pWVar4 = pUVar5.HFLKGEIGGDM;
            DKPPOLODFOJ = 1;
            HNDLHAEMIJF = pWVar4;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void InitSlot_TimeLimited(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool bVar1;
        UI_Popup_Event_Char_Slot this_00;
        GuardianMissionStr GStack_c0;
        GuardianMissionStr GStack_78;

        this_00 = KPABBBGBLAP.GetComponent<UI_Popup_Event_Char_Slot>();
        bVar1 = this_00 != null;
        if (bVar1)
        {
            GStack_78 = this.IENANJHPMPM[FGNBLEPEEJI];
            GStack_c0 = GStack_78;
            this_00.SetData(GStack_c0);
        }
        return;
    }
}