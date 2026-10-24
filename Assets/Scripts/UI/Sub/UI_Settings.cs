using hive;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static HiveV4Info;

[CanBack]
public class UI_Settings : BaseSubUI
{
    private UISlider FBIEGIPBODI;
    private UISlider CIHLMKBENPP;
    private GameObject KDPBJJHCGFG;
    private GameObject HPFJAGBIOMK;
    private bool FMDFOJODBEL;
    private bool JFJNAMGOIPJ;
    private bool LMACBPPCGLG;
    private bool _FGLDDLDFPPO_k__BackingField;

    public override void Awake()
    {
        bool bVar1;
        int iVar2;
        EGAME_SERVER GVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UserInfo pUVar8;
        UserInfo this_00;
        UISprite pUVar9;
        UIButton pUVar10;
        Callback pEVar11;
        Account pHVar12;
        GameObject pGVar13;
        NetworkManager pNVar14;
        GameInfo this_01;
        BoxCollider this_02;
        UIWidget pUVar18;
        UISprite this_03;
        string value;
        string ppSVar21;
        List<EventDelegate> pLVar22;
        Color CVar23;
        UserInfoObj GStack_150;

        base.Awake();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Menu_Tab/Btn_Tab1/Background/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_002");
        pUVar5.text = pSVar7;
        pUVar8 = UserInfo.Instance;
        this_00 = UserInfo.Instance;
        GStack_150 = this_00.UserInfoObj;
        iVar2 = pUVar8.GetRepresentativeCharResourceTableID_ByCharUID(GStack_150.mRepresentative);
        if ((0) < (iVar2))
        {
            pTVar6 = TableManager.Instance;
            var GStack_150_00 = pTVar6.GetCharResourceTable(iVar2);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("User_Info/Profile/Portrait");
            pUVar9 = pTVar4.GetComponent<UISprite>();
            UIUtilityClass.SetSprite(GStack_150_00.mPortraitSprite, pUVar9);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Profile/Portrait");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, () =>
        {
            bool bVar1;
            Account pHVar2;
            CommonMessageBox this_01;
            TableManager this_02;
            string NIALLLEJJJA;
            long KOCIPOLHCAA;

            if ((this._FGLDDLDFPPO_k__BackingField) == (false))
            {
                this._FGLDDLDFPPO_k__BackingField = true;
                bVar1 = EditorGameOption.IsValid_HiveModule;
                if (bVar1)
                {
                    bVar1 = HiveV4Info.IsConnected(AuthV4.ProviderType.HIVE);
                    if (bVar1)
                    {
                        pHVar2 = HiveV4Info.Player;
                        KOCIPOLHCAA = pHVar2.ID;
                        AuthV4.showProfile(KOCIPOLHCAA, (ResultAPI NOOCCCJJMLB) =>
                        {
                            this._FGLDDLDFPPO_k__BackingField = false;
                            return;
                        });
                        return;
                    }
                }
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                NIALLLEJJJA = this_02.GetDescription("game_option_076");
                this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                this._FGLDDLDFPPO_k__BackingField = false;
            }
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Label_HiveId");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_005");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Label_HiveId/Label_Id");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pUVar5.text = string.Empty;
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            pHVar12 = HiveV4Info.Player;
            pSVar7 = Inlined.FUN_024e6cc8(pHVar12.ID);
        }
        else
        {
            pSVar7 = LocalPlayerData.GetString(LocalPlayerData.Type.ID);
        }
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Label_UserId");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_006");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Label_UserId/Label_Id");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pUVar8 = UserInfo.Instance;
        GStack_150 = pUVar8.UserInfoObj;
        pUVar5.text = GStack_150.mGameNickName;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Btn_Japan_Moonstone");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickJapanMoonstone);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_088");
        pUVar5.text = pSVar7;
        pGVar13 = pUVar10.gameObject;
        pGVar13.SetActive(false);
        pNVar14 = NetworkManager.Instance;
        GVar3 = pNVar14.GameServerType;
        if (GVar3 == EGAME_SERVER.JAPAN)
        {
            pUVar8 = UserInfo.Instance;
            GStack_150 = pUVar8.UserInfoObj;
            bVar1 = GStack_150.mCountry.Equals("JP");
            if (bVar1)
            {
                this_01 = GameInfo.Instance;
                pSVar7 = this_01.CurrentLanguage;
                var pOVar15 = Enum.Parse(typeof(ELANGUAGE_TYPE), pSVar7);
                var plVar17 = (ELANGUAGE_TYPE)pOVar15;
                if ((plVar17) == ELANGUAGE_TYPE.Japanese)
                {
                    pGVar13 = pUVar10.gameObject;
                    pGVar13.SetActive(true);
                }
            }
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Btn_Server");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickChangeServer);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_007");
        pUVar5.text = pSVar7;
        pNVar14 = NetworkManager.Instance;
        bVar1 = pNVar14.IsValidGameServer;
        if (bVar1)
        {
            bVar1 = HiveV4Info.IsIP_China;
            if (bVar1)
            {
                this_02 = pUVar10.GetComponent<BoxCollider>();
                this_02.enabled = false;
                pUVar18 = pUVar10.GetComponent<UISprite>();
                CVar23 = Color.gray;
                pUVar18.color = CVar23;
                pUVar18 = pUVar10.GetComponentInChildren<UILabel>();
                CVar23 = Color.gray;
                pUVar18.color = CVar23;
            }
        }
        pTVar4 = this.LOOBBJGDEEF.Find("User_Info/Btn_Account");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickAccountConnection);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("server_msg0020");
        pUVar5.text = pSVar7;
        pTVar4 = this.LOOBBJGDEEF.Find("User_Info/Btn_Leader");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickSocialLeaderboard);
        pTVar4 = this.LOOBBJGDEEF.Find("User_Info/Btn_Achievement");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickSocialAchievement);
        pTVar4 = this.LOOBBJGDEEF.Find("User_Info/Btn_Leader/Icon_Leader");
        pUVar9 = pTVar4.GetComponent<UISprite>();
        pTVar4 = this.LOOBBJGDEEF.Find("User_Info/Btn_Achievement/Icon_Leader");
        this_03 = pTVar4.GetComponent<UISprite>();
        iVar2 = UPVersionInfo.GameIndexByAppID;
        if ((iVar2) != (0xb0c))
        {
            iVar2 = UPVersionInfo.GameIndexByAppID;
            if ((iVar2) != (0xb0b))
            {
                pUVar9.spriteName = "ui_icon_leaderboard";
                ppSVar21 = "ui_icon_achievement";
                goto LAB_01f9a2a4;
            }
        }
        pUVar9.spriteName = "ui_icon_leaderboard_ios";
        ppSVar21 = "ui_icon_achievement_ios";
    LAB_01f9a2a4:
        this_03.spriteName = ppSVar21;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Btn_Ok");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickOK_UserInfo);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Btn_Menu/Btn_Hive");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickHive);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_075");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Btn_Menu/Btn_Clause");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickUserAgreement);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_009");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Btn_Menu/Btn_Inquiry");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickQnA);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_010");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Btn_Menu/Btn_Logout");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickLogOut);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_011");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Version/Label_Game_Version");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_012");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Version/Label_Num");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar7 = UPVersionInfo.AppVersion;
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("User_Info/Version/Label_patch");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar7 = UPVersionInfo.ClientPatchVersion;
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Menu_Tab/Btn_Tab2/Background/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pUVar5.text = pTVar6.GetDescription("game_option_003");
        this.InitSound();
        this.InitGraphicOption();
        this.InitSkillDirection();
        this.InitBossDirection();
        this.InitSaveMode();
        this.InitVibration();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Game_Option/Btn_Ok");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Set(pLVar22, this.ClickOK_GameOption);
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Menu_Tab/Btn_Tab3/Background/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_004");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Battle_Request/Icon/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_030");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Battle_Request/Btn_Option");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Add(pLVar22, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Battle_Request);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Alarm_Option/Icon/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_031");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Alarm_Option/Btn_Option");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Add(pLVar22, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Alarm_Popup);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Language_Option/Icon/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_032");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Language_Option/Btn_Option");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Add(pLVar22, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Language_Popup);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Video_Watching/Icon/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_079");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Video_Watching/Btn_Option");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Add(pLVar22, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Video_Play);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Vocal_Down/Icon/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_080");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/List/Vocal_Down/Btn_Option");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Add(pLVar22, () =>
        {
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;
            string AACDGMKJPIM;

            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("game_option_081");
            AACDGMKJPIM = String.Empty;
            this_00.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action IHDIMAPMCNH) =>
            {
                string HHHAAPFAKPI;
                UPSceneManager this_00;

                if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
                {
                    HHHAAPFAKPI = DOWNLOAD_VOICE.YES.ToString();
                    LocalPlayerData.SetData_2(LocalPlayerData.Type.DOWNLOAD_VOICE, HHHAAPFAKPI);
                    this_00 = UPSceneManager.Instance;
                    this_00.GameStart(true);
                }
                return;
            });
            return;
        });
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Dim");
        pGVar13 = pTVar4.gameObject;
        pSVar7 = LocalPlayerData.GetString(LocalPlayerData.Type.DOWNLOAD_VOICE);
        value = DOWNLOAD_VOICE.YES.ToString();
        bVar1 = pSVar7.Equals(value);
        if (bVar1)
        {
            pGVar13.SetActive(true);
            pUVar10.isEnabled = false;
        }
        else
        {
            pGVar13.SetActive(false);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/Btn_Help");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Add(pLVar22, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0, false, null);
            return;
        });
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("lobby_0018");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/Btn_Reset");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Add(pLVar22, () =>
        {
            UserInfo this_00;
            CommonMessageBox this_01;
            TableManager this_02;
            string NIALLLEJJJA;
            UIManager this_03;
            GuildUserObj GStack_98;

            this_00 = UserInfo.Instance;
            GStack_98 = this_00.mGuildUserInfo;
            if ((GStack_98.mGuildUID) < (1))
            {
                this_03 = UIManager.Instance;
                this_03.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Reset_Popup);
            }
            else
            {
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                NIALLLEJJJA = this_02.GetDescription("game_option_074");
                this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            }
            return;
        });
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_033");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("System_Option/Btn_Ok");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        pLVar22 = pUVar10.onClick;
        EventDelegate.Add(pLVar22, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings);
            return;
        });
        pTVar4 = pUVar10.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Title/Label_Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_001");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Menu_Tab/Btn_Tab1/Checkmark/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_002");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Menu_Tab/Btn_Tab2/Checkmark/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_003");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Menu_Tab/Btn_Tab3/Checkmark/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_004");
        pUVar5.text = pSVar7;
        return;
    }

    public void ClickAccountConnection()
    {
        bool bVar2;
        UIManager this_00;
        UI_Settings_Account this_01;
        CommonMessageBox this_02;

        bVar2 = EditorGameOption.IsValid_HiveModule;
        if ((!(bVar2)) && !EditorGameOption.IsValidAccountSimulatorInEditor)
        {
            this_02 = CommonMessageBox.Instance;
            if ((this_02) != (null))
            {
                this_02.ShowDebug("ì§?ì??í??ì§? ì??ë?? ë¹?ë??ì??ë??ë?¤.", "Account Connection");
                return;
            }
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Account) as UI_Settings_Account;
        bVar2 = this_01 == null;
        if (!(bVar2))
        {
            if ((this_01) != (null))
            {
                this_01.UpdateSync();
                return;
            }
        }
        LogClass.DebugLogError("ê³?ì ? ì?°ë?? UIë¥¼ ì??ì?±í?  ì?? ì??ì?µë??ë?¤.", null);
        return;
    }

    public void ClickOK_GameOption()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings);
        return;
    }

    public void ClickOK_UserInfo()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings);
        return;
    }

    public void ClickQnA()
    {
        bool bVar1;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if ((bVar1) && ((this._FGLDDLDFPPO_k__BackingField) == (false)))
        {
            this._FGLDDLDFPPO_k__BackingField = true;
            AuthV4.showInquiry((ResultAPI NOOCCCJJMLB) =>
            {
                string MOBPMGIGFHI;
                this._FGLDDLDFPPO_k__BackingField = false;
                MOBPMGIGFHI = NOOCCCJJMLB.toString();
                UtilityClass.DeviceTestLogger("showInquiry", MOBPMGIGFHI);
                return;
            });
            return;
        }
        return;
    }

    public void ClickJapanMoonstone()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Japan_Moonstone);
        return;
    }

    public void ClickSocialAchievement()
    {
        bool bVar1;
        CommonMessageBox this_00;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            Achievement.Show();
            return;
        }
        this_00 = CommonMessageBox.Instance;
        this_00.ShowDebug("ьз?ь??э??ьз? ь??ы?? ы╣?ы??ь??ы??ы?д.", "Social Achievement");
        return;
    }

    public void ClickSocialLeaderboard()
    {
        bool bVar1;
        CommonMessageBox this_00;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            LeaderBoard.Show();
            return;
        }
        this_00 = CommonMessageBox.Instance;
        this_00.ShowDebug("ьз?ь??э??ьз? ь??ы?? ы╣?ы??ь??ы??ы?д.", "Social Leaderboard");
        return;
    }

    public void ClickUserAgreement()
    {
        bool bVar1;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if ((bVar1) && ((this._FGLDDLDFPPO_k__BackingField) == (false)))
        {
            this._FGLDDLDFPPO_k__BackingField = true;
            AuthV4.showTerms((ResultAPI NOOCCCJJMLB) =>
            {
                string MOBPMGIGFHI;
                this._FGLDDLDFPPO_k__BackingField = false;
                MOBPMGIGFHI = NOOCCCJJMLB.toString();
                UtilityClass.DeviceTestLogger("showTerms", MOBPMGIGFHI);
                return;
            });
            return;
        }
        return;
    }

    public void InitBossDirection()
    {
        bool IINBFAGPPKF;
        Transform pTVar1;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameInfo this_03;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Game_Option/BossEffect/Icon/Label");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("game_option_104");
        this_01.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Game_Option/BossEffect/Toggle_On");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        var tgBossDirection = pOVar2;
        this_03 = GameInfo.Instance;
        IINBFAGPPKF = this_03.IsBossDirection;
        pOVar2.Set(IINBFAGPPKF, true);
        var GKMEFHBPPKM = tgBossDirection.onChange;
        EventDelegate.Add(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            TableManager this_00;
            GameInfo this_01;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("option_bossDirection");
            if (!(bVar1))
            {
                this_01 = GameInfo.Instance;
                bVar1 = tgBossDirection.value;
                this_01.IsBossDirection = bVar1;
                return;
            }
            bVar1 = tgBossDirection.value;
            if (bVar1)
            {
                return;
            }
            tgBossDirection.value = true;
            return;
        });
        return;
    }

    public void InitGraphicOption()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Game_Option/Graphic/Icon/Label");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("game_option_078");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Game_Option/Graphic/UI_Settings_Graphic_Option_Popup_Btn_Option");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Add(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Graphic_Option_Popup);
            return;
        });
        return;
    }

    public void ClickChangeServer()
    {
        bool bVar1;
        CommonMessageBox pCVar2;
        TableManager this_00;
        string NIALLLEJJJA;
        NetworkManager this_01;
        UIManager this_02;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            bVar1 = HiveV4Info.IsGuestUser;
            if (bVar1)
            {
                pCVar2 = CommonMessageBox.Instance;
                this_00 = TableManager.Instance;
                NIALLLEJJJA = this_00.GetDescription("game_option_073");
                pCVar2.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                return;
            }
        }
        this_01 = NetworkManager.Instance;
        bVar1 = this_01.IsValidGameServer;
        if (bVar1)
        {
            this_02 = UIManager.Instance;
            this_02.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Server_Popup);
            return;
        }
        pCVar2 = CommonMessageBox.Instance;
        pCVar2.ShowDebug("ì??ë²?ë¥¼ ë³?ê²½í?  ì?? ì??ì?µë??ë?¤.", string.Empty);
        return;
    }

    public void ClickHive()
    {
        bool bVar1;
        Account pHVar2;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        long KOCIPOLHCAA;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if ((bVar1) && ((this._FGLDDLDFPPO_k__BackingField) == (false)))
        {
            this._FGLDDLDFPPO_k__BackingField = true;
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                bVar1 = HiveV4Info.IsConnected(AuthV4.ProviderType.HIVE);
                if (bVar1)
                {
                    pHVar2 = HiveV4Info.Player;
                    KOCIPOLHCAA = pHVar2.ID;
                    AuthV4.showProfile(KOCIPOLHCAA, (ResultAPI NOOCCCJJMLB) =>
                    {
                        this._FGLDDLDFPPO_k__BackingField = false;
                        return;
                    });
                    return;
                }
            }
            this_01 = CommonMessageBox.Instance;
            this_02 = TableManager.Instance;
            NIALLLEJJJA = this_02.GetDescription("game_option_076");
            this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            this._FGLDDLDFPPO_k__BackingField = false;
        }
        return;
    }

    public void ClickLogOut()
    {
        bool bVar1;
        NetworkManager this_00;
        CommonMessageBox pCVar2;
        TableManager pTVar3;
        string pSVar4;
        string ppSVar5;
        string AACDGMKJPIM;

        this_00 = NetworkManager.Instance;
        bVar1 = this_00.CheckNetworkState();
        if (bVar1)
        {
            bVar1 = HiveV4Info.IsGuestUser;
            if ((!(bVar1)) || EditorGameOption.IsValidAccountSimulatorInEditor)
            {
                pCVar2 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("game_option_021");
                AACDGMKJPIM = String.Empty;
                pCVar2.ShowYesNo(pSVar4, AACDGMKJPIM, AACDGMKJPIM, this.MessageBoxAction_LogOut);
                return;
            }
            pCVar2 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            ppSVar5 = "game_option_022";
        }
        else
        {
            pCVar2 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            ppSVar5 = "common_msg0022";
        }
        pSVar4 = pTVar3.GetDescription(ppSVar5);
        pCVar2.ShowOk(pSVar4, string.Empty, string.Empty, null);
        return;
    }

    public void InitSaveMode()
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        GameInfo pGVar8;
        GameObject BGPFPBHEKJL;
        UIEventTrigger pUVar9;
        List<EventDelegate> pLVar10;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Option/Saving_Mode/Icon/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_027");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Option/Saving_Mode/Toggle_On");
        var pOVar6 = pTVar2.GetComponent<UIToggle>();
        var tgSaveMode = pOVar6;
        var GKMEFHBPPKM = tgSaveMode.onChange;
        EventDelegate.Add(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            TableManager this_00;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("option_SaveMode");
            if (bVar1)
            {
                bVar1 = tgSaveMode.value;
                if (!(bVar1))
                {
                    return;
                }
                tgSaveMode.value = false;
            }
            bVar1 = tgSaveMode.value;
            this.ChangeSaveMode(bVar1);
            return;
        });
        pGVar8 = GameInfo.Instance;
        bVar1 = pGVar8.IsSavingMode;
        this.JFJNAMGOIPJ = bVar1;
        tgSaveMode.value = bVar1;
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("option_SaveMode");
        if (bVar1)
        {
            bVar1 = tgSaveMode.value;
            if (bVar1)
            {
                tgSaveMode.value = false;
                pGVar8 = GameInfo.Instance;
                pGVar8.IsSavingMode = false;
            }
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Option/Saving_Mode/Icon/ToolTip/Description");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_029");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Option/Saving_Mode/Icon/ToolTip");
        BGPFPBHEKJL = pTVar2.gameObject;
        this.HPFJAGBIOMK = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Option/Saving_Mode/Icon/Btn_Help");
        pUVar9 = pTVar2.GetComponent<UIEventTrigger>();
        pLVar10 = pUVar9.onPress;
        EventDelegate.Add(pLVar10, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.HPFJAGBIOMK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        pLVar10 = pUVar9.onRelease;
        EventDelegate.Add(pLVar10, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.HPFJAGBIOMK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        });
        return;
    }

    public void InitSkillDirection()
    {
        bool IINBFAGPPKF;
        Transform pTVar1;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameInfo this_03;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Game_Option/SkillEffect/Icon/Label");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("battle0057");
        this_01.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Game_Option/SkillEffect/Toggle_On");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        var tgSkillDirection = pOVar2;
        this_03 = GameInfo.Instance;
        IINBFAGPPKF = this_03.IsSkillDirection;
        pOVar2.Set(IINBFAGPPKF, true);
        var GKMEFHBPPKM = tgSkillDirection.onChange;
        EventDelegate.Add(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            TableManager this_00;
            GameInfo this_01;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("option_skillDirection");
            if (!(bVar1))
            {
                this_01 = GameInfo.Instance;
                bVar1 = tgSkillDirection.value;
                this_01.IsSkillDirection = bVar1;
                return;
            }
            bVar1 = tgSkillDirection.value;
            if (bVar1)
            {
                tgSkillDirection.value = false;
                return;
            }
            return;
        });
        return;
    }

    public void InitSound()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Game_Option/Sound/Icon/Label");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("game_option_077");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Game_Option/Sound/UI_Settings_Sound_Option_Popup_Btn_Option");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickSoundOption);
        return;
    }

    public void InitVibration()
    {
        bool bVar1;
        Transform pTVar2;
        GameInfo pGVar4;
        TableManager pTVar5;
        UILabel this_02;
        string LNENGBAHBKI;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Option/Finish_Battle_Alarm/Toggle_On");
        var pOVar3 = pTVar2.GetComponent<UIToggle>();
        var tgVibration = pOVar3;
        var GKMEFHBPPKM = tgVibration.onChange;
        EventDelegate.Add(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            TableManager this_00;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("option_Vibration");
            if (bVar1)
            {
                bVar1 = tgVibration.value;
                if (!(bVar1))
                {
                    return;
                }
                tgVibration.value = false;
            }
            bVar1 = tgVibration.value;
            this.ChangeVibration(bVar1);
            return;
        });
        pOVar3 = tgVibration;
        pGVar4 = GameInfo.Instance;
        bVar1 = pGVar4.IsVibration;
        pOVar3.value = bVar1;
        pTVar5 = TableManager.Instance;
        bVar1 = pTVar5.IsBlockedFunctionControl("option_Vibration");
        if (bVar1)
        {
            bVar1 = tgVibration.value;
            if (bVar1)
            {
                tgVibration.value = false;
                pGVar4 = GameInfo.Instance;
                pGVar4.IsVibration = false;
            }
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Game_Option/Finish_Battle_Alarm/Icon/Label");
        this_02 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        LNENGBAHBKI = pTVar5.GetDescription("game_option_028");
        this_02.text = LNENGBAHBKI;
        return;
    }

    public void ClickSoundOption()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Sound_Option_Popup);
        return;
    }

    public void MessageBoxAction_LogOut(UI_MessageBox.Action HPKAGJKGDMC)
    {
        bool bVar2;
        CommonMessageBox this_00;
        TableManager pTVar3;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        string AACDGMKJPIM;

        if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
        {
            bVar2 = EditorGameOption.IsValidAccountSimulatorInEditor;
            if (bVar2)
            {
                HiveV4Info.IsShowIDPList = true;
                HiveV4Info.IsBlockCreateGuestUser = true;
                this_00 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                NIALLLEJJJA = pTVar3.GetDescription("title0015");
                AACDGMKJPIM = String.Empty;
                pTVar3 = TableManager.Instance;
                AHFAENKFOJE = pTVar3.GetDescription("common0003");
                this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, (UI_MessageBox.Action PIMCCONDLBI) =>
                {
                    UPSceneManager this_00;
                    LocalPlayerData.ResetLocalDataByAccount();
                    this_00 = UPSceneManager.Instance;
                    this_00.GameStart(true);
                    return;
                });
                return;
            }
            bVar2 = HiveV4Info.IsGuestUser;
            if (!(bVar2))
            {
                AuthV4.signOut((ResultAPI NOOCCCJJMLB) =>
                {
                    bool bVar1;
                    CommonMessageBox this_00;
                    TableManager pTVar2;
                    string NIALLLEJJJA;
                    string AHFAENKFOJE;
                    string AACDGMKJPIM;

                    bVar1 = NOOCCCJJMLB.isSuccess();
                    if (!(bVar1))
                    {
                        CommonMessageBox.Instance.ShowOk(TableManager.Instance.GetDescription("title0016"), string.Empty, string.Empty, null);
                        return;
                    }
                    HiveV4Info.IsShowIDPList = true;
                    //HiveV4Info.IsBlockCreateGuestUser = true;
                    this_00 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    NIALLLEJJJA = pTVar2.GetDescription("title0015");
                    AACDGMKJPIM = String.Empty;
                    pTVar2 = TableManager.Instance;
                    AHFAENKFOJE = pTVar2.GetDescription("common0003");
                    this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, (UI_MessageBox.Action PIMCCONDLBI) =>
                    {
                        UPSceneManager this_00;
                        LocalPlayerData.ResetLocalDataByAccount();
                        this_00 = UPSceneManager.Instance;
                        this_00.GameStart(true);
                        return;
                    });
                    return;
                });
                return;
            }
        }
        return;
    }

    public void ChangeSaveMode(bool DEHMJKJNEFK)
    {
        bool bVar1;
        TableManager this_00;
        GameInfo this_01;
        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_SaveMode");
        JFJNAMGOIPJ = DEHMJKJNEFK && !bVar1;
        this_01 = GameInfo.Instance;
        this_01.IsSavingMode = (this.JFJNAMGOIPJ) != (false);
        return;
    }

    public void ChangeVibration(bool KCNMMMDJOCG)
    {
        bool bVar1;
        TableManager this_00;
        GameInfo this_01;
        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_Vibration");
        LMACBPPCGLG = KCNMMMDJOCG & !bVar1;
        this_01 = GameInfo.Instance;
        this_01.IsVibration = (this.LMACBPPCGLG) != (false);
        return;
    }

}