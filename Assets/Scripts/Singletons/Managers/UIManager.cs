using Goto;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;
using static UIRect;

public class UIManager : MonoSingletonT<UIManager>
{
    private bool _HICMGPIINFN_k__BackingField;
    private UICamera _JPDDJGCDDDN_k__BackingField;
    private Rect _FPLGEHBKIHN_k__BackingField;
    private UIRoot _GNEOPJPALDA_k__BackingField;
    public UISprite mSpFullScreen;
    public UISprite mSpDeviceScreen;
    private BaseMainUI AFHKBFHOKHK;
    private Stack<eMAIN_UI> AMOOAOLDOJM;
    public Dictionary<eSUB_UI, BaseSubUI> DOHCFJEIABM;
    private Transform LOOBBJGDEEF;
    private SystemLanguage BECNDJKBDEK;
    public readonly string mFontName_japan_bold;
    public readonly string mFontName_french_medium;
    public readonly string mFontName_french_bold;
    public readonly string mFontName_default_medium;
    public readonly string mFontName_default_bold;
    public readonly string mFontName_thai_medium;
    public readonly string mFontName_thai_bold;
    private UIFont LLOKEKBDGBI;
    private UIFont BAKCBOPJPHM;
    private CameraShake DCPOOPPJIAE;
    private const float HMDCCLFOGDI = 0.33333f;
    private float ILEDLFCOLCF;
    private GameDefine.DeviceScreenTableDataStr _NBOJKCIKEON_k__BackingField;

    public enum eSINGLE_UI
    {
        UI_Indicator = 0,
        UI_Block = 1,
        UI_TutorialBlock = 2,
        UI_Arena_Block = 3,
        UI_Tutorial = 4,
        UI_MessageBox = 5,
        UI_MessageBox_HighDepth = 6,
        UI_Loading = 7,
        UI_Loading_Server = 8,
        UI_Arena_Synchronization = 9,
        UI_Arena_Matching = 10,
        UI_Fading = 11,
        UI_Profiler_Memory = 12,
        UI_Profiler_Fps = 13,
        UI_Profiler_Performance = 14,
        UI_GMSNotice = 15,
        UI_Community_Chat = 16
    }

    public enum eMAIN_UI
    {
        NONE = 0,
        UI_Title = 1,
        UI_Lobby = 2,
        UI_Cheat = 3,
        UI_Challenge = 4,
        UI_Summon = 5,
        UI_Ready_BattleTool = 6,
        UI_Battle = 7,
        UI_WorldMap = 8,
        UI_Cronous = 9,
        UI_Char = 10,
        UI_Goodwill_Char = 11,
        UI_Refinery = 12,
        UI_Arena = 13,
        UI_Pvp = 14,
        UI_Collection = 15,
        UI_Dungeon_Awaken = 16,
        UI_Dungeon_Equip = 17,
        UI_Dungeon_Evolution = 18,
        UI_Dungeon_Week = 19,
        UI_Dungeon_Event = 20,
        UI_Logo = 21,
        UI_Shop = 22,
        UI_Combination = 23,
        UI_Special_Mission = 24,
        UI_Guild_Battle = 25,
        UI_WorldBoss = 26,
        UI_Dimension_Shift = 27,
        UI_Shop_Costume = 28,
        UI_Expedition = 29,
        UI_Shop_Event = 30,
        UI_WorldBoss_Attack = 31
    }

    public enum eSUB_UI
    {
        UI_TopInfo = 0,
        UI_Ready = 1,
        UI_Ready_Pvp = 2,
        UI_Ready_Mouse = 3,
        UI_Ready_Arena = 4,
        UI_Ready_Cronous = 5,
        UI_Ready_Overlap = 6,
        UI_Ready_Guild_Battle_Stone = 7,
        UI_Ready_Guild_Battle_God = 8,
        UI_Ready_Deck_SettingPopup = 9,
        UI_Ready_WorldBoss = 10,
        UI_Shop_Honor = 11,
        UI_Bestgoods = 12,
        UI_Shop_Result = 13,
        UI_Shop_Popup_Item = 14,
        UI_Shop_Popup_Equip = 15,
        UI_Shop_Popup_Character = 16,
        UI_Shop_Guild_Battle = 17,
        UI_Limitedgoods = 18,
        UI_Limitedgoods_Equip_Popup = 19,
        UI_Limitedgoods_Relic_Popup = 20,
        UI_Limitedgoods_Levelup = 21,
        UI_Limitedgoods_Direction_Popup = 22,
        UI_Shop_Select_Character = 23,
        UI_Char_Info = 24,
        UI_Collection_Effect_Popup = 25,
        UI_Collection_Effect_Popup_Cha = 26,
        UI_Collection_Effect_State_Popup = 27,
        UI_Char_Levelup = 28,
        UI_Char_SettingPopup = 29,
        UI_Char_Grow = 30,
        UI_Char_Evolution = 31,
        UI_Char_Evolution_Complete = 32,
        UI_Char_Evolution_Finish = 33,
        UI_Char_Enchant = 34,
        UI_Char_Enchant_List_Char = 35,
        UI_Char_Enchant_Bundle = 36,
        UI_Char_Enchant_Bundle_List = 37,
        UI_Char_Awaken = 38,
        UI_Char_Awaken_Legend = 39,
        UI_Char_Awaken_Complete = 40,
        UI_Char_Awaken_Effect = 41,
        UI_Char_Awaken_Relic = 42,
        UI_Char_Awaken_Finish = 43,
        UI_Char_Awaken_Flora = 44,
        UI_Char_Awaken_Flora_Result = 45,
        UI_Char_Conversion_Popup = 46,
        UI_Char_Conversion_Bundle = 47,
        UI_Char_Conversion_Bundle_List = 48,
        UI_Char_Conversion_Result = 49,
        UI_Char_Trans = 50,
        UI_Char_Trans_Legend = 51,
        UI_Char_Trans_List = 52,
        UI_Char_Trans_Complete = 53,
        UI_Char_Trans_Finish = 54,
        UI_Char_Equip = 55,
        UI_Char_Skill = 56,
        UI_Char_Enchant_SkillLvUp = 57,
        UI_Char_Grow_Not = 58,
        UI_Char_Trans_Ultimate = 59,
        UI_Char_Skill_Chain_Complete = 60,
        UI_Char_Costume_List_Costume = 61,
        UI_Char_Equip_Popup_Equip_Uninstalled = 62,
        UI_Char_Equip_Popup_Equip_Installed = 63,
        UI_Char_Equip_Popup_Relic_Uninstalled = 64,
        UI_Char_Equip_Popup_Relic_Installed = 65,
        UI_Costume_Char_Popup_Select = 66,
        UI_Costume_Char_Popup_Use = 67,
        UI_Char_Equip_List_Relic = 68,
        UI_Char_Equip_List_Equip = 69,
        UI_Char_Equip_Enchant = 70,
        UI_Char_Equip_Awaken = 71,
        UI_Char_Equip_Awaken_Result = 72,
        UI_Char_Equip_Relic_Trans = 73,
        UI_Char_Equip_Relic_Trans_Result = 74,
        UI_Char_Equip_Popup_Equip_Sell = 75,
        UI_Char_Equip_Popup_Relic_Sell = 76,
        UI_Char_Equip_Popup_Equip_Sell_List = 77,
        UI_Char_SlotExpand = 78,
        UI_Refinery_Dismantle = 79,
        UI_Refinery_Relic = 80,
        UI_Refinery_Relic_Result = 81,
        UI_Refinery_Direction = 82,
        UI_Refinery_Direction_Result = 83,
        UI_Refinery_Material_Popup = 84,
        UI_Refinery_Equip = 85,
        UI_Refinery_Equip_Result = 86,
        UI_Block = 87,
        UI_Challenge_PopupList = 88,
        UI_Indicator = 89,
        UI_Result_Story = 90,
        UI_Result_Challenge = 91,
        UI_Result_Back = 92,
        UI_Result_Effect = 93,
        UI_Result_Fade = 94,
        UI_Result_PVP = 95,
        UI_Result_DefeatGuide = 96,
        UI_Result_Arena = 97,
        UI_Result_Cronous = 98,
        UI_Result_Rival = 99,
        UI_Result_Guild_Battle_Stone = 100,
        UI_Result_Guild_Battle_God = 101,
        UI_Result_WorldBoss = 102,
        UI_Result_Repeat_Option = 103,
        UI_Char_Equip_Popup_Equip_Auto_Sell = 104,
        UI_Popup_Reward_Guild_Battle_Finish = 105,
        UI_Popup_Reward_Guild_Battle_Season_End_New1 = 106,
        UI_Popup_Continue = 107,
        UI_Shop_EaseShop_Popup = 108,
        UI_Shop_Purchase_Popup = 109,
        UI_Shop_Popup_Type_Detail = 110,
        UI_Goal = 111,
        UI_Goal_Ready_Story = 112,
        UI_Goal_Ready_Rage = 113,
        UI_Goal_Ready_Dungeon = 114,
        UI_Goal_Ready_Pvp = 115,
        UI_Battle_Revival = 116,
        UI_Battle_EnemyInfo = 117,
        UI_Battle_PlayerInfo = 118,
        UI_Battle_SystemMenu = 119,
        UI_Battle_Pause = 120,
        UI_Battle_Pause_Arena = 121,
        UI_Battle_DamageGroup = 122,
        UI_Battle_SuddenDeath = 123,
        UI_Battle_NoMoreTurn = 124,
        UI_Battle_Debug_GraphicQuality = 125,
        UI_Battle_Goal = 126,
        UI_Battle_View = 127,
        UI_Battle_Boss_Direction_Skip = 128,
        UI_Battle_Rage = 129,
        UI_Battle_WaitingCoolSkillCancel = 130,
        UI_Battle_SpecialAttack = 131,
        UI_Battle_Boss_Appear = 132,
        UI_Battle_Boss_Appear_Big = 133,
        UI_Battle_Boss_Appear_Big_Phase = 134,
        UI_Battle_Boss_Appear_Guild = 135,
        UI_Battle_Boss_Appear_Guild_Phase = 136,
        UI_Battle_Target_Boss = 137,
        UI_Popup_Event_Char = 138,
        UI_Settings = 139,
        UI_Settings_Battle_Request = 140,
        UI_Settings_Alarm_Popup = 141,
        UI_Settings_Help = 142,
        UI_Settings_Help_Direction = 143,
        UI_Settings_Language_Popup = 144,
        UI_Settings_Reset_Popup = 145,
        UI_Settings_Server_Popup = 146,
        UI_Settings_Video_Play = 147,
        UI_Settings_Graphic_Option_Popup = 148,
        UI_Settings_Sound_Option_Popup = 149,
        UI_Settings_Japan_Moonstone = 150,
        UI_Guild_Battle_Ready = 151,
        UI_Guild_Battle_Popup_Add_Member = 152,
        UI_Guild_Battle_Popup_Member = 153,
        UI_Guild_Battle_Popup_Battle_Info = 154,
        UI_Guild_Battle_Background = 155,
        UI_Guild_Battle_Popup_GuildBattle_Info = 156,
        UI_Guild_Battle_Popup_Reward = 157,
        UI_Guild_Battle_Ready_Defence = 158,
        UI_Guild_Battle_Defense = 159,
        UI_Guild_Battle_Popup_GuildStone_Attack = 160,
        UI_Guild_Battle_Popup_GuildStone_Status = 161,
        UI_Guild_Battle_Popup_Stone_Attack_Info = 162,
        UI_Guild_Totem_Setting = 163,
        UI_Popup_Guild_Info_Tooltip = 164,
        UI_Guild_Battle_Popup_MVP = 165,
        UI_Video = 166,
        UI_Screen_Flash = 167,
        UI_Community = 168,
        UI_Community_Chat = 169,
        UI_Community_Info_Popup = 170,
        UI_Community_InvitePopup = 171,
        UI_Guild_Popup_Research = 172,
        UI_Guild_Emblem_Popup = 173,
        UI_Guild_Info_Popup = 174,
        UI_Guild_Master_Popup = 175,
        UI_Guild_Popup_Research_Terms = 176,
        UI_ChatBar = 177,
        UI_Loading = 178,
        UI_Loading_Server = 179,
        UI_Tutorial = 180,
        UI_Tutorial_Select_Character_Popup = 181,
        UI_Tutorial_BackBoard = 182,
        UI_InputId = 183,
        UI_InputNickName = 184,
        UI_Patch = 185,
        UI_Pvp_Defense = 186,
        UI_Pvp_Battle = 187,
        UI_Pvp_Battle_Info = 188,
        UI_Pvp_Rank = 189,
        UI_Pvp_Record = 190,
        UI_Pvp_Reward_Info = 191,
        UI_Pvp_Popup_Reward = 192,
        UI_Pvp_Rival = 193,
        UI_Pvp_Popup_NewSeason = 194,
        UI_Pvp_Popup_DailyVictoryReward = 195,
        UI_Pvp_Flow = 196,
        UI_Arena_Rank = 197,
        UI_Arena_Record = 198,
        UI_Arena_Popup_Reward = 199,
        UI_Arena_Flow = 200,
        UI_Arena_Synchronization = 201,
        UI_Arena_MovPopup = 202,
        UI_Arena_Block = 203,
        UI_Arena_Matching = 204,
        UI_Arena_Popup_Win_Reward = 205,
        UI_Cronous_RewardPopup = 206,
        UI_Cronous_TacticsInfoPopup = 207,
        UI_WorldMap_Element = 208,
        UI_MainQuest = 209,
        UI_Achievement = 210,
        UI_Story = 211,
        UI_QuestAchievement_Popup_Detail = 212,
        UI_QuestAchievement_Popup_Clear_Inform = 213,
        UI_Result_Stats = 214,
        UI_WorldBoss_RecordPopup = 215,
        UI_TrainingMission = 216,
        UI_Nexus_Setting = 217,
        UI_Mailbox = 218,
        UI_Mailbox_SettingPopup = 219,
        UI_Mailbox_Result_Popup = 220,
        UI_Summon_Event_Popup = 221,
        UI_Collection_Info_Popup = 222,
        UI_Collection_Forum_Popup = 223,
        UI_Collection_Story_Popup = 224,
        UI_Dungeon_Evolution = 225,
        UI_Dungeon_TacticsInfoPopup = 226,
        UI_Dungeon_Awaken_RewardPopup = 227,
        UI_Dungeon_Awaken_MaterialPopup = 228,
        UI_Dungeon_Equip_RewardPopup = 229,
        UI_Dungeon_Equip_MaterialPopup = 230,
        UI_Dungeon_Evolution_RewardPopup = 231,
        UI_Dungeon_Evolution_MaterialPopup = 232,
        UI_Dungeon_Week_RewardPopup = 233,
        UI_Lobby_Character = 234,
        UI_WorldMap_RewardPopup = 235,
        UI_WorldBoss_Attack_RewardPopup = 236,
        UI_Popup_Event = 237,
        UI_Popup_Event_Levelup = 238,
        UI_Popup_Event_Chapter = 239,
        UI_Popup_Event_Pvp = 240,
        UI_Popup_Event_S_Rank = 241,
        UI_Login_Reward_Popup = 242,
        UI_Login_Special_Popup = 243,
        UI_Popup_Guild_Reward = 244,
        UI_Summon_List = 245,
        UI_Summon_PointGuide = 246,
        UI_Summon_Select_Character = 247,
        UI_Summon_Select_CharacterDirection = 248,
        UI_Summon_Select_CharacterOk = 249,
        UI_Popup_Result_Repeat = 250,
        UI_Expedition_Result = 251,
        UI_Popup_Reward = 252,
        UI_Popup_Reward_Equip = 253,
        UI_Popup_Material_Tooltip = 254,
        UI_Popup_Resizing_Tooltip = 255,
        UI_Popup_PlayerInfo = 256,
        UI_Popup_EnemyInfo = 257,
        UI_Popup_PlayerInfo_Detail = 258,
        UI_Popup_Skill_Tooltip = 259,
        UI_Popup_Material_Tooltip_Location = 260,
        UI_Popup_Relic_Open = 261,
        UI_Popup_Equip = 262,
        UI_Popup_Relic = 263,
        UI_Popup_Buff_Tooltip = 264,
        UI_Popup_Equip_Result = 265,
        UI_Popup_Relic_Result = 266,
        UI_Popup_Update = 267,
        UI_Popup_Reward_Simple = 268,
        UI_Pvp_Popup_StreakResult = 269,
        UI_Refinery_Dismantle_Result = 270,
        UI_Goodwill_Battle_Request_Popup = 271,
        UI_Goodwill_Char_Equip = 272,
        UI_Goodwill_Char_Equip_Popup_Equip_Installed = 273,
        UI_Goodwill_Char_Equip_Popup_Relic_Installed = 274,
        UI_Goodwill_Char_Info = 275,
        UI_Costume_Char_Popup = 276,
        UI_Costume_Bg_Popup = 277,
        UI_TutorialBlock = 278,
        UI_Fade = 279,
        UI_Fade2 = 280,
        UI_User_Levelup = 281,
        UI_QA_Test = 282,
        UI_QA_Test_StatEditor = 283,
        UI_QA_Test_SpellEditor = 284,
        UI_QA_Test_SpellEditor_Popup = 285,
        UI_QA_Test_Replay_Send = 286,
        UI_Common_MaterialTooltip = 287,
        UI_Fading = 288,
        UI_Profiler = 289,
        UI_Profiler_Memory = 290,
        UI_Profiler_Fps = 291,
        UI_Profiler_Performance = 292,
        UI_FunctionControl = 293,
        UI_Settings_Account = 294,
        UI_Login_Account = 295,
        UI_Select_Provider = 296,
        UI_Popup_Toast = 297,
        UI_Start_Server_Popup = 298,
        UI_WorldBoss_RankPopup = 299,
        UI_WorldBoss_Attack_RankPopup = 300,
        UI_MessageBox_Mini = 301,
        UI_MessageBox = 302,
        UI_MessageBox_Move = 303,
        UI_MessageBox_HighDepth = 304,
        UI_MessageBox_Collection_Recommend = 305,
        UI_Popup_Exit = 306,
        UI_Combination_List2 = 307,
        UI_Ready_Deck_List = 308,
        UI_WorldBoss_TacticsInfoPopup = 309,
        UI_WorldBoss_RewardPopup = 310,
        UI_Popup_Reward_Worldboss_Season_End = 311,
        UI_Dimension_Shift_List = 312,
        UI_Expedition_Char = 313,
        UI_GMSNotice = 314,
        UI_InputPlayer = 315,
        UI_Webview = 316,
        UI_Popup_Luck = 317,
        UI_EventView = 318,
    }

    public GameDefine.DeviceScreenTableDataStr mDeviceScreenTableData
    {
        get => _NBOJKCIKEON_k__BackingField;
        set => _NBOJKCIKEON_k__BackingField = value;
    }

    public UICamera mUiCamera
    {
        get => _JPDDJGCDDDN_k__BackingField;
        set => _JPDDJGCDDDN_k__BackingField = value;
    }

    public UIRoot mUiRoot
    {
        get => _GNEOPJPALDA_k__BackingField;
    }

    public bool DontBack
    {
        get => _HICMGPIINFN_k__BackingField;
        set => _HICMGPIINFN_k__BackingField = value;
    }

    public Rect mViewportRect { get => _FPLGEHBKIHN_k__BackingField; }

    public UIManager.eMAIN_UI GetCurrentMainUiType()
    {
        eMAIN_UI IVar1;
        IVar1 = this.AMOOAOLDOJM.Peek();
        return IVar1;
    }

    public void BeginTutorial()
    {
        bool bVar1;
        bool uVar2;
        BaseSubUI plVar3;
        BaseMainUI pBVar3;
        KeyValuePair<eSUB_UI, BaseSubUI> auVar5;
        KeyValuePair<eSUB_UI, BaseSubUI> auStack_68;
        Dictionary<eSUB_UI, BaseSubUI>.Enumerator auStack_58;

        pBVar3 = this.AFHKBFHOKHK;
        bVar1 = pBVar3 != null;
        if (bVar1)
        {
            pBVar3 = this.AFHKBFHOKHK;
            pBVar3.BeginTutorial();
        }
        auStack_58 = this.DOHCFJEIABM.GetEnumerator();
        uVar2 = auStack_58.MoveNext();
        while (true)
        {
            if (!uVar2)
            {
                return;
            }
            auVar5 = auStack_58.Current;
            auStack_68 = auVar5;
            plVar3 = auStack_68.Value;
            if ((plVar3) == (null))
            {
                break;
            }
            plVar3.BeginTutorial();
            uVar2 = auStack_58.MoveNext();
        }
    }

    public void EndTutorial()
    {
        bool bVar1;
        bool uVar2;
        BaseSubUI plVar3;
        BaseMainUI pBVar3;
        KeyValuePair<eSUB_UI, BaseSubUI> auVar5;
        KeyValuePair<eSUB_UI, BaseSubUI> local_68;
        Dictionary<eSUB_UI, BaseSubUI>.Enumerator local_58;

        pBVar3 = this.AFHKBFHOKHK;
        bVar1 = pBVar3 != null;
        if (bVar1)
        {
            pBVar3 = this.AFHKBFHOKHK;
            pBVar3.EndTutorial();
        }
        local_58 = this.DOHCFJEIABM.GetEnumerator();
        uVar2 = local_58.MoveNext();
        while (true)
        {
            if (!uVar2)
            {
                return;
            }
            auVar5 = local_58.Current;
            local_68 = auVar5;
            plVar3 = local_68.Value;
            if ((plVar3) == (null))
            {
                break;
            }
            plVar3.EndTutorial();
            uVar2 = local_58.MoveNext();
        }
    }

    public void SetFovForMoreRatio(Camera ABNFLBGGMOM)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        float fVar4;
        bVar1 = ABNFLBGGMOM != null;
        if (bVar1)
        {
            iVar2 = Screen.height;
            iVar3 = Screen.width;
            if ((1.8) < ((iVar2) / (float) (iVar3)))
            {
                bVar1 = ABNFLBGGMOM.orthographic;
                iVar2 = Screen.height;
                iVar3 = Screen.width;
                if (!(bVar1))
                {
                    fVar4 = ABNFLBGGMOM.fieldOfView;
                    ABNFLBGGMOM.fieldOfView = ((((iVar2) / (float)(iVar3)) * (fVar4)) / (1.77f));
                    return;
                }
                fVar4 = ABNFLBGGMOM.orthographicSize;
                ABNFLBGGMOM.orthographicSize = ((((iVar2) / (float)(iVar3)) * (fVar4)) / (1.77f));
                return;
            }
        }
        return;
    }

    public void Init()
    {
        bool bVar1;
        Transform pTVar2;
        UnityEngine.Object target;
        UICamera pUVar3;
        CameraShake pCVar4;
        UISprite pUVar5;
        UIRoot pUVar6;
        Rect RVar7;

        pTVar2 = this.transform;
        this.LOOBBJGDEEF = pTVar2;
        target = this.gameObject;
        DontDestroyOnLoad(target);
        pTVar2 = this.LOOBBJGDEEF.Find("Camera");
        pUVar3 = pTVar2.GetComponent<UICamera>();
        this._JPDDJGCDDDN_k__BackingField = pUVar3;
        pCVar4 = this.LOOBBJGDEEF.GetComponentInChildren<CameraShake>();
        this.DCPOOPPJIAE = pCVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("sprFullScreen");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.LOOBBJGDEEF.Find("sprFullScreen");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            this.mSpFullScreen = pUVar5;
        }
        pTVar2 = this.LOOBBJGDEEF.Find("sprDeviceScreen");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.LOOBBJGDEEF.Find("sprDeviceScreen");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            this.mSpDeviceScreen = pUVar5;
        }
        RVar7 = this.GetViewportRect();
        this._FPLGEHBKIHN_k__BackingField.xMin = RVar7.xMin;
        this._FPLGEHBKIHN_k__BackingField.yMin = RVar7.yMin;
        this._FPLGEHBKIHN_k__BackingField.width = RVar7.width;
        this._FPLGEHBKIHN_k__BackingField.height = RVar7.height;
        this.SetUiRootHeight();
        pUVar6 = this.GetComponent<UIRoot>();
        this._GNEOPJPALDA_k__BackingField = pUVar6;
        return;
    }

    public void SetUiRootHeight()
    {
        int iVar1;
        int iVar2;
        UIRoot pUVar3;

        iVar1 = Screen.height;
        iVar2 = Screen.width;
        if ((1.8) < ((iVar1) / (iVar2)))
        {
            pUVar3 = this.GetComponent<UIRoot>();
            iVar1 = Screen.height;
            iVar2 = Screen.width;
            pUVar3.manualHeight = (iVar1) / (int)((iVar2) / (720.0f));
        }
        return;
    }

    public Rect GetViewportRect()
    {
        Vector2 a;
        int iVar1;
        int iVar2;
        float fVar3;
        float fVar4;
        Rect RVar5;
        Vector2 local_50;
        Vector2 local_48;

        local_50.x = 0.0f;
        local_50.y = 0.0f;
        local_48.x = 0.0f;
        local_48.y = 0.0f;
        iVar1 = Screen.height;
        iVar2 = Screen.width;
        if (((iVar1) / (iVar2)) <= (1.8))
        {
            fVar4 = 1.0f;
            fVar3 = 0.0f;
        }
        else
        {
            iVar1 = Screen.width;
            iVar2 = Screen.height;
            a = local_48;
            fVar4 = local_48.y;
            fVar3 = local_50.x;
            a *= fVar3;
            fVar3 = local_50.y;
            local_50 *= local_48.x;
            fVar4 = (1.0f) - (((fVar3) - (fVar4)) / (fVar3));
            fVar3 = ((1.0f) - (fVar4)) * (0.5f);
        }
        RVar5 = new(0, fVar3, 1.0f, fVar4);
        return RVar5;
    }

    public void Update()
    {
        bool bVar1;
        float fVar2;

        bVar1 = Input.GetKeyDown(KeyCode.Escape);
        fVar2 = Time.realtimeSinceStartup;
        if ((bVar1) && 0.33333 < fVar2 - ILEDLFCOLCF)
        {
            fVar2 = Time.realtimeSinceStartup;
            this.ILEDLFCOLCF = fVar2;
            this.Back();
            return;
        }
        return;
    }

    public void Back()
    {
        string KFMOFADCKDD;
        string LCNLOPPLHPI;
        eMAIN_UI IVar4;
        bool bVar2;
        int iVar3;
        UPSceneManager this_02;
        UPTutorialManager pUVar4;
        string pSVar5;
        CommonMessageBox pCVar6;
        BaseSubUI pOVar12;
        BaseSubUI this_01;
        System.Type pTVar7;
        Behaviour this_03;
        bool uVar10;
        UnityEngine.Object x;
        TableManager pTVar11;
        UIManager this_04;
        BaseMainUI pBVar13;
        eSUB_UI key;
        string pSVar15;
        int uVar16;
        BaseSubUI pBVar14;
        KeyValuePair<eSUB_UI, BaseSubUI> auVar19;
        KeyValuePair<eSUB_UI, BaseSubUI> KVar17;
        Dictionary<eSUB_UI, BaseSubUI>.Enumerator auStack_d0;
        KeyValuePair<eSUB_UI, BaseSubUI> auStack_a8;
        bool auStack_94;
        Dictionary<eSUB_UI, BaseSubUI>.Enumerator pDStack_90;

        key = (eSUB_UI) (-1);

        if ((this._HICMGPIINFN_k__BackingField) != (false))
        {
            return;
        }
        this_02 = UPSceneManager.Instance;
        bVar2 = this_02.CanBackFunction;
        if (!(bVar2))
        {
            return;
        }
        iVar3 = this.AMOOAOLDOJM.Count;
        if ((iVar3) == (0))
        {
            return;
        }
        pUVar4 = UPTutorialManager.Instance;
        auStack_94 = pUVar4.IsRunning;
        pSVar5 = auStack_94 ? "True" : "False";
        UtilityClass.DeviceTestLogger("UPTutorialManager IsRunning", pSVar5);
        pCVar6 = CommonMessageBox.Instance;
        auStack_94 = pCVar6.IsActivated;
        pSVar5 = auStack_94 ? "True" : "False";
        UtilityClass.DeviceTestLogger("CommonMessageBox MessageBox Enable", pSVar5);
        pUVar4 = UPTutorialManager.Instance;
        bVar2 = pUVar4.IsRunning;
        if ((bVar2) || Flag.IsOpenning)
        {
            pCVar6 = CommonMessageBox.Instance;
            bVar2 = pCVar6.IsActivated;
            if (!(bVar2))
            {
                pCVar6 = CommonMessageBox.Instance;
                pTVar11 = TableManager.Instance;
                pSVar5 = pTVar11.GetDescription("common_msg0029");
                pSVar15 = String.Empty;
                pCVar6 = pCVar6.ShowOk(pSVar5, pSVar15, pSVar15, null);
                if ((pCVar6) != (null))
                {
                    pCVar6.SetDepthOnce(CommonMessageBox.DepthDefine.Over_Tutorial);
                    return;
                }
            }
            pBVar13 = this.AFHKBFHOKHK as UI_Summon;
            bVar2 = pBVar13 != null;
            if (bVar2)
            {
                return;
            }
        }
        auStack_d0 = this.DOHCFJEIABM.GetEnumerator();
        pDStack_90 = auStack_d0;
        while (true)
        {
            uVar10 = pDStack_90.MoveNext();
            if ((!uVar10))
            {
                break;
            }
            auVar19 = pDStack_90.Current;
            auStack_a8 = auVar19;
            pOVar12 = auStack_a8.Value;
            bVar2 = pOVar12 != null;
            if (bVar2)
            {
                KVar17 = pDStack_90.Current;
                auStack_a8 = KVar17;
                this_01 = auStack_a8.Value;
                pTVar7 = this_01.GetType();
                CanBackAttribute attb = (CanBackAttribute) Attribute.GetCustomAttribute(pTVar7, typeof(CanBackAttribute));
                if (attb != null && key < auStack_a8.Key)
                {
                    KVar17 = pDStack_90.Current;
                    auStack_a8 = KVar17;
                    this_03 = auStack_a8.Value;
                    bVar2 = this_03.isActiveAndEnabled;
                    if (bVar2)
                    {
                        key = auStack_a8.Key;
                    }
                }
            }
        }
        this._HICMGPIINFN_k__BackingField = true;
        if ((key) < eSUB_UI.UI_Guild_Battle_Defense)
        {
            /*Decomp note: these checks are probably brutally incorrect, we'll want to review these later.*/
            if ((((int)(key) - 68) < 61) && (((ulong)((1L) << (int)(((int)(key) + (0xffffffbc)) & (0x3f))) & (0x103000efe8c0002fU)) != (0)))
            {
                x = this.DOHCFJEIABM[key];
                bVar2 = x != null;
                if (!(bVar2))
                {
                    this._HICMGPIINFN_k__BackingField = false;
                    return;
                }
                pBVar14 = this.DOHCFJEIABM[key];
                pBVar14.CustomBackFunction();
                this._HICMGPIINFN_k__BackingField = false;
                return;
            }
            uVar16 = (int)key + (1);
            if ((0x3f) < (uVar16))
            {
                this.DeleteSubUI(key);
                this._HICMGPIINFN_k__BackingField = false;
                return;
            }
            if (((ulong)((1L) << ((uVar16) & (0x3f))) & (0x802000300000374cU)) != (0))
            {
                x = this.DOHCFJEIABM[key];
                bVar2 = x != null;
                if (!(bVar2))
                {
                    this._HICMGPIINFN_k__BackingField = false;
                    return;
                }
                pBVar14 = this.DOHCFJEIABM[key];
                pBVar14.CustomBackFunction();
                this._HICMGPIINFN_k__BackingField = false;
                return;
            }
            if ((uVar16) != (0))
            {
                this.DeleteSubUI(key);
                this._HICMGPIINFN_k__BackingField = false;
                return;
            }
            IVar4 = this.AMOOAOLDOJM.Peek();
            if ((eMAIN_UI.UI_Expedition) < (IVar4))
            {
                this.GoPrevMainUI();
                this._HICMGPIINFN_k__BackingField = false;
                return;
            }
            uVar16 = (1) << ((int)(IVar4) & (0x1f));
            if (((uVar16) & (0x2b8055a4)) == (0))
            {
                if (((uVar16) & (0x42)) != (0))
                {
                    pCVar6 = CommonMessageBox.Instance;
                    pTVar11 = TableManager.Instance;
                    pSVar5 = pTVar11.GetDescription("common_msg0025");
                    pSVar15 = String.Empty;
                    LCNLOPPLHPI = "common0012";
                    KFMOFADCKDD = "common0011";
                    pCVar6.ShowYesNo_1(pSVar5, pSVar15, pSVar15, KFMOFADCKDD, LCNLOPPLHPI, (action) =>
                    {
                        if (action == UI_MessageBox.Action.Yes) 
                        {
                            if (!Application.isEditor) Application.Quit();
                        }
                    });
                    this._HICMGPIINFN_k__BackingField = false;
                    return;
                }
                if ((IVar4) == (eMAIN_UI.UI_Shop))
                {
                    this_04 = UIManager.Instance;
                    this_04.CreateMainUI(eMAIN_UI.UI_Lobby);
                    this._HICMGPIINFN_k__BackingField = false;
                    return;
                }
                this.GoPrevMainUI();
                this._HICMGPIINFN_k__BackingField = false;
                return;
            }
            pBVar13 = this.AFHKBFHOKHK;
            pBVar13.CustomBackFunction();
        }
        else
        {
            switch (key)
            {
                case eSUB_UI.UI_Arena_Popup_Win_Reward:
                case eSUB_UI.UI_Cronous_RewardPopup:
                case eSUB_UI.UI_Cronous_TacticsInfoPopup:
                case eSUB_UI.UI_MainQuest:
                case eSUB_UI.UI_Achievement:
                case eSUB_UI.UI_Story:
                case eSUB_UI.UI_QuestAchievement_Popup_Clear_Inform:
                case eSUB_UI.UI_Collection_Info_Popup:
                case eSUB_UI.UI_Collection_Forum_Popup:
                case eSUB_UI.UI_Collection_Story_Popup:
                case eSUB_UI.UI_Dungeon_TacticsInfoPopup:
                case eSUB_UI.UI_Dungeon_Awaken_RewardPopup:
                case eSUB_UI.UI_Dungeon_Awaken_MaterialPopup:
                case eSUB_UI.UI_Dungeon_Equip_RewardPopup:
                case eSUB_UI.UI_Dungeon_Equip_MaterialPopup:
                case eSUB_UI.UI_Dungeon_Evolution_RewardPopup:
                case eSUB_UI.UI_Dungeon_Evolution_MaterialPopup:
                case eSUB_UI.UI_Dungeon_Week_RewardPopup:
                case eSUB_UI.UI_WorldMap_RewardPopup:
                case eSUB_UI.UI_WorldBoss_Attack_RewardPopup:
                case eSUB_UI.UI_Popup_Guild_Reward:
                case eSUB_UI.UI_Summon_Select_CharacterDirection:
                case eSUB_UI.UI_Expedition_Result:
                case eSUB_UI.UI_Popup_Reward:
                case eSUB_UI.UI_Popup_Reward_Equip:
                case eSUB_UI.UI_Popup_PlayerInfo:
                case eSUB_UI.UI_Popup_EnemyInfo:
                case eSUB_UI.UI_Popup_PlayerInfo_Detail:
                case eSUB_UI.UI_Goodwill_Battle_Request_Popup:
                    x = this.DOHCFJEIABM[key];
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        this._HICMGPIINFN_k__BackingField = false;
                        return;
                    }
                    pBVar14 = this.DOHCFJEIABM[key];
                    pBVar14.CustomBackFunction();
                    this._HICMGPIINFN_k__BackingField = false;
                    return;
                case eSUB_UI.UI_WorldMap_Element:
                case eSUB_UI.UI_QuestAchievement_Popup_Detail:
                case eSUB_UI.UI_Result_Stats:
                case eSUB_UI.UI_WorldBoss_RecordPopup:
                case eSUB_UI.UI_TrainingMission:
                case eSUB_UI.UI_Nexus_Setting:
                case eSUB_UI.UI_Mailbox:
                case eSUB_UI.UI_Mailbox_SettingPopup:
                case eSUB_UI.UI_Mailbox_Result_Popup:
                case eSUB_UI.UI_Summon_Event_Popup:
                case eSUB_UI.UI_Dungeon_Evolution:
                case eSUB_UI.UI_Lobby_Character:
                case eSUB_UI.UI_Popup_Event:
                case eSUB_UI.UI_Popup_Event_Levelup:
                case eSUB_UI.UI_Popup_Event_Chapter:
                case eSUB_UI.UI_Popup_Event_Pvp:
                case eSUB_UI.UI_Popup_Event_S_Rank:
                case eSUB_UI.UI_Login_Reward_Popup:
                case eSUB_UI.UI_Login_Special_Popup:
                case eSUB_UI.UI_Summon_List:
                case eSUB_UI.UI_Summon_PointGuide:
                case eSUB_UI.UI_Summon_Select_Character:
                case eSUB_UI.UI_Summon_Select_CharacterOk:
                case eSUB_UI.UI_Popup_Result_Repeat:
                case eSUB_UI.UI_Popup_Material_Tooltip:
                case eSUB_UI.UI_Popup_Resizing_Tooltip:
                case eSUB_UI.UI_Popup_Skill_Tooltip:
                case eSUB_UI.UI_Popup_Material_Tooltip_Location:
                case eSUB_UI.UI_Popup_Relic_Open:
                case eSUB_UI.UI_Popup_Equip:
                case eSUB_UI.UI_Popup_Relic:
                case eSUB_UI.UI_Popup_Buff_Tooltip:
                case eSUB_UI.UI_Popup_Equip_Result:
                case eSUB_UI.UI_Popup_Relic_Result:
                case eSUB_UI.UI_Popup_Update:
                case eSUB_UI.UI_Popup_Reward_Simple:
                case eSUB_UI.UI_Pvp_Popup_StreakResult:
                case eSUB_UI.UI_Refinery_Dismantle_Result:
                    this.DeleteSubUI(key);
                    this._HICMGPIINFN_k__BackingField = false;
                    return;
            }
            if ((((0x19) < ((int)(key) + (0xffffff61))) || ((((1) << (int)(((int)(key) + (0xffffff61)) & (0x1f))) & (0x2000681U)) == (0))) && (((0xc) < ((int)(key) + (0xfffffed2))) || ((((1) << (int)(((int)(key) + (0xfffffed2)) & (0x1f))) & (0x1845U)) == (0))))
            {
                this.DeleteSubUI(key);
                this._HICMGPIINFN_k__BackingField = false;
                return;
            }
            x = this.DOHCFJEIABM[key];
            bVar2 = x != null;
            if (!(bVar2))
            {
                this._HICMGPIINFN_k__BackingField = false;
                return;
            }
            pBVar14 = this.DOHCFJEIABM[key];
            pBVar14.CustomBackFunction();
        }
        this._HICMGPIINFN_k__BackingField = false;
        return;
    }

    public void GoPrevMainUI()
    {
        bool bVar2;
        int iVar3;
        eMAIN_UI JJLNFJCBJMO;
        UPSceneManager this_01;
        BaseMainUI this_03;
        RealTimePvPManager this_04;
        PvPManager this_05;

        bVar2 = ToReverse.ReverseToBeginnig();
        if (!(bVar2))
        {
            iVar3 = this.AMOOAOLDOJM.Count;
            if ((iVar3) != (0))
            {
                this.AMOOAOLDOJM.Pop();
                JJLNFJCBJMO = this.AMOOAOLDOJM.Pop();
                switch (JJLNFJCBJMO)
                {
                    case eMAIN_UI.UI_Summon:
                    case eMAIN_UI.UI_Cronous:
                        this_01 = UPSceneManager.Instance;
                        this_01.BeginFade(() => CreateMainUI(JJLNFJCBJMO), 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                        return;
                    case eMAIN_UI.UI_Arena:
                        this_04 = RealTimePvPManager.Instance;
                        this_04.ShowRealTimePvpUI();
                        return;
                    case eMAIN_UI.UI_Pvp:
                        this_05 = PvPManager.Instance;
                        this_05.ShowPvpUI(false);
                        return;
                }
                this_03 = this.CreateMainUI(JJLNFJCBJMO);
                if ((JJLNFJCBJMO) == (eMAIN_UI.UI_Shop) && this_03 is UI_Shop shop)
                {
                    shop.Init(UI_Shop.TabType.ItemShop, false);
                    return;
                }
            }
        }
        return;
    }

    public BaseSubUI CreateSubUI(eSUB_UI GMMBKHGAHLI)
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string pSVar3;
        GameObject x;
        BaseSubUI value;
        eSUB_UI local_34;

        local_34 = GMMBKHGAHLI;
        if ((GMMBKHGAHLI) == (eSUB_UI.UI_Community_Chat))
        {
            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("lobby_Chat");
            if (bVar1)
            {
                this_00 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                if ((pTVar2) != (null))
                {
                    pSVar3 = pTVar2.GetDescription("common_msg0052");
                    if ((this_00) != (null))
                    {
                        this_00.ShowOk(pSVar3, "", "", null);
                        return null;
                    }
                }
            }
        }
        this.DeleteSubUI(GMMBKHGAHLI);
        pSVar3 = GMMBKHGAHLI.ToString();
        // wtf?
        x = this.CreateUI(pSVar3, 
            (GMMBKHGAHLI == eSUB_UI.UI_Start_Server_Popup) ||
            (GMMBKHGAHLI == eSUB_UI.UI_Fading) ||
            (GMMBKHGAHLI == eSUB_UI.UI_Profiler_Memory) ||
            (GMMBKHGAHLI == eSUB_UI.UI_Video) || 
            (GMMBKHGAHLI == eSUB_UI.UI_Patch) || 
            (GMMBKHGAHLI == eSUB_UI.UI_Indicator) ||
            (GMMBKHGAHLI == eSUB_UI.UI_MessageBox) ||
            (GMMBKHGAHLI == eSUB_UI.UI_MessageBox_Mini) ||
            (GMMBKHGAHLI == eSUB_UI.UI_MessageBox_HighDepth) ||
            (GMMBKHGAHLI == eSUB_UI.UI_MessageBox_Move));
        bVar1 = x == null;
        if (bVar1)
        {
            pSVar3 = GMMBKHGAHLI.ToString();
            UtilityClass.DeviceTestLogger("Failed CreateSubUI", pSVar3);
        }
        value = x.GetComponent<BaseSubUI>();
        if ((this.DOHCFJEIABM) != (null))
        {
            this.DOHCFJEIABM.Add(local_34, value);
            return value;
        }
        return null;
    }

    public BaseMainUI CreateMainUI(eMAIN_UI JJLNFJCBJMO)
    {
        bool bVar1;
        EDevicePerformanceType GVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string pSVar4;
        BaseMainUI pBVar5;
        GameObject pOVar6;
        BaseMainUI pUVar9;
        UPResourceManager this_01;
        eMAIN_UI local_34;

        local_34 = JJLNFJCBJMO;
        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("lobby_character");
        if ((bVar1) && ((JJLNFJCBJMO) == (eMAIN_UI.UI_Char)))
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common_msg0052");
            this_00.ShowOk(pSVar4, "", "", null);
            pBVar5 = null;
        }
        else
        {
            pBVar5 = this.AFHKBFHOKHK;
            bVar1 = pBVar5 != null;
            if (bVar1)
            {
                pOVar6 = this.AFHKBFHOKHK.gameObject;
                DestroyImmediate(pOVar6);
            }
            this.DeleteAllSubUI(false);
            if ((JJLNFJCBJMO) == (eMAIN_UI.UI_Lobby))
            {
                this.AMOOAOLDOJM.Clear();
            }
            this.AMOOAOLDOJM.Push(JJLNFJCBJMO);
            pSVar4 = JJLNFJCBJMO.ToString();
            pOVar6 = this.CreateUI(pSVar4, ((local_34) == (eMAIN_UI.UI_Title)) || ((local_34) == (eMAIN_UI.UI_Logo)));
            bVar1 = pOVar6 == null;
            if (bVar1)
            {
                pSVar4 = JJLNFJCBJMO.ToString();
                UtilityClass.DeviceTestLogger("Failed to create new main UI", pSVar4);
            }
            pUVar9 = pOVar6.GetComponent<BaseMainUI>();
            this.AFHKBFHOKHK = pUVar9;
            GVar2 = DeviceInfo.GetDeviceMemoryType();
            if ((GVar2) == (EDevicePerformanceType.Lowest))
            {
                this_01 = UPResourceManager.Instance;
                this_01.ClearMemoryAndResource();
            }
            pBVar5 = this.AFHKBFHOKHK;
        }
        return pBVar5;
    }

    public GameObject CreateUI(string NPFEHFHMOEK, bool HNEPKJFEDHF)
    {
        bool bVar1;
        string pSVar2;
        UPResourceManager this_00;
        GameObject x;
        Transform this_01;
        GameObject this_02;
        System.Type componentType;
        Transform value;

        pSVar2 = UtilityClass.StrFormat("UI/Prefab/{0}", NPFEHFHMOEK);
        if (HNEPKJFEDHF)
        {
            pSVar2 = UtilityClass.StrFormat("{0}/{1}", "Remain", pSVar2);
        }
        this_00 = UPResourceManager.Instance;
        x = this_00.LoadResource<GameObject>(pSVar2, null, -(1), null, UPSoundManager.Type.None);
        bVar1 = x == null;
        if (bVar1)
        {
            UtilityClass.DeviceTestLogger("UI failed to load, resource was null", pSVar2);
        }
        else
        {
            this_01 = x.transform;
            value = this.LOOBBJGDEEF;
            this_01.parent = value;
            this_01.localPosition = Vector3.zero;
            this_01.localScale = Vector3.one;
            this_02 = this_01.gameObject;
            componentType = System.Type.GetType($"{NPFEHFHMOEK}, Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null");
            if ((componentType) == (null))
            {
                componentType = System.Type.GetType(NPFEHFHMOEK);
            }
            this_02.AddComponent(componentType);
            this.SetOtherFont(this_01);
        }
        return x;
    }

    public void SetOtherFont(Transform KLNPGJJDIEB)
    {
        bool bVar1;
        UILabel[] pSVar2;
        Font pFVar4;
        string pSVar5;
        UILabel this_00;
        UIFont this_01;
        int uVar7;
        UILabel ppSVar8;
        Font pMVar6;

        if (this.BECNDJKBDEK == SystemLanguage.French || this.BECNDJKBDEK == SystemLanguage.Japanese || this.BECNDJKBDEK == SystemLanguage.Portuguese || this.BECNDJKBDEK == SystemLanguage.Spanish || this.BECNDJKBDEK == SystemLanguage.Thai)
        {
            pSVar2 = KLNPGJJDIEB.GetComponentsInChildren<UILabel>(true);
            uVar7 = 0;
            while (true)
            {
                if ((pSVar2.Length) <= (uVar7))
                {
                    break;
                }
                ppSVar8 = pSVar2[uVar7];
                pFVar4 = ppSVar8.trueTypeFont;
                bVar1 = pFVar4 != null;
                if (bVar1)
                {
                    pFVar4 = ppSVar8.trueTypeFont;
                    pSVar5 = pFVar4.name;
                    string pMVar7 = this.mFontName_default_medium;
                    bVar1 = pSVar5.Equals(pMVar7);
                    this_00 = ppSVar8;
                    if (bVar1)
                    {
                        this_01 = this.LLOKEKBDGBI;
                    }
                    else
                    {
                        pFVar4 = this_00.trueTypeFont;
                        pSVar5 = pFVar4.name;
                        pMVar7 = this.mFontName_default_bold;
                        bVar1 = pSVar5.Equals(pMVar7);
                        if (!(bVar1))
                        {
                            uVar7 = (uVar7) + (1);
                            continue;
                        }
                        this_01 = this.BAKCBOPJPHM;
                        this_00 = ppSVar8;
                    }
                    pMVar6 = this_01.dynamicFont;
                    this_00.trueTypeFont = pMVar6;
                }
                uVar7 = (uVar7) + (1);
            }
        }
        return;
    }

    public void DeleteAllSubUI(bool DFBBNBKAJEN)
    {
        eSUB_UI item;
        eSUB_UI IVar2;
        bool bVar1;
        int iVar2;
        List<eSUB_UI> this_00;
        bool uVar3;
        eSUB_UI this_01;
        int index;
        KeyValuePair<eSUB_UI, BaseSubUI> auVar5;
        KeyValuePair<eSUB_UI, BaseSubUI> local_88;
        Dictionary<eSUB_UI, BaseSubUI>.Enumerator local_78;

        this_00 = new();
        local_78 = this.DOHCFJEIABM.GetEnumerator();
        do
        {
            uVar3 = local_78.MoveNext();
            if (!uVar3)
            {
                local_78.Dispose();
                index = 0;
                while (true)
                {
                    iVar2 = this_00.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    IVar2 = this_00[index];
                    this.DeleteSubUI(IVar2);
                    index = (index) + (1);
                }
                return;
            }
            auVar5 = local_78.Current;
            if (!(DFBBNBKAJEN))
            {
                local_88 = auVar5;
                this_01 = local_88.Key;
                bVar1 = IsSingle(this_01);
                auVar5 = local_88;
                if (!(bVar1))
                {
                    local_88 = auVar5;
                    item = local_88.Key;
                    this_00.Add(item);
                }
            }
            else
            {
                local_88 = auVar5;
                item = local_88.Key;
                this_00.Add(item);
            }
        } while (true);
    }

    public void DeleteSubUI(eSUB_UI GMMBKHGAHLI)
    {
        bool bVar1;
        EDevicePerformanceType GVar2;
        BaseSubUI x;
        UnityEngine.Object obj;
        UPResourceManager this_00;
        Dictionary<eSUB_UI, BaseSubUI> pDVar3;

        x = this.GetSubUI(GMMBKHGAHLI);
        bVar1 = x != null;
        if (bVar1)
        {
            obj = x.gameObject;
            Destroy(obj);
            this.DOHCFJEIABM.Remove(GMMBKHGAHLI);
        }
        pDVar3 = this.DOHCFJEIABM;
        bVar1 = pDVar3.ContainsKey(GMMBKHGAHLI);
        if (bVar1)
        {
            pDVar3 = this.DOHCFJEIABM;
            pDVar3.Remove(GMMBKHGAHLI);
        }
        GVar2 = DeviceInfo.GetDeviceMemoryType();
        if ((GVar2) == (GameDefine.EDevicePerformanceType.Lowest))
        {
            this_00 = UPResourceManager.Instance;
            if ((this_00) != (null))
            {
                this_00.ClearMemoryAndResource();
                return;
            }
        }
        return;
    }

    public bool IsSingle(eSUB_UI KLLCEOGKDPF)
    {
        return System.Enum.IsDefined(typeof(eSINGLE_UI), KLLCEOGKDPF.ToString());
    }

    public BaseMainUI GetCurrentMainUI()
    {
        return this.AFHKBFHOKHK;
    }

    public void SetLanguage()
    {
        SystemLanguage SVar1;
        bool bVar2;
        GameInfo this_00;
        string pSVar3;
        object pOVar4;
        UIFont pUVar6;
        UIFont pUVar7;

        this_00 = GameInfo.Instance;
        pSVar3 = this_00.CurrentLanguage;
        bVar2 = string.IsNullOrEmpty(pSVar3);
        if (bVar2)
        {
            pSVar3 = UtilityClass.GetLanguageByDeviceLanguage();
        }
        pOVar4 = System.Enum.Parse(typeof(SystemLanguage), pSVar3);
        SVar1 = (SystemLanguage)pOVar4;
        this.BECNDJKBDEK = SVar1;
        switch (SVar1)
        {
            case SystemLanguage.French:
            case SystemLanguage.Portuguese:
            case SystemLanguage.Spanish:
                pUVar6 = GetFont(this.mFontName_french_medium);
                pSVar3 = this.mFontName_french_bold;
                break;
            default:
                pUVar7 = null;
                this.LLOKEKBDGBI = null;
                this.BAKCBOPJPHM = pUVar7;
                return;
            case SystemLanguage.Japanese:
                pUVar6 = GetFont(this.mFontName_japan_bold);
                pSVar3 = this.mFontName_japan_bold;
                break;
            case SystemLanguage.Thai:
                pUVar6 = GetFont(this.mFontName_thai_medium);
                pSVar3 = this.mFontName_thai_bold;
                break;
        }
        this.LLOKEKBDGBI = pUVar6;
        pUVar7 = GetFont(pSVar3);
        this.BAKCBOPJPHM = pUVar7;
        return;
    }

    public BaseSubUI GetSubUI(eSUB_UI GMMBKHGAHLI)
    {
        bool bVar1;
        BaseSubUI pBVar2;

        bVar1 = this.DOHCFJEIABM.ContainsKey(GMMBKHGAHLI);
        if (bVar1)
        {
            pBVar2 = this.DOHCFJEIABM[GMMBKHGAHLI];
        }
        else
        {
            pBVar2 = null;
        }
        return pBVar2;
    }

    public UIFont GetFont(string IBNNNEKJJJF)
    {
        UPResourceManager this_00;
        string HCHAAJELBLG;
        GameObject this_01;
        UIFont pUVar1;

        this_00 = UPResourceManager.Instance;
        HCHAAJELBLG = UtilityClass.StrFormat("Remain/UI/font/{0}", IBNNNEKJJJF);
        this_01 = this_00.LoadResource<GameObject>(HCHAAJELBLG, null, -(1), null, UPSoundManager.Type.None);
        pUVar1 = this_01.GetComponent<UIFont>();
        return pUVar1;
    }

    public UIManager()
    {
        Stack<eMAIN_UI> this_00;
        Dictionary<eSUB_UI, BaseSubUI> this_01;

        this_00 = new();
        this.AMOOAOLDOJM = this_00;
        this_01 = new();
        this.DOHCFJEIABM = this_01;
        this.BECNDJKBDEK = SystemLanguage.Korean;
        this.mFontName_japan_bold = "migmix-1p-bold_A";
        this.mFontName_french_medium = "NotoSansFrench-Medium";
        this.mFontName_french_bold = "NotoSansFrench-Bold";
        this.mFontName_default_medium = "NotoSansCJKkr-Medium";
        this.mFontName_default_bold = "NotoSansCJKkr-Bold";
        this.mFontName_thai_medium = "Garuda-Medium_A";
        this.mFontName_thai_bold = "Garuda-Bold_A";
        return;
    }

    public bool IsMoreThanDefaultRatio()
    {
        int iVar1;
        int iVar2;
        iVar1 = Screen.height;
        iVar2 = Screen.width;
        return (1.8) < ((iVar1) / (iVar2));
    }

    public void SettingDeviceScreen()
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        TableManager this_00;
        char[] separator;
        string[] pSVar5;
        IEnumerator routine;
        UISprite x;
        AnchorPoint pUVar6;
        GameDefine.DeviceScreenTableDataStr auStack_50;

        pSVar3 = SystemInfo.deviceModel;
        this_00 = TableManager.Instance;
        auStack_50 = this_00.GetDeviceScreenTableInfo(pSVar3);
        this._NBOJKCIKEON_k__BackingField = auStack_50;
        x = this.mSpDeviceScreen;
        bVar1 = x != null;
        if (bVar1)
        {
            pSVar3 = this._NBOJKCIKEON_k__BackingField.mControlString;
            separator = new char[1];
            separator[0] = '/';
            pSVar5 = pSVar3.Split(separator);
            pUVar6 = this.mSpDeviceScreen.leftAnchor;
            iVar2 = int.Parse(pSVar5[1]);
            pUVar6.Set(0.0f, iVar2);
            pUVar6 = this.mSpDeviceScreen.rightAnchor;
            iVar2 = int.Parse(pSVar5[2]);
            pUVar6.Set(1.0f, iVar2);
            pUVar6 = this.mSpDeviceScreen.bottomAnchor;
            iVar2 = int.Parse(pSVar5[3]);
            pUVar6.Set(0.0f, iVar2);
            pUVar6 = this.mSpDeviceScreen.topAnchor;
            iVar2 = int.Parse(pSVar5[4]);
            pUVar6.Set(1.0f, iVar2);
        }
        routine = this.CoroutineUpdateFullScreenSize();
        this.StartCoroutine(routine);
        return;
    }

    private IEnumerator CoroutineUpdateFullScreenSize()
    {
        bool bVar3;
        GameObject pGVar4;
        Transform pTVar5;
        Transform pTVar6;
        UISprite pUVar7;
        UIManager pUVar8;
        Vector3 VVar9;
        Vector3 VStack_40;
        Vector3 value;
        object HNDLHAEMIJF = null;
        int DKPPOLODFOJ = 0;

        pUVar8 = this;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar7 = pUVar8.mSpFullScreen;
                bVar3 = pUVar7 != null;
                if (bVar3)
                {
                    pGVar4 = pUVar8.mSpFullScreen.gameObject;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    if ((pUVar8._NBOJKCIKEON_k__BackingField.mNotch) != (false))
                    {
                        pTVar5 = pUVar8.mSpFullScreen.transform;
                        pTVar6 = pUVar8.mSpFullScreen.transform;
                        VVar9 = pTVar6.localPosition;
                        VStack_40 = new(0, VVar9.y, 0);
                        value = VStack_40;
                        pTVar5.localPosition = VVar9;
                    }
                }
                pUVar7 = pUVar8.mSpDeviceScreen;
                bVar3 = pUVar7 != null;
                if (bVar3)
                {
                    pGVar4 = pUVar8.mSpDeviceScreen.gameObject;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    if ((pUVar8._NBOJKCIKEON_k__BackingField.mNotch) != (false))
                    {
                        pTVar5 = pUVar8.mSpDeviceScreen.transform;
                        pTVar6 = pUVar8.mSpDeviceScreen.transform;
                        VVar9 = pTVar6.localPosition;
                        VStack_40 = new(0, VVar9.y, 0);
                        value = VStack_40;
                        pTVar5.localPosition = value;
                    }
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar7 = pUVar8.mSpFullScreen;
                bVar3 = pUVar7 != null;
                if (bVar3)
                {
                    pGVar4 = pUVar8.mSpFullScreen.gameObject;
                    UtilityClass.SetActiveSafe(pGVar4, true);
                }
                pUVar7 = pUVar8.mSpDeviceScreen;
                bVar3 = pUVar7 != null;
                if (bVar3)
                {
                    pGVar4 = pUVar8.mSpDeviceScreen.gameObject;
                    UtilityClass.SetActiveSafe(pGVar4, true);
                }
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF;
                continue;
            }
            yield break;
        }
    }

    public bool IsExistSubUI(eSUB_UI GMMBKHGAHLI)
    {
        bool bVar1;
        bVar1 = this.DOHCFJEIABM.ContainsKey(GMMBKHGAHLI);
        return bVar1;
    }

    public void SubscribeWhisperBadgeInMainUI()
    {
        IWhisperBadge pIVar6;

        if ((this.AFHKBFHOKHK.mIWhisper) == (null))
        {
            return;
        }
        pIVar6 = this.AFHKBFHOKHK.mIWhisper;
        pIVar6.Subscribe();
        return;
    }

    public void UpdateContents()
    {
        bool bVar1;
        bool uVar2;
        UnityEngine.Object x;
        BaseSubUI plVar3;
        BaseMainUI pBVar4;
        KeyValuePair<eSUB_UI, BaseSubUI> auVar5;
        KeyValuePair<eSUB_UI, BaseSubUI> KVar5;
        KeyValuePair<eSUB_UI, BaseSubUI> auStack_78;
        Dictionary<eSUB_UI, BaseSubUI>.Enumerator auStack_68;

        pBVar4 = this.AFHKBFHOKHK;
        pBVar4.UpdateTarget();
        auStack_68 = this.DOHCFJEIABM.GetEnumerator();
        uVar2 = auStack_68.MoveNext();
        do
        {
            if (!uVar2)
            {
                return;
            }
            auVar5 = auStack_68.Current;
            auStack_78 = auVar5;
            x = auStack_78.Value;
            bVar1 = x != null;
            if (bVar1)
            {
                KVar5 = auStack_68.Current;
                auStack_78 = KVar5;
                plVar3 = auStack_78.Value;
                plVar3.UpdateTarget();
            }
            uVar2 = auStack_68.MoveNext();
        } while (true);
    }

    public Dictionary<eSUB_UI, BaseSubUI> GetSubUIDictionary()
    {
        return DOHCFJEIABM;
    }

    public bool IsExistMainUI(eMAIN_UI JJLNFJCBJMO)
    {
        bool bVar1;
        bVar1 = this.AMOOAOLDOJM.Contains(JJLNFJCBJMO);
        return bVar1;
    }

    public Vector2 GetFullScreenSize()
    {
        Transform this_00;
        Transform this_01;
        Vector2 VVar2;
        UISprite pUVar3;
        Vector3 VVar4;
        Vector3 local_40;

        this.mSpFullScreen.ResetAndUpdateAnchors();
        if ((this._NBOJKCIKEON_k__BackingField.mNotch) != (false))
        {
            this_00 = this.mSpFullScreen.transform;
            this_01 = this.mSpFullScreen.transform;
            VVar4 = this_01.localPosition;
            local_40 = new(0, VVar4.y, 0);
            VVar4 = local_40;
            this_00.localPosition = VVar4;
        }
        pUVar3 = this.mSpFullScreen;
        VVar2 = pUVar3.localSize;
        return VVar2;
    }

    public void Shake()
    {
        CameraShake.ShakeType shakeType;
        int numberOfShakes;
        bool cVar1;
        Vector3 rotationAmount;
        Vector3 shakeAmount;
        bool bVar2;
        UPResourceManager this_00;
        CameraShakeAssetSettingData x;
        Action this_01;
        CameraShake this_02;
        float decay;
        float uiShakeModifier;
        float distance;
        float speed;
        CameraShakeAssetData pOVar3;

        this_00 = UPResourceManager.Instance;
        x = this_00.LoadResource<CameraShakeAssetSettingData>("Camera/Shake/camerashake_UI", null, -(1), null, UPSoundManager.Type.None);
        bVar2 = x != null;
        if (bVar2)
        {
            pOVar3 = x.mCameraShakeAssetData;
            this_02 = this.DCPOOPPJIAE;
            shakeType = pOVar3.shakeType;
            numberOfShakes = pOVar3.numberOfShakes;
            shakeAmount = pOVar3.shakeAmount;
            rotationAmount = pOVar3.rotationAmount;
            distance = pOVar3.distance;
            speed = pOVar3.speed;
            decay = pOVar3.decay;
            uiShakeModifier = pOVar3.uiShakeModifier;
            cVar1 = pOVar3.multiplyByTimeScale;
            this_02.Shake_3(shakeType, numberOfShakes, shakeAmount, rotationAmount, distance, speed, decay, uiShakeModifier, cVar1, () =>
            {
                bool bVar1;
                Transform this_00;
                UICamera x;
                Vector3 value;

                x = this._JPDDJGCDDDN_k__BackingField;
                bVar1 = x != null;
                if (!(bVar1))
                {
                    return;
                }
                this_00 = this._JPDDJGCDDDN_k__BackingField.transform;
                value = Vector3.zero;
                this_00.localPosition = value;
                return;
            });
        }
        return;
    }

    public void PushMainUIStack(eMAIN_UI JJLNFJCBJMO)
    {
        this.AMOOAOLDOJM.Push(JJLNFJCBJMO);
        return;
    }

    public void SetDimensionFovForMoreRatio(Camera ABNFLBGGMOM)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        float fVar4;

        bVar1 = ABNFLBGGMOM != null;
        if (bVar1)
        {
            iVar2 = Screen.height;
            iVar3 = Screen.width;
            if ((1.8) < ((iVar2) / ((float)iVar3)))
            {
                iVar2 = Screen.height;
                iVar3 = Screen.width;
                if ((ABNFLBGGMOM) != (null))
                {
                    fVar4 = ABNFLBGGMOM.fieldOfView;
                    ABNFLBGGMOM.fieldOfView = (((iVar2) / ((float)iVar3)) * (fVar4)) / (1.856f);
                    return;
                }
            }
        }
        return;
    }

    private const float TARGET_ASPECT = 720f / 1280f;

    private int lastWidth = 720;
    private int lastHeight = 1280;

    void LateUpdate()
    {
#if !UNITY_EDITOR && UNITY_STANDALONE
        // Check if the user has resized the window this frame
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            int newWidth = Screen.width;
            int newHeight = Screen.height;

            if (newWidth != lastWidth)
            {
                newHeight = Mathf.RoundToInt(newWidth / TARGET_ASPECT);
            }
            else
            {
                newWidth = Mathf.RoundToInt(newHeight * TARGET_ASPECT);
            }
            lastWidth = newWidth;
            lastHeight = newHeight;

            Screen.SetResolution(newWidth, newHeight, FullScreenMode.Windowed);

            var RVar7 = this.GetViewportRect();
            this._FPLGEHBKIHN_k__BackingField.xMin = RVar7.xMin;
            this._FPLGEHBKIHN_k__BackingField.yMin = RVar7.yMin;
            this._FPLGEHBKIHN_k__BackingField.width = RVar7.width;
            this._FPLGEHBKIHN_k__BackingField.height = RVar7.height;
            this.SetUiRootHeight();
        }
#endif
    }
}
