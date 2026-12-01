using Quest.Enum;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;
using static GameDefine.EquipmentCostumeSkillRscTableStr;
using static GameDefine.LobbyIconOrder;
using static GameDefine.StoryTableStr;
using static NetworkManager;

public class TableManager : MonoSingletonT<TableManager>
{
    private Dictionary<int, GameDefine.AITableStr> FEHOAPHPJJO;
    private Dictionary<int, Dictionary<GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE, GameDefine.AICustomizeTableStr>> AJDGJINIEJE;
    private Dictionary<int, GameDefine.AI_MoveTableStr> GECDKCFEMDD;
    private Dictionary<int, GameDefine.AI_SkillTableStr> GPLNDGOJBJJ;
    private Dictionary<int, GameDefine.CharacterAttackRangeTableStr> DAOJHFIBOJE;
    private Dictionary<int, GameDefine.BG_SkinStr> AMKBEPDCFCF;
    private Dictionary<int, string> EBBPNEMOCGM;
    private Dictionary<string, List<GameDefine.Caption>> BKHBHHECJMB;
    public Dictionary<int, GameDefine.CharacterTableStr> mCharacterTableDictionary;
    private List<GameDefine.Char_Chainskill> LPOLCJKHLBD;
    private Dictionary<int, GameDefine.CharacterExpTableStr> BJIJLIBGIFC;
    private Dictionary<int, GameDefine.CharGradeTable> IANNPJPEEIJ;
    public Dictionary<int, GameDefine.CharRscTableStr> mCharacterResourceTableDictionary;
    private int JHDDJKKHLIC;
    public Dictionary<int, GameDefine.SkillTableStr> mSkillTableDictionary;
    public Dictionary<int, GameDefine.SkillResourceTableStr> mSkillResourceTableDictionary;
    private int ALJBDIOAOCH;
    public Dictionary<int, GameDefine.SpellTableStr> mSpellTableDictionary;
    public Dictionary<int, GameDefine.SpellEvolutionTableStr> mSpellEvolutionTableDictionary;
    public Dictionary<int, GameDefine.SpellResourceTableStr> mSpellResourceTableDictionary;
    private Dictionary<int, GameDefine.CharacterStatTableStr> HMBFGEPHNBN;
    private Dictionary<GameDefine.COMMON_CHAT_REQ_PACKET, string> GIIJJNLAJNK;
    private Dictionary<int, GameDefine.CheatInfoStr> LEHMBMJBAKJ;
    private List<GameDefine.CollectionStoryStr> CNPMFPOFOOB;
    private Dictionary<GameDefine.ECHARACTER_STAT_TYPE, Dictionary<GameDefine.ECHARACTER_STAT_TYPE, GameDefine.CollectionEffectTableDataStr>> GHBOCJDALDD;
    private Dictionary<int, GameDefine.CombatPowerTable> POLIBIOBAMG;
    private Dictionary<int, List<GameDefine.CombinationTableDataStr>> DDDFONBGBMD;
    private Dictionary<int, List<GameDefine.CombinationCharListTableDataStr>> GNGANGNKLDP;
    private Dictionary<int, List<GameDefine.CombinationGradeTableDataStr>> CNMNDABIOJK;
    private Dictionary<int, List<GameDefine.CombinationGradeTableDataStr>> LFHFMPINGMD;
    private Dictionary<string, GameDefine.CommonRscStr> IKKNPILJACB;
    private Dictionary<int, GameDefine.CommonRscStr> KNEBPFLHHMC;
    private Dictionary<string, int> DKKAOCDEGFJ;
    private int CFEENANLAJO;
    private List<GameDefine.ContentsDownloadRsc> HEAMFBJCGOE;
    private List<GameDefine.CronustowerStr> KGBJKFBFDKJ;
    private Dictionary<int, GameDefine.DefaultLegendaryListStr> KKKJNGPCBGI;
    private List<GameDefine.DefaultLegendaryListStr> OGBIANOPNHJ;
    private List<GameDefine.DefeatedGuide> PMOJELIJNPO;
    private static readonly string BCGCBLCNMHH = "L_";
    public Dictionary<string, GameDefine.DescriptionTableStr> OPGEHBMFCID;
    private string AHENHAPBAPI;
    private StringBuilder CJJBMMIHAFD;
    private Dictionary<string, GameDefine.DescriptionImageTableStr> BBBHOIMIKIO;
    private Dictionary<int, GameDefine.DeviceScreenTableDataStr> GMPICJDJAIG;
    private Dictionary<string, GameDefine.DeviceScreenTableDataStr> CIIHELJHFFA;
    private Dictionary<string, bool> GGEBEFCNENB;
    private Dictionary<int, List<GameDefine.DimensionShiftTableDataStr>> EKCAGOHJHBP;
    private Dictionary<int, GameDefine.DisplayProductStr> HMELGDPMFPG;
    private Dictionary<int, GameDefine.ChapterStr> EEIMKBHNDOD;
    private Dictionary<GameDefine.ChapterGroup, GameDefine.ChapterIndex> FNNGOBCHMHC;
    private Dictionary<GameDefine.ChapterGroup, int> BHDNNPJONON;
    private Dictionary<GameDefine.ChapterGroup, GameDefine.ChapterIndex> KHDAJIKLJGB;
    private Dictionary<int, GameDefine.DungeonClearMissionTableStr> GJMDKNLPMBD;
    private Dictionary<int, GameDefine.DungeonLimitTalbeStr> MMCLCMOOMMC;
    private Dictionary<int, GameDefine.MapTableStr> LDCOGEFIAMP;
    private Dictionary<int, GameDefine.PlacementTableStr> MMJLINNLMFC;
    private Dictionary<int, GameDefine.DungeonRankMissionTableStr> COPPFKAIABA;
    private Dictionary<int, GameDefine.RoundTableStr> COIPCJNHPKE;
    private Dictionary<int, GameDefine.StageStr> CBMFHOBBPGI;
    private Dictionary<int, List<GameDefine.StageStr>> JBDIBIBPAAF;
    private Dictionary<int, GameDefine.StageUserPlacementTableStr> BFMBPMNEKGL;
    private Dictionary<int, List<GameDefine.WaveTableStr>> BNEDMFDMGGB;
    public Dictionary<int, GameDefine.EquipmentCostumeTableStr> mEquipmentCostumeDictionary;
    private Dictionary<int, GameDefine.EquipmentCostumeSkillRscTableStr> EEKFADCGCBI;
    private Dictionary<int, Dictionary<int, GameDefine.EquipmentGradeTable>> OLPEENHGFBN;
    private Dictionary<int, GameDefine.EquipmentMainStr> EGNLNNPMLDC;
    private Dictionary<int, Dictionary<GameDefine.EEQUIPMENT_STAT_TYPE, GameDefine.EquipmentOptionStr>> NMNOLKNOFBF;
    private Dictionary<int, Dictionary<int, GameDefine.EquipmentOptionCountStr>> NOMNDMGMFNF;
    private Dictionary<int, Dictionary<int, GameDefine.EquipmentRelicTable>> IHNJDKJNOCG;
    private Dictionary<GameDefine.EEQUIPMENT_SET_TYPE, List<GameDefine.EquipmentSet>> OLNONPEIJPM;
    private List<GameDefine.FriendshipStr> FKODEKGDLCI;
    private Dictionary<string, GameDefine.FunctionControlStr> CBODMJPCIHG;
    private List<int> JMHODOPLLGN;
    private List<int> ELCEFCODIOJ;
    private List<int> FENCGHJBPKG;
    private string OLEMNFFNGHE;
    private Dictionary<int, GameDefine.GameTableStr> HJLJJLKDBJJ;
    private Dictionary<int, GameDefine.GoodsStr> PKIKOOCDKFP;
    private List<GameDefine.GuardianMissionStr> CLLPIFMECPA;
    private List<GameDefine.GuardianMissionRewardStr> JGIJNPHKJIO;
    private List<GameDefine.GuildAttendanceStr> CCMBIGLDABF;
    private Dictionary<int, GameDefine.GuildBattleTableDataStr> MMMJFGKFPPI;
    private Dictionary<int, GameDefine.GuildBattlePvp> FNPFHEPHCPD;
    private Dictionary<int, GameDefine.GuildBattleSlot> PDNEIMGGDMA;
    private Dictionary<int, GameDefine.GuildScoreBonus> DAKFFLCFKBK;
    private Dictionary<int, List<GameDefine.GuildBattleReward>> MALLCLJOCOJ;
    private Dictionary<int, GameDefine.HelpStr> GJMFBGLICOL;
    private Dictionary<int, GameDefine.ItemTableStr> FBMBIEOKOKO;
    private Dictionary<int, GameDefine.ItemLvUpMaterialTable> GEFMBGFIFIN;
    private Dictionary<int, GameDefine.itemBoostInfo> JKCJABBBNIF;
    private Dictionary<GameDefine.LetterCollectAllStr, bool> OGFCGMPAPEJ;
    private List<GameDefine.LevelupPackageStr> ICAGIOFFKCC;
    private List<GameDefine.LoadingTable> BCAJNCLNHKO;
    private List<GameDefine.Loading_rscTable> CIJHLNAJAIB;
    private Dictionary<GameDefine.LobbyIconOrder.eLobbyIconOrder, GameDefine.LobbyIconOrder> MDGBAMHGHIL;
    private List<GameDefine.LoginRewardStr> FNKGMMBIGPA;
    private List<GameDefine.MagicShopUnlockPriceStr> OKPNOCHPELI;
    private Dictionary<int, GameDefine.ManufacturingTable> AEHDOCPLKEJ;
    private Dictionary<int, List<GameDefine.NexusLevelTable>> HHFJOCMJEJB;
    private List<GameDefine.NexusStatTableStr> KIGEACBMLHO;
    private Dictionary<int, GameDefine.NexusUpgradeTableStr> JLLKOHFLHIG;
    private Dictionary<int, List<GameDefine.NoticeReward>> IPMACLJNBNB;
    private Dictionary<int, List<GameDefine.ObjectBuffTable>> DMOMBCAOLGL;
    private Dictionary<int, GameDefine.PackageStr> PGFIPGFNBEE;
    private Dictionary<int, GameDefine.PackageRscStr> DODNAAFEBJL;
    private List<GameDefine.ProhibitWordStr> KGLBJBHMIOM;
    private List<GameDefine.ProhibitWordStr> PHJPKLKDENG;
    private List<GameDefine.ProhibitWordStr> IMIPCCINAJB;
    private Dictionary<int, Dictionary<int, GameDefine.Pvp_Daily_Reward>> PCODEKCCBEB;
    private Dictionary<int, List<GameDefine.PvpGrade>> GKPFLDDMJJF;
    private Dictionary<int, List<GameDefine.PvpReward>> DBOJPIDIMNA;
    private Dictionary<GameDefine.PVP_GRADE_TYPE, Dictionary<int, GameDefine.PvpWinningStreak>> AAIADKDJOOA;
    private List<GameDefine.QuestArchievementStr> AANJGHPPAAL;
    private List<GameDefine.QuestAchievementSubjectStr> EAFGMIFIJJP;
    private List<GameDefine.QuestLimitedStr> DHEGLHPLGOB;
    private List<GameDefine.QuestMainStr> EGPEJLJDLCI;
    public Dictionary<int, List<GameDefine.RandomBoxItemInfo>> mBoxInfoDic;
    private Dictionary<int, List<GameDefine.RegularScheduleTable>> AHENGMNBLIG;
    private Dictionary<int, List<GameDefine.RewardTableStr>> KHIAINPBEEP;
    private List<GameDefine.StoryTableStr> DDNPKOLJKFD;
    private List<GameDefine.StoryRscTableStr> HACDJCIBMGB;
    private List<GameDefine.Scenario_SClass_Reward> JPHGGCOPMFN;
    private Dictionary<int, Dictionary<int, GameDefine.SeasonalScheduleTable>> CFCCDMKONPB;
    public Dictionary<string, GameDefine.EGAME_SERVER> mCountryServerDictionary;
    private List<GameDefine.ShopStr> BNOHKHBEBEI;
    private Dictionary<string, GameDefine.SoundStr> JOCPLLLPCBI;
    private string IAOCLHJMCCH;
    private List<GameDefine.SpecialMissionStr> CGAODGNIEKF;
    private List<GameDefine.StatFormual> IOKCBJAJFHE;
    private Dictionary<int, GameDefine.SubTitle> DBHGOGKNFKI;
    private Dictionary<int, GameDefine.SuddenDeathStr> KKBKBGFEMOL;
    private Dictionary<int, GameDefine.SummonInfoStr> DFGAGHCLFJP;
    public List<GameDefine.TrainingMissionStr> PODCKFOCBDD;
    private List<GameDefine.TutorialTableStr> BLDLCGGNDIO;
    private List<GameDefine.Ultimate_Transcendence> AJMNGHANAEC;
    private List<GameDefine.UpdateNoticeObj> MMEONMLHGCG;
    private Dictionary<int, GameDefine.UserExpStr> LMCOJOGDICK;
    private Dictionary<SystemLanguage, GameDefine.VoiceControl> POACPKFHKEI;
    private List<GameDefine.WaveRewardStr> NIIDIDPPHGP;
    private Dictionary<int, List<GameDefine.WorldBoss>> MCOKIKMBDEA;
    private Dictionary<int, GameDefine.WorldBossAttack> HCPPFOKCELC;
    private Dictionary<int, GameDefine.WorldBoss_Grade> AIIJKALEINJ;
    private Dictionary<int, GameDefine.WorldBoss_Rank> AKHDGCCEAHF;
    private static bool _KMMPCPIKHCJ_k__BackingField;

    private Dictionary<int, GameDefineExtend.EventBannerObj> eventBannerList;
    private Dictionary<int, List<GameDefineExtend.EventSectionObj>> eventSectionList;
    private Dictionary<int, List<GameDefineExtend.EventQuestObj>> eventQuestList;
    private Dictionary<int, List<GameDefineExtend.EventRewardObj>> eventRewardList;

    private enum EConnectDataTableFileName // TypeDefIndex: 6193
    {
        CHAR = 0,
        CHAR_SKILL = 1,
        CHEAT = 2,
        CHAR_SPELL = 3,
        DUNGEON_CLEAR_MISSION = 4,
        DUNGEON_RANK_MISSION = 5,
        ITEM = 6,
        EQUIPMENT_MAIN = 7,
        SUMMON = 8,
        SCENARIO = 9,
        SCENARIO_RSC = 10,
        DUNGEON_CHAPTER = 11,
        DUNGEON_PLACEMENT = 12,
        DUNGEON_STAGE = 13,
        GOODS = 14,
        QUEST_MAIN = 15,
        QUEST_LIMITED = 16,
        QUEST_ACHIEVEMENT = 17,
        PACKAGE_RSC = 18,
        SHOP = 19,
        HELP = 20,
        MANUFACTURING = 21,
        TRAINING_MISSION = 22,
        SPECIAL_MISSION = 23,
        TUTORIAL = 24,
        GUILD_ATTENDANCE = 25,
        BG_SKIN = 26,
        EQUIPMENT_COSTUME = 27,
        EQUIPMENT_COSTUME_SKILL_RSC = 28,
        MAC_COUNT = 29
    }

    public enum ETableFileName // TypeDefIndex: 6194
    {
        DESCRIPTION = 0,
        DESCRIPTION_1 = 1,
        DESCRIPTION_IMAGE = 2,
        AI = 3,
        AI_MOVE = 4,
        AI_SKILL = 5,
        AI_CUSTOMIZE = 6,
        CAMERA = 7,
        ATTACK_RANGE = 8,
        NEXUS_LEVEL = 9,
        OBJECT_BUFF = 10,
        NEXUS_STAT = 11,
        GAME = 12,
        ITEM = 13,
        SHOP = 14,
        GOODS = 15,
        TUTORIAL = 16,
        REWARD = 17,
        SCENARIO_RSC = 18,
        DUNGEON_CLEAR_MISSION = 19,
        DUNGEON_RANK_MISSION = 20,
        DUNGEON_MAP = 21,
        DUNGEON_PLACEMENT = 22,
        DUNGEON_ROUND = 23,
        DUNGEON_WAVE = 24,
        DUNGEON_CHAPTER = 25,
        DUNGEON_STAGE = 26,
        DUNGEON_USER_PLACEMENT = 27,
        DUNGEON_LIMIT = 28,
        EQUIPMENT_MAIN = 29,
        EQUIPMENT_OPTION = 30,
        EQUIPMENT_OPTION_COUNT = 31,
        EQUIPMENT_SET = 32,
        EQUIPMENT_GRADE = 33,
        EQUIPMENT_RELIC = 34,
        MANUFACTURING = 35,
        USER_LEVEL = 36,
        DEFEATED_GUIDE = 37,
        CHAR_GRADE = 38,
        SUDDEN_DEATH = 39,
        PVP_GRADE = 40,
        PVP_REWARD = 41,
        PVP_WINNING_STREAK = 42,
        REGULAR_SCHEDULE = 43,
        ITEM_LVUP_MATERIAL = 44,
        QUEST_MAIN = 45,
        QUEST_ACHIEVEMENT = 46,
        QUEST_ACHIEVEMENT_SUBJECT = 47,
        QUEST_LIMITED = 48,
        CRONUSTOWER = 49,
        WAVE_REWARD = 50,
        COMBAT_POWER = 51,
        CHEAT = 52,
        SOUND = 53,
        COLLECTION = 54,
        SUMMON = 55,
        SCENARIO = 56,
        COMMON_RSC = 57,
        CHAR_RSC = 58,
        CHAR_SKILL_RSC = 59,
        CHAR_SPELL_RSC = 60,
        CHAR_SPELL_EVOLUTION = 61,
        CHAR_SKILL = 62,
        CHAR = 63,
        CHAR_SPELL = 64,
        CHAR_EXP = 65,
        CHAR_STAT = 66,
        STAT_FORMULA = 67,
        SEASONAL_SCHEDULE = 68,
        GAME_START_VALUE = 69,
        PROHIBITWORD_NAME = 70,
        PROHIBITWORD_RECEIVE = 71,
        PROHIBITWORD_RECEIVE_1 = 72,
        PROHIBITWORD_SEND = 73,
        PROHIBITWORD_SEND_1 = 74,
        PACKAGE = 75,
        PACKAGE_RSC = 76,
        DISPLAY_PRODUCT = 77,
        LEVELUP_PACKAGE = 78,
        LOGIN_REWARD = 79,
        LOADING = 80,
        LOADING_RSC = 81,
        LOBBY_UI_ORDER = 82,
        HELP = 83,
        MAGIC_SHOP_UNLOCKPRICE = 84,
        CAPTION = 85,
        FRIENDSHIP = 86,
        SUB_TITLE = 87,
        TRAINING_MISSION = 88,
        SPECIAL_MISSION = 89,
        GUILD_ATTENDANCE = 90,
        GUILD_BATTLE_SLOT = 91,
        GUILD_SCORE_BONUS = 92,
        COMBINATION = 93,
        COMBINATION_GRADE = 94,
        COLLECTION_EFFECT = 95,
        PVP_DAILY_REWARD = 96,
        GUARDIAN_MISSION = 97,
        GUARDIAN_MISSION_REWARD = 98,
        ITEM_BOOST = 99,
        GUILD_BATTLE = 100,
        GUILDBATTLE_REWARD = 101,
        GUILD_BATTLE_PVP = 102,
        LETTER_COLLECTALL = 103,
        UPDATE_NOTICE = 104,
        WORLDBOSS = 105,
        WORLDBOSS_GRADE = 106,
        WORLDBOSS_RANK = 107,
        DIMENSION_SHIFT = 108,
        COMBINATION_CHAR_LIST = 109,
        BG_SKIN = 110,
        EQUIPMENT_COSTUME = 111,
        EQUIPMENT_COSTUME_SKILL_RSC = 112,
        DEVICE_HDR = 113,
        SCENARIO_SCLASS_REWARD = 114,
        COMMON_CHAT_URL = 115,
        DEFAULT_LEGENDARY_LIST = 116,
        ULTIMATE_TRANSCENDENCE = 117,
        CHAR_CHAINSKILL = 118,
        WORLDBOSS_ATTACK = 119,
        RANDOM_BOX = 120,
        NOTICE_REWARD = 121,
        EVENTS_LIST = 122,
        EVENTS_SECTIONS = 123,
        EVENTS_QUESTS = 124,
        EVENT_REWARDS = 125,
        MAX_COUNT = 126
    }

    public enum ELocalTableFileName // TypeDefIndex: 6195
    {
        DESCRIPTION_CLIENT = 0,
        CONTENTS_DOWNLOAD_RSC = 1,
        SERVER_CODE = 2,
        VOICE_CONTROL = 3,
        DEVICE_SCREEN = 4,
        MAX_COUNT = 5
    }

    public static bool IsLoaded { get => _KMMPCPIKHCJ_k__BackingField; set => _KMMPCPIKHCJ_k__BackingField = value; }

    public String GetDescription(string DACPJPKFMAG)
    {
        bool bVar1;
        GameDefine.DescriptionTableStr GVar2;
        string pSVar3;

        bVar1 = string.IsNullOrEmpty(DACPJPKFMAG);
        if (bVar1)
        {
            GVar2.mText = String.Empty;
        }
        else
        {
            bVar1 = this.OPGEHBMFCID.ContainsKey(DACPJPKFMAG);
            if (!(bVar1))
            {
                pSVar3 = this.GetDescription_Local(DACPJPKFMAG);
                return pSVar3;
            }
            GVar2 = this.OPGEHBMFCID[DACPJPKFMAG];
        }
        return GVar2.mText;
    }

    public String GetDescription_Local(string DACPJPKFMAG)
    {
        bool bVar1;
        string key;
        GameDefine.DescriptionTableStr GVar2;
        key = string.Format("{0}{1}", TableManager.BCGCBLCNMHH, DACPJPKFMAG);
        bVar1 = this.OPGEHBMFCID.ContainsKey(key);
        if (bVar1)
        {
            GVar2 = this.OPGEHBMFCID[key];
        }
        else
        {
            GVar2.mText = String.Empty;
        }
        return GVar2.mText;
    }

    public TableManager()
    {
        Dictionary<int, AITableStr> this_00;
        Dictionary<int, Dictionary<EAI_CUSTOMIZE_TARGET_OPTION_TYPE, AICustomizeTableStr>> this_01;
        Dictionary<int, AI_MoveTableStr> this_02;
        Dictionary<int, AI_SkillTableStr> this_03;
        Dictionary<int, CharacterAttackRangeTableStr> this_04;
        Dictionary<int, BG_SkinStr> this_05;
        Dictionary<int, string> this_06;
        Dictionary<string, List<Caption>> this_07;
        Dictionary<int, CharacterTableStr> this_08;
        List<Char_Chainskill> this_09;
        Dictionary<int, CharacterExpTableStr> this_10;
        Dictionary<int, CharGradeTable> this_11;
        Dictionary<int, CharRscTableStr> this_12;
        Dictionary<int, SkillTableStr> this_13;
        Dictionary<int, SkillResourceTableStr> this_14;
        Dictionary<int, SpellTableStr> this_15;
        Dictionary<int, SpellEvolutionTableStr> this_16;
        Dictionary<int, SpellResourceTableStr> this_17;
        Dictionary<int, CharacterStatTableStr> this_18;
        Dictionary<COMMON_CHAT_REQ_PACKET, string> this_19;
        Dictionary<int, CheatInfoStr> this_20;
        List<CollectionStoryStr> this_21;
        Dictionary<ECHARACTER_STAT_TYPE, Dictionary<ECHARACTER_STAT_TYPE, CollectionEffectTableDataStr>> this_22;
        Dictionary<int, CombatPowerTable> this_23;
        Dictionary<int, List<CombinationTableDataStr>> this_24;
        Dictionary<int, List<CombinationCharListTableDataStr>> this_25;
        Dictionary<int, List<CombinationGradeTableDataStr>> pDVar1;
        Dictionary<string, CommonRscStr> this_26;
        Dictionary<int, CommonRscStr> this_27;
        Dictionary<string, int> this_28;
        List<ContentsDownloadRsc> this_29;
        List<CronustowerStr> this_30;
        Dictionary<int, DefaultLegendaryListStr> this_31;
        List<DefeatedGuide> this_32;
        Dictionary<string, DescriptionTableStr> this_33;
        StringBuilder this_34;
        Dictionary<string, DescriptionImageTableStr> this_35;
        Dictionary<int, DeviceScreenTableDataStr> this_36;
        Dictionary<string, DeviceScreenTableDataStr> this_37;
        Dictionary<string, bool> this_38;
        Dictionary<int, List<DimensionShiftTableDataStr>> this_39;
        Dictionary<int, DisplayProductStr> this_40;
        Dictionary<int, ChapterStr> this_41;
        Dictionary<ChapterGroup, ChapterIndex> pDVar2;
        Dictionary<ChapterGroup, int> this_42;
        Dictionary<int, DungeonClearMissionTableStr> this_43;
        Dictionary<int, DungeonLimitTalbeStr> this_44;
        Dictionary<int, MapTableStr> this_45;
        Dictionary<int, PlacementTableStr> this_46;
        Dictionary<int, DungeonRankMissionTableStr> this_47;
        Dictionary<int, RoundTableStr> this_48;
        Dictionary<int, StageStr> this_49;
        Dictionary<int, StageUserPlacementTableStr> this_50;
        Dictionary<int, List<WaveTableStr>> this_51;
        Dictionary<int, EquipmentCostumeTableStr> this_52;
        Dictionary<int, EquipmentCostumeSkillRscTableStr> this_53;
        Dictionary<int, Dictionary<int, EquipmentGradeTable>> this_54;
        Dictionary<int, EquipmentMainStr> this_55;
        Dictionary<int, Dictionary<EEQUIPMENT_STAT_TYPE, EquipmentOptionStr>> this_56;
        Dictionary<int, Dictionary<int, EquipmentOptionCountStr>> this_57;
        Dictionary<int, Dictionary<int, EquipmentRelicTable>> this_58;
        Dictionary<EEQUIPMENT_SET_TYPE, List<EquipmentSet>> this_59;
        List<FriendshipStr> this_60;
        Dictionary<string, FunctionControlStr> this_61;
        List<int> pLVar3;
        Dictionary<int, GameTableStr> this_62;
        Dictionary<int, GoodsStr> this_63;
        List<GuardianMissionStr> this_64;
        List<GuardianMissionRewardStr> this_65;
        List<GuildAttendanceStr> this_66;
        Dictionary<int, GuildBattleTableDataStr> this_67;
        Dictionary<int, GuildBattlePvp> this_68;
        Dictionary<int, GuildBattleSlot> this_69;
        Dictionary<int, GuildScoreBonus> this_70;
        Dictionary<int, List<GuildBattleReward>> this_71;
        Dictionary<int, HelpStr> this_72;
        Dictionary<int, ItemTableStr> this_73;
        Dictionary<int, ItemLvUpMaterialTable> this_74;
        Dictionary<int, itemBoostInfo> this_75;
        Dictionary<LetterCollectAllStr, bool> this_76;
        List<LevelupPackageStr> this_77;
        List<LoadingTable> this_78;
        List<Loading_rscTable> this_79;
        Dictionary<eLobbyIconOrder, LobbyIconOrder> this_80;
        List<LoginRewardStr> this_81;
        List<MagicShopUnlockPriceStr> this_82;
        Dictionary<int, ManufacturingTable> this_83;
        Dictionary<int, List<NexusLevelTable>> this_84;
        List<NexusStatTableStr> this_85;
        Dictionary<int, NexusUpgradeTableStr> this_86;
        Dictionary<int, List<NoticeReward>> this_87;
        Dictionary<int, List<ObjectBuffTable>> this_88;
        Dictionary<int, PackageStr> this_89;
        Dictionary<int, PackageRscStr> this_90;
        List<ProhibitWordStr> pLVar4;
        Dictionary<int, Dictionary<int, Pvp_Daily_Reward>> this_91;
        Dictionary<int, List<PvpGrade>> this_92;
        Dictionary<int, List<PvpReward>> this_93;
        Dictionary<PVP_GRADE_TYPE, Dictionary<int, PvpWinningStreak>> this_94;
        List<QuestArchievementStr> this_95;
        List<QuestAchievementSubjectStr> this_96;
        List<QuestLimitedStr> this_97;
        List<QuestMainStr> this_98;
        Dictionary<int, List<RandomBoxItemInfo>> this_99;
        Dictionary<int, List<RegularScheduleTable>> this_x00100;
        Dictionary<int, List<RewardTableStr>> this_x00101;
        List<StoryTableStr> this_x00102;
        List<StoryRscTableStr> this_x00103;
        List<Scenario_SClass_Reward> this_x00104;
        Dictionary<int, Dictionary<int, SeasonalScheduleTable>> this_x00105;
        Dictionary<string, EGAME_SERVER> this_x00106;
        List<ShopStr> this_x00107;
        Dictionary<string, SoundStr> this_x00108;
        List<SpecialMissionStr> this_x00109;
        List<StatFormual> this_x00110;
        Dictionary<int, SubTitle> this_x00111;
        Dictionary<int, SuddenDeathStr> this_x00112;
        Dictionary<int, SummonInfoStr> this_x00113;
        List<TrainingMissionStr> this_x00114;
        List<TutorialTableStr> this_x00115;
        List<Ultimate_Transcendence> this_x00116;
        List<UpdateNoticeObj> this_x00117;
        Dictionary<int, UserExpStr> this_x00118;
        Dictionary<SystemLanguage, VoiceControl> this_x00119;
        List<WaveRewardStr> this_x00120;
        Dictionary<int, List<WorldBoss>> this_x00121;
        Dictionary<int, WorldBossAttack> this_x00122;
        Dictionary<int, WorldBoss_Grade> this_x00123;
        Dictionary<int, WorldBoss_Rank> this_x00124;

        this_00 = new();
        this.FEHOAPHPJJO = this_00;
        this_01 = new();
        this.AJDGJINIEJE = this_01;
        this_02 = new();
        this.GECDKCFEMDD = this_02;
        this_03 = new();
        this.GPLNDGOJBJJ = this_03;
        this_04 = new();
        this.DAOJHFIBOJE = this_04;
        this_05 = new();
        this.AMKBEPDCFCF = this_05;
        this_06 = new();
        this.EBBPNEMOCGM = this_06;
        this_07 = new();
        this.BKHBHHECJMB = this_07;
        this_08 = new();
        this.mCharacterTableDictionary = this_08;
        this_09 = new();
        this.LPOLCJKHLBD = this_09;
        this_10 = new();
        this.BJIJLIBGIFC = this_10;
        this_11 = new();
        this.IANNPJPEEIJ = this_11;
        this_12 = new();
        this.mCharacterResourceTableDictionary = this_12;
        this_13 = new();
        this.mSkillTableDictionary = this_13;
        this_14 = new();
        this.mSkillResourceTableDictionary = this_14;
        this_15 = new();
        this.mSpellTableDictionary = this_15;
        this_16 = new();
        this.mSpellEvolutionTableDictionary = this_16;
        this_17 = new();
        this.mSpellResourceTableDictionary = this_17;
        this_18 = new();
        this.HMBFGEPHNBN = this_18;
        this_19 = new();
        this.GIIJJNLAJNK = this_19;
        this_20 = new();
        this.LEHMBMJBAKJ = this_20;
        this_21 = new();
        this.CNPMFPOFOOB = this_21;
        this_22 = new();
        this.GHBOCJDALDD = this_22;
        this_23 = new();
        this.POLIBIOBAMG = this_23;
        this_24 = new();
        this.DDDFONBGBMD = this_24;
        this_25 = new();
        this.GNGANGNKLDP = this_25;
        pDVar1 = new();
        this.CNMNDABIOJK = pDVar1;
        pDVar1 = new();
        this.LFHFMPINGMD = pDVar1;
        this_26 = new();
        this.IKKNPILJACB = this_26;
        this_27 = new();
        this.KNEBPFLHHMC = this_27;
        this_28 = new();
        this.DKKAOCDEGFJ = this_28;
        this_29 = new();
        this.HEAMFBJCGOE = this_29;
        this_30 = new();
        this.KGBJKFBFDKJ = this_30;
        this_31 = new();
        this.KKKJNGPCBGI = this_31;
        this_32 = new();
        this.PMOJELIJNPO = this_32;
        this_33 = new();
        this.OPGEHBMFCID = this_33;
        this_34 = new();
        this.CJJBMMIHAFD = this_34;
        this_35 = new();
        this.BBBHOIMIKIO = this_35;
        this_36 = new();
        this.GMPICJDJAIG = this_36;
        this_37 = new();
        this.CIIHELJHFFA = this_37;
        this_38 = new();
        this.GGEBEFCNENB = this_38;
        this_39 = new();
        this.EKCAGOHJHBP = this_39;
        this_40 = new();
        this.HMELGDPMFPG = this_40;
        this_41 = new();
        this.EEIMKBHNDOD = this_41;
        pDVar2 = new();
        this.FNNGOBCHMHC = pDVar2;
        this_42 = new();
        this.BHDNNPJONON = this_42;
        pDVar2 = new();
        this.KHDAJIKLJGB = pDVar2;
        this_43 = new();
        this.GJMDKNLPMBD = this_43;
        this_44 = new();
        this.MMCLCMOOMMC = this_44;
        this_45 = new();
        this.LDCOGEFIAMP = this_45;
        this_46 = new();
        this.MMJLINNLMFC = this_46;
        this_47 = new();
        this.COPPFKAIABA = this_47;
        this_48 = new();
        this.COIPCJNHPKE = this_48;
        this_49 = new();
        this.CBMFHOBBPGI = this_49;
        this_50 = new();
        this.BFMBPMNEKGL = this_50;
        this_51 = new();
        this.BNEDMFDMGGB = this_51;
        this_52 = new();
        this.mEquipmentCostumeDictionary = this_52;
        this_53 = new();
        this.EEKFADCGCBI = this_53;
        this_54 = new();
        this.OLPEENHGFBN = this_54;
        this_55 = new();
        this.EGNLNNPMLDC = this_55;
        this_56 = new();
        this.NMNOLKNOFBF = this_56;
        this_57 = new();
        this.NOMNDMGMFNF = this_57;
        this_58 = new();
        this.IHNJDKJNOCG = this_58;
        this_59 = new();
        this.OLNONPEIJPM = this_59;
        this_60 = new();
        this.FKODEKGDLCI = this_60;
        this_61 = new();
        this.CBODMJPCIHG = this_61;
        pLVar3 = new();
        this.JMHODOPLLGN = pLVar3;
        pLVar3 = new();
        this.ELCEFCODIOJ = pLVar3;
        pLVar3 = new();
        this.FENCGHJBPKG = pLVar3;
        this_62 = new();
        this.HJLJJLKDBJJ = this_62;
        this_63 = new();
        this.PKIKOOCDKFP = this_63;
        this_64 = new();
        this.CLLPIFMECPA = this_64;
        this_65 = new();
        this.JGIJNPHKJIO = this_65;
        this_66 = new();
        this.CCMBIGLDABF = this_66;
        this_67 = new();
        this.MMMJFGKFPPI = this_67;
        this_68 = new();
        this.FNPFHEPHCPD = this_68;
        this_69 = new();
        this.PDNEIMGGDMA = this_69;
        this_70 = new();
        this.DAKFFLCFKBK = this_70;
        this_71 = new();
        this.MALLCLJOCOJ = this_71;
        this_72 = new();
        this.GJMFBGLICOL = this_72;
        this_73 = new();
        this.FBMBIEOKOKO = this_73;
        this_74 = new();
        this.GEFMBGFIFIN = this_74;
        this_75 = new();
        this.JKCJABBBNIF = this_75;
        this_76 = new();
        this.OGFCGMPAPEJ = this_76;
        this_77 = new();
        this.ICAGIOFFKCC = this_77;
        this_78 = new();
        this.BCAJNCLNHKO = this_78;
        this_79 = new();
        this.CIJHLNAJAIB = this_79;
        this_80 = new();
        this.MDGBAMHGHIL = this_80;
        this_81 = new();
        this.FNKGMMBIGPA = this_81;
        this_82 = new();
        this.OKPNOCHPELI = this_82;
        this_83 = new();
        this.AEHDOCPLKEJ = this_83;
        this_84 = new();
        this.HHFJOCMJEJB = this_84;
        this_85 = new();
        this.KIGEACBMLHO = this_85;
        this_86 = new();
        this.JLLKOHFLHIG = this_86;
        this_87 = new();
        this.IPMACLJNBNB = this_87;
        this_88 = new();
        this.DMOMBCAOLGL = this_88;
        this_89 = new();
        this.PGFIPGFNBEE = this_89;
        this_90 = new();
        this.DODNAAFEBJL = this_90;
        pLVar4 = new();
        this.KGLBJBHMIOM = pLVar4;
        pLVar4 = new();
        this.PHJPKLKDENG = pLVar4;
        pLVar4 = new();
        this.IMIPCCINAJB = pLVar4;
        this_91 = new();
        this.PCODEKCCBEB = this_91;
        this_92 = new();
        this.GKPFLDDMJJF = this_92;
        this_93 = new();
        this.DBOJPIDIMNA = this_93;
        this_94 = new();
        this.AAIADKDJOOA = this_94;
        this_95 = new();
        this.AANJGHPPAAL = this_95;
        this_96 = new();
        this.EAFGMIFIJJP = this_96;
        this_97 = new();
        this.DHEGLHPLGOB = this_97;
        this_98 = new();
        this.EGPEJLJDLCI = this_98;
        this_99 = new();
        this.mBoxInfoDic = this_99;
        this_x00100 = new();
        this.AHENGMNBLIG = this_x00100;
        this_x00101 = new();
        this.KHIAINPBEEP = this_x00101;
        this_x00102 = new();
        this.DDNPKOLJKFD = this_x00102;
        this_x00103 = new();
        this.HACDJCIBMGB = this_x00103;
        this_x00104 = new();
        this.JPHGGCOPMFN = this_x00104;
        this_x00105 = new();
        this.CFCCDMKONPB = this_x00105;
        this_x00106 = new();
        this.mCountryServerDictionary = this_x00106;
        this_x00107 = new();
        this.BNOHKHBEBEI = this_x00107;
        this_x00108 = new();
        this.JOCPLLLPCBI = this_x00108;
        this_x00109 = new();
        this.CGAODGNIEKF = this_x00109;
        this_x00110 = new();
        this.IOKCBJAJFHE = this_x00110;
        this_x00111 = new();
        this.DBHGOGKNFKI = this_x00111;
        this_x00112 = new();
        this.KKBKBGFEMOL = this_x00112;
        this_x00113 = new();
        this.DFGAGHCLFJP = this_x00113;
        this_x00114 = new();
        this.PODCKFOCBDD = this_x00114;
        this_x00115 = new();
        this.BLDLCGGNDIO = this_x00115;
        this_x00116 = new();
        this.AJMNGHANAEC = this_x00116;
        this_x00117 = new();
        this.MMEONMLHGCG = this_x00117;
        this_x00118 = new();
        this.LMCOJOGDICK = this_x00118;
        this_x00119 = new();
        this.POACPKFHKEI = this_x00119;
        this_x00120 = new();
        this.NIIDIDPPHGP = this_x00120;
        this_x00121 = new();
        this.MCOKIKMBDEA = this_x00121;
        this_x00122 = new();
        this.HCPPFOKCELC = this_x00122;
        this_x00123 = new();
        this.AIIJKALEINJ = this_x00123;
        this_x00124 = new();
        this.AKHDGCCEAHF = this_x00124;

        this.eventBannerList = new();
        this.eventSectionList = new();
        this.eventQuestList = new();
        this.eventRewardList = new();

        return;
    }


    public new void OnDestroy()
    {
        this.InnerOnDestroy_CHAR();
        this.InnerOnDestroy_CHAR_SKILL();
        this.InnerOnDestroy_DUNGEON_PLACEMENT();
        this.InnerOnDestroy_CHAR_SKILL_RSC();
        this.InnerOnDestroy_ATTACK_RANGE();
        this.InnerOnDestroy_AI();
        this.InnerOnDestroy_AI_MOVE();
        this.InnerOnDestroy_AI_SKILL();
        this.InnerOnDestroy_DUNGEON_USER_PLACEMENT();
        this.InnerOnDestroy_NEXUS_LEVEL();
        this.InnerOnDestroy_OBJECT_BUFF();
        this.InnerOnDestroy_DUNGEON_CLEAR_MISSION();
        this.InnerOnDestroy_DUNGEON_RANK_MISSION();
        this.InnerOnDestroy_DUNGEON_MAP();
        this.InnerOnDestroy_CHAR_EXP();
        this.InnerOnDestroy_CHAR_SPELL_RSC();
        this.InnerOnDestroy_CHAR_SPELL_EVOLUTION();
        this.InnerOnDestroy_CHAR_SPELL();
        this.InnerOnDestroy_Description();
        this.InnerOnDestroy_CHAR_STAT();
        this.InnerOnDestroy_CHAR_RSC();
        this.InnerOnDestroy_GAME();
        this.InnerOnDestroy_ITEM();
        this.InnerOnDestroy_CAMERA();
        this.InnerOnDestroy_NEXUS_UPGRADE();
        this.InnerOnDestroy_SHOP();
        this.InnerOnDestroy_CHEAT();
        this.InnerOnDestroy_SUMMON();
        this.InnerOnDestroy_COMMON_RSC();
        this.InnerOnDestroy_AI_CUSTOMIZE();
        this.InnerOnDestroy_REWARD();
        this.InnerOnDestroy_DUNGEON_ROUND();
        this.InnerOnDestroy_DUNGEON_WAVE();
        this.InnerOnDestroy_DUNGEON_CHAPTER();
        this.InnerOnDestroy_DUNGEON_STAGE();
        this.InnerOnDestroy_EQUIPMENT_MAIN();
        this.InnerOnDestroy_EQUIPMENT_OPTION();
        this.InnerOnDestroy_EQUIPMENT_SET();
        this.InnerOnDestroy_EQUIPMENT_GRADE();
        this.InnerOnDestroy_EQUIPMENT_RELIC();
        this.InnerOnDestroy_MANUFACTURING();
        this.InnerOnDestroy_USER_LEVEL();
        this.InnerOnDestroy_DEFEATED_GUIDE();
        this.InnerOnDestroy_CHAR_GRADE();
        this.InnerOnDestroy_SUDDEN_DEATH();
        this.InnerOnDestroy_PVP_GRADE();
        this.InnerOnDestroy_PVP_REWARD();
        this.InnerOnDestroy_REGULAR_SCHEDULE();
        this.InnerOnDestroy_ITEM_LVUP_MATERIAL();
        this.InnerOnDestroy_CRONUSTOWER();
        this.InnerOnDestroy_WAVE_REWARD();
        this.InnerOnDestroy_COMBAT_POWER();
        this.InnerOnDestroy_SOUND();
        this.InnerOnDestroy_COLLECTION();
        this.InnerOnDestroy_GUARDIAN_MISSION();
        this.InnerOnDestroy_GUARDIAN_MISSION_REWARD();
        this.InnerOnDestroy_QUEST_MAIN();
        this.InnerOnDestroy_QUEST_LIMITED();
        this.InnerOnDestroy_QUEST_ACHIEVEMENT();
        this.InnerOnDestroy_QUEST_ACHIEVEMENT_SUBJECT();
        this.InnerOnDestroy_SCENARIO();
        this.InnerOnDestroy_SCENARIO_RSC();
        this.InnerOnDestroy_PROHIBITWORD_NAME();
        this.InnerOnDestroy_PROHIBITWORD_RECEIVE();
        this.InnerOnDestroy_PROHIBITWORD_SEND();
        this.InnerOnDestroy_DESCRIPTION_IMAGE();
        this.InnerOnDestroy_LOGIN_REWARD();
        this.InnerOnDestroy_HELP();
        this.InnerOnDestroy_MAGIC_SHOP_UNLOCKPRICE();
        this.InnerOnDestroy_CAPTION();
        this.InnerOnDestroy_FRIENDSHIP();
        this.InnerOnDestroy_SPECIAL_MISSION();
        this.InnerOnDestroy_TRAINING_MISSION();
        this.InnerOnDestroy_DISPLAY_PRODUCT();
        this.InnerOnDestroy_GUILD_ATTENDANCE();
        this.InnerOnDestroy_FUNCTION_CONTROL();
        this.InnerOnDestroy_COMBINATION();
        this.InnerOnDestroy_COMBINATION_GRADE();
        this.InnerOnDestroy_COLLECTION_EFFECT();
        this.InnerOnDestroy_VOICE_CONTROL();
        this.InnerOnDestroy_LEVELUP_PACKAGE();
        this.InnerOnDestroy_PVP_DAILY_REWARD();
        this.InnerOnDestroy_ITEM_BOOST();
        this.InnerOnDestroy_GUILD_BATTLE_SLOT();
        this.InnerOnDestroy_GUILD_SCORE_BONUS();
        this.InnerOnDestroy_GUILD_BATTLE();
        this.InnerOnDestroy_GUILDBATTLE_REWARD();
        this.InnerOnDestroy_GUILD_BATTLE_PVP();
        this.InnerOnDestroy_LETTER_COLLECTALL();
        this.InnerOnDestroy_UPDATE_NOTICE();
        this.InnerOnDestroy_WORLDBOSS();
        this.InnerOnDestroy_WORLDBOSS_GRADE();
        this.InnerOnDestroy_WORLDBOSS_RANK();
        this.InnerOnDestroy_DIMENSION_SHIFT();
        this.InnerOnDestroy_COMBINATION_CHAR_LIST();
        this.InnerOnDestroy_BG_SKIN();
        this.InnerOnDestroy_EQUIPMENT_COSTUME();
        this.InnerOnDestroy_EQUIPMENT_COSTUME_SKILL_RSC();
        this.InnerOnDestroy_SCENARIO_SCLASS_REWARD();
        this.InnerOnDestroy_ULTIMATE_TRANSCENDENCE();
        this.InnerOnDestroy_CHAR_CHAINSKILL();
        this.InnerOnDestroy_WORLDBOSS_ATTACK();
        this.InnerOnDestroy_RANDOM_BOX();
        this.InnerOnDestroy_NOTICE_REWARD();
        return;
    }

    private void Awake()
    {
        DontDestroyOnLoad(this);
        this.CFEENANLAJO = 0;
    }

    public bool IsBlockedFunctionControl(string NBFKAKBLABM)
    {
        bool bVar1;
        int iVar2;
        GameDefine.FunctionControlStr local_48;
        bVar1 = this.CBODMJPCIHG.ContainsKey(NBFKAKBLABM);
        if (bVar1)
        {
            local_48 = this.CBODMJPCIHG[NBFKAKBLABM];
            if ((local_48.mListDevice) != (null))
            {
                local_48 = this.CBODMJPCIHG[NBFKAKBLABM];
                iVar2 = local_48.mListDevice.Count;
                if (iVar2 != 0 && !TableManager.Instance.CheckDeviceNameContains(NBFKAKBLABM))
                {
                    return false;
                }
            }
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public bool CheckDeviceNameContains(string NBFKAKBLABM)
    {
        bool bVar1;
        int iVar2;
        string value;
        int index;
        string this_00;
        GameDefine.FunctionControlStr local_68;

        index = 0;
        while (true)
        {
            local_68 = this.CBODMJPCIHG[NBFKAKBLABM];
            iVar2 = local_68.mListDevice.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            this_00 = this.OLEMNFFNGHE;
            if ((this.CBODMJPCIHG) == (null))
            {
                break;
            }
            local_68 = this.CBODMJPCIHG[NBFKAKBLABM];
            value = local_68.mListDevice[index];
            bVar1 = this_00.Contains(value);
            index = (index) + (1);
            if (bVar1)
            {
                return true;
            }
        }
        return false;
    }

    public bool GetHdrDevice()
    {
        bool bVar1;
        string pSVar2;
        string key;
        object arg1;
        Dictionary<string, bool> pDVar3;
        bool local_34;
        pDVar3 = this.GGEBEFCNENB;
        pSVar2 = SystemInfo.deviceModel;
        bVar1 = pDVar3.ContainsKey(pSVar2);
        if (bVar1)
        {
            pSVar2 = SystemInfo.deviceModel;
            pDVar3 = this.GGEBEFCNENB;
            key = SystemInfo.deviceModel;
            local_34 = pDVar3[key];
            arg1 = local_34;
            pSVar2 = string.Format("{0} : {1}", pSVar2, arg1);
            LogClass.DebugLog(pSVar2, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            pDVar3 = this.GGEBEFCNENB;
            pSVar2 = SystemInfo.deviceModel;
            bVar1 = pDVar3[pSVar2];
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public GameDefine.VoiceControl GetVoiceControl(SystemLanguage MHNIKAMKINO)
    {
        bool bVar1;
        GameDefine.VoiceControl GVar2;
        bVar1 = this.POACPKFHKEI.ContainsKey(MHNIKAMKINO);
        if (bVar1)
        {
            GVar2 = this.POACPKFHKEI[MHNIKAMKINO];
        }
        else
        {
            GVar2.mDownload_voice = eDOWNLOAD_VOICE.KOR;
            GVar2.mLanguage = SystemLanguage.Unknown;
            GVar2.mSeparate_voice = eSEPARATE_VOICE.USE;
        }
        return GVar2;
    }

    public GameDefine.GameTableDataStr GetGameInfo(int NBFKAKBLABM, int OMFLOJFMKNO)
    {
        bool bVar1;
        GameDefine.GameTableStr GVar2;
        GameDefine.GameTableDataStr GVar3;
        bVar1 = this.HJLJJLKDBJJ.ContainsKey(NBFKAKBLABM);
        if (bVar1)
        {
            GVar2 = this.HJLJJLKDBJJ[NBFKAKBLABM];
            GVar3 = GVar2.mDict_DataByType[OMFLOJFMKNO];
        }
        else
        {
            GVar3 = new();
        }
        return GVar3;
    }

    public GameDefine.SoundStr GetSoundTable(string HCPBCOOIEFM)
    {
        bool bVar1;
        bVar1 = this.JOCPLLLPCBI.ContainsKey(HCPBCOOIEFM);
        if (!(bVar1))
        {
            return new();
        }
        return this.JOCPLLLPCBI[HCPBCOOIEFM];
    }

    public GameDefine.DescriptionImageTableStr GetDescriptionImageStr(string DACPJPKFMAG)
    {
        bool bVar1;
        GameDefine.DescriptionImageTableStr GVar2;

        bVar1 = this.BBBHOIMIKIO.ContainsKey(DACPJPKFMAG);
        if (bVar1)
        {
            GVar2 = this.BBBHOIMIKIO[DACPJPKFMAG];
        }
        else
        {
            GVar2 = new();
        }
        return GVar2;
    }

    public GameDefine.CharacterTableStr GetCharacterTable(int KLNBJIGCNCJ)
    {
        bool bVar1;
        object arg1;
        string message;
        int local_34;
        bVar1 = this.mCharacterTableDictionary.ContainsKey(KLNBJIGCNCJ);
        if (!(bVar1))
        {
            local_34 = KLNBJIGCNCJ;
            arg1 = local_34.ToString();
            message = string.Concat("Not Exist Character (ID:", arg1, ") in CharacterTable");
            LogClass.DebugLogError(message, null);
            return new();
        }
        return this.mCharacterTableDictionary[KLNBJIGCNCJ];
    }

    public GameDefine.CharRscTableStr GetCharResourceTable(int BNIBFABJFMI)
    {
        bool bVar1;
        object arg1;
        string message;
        int local_34;
        bVar1 = this.mCharacterResourceTableDictionary.ContainsKey(BNIBFABJFMI);
        if (!(bVar1))
        {
            local_34 = BNIBFABJFMI;
            arg1 = local_34.ToString();
            message = string.Concat("Not Exist CHAR_RSC (ID:", arg1, ") in CHAR_RSC Table");
            LogClass.DebugLogError(message, null);
            return new();
        }
        return this.mCharacterResourceTableDictionary[BNIBFABJFMI];
    }

    public GameDefine.MapTableStr GetMapTableByRound(int LILCPCEJMAP)
    {
        int key;
        GameInfo this_00;
        GameDefine.RoundTableStr GStack_160;
        StageStr GStack_138;

        this_00 = GameInfo.Instance;
        GStack_138 = this_00.CurrentStage;
        key = GStack_138.mRoundTableIDList[LILCPCEJMAP];
        GStack_160 = this.COIPCJNHPKE[key];
        return this.LDCOGEFIAMP[GStack_160.mMapTableID];
    }

    public GameDefine.RoundTableStr GetRoundTable(StageStr KGLIBNHAPHA, int LILCPCEJMAP)
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        int local_34;

        local_34 = LILCPCEJMAP;
        if ((((KGLIBNHAPHA.mRoundTableIDList) != (null)) && ((-(1)) < (LILCPCEJMAP))) && KGLIBNHAPHA.mRoundTableIDList.Count > LILCPCEJMAP)
        {
            iVar2 = KGLIBNHAPHA.mRoundTableIDList[LILCPCEJMAP];
            bVar1 = this.COIPCJNHPKE.ContainsKey(iVar2);
            if (bVar1)
            {
                return this.COIPCJNHPKE[iVar2];
            }
        }
        pSVar3 = local_34.ToString();
        UtilityClass.DeviceTestLogger("Could not find round table! RoundIndex", pSVar3);
        pSVar3 = local_34.ToString();
        UtilityClass.DeviceTestLogger("Could not find round table! RoundID", pSVar3);
        return new();
    }

    public GameDefine.MapTableStr GetMapTable(int OKONKKACMDM)
    {
        return this.LDCOGEFIAMP[OKONKKACMDM];
    }

    public StageStr GetStage_1(int DKFIDMMMPEN)
    {
        bool bVar1;
        bVar1 = this.CBMFHOBBPGI.ContainsKey(DKFIDMMMPEN);
        if (!(bVar1))
        {
            return new();
        }
        return this.CBMFHOBBPGI[DKFIDMMMPEN];
    }

    public GameDefine.UserExpStr GetUserLevel(int ABHFMFJJJKM)
    {
        bool bVar1;
        bVar1 = this.LMCOJOGDICK.ContainsKey(ABHFMFJJJKM);
        if (!(bVar1))
        {
            return new();
        }
        return this.LMCOJOGDICK[ABHFMFJJJKM];
    }

    public ChapterStr GetChapter(ChapterType OMFLOJFMKNO, ChapterIndex LEOPLJIKEPI, ComplexType GEEGHNBBNDO)
    {
        ChapterIndex iVar1;
        ComplexType iVar2;
        bool uVar3;
        ChapterType local_2dc;
        ChapterStr auStack_2d8;
        KeyValuePair<int, ChapterStr> local_250;
        Dictionary<int, ChapterStr>.Enumerator auStack_1a8;
        ComplexType local_6c;
        ChapterIndex local_68;
        ChapterType local_64;

        local_6c = GEEGHNBBNDO;
        local_68 = LEOPLJIKEPI;
        local_64 = OMFLOJFMKNO;
        auStack_1a8 = this.EEIMKBHNDOD.GetEnumerator();
        uVar3 = auStack_1a8.MoveNext();
        do
        {
            if (!uVar3)
            {
                return new();
            }
            local_250 = auStack_1a8.Current;
            auStack_2d8 = local_250.Value;
            iVar2 = auStack_2d8.mGrade;
            iVar1 = (ChapterIndex) auStack_2d8.mChapter_button;
            local_2dc = auStack_2d8.mType;
            if (local_64 == local_2dc)
            {
                if (local_68 == iVar1)
                {
                    if (local_6c == iVar2)
                    {
                        local_250 = auStack_1a8.Current;
                        return local_250.Value;
                    }
                }
            }
            uVar3 = auStack_1a8.MoveNext();
        } while (true);
    }

    public string GetDescription_Chapter(ChapterType EODEHPPLFGM, ChapterIndex GKMBPABFCML, ComplexType JFJENMNBEAN)
    {
        ChapterStr GStack_98;
        GStack_98 = this.GetChapter(EODEHPPLFGM, GKMBPABFCML, JFJENMNBEAN);
        return GStack_98.mChapter_NameStr;
    }

    public GameDefine.ChapterStr[] GetChapters(ChapterType OMFLOJFMKNO)
    {
        List<ChapterStr> this_00;
        bool uVar1;
        ChapterStr[] pGVar2;
        Dictionary<int, ChapterStr>.Enumerator DStack_2b8;
        KeyValuePair<int, ChapterStr> auStack_210;
        ChapterStr GStack_d8;

        this_00 = new();
        DStack_2b8 = this.EEIMKBHNDOD.GetEnumerator();
        uVar1 = DStack_2b8.MoveNext();
        while (uVar1)
        {
            auStack_210 = DStack_2b8.Current;
            GStack_d8 = auStack_210.Value;
            if ((GStack_d8.mType) == (OMFLOJFMKNO))
            {
                this_00.Add(GStack_d8);
            }
            uVar1 = DStack_2b8.MoveNext();
        }
        pGVar2 = this_00.ToArray();
        return pGVar2;
    }

    public List<GameDefine.StageStr> GetStageList(int BIAOMOGDAED)
    {
        List<StageStr> this_00;
        bool uVar2;
        Dictionary<int, StageStr>.Enumerator DStack_478;
        KeyValuePair<int, StageStr> auStack_360;
        StageStr GStack_148;

        if (((this.JBDIBIBPAAF) == (null)) || !JBDIBIBPAAF.ContainsKey(BIAOMOGDAED))
        {
            this_00 = new();
            DStack_478 = this.CBMFHOBBPGI.GetEnumerator();
            uVar2 = DStack_478.MoveNext();
            while (uVar2)
            {
                auStack_360 = DStack_478.Current;
                GStack_148 = auStack_360.Value;
                if ((GStack_148.mChapter_id) == (BIAOMOGDAED))
                {
                    this_00.Add(GStack_148);
                }
                uVar2 = DStack_478.MoveNext();
            }
        }
        else
        {
            this_00 = this.JBDIBIBPAAF[BIAOMOGDAED];
        }
        return this_00;
    }

    public GameDefine.CommonRscStr GetCommonRscInfo(int JCCKOJJLIHL)
    {
        bool bVar1;
        bVar1 = this.KNEBPFLHHMC.ContainsKey(JCCKOJJLIHL);
        if (!(bVar1))
        {
            return new();
        }
        return this.KNEBPFLHHMC[JCCKOJJLIHL];
    }

    public GameDefine.DeviceScreenTableDataStr GetDeviceScreenTableInfo(string NGKILFGLBPF)
    {
        bool bVar1;
        Dictionary<string, DeviceScreenTableDataStr> this_00;

        bVar1 = this.CIIHELJHFFA.ContainsKey(NGKILFGLBPF);
        this_00 = this.CIIHELJHFFA;
        if (!(bVar1))
        {
            bVar1 = this_00.ContainsKey("androidDefault");
            if (!(bVar1))
            {
                return new();
            }
            this_00 = this.CIIHELJHFFA;
            NGKILFGLBPF = "androidDefault";
        }
        return this_00[NGKILFGLBPF];
    }

    public GameDefine.EGAME_SERVER GetGameServerTypeByCounteryCode(string ILJAGCFPJKN)
    {
        bool bVar1;
        bVar1 = this.mCountryServerDictionary.ContainsKey(ILJAGCFPJKN);
        if (!(bVar1))
        {
            return GameDefine.EGAME_SERVER.GLOBAL;
        }
        return this.mCountryServerDictionary[ILJAGCFPJKN];
    }

    public int GetChapterMaxCount(GameDefine.ChapterGroup HKOKDPMCGKH)
    {
        bool bVar1;
        int iVar2;
        bVar1 = this.BHDNNPJONON.ContainsKey(HKOKDPMCGKH);
        if (!(bVar1))
        {
            return 1;
        }
        iVar2 = this.BHDNNPJONON[HKOKDPMCGKH];
        return iVar2;
    }

    public ChapterStr GetChapter_1(int FMBGLMGDABJ)
    {
        bool bVar1;
        bVar1 = this.EEIMKBHNDOD.ContainsKey(FMBGLMGDABJ);
        if (!(bVar1))
        {
            return new();
        }
        return this.EEIMKBHNDOD[FMBGLMGDABJ];
    }

    public StageStr GetStage(int BIAOMOGDAED, StageIndex AGIPMJPHLMJ)
    {
        bool uVar1;
        object[] args;
        object pOVar4;
        string message;
        StageStr local_478;
        Dictionary<int, StageStr>.Enumerator local_380;
        KeyValuePair<int, StageStr> local_380_1;
        KeyValuePair<int, StageStr> auStack_268;
        Dictionary<int, StageStr>.Enumerator auStack_168;

        local_380 = this.CBMFHOBBPGI.GetEnumerator();
        auStack_168 = local_380;
        uVar1 = auStack_168.MoveNext();
        while (uVar1)
        {
            local_380_1 = auStack_168.Current;
            auStack_268 = local_380_1;
            local_478 = auStack_268.Value;
            if ((local_478.mChapter_id) == (BIAOMOGDAED))
            {
                local_380_1 = auStack_168.Current;
                auStack_268 = local_380_1;
                local_478 = auStack_268.Value;
                if (((StageIndex) local_478.mStage_button) == (AGIPMJPHLMJ))
                {
                    local_380_1 = auStack_168.Current;
                    auStack_268 = local_380_1;
                    return auStack_268.Value;
                }
            }
            uVar1 = auStack_168.MoveNext();
        }
        args = new object[4];
        args[0] = "TableManager GetStage no stage found. chapterID = ";
        pOVar4 = BIAOMOGDAED.ToString();
        args[1] = pOVar4;
        args[2] = ", stageIndex = ";
        pOVar4 = AGIPMJPHLMJ.ToString();
        if ((3) < (args.Length))
        {
            args[3] = pOVar4;
            message = string.Concat(args);
            LogClass.DebugLogError(message, null);
            return new();
        }
        return new();
    }

    public TrainingMissionStr GetTrainingMission(int DACPJPKFMAG)
    {
        List<TrainingMissionStr> this_02;
        this_02 = this.PODCKFOCBDD;
        return this_02.Find((x) => x.mId == DACPJPKFMAG);
    }

    public List<TrainingMissionStr> GetTrainingMissionTable(int LFHPMMLDFAN)
    {
        List<TrainingMissionStr> pLVar1;
        pLVar1 = this.PODCKFOCBDD;
        pLVar1 = pLVar1.FindAll((x) => x.mConditionMode == LFHPMMLDFAN);
        return pLVar1;
    }

    public bool IsBlockShopTable(int EJKBEAJPKCJ)
    {
        bool bVar1;
        string item;
        FunctionControlStr GStack_50;
        int local_34;

        local_34 = EJKBEAJPKCJ;
        bVar1 = this.IsBlockedFunctionControl("BlockShopTable");
        if (bVar1)
        {
            GStack_50 = this.CBODMJPCIHG["BlockShopTable"];
            if ((GStack_50.mListControlString) != (null))
            {
                GStack_50 = this.CBODMJPCIHG["BlockShopTable"];
                item = local_34.ToString();
                bVar1 = GStack_50.mListControlString.Contains(item);
                if (bVar1)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public CharRscTableStr GetCharRscTable(int EEMBMICGNJJ)
    {
        bool bVar1;
        int iVar2;
        object arg1;
        string message;
        string ppSVar3;
        string ppSVar4;
        Dictionary<int, CharRscTableStr> pDVar5;
        CharacterTableStr local_1c0;
        CharacterTableStr auStack_108;

        bVar1 = this.mCharacterTableDictionary.ContainsKey(EEMBMICGNJJ);
        if (bVar1)
        {
            pDVar5 = this.mCharacterResourceTableDictionary;
            local_1c0 = this.mCharacterTableDictionary[EEMBMICGNJJ];
            auStack_108 = local_1c0;
            iVar2 = auStack_108._mResourceTableID_k__BackingField;
            bVar1 = pDVar5.ContainsKey(iVar2);
            if (bVar1)
            {
                pDVar5 = this.mCharacterResourceTableDictionary;
                local_1c0 = this.mCharacterTableDictionary[EEMBMICGNJJ];
                auStack_108 = local_1c0;
                if ((pDVar5) != (null))
                {
                    return pDVar5[iVar2];
                }
            }
            local_1c0 = this.mCharacterTableDictionary[EEMBMICGNJJ];
            auStack_108 = local_1c0;
            arg1 = auStack_108._mResourceTableID_k__BackingField.ToString();
            ppSVar3 = "Not Exist CHAR_RSC (ID:";
            ppSVar4 = ") in CHAR_RSC Table(GetCharRscTable Func)";
        }
        else
        {
            arg1 = EEMBMICGNJJ.ToString();
            ppSVar3 = "Not Exist Character (ID:";
            ppSVar4 = ") in Character Table(GetCharRscTable Func)";
        }
        message = string.Concat(ppSVar3, arg1, ppSVar4);
        LogClass.DebugLogError(message, null);
        return new();
    }

    public GameDefine.PlacementTableStr GetPlacementTable(StageStr KGLIBNHAPHA, int NIAOLDPKEHA)
    {
        bool bVar1;
        int iVar2;
        object pOVar3;
        object FJIFEIABLFE;
        object pOVar4;
        string pSVar5 = "";
        GameDefine.PlacementTableStr GVar6;
        GameDefine.RoundTableStr local_68;
        int local_38;
        int local_34;

        if (((KGLIBNHAPHA.mRoundTableIDList) == (null)))
        {
            iVar2 = KGLIBNHAPHA.mRoundTableIDList.Count;
            if (iVar2 <= NIAOLDPKEHA)
            {
                pOVar4 = KGLIBNHAPHA.mID.ToString();
                local_34 = NIAOLDPKEHA;
                pOVar3 = local_34.ToString();
                pSVar5 = UtilityClass.StrFormat("[GetPlacementTable] Stage_TableID({0}), Ref_Round_Index({1})  ", pOVar4, pOVar3);
            }
        }
        else
        {
            iVar2 = KGLIBNHAPHA.mRoundTableIDList.Count;
            if ((NIAOLDPKEHA) < (iVar2))
            {
                iVar2 = KGLIBNHAPHA.mRoundTableIDList[NIAOLDPKEHA];
                bVar1 = this.COIPCJNHPKE.ContainsKey(iVar2);
                if (bVar1)
                {
                    local_68 = this.COIPCJNHPKE[iVar2];
                    bVar1 = this.MMJLINNLMFC.ContainsKey(local_68.mPlacementTableID);
                    if (bVar1)
                    {
                        if ((this.MMJLINNLMFC) != (null))
                        {
                            GVar6 = this.MMJLINNLMFC[local_68.mPlacementTableID];
                            return GVar6;
                        }
                    }
                    pOVar4 = local_68.mPlacementTableID.ToString();
                    pSVar5 = string.Concat("Not Exist Placement Table ID ", pOVar4);
                    LogClass.DebugLogError(pSVar5, null);
                    return new();
                }
                pOVar4 = KGLIBNHAPHA.mID.ToString();
                local_34 = NIAOLDPKEHA;
                pOVar3 = local_34.ToString();
                pSVar5 = UtilityClass.StrFormat("[GetPlacementTable] Stage_TableID({0}), Ref_Round_Index({1})  ", pOVar4, pOVar3);
                LogClass.DebugLogWarning(pSVar5, null);
                return new();
            }
            pOVar4 = KGLIBNHAPHA.mID.ToString();
            local_34 = KGLIBNHAPHA.mRoundTableIDList.Count;
            pOVar3 = local_34.ToString();
            local_38 = NIAOLDPKEHA;
            FJIFEIABLFE = local_38.ToString();
            pSVar5 = UtilityClass.StrFormat("[GetPlacementTable] Stage_TableID({0}), Round_List_Count({1}), Ref_Round_Index({2})  ", pOVar4, pOVar3, FJIFEIABLFE);
        }
        LogClass.DebugLogWarning(pSVar5, null);
        return new();
    }

    public GameDefine.BG_SkinStr GetBGSkin(int NBFKAKBLABM)
    {
        bool bVar1;
        bVar1 = this.AMKBEPDCFCF.ContainsKey(NBFKAKBLABM);
        if (!(bVar1))
        {
            return new();
        }
        return this.AMKBEPDCFCF[NBFKAKBLABM];
    }

    public GameDefine.CombatPowerTable GetCombatPowerTable(int JCCKOJJLIHL)
    {
        GameDefine.CombatPowerTable GVar1;
        GVar1 = this.POLIBIOBAMG[JCCKOJJLIHL];
        return GVar1;
    }

    public int GetCollectEffectAddStatPercent(ECHARACTER_STAT_TYPE EMJMHOGCCFE, ECHARACTER_STAT_TYPE KIDKBPDKKJN, int FODBNBLMMHD)
    {
        int index;
        bool bVar1;
        int iVar2;
        Dictionary<ECHARACTER_STAT_TYPE, CollectionEffectTableDataStr> pDVar3;
        object[] args;
        object pOVar6;
        string message;
        ECHARACTER_STAT_TYPE local_80;
        ECHARACTER_STAT_TYPE local_7c;
        GameDefine.CollectionEffectTableDataStr local_78;

        bVar1 = this.GHBOCJDALDD.ContainsKey(EMJMHOGCCFE);
        if (bVar1)
        {
            pDVar3 = this.GHBOCJDALDD[EMJMHOGCCFE];
            bVar1 = pDVar3.ContainsKey(KIDKBPDKKJN);
            if ((FODBNBLMMHD) == (0))
            {
                return 0;
            }
            if (!(bVar1))
            {
                return 0;
            }
            index = (FODBNBLMMHD) + (-(1));
            if ((-(1)) < (index))
            {
                pDVar3 = this.GHBOCJDALDD[EMJMHOGCCFE];
                local_78 = pDVar3[KIDKBPDKKJN];
                iVar2 = local_78.mValueList.Count;
                if ((index) < (iVar2))
                {
                    pDVar3 = this.GHBOCJDALDD[EMJMHOGCCFE];
                    if ((pDVar3) != (null))
                    {
                        local_78 = pDVar3[KIDKBPDKKJN];
                        if ((local_78.mValueList) != (null))
                        {
                            iVar2 = local_78.mValueList[index];
                            return iVar2;
                        }
                    }
                }
            }
            args = new object[6];
            args[0] = "Collection Index Error : ";
            local_7c = EMJMHOGCCFE;
            pOVar6 = local_7c.ToString();
            args[1] = pOVar6;
            args[2] = ", ";
            local_80 = KIDKBPDKKJN;
            pOVar6 = local_80.ToString();
            args[3] = pOVar6;
            args[4] = ", ";
            var local_78_1 = FODBNBLMMHD;
            pOVar6 = local_78_1.ToString();
            args[5] = pOVar6;
            message = string.Concat(args);
            LogClass.DebugLogError(message, null);
        }
        return 0;
    }

    public GameDefine.EquipmentCostumeTableStr GetEquipmentCostumeTable(int DACPJPKFMAG)
    {
        bool bVar1;
        bVar1 = this.mEquipmentCostumeDictionary.ContainsKey(DACPJPKFMAG);
        if (!(bVar1))
        {
            return new();
        }
        return this.mEquipmentCostumeDictionary[DACPJPKFMAG];
    }

    public BattlePawnStatStr GetCharStat(int JCCKOJJLIHL, int ABHFMFJJJKM, int ODIBFCIBNMM)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        ObscuredInt value;
        ObscuredInt value_00;
        ObscuredInt value_01;
        ObscuredInt value_02;
        ObscuredInt OVar4;
        ObscuredInt OVar5;
        ObscuredInt OVar6;
        ObscuredInt OVar7;
        ObscuredInt OVar8;
        ObscuredInt OVar9;
        GameDefine.CharacterStatTableStr GStack_3a8;
        GameDefine.CharacterStatTableStr GStack_308;
        GameDefine.CharacterStatTableStr GStack_268;
        GameDefine.CharacterStatTableStr local_1c8;
        CharacterTableStr GStack_128;

        iVar1 = this.GetCharAttack(JCCKOJJLIHL, ABHFMFJJJKM);
        value = (iVar1);
        iVar1 = this.GetCharDefense(JCCKOJJLIHL, ABHFMFJJJKM);
        value_00 = (iVar1);
        iVar1 = this.GetCharHP(JCCKOJJLIHL, ABHFMFJJJKM);
        value_01 = (iVar1);
        iVar1 = this.GetCharCoopAttack(JCCKOJJLIHL, ABHFMFJJJKM);
        value_02 = (iVar1);
        iVar1 = this.GetCharCriticalRate(JCCKOJJLIHL, ABHFMFJJJKM);
        OVar4 = (iVar1);
        iVar1 = this.GetCharCriticalDamageRate(JCCKOJJLIHL, ABHFMFJJJKM);
        OVar5 = (iVar1);
        iVar1 = this.GetCharCriticalDefenseRate(JCCKOJJLIHL, ABHFMFJJJKM);
        OVar6 = (iVar1);
        iVar1 = this.GetCharCriticalDamageDecreaseRate(JCCKOJJLIHL, ABHFMFJJJKM);
        OVar7 = (iVar1);
        iVar1 = this.GetCharSpellHitRate(JCCKOJJLIHL, ABHFMFJJJKM);
        OVar8 = (iVar1);
        iVar1 = this.GetCharSpellResistanceRate(JCCKOJJLIHL, ABHFMFJJJKM);
        OVar9 = (iVar1);
        if ((ODIBFCIBNMM) != (0))
        {
            GStack_128 = this.GetCharacterTable(JCCKOJJLIHL);
            iVar1 = this.GetStatFormual_Enchant(JCCKOJJLIHL, ODIBFCIBNMM);
            local_1c8 = this.HMBFGEPHNBN[GStack_128.mStatTableID];
            iVar2 = (local_1c8.mStatTableInfo.mAttackValue);
            iVar3 = (value);
            iVar2 = Mathf.FloorToInt(((iVar2) * (iVar1)) * (0.0001f));
            value = ((iVar2) + (iVar3));
            GStack_268 = this.HMBFGEPHNBN[GStack_128.mStatTableID];
            iVar2 = (GStack_268.mStatTableInfo.mDefenseValue);
            iVar3 = (value_00);
            iVar2 = Mathf.FloorToInt(((iVar2) * (iVar1)) * (0.0001f));
            value_00 = ((iVar2) + (iVar3));
            GStack_308 = this.HMBFGEPHNBN[GStack_128.mStatTableID];
            iVar2 = (GStack_308.mStatTableInfo.mHPValue);
            iVar3 = (value_01);
            iVar2 = Mathf.FloorToInt(((iVar2) * (iVar1)) * (0.0001f));
            value_01 = ((iVar2) + (iVar3));
            GStack_3a8 = this.HMBFGEPHNBN[GStack_128.mStatTableID];
            iVar2 = (GStack_3a8.mStatTableInfo.mCoopAttackValue);
            iVar3 = (value_02);
            iVar1 = Mathf.FloorToInt(((iVar2) * (iVar1)) * (0.0001f));
            value_02 = ((iVar1) + (iVar3));
        }

        return new()
        {
            mAttackValue = value,
            mDefenseValue = value_00,
            mHPValue = value_01,
            mCoopAttackValue = value_02,
            mCriticalRate = OVar4,
            mCriticalDamageRate = OVar5,
            mCriticalDefenseRate = OVar6,
            mCriticalDamageDecreaseRate = OVar7,
            mSpellHitRate = OVar8,
            mSpellResistanceRate = OVar9
        };
    }

    public int GetCharAttack(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        int iVar3;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        iVar2 = this.GetStatFormual(GJBNPDOIFKG, OMAHPJCPLCM);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mAttackValue;
            iVar3 = value;
            iVar2 = Mathf.FloorToInt(((iVar3) * (iVar2)) * (0.0001f));
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharDefense(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        int iVar3;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        iVar2 = this.GetStatFormual(GJBNPDOIFKG, OMAHPJCPLCM);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mDefenseValue;
            iVar3 = value;
            iVar2 = Mathf.FloorToInt(((iVar3) * (iVar2)) * (0.0001f));
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharCoopAttack(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        int iVar3;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        iVar2 = this.GetStatFormual(GJBNPDOIFKG, OMAHPJCPLCM);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mCoopAttackValue;
            iVar3 = value;
            iVar2 = Mathf.FloorToInt(((iVar3) * (iVar2)) * (0.0001f));
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharHP(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        int iVar3;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        iVar2 = this.GetStatFormual(GJBNPDOIFKG, OMAHPJCPLCM);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mHPValue;
            iVar3 = value;
            iVar2 = Mathf.FloorToInt(((iVar3) * (iVar2)) * (0.0001f));
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharCriticalDamageDecreaseRate(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mCriticalDamageDecreaseRate;
            iVar2 = value;
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharCriticalDamageRate(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mCriticalDamageRate;
            iVar2 = value;
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharCriticalDefenseRate(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mCriticalDefenseRate;
            iVar2 = value;
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharCriticalRate(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mCriticalRate;
            iVar2 = value;
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharSpellHitRate(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mSpellHitRate;
            iVar2 = value;
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetCharSpellResistanceRate(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        object arg1;
        string message;
        CharacterTableStr local_e8;

        local_e8 = this.GetCharacterTable(GJBNPDOIFKG);
        bVar1 = this.HMBFGEPHNBN.ContainsKey(local_e8.mStatTableID);
        if (bVar1)
        {
            var local_e8_1 = this.HMBFGEPHNBN[local_e8.mStatTableID];
            value = local_e8_1.mStatTableInfo.mSpellResistanceRate;
            iVar2 = value;
        }
        else
        {
            arg1 = local_e8.mStatTableID.ToString();
            message = string.Concat("Not Exist CharacterStatTable (CharStatID:", arg1, ") in CharacterStatTable");
            LogClass.DebugLogError(message, null);
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetStatFormual(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        int uVar1;
        int iVar2;
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        object FJIFEIABLFE;
        object KJBEPNIOLDN;
        string message;
        int index;
        StatFormual GVar3;
        int local_124;
        int local_120;
        int local_11c;
        CharacterTableStr local_118;

        local_118 = this.GetCharacterTable(GJBNPDOIFKG);
        index = 0;
        uVar1 = (local_118.mGrade) + (10);
        if ((local_118.mIsAwaken) == (false))
        {
            uVar1 = local_118.mGrade;
        }
        do
        {
            iVar2 = this.IOKCBJAJFHE.Count;
            if ((iVar2) <= (index))
            {
                var local_118_1 = local_118.mBorn_grade;
                IPJKHGDPJFJ = local_118_1.ToString();
                local_11c = uVar1;
                IBCMBJBAJOD = local_11c.ToString();
                local_120 = OMAHPJCPLCM;
                FJIFEIABLFE = local_120.ToString();
                local_124 = GJBNPDOIFKG;
                KJBEPNIOLDN = local_124.ToString();
                message = UtilityClass.StrFormat("Did not find stat formula for character. nBornGrade: {0}, nGrade: {1}, level: {2}, characterID: {3}", IPJKHGDPJFJ, IBCMBJBAJOD, FJIFEIABLFE, KJBEPNIOLDN);
                LogClass.DebugLogWarning(message, null);
                return 0;
            }
            GVar3 = this.IOKCBJAJFHE[index];
            if ((GVar3.mBornGrade) == (local_118.mBorn_grade))
            {
                GVar3 = this.IOKCBJAJFHE[index];
                if ((uVar1) == (GVar3.mGrade))
                {
                    GVar3 = this.IOKCBJAJFHE[index];
                    if ((GVar3.mLevel) == (OMAHPJCPLCM))
                    {
                        if ((this.IOKCBJAJFHE) != (null))
                        {
                            GVar3 = this.IOKCBJAJFHE[index];
                            return GVar3.mReferenceValue;
                        }
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public int GetStatFormual_Enchant(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        int iVar1;
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        object FJIFEIABLFE;
        object KJBEPNIOLDN;
        string message;
        int index;
        StatFormual GVar2;
        int local_11c;
        CharacterTableStr local_118;
        int local_58;
        int local_54;

        local_118 = this.GetCharacterTable(GJBNPDOIFKG);
        index = 0;
        do
        {
            iVar1 = this.IOKCBJAJFHE.Count;
            if ((iVar1) <= (index))
            {
                var local_118_1 = local_118.mBorn_grade;
                IPJKHGDPJFJ = local_118_1.ToString();
                local_54 = 0;
                IBCMBJBAJOD = local_54.ToString();
                local_58 = OMAHPJCPLCM;
                FJIFEIABLFE = local_58.ToString();
                local_11c = GJBNPDOIFKG;
                KJBEPNIOLDN = local_11c.ToString();
                message = UtilityClass.StrFormat("Did not find stat enchant formula for character. nBornGrade: {0}, nGrade: {1}, level: {2}, characterID: {3}", IPJKHGDPJFJ, IBCMBJBAJOD, FJIFEIABLFE, KJBEPNIOLDN);
                LogClass.DebugLogWarning(message, null);
                return 0;
            }
            GVar2 = this.IOKCBJAJFHE[index];
            if ((GVar2.mBornGrade) == (local_118.mBorn_grade))
            {
                GVar2 = this.IOKCBJAJFHE[index];
                if (GVar2.mGrade == (0))
                {
                    GVar2 = this.IOKCBJAJFHE[index];
                    if ((GVar2.mLevel) == (OMAHPJCPLCM))
                    {
                        if ((this.IOKCBJAJFHE) != (null))
                        {
                            GVar2 = this.IOKCBJAJFHE[index];
                            return GVar2.mReferenceValue;
                        }
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public GameDefine.EquipmentMainStr GetEquipmentMainTable(int JCCKOJJLIHL)
    {
        bool bVar1;
        bVar1 = this.EGNLNNPMLDC.ContainsKey(JCCKOJJLIHL);
        if (!(bVar1))
        {
            return new();
        }
        return this.EGNLNNPMLDC[JCCKOJJLIHL];
    }

    public List<EquipmentSet> GetEquipmentSets(EEQUIPMENT_SET_TYPE EODEHPPLFGM)
    {
        List<EquipmentSet> pLVar1;
        pLVar1 = this.OLNONPEIJPM[EODEHPPLFGM];
        return pLVar1;
    }

    public Ultimate_Transcendence GetUltimateTable(int KODCNCBHADG)
    {
        List<Ultimate_Transcendence> this_02;

        this_02 = this.AJMNGHANAEC;
        return this_02.Find((LGMPNDOONNL) => LGMPNDOONNL.mId == KODCNCBHADG);
    }

    public int GetBlockedFunctionControlInt(string NBFKAKBLABM)
    {
        bool bVar1;
        int iVar2;
        GameDefine.FunctionControlStr GStack_48;

        bVar1 = this.IsBlockedFunctionControl(NBFKAKBLABM);
        if (bVar1)
        {
            GStack_48 = this.CBODMJPCIHG[NBFKAKBLABM];
            if ((GStack_48.mListControlInt) != (null))
            {
                GStack_48 = this.CBODMJPCIHG[NBFKAKBLABM];
                iVar2 = GStack_48.mListControlInt.Count;
                if ((iVar2) == (1))
                {
                    GStack_48 = this.CBODMJPCIHG[NBFKAKBLABM];
                    if ((GStack_48.mListControlInt) != (null))
                    {
                        iVar2 = GStack_48.mListControlInt[0];
                        return iVar2;
                    }
                }
            }
        }
        return -(1);
    }

    internal IEnumerator Load_LocalTableData_Binary()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar3;
        int iVar4;
        EDevicePerformanceType GVar5;
        UIManager this_00;
        string pSVar7;
        UPResourceManager pUVar8;
        IEnumerator routine;
        Coroutine pCVar9 = null;
        string ppSVar10;
        TableManager this_01;
        UI_Title pUVar11;
        ETableFileName MBPNNAOKPEG;
        string pSVar12;

        string CLCBOKPKPHD = "";
        int EENLEJDJOKP = 0;
        UI_Title NJCCKIOPCCF = null;

        while (true)
        {
Load_LocalTableData_Binary_Top:
            bVar3 = false;
            if ((3) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_01 = this;
            iVar4 = -(1);
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    CLCBOKPKPHD = String.Empty;
                    this_00 = UIManager.Instance;
                    pUVar11 = this_00.GetCurrentMainUI() as UI_Title;
                    EENLEJDJOKP = 0;
                    MBPNNAOKPEG = TableManager.ETableFileName.DESCRIPTION;
                    NJCCKIOPCCF = pUVar11;
                    while ((MBPNNAOKPEG) < ETableFileName.MAX_COUNT)
                    {
                        bVar3 = this_01.IsNeedLoadClient(MBPNNAOKPEG);
                        if (bVar3)
                        {
                            pUVar11 = NJCCKIOPCCF;
                            bVar3 = pUVar11 != null;
                            if (bVar3)
                            {
                                NJCCKIOPCCF.SetLoadingProgress(0.0f, -(1.0f));
                            }
                            pCVar9 = null;
                            iVar4 = 1;
                            HNDLHAEMIJF = pCVar9;
                            DKPPOLODFOJ = iVar4;
                            yield return HNDLHAEMIJF;
                            goto Load_LocalTableData_Binary_Top;
                        }
                        MBPNNAOKPEG = (ETableFileName)(EENLEJDJOKP + 1);
                        EENLEJDJOKP = (int)MBPNNAOKPEG;
                    }
                    pUVar8 = UPResourceManager.Instance;
                    pUVar8.ClearMemoryAndResource();
                    routine = this_01.ConnectTableDatas();
                    pCVar9 = this_01.StartCoroutine(routine);
                    iVar4 = 3;
                    break;
                case 1:
                    pSVar12 = CLCBOKPKPHD;
                    DKPPOLODFOJ = -(1);
                    iVar4 = pSVar12.Length;
                    pSVar12.Remove(0, iVar4);
                    pSVar12 = EENLEJDJOKP.ToString();
                    iVar1 = EENLEJDJOKP;
                    CLCBOKPKPHD = pSVar12;
                    EENLEJDJOKP = iVar1;
                    if (((iVar1) - (70)) >= 0 && ((iVar1) - (70)) < (5))
                    {
                        pSVar12 = pSVar12.ToUpper();
                        ppSVar10 = "LoadData_Binary_";
                    }
                    else
                    {
                        pSVar12 = pSVar12.ToUpper();
                        ppSVar10 = "LoadData_CSV_";
                    }
                    pSVar12 = string.Concat(ppSVar10, pSVar12);
                    pSVar7 = CLCBOKPKPHD.ToLower();
                    pSVar7 = UtilityClass.StrFormat("{0}", pSVar7);
                    this_01.SendMessage(pSVar12, pSVar7, SendMessageOptions.RequireReceiver);
                    GVar5 = DeviceInfo.GetDeviceMemoryType();
                    if ((GVar5) < (GameDefine.EDevicePerformanceType.Normal))
                    {
                        pUVar8 = UPResourceManager.Instance;
                        pUVar8.ClearMemoryAndResource();
                    }
                    pUVar11 = NJCCKIOPCCF;
                    bVar3 = pUVar11 != null;
                    if (bVar3)
                    {
                        NJCCKIOPCCF.SetLoadingProgress(1.0f, (((EENLEJDJOKP) / (122.0f)) * (0.79f)) + (0.0f));
                    }
                    pCVar9 = null;
                    iVar4 = 2;
                    break;
                case 2:
                    DKPPOLODFOJ = -(1);
                    MBPNNAOKPEG = (ETableFileName)(EENLEJDJOKP + 1);
                    EENLEJDJOKP = (int)MBPNNAOKPEG;
                    pUVar8 = UPResourceManager.Instance;
                    pUVar8.ClearMemoryAndResource();
                    routine = this_01.ConnectTableDatas();
                    pCVar9 = this_01.StartCoroutine(routine);
                    iVar4 = 3;
                    break;
                case 3:
                    DKPPOLODFOJ = iVar4;
                    if (bVar3)
                    {
                        yield return HNDLHAEMIJF;
                        continue;
                    } else
                    {
                        yield break;
                    }
            }
            HNDLHAEMIJF = pCVar9;
            DKPPOLODFOJ = iVar4;
            yield return HNDLHAEMIJF;
            continue;
        }
    }

    public IEnumerator ConnectTableDatas()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        string pSVar3;
        TableManager this_00;
        EConnectDataTableFileName iStack_34;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_00 = this;
                DKPPOLODFOJ = -(1);
                iStack_34 = 0;
                do
                {
                    pSVar3 = iStack_34.ToString();
                    pSVar3 = string.Concat("ConnectTableData_", pSVar3);
                    this_00.SendMessage(pSVar3, SendMessageOptions.RequireReceiver);
                    iStack_34 = (iStack_34) + (1);
                } while ((iStack_34) < EConnectDataTableFileName.MAC_COUNT);
                TableManager.IsLoaded = true;
                bVar1 = false;
            }
            else
            {
                bVar1 = false;
                if ((DKPPOLODFOJ) == (0))
                {
                    bVar1 = true;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                }
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public void LoadData_Binary_GUILD_ATTENDANCE(string NKHOBNCEKHD)
    {
        List<GuildAttendanceStr> pLVar2;

        this.CCMBIGLDABF.Clear();
        pLVar2 = TableManager.ConvertToTableDataFromEncryptFile(NKHOBNCEKHD) as List<GuildAttendanceStr>;
        this.CCMBIGLDABF = pLVar2;
        return;
    }

    public void LoadData_Binary_PROHIBITWORD_NAME(string NKHOBNCEKHD)
    {
        List<ProhibitWordStr> pLVar2;

        this.KGLBJBHMIOM.Clear();
        pLVar2 = TableManager.ConvertToTableDataFromEncryptFile(NKHOBNCEKHD) as List<ProhibitWordStr>;
        this.KGLBJBHMIOM = pLVar2;
        return;
    }

    public void LoadData_Binary_PROHIBITWORD_RECEIVE(string NKHOBNCEKHD)
    {
        List<ProhibitWordStr> pLVar2;

        this.PHJPKLKDENG.Clear();
        pLVar2 = TableManager.ConvertToTableDataFromEncryptFile(NKHOBNCEKHD) as List<ProhibitWordStr>;
        this.PHJPKLKDENG = pLVar2;
        return;
    }

    public void LoadData_Binary_PROHIBITWORD_RECEIVE_1(string NKHOBNCEKHD)
    {
        int iVar2;
        List<ProhibitWordStr> pLVar3;
        int index;
        List<ProhibitWordStr> this_00;
        ProhibitWordStr item;

        pLVar3 = new();
        pLVar3 = TableManager.ConvertToTableDataFromEncryptFile(NKHOBNCEKHD) as List<ProhibitWordStr>;
        index = 0;
        while (true)
        {
            iVar2 = pLVar3.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            this_00 = this.PHJPKLKDENG;
            item = pLVar3[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            index = (index) + (1);
        }
    }

    public void LoadData_Binary_PROHIBITWORD_SEND(string NKHOBNCEKHD)
    {
        List<ProhibitWordStr> pLVar2;

        this.IMIPCCINAJB.Clear();
        pLVar2 = TableManager.ConvertToTableDataFromEncryptFile(NKHOBNCEKHD) as List<ProhibitWordStr>;
        this.IMIPCCINAJB = pLVar2;
        return;
    }

    public void LoadData_Binary_PROHIBITWORD_SEND_1(string NKHOBNCEKHD)
    {
        int iVar2;
        List<ProhibitWordStr> pLVar3;
        int index;
        List<ProhibitWordStr> this_00;
        ProhibitWordStr item;

        pLVar3 = new();
        pLVar3 = TableManager.ConvertToTableDataFromEncryptFile(NKHOBNCEKHD) as List<ProhibitWordStr>;
        index = 0;
        while (true)
        {
            iVar2 = pLVar3.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            this_00 = this.IMIPCCINAJB;
            item = pLVar3[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            index = (index) + (1);
        }
    }

    public static object ConvertToTableDataFromEncryptFile(string NKHOBNCEKHD)
    {
        bool bVar3;
        StreamReader this_01;
        BinaryFormatter pBVar4;
        Stream serializationStream;
        object pOVar5;
        byte[] pBVar6;
        NetworkManager pNVar8;
        Crypto pCVar9;
        MemoryStream pMVar10;
        string pSVar11;
        char[] separator;
        string[] pSVar12;
        TextAsset this_00;

        bVar3 = EditorGameOption.IsLoadCdn;
        if (bVar3)
        {
            this_01 = new(NKHOBNCEKHD);
            pBVar4 = new();
            serializationStream = this_01.BaseStream;
            pOVar5 = pBVar4.Deserialize(serializationStream);
            if ((pOVar5) == (null))
            {
                pBVar6 = null;
            }
            else
            {
                // this try-catch is not in the original.
                // but with crypto disabled, the `pBVar4.Deserialize` above will deserialize into the target type already instead of byte[].
                // so to handle this case, catch the cast issue and return the deserialized object.
                try
                {
                    pBVar6 = (byte[])pOVar5;
                } catch (InvalidCastException)
                {
                    return pOVar5;
                }
            }
            pNVar8 = NetworkManager.Instance;
            pCVar9 = pNVar8.GetDefaultCrypto();
            pBVar6 = pCVar9.AES128Decrypt(pBVar6);
            pMVar10 = new(pBVar6);
            pOVar5 = pBVar4.Deserialize(pMVar10);
            this_01.Close();
        }
        else
        {
            pSVar11 = UtilityClass.MakeTableResPath(NKHOBNCEKHD);
            separator = new char[1];
            separator[0] = '.';
            pSVar12 = pSVar11.Split(separator);
            pSVar11 = pSVar12[0];
            this_00 = Resources.Load<TextAsset>(pSVar11);
            pBVar4 = new();
            pBVar6 = this_00.bytes;
            pMVar10 = new(pBVar6);
            pOVar5 = pBVar4.Deserialize(pMVar10);
            if ((pOVar5) == (null))
            {
                pBVar6 = null;
            }
            else
            {
                pBVar6 = (byte[]) pOVar5;
            }
            pNVar8 = NetworkManager.Instance;
            pCVar9 = pNVar8.GetDefaultCrypto();
            pBVar6 = pCVar9.AES128Decrypt(pBVar6);
            pMVar10 = new(pBVar6);
            pOVar5 = pBVar4.Deserialize(pMVar10);
        }
        return pOVar5;
    }

    public string[,] LoadCsvData(string NKHOBNCEKHD, bool JGFNOGFHDDG)
    {
        bool bVar2;
        string pSVar3;
        TextAsset pOVar4;
        NetworkManager this_00;
        Crypto this_01;
        byte[] pBVar5;
        Encoding pEVar6;
        string[,] pSVar7;

        if (JGFNOGFHDDG)
        {
            pSVar3 = UtilityClass.StrFormat("Remain/LocalTable/{0}", NKHOBNCEKHD);
        }
        else
        {
            bVar2 = EditorGameOption.IsLoadCdn;
            if (bVar2)
            {
#if CSDP_BUNDLES_AS_TEXT
                var fileName = NKHOBNCEKHD.Replace("Table/", "");
                var filePath = $"{Application.persistentDataPath}/AssetBundles/{fileName}.txt";
                if (!File.Exists(filePath))
                {
                    UtilityClass.DeviceTestLogger("LoadCsvData: asset failed to load", NKHOBNCEKHD);
                    return null;
                }
                pSVar3 = File.ReadAllText(filePath);
                pSVar7 = UtilityClass.LoadCSV(pSVar3);
                return pSVar7;
#else
                pOVar4 = PHelper.LoadAsset(NKHOBNCEKHD) as TextAsset;
                bVar2 = pOVar4 != null;
                if (!(bVar2))
                {
                    UtilityClass.DeviceTestLogger("LoadCsvData: asset failed to load", NKHOBNCEKHD);
                    return null;
                }
                this_00 = NetworkManager.Instance;
                this_01 = this_00.GetDefaultCrypto();
                pSVar3 = pOVar4.text;
                pBVar5 = Convert.FromBase64String(pSVar3);
                pBVar5 = this_01.AES128Decrypt(pBVar5);
                pEVar6 = Encoding.UTF8;
                pSVar3 = pEVar6.GetString(pBVar5, 0, pBVar5.Length);
                pSVar7 = UtilityClass.LoadCSV(pSVar3);
                return pSVar7;
#endif
            }
            pSVar3 = UtilityClass.MakeTableResPath(NKHOBNCEKHD);
        }
        pOVar4 = Resources.Load<TextAsset>(pSVar3);
        bVar2 = pOVar4 != null;
        if (!(bVar2))
        {
            return null;
        }
        pSVar3 = pOVar4.text;
        pSVar7 = UtilityClass.LoadCSV(pSVar3);
        return pSVar7;
    }

    public string UnSafeToString(object BGPFPBHEKJL)
    {
        return Convert.ToString(BGPFPBHEKJL);
    }

    public int SafeToInt32(object BGPFPBHEKJL)
    {
        bool bVar1;
        string pSVar2;
        int local_24;

        local_24 = 0;
        pSVar2 = this.UnSafeToString(BGPFPBHEKJL);
        bVar1 = string.IsNullOrEmpty(pSVar2);
        if ((!(bVar1)) && !int.TryParse(pSVar2, out local_24))
        {
            pSVar2 = string.Concat("[SafeToInt32] failed convert to int32! obj : ", pSVar2);
            LogClass.DebugLogWarning(pSVar2, null);
        }
        return local_24;
    }

    public String SafeToString(object BGPFPBHEKJL)
    {
        bool bVar1;
        string value;

        value = this.UnSafeToString(BGPFPBHEKJL);
        bVar1 = string.IsNullOrEmpty(value);
        if (bVar1)
        {
            LogClass.DebugLogWarning("[SafeToString] table column value is empty!", null);
        }
        else
        {
            bVar1 = value.Equals("0");
            if (!(bVar1))
            {
                return value;
            }
        }
        return String.Empty;
    }

    public byte SafeToByte(object BGPFPBHEKJL)
    {
        bool bVar1;
        string pSVar2;
        byte auStack_24;

        auStack_24 = 0;
        pSVar2 = this.UnSafeToString(BGPFPBHEKJL);
        bVar1 = string.IsNullOrEmpty(pSVar2);
        if ((!(bVar1)) && !byte.TryParse(pSVar2, out auStack_24))
        {
            pSVar2 = string.Concat("[SafeToInt32] failed convert to int32! obj : ", pSVar2);
            LogClass.DebugLogWarning(pSVar2, null);
        }
        return auStack_24;
    }

    public short SafeToShort(object BGPFPBHEKJL)
    {
        bool bVar1;
        string pSVar2;
        short aiStack_24;

        aiStack_24 = 0;
        pSVar2 = this.UnSafeToString(BGPFPBHEKJL);
        bVar1 = string.IsNullOrEmpty(pSVar2);
        if ((!(bVar1)) && !short.TryParse(pSVar2, out aiStack_24))
        {
            pSVar2 = string.Concat("[SafeToInt32] failed convert to int32! obj : ", pSVar2);
            LogClass.DebugLogWarning(pSVar2, null);
        }
        return aiStack_24;
    }

    public long SafeToInt64(object BGPFPBHEKJL)
    {
        bool bVar1;
        string pSVar2;
        long local_28;

        local_28 = 0;
        pSVar2 = this.SafeToString(BGPFPBHEKJL);
        bVar1 = string.IsNullOrEmpty(pSVar2);
        if ((!(bVar1)) && !long.TryParse(pSVar2, out local_28))
        {
            pSVar2 = string.Concat("[SafeToInt64] failed convert to int64! obj : ", pSVar2);
            LogClass.DebugLogWarning(pSVar2, null);
        }
        return local_28;
    }

    public string[] SafeToSplit(string JKLOBADAHCO, char LKCGGHIPDEO, int GDAMGPFCCDC)
    {
        bool bVar1;
        char[] separator;
        string message;
        string[] pSVar3;
        int local_38;
        int local_34;

        bVar1 = string.IsNullOrEmpty(JKLOBADAHCO);
        pSVar3 = null;
        if (!(bVar1))
        {
            separator = new char[1];
            separator[0] = LKCGGHIPDEO;
            pSVar3 = JKLOBADAHCO.Split(separator);
            if ((GDAMGPFCCDC) != (-(1)))
            {
                local_34 = pSVar3.Length;
                if ((local_34) != (GDAMGPFCCDC))
                {
                    local_38 = GDAMGPFCCDC;
                    message = UtilityClass.StrFormat("[SafeToSplit] differ result_count({0}) vs target_count({1})", local_34.ToString(), local_38.ToString());
                    LogClass.DebugLogWarning(message, null);
                    pSVar3 = null;
                }
            }
        }
        return pSVar3;
    }

    private T SafeToEnum<T>(object BGPFPBHEKJL) where T : IConvertible
    {
        bool bVar1;
        Type pTVar2;
        bool uVar3;
        object pOVar4;
        string pSVar6;
        object[] args;
        T pOVar7;
        string ppSVar8;
        long lVar9;

        pTVar2 = typeof(T);
        uVar3 = pTVar2.IsEnum;
        if (!uVar3)
        {
            pTVar2 = typeof(T);
            pSVar6 = string.Concat("[SafeToEnum] wrong T type : ", pTVar2);
            LogClass.DebugLogWarning(pSVar6, null);
        }
        else
        {
            pTVar2 = BGPFPBHEKJL.GetType();
            uVar3 = pTVar2.IsValueType;
            if (!uVar3)
            {
                pSVar6 = BGPFPBHEKJL.ToString();
                bVar1 = string.IsNullOrEmpty(pSVar6);
                if (!(bVar1))
                {
                    pTVar2 = typeof(T);
                    pOVar4 = Enum.Parse(pTVar2, pSVar6, true);
                    if ((pOVar4) == (null))
                    {
                        return default(T);
                    }
                    pOVar7 = (T) pOVar4;
                    return pOVar7;
                }
                args = new string[2];
                args[0] = BGPFPBHEKJL;
                pTVar2 = typeof(T);
                args[1] = pTVar2;
                ppSVar8 = "[SafeToEnum] [string] failed try convert to enum! obj : {0} -> {1}. It will set default value!!!";
            }
            else
            {
                pTVar2 = typeof(T);
                bVar1 = Enum.IsDefined(pTVar2, BGPFPBHEKJL);
                if (bVar1)
                {
                    if ((BGPFPBHEKJL) == (null))
                    {
                        return default(T);
                    }
                    pOVar7 = (T) BGPFPBHEKJL;
                    return pOVar7;
                }
                args = new string[2];
                args[0] = BGPFPBHEKJL;
                pTVar2 = typeof(T);
                args[1] = pTVar2;
                ppSVar8 = "[SafeToEnum] [int] failed try convert to enum! obj : {0} -> {1}. It will set default value!!!";
            }
            Debug.LogWarningFormat(ppSVar8, args);
        }
        return default(T);
    }

    public double SafeToDouble(object BGPFPBHEKJL)
    {
        bool bVar1;
        string pSVar2;
        double dStack_28;

        dStack_28 = 0.0;
        pSVar2 = this.UnSafeToString(BGPFPBHEKJL);
        bVar1 = double.TryParse(pSVar2, NumberStyles.Any, CultureInfo.InvariantCulture, out dStack_28);
        if (!(bVar1))
        {
            pSVar2 = string.Concat("[SafeToDouble] failed convert to double : ", pSVar2);
            LogClass.DebugLogWarning(pSVar2, null);
        }
        return dStack_28;
    }

    public void LoadData_CSV_AI(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int uVar4;
        int uVar5;
        int iVar6;
        string[,] this_00;
        List<AITable_SituationStr> pLVar8;
        List<int> this_01;
        List<int> pMVar10;
        Dictionary<int, List<AITable_SituationStr>> pDVar9;
        string message;
        long uVar12;
        long lVar13;
        long uVar14;
        long uVar15;
        GameDefine.AITableStr GVar16;
        AITable_SituationStr item;
        AITable_SituationStr item_00;
        AITable_SituationStr item_01;
        int iStack_68;
        int iStack_64;

        var this_02 = this.FEHOAPHPJJO;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar12 = 0;
            do
            {
                lVar13 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar12, 0]);
                lVar13 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar12, 1]);
                bVar1 = this.FEHOAPHPJJO.ContainsKey(key);
                if (bVar1)
                {
                    GVar16 = this.FEHOAPHPJJO[key];
                    pDVar9 = GVar16.mSituationInfoDictionary;
                    bVar1 = pDVar9.ContainsKey(iVar3);
                    if (bVar1)
                    {
                        pLVar8 = pDVar9[iVar3];
                        this_01 = new();
                        lVar13 = this_00.GetLength(1);
                        uVar4 = int.Parse(this_00[uVar12, 2]);
                        lVar13 = this_00.GetLength(1);
                        uVar5 = int.Parse(this_00[uVar12, 3]);
                        uVar15 = 4;
                        do
                        {
                            uVar14 = this_00.GetLength(1);
                            iVar6 = int.Parse(this_00[uVar12, uVar15]);
                            uVar15 = (uVar15) + (1);
                            if ((0) < (iVar6))
                            {
                                this_01.Add(iVar6);
                            }
                        } while ((uVar15) != (0x22));

                        item = new();
                        item.mSituationTypeEnum1 = (EAI_SITUATION_TYPE)uVar4;
                        item.mSituationTypeEnum2 = (EAI_SITUATION_TYPE)uVar5;
                        item.mActionIDList = this_01;
                        pLVar8.Add(item);
                        pDVar9[iVar3] = pLVar8;
                    }
                    else
                    {
                        pLVar8 = new();
                        pMVar10 = new();
                        lVar13 = this_00.GetLength(1);
                        uVar4 = int.Parse(this_00[uVar12, 2]);
                        lVar13 = this_00.GetLength(1);
                        uVar5 = int.Parse(this_00[uVar12, 3]);
                        uVar15 = 4;
                        do
                        {
                            uVar14 = this_00.GetLength(1);
                            iVar6 = int.Parse(this_00[uVar12, uVar15]);
                            uVar15 = (uVar15) + (1);
                            if ((0) < (iVar6))
                            {
                                pMVar10.Add(iVar6);
                            }
                        } while ((uVar15) != (0x22));
                        item_01 = new();
                        item_01.mSituationTypeEnum1 = (EAI_SITUATION_TYPE)uVar4;
                        item_01.mSituationTypeEnum2 = (EAI_SITUATION_TYPE)uVar5;
                        item_01.mActionIDList = pMVar10;
                        pLVar8.Add(item_01);
                        iStack_64 = iVar3;
                        iVar3 = this.SafeToInt32(iStack_64);
                        pDVar9.Add(iVar3, pLVar8);
                    }
                    this.FEHOAPHPJJO[key] = GVar16;
                }
                else
                {
                    pDVar9 = new();
                    pLVar8 = new();
                    pMVar10 = new();
                    lVar13 = this_00.GetLength(1);
                    uVar4 = int.Parse(this_00[uVar12, 2]);
                    lVar13 = this_00.GetLength(1);
                    uVar5 = int.Parse(this_00[uVar12, 3]);
                    uVar15 = 4;
                    do
                    {
                        uVar14 = this_00.GetLength(1);
                        lVar13 = (uVar15) + ((uVar12) * (uVar14));
                        iVar6 = int.Parse(this_00[uVar12, uVar15]);
                        uVar15 = (uVar15) + (1);
                        if ((0) < (iVar6))
                        {
                            pMVar10.Add(iVar6);
                        }
                    } while ((uVar15) != (0x22));
                    item_00 = new();
                    item_00.mSituationTypeEnum1 = (EAI_SITUATION_TYPE)uVar4;
                    item_00.mSituationTypeEnum2 = (EAI_SITUATION_TYPE)uVar5;
                    item_00.mActionIDList = pMVar10;

                    pLVar8.Add(item_00);
                    GVar16 = new();
                    GVar16.mID = key;
                    iStack_68 = iVar3;
                    iVar3 = this.SafeToInt32(iStack_68);
                    pDVar9.Add(iVar3, pLVar8);
                    GVar16.mSituationInfoDictionary = pDVar9;
                    this.FEHOAPHPJJO.Add(key, GVar16);
                }
                uVar12 = (uVar12) + (1);
            } while ((uVar12) != (uVar2));
        }
        return;
    }

    public void LoadData_CSV_AI_CUSTOMIZE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        EAI_CUSTOMIZE_TARGET_OPTION_TYPE BVar3;
        int iVar4;
        string[,] this_00;
        Dictionary<EAI_CUSTOMIZE_TARGET_OPTION_TYPE, AICustomizeTableStr> pDVar6;
        string pSVar7;
        long lVar9;
        long uVar10;
        GameDefine.AICustomizeTableStr auStack_78;

        var this_01 = this.AJDGJINIEJE;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar10 = 0;
                do
                {
                    lVar9 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar10, 0]);
                    bVar1 = this.AJDGJINIEJE.ContainsKey(key);
                    if (bVar1)
                    {
                        pDVar6 = this.AJDGJINIEJE[key];
                        lVar9 = this_00.GetLength(1);
                        BVar3 = (EAI_CUSTOMIZE_TARGET_OPTION_TYPE)int.Parse(this_00[uVar10, 1]);
                        lVar9 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar10, 2]);
                        lVar9 = this_00.GetLength(1);
                        pSVar7 = this.SafeToString(this_00[uVar10, 3]);

                        auStack_78 = new();
                        auStack_78.mTargetOptionTypeEnum = BVar3;
                        auStack_78.mID = key;
                        auStack_78.mAITableID = iVar4;
                        auStack_78.mDescription = pSVar7;
                        pDVar6.Add(BVar3, auStack_78);
                        this.AJDGJINIEJE[key] = pDVar6;
                    }
                    else
                    {
                        pDVar6 = new();
                        lVar9 = this_00.GetLength(1);
                        BVar3 = (EAI_CUSTOMIZE_TARGET_OPTION_TYPE)int.Parse(this_00[uVar10, 1]);
                        lVar9 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar10, 2]);
                        lVar9 = this_00.GetLength(1);
                        pSVar7 = this.SafeToString(this_00[uVar10, 3]);

                        auStack_78 = new();
                        auStack_78.mTargetOptionTypeEnum = BVar3;
                        auStack_78.mID = key;
                        auStack_78.mAITableID = iVar4;
                        auStack_78.mDescription = pSVar7;
                        pDVar6.Add(BVar3, auStack_78);
                        this.AJDGJINIEJE.Add(key, pDVar6);
                    }
                    uVar10 = (uVar10) + (1);
                } while ((uVar2) != (uVar10));
            }
        }
        return;
    }

    public void LoadData_CSV_AI_MOVE(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        byte BVar4;
        string[,] this_00;
        List<EAI_MOVE_CHARACTER_TYPE> this_01;
        List<EAI_MOVE_CHARACTER_PRIORITY_TYPE> this_02;
        List<EAI_MOVE_POSITION_TYPE> this_03;
        List<EAI_MOVE_POSITION_PRIORITY_TYPE> this_04;
        string message;
        long lVar6;
        long uVar7;
        long uVar8;
        long uVar9;
        GameDefine.AI_MoveTableStr auStack_90;

        var this_05 = this.GECDKCFEMDD;
        this_05.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar9 = 0;
                do
                {
                    lVar6 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar9, 0]);
                    lVar6 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar9, 1]);
                    lVar6 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar9, 2]);
                    this_01 = new();
                    this_02 = new();
                    this_03 = new();
                    this_04 = new();
                    uVar8 = 3;
                    do
                    {
                        uVar7 = this_00.GetLength(1);
                        lVar6 = (uVar8) + ((uVar9) * (uVar7));
                        BVar4 = (byte)int.Parse(this_00[uVar9, uVar8]);
                        uVar8 = (uVar8) + (1);
                        if (((BVar4) & (0xff)) != (0))
                        {
                            this_01.Add((EAI_MOVE_CHARACTER_TYPE)BVar4);
                        }
                    } while ((uVar8) != (8));
                    do
                    {
                        uVar7 = this_00.GetLength(1);
                        BVar4 = (byte)int.Parse(this_00[uVar9, uVar8]);
                        uVar8 = (uVar8) + (1);
                        if (((BVar4) & (0xff)) != (0))
                        {
                            this_02.Add((EAI_MOVE_CHARACTER_PRIORITY_TYPE)BVar4);
                        }
                    } while ((uVar8) != (0xd));
                    do
                    {
                        uVar7 = this_00.GetLength(1);
                        lVar6 = (uVar8) + ((uVar9) * (uVar7));
                        BVar4 = (byte)int.Parse(this_00[uVar9, uVar8]);
                        uVar8 = (uVar8) + (1);
                        if (((BVar4) & (0xff)) != (0))
                        {
                            this_03.Add((EAI_MOVE_POSITION_TYPE)BVar4);
                        }
                    } while ((uVar8) != (0x12));
                    do
                    {
                        uVar7 = this_00.GetLength(1);
                        lVar6 = (uVar8) + ((uVar9) * (uVar7));
                        BVar4 = (byte)int.Parse(this_00[uVar9, uVar8]);
                        uVar8 = (uVar8) + (1);
                        if (((BVar4) & (0xff)) != (0))
                        {
                            this_04.Add((EAI_MOVE_POSITION_PRIORITY_TYPE)BVar4);
                        }
                    } while ((uVar8) != (0x17));

                    auStack_90 = new();
                    auStack_90.mID = key;
                    auStack_90.mActiveRate = iVar3;
                    auStack_90.mIsCheckMemberOnlyOne = (iVar2) != (0);
                    auStack_90.mSelectPawnFilteringTypeList = this_01;
                    auStack_90.mSelectPawnPriorityTypeList = this_02;
                    auStack_90.mDestinatonFilteringTypeList = this_03;
                    auStack_90.mDestintionPriorityTypeList = this_04;
                    this.GECDKCFEMDD.Add(key, auStack_90);
                    uVar9 = (uVar9) + (1);
                } while ((uVar9) != (uVar1));
            }
        }
        return;
    }

    public void LoadData_CSV_AI_SKILL(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int uVar3;
        int key;
        int iVar4;
        int iVar5;
        int iVar6;
        int item;
        int item_00;
        int item_01;
        EAI_SKILL_SOURCE_PRIORITY_TYPE IVar7;
        EAI_SKILL_SOURCE_EXCEPT_TYPE IVar7_1;
        string[,] this_00;
        List<ESPELL_TYPE> this_01;
        List<ESPELL_TYPE> this_02;
        List<EAI_SKILL_TARGET_PRIORITY_TYPE> this_03;
        List<EAI_SKILL_SOURCE_PRIORITY_TYPE> this_04;
        List<EAI_SKILL_SOURCE_EXCEPT_TYPE> this_05;
        string message;
        int iVar9;
        long lVar10;
        long uVar11;
        int iVar12;
        GameDefine.AI_SkillTableStr auStack_b0;

        var this_06 = this.GPLNDGOJBJJ;
        this_06.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar3 = this_00.GetLength(0);
            if ((0) < (uVar3))
            {
                uVar11 = 0;
                do
                {
                    this_01 = new();
                    this_02 = new();
                    this_03 = new();
                    this_04 = new();
                    this_05 = new();
                    lVar10 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar11, 0]);
                    lVar10 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar11, 1]);
                    lVar10 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar11, 2]);
                    lVar10 = this_00.GetLength(1);
                    iVar6 = int.Parse(this_00[uVar11, 3]);
                    iVar9 = 0;
                    while (true)
                    {
                        lVar10 = this_00.GetLength(1);
                        item = int.Parse(this_00[uVar11, iVar9 + 4]);
                        if ((4) < (iVar9))
                        {
                            break;
                        }
                        if ((0xffff) < ((item) * (0x10000)))
                        {
                            this_01.Add((ESPELL_TYPE)item);
                        }
                        iVar9 = (iVar9) + (1);
                    }
                    iVar12 = 0;
                    iVar2 = iVar9;
                    while (true)
                    {
                        uVar1 = (iVar9) + ((iVar12) + (5));
                        lVar10 = this_00.GetLength(1);
                        item_00 = int.Parse(this_00[uVar11, uVar1]);
                        if ((4) < (iVar12))
                        {
                            break;
                        }
                        if ((0xffff) < ((item_00) * (0x10000)))
                        {
                            this_02.Add((ESPELL_TYPE)item_00);
                        }
                        iVar12 = (iVar12) + (1);
                        iVar2 = (iVar2) + (1);
                    }
                    iVar9 = 0;
                    while (true)
                    {
                        lVar10 = this_00.GetLength(1);
                        item_01 = int.Parse(this_00[uVar11, iVar2 + 6]);
                        if ((4) < (iVar9))
                        {
                            break;
                        }
                        if ((0) < (item_01))
                        {
                            this_03.Add((EAI_SKILL_TARGET_PRIORITY_TYPE)item_01);
                        }
                        iVar9 = (iVar9) + (1);
                        iVar2 = (iVar2) + (1);
                    }
                    iVar9 = -(2);
                    do
                    {
                        uVar1 = (iVar2) + ((iVar9) + (9));
                        lVar10 = this_00.GetLength(1);
                        IVar7_1 = (EAI_SKILL_SOURCE_EXCEPT_TYPE)int.Parse(this_00[uVar11, uVar1]);
                        if ((0) < (IVar7_1))
                        {
                            this_05.Add(IVar7_1);
                        }
                        iVar9 = (iVar9) + (1);
                    } while ((iVar9) != (0));
                    iVar9 = -(5);
                    do
                    {
                        uVar1 = (iVar2) + ((iVar9) + (0xe));
                        lVar10 = this_00.GetLength(1);
                        IVar7 = (EAI_SKILL_SOURCE_PRIORITY_TYPE)int.Parse(this_00[uVar11, uVar1]);
                        if ((0) < (IVar7))
                        {
                            this_04.Add(IVar7);
                        }
                        iVar9 = (iVar9) + (1);
                    } while ((iVar9) != (0));
                    auStack_b0 = new();
                    auStack_b0.mTargetFilteringType = (EAI_SKILL_TARGET_PARTY_TYPE)iVar5;
                    auStack_b0.mMustHaveSpellCategoryType01 = (ESPELL_CATEGORY_TYPE_01)item;
                    auStack_b0.mMustNotHaveSpellCategoryType01 = (ESPELL_CATEGORY_TYPE_01)item_00;
                    auStack_b0.mUseSkillType = (ESKILL_TYPE)item_01;
                    auStack_b0.mID = key;
                    auStack_b0.mActiveRate = iVar4;
                    auStack_b0.mTargetFilteringType_Detail = (EAI_SKILL_TARGET_TYPE)iVar6;
                    auStack_b0.mMustHaveSpellTypeList = this_01;
                    auStack_b0.mMustNotHaveSpellTypeList = this_02;
                    auStack_b0.mTargetPriorityTypeList = this_03;
                    auStack_b0.mSourceExceptTypeList = this_05;
                    auStack_b0.mSourcePriorityTypeList = this_04;
                    this.GPLNDGOJBJJ.Add(key, auStack_b0);
                    uVar11 = (uVar11) + (1);
                } while ((uVar11) != (uVar3));
            }
        }
        return;
    }

    public void LoadData_CSV_ATTACK_RANGE(string NKHOBNCEKHD)
    {
        int iVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        string[,] this_00;
        int[] pIVar9;
        List<float> this_01;
        List<float> this_02;
        string message;
        long uVar10;
        long lVar11;
        long uVar12;
        long uVar13;
        Vector2 VStack_b0;
        GameDefine.CharacterAttackRangeTableStr auStack_a0;

        var this_03 = this.DAOJHFIBOJE;
        this_03.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar10 = 0;
                do
                {
                    lVar11 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar10, 0]);
                    lVar11 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar10, 1]);
                    lVar11 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar10, 2]);
                    lVar11 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar10, 3]);
                    pIVar9 = new int[8];
                    this_01 = new();
                    this_02 = new();
                    uVar12 = 0;
                    do
                    {
                        uVar13 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar10, uVar12 + 4]);
                        iVar6 = Mathf.Max(0, iVar6);
                        uVar13 = (uVar12) + (1);
                        pIVar9[uVar12] = iVar6;
                        uVar12 = uVar13;
                    } while ((uVar13) != (8));
                    uVar12 = 0xc;
                    do
                    {
                        uVar13 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar10, uVar12]);
                        uVar13 = this_00.GetLength(1);
                        iVar1 = (int)uVar12;
                        iVar7 = int.Parse(this_00[uVar10, uVar12 + 1]);
                        if (((iVar6) != (100)) && ((iVar7) != (100)))
                        {
                            VStack_b0 = new(iVar6, iVar7);
                            this_01.Add(VStack_b0.x);
                            this_02.Add(VStack_b0.y);
                        }
                        uVar12 = (uVar12) + (2);
                    } while ((iVar1) != (0x5c));
                    auStack_a0 = new();
                    auStack_a0.mAttackRangeTypeEnum = (ECHAR_ATTACK_RANGE_TYPE)iVar4;
                    auStack_a0.mTableID = key;
                    auStack_a0.mCheckDirectionValue = pIVar9;
                    auStack_a0.mCheckPositionXList = this_01;
                    auStack_a0.mCheckPositionYList = this_02;
                    auStack_a0.mMaxTileCount = iVar3;
                    auStack_a0.mIsRotThrough = (iVar5) != (0);
                    this.DAOJHFIBOJE.Add(key, auStack_a0);
                    uVar10 = (uVar10) + (1);
                } while ((uVar10) != (uVar2));
            }
        }
        return;
    }

    public void LoadData_CSV_BG_SKIN(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        string[,] this_00;
        string pSVar4;
        string pSVar5;
        string pSVar6;
        string pSVar7;
        string this_01;
        long lVar8;
        long uVar9;
        GameDefine.BG_SkinStr iStack_90;

        var this_02 = this.AMKBEPDCFCF;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar4 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar4, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar9 = 0;
            do
            {
                lVar8 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar9, 0]);
                lVar8 = this_00.GetLength(1);
                pSVar4 = this.SafeToString(this_00[uVar9, 1]);
                lVar8 = this_00.GetLength(1);
                pSVar5 = this.SafeToString(this_00[uVar9, 2]);
                lVar8 = this_00.GetLength(1);
                pSVar6 = this.SafeToString(this_00[uVar9, 3]);
                lVar8 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar9, 4]);
                lVar8 = this_00.GetLength(1);
                this_01 = this.SafeToString(this_00[uVar9, 5]);
                bVar1 = this_01.Equals("normal");
                if (bVar1)
                {
                    this_01 = String.Empty;
                }
                iStack_90 = new();
                iStack_90.mID = key;
                iStack_90.mTitleStr = pSVar4;
                iStack_90.mTargetStr = pSVar5;
                iStack_90.mDetailStr = pSVar6;
                iStack_90.mThumbNailRscStr = pSVar7;
                iStack_90.mRscStr = this_01;
                this.AMKBEPDCFCF.Add(key, iStack_90);
                uVar9 = (uVar9) + (1);
            } while ((uVar2) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_CAMERA(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        string[,] this_00;
        string message;
        string method_00;
        long lVar3;
        long uVar4;

        var this_01 = this.EBBPNEMOCGM;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar4 = 0;
            do
            {
                lVar3 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar4, 0]);
                lVar3 = this_00.GetLength(1);
                method_00 = this.SafeToString(this_00[uVar4, 1]);
                this.EBBPNEMOCGM.Add(key, method_00);
                uVar4 = (uVar4) + (1);
            } while ((uVar1) != (uVar4));
        }
        return;
    }

    public void LoadData_CSV_CAPTION(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        string[,] this_00;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        List<Caption> this_01;
        List<Caption> method_00;
        long lVar12;
        long uVar13;
        Caption auStack_98;

        var this_02 = this.BKHBHHECJMB;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar9 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar9, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar13 = 0;
            do
            {
                lVar12 = this_00.GetLength(1);
                pSVar9 = this.SafeToString(this_00[uVar13, 0]);
                lVar12 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar13, 1]);
                lVar12 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar13, 2]);
                lVar12 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar13, 3]);
                lVar12 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar13, 4]);
                lVar12 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar13, 5]);
                lVar12 = this_00.GetLength(1);
                pSVar10 = this.SafeToString(this_00[uVar13, 6]);
                lVar12 = this_00.GetLength(1);
                pSVar11 = this.SafeToString(this_00[uVar13, 7]);
                bVar1 = this.BKHBHHECJMB.ContainsKey(pSVar9);
                if (bVar1)
                {
                    this_01 = this.BKHBHHECJMB[pSVar9];
                    auStack_98 = new();
                    auStack_98.mCaptionState = 0;
                    auStack_98.mID = pSVar9;
                    auStack_98.mSyncStart = iVar3;
                    auStack_98.mSyncEnd = iVar4;
                    auStack_98.mVerticalAlign = (EVERICAL_ALIGN)iVar5;
                    auStack_98.mHorizontalAlign = (EHORIZONTAL_ALIGN)iVar6;
                    auStack_98.mSize = iVar7;
                    auStack_98.mDescription = pSVar10;
                    auStack_98.mVoiceSoundTableID = pSVar11;
                    this_01.Add(auStack_98);
                }
                else
                {
                    method_00 = new();
                    auStack_98 = new();
                    auStack_98.mCaptionState = 0;
                    auStack_98.mID = pSVar9;
                    auStack_98.mSyncStart = iVar3;
                    auStack_98.mSyncEnd = iVar4;
                    auStack_98.mVerticalAlign = (EVERICAL_ALIGN)iVar5;
                    auStack_98.mHorizontalAlign = (EHORIZONTAL_ALIGN)iVar6;
                    auStack_98.mSize = iVar7;
                    auStack_98.mDescription = pSVar10;
                    auStack_98.mVoiceSoundTableID = pSVar11;
                    method_00.Add(auStack_98);
                    this.BKHBHHECJMB.Add(pSVar9, method_00);
                }
                uVar13 = (uVar13) + (1);
            } while ((uVar2) != (uVar13));
        }
        return;
    }

    public void LoadData_CSV_CHAR(string NKHOBNCEKHD)
    {
        byte uVar1;
        byte uVar2;
        byte uVar3;
        byte uVar4;
        byte uVar5;
        bool bVar6;
        short iVar7;
        short iVar8;
        int uVar9;
        int key;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        int iVar18;
        int iVar19;
        int iVar20;
        int item;
        int item_00;
        int item_01;
        int iVar21;
        int iVar22;
        int iVar23;
        string[,] this_00;
        List<SkillInfoInCharacterTableStr> this_01;
        List<SkillInfoInCharacterTableStr> this_02;
        List<int> this_03;
        List<int> this_04;
        List<int> this_05;
        string pSVar25;
        string pSVar26;
        string pSVar27;
        string pSVar28;
        string pSVar29;
        char[] pCVar30;
        string[] pSVar31;
        List<int> this_06;
        string message;
        long uVar32;
        long lVar34;
        long uVar35;
        int uVar36;
        long uVar37;
        long uVar38;
        int iVar39;
        CharacterTableStr auStack_118;

        var this_07 = this.mCharacterTableDictionary;
        this_07.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar25 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar25, null);
        }
        else
        {
            uVar9 = this_00.GetLength(0);
            if ((0) < (uVar9))
            {
                uVar38 = 0;
                do
                {
                    this_01 = new();
                    this_02 = new();
                    this_03 = new();
                    this_04 = new();
                    this_05 = new();
                    lVar34 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar38, 0]);
                    lVar34 = this_00.GetLength(1);
                    pSVar25 = this.SafeToString(this_00[uVar38, 1]);
                    lVar34 = this_00.GetLength(1);
                    uVar1 = byte.Parse(this_00[uVar38, 2]);
                    lVar34 = this_00.GetLength(1);
                    uVar2 = byte.Parse(this_00[uVar38, 3]);
                    lVar34 = this_00.GetLength(1);
                    iVar7 = short.Parse(this_00[uVar38, 4]);
                    lVar34 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar38, 5]);
                    lVar34 = this_00.GetLength(1);
                    iVar11 = int.Parse(this_00[uVar38, 6]);
                    lVar34 = this_00.GetLength(1);
                    iVar12 = int.Parse(this_00[uVar38, 7]);
                    lVar34 = this_00.GetLength(1);
                    uVar3 = byte.Parse(this_00[uVar38, 8]);
                    lVar34 = this_00.GetLength(1);
                    iVar13 = int.Parse(this_00[uVar38, 9]);
                    lVar34 = this_00.GetLength(1);
                    iVar14 = int.Parse(this_00[uVar38, 10]);
                    lVar34 = this_00.GetLength(1);
                    iVar15 = int.Parse(this_00[uVar38, 11]);
                    lVar34 = this_00.GetLength(1);
                    iVar16 = int.Parse(this_00[uVar38, 12]);
                    lVar34 = this_00.GetLength(1);
                    pSVar26 = this.SafeToString(this_00[uVar38, 13]);
                    lVar34 = this_00.GetLength(1);
                    pSVar27 = this.SafeToString(this_00[uVar38, 14]);
                    lVar34 = this_00.GetLength(1);
                    pSVar28 = this.SafeToString(this_00[uVar38, 15]);
                    lVar34 = this_00.GetLength(1);
                    iVar17 = int.Parse(this_00[uVar38, 16]);
                    lVar34 = this_00.GetLength(1);
                    iVar18 = int.Parse(this_00[uVar38, 17]);
                    iVar39 = 0;
                    while (true)
                    {
                        lVar34 = this_00.GetLength(1);
                        if ((6) < (iVar39))
                        {
                            break;
                        }
                        iVar19 = int.Parse(this_00[uVar38, iVar39 + 18]);
                        if ((0) < (iVar19))
                        {
                            this_03.Add(iVar19);
                        }
                        iVar39 = (iVar39) + (1);
                    }
                    pSVar29 = this.SafeToString(this_00[uVar38, iVar39 + 18]);
                    iVar19 = pSVar29.Length;
                    if ((1) < (iVar19))
                    {
                        pCVar30 = new char[1];
                        pCVar30[0] = ';';
                        pSVar31 = pSVar29.Split(pCVar30);
                        uVar36 = 0;
                        while (true)
                        {
                            if ((pSVar31.Length) <= (uVar36))
                            {
                                break;
                            }
                            iVar19 = this.SafeToInt32(pSVar31[uVar36]);
                            this_04.Add(iVar19);
                            uVar36 = (uVar36) + (1);
                        }
                    }
                    lVar34 = this_00.GetLength(1);
                    pSVar29 = this.SafeToString(this_00[uVar38, iVar39 + 19]);
                    pCVar30 = new char[1];
                    pCVar30[0] = ';';
                    pSVar31 = pSVar29.Split(pCVar30);
                    if ((1) < (pSVar31.Length))
                    {
                        uVar32 = pSVar31.Length;
                        uVar37 = 0;
                        uVar35 = (uVar32) - (1);
                        while (true)
                        {
                            iVar19 = this.SafeToInt32(pSVar31[uVar37]);
                            this_05.Add(iVar19);
                            if ((uVar35) == (uVar37))
                            {
                                break;
                            }
                            uVar32 = pSVar31.Length;
                            uVar37 = (uVar37) + (1);
                        }
                    }
                    lVar34 = this_00.GetLength(1);
                    iVar19 = int.Parse(this_00[uVar38, iVar39 + 20]);
                    lVar34 = this_00.GetLength(1);
                    iVar8 = short.Parse(this_00[uVar38, iVar39 + 21]);
                    lVar34 = this_00.GetLength(1);
                    uVar4 = byte.Parse(this_00[uVar38, iVar39 + 22]);
                    lVar34 = this_00.GetLength(1);
                    uVar5 = byte.Parse(this_00[uVar38, iVar39 + 23]);
                    lVar34 = this_00.GetLength(1);
                    iVar20 = int.Parse(this_00[uVar38, iVar39 + 24]);
                    lVar34 = this_00.GetLength(1);
                    item = int.Parse(this_00[uVar38, iVar39 + 25]);
                    lVar34 = this_00.GetLength(1);
                    item_00 = int.Parse(this_00[uVar38, iVar39 + 26]);
                    lVar34 = this_00.GetLength(1);
                    item_01 = int.Parse(this_00[uVar38, iVar39 + 27]);
                    pSVar29 = this_00[uVar38, iVar39 + 28];
                    iVar21 = int.Parse(this_00[uVar38, iVar39 + 29]);
                    lVar34 = this_00.GetLength(1);
                    iVar22 = int.Parse(this_00[uVar38, iVar39 + 30]);
                    lVar34 = this_00.GetLength(1);
                    iVar23 = int.Parse(this_00[uVar38, iVar39 + 31]);
                    this_06 = new();
                    this_06.Add(item);
                    this_06.Add(item_00);
                    this_06.Add(item_01);
                    bVar6 = this.mCharacterTableDictionary.ContainsKey(key);
                    if (bVar6)
                    {
                        var arg1 = key.ToString();
                        message = string.Concat("Character was already added to table!", arg1);
                        LogClass.DebugLogError(message, null);
                    }
                    auStack_118 = new();
                    auStack_118.mCharacterTypeEnum = (ECHARACTER_TYPE)iVar13;
                    auStack_118.mCharacterStatType = (ECHARACTER_STAT_TYPE)iVar14;
                    auStack_118.mMoveTypeEnum = (EMOVE_TYPE)iVar15;
                    auStack_118.mMaterial_type = (EMATERIAL_TYPE)iVar20;
                    auStack_118._mResourceTableID_k__BackingField = 0;
                    auStack_118.mColor1Type = 0;
                    auStack_118.mColor2Type = 0;
                    auStack_118.mCoopAttackSkill.mNaturalTypeEnum = 0;
                    auStack_118.mCoopAttackSkill.mEquipmentTypeEnum = 0;
                    auStack_118.mCoopAttackSkill.mSkillTableID = 0;
                    auStack_118.mCoopAttackSkill.mSkillMaxLevel = 0;
                    auStack_118.mTranscendence = iVar10;
                    auStack_118.mIsAwaken = (iVar11) != (0);
                    auStack_118.mMoveLock = (iVar16) != (0);
                    auStack_118.mBorn_grade = uVar1;
                    auStack_118.mGrade = uVar2;
                    auStack_118.mMaxLevel = uVar3;
                    auStack_118.mCollection = uVar4;
                    auStack_118.mHideColliection = uVar5;
                    auStack_118.mKeyChar1 = item;
                    auStack_118.mKeyChar2 = item_00;
                    auStack_118.mKeyChar3 = item_01;
                    auStack_118.mLegendType = (ELEGEND_CHAR_TYPE)iVar12;
                    auStack_118.mAttackRangeTableID = iVar7;
                    auStack_118.mCharacterGroupUID = iVar8;
                    auStack_118.mID = key;
                    auStack_118.mCharacterTableID_Upgrade = iVar19;
                    auStack_118.mLeaderSkillTableID = iVar18;
                    auStack_118.mCoopSkillTableID = iVar17;
                    auStack_118.mCharNameStr = pSVar26;
                    auStack_118.mCharSubTitleStr = pSVar27;
                    auStack_118.mCharInfoStr = pSVar28;
                    auStack_118.mResourceTableIDStr = pSVar25;
                    auStack_118.mSkillPatternIndexList = this_05;
                    auStack_118.mNormalSkillTableIDList = this_03;
                    auStack_118.mNexusSkillTableIDLIst = this_04;
                    auStack_118.mSkillInfoList = this_01;
                    auStack_118.mNexusSkillInfoList = this_02;
                    auStack_118.mKeyCharList = this_06;
                    auStack_118.mCollectionCharStoryDescStr = pSVar29;
                    auStack_118.mChangeSoulStone = iVar21;
                    auStack_118.mCombination = iVar22;
                    auStack_118.mStatTableID = iVar23;
                    this.mCharacterTableDictionary.Add(key, auStack_118);
                    uVar38 = (uVar38) + (1);
                } while ((uVar38) != (uVar9));
            }
        }
        return;
    }

    public void LoadData_CSV_CHAR_CHAINSKILL(string NKHOBNCEKHD)
    {
        int uVar1;
        int uVar2;
        int item;
        string[,] this_00;
        List<int> this_01;
        string message;
        long lVar4;
        long uVar5;
        long uVar6;
        long uVar7;
        Char_Chainskill item_00;

        var this_02 = this.LPOLCJKHLBD;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                lVar4 = this_00.GetLength(1);
                uVar2 = this.SafeToInt32(this_00[uVar6, 0]);
                item_00 = new();
                item_00.mId = uVar2;
                this_01 = new();
                uVar5 = 1;
                do
                {
                    uVar7 = this_00.GetLength(1);
                    item = this.SafeToInt32(this_00[uVar6, uVar5]);
                    uVar5 = (uVar5) + (1);
                    if ((0) < (item))
                    {
                        this_01.Add(item);
                    }
                } while ((uVar5) != (6));
                item_00.mListChainSkill = this_01;
                this.LPOLCJKHLBD.Add(item_00);
                uVar6 = (uVar6) + (1);
            } while ((uVar6) != (uVar1));
        }
        return;
    }

    public void LoadData_CSV_CHAR_EXP(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int key_00;
        int value;
        string[,] this_00;
        Dictionary<int, int> this_01;
        string message;
        long lVar4;
        long uVar5;
        GameDefine.CharacterExpTableStr GVar6;

        var this_02 = this.BJIJLIBGIFC;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar5 = 0;
            do
            {
                lVar4 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar5, 0]);
                GVar6 = new();
                GVar6.mTableID = key;
                lVar4 = this_00.GetLength(1);
                key_00 = int.Parse(this_00[uVar5, 1]);
                lVar4 = this_00.GetLength(1);
                value = int.Parse(this_00[uVar5, 2]);
                bVar1 = this.BJIJLIBGIFC.ContainsKey(key);
                if (bVar1)
                {
                    GVar6 = this.BJIJLIBGIFC[key];
                    GVar6.mNeedExpValueByLevel.Add(key_00, value);
                }
                else
                {
                    this_01 = new();
                    this_01.Add(key_00, value);
                    GVar6 = new();
                    GVar6.mNeedExpValueByLevel = this_01;
                    this.BJIJLIBGIFC.Add(key, GVar6);
                }
                uVar5 = (uVar5) + (1);
            } while ((uVar2) != (uVar5));
        }
        return;
    }

    public void LoadData_CSV_CHAR_GRADE(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        int iVar18;
        int iVar19;
        int iVar20;
        int iVar21;
        int iVar22;
        int iVar23;
        int iVar24;
        int iVar25;
        int iVar26;
        int iVar27;
        int iVar28;
        int iVar29;
        int iVar30;
        int iVar31;
        int iVar32;
        string[,] this_00;
        string message;
        long lVar34;
        long uVar35;
        GameDefine.CharGradeTable GStack_e0;

        var this_01 = this.IANNPJPEEIJ;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar35 = 0;
            do
            {
                lVar34 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar35, 0]);
                lVar34 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar35, 1]);
                lVar34 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar35, 2]);
                lVar34 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar35, 3]);
                lVar34 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar35, 4]);
                lVar34 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar35, 5]);
                lVar34 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar35, 6]);
                lVar34 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar35, 7]);
                lVar34 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar35, 8]);
                lVar34 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar35, 10]);
                lVar34 = this_00.GetLength(1);
                iVar11 = int.Parse(this_00[uVar35, 0xb]);
                lVar34 = this_00.GetLength(1);
                iVar12 = int.Parse(this_00[uVar35, 0xc]);
                lVar34 = this_00.GetLength(1);
                iVar13 = int.Parse(this_00[uVar35, 0xd]);
                lVar34 = this_00.GetLength(1);
                iVar14 = int.Parse(this_00[uVar35, 0xe]);
                lVar34 = this_00.GetLength(1);
                iVar15 = int.Parse(this_00[uVar35, 0xf]);
                lVar34 = this_00.GetLength(1);
                iVar16 = int.Parse(this_00[uVar35, 0x10]);
                lVar34 = this_00.GetLength(1);
                iVar17 = int.Parse(this_00[uVar35, 0x11]);
                lVar34 = this_00.GetLength(1);
                iVar18 = int.Parse(this_00[uVar35, 0x12]);
                lVar34 = this_00.GetLength(1);
                iVar19 = int.Parse(this_00[uVar35, 0x13]);
                lVar34 = this_00.GetLength(1);
                iVar20 = int.Parse(this_00[uVar35, 0x14]);
                lVar34 = this_00.GetLength(1);
                iVar21 = int.Parse(this_00[uVar35, 0x15]);
                lVar34 = this_00.GetLength(1);
                iVar22 = int.Parse(this_00[uVar35, 0x16]);
                lVar34 = this_00.GetLength(1);
                iVar23 = int.Parse(this_00[uVar35, 0x17]);
                lVar34 = this_00.GetLength(1);
                iVar24 = int.Parse(this_00[uVar35, 0x18]);
                lVar34 = this_00.GetLength(1);
                iVar25 = int.Parse(this_00[uVar35, 0x19]);
                lVar34 = this_00.GetLength(1);
                iVar26 = int.Parse(this_00[uVar35, 0x1a]);
                lVar34 = this_00.GetLength(1);
                iVar27 = int.Parse(this_00[uVar35, 0x1b]);
                lVar34 = this_00.GetLength(1);
                iVar28 = int.Parse(this_00[uVar35, 0x1d]);
                lVar34 = this_00.GetLength(1);
                iVar29 = int.Parse(this_00[uVar35, 0x1e]);
                lVar34 = this_00.GetLength(1);
                iVar30 = int.Parse(this_00[uVar35, 0x1f]);
                lVar34 = this_00.GetLength(1);
                iVar31 = int.Parse(this_00[uVar35, 0x20]);
                lVar34 = this_00.GetLength(1);
                iVar32 = int.Parse(this_00[uVar35, 0x21]);
                GStack_e0 = new();
                GStack_e0.mId = key;
                GStack_e0.mChar_exp = iVar2;
                GStack_e0.mSell_type = iVar3;
                GStack_e0.mSell_value = iVar4;
                GStack_e0.mEvo_material_1_id = iVar5;
                GStack_e0.mEvo_material_1_count = iVar6;
                GStack_e0.mEvo_material_2_id = iVar7;
                GStack_e0.mEvo_material_2_count = iVar8;
                GStack_e0.mEvo_gold_price = iVar9;
                GStack_e0.mEnchant_total_exp = iVar10;
                GStack_e0.mEnchant_exp_gr_1 = iVar11;
                GStack_e0.mEnchant_exp_gr_2 = iVar12;
                GStack_e0.mEnchant_exp_gr_3 = iVar13;
                GStack_e0.mEnchant_exp_gr_4 = iVar14;
                GStack_e0.mEnchant_exp_gr_5 = iVar15;
                GStack_e0.mEnchant_exp_gr_6 = iVar16;
                GStack_e0.mEnchant_gold_price = iVar17;
                GStack_e0.mEnchant_big_success_rate = iVar18;
                GStack_e0.mEnchant_big_success_boost = iVar19;
                GStack_e0.mAwk_material_1_id = iVar20;
                GStack_e0.mAwk_material_1_count = iVar21;
                GStack_e0.mAwk_material_2_id = iVar22;
                GStack_e0.mAwk_material_2_count = iVar23;
                GStack_e0.mAwk_material_3_id = iVar24;
                GStack_e0.mAwk_material_3_count = iVar25;
                GStack_e0.mAwk_gold_price = iVar26;
                GStack_e0.mLegend_awk_soul_price = iVar27;
                GStack_e0.mTra_material_id = iVar28;
                GStack_e0.mTra_material_count = iVar29;
                GStack_e0.mTra_gold_price = iVar30;
                GStack_e0.mLegend_tra_soul_price = iVar31;
                GStack_e0.mCha_gold_price = iVar32;
                this.IANNPJPEEIJ.Add(key, GStack_e0);
                uVar35 = (uVar35) + (1);
            } while ((uVar1) != (uVar35));
        }
        return;
    }

    public void LoadData_CSV_CHAR_RSC(string NKHOBNCEKHD)
    {
        int key;
        int uVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string pSVar7;
        string pSVar8;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        string pSVar12;
        string pSVar13;
        List<float> this_01;
        List<float> this_02;
        string pSVar14;
        string pSVar15;
        string pSVar16;
        string pSVar17;
        string pSVar18;
        long lVar20;
        int uVar21;
        long uVar22;
        int iVar23;
        CharRscTableStr auStack_e8;

        var this_03 = this.mCharacterResourceTableDictionary;
        this_03.Clear();
        this.JHDDJKKHLIC = 1;
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar22 = 0;
                do
                {
                    lVar20 = this_00.GetLength(1);
                    pSVar7 = this.SafeToString(this_00[uVar22, 0]);
                    key = this.JHDDJKKHLIC;
                    this.JHDDJKKHLIC = (key) + (1);
                    lVar20 = this_00.GetLength(1);
                    pSVar8 = this.SafeToString(this_00[uVar22, 1]);
                    lVar20 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar22, 2]);
                    lVar20 = this_00.GetLength(1);
                    pSVar10 = this.SafeToString(this_00[uVar22, 3]);
                    lVar20 = this_00.GetLength(1);
                    pSVar11 = this.SafeToString(this_00[uVar22, 4]);
                    lVar20 = this_00.GetLength(1);
                    pSVar12 = this.SafeToString(this_00[uVar22, 5]);
                    lVar20 = this_00.GetLength(1);
                    pSVar13 = this.SafeToString(this_00[uVar22, 6]);
                    lVar20 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar22, 7]);
                    this_01 = new();
                    this_02 = new();
                    iVar23 = 0;
                    uVar21 = 0xd;
                    while (true)
                    {
                        lVar20 = this_00.GetLength(1);
                        uVar1 = (uVar21) - (4);
                        iVar5 = int.Parse(this_00[uVar22, uVar21 - 5]);
                        if ((10) < (iVar23))
                        {
                            break;
                        }
                        iVar4 = int.Parse(this_00[uVar22, uVar1]);
                        if (((iVar5) != (100)) && ((iVar4) != (100)))
                        {
                            this_01.Add(iVar5);
                            this_02.Add(iVar4);
                        }
                        iVar23 = (iVar23) + (1);
                        uVar21 = (uVar21) + (2);
                    }
                    pSVar14 = this.SafeToString(this_00[uVar22, uVar1]);
                    lVar20 = this_00.GetLength(1);
                    pSVar15 = this.SafeToString(this_00[uVar22, uVar21 - 3]);
                    lVar20 = this_00.GetLength(1);
                    pSVar16 = this.SafeToString(this_00[uVar22, uVar21 - 2]);
                    lVar20 = this_00.GetLength(1);
                    pSVar17 = this.SafeToString(this_00[uVar22, uVar21 - 1]);
                    lVar20 = this_00.GetLength(1);
                    pSVar18 = this.SafeToString(this_00[uVar22, uVar21]);
                    auStack_e8 = new();
                    auStack_e8.mTableID = key;
                    auStack_e8.mTableIDStr = pSVar7;
                    auStack_e8.mPrefabNameStr = pSVar8;
                    auStack_e8.mAnimatorControllerNameStr = pSVar9;
                    auStack_e8.mSkillAnimatorControllerNameStr = pSVar10;
                    auStack_e8.mPortraitSprite = pSVar11;
                    auStack_e8.mPortraitIngame = pSVar12;
                    auStack_e8.mPortraitDirection = pSVar13;
                    auStack_e8.mShapeXList = this_01;
                    auStack_e8.mShapeYList = this_02;
                    auStack_e8.mIsExist_PreparePatternAttackAnimation = (iVar3) != (0);
                    auStack_e8.mSoundDead = pSVar14;
                    auStack_e8.mSoundHitVoice = pSVar15;
                    auStack_e8.mScale_type = iVar5;
                    auStack_e8.mScreenEffectAppear = pSVar16;
                    auStack_e8.mPortraitCollectionCharStory = pSVar17;
                    auStack_e8.mLegendLoopEffectStr = pSVar18;
                    this.mCharacterResourceTableDictionary.Add(key, auStack_e8);
                    uVar22 = (uVar22) + (1);
                } while ((uVar22) != (uVar2));
            }
        }
        return;
    }

    public void LoadData_CSV_CHAR_SKILL(string NKHOBNCEKHD)
    {
        byte bVar7;
        bool bVar8;
        int uVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        int iVar18;
        int iVar19;
        int iVar20;
        int iVar21;
        int iVar22;
        int iVar23;
        int iVar24;
        int iVar25;
        string[,] this_00;
        string[] plVar26;
        List<SkillTableLevelDataStr> uVar27;
        List<SkillHitInfoStr> pLVar28;
        string pSVar29;
        List<SkillTableLevelDataStr> this_01;
        SkillHitInfoStr GVar30;
        char[] pCVar31;
        string[] pSVar32;
        string pSVar33;
        string pSVar34;
        string pSVar35;
        long uVar37;
        long uVar38;
        long lVar39;
        Dictionary<int, SkillTableStr> pDVar40;
        long uVar41;
        long uVar42;
        int uVar43;
        long uVar44;
        long uVar45;
        List<int> pLVar46;
        SkillTableStr auStack_268;
        SkillTableStr uStack_1d0;
        SkillTableLevelDataStr auStack_f0;

        var this_02 = this.mSkillTableDictionary;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        plVar26 = new string[5];
        if ((this_00) == (null))
        {
            pSVar29 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar29, null);
        }
        else
        {
            uVar9 = this_00.GetLength(0);
            if ((0) < (uVar9))
            {
                uVar44 = 0;
                do
                {
                    lVar39 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar44, 0]);
                    bVar8 = this.mSkillTableDictionary.ContainsKey(iVar10);
                    if (bVar8)
                    {
                        var auStack_f0_1 = this.mSkillTableDictionary[iVar10];
                        bVar7 = auStack_f0_1.mTotalHitValue;
                        uVar38 = auStack_f0_1.mTotalHitValue;
                        uVar27 = auStack_f0_1.mLevelDataList;
                        pLVar28 = new();
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 2]);
                        lVar39 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar44, 0xe]);
                        lVar39 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar44, 0xf]);
                        lVar39 = this_00.GetLength(1);
                        iVar14 = int.Parse(this_00[uVar44, 0x10]);
                        lVar39 = this_00.GetLength(1);
                        iVar15 = int.Parse(this_00[uVar44, 0x11]);
                        lVar39 = this_00.GetLength(1);
                        iVar16 = int.Parse(this_00[uVar44, 0x12]);
                        lVar39 = this_00.GetLength(1);
                        iVar17 = int.Parse(this_00[uVar44, 0x13]);
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x16]);
                        plVar26[0] = pSVar29;
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x17]);
                        plVar26[1] = pSVar29;
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x18]);
                        plVar26[2] = pSVar29;
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x19]);
                        plVar26[3] = pSVar29;
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x1a]);
                        plVar26[4] = pSVar29;
                        if ((bVar7) != (0))
                        {
                            uVar45 = 0;
                            do
                            {
                                GVar30 = new();
                                GVar30.mSpellTableIDList = new();
                                pSVar29 = plVar26[uVar45];
                                pCVar31 = new char[1];
                                pCVar31[0] = ';';
                                pSVar32 = pSVar29.Split(pCVar31);
                                if ((0) < (pSVar32.Length))
                                {
                                    uVar37 = (pSVar32.Length);
                                    uVar41 = 0;
                                    uVar42 = (uVar37) - (1);
                                    while (true)
                                    {
                                        iVar18 = int.Parse(pSVar32[uVar41]);
                                        GVar30.mSpellTableIDList.Add(iVar18);
                                        if ((uVar42) == (uVar41))
                                        {
                                            break;
                                        }
                                        uVar37 = pSVar32.Length;
                                        uVar41 = (uVar41) + (1);
                                    }
                                }
                                pLVar28.Add(GVar30);
                                uVar45 = (uVar45) + (1);
                            } while ((uVar45) != (uVar38));
                        }
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x1b]);
                        bVar8 = string.IsNullOrEmpty(pSVar29);
                        pLVar46 = null;
                        if (!(bVar8))
                        {
                            pCVar31 = new char[1];
                            pCVar31[0] = ';';
                            pSVar32 = pSVar29.Split(pCVar31);
                            uVar38 = pSVar32.Length;
                            if ((uVar38) < (1))
                            {
                                pLVar46 = null;
                            }
                            else
                            {
                                uVar45 = 0;
                                do
                                {
                                    pLVar46 = new();
                                    iVar18 = this.SafeToInt32(pSVar32[uVar45]);
                                    pLVar46.Add(iVar18);
                                    uVar45 = (uVar45) + (1);
                                } while ((uVar38) != (uVar45));
                            }
                        }
                        lVar39 = this_00.GetLength(1);
                        iVar18 = int.Parse(this_00[uVar44, 0x1c]);
                        lVar39 = this_00.GetLength(1);
                        iVar19 = int.Parse(this_00[uVar44, 0x1e]);
                        lVar39 = this_00.GetLength(1);
                        iVar20 = int.Parse(this_00[uVar44, 0x21]);
                        lVar39 = this_00.GetLength(1);
                        iVar21 = int.Parse(this_00[uVar44, 0x25]);
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x27]);
                        lVar39 = this_00.GetLength(1);
                        pSVar33 = this.SafeToString(this_00[uVar44, 0x28]);
                        lVar39 = this_00.GetLength(1);
                        iVar22 = int.Parse(this_00[uVar44, 0x29]);
                        lVar39 = this_00.GetLength(1);
                        iVar23 = int.Parse(this_00[uVar44, 0x2a]);
                        lVar39 = this_00.GetLength(1);
                        iVar24 = int.Parse(this_00[uVar44, 0x2b]);
                        lVar39 = this_00.GetLength(1);
                        iVar25 = int.Parse(this_00[uVar44, 0x2c]);
                        lVar39 = this_00.GetLength(1);
                        auStack_f0 = new();
                        auStack_f0.mTargetCount = iVar16;
                        auStack_f0.mSkillTypeEnum = (ESKILL_TYPE)iVar17;
                        auStack_f0.mActiveRate = iVar13;
                        auStack_f0.mLevel = iVar11;
                        auStack_f0.mRangeTypeEnum = (ESKILL_RANGE_TYPE)iVar14;
                        auStack_f0.mTargetTypeEnum = (ESKILL_TARGET_TYPE)iVar15;
                        auStack_f0.mNextLevelExplanationDescriptionStr = null;
                        auStack_f0.mDescriptionStr = null;
                        auStack_f0.mEvoDescriptionStr = null;
                        auStack_f0.mDesc_evo_val02 = iVar25;
                        auStack_f0.mDesc_evo_val01 = iVar24;
                        auStack_f0.mPowerHitRate = iVar12;
                        auStack_f0.mHitInfoList = pLVar28;
                        auStack_f0.mHitInfo_EvoAddSpell.mSpellTableIDList = pLVar46;
                        auStack_f0.mCoolTime = iVar19;
                        auStack_f0.mDescription = pSVar29;
                        auStack_f0.mEvoDescriptionTableID = pSVar33;
                        auStack_f0.mDesc_val01 = iVar22;
                        auStack_f0.mDesc_val02 = iVar23;
                        auStack_f0.mNextLevelExplanationDescriptionTableID = this_00[uVar44, 0x2d];
                        auStack_f0.mUseLimitCount = iVar20;
                        auStack_f0.mAdditionalCoolTime = iVar18;
                        auStack_f0.mReActRate = iVar21;
                        uVar27.Add(auStack_f0);

                        pDVar40 = this.mSkillTableDictionary;
                        auStack_f0_1.mLevelDataList = uVar27;
                        pDVar40[iVar10] = auStack_f0_1;
                    }
                    else
                    {
                        uStack_1d0 = new();
                        this_01 = new();
                        uStack_1d0.mLevelDataList = this_01;
                        pLVar28 = new();
                        uStack_1d0.mTableID = iVar10;
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mCharNeedGrade = byte.Parse(this_00[uVar44, 1]);
                        lVar39 = this_00.GetLength(1);
                        iVar10 = int.Parse(this_00[uVar44, 2]);
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mMaxLevel = int.Parse(this_00[uVar44, 3]);
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 4]);
                        uStack_1d0.mIsPassive = (iVar11) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 5]);
                        uStack_1d0.mIsLeaderSkill = (iVar11) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 6]);
                        uStack_1d0.mIsLegend = (iVar11) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 7]);
                        uStack_1d0.mLeaderSkillActiveChapterTypeEnum = (ESKILL_CHATER_TYPE)iVar11;
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mChainSkillType = (ECHAIN_SKILL_TYPE)int.Parse(this_00[uVar44, 8]);
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 9]);
                        uStack_1d0.mChainSkillActiveChapterTypeEnum = (ESKILL_CHATER_TYPE)iVar11;
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mObjectBuffType = (OBJECT_BUFF_TYPE)int.Parse(this_00[uVar44, 10]);
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 0xb]);
                        uStack_1d0.mEquimentSkillType = (EEQUIPMENT_SKILLTYPE)iVar11;
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 0xc]);
                        uStack_1d0.mTimingTypeEnum = (ESKILL_TIMING_TYPE)iVar11;
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 0xd]);
                        uStack_1d0.mTermsTypeEnum = (ESKILL_TERMS_TYPE)iVar11;
                        lVar39 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar44, 0xe]);
                        lVar39 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar44, 0xf]);
                        lVar39 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar44, 0x10]);
                        lVar39 = this_00.GetLength(1);
                        iVar14 = int.Parse(this_00[uVar44, 0x11]);
                        lVar39 = this_00.GetLength(1);
                        iVar15 = int.Parse(this_00[uVar44, 0x12]);
                        lVar39 = this_00.GetLength(1);
                        iVar16 = int.Parse(this_00[uVar44, 0x13]);
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mUseAP = byte.Parse(this_00[uVar44, 0x14]);
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mTotalHitValue = byte.Parse(this_00[uVar44, 0x15]);
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x16]);
                        plVar26[0] = pSVar29;
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x17]);
                        plVar26[1] = pSVar29;
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x18]);
                        plVar26[2] = pSVar29;
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x19]);
                        plVar26[3] = pSVar29;
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x1a]);
                        plVar26[4] = pSVar29;
                        if ((uStack_1d0.mTotalHitValue) != (0))
                        {
                            uVar43 = 0;
                            do
                            {
                                GVar30.mSpellTableIDList = new();
                                pSVar29 = plVar26[uVar43];
                                pCVar31 = new char[1];
                                pCVar31[0] = ';';
                                pSVar32 = pSVar29.Split(pCVar31);
                                if ((0) < (pSVar32.Length))
                                {
                                    uVar45 = (pSVar32.Length);
                                    uVar38 = 0;
                                    uVar41 = (uVar45) - (1);
                                    while (true)
                                    {
                                        iVar17 = this.SafeToInt32(pSVar32[uVar38]);
                                        GVar30.mSpellTableIDList.Add(iVar17);
                                        if ((uVar41) == (uVar38))
                                        {
                                            break;
                                        }
                                        uVar45 = pSVar32.Length;
                                        uVar38 = (uVar38) + (1);
                                    }
                                }
                                pLVar28.Add(GVar30);
                                uVar43 = (uVar43) + (1);
                            } while ((uVar43) < (uStack_1d0.mTotalHitValue));
                        }
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x1b]);
                        bVar8 = string.IsNullOrEmpty(pSVar29);
                        pLVar46 = null;
                        if (!(bVar8))
                        {
                            pCVar31 = new char[1];
                            pCVar31[0] = ';';
                            pSVar32 = pSVar29.Split(pCVar31);
                            uVar38 = pSVar32.Length;
                            if ((uVar38) < (1))
                            {
                                pLVar46 = null;
                            }
                            else
                            {
                                uVar45 = 0;
                                do
                                {
                                    pLVar46 = new();
                                    iVar17 = this.SafeToInt32(pSVar32[uVar45]);
                                    pLVar46.Add(iVar17);
                                    uVar45 = (uVar45) + (1);
                                } while (((uVar38)) != (uVar45));
                            }
                        }
                        lVar39 = this_00.GetLength(1);
                        iVar17 = int.Parse(this_00[uVar44, 0x1c]);
                        lVar39 = this_00.GetLength(1);
                        iVar18 = int.Parse(this_00[uVar44, 0x1d]);
                        uStack_1d0.mIsContinuePrepareWaitingCoolSkill = (iVar18) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar18 = int.Parse(this_00[uVar44, 0x1e]);
                        lVar39 = this_00.GetLength(1);
                        iVar19 = int.Parse(this_00[uVar44, 0x1f]);
                        uStack_1d0.mIsFullCoolTime = (iVar19) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar19 = int.Parse(this_00[uVar44, 0x20]);
                        uStack_1d0.mIsFixedCoolTime = (iVar19) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar19 = int.Parse(this_00[uVar44, 0x21]);
                        lVar39 = this_00.GetLength(1);
                        iVar20 = int.Parse(this_00[uVar44, 0x22]);
                        uStack_1d0.mIsHideSkill = (iVar20) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar20 = int.Parse(this_00[uVar44, 0x23]);
                        uStack_1d0.mIsCharacterUseAgain = (iVar20) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar20 = int.Parse(this_00[uVar44, 0x24]);
                        uStack_1d0.mReActTermsTypeEnum = (ESKILL_REACT_TERMS_TYPE)iVar20;
                        lVar39 = this_00.GetLength(1);
                        iVar20 = int.Parse(this_00[uVar44, 0x25]);
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mNameStr = this.SafeToString(this_00[uVar44, 0x26]);
                        lVar39 = this_00.GetLength(1);
                        pSVar29 = this.SafeToString(this_00[uVar44, 0x27]);
                        lVar39 = this_00.GetLength(1);
                        pSVar33 = this.SafeToString(this_00[uVar44, 0x28]);
                        lVar39 = this_00.GetLength(1);
                        iVar21 = int.Parse(this_00[uVar44, 0x29]);
                        lVar39 = this_00.GetLength(1);
                        iVar22 = int.Parse(this_00[uVar44, 0x2a]);
                        lVar39 = this_00.GetLength(1);
                        iVar23 = int.Parse(this_00[uVar44, 0x2b]);
                        lVar39 = this_00.GetLength(1);
                        iVar24 = int.Parse(this_00[uVar44, 0x2c]);
                        lVar39 = this_00.GetLength(1);
                        pSVar34 = this.SafeToString(this_00[uVar44, 0x2d]);
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mEvoMessageStr = this.SafeToString(this_00[uVar44, 0x2e]);
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mResourceTableIDStr = this.SafeToString(this_00[uVar44, 0x2f]);
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mActiveSkillAnimStateStr = this.SafeToString(this_00[uVar44, 0x30]);
                        lVar39 = this_00.GetLength(1);
                        uStack_1d0.mPowerHitSkillReadyAnimStateStr = this.SafeToString(this_00[uVar44, 0x31]);
                        lVar39 = this_00.GetLength(1);
                        pSVar35 = this.SafeToString(this_00[uVar44, 0x32]);
                        lVar39 = this_00.GetLength(1);
                        iVar25 = int.Parse(this_00[uVar44, 0x33]);
                        uStack_1d0.mIsUsingBlockedMez = (iVar25) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar25 = int.Parse(this_00[uVar44, 0x34]);
                        uStack_1d0.mIsDontMoveKillEnemy = (iVar25) != (0);
                        lVar39 = this_00.GetLength(1);
                        iVar25 = int.Parse(this_00[uVar44, 0x35]);
                        uStack_1d0.mIsAllPartyMemberCoop = (iVar25) != (0);

                        auStack_f0 = new();
                        auStack_f0.mTargetCount = iVar15;
                        auStack_f0.mSkillTypeEnum = (ESKILL_TYPE)iVar16;
                        auStack_f0.mActiveRate = iVar12;
                        auStack_f0.mLevel = iVar10;
                        auStack_f0.mRangeTypeEnum = (ESKILL_RANGE_TYPE)iVar13;
                        auStack_f0.mTargetTypeEnum = (ESKILL_TARGET_TYPE)iVar14;
                        auStack_f0.mNextLevelExplanationDescriptionStr = null;
                        auStack_f0.mDescriptionStr = null;
                        auStack_f0.mEvoDescriptionStr = null;
                        auStack_f0.mDesc_evo_val02 = iVar24;
                        auStack_f0.mDesc_evo_val01 = iVar23;
                        auStack_f0.mPowerHitRate = iVar11;
                        auStack_f0.mHitInfoList = pLVar28;
                        auStack_f0.mHitInfo_EvoAddSpell.mSpellTableIDList = pLVar46;
                        auStack_f0.mCoolTime = iVar18;
                        auStack_f0.mDescription = pSVar29;
                        auStack_f0.mEvoDescriptionTableID = pSVar33;
                        auStack_f0.mDesc_val01 = iVar21;
                        auStack_f0.mDesc_val02 = iVar22;
                        auStack_f0.mNextLevelExplanationDescriptionTableID = pSVar34;
                        auStack_f0.mUseLimitCount = iVar19;
                        auStack_f0.mAdditionalCoolTime = iVar17;
                        auStack_f0.mReActRate = iVar20;
                        uStack_1d0.mLevelDataList.Add(auStack_f0);
                        uStack_1d0._mIconSprite_k__BackingField = pSVar35;
                        iVar10 = uStack_1d0.mTableID;
                        pDVar40 = this.mSkillTableDictionary;
                        auStack_268 = uStack_1d0;
                        var auStack_f0_1 = auStack_268;
                        pDVar40.Add(iVar10, auStack_f0_1);
                    }
                    uVar44 = (uVar44) + (1);
                } while ((uVar44) != (uVar9));
            }
        }
        return;
    }

    EDIRECTION[] DAT_03569250 = { EDIRECTION.DIRECTION_FREE, EDIRECTION.DIRECTION_UP, EDIRECTION.DIRECTION_DOWN, EDIRECTION.DIRECTION_LEFT, EDIRECTION.DIRECTION_RIGHT };

    public void LoadData_CSV_CHAR_SKILL_RSC(string NKHOBNCEKHD)
    {
        int key;
        int uVar1;
        int iVar2;
        int iVar3;
        int uVar4;
        string[,] this_00;
        List<string> this_01;
        List<string> this_02;
        string pSVar6;
        string pSVar7;
        string pSVar8;
        string pDVar9;
        string pSVar10;
        long lVar11;
        long uVar12;
        long uVar13;
        long uVar14;
        EDIRECTION iVar15;
        float fVar16;
        GameDefine.SkillResourceTableStr iStack_b8;

        var this_03 = this.mSkillResourceTableDictionary;
        this_03.Clear();
        this.ALJBDIOAOCH = 1;
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar6 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar6, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar14 = 0;
            do
            {
                this_01 = new();
                this_02 = new();
                lVar11 = this_00.GetLength(1);
                pSVar6 = this.SafeToString(this_00[uVar14, 0]);
                key = this.ALJBDIOAOCH;
                this.ALJBDIOAOCH = (key) + (1);
                lVar11 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar14, 1]);
                lVar11 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar14, 2]);
                lVar11 = this_00.GetLength(1);
                fVar16 = float.Parse(this_00[uVar14, 3], NumberStyles.Any, CultureInfo.InvariantCulture);
                lVar11 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar14, 4]);
                lVar11 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar14, 5]);
                lVar11 = this_00.GetLength(1);
                uVar4 = int.Parse(this_00[uVar14, 6]);
                if (((uVar4) & (0xff)) < (5))
                {
                    iVar15 = DAT_03569250[uVar4];
                }
                else
                {
                    iVar15 = EDIRECTION.DIRECTION_UP;
                }
                uVar12 = 7;
                do
                {
                    uVar13 = this_00.GetLength(1);
                    lVar11 = (uVar12) + ((uVar14) * (uVar13));
                    pDVar9 = this.SafeToString(this_00[uVar14, uVar12]);
                    uVar12 = (uVar12) + (1);
                    this_01.Add(pDVar9);
                } while ((uVar12) != (0xc));
                do
                {
                    uVar13 = this_00.GetLength(1);
                    lVar11 = (uVar12) + ((uVar14) * (uVar13));
                    pDVar9 = this.SafeToString(this_00[uVar14, uVar12]);
                    uVar12 = (uVar12) + (1);
                    this_02.Add(pDVar9);
                } while ((uVar12) != (0x11));
                lVar11 = this_00.GetLength(1);
                pSVar10 = this.SafeToString(this_00[uVar14, 0x11]);
                iStack_b8 = new();
                iStack_b8.mSkillReachTypeEnum = (ESKILL_REACH_TYPE)iVar2;
                iStack_b8.mDamageApplyTypeEnum = (ESKILL_DAMAGE_TYPE)iVar3;
                iStack_b8.mTableID = key;
                iStack_b8.mTableIDStr = pSVar6;
                iStack_b8.mAttackEffectDataNameStr = pSVar7;
                iStack_b8.mScreenEffectDataNameStr = pSVar8;
                iStack_b8.mHitDamageDataNameStrList = this_01;
                iStack_b8.mProjectileDataNameStrList = this_02;
                iStack_b8.mFixDirectionTypeEnum = iVar15;
                iStack_b8.mDamageDelay = fVar16;
                iStack_b8.mBossSkillSound = pSVar10;
                this.mSkillResourceTableDictionary.Add(key, iStack_b8);
                uVar14 = (uVar14) + (1);
            } while ((uVar14) != (uVar1));
        }
        return;
    }

    public void LoadData_CSV_CHAR_SPELL(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        string[,] this_00;
        string pSVar5;
        long lVar7;
        Dictionary<int, SpellTableStr> this_02;
        long uVar8;
        GameDefine.SpellTableStr auStack_138;
        GameDefine.SpellTableStr uStack_f0;
        GameDefine.SpellTableStr GStack_a8;

        var this_01 = this.mSpellTableDictionary;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar5 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar5, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar8 = 0;
                do
                {
                    uStack_f0 = new();
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mTableID = int.Parse(this_00[uVar8, 0]);
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mTermsTypeValue = int.Parse(this_00[uVar8, 1]);
                    iVar3 = uStack_f0.mTermsTypeValue;
                    if ((99999) < (uStack_f0.mTermsTypeValue))
                    {
                        iVar3 = 0x26;
                    }
                    uStack_f0.mTermsTypeEnum = (ESPELL_TERMS_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mActiveRate = byte.Parse(this_00[uVar8, 2]);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 3]);
                    uStack_f0.mTargetGroupEnum = (ESPELL_TARGET_GROUP_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 4]);
                    uStack_f0.mTargetTypeEnum = (ESPELL_TARGET_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mTargetCount = byte.Parse(this_00[uVar8, 5]);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 6]);
                    uStack_f0.mFunctionTypeEnum = (ESPELL_FUNCTION_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 7]);
                    uStack_f0.mCategoryTypeEnum01 = (ESPELL_CATEGORY_TYPE_01)iVar3;
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 8]);
                    uStack_f0.mCategoryTypeEnum02 = (ESPELL_CATEGORY_TYPE_02)iVar3;
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 9]);
                    uStack_f0.mEquipmentSkillTypeEnum = (EEQUIPMENT_SKILLTYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 10]);
                    uStack_f0.mTypeEnum = (ESPELL_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mCheckSpellValue = short.Parse(this_00[uVar8, 0xb]);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0xc]);
                    uStack_f0.mBaseValue01Enum = (ESPELL_BASE_VALUE_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0xd]);
                    uStack_f0.mBaseValue02Enum = (ESPELL_BASE_VALUE_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mChangeValue01 = int.Parse(this_00[uVar8, 0xe]);
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mChangeValue02 = int.Parse(this_00[uVar8, 0xf]);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0x10]);
                    uStack_f0.mRemoveTypeEnum = (ESPELL_REMOVE_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mKeepTurn = byte.Parse(this_00[uVar8, 0x11]);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0x12]);
                    uStack_f0.mIsCanResistance = (iVar3) != (0);
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mResistancePriority = byte.Parse(this_00[uVar8, 0x13]);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0x14]);
                    uStack_f0.mIsCanResistanceBoss = (iVar3) != (0);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0x15]);
                    uStack_f0.mIsCanResistanceGimmick = (iVar3) != (0);
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mMaxOverlayCount = byte.Parse(this_00[uVar8, 0x16]);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0x17]);
                    uStack_f0.mTextShowTypeEnum_WhenApplySpell = (ESPELL_TEXT_SHOW_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0x18]);
                    uStack_f0.mTextShowTypeEnum_WhenDamageState = (ESPELL_TEXT_SHOW_TYPE)iVar3;
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mSpellExplanationInDescriptionTableStr = this.SafeToString(this_00[uVar8, 0x19]);
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mResourceTableID = short.Parse(this_00[uVar8, 0x1a]);
                    lVar7 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar8, 0x1b]);
                    uStack_f0.mIsOverlapApply = (iVar3) != (0);
                    lVar7 = this_00.GetLength(1);
                    uStack_f0.mApplyLimitGroup = int.Parse(this_00[uVar8, 0x1c]);
                    bVar1 = this.mSpellTableDictionary.ContainsKey(uStack_f0.mTableID);
                    if (bVar1)
                    {
                        pSVar5 = uStack_f0.mTableID.ToString();
                        pSVar5 = string.Concat("Already added char skill table to list: ", pSVar5);
                        LogClass.DebugLogWarning(pSVar5, null);
                    }
                    iVar3 = uStack_f0.mTableID;
                    this_02 = this.mSpellTableDictionary;
                    auStack_138 = uStack_f0;
                    GStack_a8 = auStack_138;
                    this_02.Add(iVar3, GStack_a8);
                    uVar8 = (uVar8) + (1);
                } while ((uVar2) != (uVar8));
            }
        }
        return;
    }

    public void LoadData_CSV_CHAR_SPELL_RSC(string NKHOBNCEKHD)
    {
        short iVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string pSVar7;
        string pSVar8;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        string pSVar12;
        string pSVar13;
        string pSVar14;
        long lVar15;
        Dictionary<int, SpellResourceTableStr> this_02;
        long uVar16;
        SpellResourceTableStr auStack_c8;

        var this_01 = this.mSpellResourceTableDictionary;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar16 = 0;
                do
                {
                    lVar15 = this_00.GetLength(1);
                    iVar1 = short.Parse(this_00[uVar16, 0]);
                    lVar15 = this_00.GetLength(1);
                    pSVar7 = this.SafeToString(this_00[uVar16, 1]);
                    lVar15 = this_00.GetLength(1);
                    pSVar8 = this.SafeToString(this_00[uVar16, 2]);
                    lVar15 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar16, 3]);
                    lVar15 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar16, 4]);
                    lVar15 = this_00.GetLength(1);
                    pSVar10 = this.SafeToString(this_00[uVar16, 5]);
                    lVar15 = this_00.GetLength(1);
                    pSVar11 = this.SafeToString(this_00[uVar16, 6]);
                    lVar15 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar16, 7]);
                    lVar15 = this_00.GetLength(1);
                    pSVar12 = this.SafeToString(this_00[uVar16, 8]);
                    lVar15 = this_00.GetLength(1);
                    pSVar13 = this.SafeToString(this_00[uVar16, 9]);
                    lVar15 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar16, 10]);
                    lVar15 = this_00.GetLength(1);
                    pSVar14 = this.SafeToString(this_00[uVar16, 0xb]);
                    this_02 = this.mSpellResourceTableDictionary;
                    auStack_c8 = new();
                    auStack_c8.mAnimationTypeEnum = (ESPELL_ANIMATION_TYPE)iVar5;
                    auStack_c8.mTableID = iVar1;
                    auStack_c8.mIconRsc = pSVar7;
                    auStack_c8.mSubIconRsc = pSVar8;
                    auStack_c8.mSubIconPriority = iVar3;
                    auStack_c8.mSpecial_effect = pSVar9;
                    auStack_c8.mOnceEffectStr = pSVar10;
                    auStack_c8.mKeepEffectStr = pSVar11;
                    auStack_c8.mKeepEffectAttachTypeEnum = (EREMAIN_EFFECT_ATTACH_TYPE)iVar4;
                    auStack_c8.mDestroyEffectStr = pSVar12;
                    auStack_c8.mDamageEffectStr = pSVar13;
                    auStack_c8.mBuffTileEffectStr = pSVar14;
                    this_02.Add(iVar1, auStack_c8);
                    uVar16 = (uVar16) + (1);
                } while ((uVar2) != (uVar16));
            }
        }
        return;
    }

    public void LoadData_CSV_CHAR_STAT(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        string[,] this_00;
        string message;
        long lVar4;
        long uVar5;
        ObscuredInt OVar6;
        ObscuredInt OVar7;
        ObscuredInt OVar8;
        ObscuredInt OVar9;
        ObscuredInt OVar10;
        ObscuredInt OVar11;
        ObscuredInt OVar12;
        ObscuredInt OVar13;
        GameDefine.CharacterStatTableStr auStack_100;

        var this_01 = this.HMBFGEPHNBN;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar5 = 0;
                do
                {
                    lVar4 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar5, 0]);
                    lVar4 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar5, 1]);
                    OVar6 = (iVar2);
                    lVar4 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar5, 2]);
                    OVar7 = (iVar2);
                    lVar4 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar5, 3]);
                    OVar8 = (iVar2);
                    lVar4 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar5, 4]);
                    OVar9 = (iVar2);
                    lVar4 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar5, 5]);
                    OVar10 = (iVar2);
                    lVar4 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar5, 6]);
                    OVar11 = (iVar2);
                    lVar4 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar5, 7]);
                    OVar12 = (iVar2);
                    lVar4 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar5, 8]);
                    OVar13 = (iVar2);
                    auStack_100.mStatTableInfo.mCriticalDefenseRate = 0;
                    auStack_100.mStatTableInfo.mCriticalDamageDecreaseRate = 0;
                    auStack_100.mStatTableInfo.mSpellHitRate = OVar12;
                    auStack_100.mStatTableInfo.mSpellResistanceRate = OVar13;
                    auStack_100.mStatTableInfo.mCriticalDamageRate = OVar11;
                    auStack_100.mStatTableInfo.mAttackValue = OVar6;
                    auStack_100.mStatTableInfo.mDefenseValue = OVar7;
                    auStack_100.mStatTableInfo.mCoopAttackValue = OVar8;
                    auStack_100.mStatTableInfo.mHPValue = OVar9;
                    auStack_100.mStatTableInfo.mCriticalRate = OVar10;
                    this.HMBFGEPHNBN.Add(key, auStack_100);
                    uVar5 = (uVar5) + (1);
                } while ((uVar1) != (uVar5));
            }
        }
        return;
    }

    public void LoadData_CSV_COMMON_CHAT_URL(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        COMMON_CHAT_REQ_PACKET key;
        ServerType NVar3;
        string[,] this_00;
        long lVar6;
        string pSVar7;
        string value;
        Dictionary<COMMON_CHAT_REQ_PACKET, string> this_02;
        long uVar8;

        var this_01 = this.GIIJJNLAJNK;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar8 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                key = (COMMON_CHAT_REQ_PACKET)int.Parse(this_00[uVar8, 0]);
                pSVar7 = this_00[uVar8, 1];
                value = this_00[uVar8, 2];
                NVar3 = EditorGameOption.ServerType;
                bVar1 = this.GIIJJNLAJNK.ContainsKey(key);
                this_02 = this.GIIJJNLAJNK;
                if ((NVar3) == (NetworkManager.ServerType.SERVICE))
                {
                    if (!(bVar1))
                    {
                        this_02.Add(key, value);
                    } else
                    {
                        this_02[key] = value;
                    }
                }
                else
                {
                    value = pSVar7;
                    if (bVar1)
                    {
                        this_02[key] = value;
                    } else
                    {
                        this_02.Add(key, value);
                    }
                }
                uVar8 = (uVar8) + (1);
            } while ((uVar2) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_CHEAT(string NKHOBNCEKHD)
    {
        return;
    }

    public void LoadData_CSV_COLLECTION(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        string pSVar8;
        int[] pIVar9;
        int uVar10;
        long lVar11;
        long uVar12;
        CollectionStoryStr auStack_80;

        var this_01 = this.CNPMFPOFOOB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar8 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar8, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar12 = 0;
            do
            {
                lVar11 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar12, 0]);
                lVar11 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar12, 1]);
                lVar11 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar12, 2]);
                lVar11 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar12, 3]);
                lVar11 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar12, 4]);
                lVar11 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar12, 5]);
                pIVar9 = new int[4];
                uVar10 = pIVar9.Length;
                pIVar9[0] = iVar3;
                pIVar9[1] = iVar4;
                pIVar9[2] = iVar5;
                pIVar9[3] = iVar6;
                lVar11 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar12, 6]);
                lVar11 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar12, 7]);
                auStack_80 = new();
                auStack_80.mId = iVar2;
                auStack_80.mTitle = pSVar8;
                auStack_80.mCharGroupIds = pIVar9;
                auStack_80.mScenarioId = iVar3;
                auStack_80.mRewardId = iVar4;
                this.CNPMFPOFOOB.Add(auStack_80);
                uVar12 = (uVar12) + (1);
            } while ((uVar1) != (uVar12));
        }
        return;
    }

    public void LoadData_CSV_COLLECTION_EFFECT(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        ECHARACTER_STAT_TYPE key;
        ECHARACTER_STAT_TYPE key_00;
        int item;
        int item_00;
        int item_01;
        int item_02;
        int item_03;
        string[,] this_00;
        List<int> this_01;
        Dictionary<ECHARACTER_STAT_TYPE, CollectionEffectTableDataStr> pDVar4;
        string message;
        long lVar5;
        long uVar6;
        GameDefine.CollectionEffectTableDataStr auStack_88;

        var this_02 = this.GHBOCJDALDD;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar6 = 0;
            do
            {
                lVar5 = this_00.GetLength(1);
                key = (ECHARACTER_STAT_TYPE)int.Parse(this_00[uVar6, 0]);
                lVar5 = this_00.GetLength(1);
                key_00 = (ECHARACTER_STAT_TYPE)int.Parse(this_00[uVar6, 1]);
                lVar5 = this_00.GetLength(1);
                item = int.Parse(this_00[uVar6, 2]);
                lVar5 = this_00.GetLength(1);
                item_00 = int.Parse(this_00[uVar6, 3]);
                lVar5 = this_00.GetLength(1);
                item_01 = int.Parse(this_00[uVar6, 4]);
                lVar5 = this_00.GetLength(1);
                item_02 = int.Parse(this_00[uVar6, 5]);
                lVar5 = this_00.GetLength(1);
                item_03 = int.Parse(this_00[uVar6, 6]);
                this_01 = new();
                this_01.Add(item);
                this_01.Add(item_00);
                this_01.Add(item_01);
                this_01.Add(item_02);
                this_01.Add(item_03);
                bVar1 = this.GHBOCJDALDD.ContainsKey(key);
                if (bVar1)
                {
                    pDVar4 = this.GHBOCJDALDD[key];
                    bVar1 = pDVar4.ContainsKey(key_00);
                    if (bVar1)
                    {
                        LogClass.DebugLogError("Already added a collection effect for a key.", null);
                    }
                    else
                    {
                        pDVar4 = this.GHBOCJDALDD[key];
                        auStack_88 = new();
                        auStack_88.mCharacterStatType = (int)key;
                        auStack_88.mStat = (int)key_00;
                        auStack_88.mValue1 = item;
                        auStack_88.mValue2 = item_00;
                        auStack_88.mValue3 = item_01;
                        auStack_88.mValue4 = item_02;
                        auStack_88.mValue5 = item_03;
                        auStack_88.mValueList = this_01;
                        pDVar4.Add(key_00, auStack_88);
                    }
                }
                else
                {
                    pDVar4 = new();
                    auStack_88 = new();
                    auStack_88.mCharacterStatType = (int)key;
                    auStack_88.mStat = (int)key_00;
                    auStack_88.mValue1 = item;
                    auStack_88.mValue2 = item_00;
                    auStack_88.mValue3 = item_01;
                    auStack_88.mValue4 = item_02;
                    auStack_88.mValue5 = item_03;
                    auStack_88.mValueList = this_01;
                    pDVar4.Add(key_00, auStack_88);
                    this.GHBOCJDALDD.Add(key, pDVar4);
                }
                uVar6 = (uVar6) + (1);
            } while ((uVar2) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_COMBAT_POWER(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        string[,] this_00;
        string message;
        long lVar5;
        long uVar6;
        GameDefine.CombatPowerTable value;

        var this_01 = this.POLIBIOBAMG;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                lVar5 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar6, 0]);
                lVar5 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar6, 1]);
                lVar5 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar6, 2]);
                value = new();
                value.mValue_1 = iVar2;
                value.mId = key;
                value.mValue_2 = iVar3;
                this.POLIBIOBAMG.Add(key, value);
                uVar6 = (uVar6) + (1);
            } while ((uVar1) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_COMBINATION(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        string[,] this_00;
        List<CombinationTableDataStr> pLVar11;
        string message;
        long lVar12;
        long uVar13;
        CombinationTableDataStr GStack_80;

        var this_01 = this.DDDFONBGBMD;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar13 = 0;
            do
            {
                lVar12 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar13, 0]);
                lVar12 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar13, 1]);
                lVar12 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar13, 2]);
                lVar12 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar13, 3]);
                lVar12 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar13, 4]);
                lVar12 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar13, 5]);
                lVar12 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar13, 6]);
                lVar12 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar13, 7]);
                bVar1 = this.DDDFONBGBMD.ContainsKey(key);
                if (bVar1)
                {
                    pLVar11 = this.DDDFONBGBMD[key];
                    GStack_80 = new();
                    GStack_80.mID = key;
                    GStack_80.mRangeType = iVar3;
                    GStack_80.mCharID = iVar4;
                    GStack_80.mBornGradeID = iVar5;
                    GStack_80.mRequiredGrade = iVar6;
                    GStack_80.mRequiredLevel = iVar7;
                    GStack_80.mPrice = iVar8;
                    GStack_80.mRewardCharID = iVar9;
                    pLVar11.Add(GStack_80);
                }
                else
                {
                    pLVar11 = new();
                    GStack_80 = new();
                    GStack_80.mID = key;
                    GStack_80.mRangeType = iVar3;
                    GStack_80.mCharID = iVar4;
                    GStack_80.mBornGradeID = iVar5;
                    GStack_80.mRequiredGrade = iVar6;
                    GStack_80.mRequiredLevel = iVar7;
                    GStack_80.mPrice = iVar8;
                    GStack_80.mRewardCharID = iVar9;
                    pLVar11.Add(GStack_80);
                    this.DDDFONBGBMD.Add(key, pLVar11);
                }
                uVar13 = (uVar13) + (1);
            } while ((uVar2) != (uVar13));
        }
        return;
    }

    public void LoadData_CSV_COMBINATION_CHAR_LIST(string NKHOBNCEKHD)
    {
        CombinationCharListTableDataStr item;
        CombinationCharListTableDataStr item_00;
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        string[,] this_00;
        List<CombinationCharListTableDataStr> pLVar5;
        string message;
        long lVar6;
        long uVar7;

        var this_01 = this.GNGANGNKLDP;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar7, 0]);
                lVar6 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar7, 1]);
                bVar1 = this.GNGANGNKLDP.ContainsKey(key);
                if (bVar1)
                {
                    pLVar5 = this.GNGANGNKLDP[key];
                    item = new();
                    item.mCharID = iVar3;
                    item.mID = key;
                    pLVar5.Add(item);
                }
                else
                {
                    pLVar5 = new();
                    item_00 = new();
                    item_00.mCharID = iVar3;
                    item_00.mID = key;
                    pLVar5.Add(item_00);
                    this.GNGANGNKLDP.Add(key, pLVar5);
                }
                uVar7 = (uVar7) + (1);
            } while ((uVar2) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_COMBINATION_GRADE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        string[,] this_00;
        List<CombinationGradeTableDataStr> pLVar6;
        string message;
        long lVar7;
        long uVar8;
        CombinationGradeTableDataStr item;
        CombinationGradeTableDataStr item_00;

        var this_01 = this.CNMNDABIOJK;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar8, 2]);
                bVar1 = this.CNMNDABIOJK.ContainsKey(key);
                if (bVar1)
                {
                    pLVar6 = this.CNMNDABIOJK[key];
                    item = new();
                    item.mBornGrade = iVar3;
                    item.mID = key;
                    item.mCount = iVar4;
                    pLVar6.Add(item);
                }
                else
                {
                    pLVar6 = new();
                    item_00 = new();
                    item_00.mBornGrade = iVar3;
                    item_00.mID = key;
                    item_00.mCount = iVar4;
                    pLVar6.Add(item_00);
                    this.CNMNDABIOJK.Add(key, pLVar6);
                }
                uVar8 = (uVar8) + (1);
            } while ((uVar2) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_COMBINATION_LEVEL(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        string[,] this_00;
        List<CombinationGradeTableDataStr> pLVar6;
        string message;
        long lVar7;
        long uVar8;
        CombinationGradeTableDataStr item;
        CombinationGradeTableDataStr item_00;

        var this_01 = this.LFHFMPINGMD;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar8, 2]);
                bVar1 = this.LFHFMPINGMD.ContainsKey(key);
                if (bVar1)
                {
                    pLVar6 = this.LFHFMPINGMD[key];
                    item = new();
                    item.mBornGrade = iVar3;
                    item.mID = key;
                    item.mCount = iVar4;
                    pLVar6.Add(item);
                }
                else
                {
                    pLVar6 = new();
                    item_00 = new();
                    item_00.mBornGrade = iVar3;
                    item_00.mID = key;
                    item_00.mCount = iVar4;
                    pLVar6.Add(item_00);
                    this.LFHFMPINGMD.Add(key, pLVar6);
                }
                uVar8 = (uVar8) + (1);
            } while ((uVar2) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_COMMON_RSC(string NKHOBNCEKHD)
    {
        int uVar1;
        string[,] this_00;
        string pSVar3;
        string[] pSVar4;
        string pSVar5;
        int pMVar6;
        int iVar7;
        Dictionary<string, int> JGEAJBMIFCG;
        long lVar9;
        string pSVar10;
        string pSVar11;
        long uVar12;
        GameDefine.CommonRscStr GStack_80;

        this.KNEBPFLHHMC.Clear();
        this.DKKAOCDEGFJ.Clear();
        GStack_80 = new();
        this.KNEBPFLHHMC.Add(this.CFEENANLAJO, GStack_80);
        this.DKKAOCDEGFJ.Add("0", this.CFEENANLAJO);
        iVar7 = (this.CFEENANLAJO) + (1);
        this.CFEENANLAJO = iVar7;
        GStack_80 = new();
        this.KNEBPFLHHMC.Add(iVar7, GStack_80);
        var pTVar8 = this.DKKAOCDEGFJ;
        pTVar8.Add("none", this.CFEENANLAJO);
        this.CFEENANLAJO = (this.CFEENANLAJO) + (1);
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar3 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar3, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar12 = 0;
                do
                {
                    lVar9 = this_00.GetLength(1);
                    pSVar3 = this.SafeToString(this_00[uVar12, 0]);
                    pSVar10 = String.Empty;
                    lVar9 = this_00.GetLength(1);
                    var pTVar8_1 = this.SafeToString(this_00[uVar12, 1]);
                    pSVar4 = SafeToSplit(pTVar8_1, '#', -(1));
                    pSVar11 = pSVar10;
                    if ((pSVar4) != (null))
                    {
                        iVar7 = pSVar4.Length;
                        if ((0) < (iVar7))
                        {
                            pSVar11 = pSVar4[0];
                        }
                        if ((1) < (iVar7))
                        {
                            pSVar10 = pSVar4[1];
                        }
                    }
                    lVar9 = this_00.GetLength(1);
                    pSVar5 = this.SafeToString(this_00[uVar12, 2]);
                    GStack_80.mId = pSVar3;
                    GStack_80.mRsc1 = pSVar11;
                    GStack_80.mRsc1_Sprite = pSVar10;
                    GStack_80.mRscInfoStr = pSVar5;
                    this.KNEBPFLHHMC.Add(this.CFEENANLAJO, GStack_80);
                    pMVar6 = this.CFEENANLAJO;
                    this.DKKAOCDEGFJ.Add(pSVar3, this.CFEENANLAJO);
                    uVar12 = (uVar12) + (1);
                    this.CFEENANLAJO = (this.CFEENANLAJO) + (1);
                } while ((uVar1) != (uVar12));
            }
            JGEAJBMIFCG = this.DKKAOCDEGFJ;
            CommonRscEnumData.SetData(JGEAJBMIFCG);
        }
        return;
    }

    public void LoadData_CSV_CONTENTS_DOWNLOAD_RSC(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        string[,] this_00;
        string message;
        long lVar5;
        long uVar6;
        ContentsDownloadRsc auStack_c8;

        var this_01 = this.HEAMFBJCGOE;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, true);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                lVar5 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar6, 0]);
                auStack_c8 = new();
                auStack_c8.mId = iVar2;
                auStack_c8.mGuide_txt = this_00[uVar6, 1];
                auStack_c8.mGuide_rsc = this_00[uVar6, 2];
                auStack_c8.mEng = this_00[uVar6, 3];
                auStack_c8.mFrn = this_00[uVar6, 4];
                auStack_c8.mGer = this_00[uVar6, 5];
                auStack_c8.mZhcn = this_00[uVar6, 7];
                auStack_c8.mZhtw = this_00[uVar6, 8];
                auStack_c8.mJpn = this_00[uVar6, 6];
                auStack_c8.mRus = this_00[uVar6, 9];
                auStack_c8.mEsp = this_00[uVar6, 10];
                auStack_c8.mPrt = this_00[uVar6, 0xb];
                auStack_c8.mTha = this_00[uVar6, 0xc];
                this.HEAMFBJCGOE.Add(auStack_c8);
                uVar6 = (uVar6) + (1);
            } while ((uVar1) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_CRONUSTOWER(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        string[,] this_00;
        int[] pIVar12;
        string message;
        int uVar13;
        long lVar14;
        long uVar15;
        CronustowerStr auStack_90;

        var this_01 = this.KGBJKFBFDKJ;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar15 = 0;
            do
            {
                lVar14 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar15, 0]);
                lVar14 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar15, 1]);
                lVar14 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar15, 2]);
                lVar14 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar15, 3]);
                lVar14 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar15, 4]);
                lVar14 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar15, 5]);
                lVar14 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar15, 6]);
                lVar14 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar15, 7]);
                pIVar12 = new int[2];
                uVar13 = pIVar12.Length;
                pIVar12[0] = iVar8;
                pIVar12[1] = iVar9;
                lVar14 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar15, 8]);
                lVar14 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar15, 9]);
                lVar14 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar15, 10]);
                auStack_90 = new();
                auStack_90.mId = iVar2;
                auStack_90.mSeason = iVar3;
                auStack_90.mGrade = iVar4;
                auStack_90.mIsHidden = iVar5;
                auStack_90.mFloor = iVar6;
                auStack_90.mOnceReward = iVar7;
                auStack_90.mHiddenMissionStage = pIVar12;
                auStack_90.mHiddenStageId = iVar8;
                auStack_90.mHiddenOpenStageId = iVar9;
                auStack_90.mUIType = iVar10;
                this.KGBJKFBFDKJ.Add(auStack_90);
                uVar15 = (uVar15) + (1);
            } while ((uVar1) != (uVar15));
        }
        return;
    }

    public void LoadData_CSV_DEFAULT_LEGENDARY_LIST(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        List<DefaultLegendaryListStr> this_01;
        long lVar8;
        long uVar9;
        string pSVar10;
        DefaultLegendaryListStr auStack_80;

        var this_02 = this.KKKJNGPCBGI;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar10 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar10, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        this_01 = new();
        this.OGBIANOPNHJ = this_01;
        if ((0) < (uVar1))
        {
            uVar9 = 0;
            do
            {
                lVar8 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar9, 0]);
                pSVar10 = this_00[uVar9, 1];
                iVar2 = int.Parse(this_00[uVar9, 2]);
                lVar8 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar9, 3]);
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar9, 4]);
                lVar8 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar9, 5]);
                if ((0) < (iVar5))
                {
                    auStack_80 = new();
                    auStack_80.mCharGroup = key;
                    auStack_80.mCharIDList = pSVar10;
                    auStack_80.mInitialValue = iVar2;
                    auStack_80.mEventValue = iVar3;
                    auStack_80.mEventStartDate = iVar4;
                    auStack_80.mEventEndDate = iVar5;
                    this.OGBIANOPNHJ.Add(auStack_80);
                }
                auStack_80 = new();
                auStack_80.mCharGroup = key;
                auStack_80.mCharIDList = pSVar10;
                auStack_80.mInitialValue = iVar2;
                auStack_80.mEventValue = iVar3;
                auStack_80.mEventStartDate = iVar4;
                auStack_80.mEventEndDate = iVar5;
                this.KKKJNGPCBGI.Add(key, auStack_80);
                uVar9 = (uVar9) + (1);
            } while ((uVar1) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_DEFEATED_GUIDE(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        string[,] this_00;
        string pSVar12;
        string pSVar13;
        long lVar14;
        long uVar15;
        DefeatedGuide auStack_98;

        var this_01 = this.PMOJELIJNPO;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar12 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar12, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar15 = 0;
            do
            {
                lVar14 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar15, 0]);
                lVar14 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar15, 1]);
                lVar14 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar15, 2]);
                lVar14 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar15, 3]);
                lVar14 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar15, 4]);
                lVar14 = this_00.GetLength(1);
                pSVar12 = this.SafeToString(this_00[uVar15, 5]);
                lVar14 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar15, 6]);
                lVar14 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar15, 7]);
                lVar14 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar15, 8]);
                lVar14 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar15, 9]);
                lVar14 = this_00.GetLength(1);
                pSVar13 = this.SafeToString(this_00[uVar15, 10]);
                auStack_98 = new();
                auStack_98.mId = iVar2;
                auStack_98.mStage_condition = iVar3;
                auStack_98.mWinnable = iVar4;
                auStack_98.mExclusion = iVar5;
                auStack_98.mHelp_id = iVar6;
                auStack_98.mDescritionId = pSVar12;
                auStack_98.mExclusionValue = iVar7;
                auStack_98.mGotoType = iVar8;
                auStack_98.mGotoValue = iVar9;
                auStack_98.mWeight = iVar10;
                auStack_98.mRscID = pSVar13;
                this.PMOJELIJNPO.Add(auStack_98);
                uVar15 = (uVar15) + (1);
            } while ((uVar1) != (uVar15));
        }
        return;
    }

    public void LoadData_CSV_DESCRIPTION_CLIENT(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int count;
        int uVar3;
        TableManager this_00;
        string[,] this_01;
        string pSVar6;
        GameDefine.DescriptionTableStr value;
        string pSVar8;
        string pSVar10;
        long lVar11;
        long uVar12;
        int uVar13;
        int iStack_68;
        SystemLanguage uStack_64;

        uStack_64 = 0;
        this.OPGEHBMFCID.Clear();
        this_00 = this;
        this.SetDescriptionLanguage();
        this_01 = LoadCsvData(NKHOBNCEKHD, true);
        if ((this_01) == (null))
        {
            pSVar10 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar10, null);
        }
        else
        {
            uVar2 = this_01.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar13 = 0;
                pSVar8 = String.Empty;
                pSVar10 = pSVar8;
                do
                {
                    count = pSVar8.Length;
                    pSVar8.Remove(0, count);
                    uVar3 = pSVar10.Length;
                    pSVar10.Remove(0, uVar3);
                    pSVar10 = TableManager.BCGCBLCNMHH;
                    lVar11 = this_01.GetLength(1);
                    pSVar8 = this.SafeToString(this_01[uVar13, 0]);
                    pSVar8 = UtilityClass.StrFormat("{0}{1}", pSVar10, pSVar8);
                    pSVar10 = this.AHENHAPBAPI;
                    uStack_64 = SystemLanguage.Korean;
                    pSVar6 = uStack_64.ToString();
                    bVar1 = pSVar10.Equals(pSVar6);
                    if (bVar1)
                    {
                        uVar12 = 1;
                    }
                    else
                    {
                        pSVar10 = this.AHENHAPBAPI;
                        uStack_64 = SystemLanguage.French;
                        pSVar6 = uStack_64.ToString();
                        bVar1 = pSVar10.Equals(pSVar6);
                        if (bVar1)
                        {
                            uVar12 = 3;
                        }
                        else
                        {
                            pSVar10 = this.AHENHAPBAPI;
                            uStack_64 = SystemLanguage.German;
                            pSVar6 = uStack_64.ToString();
                            bVar1 = pSVar10.Equals(pSVar6);
                            if (bVar1)
                            {
                                uVar12 = 4;
                            }
                            else
                            {
                                pSVar10 = this.AHENHAPBAPI;
                                uStack_64 = SystemLanguage.Japanese;
                                pSVar6 = uStack_64.ToString();
                                bVar1 = pSVar10.Equals(pSVar6);
                                if (bVar1)
                                {
                                    uVar12 = 5;
                                }
                                else
                                {
                                    pSVar10 = this.AHENHAPBAPI;
                                    uStack_64 = SystemLanguage.ChineseSimplified;
                                    pSVar6 = uStack_64.ToString();
                                    bVar1 = pSVar10.Equals(pSVar6);
                                    if (bVar1)
                                    {
                                        uVar12 = 6;
                                    }
                                    else
                                    {
                                        pSVar10 = this.AHENHAPBAPI;
                                        uStack_64 = SystemLanguage.ChineseTraditional;
                                        pSVar6 = uStack_64.ToString();
                                        bVar1 = pSVar10.Equals(pSVar6);
                                        if (bVar1)
                                        {
                                            uVar12 = 7;
                                        }
                                        else
                                        {
                                            pSVar10 = this.AHENHAPBAPI;
                                            uStack_64 = SystemLanguage.Russian;
                                            pSVar6 = uStack_64.ToString();
                                            bVar1 = pSVar10.Equals(pSVar6);
                                            if (bVar1)
                                            {
                                                uVar12 = 8;
                                            }
                                            else
                                            {
                                                pSVar10 = this.AHENHAPBAPI;
                                                uStack_64 = SystemLanguage.Spanish;
                                                pSVar6 = uStack_64.ToString();
                                                bVar1 = pSVar10.Equals(pSVar6);
                                                if (bVar1)
                                                {
                                                    uVar12 = 9;
                                                }
                                                else
                                                {
                                                    pSVar10 = this.AHENHAPBAPI;
                                                    uStack_64 = SystemLanguage.Portuguese;
                                                    pSVar6 = uStack_64.ToString();
                                                    bVar1 = pSVar10.Equals(pSVar6);
                                                    if (bVar1)
                                                    {
                                                        uVar12 = 10;
                                                    }
                                                    else
                                                    {
                                                        pSVar10 = this.AHENHAPBAPI;
                                                        uStack_64 = SystemLanguage.Thai;
                                                        pSVar6 = uStack_64.ToString();
                                                        bVar1 = pSVar10.Equals(pSVar6);
                                                        uVar3 = 11;
                                                        if (!(bVar1))
                                                        {
                                                            uVar3 = 2;
                                                        }
                                                        uVar12 = uVar3;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    lVar11 = this_01.GetLength(1);
                    pSVar10 = this.SafeToString(this_01[uVar13, uVar12]);
                    bVar1 = string.IsNullOrEmpty(pSVar10);
                    if (bVar1)
                    {
                        iStack_68 = (uVar13) + (1);
                        pSVar6 = string.Concat("No translation provided for description in row : ", iStack_68.ToString());
                        LogClass.DebugLogWarning(pSVar6, null);
                    }
                    value.mText = pSVar10.Replace('#', ',').Replace("\\n", "\n");
                    bVar1 = this.OPGEHBMFCID.ContainsKey(pSVar8);
                    if (bVar1)
                    {
                        pSVar6 = UtilityClass.StrFormat("Description ID was already added to dictionary! key:[{0}] ", pSVar8);
                        LogClass.DebugLogWarning(pSVar6, null);
                    }
                    else
                    {
                        this.OPGEHBMFCID.Add(pSVar8, value);
                    }
                    uVar13 = (uVar13) + (1);
                } while ((uVar2) != (uVar13));
            }
        }
        return;
    }

    public void LoadData_CSV_DESCRIPTION(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int count;
        int count_00;
        string[,] this_01;
        string pSVar4;
        string pSVar5;
        GameDefine.DescriptionTableStr value;
        StringBuilder pSVar7;
        string this_02;
        long lVar8;
        int uVar9;
        int iStack_64;

        this.SetDescriptionLanguage();
        bVar1 = NKHOBNCEKHD.Contains(".txt");
        if (bVar1)
        {
            NKHOBNCEKHD = NKHOBNCEKHD.Replace(".txt", "");
        }
        this.SetDescriptionFileNameByLanguage(NKHOBNCEKHD);
        pSVar7 = this.CJJBMMIHAFD;
        var this_00 = pSVar7.ToString();
        this_01 = LoadCsvData(this_00, false);
        if ((this_01) == (null))
        {
            pSVar4 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar4, null);
            return;
        }
        uVar2 = this_01.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar9 = 0;
            this_02 = String.Empty;
            pSVar4 = this_02;
            do
            {
                count = this_02.Length;
                this_02.Remove(0, count);
                count_00 = pSVar4.Length;
                pSVar4.Remove(0, count_00);
                lVar8 = this_01.GetLength(1);
                this_02 = this.SafeToString(this_01[uVar9, 0]);
                lVar8 = this_01.GetLength(1);
                pSVar4 = this.SafeToString(this_01[uVar9, 1]);
                bVar1 = string.IsNullOrEmpty(pSVar4);
                if (bVar1)
                {
                    iStack_64 = (uVar9) + (1);
                    pSVar5 = string.Concat("No value provided for description in row : ", iStack_64.ToString());
                    LogClass.DebugLogWarning(pSVar5, null);
                }
                value.mText = pSVar4.Replace('#', ',').Replace("\\n", "\n");
                bVar1 = this.OPGEHBMFCID.ContainsKey(this_02);
                if (bVar1)
                {
                    pSVar5 = UtilityClass.StrFormat("Description ID was already added to dictionary! key:[{0}]", this_02);
                    LogClass.DebugLogWarning(pSVar5, null);
                }
                else
                {
                    this.OPGEHBMFCID.Add(this_02, value);
                }
                uVar9 = (uVar9) + (1);
            } while ((uVar2) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_DESCRIPTION_1(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int count;
        int count_00;
        string[,] this_01;
        string pSVar4;
        string message;
        GameDefine.DescriptionTableStr value;
        StringBuilder pSVar5;
        string this_02;
        long lVar6;
        Dictionary<string, DescriptionTableStr> this_03;
        int uVar7;
        int iStack_64;

        this.SetDescriptionFileNameByLanguage(NKHOBNCEKHD);
        pSVar5 = this.CJJBMMIHAFD;
        var this_00 = pSVar5.ToString();
        this_01 = LoadCsvData(this_00, false);
        if ((this_01) == (null))
        {
            pSVar4 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogWarning(pSVar4, null);
            return;
        }
        uVar2 = this_01.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar7 = 0;
            this_02 = String.Empty;
            pSVar4 = this_02;
            do
            {
                count = this_02.Length;
                this_02.Remove(0, count);
                count_00 = pSVar4.Length;
                pSVar4.Remove(0, count_00);
                lVar6 = this_01.GetLength(1);
                this_02 = this.SafeToString(this_01[uVar7, 0]);
                lVar6 = this_01.GetLength(1);
                pSVar4 = this.SafeToString(this_01[uVar7, 1]);
                bVar1 = string.IsNullOrEmpty(pSVar4);
                if (bVar1)
                {
                    iStack_64 = (uVar7) + (1);
                    message = string.Concat("No value provided for description in row : ", iStack_64.ToString());
                    LogClass.DebugLogWarning(message, null);
                }
                value.mText = pSVar4.Replace('#', ',').Replace("\\n", "\n");
                bVar1 = this.OPGEHBMFCID.ContainsKey(this_02);
                this_03 = this.OPGEHBMFCID;
                if (bVar1)
                {
                    this_03[this_02] = value;
                }
                else
                {
                    this_03.Add(this_02, value);
                }
                uVar7 = (uVar7) + (1);
            } while ((uVar2) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_DESCRIPTION_IMAGE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        string pSVar3;
        string pSVar5;
        string[,] this_01;
        char[] separator;
        string[] pSVar8;
        int uVar9;
        string ppSVar10;
        long lVar11;
        string pSVar12;
        long uVar13;
        GameDefine.DescriptionImageTableStr value;
        SystemLanguage uStack_64;

        uStack_64 = 0;
        this.BBBHOIMIKIO.Clear();
        pSVar3 = LocalPlayerData.GetString(LocalPlayerData.Type.LANGUAGE);
        this.AHENHAPBAPI = pSVar3;
        bVar1 = string.IsNullOrEmpty(pSVar3);
        if (bVar1)
        {
            pSVar3 = UtilityClass.GetLanguageByDeviceLanguage();
            this.AHENHAPBAPI = pSVar3;
        }
        else
        {
            pSVar3 = this.AHENHAPBAPI;
        }
        uStack_64 = SystemLanguage.Chinese;
        pSVar5 = uStack_64.ToString();
        bVar1 = pSVar3.Equals(pSVar5);
        ppSVar10 = "zhcn";
        if (!(bVar1))
        {
            pSVar3 = this.AHENHAPBAPI;
            uStack_64 = SystemLanguage.ChineseSimplified;
            pSVar5 = uStack_64.ToString();
            bVar1 = pSVar3.Equals(pSVar5);
            if (bVar1)
            {
                ppSVar10 = "zhcn";
            }
            else
            {
                pSVar3 = this.AHENHAPBAPI;
                uStack_64 = SystemLanguage.ChineseTraditional;
                pSVar5 = uStack_64.ToString();
                bVar1 = pSVar3.Equals(pSVar5);
                if (bVar1)
                {
                    ppSVar10 = "zhtw";
                }
                else
                {
                    pSVar3 = this.AHENHAPBAPI;
                    uStack_64 = SystemLanguage.Russian;
                    pSVar5 = uStack_64.ToString();
                    bVar1 = pSVar3.Equals(pSVar5);
                    ppSVar10 = "rus";
                    if (!(bVar1))
                    {
                        ppSVar10 = "kr";
                    }
                }
            }
        }
        pSVar3 = ppSVar10;
        this_01 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_01) == (null))
        {
            pSVar3 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar3, null);
        }
        else
        {
            uVar2 = this_01.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar13 = 0;
                do
                {
                    lVar11 = this_01.GetLength(1);
                    pSVar5 = this.SafeToString(this_01[uVar13, 0]);
                    bVar1 = pSVar3.Equals("zhcn");
                    if (bVar1)
                    {
                        uVar9 = 2;
                    }
                    else
                    {
                        bVar1 = pSVar3.Equals("zhtw");
                        if (bVar1)
                        {
                            uVar9 = 3;
                        }
                        else
                        {
                            bVar1 = pSVar3.Equals("rus");
                            if (bVar1)
                            {
                                uVar9 = 4;
                            }
                            else
                            {
                                uVar9 = 1;
                            }
                        }
                    }
                    lVar11 = this_01.GetLength(1);
                    pSVar12 = this_01[uVar13, uVar9];
                    separator = new char[1];
                    separator[0] = '#';
                    string method_00;
                    pSVar8 = pSVar12.Split(separator);
                    if ((pSVar8) == (null))
                    {
                        method_00 = null;
                        pSVar12 = null;
                    }
                    else
                    {
                        uVar9 = pSVar8.Length;
                        method_00 = pSVar8[0];
                        pSVar12 = pSVar8[1];
                    }
                    value.mSpriteName = pSVar12;
                    value.mAtlasPath = method_00;
                    this.BBBHOIMIKIO.Add(pSVar5, value);
                    uVar13 = (uVar13) + (1);
                } while ((uVar2) != (uVar13));
            }
        }
        return;
    }

    public void LoadData_CSV_DEVICE_SCREEN(string NKHOBNCEKHD)
    {
        bool bVar1;
        bool bVar2;
        int uVar3;
        int uVar4;
        string[,] this_00;
        string pSVar7;
        string pSVar8;
        char[] pCVar9;
        string[] pSVar10;
        long lVar14;
        Dictionary<string, bool> this_02;
        string pSVar15;
        Dictionary<int, DeviceScreenTableDataStr> this_03;
        Dictionary<string, DeviceScreenTableDataStr> this_04;
        long uVar16;
        DeviceScreenTableDataStr pIStack_80;

        this.GMPICJDJAIG.Clear();
        this.CIIHELJHFFA.Clear();
        var this_01 = this.GGEBEFCNENB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, true);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
            return;
        }
        uVar3 = this_00.GetLength(0);
        if ((0) < (uVar3))
        {
            uVar16 = 0;
            do
            {
                lVar14 = this_00.GetLength(1);
                uVar4 = int.Parse(this_00[uVar16, 0]);
                lVar14 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar16, 1]);
                if ((uVar4) < (10000))
                {
                    pSVar7 = pSVar7.Replace('_', ',');
                    lVar14 = this_00.GetLength(1);
                    pSVar8 = this.SafeToString(this_00[uVar16, 2]);
                    pSVar8 = pSVar8.Replace('_', ',');
                    pCVar9 = new char[1];
                    pCVar9[0] = '/';
                    pSVar10 = pSVar8.Split(pCVar9);
                    pSVar15 = pSVar10[0];
                    bVar1 = bool.Parse(pSVar15);
                    bVar1 = this.GMPICJDJAIG.ContainsKey(uVar4);
                    this_03 = this.GMPICJDJAIG;
                    if (bVar1)
                    {
                        pIStack_80 = new();
                        pIStack_80.mDeviceNameList = pSVar7;
                        pIStack_80.mControlString = pSVar8;
                        this_03[uVar4] = pIStack_80;
                    }
                    else
                    {
                        pIStack_80 = new();
                        pIStack_80.mDeviceNameList = pSVar7;
                        pIStack_80.mControlString = pSVar8;
                        this_03.Add(uVar4, pIStack_80);
                    }
                    pCVar9 = new char[1];
                    pCVar9[0] = '/';
                    pSVar10 = pSVar7.Split(pCVar9);
                    uVar4 = 0;
                    while (true)
                    {
                        if ((pSVar10.Length) <= (uVar4))
                        {
                            break;
                        }
                        bVar1 = this.CIIHELJHFFA.ContainsKey(pSVar10[uVar4]);
                        this_04 = this.CIIHELJHFFA;
                        pSVar15 = pSVar10[uVar4];
                        if (bVar1)
                        {
                            pIStack_80 = new();
                            pIStack_80.mDeviceNameList = pSVar7;
                            pIStack_80.mControlString = pSVar8;
                            this_04[pSVar15] = pIStack_80;
                        }
                        else
                        {
                            pIStack_80 = new();
                            pIStack_80.mDeviceNameList = pSVar7;
                            pIStack_80.mControlString = pSVar8;
                            this_04.Add(pSVar15, pIStack_80);
                        }
                        uVar4 = (uVar4) + (1);
                    }
                }
                else
                {
                    bVar2 = this.GGEBEFCNENB.ContainsKey(pSVar7);
                    this_02 = this.GGEBEFCNENB;
                    bVar1 = (this_00.GetLength(0)) <= (uVar16);
                    if (bVar2)
                    {
                        pSVar8 = this.SafeToString(this_00[uVar16, 2]);
                        bVar1 = bool.Parse(pSVar8);
                        this_02[pSVar7] = bVar1;
                    }
                    else
                    {
                        pSVar8 = this.SafeToString(this_00[uVar16, 2]);
                        bVar1 = bool.Parse(pSVar8);
                        this_02.Add(pSVar7, bVar1);
                    }
                }
                uVar16 = (uVar16) + (1);
            } while ((uVar16) != (uVar3));
        }
        return;
    }

    public void LoadData_CSV_DEVICE_HDR(string NKHOBNCEKHD)
    {
        bool bVar1;
        bool bVar2;
        int uVar3;
        int uVar4;
        TableManager this_00;
        string[,] this_01;
        string pSVar7;
        string pSVar8;
        char[] pCVar9;
        string[] pSVar10;
        long lVar14;
        Dictionary<string, bool> this_02;
        string pSVar15;
        Dictionary<int, DeviceScreenTableDataStr> this_03;
        Dictionary<string, DeviceScreenTableDataStr> this_04;
        long uVar16;
        string pSStack_78;
        string pSStack_70;
        DeviceScreenTableDataStr pIStack_80;

        this_00 = this;
        this_01 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_01) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
            return;
        }
        uVar3 = this_01.GetLength(0);
        if ((0) < (uVar3))
        {
            uVar16 = 0;
            do
            {
                lVar14 = this_01.GetLength(1);
                uVar4 = int.Parse(this_01[uVar16, 0]);
                lVar14 = this_01.GetLength(1);
                pSVar7 = this.SafeToString(this_01[uVar16, 1]);
                if ((uVar4) < (10000))
                {
                    pSVar7 = pSVar7.Replace('_', ',');
                    lVar14 = this_01.GetLength(1);
                    pSVar8 = this.SafeToString(this_01[uVar16, 2]);
                    pSVar8 = pSVar8.Replace('_', ',');
                    pCVar9 = new char[1];
                    pCVar9[0] = '/';
                    pSVar10 = pSVar8.Split(pCVar9);
                    pSVar15 = pSVar10[0];
                    bVar1 = bool.Parse(pSVar15);
                    bVar1 = this.GMPICJDJAIG.ContainsKey(uVar4);
                    this_03 = this.GMPICJDJAIG;
                    if (bVar1)
                    {
                        pIStack_80 = new();
                        pIStack_80.mDeviceNameList = pSVar7;
                        pIStack_80.mControlString = pSVar8;
                        this_03[uVar4] = pIStack_80;
                    }
                    else
                    {
                        pIStack_80 = new();
                        pIStack_80.mDeviceNameList = pSVar7;
                        pIStack_80.mControlString = pSVar8;
                        this_03.Add(uVar4, pIStack_80);
                    }
                    pCVar9 = new char[1];
                    pCVar9[0] = '/';
                    pSVar10 = pSVar7.Split(pCVar9);
                    uVar4 = 0;
                    while (true)
                    {
                        if ((pSVar10.Length) <= (uVar4))
                        {
                            break;
                        }
                        bVar1 = this.CIIHELJHFFA.ContainsKey(pSVar10[uVar4]);
                        this_04 = this.CIIHELJHFFA;
                        pSVar15 = pSVar10[uVar4];
                        if (bVar1)
                        {
                            pIStack_80 = new();
                            pIStack_80.mDeviceNameList = pSVar7;
                            pIStack_80.mControlString = pSVar8;
                            this_04[pSVar15] = pIStack_80;
                        }
                        else
                        {
                            pIStack_80 = new();
                            pIStack_80.mDeviceNameList = pSVar7;
                            pIStack_80.mControlString = pSVar8;
                            this_04.Add(pSVar15, pIStack_80);
                        }
                        uVar4 = (uVar4) + (1);
                    }
                }
                else
                {
                    bVar2 = this.GGEBEFCNENB.ContainsKey(pSVar7);
                    this_02 = this.GGEBEFCNENB;
                    bVar1 = (this_01.GetLength(0)) <= (uVar16);
                    if (bVar2)
                    {
                        pSVar8 = this.SafeToString(this_01[uVar16, 2]);
                        bVar1 = bool.Parse(pSVar8);
                        this_02[pSVar7] = bVar1;
                    }
                    else
                    {
                        pSVar8 = this.SafeToString(this_01[uVar16, 2]);
                        bVar1 = bool.Parse(pSVar8);
                        this_02.Add(pSVar7, bVar1);
                    }
                }
                uVar16 = (uVar16) + (1);
            } while ((uVar16) != (uVar3));
        }
        return;
    }

    public void LoadData_CSV_DIMENSION_SHIFT(string NKHOBNCEKHD)
    {
        List<int> pLVar2;
        bool bVar3;
        int uVar4;
        int key;
        int iVar5;
        string[,] this_00;
        char[] pCVar7;
        string[] pSVar8;
        List<DimensionShiftTableDataStr> pLVar9;
        int uVar10;
        long lVar11;
        string pSVar12;
        long uVar13;
        DimensionShiftTableDataStr auStack_168;
        DimensionShiftTableDataStr iStack_110;
        DimensionShiftTableDataStr GStack_b8;

        var this_01 = this.EKCAGOHJHBP;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar12 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar12, null);
        }
        else
        {
            uVar4 = this_00.GetLength(0);
            if ((0) < (uVar4))
            {
                uVar13 = 0;
                do
                {
                    iStack_110 = new();
                    iStack_110.mBornGrade = new();
                    iStack_110.mMaterialCharGroupID = new();
                    iStack_110.mRequiredGrade = new();
                    iStack_110.mRequiredAwaken = new();
                    iStack_110.mRequiredTranscendence = new();
                    iStack_110.mRequiredLegend = new();
                    lVar11 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar13, 0]);
                    iStack_110.mID = key;
                    lVar11 = this_00.GetLength(1);
                    iStack_110.mType = int.Parse(this_00[uVar13, 1]);
                    lVar11 = this_00.GetLength(1);
                    iStack_110.mSlot = int.Parse(this_00[uVar13, 2]);
                    lVar11 = this_00.GetLength(1);
                    pSVar12 = this_00[uVar13, 3];
                    pCVar7 = new char[1];
                    pCVar7[0] = ';';
                    pSVar8 = pSVar12.Split(pCVar7);
                    uVar10 = 0;
                    while (true)
                    {
                        pLVar2 = iStack_110.mMaterialCharGroupID;
                        if ((pSVar8.Length) <= (uVar10))
                        {
                            break;
                        }
                        iVar5 = int.Parse(pSVar8[uVar10]);
                        pLVar2.Add(iVar5);
                        uVar10 = (uVar10) + (1);
                    }
                    lVar11 = this_00.GetLength(1);
                    pSVar12 = this_00[uVar13, 4];
                    pCVar7 = new char[1];
                    pCVar7[0] = ';';
                    pSVar8 = pSVar12.Split(pCVar7);
                    uVar10 = 0;
                    while (true)
                    {
                        pLVar2 = iStack_110.mBornGrade;
                        if ((pSVar8.Length) <= (uVar10))
                        {
                            break;
                        }
                        iVar5 = int.Parse(pSVar8[uVar10]);
                        pLVar2.Add(iVar5);
                        uVar10 = (uVar10) + (1);
                    }
                    lVar11 = this_00.GetLength(1);
                    pSVar12 = this_00[uVar13, 5];
                    pCVar7 = new char[1];
                    pCVar7[0] = ';';
                    pSVar8 = pSVar12.Split(pCVar7);
                    uVar10 = 0;
                    while (true)
                    {
                        pLVar2 = iStack_110.mRequiredGrade;
                        if ((pSVar8.Length) <= (uVar10))
                        {
                            break;
                        }
                        iVar5 = int.Parse(pSVar8[uVar10]);
                        pLVar2.Add(iVar5);
                        uVar10 = (uVar10) + (1);
                    }
                    lVar11 = this_00.GetLength(1);
                    iStack_110.mRequiredMinLevel = int.Parse(this_00[uVar13, 6]);
                    lVar11 = this_00.GetLength(1);
                    pSVar12 = this_00[uVar13, 7];
                    pCVar7 = new char[1];
                    pCVar7[0] = ';';
                    pSVar8 = pSVar12.Split(pCVar7);
                    uVar10 = 0;
                    while (true)
                    {
                        pLVar2 = iStack_110.mRequiredAwaken;
                        if ((pSVar8.Length) <= (uVar10))
                        {
                            break;
                        }
                        iVar5 = int.Parse(pSVar8[uVar10]);
                        pLVar2.Add(iVar5);
                        uVar10 = (uVar10) + (1);
                    }
                    lVar11 = this_00.GetLength(1);
                    pSVar12 = this_00[uVar13, 8];
                    pCVar7 = new char[1];
                    pCVar7[0] = ';';
                    pSVar8 = pSVar12.Split(pCVar7);
                    uVar10 = 0;
                    while (true)
                    {
                        pLVar2 = iStack_110.mRequiredTranscendence;
                        if ((pSVar8.Length) <= (uVar10))
                        {
                            break;
                        }
                        iVar5 = int.Parse(pSVar8[uVar10]);
                        pLVar2.Add(iVar5);
                        uVar10 = (uVar10) + (1);
                    }
                    lVar11 = this_00.GetLength(1);
                    pSVar12 = this_00[uVar13, 9];
                    pCVar7 = new char[1];
                    pCVar7[0] = ';';
                    pSVar8 = pSVar12.Split(pCVar7);
                    uVar10 = 0;
                    while (true)
                    {
                        pLVar2 = iStack_110.mRequiredLegend;
                        if ((pSVar8.Length) <= (uVar10))
                        {
                            break;
                        }
                        iVar5 = int.Parse(pSVar8[uVar10]);
                        pLVar2.Add(iVar5);
                        uVar10 = (uVar10) + (1);
                    }
                    lVar11 = this_00.GetLength(1);
                    iStack_110.mPriceType = int.Parse(this_00[uVar13, 10]);
                    lVar11 = this_00.GetLength(1);
                    iStack_110.mPrice = int.Parse(this_00[uVar13, 0xb]);
                    lVar11 = this_00.GetLength(1);
                    iStack_110.mRewardCharListID = int.Parse(this_00[uVar13, 0xc]);
                    bVar3 = this.EKCAGOHJHBP.ContainsKey(key);
                    if (bVar3)
                    {
                        pLVar9 = this.EKCAGOHJHBP[key];
                        auStack_168 = iStack_110;
                        GStack_b8 = auStack_168;
                        pLVar9.Add(GStack_b8);
                    }
                    else
                    {
                        pLVar9 = new();
                        auStack_168 = iStack_110;
                        GStack_b8 = auStack_168;
                        pLVar9.Add(GStack_b8);
                        this.EKCAGOHJHBP.Add(key, pLVar9);
                    }
                    uVar13 = (uVar13) + (1);
                } while ((uVar13) != (uVar4));
            }
        }
        return;
    }

    public void LoadData_CSV_DISPLAY_PRODUCT(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        List<int> this_00;
        string[,] this_02;
        string message;
        long lVar12;
        List<int> pLVar13;
        int iVar14;
        List<ShopStr> this_06;
        Dictionary<int, DisplayProductStr> pDVar15;
        long uVar16;
        DisplayProductStr GStack_80;

        this.InnerOnDestroy_DISPLAY_PRODUCT();
        this_00 = new();
        this_02 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_02) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar2 = this_02.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar16 = 0;
                do
                {
                    lVar12 = this_02.GetLength(1);
                    iVar3 = int.Parse(this_02[uVar16, 0]);
                    bVar1 = this_00.Contains(iVar3);
                    if (!(bVar1))
                    {
                        lVar12 = this_02.GetLength(1);
                        iVar4 = int.Parse(this_02[uVar16, 2]);
                        bVar1 = this.IsBlockShopTable(iVar4);
                        if (bVar1)
                        {
                            this_00.Add(iVar3);
                        }
                    }
                    bVar1 = this.HMELGDPMFPG.ContainsKey(iVar3);
                    if (bVar1)
                    {
                        GStack_80 = this.HMELGDPMFPG[iVar3];
                        pLVar13 = GStack_80.mShopIdList;
                        iVar8 = GStack_80.mNewIconId;
                        iVar4 = GStack_80.mId;
                        lVar12 = this_02.GetLength(1);
                        iVar5 = int.Parse(this_02[uVar16, 1]);
                        lVar12 = this_02.GetLength(1);
                        iVar6 = int.Parse(this_02[uVar16, 2]);
                        bVar1 = pLVar13.Contains(iVar6);
                        if (!(bVar1))
                        {
                            pLVar13.Add(iVar6);
                        }
                        lVar12 = this_02.GetLength(1);
                        iVar6 = int.Parse(this_02[uVar16, 3]);
                        GStack_80.mId = iVar4;
                        GStack_80.mBannerType = iVar5;
                        GStack_80.mOrder = iVar6;
                        GStack_80.mNewIconId = iVar8;
                        GStack_80.mShopIdList = pLVar13;
                        this.HMELGDPMFPG[iVar3] = GStack_80;
                    }
                    else
                    {
                        pLVar13 = new();
                        lVar12 = this_02.GetLength(1);
                        iVar4 = int.Parse(this_02[uVar16, 1]);
                        lVar12 = this_02.GetLength(1);
                        iVar8 = int.Parse(this_02[uVar16, 2]);
                        pLVar13.Add(iVar8);
                        lVar12 = this_02.GetLength(1);
                        iVar8 = int.Parse(this_02[uVar16, 3]);
                        lVar12 = this_02.GetLength(1);
                        iVar5 = int.Parse(this_02[uVar16, 4]);
                        lVar12 = this_02.GetLength(1);
                        iVar6 = int.Parse(this_02[uVar16, 5]);
                        lVar12 = this_02.GetLength(1);
                        iVar7 = int.Parse(this_02[uVar16, 6]);
                        GStack_80 = new();
                        GStack_80.mId = iVar3;
                        GStack_80.mBannerType = iVar4;
                        GStack_80.mOrder = iVar8;
                        GStack_80.mNewIconId = iVar7;
                        GStack_80.mShopIdList = pLVar13;
                        this.HMELGDPMFPG.Add(iVar3, GStack_80);
                        GStack_80.mLobbyOrder = iVar6;
                        GStack_80.mType = iVar5;
                    }
                    uVar16 = (uVar16) + (1);
                } while ((uVar2) != (uVar16));
            }
            var i = 0;
            iVar14 = 0;
            while (true)
            {
                pLVar13 = this_00;
                iVar8 = pLVar13.Count;
                if ((iVar8) <= (iVar14))
                {
                    break;
                }
                iVar14 = 0;
                while (true)
                {
                    pDVar15 = this.HMELGDPMFPG;
                    pLVar13 = this_00;
                    iVar8 = pLVar13[i];
                    GStack_80 = pDVar15[iVar8];
                    iVar8 = GStack_80.mShopIdList.Count;
                    if ((iVar8) <= (iVar14))
                    {
                        break;
                    }
                    this_06 = this.BNOHKHBEBEI;
                    this_06.RemoveAll((LGMPNDOONNL) =>
                    {
                        int iVar1;
                        int iVar2;
                        TableManager pTVar4;
                        Dictionary<int, DisplayProductStr> this_04;
                        List<int> this_01;
                        DisplayProductStr GStack_60;

                        iVar1 = LGMPNDOONNL.mId;
                        pTVar4 = this;
                        this_04 = pTVar4.HMELGDPMFPG;
                        this_01 = this_00;
                        iVar2 = this_01[i];
                        GStack_60 = this_04[iVar2];
                        iVar2 = GStack_60.mShopIdList[iVar14];
                        return (iVar1) == (iVar2);
                    });
                    iVar14 = (iVar14) + (1);
                }
                pDVar15 = this.HMELGDPMFPG;
                pLVar13 = this_00;
                iVar8 = pLVar13[i];
                GStack_80 = pDVar15[iVar8];
                GStack_80.mShopIdList.Clear();
                pDVar15 = this.HMELGDPMFPG;
                pLVar13 = this_00;
                iVar8 = pLVar13[i];
                pDVar15.Remove(iVar8);
                iVar14 = (i) + (1);
                i = iVar14;
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_CHAPTER(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        ChapterGroup IVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        int iVar18;
        int iVar19;
        int iVar20;
        int iVar21;
        ChapterIndex IVar22;
        string[,] this_00;
        int[] pIVar23;
        int[] pIVar24;
        string pSVar26;
        string pSVar27;
        string pSVar28;
        long lVar29;
        Dictionary<ChapterGroup, ChapterIndex> pDVar30;
        long uVar31;
        Dictionary<ChapterGroup, int> this_02;
        ChapterGroup IVar32;
        ChapterStr uStack_360;
        ChapterStr auStack_248;
        KeyValuePair<int, ChapterStr> auStack_1a0;
        Dictionary<int, ChapterStr>.Enumerator auStack_108;

        this.EEIMKBHNDOD.Clear();
        this.FNNGOBCHMHC.Clear();
        this.KHDAJIKLJGB.Clear();
        var this_01 = this.BHDNNPJONON;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar26 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar26, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar31 = 0;
                do
                {
                    pIVar23 = new int[4];
                    pIVar24 = new int[4];
                    lVar29 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar31, 0]);
                    lVar29 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar31, 1]);
                    lVar29 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar31, 2]);
                    lVar29 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar31, 3]);
                    lVar29 = this_00.GetLength(1);
                    IVar6 = (ChapterGroup)int.Parse(this_00[uVar31, 4]);
                    lVar29 = this_00.GetLength(1);
                    pSVar26 = this.SafeToString(this_00[uVar31, 5]);
                    lVar29 = this_00.GetLength(1);
                    pSVar27 = this.SafeToString(this_00[uVar31, 6]);
                    lVar29 = this_00.GetLength(1);
                    pSVar28 = this.SafeToString(this_00[uVar31, 7]);
                    lVar29 = this_00.GetLength(1);
                    iVar7 = int.Parse(this_00[uVar31, 8]);
                    lVar29 = this_00.GetLength(1);
                    iVar8 = int.Parse(this_00[uVar31, 9]);
                    lVar29 = this_00.GetLength(1);
                    iVar9 = int.Parse(this_00[uVar31, 10]);
                    lVar29 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar31, 0xb]);
                    pIVar23[1] = iVar10;
                    lVar29 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar31, 0xc]);
                    pIVar23[2] = iVar10;
                    lVar29 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar31, 0xd]);
                    pIVar23[3] = iVar10;
                    lVar29 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar31, 0xe]);
                    pIVar24[1] = iVar10;
                    lVar29 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar31, 0xf]);
                    pIVar24[2] = iVar10;
                    lVar29 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar31, 0x10]);
                    pIVar24[3] = iVar10;
                    lVar29 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar31, 0x11]);
                    lVar29 = this_00.GetLength(1);
                    iVar11 = int.Parse(this_00[uVar31, 0x12]);
                    lVar29 = this_00.GetLength(1);
                    iVar12 = int.Parse(this_00[uVar31, 0x13]);
                    lVar29 = this_00.GetLength(1);
                    iVar13 = int.Parse(this_00[uVar31, 0x14]);
                    lVar29 = this_00.GetLength(1);
                    iVar14 = int.Parse(this_00[uVar31, 0x15]);
                    lVar29 = this_00.GetLength(1);
                    iVar15 = int.Parse(this_00[uVar31, 0x16]);
                    lVar29 = this_00.GetLength(1);
                    iVar16 = int.Parse(this_00[uVar31, 0x17]);
                    lVar29 = this_00.GetLength(1);
                    iVar17 = int.Parse(this_00[uVar31, 0x18]);
                    lVar29 = this_00.GetLength(1);
                    iVar18 = int.Parse(this_00[uVar31, 0x19]);
                    lVar29 = this_00.GetLength(1);
                    iVar19 = int.Parse(this_00[uVar31, 0x1a]);
                    lVar29 = this_00.GetLength(1);
                    iVar20 = int.Parse(this_00[uVar31, 0x1b]);
                    if (((iVar4) == (1)) && ((iVar5) == (1)))
                    {
                        bVar1 = this.BHDNNPJONON.ContainsKey(IVar6);
                        this_02 = this.BHDNNPJONON;
                        if (bVar1)
                        {
                            iVar21 = this_02[IVar6];
                            this.BHDNNPJONON[IVar6] = (iVar21) + (1);
                        }
                        else
                        {
                            this_02.Add(IVar6, 1);
                        }
                    }
                    auStack_248 = new();
                    auStack_248.mTapNameStr = null;
                    auStack_248.mChapter_NameStr = null;
                    auStack_248.mLeaderSkillChapterTypeEnum = (ESKILL_CHATER_TYPE)iVar7;
                    auStack_248.mID = key;
                    auStack_248.mChapter_button = iVar3;
                    auStack_248.mGrade = (ComplexType)iVar4;
                    auStack_248.mType = (ChapterType)iVar5;
                    auStack_248.mChapterGroup = IVar6;
                    auStack_248.mTapNameTableIDStr = pSVar26;
                    auStack_248.mMapResourceName = pSVar28;
                    auStack_248.mChapter_nameTableIDStr = pSVar27;
                    auStack_248.mStar_reward = iVar8;
                    auStack_248.mMax_s_rank = iVar9;
                    auStack_248.mPrev_chapter = iVar10;
                    auStack_248.mNext_chapter = iVar11;
                    auStack_248.mDungeonLimitId = iVar12;
                    auStack_248.mContinuePrice = iVar13;
                    auStack_248.mcontinueAddTurn = iVar14;
                    auStack_248.mRegular_schedule = iVar16;
                    auStack_248.mSeasonal_schedule = iVar17;
                    auStack_248.mAdmission_char = iVar18;
                    auStack_248.mStepGoalCounts = pIVar23;
                    auStack_248.mStepRewardIDs = pIVar24;
                    auStack_248.mSaveBattleOption = iVar15;
                    auStack_248.mContinueLimitCount = iVar19;
                    auStack_248.mBattle_repeat = iVar20;
                    this.EEIMKBHNDOD.Add(key, auStack_248);
                    uVar31 = (uVar31) + (1);
                } while ((uVar2) != (uVar31));
            }
            var auStack_248_1 = this.EEIMKBHNDOD.GetEnumerator();
            auStack_108 = auStack_248_1;
            var uVar31_1 = auStack_108.MoveNext();
            if (uVar31_1)
            {
                IVar32 = 0;
                ChapterIndex IVar6_1 = 0;
                do
                {
                    var auStack_248_2 = auStack_108.Current;
                    auStack_1a0 = auStack_248_2;
                    uStack_360 = auStack_1a0.Value;
                    if ((uStack_360.mGrade) == ComplexType.NORMAL)
                    {
                        auStack_248_2 = auStack_108.Current;
                        auStack_1a0 = auStack_248_2;
                        uStack_360 = auStack_1a0.Value;
                        if ((uStack_360.mType) == ChapterType.NormalBattle)
                        {
                            IVar6_1 = (IVar6_1) + (1);
                            auStack_248_2 = auStack_108.Current;
                            auStack_1a0 = auStack_248_2;
                            uStack_360 = auStack_1a0.Value;
                            if ((IVar32) != (uStack_360.mChapterGroup))
                            {
                                pDVar30 = this.FNNGOBCHMHC;
                                auStack_248_2 = auStack_108.Current;
                                auStack_1a0 = auStack_248_2;
                                uStack_360 = auStack_1a0.Value;
                                pDVar30.Add(uStack_360.mChapterGroup, IVar6_1);
                                auStack_248_2 = auStack_108.Current;
                                auStack_1a0 = auStack_248_2;
                                uStack_360 = auStack_1a0.Value;
                                IVar32 = uStack_360.mChapterGroup;
                            }
                            pDVar30 = this.KHDAJIKLJGB;
                            auStack_248_2 = auStack_108.Current;
                            auStack_1a0 = auStack_248_2;
                            uStack_360 = auStack_1a0.Value;
                            bVar1 = pDVar30.ContainsKey(uStack_360.mChapterGroup);
                            pDVar30 = this.KHDAJIKLJGB;
                            if (bVar1)
                            {
                                auStack_248_2 = auStack_108.Current;
                                auStack_1a0 = auStack_248_2;
                                uStack_360 = auStack_1a0.Value;
                                IVar22 = pDVar30[uStack_360.mChapterGroup];
                                if ((IVar22) < (IVar6_1))
                                {
                                    pDVar30 = this.KHDAJIKLJGB;
                                    auStack_248_2 = auStack_108.Current;
                                    auStack_1a0 = auStack_248_2;
                                    uStack_360 = auStack_1a0.Value;
                                    pDVar30[uStack_360.mChapterGroup] = IVar6_1;
                                }
                            }
                            else
                            {
                                auStack_248_2 = auStack_108.Current;
                                auStack_1a0 = auStack_248_2;
                                uStack_360 = auStack_1a0.Value;
                                pDVar30.Add(uStack_360.mChapterGroup, IVar6_1);
                            }
                        }
                    }
                    uVar31_1 = auStack_108.MoveNext();
                } while (uVar31_1);
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_CLEAR_MISSION(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int key_00;
        int iVar3;
        int iVar4;
        string[,] this_00;
        List<InnerDungeonClearMissionTableStr> pLVar6;
        string pSVar7;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_01;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_02;
        long uVar11;
        long lVar12;
        GameDefine.DungeonClearMissionTableStr value;
        InnerDungeonClearMissionTableStr auStack_80;
        GameDefine.DungeonClearMissionTableStr auVar1;

        var this_03 = this.GJMDKNLPMBD;
        this_03.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar11 = 0;
                do
                {
                    lVar12 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar11, 0]);
                    bVar1 = this.GJMDKNLPMBD.ContainsKey(key);
                    lVar12 = this_00.GetLength(1);
                    key_00 = int.Parse(this_00[uVar11, 1]);
                    if (bVar1)
                    {
                        value = this.GJMDKNLPMBD[key];
                        this_02 = value.mClearMissionInfoByRoundDictionary;
                        bVar1 = this_02.ContainsKey(key_00);
                        if (bVar1)
                        {
                            pLVar6 = this_02[key_00];
                            lVar12 = this_00.GetLength(1);
                            iVar3 = int.Parse(this_00[uVar11, 3]);
                            lVar12 = this_00.GetLength(1);
                            pSVar7 = this.SafeToString(this_00[uVar11, 4]);
                            auStack_80 = new();
                            auStack_80.mClearMissionTypeEnum = (EDungeonClearMissionType)iVar3;
                            auStack_80.mIsClear = false;
                            auStack_80.mDescriptionStr = null;
                            auStack_80.mDescriptionTableID = pSVar7;
                            pLVar6.Add(auStack_80);
                            this_02[key_00] = pLVar6;
                        }
                        else
                        {
                            pLVar6 = new();
                            lVar12 = this_00.GetLength(1);
                            iVar3 = int.Parse(this_00[uVar11, 2]);
                            lVar12 = this_00.GetLength(1);
                            iVar4 = int.Parse(this_00[uVar11, 3]);
                            lVar12 = this_00.GetLength(1);
                            pSVar7 = this.SafeToString(this_00[uVar11, 4]);
                            auStack_80 = new();
                            auStack_80.mClearMissionTypeEnum = (EDungeonClearMissionType)iVar4;
                            auStack_80.mDefeatMissionTypeEnum = (EDungeonClearDefeatType)iVar3;
                            auStack_80.mIsClear = false;
                            auStack_80.mDescriptionStr = null;
                            auStack_80.mDescriptionTableID = pSVar7;
                            pLVar6.Add(auStack_80);
                            this_02.Add(key_00, pLVar6);
                        }
                        this.GJMDKNLPMBD[key] = value;
                    }
                    else
                    {
                        this_01 = new();
                        pLVar6 = new();
                        lVar12 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar11, 2]);
                        lVar12 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar11, 3]);
                        lVar12 = this_00.GetLength(1);
                        pSVar7 = this.SafeToString(this_00[uVar11, 4]);
                        auStack_80 = new();
                        auStack_80.mClearMissionTypeEnum = (EDungeonClearMissionType)iVar4;
                        auStack_80.mDefeatMissionTypeEnum = (EDungeonClearDefeatType)iVar3;
                        auStack_80.mIsClear = false;
                        auStack_80.mDescriptionStr = null;
                        auStack_80.mDescriptionTableID = pSVar7;
                        pLVar6.Add(auStack_80);
                        this_01.Add(key_00, pLVar6);
                        auVar1 = new();
                        auVar1.mTableID = 0;
                        auVar1.mClearMissionInfoByRoundDictionary = this_01;
                        this.GJMDKNLPMBD.Add(key, auVar1);
                    }
                    uVar11 = (uVar11) + (1);
                } while ((uVar2) != (uVar11));
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_LIMIT(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        string[,] this_00;
        List<InnerDungeonLimitTalbeStr> this_01;
        string message;
        long uVar9;
        long lVar10;
        GameDefine.DungeonLimitTalbeStr GVar11;
        InnerDungeonLimitTalbeStr auStack_78;

        var this_02 = this.MMCLCMOOMMC;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar9 = 0;
                do
                {
                    lVar10 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar9, 0]);
                    GVar11 = new();
                    GVar11.id = key;
                    bVar1 = this.MMCLCMOOMMC.ContainsKey(key);
                    if (bVar1)
                    {
                        GVar11 = this.MMCLCMOOMMC[key];
                        lVar10 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar9, 1]);
                        lVar10 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar9, 2]);
                        lVar10 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar9, 3]);
                        lVar10 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar9, 4]);
                        lVar10 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar9, 5]);
                        auStack_78 = new();
                        auStack_78.goodsType = (EGAME_GOODS_TYPE)iVar6;
                        auStack_78.id = key;
                        auStack_78.enterLimit = iVar3;
                        auStack_78.purchaseLimit = iVar4;
                        auStack_78.purchaseCount = iVar5;
                        auStack_78.price = iVar7;
                        GVar11.list.Add(auStack_78);
                        this.MMCLCMOOMMC[key] = GVar11;
                    }
                    else
                    {
                        this_01 = new();
                        lVar10 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar9, 1]);
                        lVar10 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar9, 2]);
                        lVar10 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar9, 3]);
                        lVar10 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar9, 4]);
                        lVar10 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar9, 5]);
                        auStack_78 = new();
                        auStack_78.goodsType = (EGAME_GOODS_TYPE)iVar6;
                        auStack_78.id = key;
                        auStack_78.enterLimit = iVar3;
                        auStack_78.purchaseLimit = iVar4;
                        auStack_78.purchaseCount = iVar5;
                        auStack_78.price = iVar7;
                        this_01.Add(auStack_78);
                        GVar11.list = this_01;
                        this.MMCLCMOOMMC.Add(key, GVar11);
                    }
                    uVar9 = (uVar9) + (1);
                } while ((uVar2) != (uVar9));
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_MAP(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        List<Vector2> this_01;
        string pSVar7;
        string pSVar8;
        string this_02;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        char[] pCVar12;
        string[] pSVar13;
        string[] pSVar14;
        string pSVar15;
        long uVar16;
        long lVar17;
        int uVar18;
        Vector2 item;
        Vector2 VStack_c0;
        GameDefine.MapTableStr iStack_b8;

        var this_03 = this.LDCOGEFIAMP;
        this_03.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
        }
        else
        {
            VStack_c0 = new(-1, -1);
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar16 = 0;
                do
                {
                    this_01 = new();
                    lVar17 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar16, 0]);
                    lVar17 = this_00.GetLength(1);
                    pSVar7 = this.SafeToString(this_00[uVar16, 1]);
                    lVar17 = this_00.GetLength(1);
                    pSVar8 = this.SafeToString(this_00[uVar16, 2]);
                    lVar17 = this_00.GetLength(1);
                    this_02 = this.SafeToString(this_00[uVar16, 3]);
                    iVar3 = this_02.Length;
                    if ((iVar3) < (2))
                    {
                        this_02 = null;
                    }
                    lVar17 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar16, 4]);
                    iVar3 = pSVar9.Length;
                    pSVar10 = null;
                    pSVar15 = null;
                    if ((1) < (iVar3))
                    {
                        iVar3 = pSVar9.Length;
                        pSVar10 = pSVar9.Substring((iVar3) + (-(3)));
                        pSVar15 = pSVar9;
                    }
                    lVar17 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar16, 5]);
                    iVar3 = pSVar9.Length;
                    if ((iVar3) < (2))
                    {
                        pSVar9 = null;
                    }
                    lVar17 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar16, 6]);
                    lVar17 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar16, 7]);
                    lVar17 = this_00.GetLength(1);
                    pSVar11 = this.SafeToString(this_00[uVar16, 8]);
                    bVar1 = string.IsNullOrEmpty(pSVar11);
                    if (!(bVar1))
                    {
                        pCVar12 = new char[1];
                        pCVar12[0] = ';';
                        pSVar13 = pSVar11.Split(pCVar12, StringSplitOptions.RemoveEmptyEntries);
                        uVar18 = 0;
                        while (true)
                        {
                            if ((pSVar13.Length) <= (uVar18))
                            {
                                break;
                            }
                            pSVar11 = pSVar13[uVar18];
                            pCVar12 = new char[1];
                            pCVar12[0] = '/';
                            pSVar14 = pSVar11.Split(pCVar12, StringSplitOptions.RemoveEmptyEntries);
                            iVar5 = int.Parse(pSVar14[0]);
                            VStack_c0.x = iVar5;
                            iVar5 = int.Parse(pSVar14[1]);
                            VStack_c0.y = iVar5;
                            if (((0.0) <= (VStack_c0.x)) && ((-(1)) < (iVar5)))
                            {
                                item.y = iVar5;
                                item.x = VStack_c0.x;
                                this_01.Add(item);
                            }
                            uVar18 = (uVar18) + (1);
                        }
                    }
                    iStack_b8 = new();
                    iStack_b8.mTableID = key;
                    iStack_b8.mSceneNameStr = pSVar7;
                    iStack_b8.mMapPrefabNameStr = pSVar8;
                    iStack_b8.mScreenDecoEffectNameStr = this_02;
                    iStack_b8.mFootStepEffectNameStr = pSVar15;
                    iStack_b8.mAdditionalEffectCamera = pSVar9;
                    iStack_b8.mWidth = iVar3;
                    iStack_b8.mHeight = iVar4;
                    iStack_b8.mBlockTileList = this_01;
                    iStack_b8.mSoundSuffix = pSVar10;
                    this.LDCOGEFIAMP.Add(key, iStack_b8);
                    uVar16 = (uVar16) + (1);
                } while ((uVar16) != (uVar2));
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_PLACEMENT(string NKHOBNCEKHD)
    {
        int uVar1;
        bool bVar3;
        int uVar4;
        int iVar14;
        int item;
        int iVar15;
        int key;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        string[,] this_00;
        List<int> pLVar17;
        List<int> pLVar18;
        List<EquipmentObj> pLVar19;
        List<int> pLVar20;
        List<CharacterPlacementTableStr> this_01;
        int uVar21;
        long lVar22;
        int iVar23;
        int uVar24;
        string pSVar25;
        long lVar26;
        long uVar27;
        GameDefine.PlacementTableStr GVar28;
        ObscuredInt OVar29;
        ObscuredInt OVar30;
        ObscuredInt OVar31;
        ObscuredInt OVar32;
        ObscuredInt OVar33;
        ObscuredInt OVar34;
        ObscuredInt OVar35;
        ObscuredInt OVar36;
        ObscuredInt OVar37;
        int uStack_4e8;
        List<CharacterPlacementTableStr> pLStack_438;
        CharacterPlacementTableStr auStack_1e8;

        var this_02 = this.MMJLINNLMFC;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar25 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar25, null);
        }
        else
        {
            uVar4 = this_00.GetLength(0);
            if ((0) < (uVar4))
            {
                uVar27 = 0;
                do
                {
                    lVar22 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar27, 0]);
                    bVar3 = this.MMJLINNLMFC.ContainsKey(key);
                    if (bVar3)
                    {
                        GVar28 = this.MMJLINNLMFC[key];
                        pLVar17 = new();
                        pLVar18 = new();
                        pLVar19 = new();
                        pLVar20 = new();
                        lVar22 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar27, 1]);
                        lVar22 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar27, 2]);
                        lVar22 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar27, 3]);
                        lVar22 = this_00.GetLength(1);
                        iVar8 = int.Parse(this_00[uVar27, 4]);
                        lVar22 = this_00.GetLength(1);
                        iVar9 = int.Parse(this_00[uVar27, 5]);
                        lVar22 = this_00.GetLength(1);
                        iVar10 = int.Parse(this_00[uVar27, 6]);
                        lVar22 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar27, 7]);
                        lVar22 = this_00.GetLength(1);
                        pSVar25 = this_00[uVar27, 8];
                        bVar3 = pSVar25 == "UP";
                        if (bVar3)
                        {
                            iVar15 = 0;
                        }
                        else
                        {
                            bVar3 = pSVar25 == "DOWN";
                            if (bVar3)
                            {
                                iVar15 = 180;
                            }
                            else
                            {
                                bVar3 = pSVar25 == "LEFT";
                                if (bVar3)
                                {
                                    iVar15 = 270;
                                }
                                else
                                {
                                    bVar3 = pSVar25 == "RIGHT";
                                    iVar15 = 90;
                                    if (!(bVar3))
                                    {
                                        iVar15 = 0;
                                    }
                                }
                            }
                        }
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, 9]);
                        iVar23 = 0;
                        uVar24 = 10;
                        do
                        {
                            if ((iVar23) < (5))
                            {
                                lVar22 = this_00.GetLength(1);
                                iVar13 = int.Parse(this_00[uVar27, uVar24]);
                                uVar24 = (uVar24) + (1);
                            }
                            else
                            {
                                iVar13 = 1;
                            }
                            pLVar17.Add(iVar13);
                            iVar23 = (iVar23) + (1);
                        } while ((iVar23) != (7));
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24]);
                        OVar29 = (iVar13);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 1]);
                        OVar30 = (iVar13);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 2]);
                        OVar31 = (iVar13);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 3]);
                        OVar32 = (iVar13);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 4]);
                        OVar33 = (iVar13);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 5]);
                        OVar34 = (iVar13);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 6]);
                        OVar35 = (iVar13);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 7]);
                        OVar36 = (iVar13);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 8]);
                        if ((0) < (iVar13))
                        {
                            pLVar20.Add(iVar13);
                        }
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 9]);
                        lVar22 = this_00.GetLength(1);
                        iVar14 = int.Parse(this_00[uVar27, uVar24 + 10]);
                        iVar23 = 0;
                        do
                        {
                            pLStack_438 = GVar28.mCharacterPlacementList;
                            uVar1 = (uVar24) + ((11) + (iVar23));
                            lVar22 = this_00.GetLength(1);
                            item = int.Parse(this_00[uVar27, uVar1]);
                            pLVar18.Add(item);
                            iVar23 = (iVar23) + (1);
                        } while ((iVar23) != (5));
                        auStack_1e8 = new()
                        {
                            mPartyTypeEnum = (EPARTY_TYPE)iVar11,
                            mNexusBuffDictionary = null,
                            mTableID = key,
                            mSlotNumber = iVar5,
                            mCharacterTableID = iVar6,
                            mStartPositionX = iVar7,
                            mStartPositionY = iVar8,
                            mStartRotationEnum = (EDIRECTION)iVar15,
                            mLevel = iVar9,
                            mIsActiveLeaderSkill = (iVar10) != (0),
                            mLeaderSkillLevel = iVar12,
                            mNormalSkillLevelList = pLVar17,
                            mUltimate_Transcendence_Level = iVar14,
                            mChainSkillLevelList = pLVar18,
                            mEquipmentList = pLVar19,
                            mCollectionEffectApplyStatTypeEnum = 0,
                            mCollectionEffectApplyCount = 0,
                            mEquipmentCostume = new(),
                            mAddEquipmentSkillTableIDList = pLVar20,
                            mMultiHPCount = iVar13,
                            mAddEquipmentStat_SpellResistanceRate = OVar36,
                            mAddEquipmentStat_SpellHitRate = OVar35,
                            mAddEquipmentStat_CriticalDamageRate = OVar34,
                            mAddEquipmentStat_CriticalRate = OVar33,
                            mAddEquipmentStat_CoopAttack = OVar32,
                            mAddEquipmentStat_HP = OVar31,
                            mAddEquipmentStat_Defense = OVar30,
                            mAddEquipmentStat_Attack = OVar29,
                            mNexusStatLevel_Attack = 0,
                            mNexusStatLevel_CriticalDamageRate = 0,
                            mNexusStatLevel_CriticalRate = 0,
                            mNexusStatLevel_Defense = 0,
                            mNexusStatLevel_HP = 0,
                            mNexusStatLevel_SpellResistanceRate = 0
                        };
                        pLStack_438.Add(auStack_1e8);
                        this.MMJLINNLMFC[key] = GVar28;
                    }
                    else
                    {
                        this_01 = new();
                        pLVar17 = new();
                        pLVar18 = new();
                        pLVar19 = new();
                        pLVar20 = new();
                        lVar22 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar27, 1]);
                        lVar22 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar27, 2]);
                        lVar22 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar27, 3]);
                        lVar22 = this_00.GetLength(1);
                        iVar8 = int.Parse(this_00[uVar27, 4]);
                        lVar22 = this_00.GetLength(1);
                        iVar9 = int.Parse(this_00[uVar27, 5]);
                        lVar22 = this_00.GetLength(1);
                        iVar10 = int.Parse(this_00[uVar27, 6]);
                        lVar22 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar27, 7]);
                        lVar22 = this_00.GetLength(1);
                        pSVar25 = this_00[uVar27, 8];
                        bVar3 = pSVar25 == "UP";
                        if (bVar3)
                        {
                            uVar21 = 0;
                        }
                        else
                        {
                            bVar3 = pSVar25 == "DOWN";
                            if (bVar3)
                            {
                                uVar21 = 180;
                            }
                            else
                            {
                                bVar3 = pSVar25 == "LEFT";
                                if (bVar3)
                                {
                                    uVar21 = 270;
                                }
                                else
                                {
                                    bVar3 = pSVar25 == "RIGHT";
                                    uVar21 = 90;
                                    if (!(bVar3))
                                    {
                                        uVar21 = 0;
                                    }
                                }
                            }
                        }
                        uStack_4e8 = uVar21;
                        lVar22 = this_00.GetLength(1);
                        iVar15 = int.Parse(this_00[uVar27, 9]);
                        iVar23 = 0;
                        uVar24 = 10;
                        do
                        {
                            if ((iVar23) < (5))
                            {
                                lVar22 = this_00.GetLength(1);
                                lVar26 = uVar24;
                                iVar12 = int.Parse(this_00[uVar27, uVar24]);
                                uVar24 = (uVar24) + (1);
                            }
                            else
                            {
                                iVar12 = 1;
                            }
                            pLVar17.Add(iVar12);
                            iVar23 = (iVar23) + (1);
                        } while ((iVar23) != (7));
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24]);
                        OVar29 = (iVar12);
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 1]);
                        OVar30 = (iVar12);
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 2]);
                        OVar31 = (iVar12);
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 3]);
                        OVar32 = (iVar12);
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 4]);
                        OVar33 = (iVar12);
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 5]);
                        OVar34 = (iVar12);
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 6]);
                        OVar35 = (iVar12);
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 7]);
                        OVar37 = (iVar12);
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 8]);
                        if ((0) < (iVar12))
                        {
                            pLVar20.Add(iVar12);
                        }
                        lVar22 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar27, uVar24 + 9]);
                        lVar22 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar27, uVar24 + 10]);
                        iVar23 = 0;
                        do
                        {
                            uVar1 = (uVar24) + ((0xb) + (iVar23));
                            lVar22 = this_00.GetLength(1);
                            iVar14 = int.Parse(this_00[uVar27, uVar1]);
                            pLVar18.Add(iVar14);
                            iVar23 = (iVar23) + (1);
                        } while ((iVar23) != (5));
                        GVar28 = new();
                        GVar28.mTableID = key;
                        auStack_1e8 = new()
                        {
                            mPartyTypeEnum = (EPARTY_TYPE)iVar11,
                            mStartRotationEnum = (EDIRECTION)uStack_4e8,
                            mNexusBuffDictionary = null,
                            mTableID = key,
                            mSlotNumber = iVar5,
                            mCharacterTableID = iVar6,
                            mStartPositionX = iVar7,
                            mStartPositionY = iVar8,
                            mLevel = iVar9,
                            mIsActiveLeaderSkill = (iVar10) != (0),
                            mLeaderSkillLevel = iVar15,
                            mNormalSkillLevelList = pLVar17,
                            mUltimate_Transcendence_Level = iVar13,
                            mChainSkillLevelList = pLVar18,
                            mEquipmentList = pLVar19,
                            mCollectionEffectApplyStatTypeEnum = 0,
                            mCollectionEffectApplyCount = 0,
                            mEquipmentCostume = new(),
                            mAddEquipmentSkillTableIDList = pLVar20,
                            mMultiHPCount = iVar12,
                            mAddEquipmentStat_SpellResistanceRate = OVar37,
                            mAddEquipmentStat_SpellHitRate = OVar35,
                            mAddEquipmentStat_CriticalDamageRate = OVar34,
                            mAddEquipmentStat_CriticalRate = OVar33,
                            mAddEquipmentStat_CoopAttack = OVar32,
                            mAddEquipmentStat_HP = OVar31,
                            mAddEquipmentStat_Defense = OVar30,
                            mAddEquipmentStat_Attack = OVar29,
                            mNexusStatLevel_Attack = 0,
                            mNexusStatLevel_CriticalDamageRate = 0,
                            mNexusStatLevel_CriticalRate = 0,
                            mNexusStatLevel_Defense = 0,
                            mNexusStatLevel_HP = 0,
                            mNexusStatLevel_SpellResistanceRate = 0
                        };
                        this_01.Add(auStack_1e8);
                        GVar28.mCharacterPlacementList = this_01;
                        this.MMJLINNLMFC.Add(key, GVar28);
                    }
                    uVar27 = (uVar27) + (1);
                } while ((uVar27) != (uVar4));
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_RANK_MISSION(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        string pSVar8;
        string pSVar9;
        List<InnerDungeonRankMissionTableStr> this_01;
        long lVar11;
        long uVar12;
        GameDefine.DungeonRankMissionTableStr GVar13;
        InnerDungeonRankMissionTableStr auStack_a0;

        var this_02 = this.COPPFKAIABA;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar8 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar8, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar12 = 0;
                do
                {
                    lVar11 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar12, 0]);
                    GVar13 = new();
                    GVar13.mTableID = key;
                    bVar1 = this.COPPFKAIABA.ContainsKey(key);
                    if (bVar1)
                    {
                        GVar13 = this.COPPFKAIABA[key];
                        lVar11 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar12, 1]);
                        lVar11 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar12, 2]);
                        lVar11 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar12, 3]);
                        lVar11 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar12, 4]);
                        lVar11 = this_00.GetLength(1);
                        pSVar8 = this.SafeToString(this_00[uVar12, 5]);
                        lVar11 = this_00.GetLength(1);
                        pSVar9 = this.SafeToString(this_00[uVar12, 6]);
                        auStack_a0 = new();
                        auStack_a0.mRankMissionTypeEnum = (EDungeonRankMissionType)iVar3;
                        auStack_a0.mDescricptionStr = null;
                        auStack_a0.mCurrentTurnLimitCount = 0;
                        auStack_a0.mResultTypeEnum = 0;
                        auStack_a0.mCurrentValue_1 = 0;
                        auStack_a0.mCurrentValue_2 = 0;
                        auStack_a0.mReadyDescricptionStr = null;
                        auStack_a0.mTurnLimitCount = iVar4;
                        auStack_a0.mValue_1 = iVar5;
                        auStack_a0.mValue_2 = iVar6;
                        auStack_a0.mDescriptionTableID = pSVar8;
                        auStack_a0.mReadyDescriptionTableID = pSVar9;
                        GVar13.mRankMissionInfoList.Add(auStack_a0);
                        this.COPPFKAIABA[key] = GVar13;
                    }
                    else
                    {
                        this_01 = new();
                        lVar11 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar12, 1]);
                        lVar11 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar12, 2]);
                        lVar11 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar12, 3]);
                        lVar11 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar12, 4]);
                        lVar11 = this_00.GetLength(1);
                        pSVar8 = this.SafeToString(this_00[uVar12, 5]);
                        lVar11 = this_00.GetLength(1);
                        pSVar9 = this.SafeToString(this_00[uVar12, 6]);
                        auStack_a0 = new();
                        auStack_a0.mRankMissionTypeEnum = (EDungeonRankMissionType)iVar3;
                        auStack_a0.mDescricptionStr = null;
                        auStack_a0.mCurrentValue_1 = 0;
                        auStack_a0.mCurrentValue_2 = 0;
                        auStack_a0.mReadyDescricptionStr = null;
                        auStack_a0.mCurrentTurnLimitCount = 0;
                        auStack_a0.mResultTypeEnum = 0;
                        auStack_a0.mTurnLimitCount = iVar4;
                        auStack_a0.mValue_1 = iVar5;
                        auStack_a0.mValue_2 = iVar6;
                        auStack_a0.mDescriptionTableID = pSVar8;
                        auStack_a0.mReadyDescriptionTableID = pSVar9;
                        this_01.Add(auStack_a0);
                        GVar13.mRankMissionInfoList = this_01;
                        this.COPPFKAIABA.Add(key, GVar13);
                    }
                    uVar12 = (uVar12) + (1);
                } while ((uVar2) != (uVar12));
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_ROUND(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        string[,] this_00;
        string message;
        long lVar12;
        long uVar13;
        GameDefine.RoundTableStr auStack_88;

        var this_01 = this.COIPCJNHPKE;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar13 = 0;
                do
                {
                    lVar12 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar13, 0]);
                    lVar12 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar13, 1]);
                    lVar12 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar13, 2]);
                    lVar12 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar13, 3]);
                    lVar12 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar13, 4]);
                    lVar12 = this_00.GetLength(1);
                    iVar6 = int.Parse(this_00[uVar13, 5]);
                    lVar12 = this_00.GetLength(1);
                    iVar7 = int.Parse(this_00[uVar13, 6]);
                    lVar12 = this_00.GetLength(1);
                    iVar8 = int.Parse(this_00[uVar13, 7]);
                    lVar12 = this_00.GetLength(1);
                    iVar9 = int.Parse(this_00[uVar13, 8]);
                    lVar12 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar13, 9]);
                    auStack_88 = new();
                    auStack_88.mStartTurnTypeEnum = (ESTAGE_START_TURN_TYPE)iVar4;
                    auStack_88.mTableID = key;
                    auStack_88.mMapTableID = iVar2;
                    auStack_88.mPlacementTableID = iVar3;
                    auStack_88.mOneTurnAP_User = iVar5;
                    auStack_88.mOneTurnAP_Enemy = iVar6;
                    auStack_88.mAITableID_EnemyParty = iVar8;
                    auStack_88.mEndEffect = (iVar9) != (0);
                    auStack_88.mUserCustomizingAITableID = iVar7;
                    auStack_88.mIsAppearDirection = (iVar10) != (0);
                    this.COIPCJNHPKE.Add(key, auStack_88);
                    uVar13 = (uVar13) + (1);
                } while ((uVar1) != (uVar13));
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_STAGE(string NKHOBNCEKHD)
    {
        short iVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        int iVar18;
        int iVar19;
        int item;
        int iVar20;
        int iVar21;
        int iVar22;
        int iVar23;
        int iVar24;
        int iVar25;
        int iVar26;
        int iVar27;
        int iVar28;
        int iVar29;
        int iVar30;
        int iVar31;
        int iVar32;
        int iVar33;
        int iVar34;
        int iVar35;
        int iVar36;
        int iVar37;
        int iVar38;
        int iVar39;
        int iVar40;
        int iVar41;
        int iVar42;
        int iVar43;
        int iVar44;
        Dictionary<int, List<StageStr>> this_00;
        Dictionary<int, List<StageStr>> this_01;
        string[,] this_02;
        List<int> this_03;
        string pSVar46;
        char[] separator;
        string[] pSVar47;
        string pSVar48;
        string pSVar49;
        string pSVar50;
        StageStr value;
        long lVar51;
        string pSVar52;
        int iVar53;
        long uVar54;
        StageStr auStack_158;

        this.CBMFHOBBPGI.Clear();
        if ((this.JBDIBIBPAAF) != (null))
        {
            this.JBDIBIBPAAF.Clear();
        }
        this_00 = new();
        this_01 = this_00;
        this.JBDIBIBPAAF = this_00;
        this_02 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_02) == (null))
        {
            pSVar46 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar46, null);
        }
        else
        {
            uVar2 = this_02.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar54 = 0;
                do
                {
                    this_03 = new();
                    lVar51 = this_02.GetLength(1);
                    key = int.Parse(this_02[uVar54, 0]);
                    lVar51 = this_02.GetLength(1);
                    iVar3 = int.Parse(this_02[uVar54, 1]);
                    lVar51 = this_02.GetLength(1);
                    iVar4 = int.Parse(this_02[uVar54, 2]);
                    lVar51 = this_02.GetLength(1);
                    iVar5 = int.Parse(this_02[uVar54, 3]);
                    lVar51 = this_02.GetLength(1);
                    pSVar46 = this.SafeToString(this_02[uVar54, 4]);
                    lVar51 = this_02.GetLength(1);
                    pSVar52 = this_02[uVar54, 5];
                    separator = new char[1];
                    separator[0] = ';';
                    pSVar47 = pSVar52.Split(separator);
                    lVar51 = this_02.GetLength(1);
                    iVar6 = int.Parse(this_02[uVar54, 6]);
                    lVar51 = this_02.GetLength(1);
                    iVar7 = int.Parse(this_02[uVar54, 7]);
                    lVar51 = this_02.GetLength(1);
                    iVar8 = int.Parse(this_02[uVar54, 8]);
                    lVar51 = this_02.GetLength(1);
                    iVar9 = int.Parse(this_02[uVar54, 9]);
                    lVar51 = this_02.GetLength(1);
                    iVar10 = int.Parse(this_02[uVar54, 10]);
                    lVar51 = this_02.GetLength(1);
                    iVar11 = int.Parse(this_02[uVar54, 0xb]);
                    lVar51 = this_02.GetLength(1);
                    iVar12 = int.Parse(this_02[uVar54, 0xc]);
                    lVar51 = this_02.GetLength(1);
                    iVar13 = int.Parse(this_02[uVar54, 0xd]);
                    lVar51 = this_02.GetLength(1);
                    iVar14 = int.Parse(this_02[uVar54, 0x10]);
                    lVar51 = this_02.GetLength(1);
                    iVar15 = int.Parse(this_02[uVar54, 0x11]);
                    lVar51 = this_02.GetLength(1);
                    iVar1 = short.Parse(this_02[uVar54, 0x12]);
                    lVar51 = this_02.GetLength(1);
                    iVar16 = int.Parse(this_02[uVar54, 0x13]);
                    lVar51 = this_02.GetLength(1);
                    iVar17 = int.Parse(this_02[uVar54, 0x14]);
                    lVar51 = this_02.GetLength(1);
                    iVar18 = int.Parse(this_02[uVar54, 0x15]);
                    lVar51 = this_02.GetLength(1);
                    iVar19 = int.Parse(this_02[uVar54, 0x16]);
                    iVar53 = 0;
                    while (true)
                    {
                        lVar51 = this_02.GetLength(1);
                        item = int.Parse(this_02[uVar54, iVar53 + 0x17]);
                        if ((4) < (iVar53))
                        {
                            break;
                        }
                        if ((0) < (item))
                        {
                            this_03.Add(item);
                        }
                        iVar53 = (iVar53) + (1);
                    }
                    lVar51 = this_02.GetLength(1);
                    iVar20 = int.Parse(this_02[uVar54, iVar53 + 0x18]);
                    lVar51 = this_02.GetLength(1);
                    iVar21 = int.Parse(this_02[uVar54, iVar53 + 0x19]);
                    lVar51 = this_02.GetLength(1);
                    iVar22 = int.Parse(this_02[uVar54, iVar53 + 0x1a]);
                    lVar51 = this_02.GetLength(1);
                    iVar23 = int.Parse(this_02[uVar54, iVar53 + 0x1b]);
                    lVar51 = this_02.GetLength(1);
                    iVar24 = int.Parse(this_02[uVar54, iVar53 + 0x1c]);
                    lVar51 = this_02.GetLength(1);
                    iVar25 = int.Parse(this_02[uVar54, iVar53 + 0x1d]);
                    lVar51 = this_02.GetLength(1);
                    iVar26 = int.Parse(this_02[uVar54, iVar53 + 0x1e]);
                    lVar51 = this_02.GetLength(1);
                    iVar27 = int.Parse(this_02[uVar54, iVar53 + 0x1f]);
                    lVar51 = this_02.GetLength(1);
                    iVar28 = int.Parse(this_02[uVar54, iVar53 + 0x20]);
                    lVar51 = this_02.GetLength(1);
                    iVar29 = int.Parse(this_02[uVar54, iVar53 + 0x21]);
                    lVar51 = this_02.GetLength(1);
                    iVar30 = int.Parse(this_02[uVar54, iVar53 + 0x22]);
                    lVar51 = this_02.GetLength(1);
                    iVar31 = int.Parse(this_02[uVar54, iVar53 + 0x23]);
                    lVar51 = this_02.GetLength(1);
                    iVar32 = int.Parse(this_02[uVar54, iVar53 + 0x24]);
                    lVar51 = this_02.GetLength(1);
                    iVar33 = int.Parse(this_02[uVar54, iVar53 + 0x25]);
                    lVar51 = this_02.GetLength(1);
                    iVar34 = int.Parse(this_02[uVar54, iVar53 + 0x26]);
                    lVar51 = this_02.GetLength(1);
                    iVar35 = int.Parse(this_02[uVar54, iVar53 + 0x27]);
                    lVar51 = this_02.GetLength(1);
                    iVar36 = int.Parse(this_02[uVar54, iVar53 + 0x28]);
                    lVar51 = this_02.GetLength(1);
                    iVar37 = int.Parse(this_02[uVar54, iVar53 + 0x29]);
                    lVar51 = this_02.GetLength(1);
                    iVar38 = int.Parse(this_02[uVar54, iVar53 + 0x2a]);
                    lVar51 = this_02.GetLength(1);
                    pSVar52 = this.SafeToString(this_02[uVar54, iVar53 + 0x2c]);
                    lVar51 = this_02.GetLength(1);
                    pSVar48 = this.SafeToString(this_02[uVar54, iVar53 + 0x2d]);
                    lVar51 = this_02.GetLength(1);
                    pSVar49 = this.SafeToString(this_02[uVar54, iVar53 + 0x2e]);
                    lVar51 = this_02.GetLength(1);
                    iVar39 = int.Parse(this_02[uVar54, iVar53 + 0x2f]);
                    lVar51 = this_02.GetLength(1);
                    iVar40 = int.Parse(this_02[uVar54, iVar53 + 0x30]);
                    lVar51 = this_02.GetLength(1);
                    iVar41 = int.Parse(this_02[uVar54, iVar53 + 0x31]);
                    lVar51 = this_02.GetLength(1);
                    iVar42 = int.Parse(this_02[uVar54, iVar53 + 0x32]);
                    lVar51 = this_02.GetLength(1);
                    iVar43 = int.Parse(this_02[uVar54, iVar53 + 0x33]);
                    lVar51 = this_02.GetLength(1);
                    iVar44 = int.Parse(this_02[uVar54, iVar53 + 0x34]);
                    lVar51 = this_02.GetLength(1);
                    pSVar50 = this.SafeToString(this_02[uVar54, iVar53 + 0x35]);
                    auStack_158 = new();
                    auStack_158.mTicket_type = (EGAME_GOODS_TYPE)iVar16;
                    auStack_158.mStage_NameStr = null;
                    auStack_158.mStage_type = (ESTAGE_TYPE)iVar6;
                    auStack_158.mBattle_mode = (ESTAGE_BATTLE_TYPE)iVar11;
                    auStack_158.mID = key;
                    auStack_158.mChapter_id = iVar3;
                    auStack_158.mSeason = iVar4;
                    auStack_158.mStage_button = iVar5;
                    auStack_158.mStage_nameTableIDStr = pSVar46;
                    auStack_158.mStage_number = pSVar47;
                    auStack_158.mOpen_condition = iVar7;
                    auStack_158.mOpen_condition_level = iVar8;
                    auStack_158.mPrev_stage = iVar9;
                    auStack_158.mNext_stage = iVar10;
                    auStack_158.mUser_character = iVar13;
                    auStack_158.mTicket_value = iVar17;
                    auStack_158.mSave_slot = iVar18;
                    auStack_158.mRoundTableIDList = this_03;
                    auStack_158.mClearMissionTableID = iVar20;
                    auStack_158.mRankMissionTableID = iVar21;
                    auStack_158.mWaveID = item;
                    auStack_158.mTotal_enemy = iVar22;
                    auStack_158.mLose_gold = iVar29;
                    auStack_158.mWin_gold = iVar30;
                    auStack_158.mWin_elyon = iVar31;
                    auStack_158.mLose_character_exp = iVar25;
                    auStack_158.mWin_character_exp = iVar26;
                    auStack_158.mRose_user_exp = iVar27;
                    auStack_158.mWin_user_exp = iVar28;
                    auStack_158.mWin_ticket = iVar32;
                    auStack_158.mAdditional_reward_1 = iVar33;
                    auStack_158.mAdditional_reward_2 = iVar34;
                    auStack_158.mAdditional_reward_3 = iVar35;
                    auStack_158.mStage_s_rank_reward = iVar36;
                    auStack_158.mDifficulty = iVar37;
                    auStack_158.mWaveReward = iVar38;
                    auStack_158.mUserPlacementTableID = iVar19;
                    auStack_158.mLimitTurnCount = iVar14;
                    auStack_158.mUserSpendTurn_Min = iVar23;
                    auStack_158.mMinSpendTime = iVar24;
                    auStack_158.mStageSkillTableID = iVar15;
                    auStack_158.mSoundBattleReady = pSVar52;
                    auStack_158.mSoundBattle = pSVar48;
                    auStack_158.mSoundAmbient = pSVar49;
                    auStack_158.mCompulsoryAttackRange = iVar39;
                    auStack_158.mRangeCharacterRestriction = iVar40;
                    auStack_158.mIsBossStage = (iVar12) != (0);
                    auStack_158.mBanAttackRangeId = iVar1;
                    auStack_158.mRageModeDefaultType = (EDEFAULT_RAGE_MODE_TYPE)iVar41;
                    auStack_158.mEventItem = iVar42;
                    auStack_158.mIsMoveLock = (iVar43) != (0);
                    auStack_158.mExpeditionTime = iVar44;
                    auStack_158.mProperty_Summary = pSVar50;
                    value = auStack_158;
                    this.CBMFHOBBPGI[key] = value;
                    uVar54 = (uVar54) + (1);
                } while ((uVar54) != (uVar2));
            }
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_USER_PLACEMENT(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        string[,] this_00;
        string pSVar6;
        Dictionary<UPVector2, EDIRECTION> pDVar7;
        EDIRECTION IVar9;
        long lVar10;
        long uVar11;
        GameDefine.StageUserPlacementTableStr GVar12;
        GameDefine.UPVector2 key_00;
        GameDefine.UPVector2 key_01;
        GameDefine.UPVector2 key_02;

        var this_01 = this.BFMBPMNEKGL;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar6 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar6, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar11 = 0;
            do
            {
                lVar10 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar11, 0]);
                GVar12 = new();
                GVar12.mID = key;
                bVar1 = this.BFMBPMNEKGL.ContainsKey(key);
                if (bVar1)
                {
                    GVar12 = this.BFMBPMNEKGL[key];
                    pDVar7 = GVar12.mLocationInfoDictionary;
                    lVar10 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar11, 1]);
                    lVar10 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar11, 2]);
                    lVar10 = this_00.GetLength(1);
                    pSVar6 = this.SafeToString(this_00[uVar11, 3]);
                    bVar1 = pSVar6 == "UP";
                    if (bVar1)
                    {
                        IVar9 = EDIRECTION.DIRECTION_UP;
                    }
                    else
                    {
                        bVar1 = pSVar6 == "DOWN";
                        if (bVar1)
                        {
                            IVar9 = EDIRECTION.DIRECTION_DOWN;
                        }
                        else
                        {
                            bVar1 = pSVar6 == "LEFT";
                            if (bVar1)
                            {
                                IVar9 = EDIRECTION.DIRECTION_LEFT;
                            }
                            else
                            {
                                bVar1 = pSVar6 == "RIGHT";
                                IVar9 = EDIRECTION.DIRECTION_RIGHT;
                                if (!(bVar1))
                                {
                                    IVar9 = EDIRECTION.DIRECTION_UP;
                                }
                            }
                        }
                    }
                    key_00 = new(iVar3, iVar4);
                    bVar1 = pDVar7.ContainsKey(key_00);
                    if (!(bVar1))
                    {
                        key_01.y = iVar4;
                        key_01.x = iVar3;
                        pDVar7.Add(key_01, IVar9);
                    }
                    this.BFMBPMNEKGL[key] = GVar12;
                }
                else
                {
                    pDVar7 = new();
                    lVar10 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar11, 1]);
                    lVar10 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar11, 2]);
                    lVar10 = this_00.GetLength(1);
                    pSVar6 = this.SafeToString(this_00[uVar11, 3]);
                    bVar1 = pSVar6 == "UP";
                    if (bVar1)
                    {
                        IVar9 = EDIRECTION.DIRECTION_UP;
                    }
                    else
                    {
                        bVar1 = pSVar6 == "DOWN";
                        if (bVar1)
                        {
                            IVar9 = EDIRECTION.DIRECTION_DOWN;
                        }
                        else
                        {
                            bVar1 = pSVar6 == "LEFT";
                            if (bVar1)
                            {
                                IVar9 = EDIRECTION.DIRECTION_LEFT;
                            }
                            else
                            {
                                bVar1 = pSVar6 == "RIGHT";
                                IVar9 = EDIRECTION.DIRECTION_RIGHT;
                                if (!(bVar1))
                                {
                                    IVar9 = EDIRECTION.DIRECTION_UP;
                                }
                            }
                        }
                    }
                    key_02 = new(iVar3, iVar4);
                    pDVar7.Add(key_02, IVar9);
                    GVar12.mLocationInfoDictionary = pDVar7;
                    this.BFMBPMNEKGL.Add(key, GVar12);
                }
                uVar11 = (uVar11) + (1);
            } while ((uVar2) != (uVar11));
        }
        return;
    }

    public void LoadData_CSV_DUNGEON_WAVE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        string[,] this_00;
        List<WaveTableStr> pLVar17;
        string message;
        long lVar18;
        long uVar19;
        WaveTableStr auStack_b0;

        var this_01 = this.BNEDMFDMGGB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar19 = 0;
                do
                {
                    lVar18 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar19, 0]);
                    lVar18 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar19, 1]);
                    lVar18 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar19, 2]);
                    lVar18 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar19, 3]);
                    lVar18 = this_00.GetLength(1);
                    iVar6 = int.Parse(this_00[uVar19, 4]);
                    lVar18 = this_00.GetLength(1);
                    iVar7 = int.Parse(this_00[uVar19, 5]);
                    lVar18 = this_00.GetLength(1);
                    iVar8 = int.Parse(this_00[uVar19, 6]);
                    lVar18 = this_00.GetLength(1);
                    iVar9 = int.Parse(this_00[uVar19, 7]);
                    lVar18 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar19, 8]);
                    lVar18 = this_00.GetLength(1);
                    iVar11 = int.Parse(this_00[uVar19, 9]);
                    lVar18 = this_00.GetLength(1);
                    iVar12 = int.Parse(this_00[uVar19, 10]);
                    lVar18 = this_00.GetLength(1);
                    iVar13 = int.Parse(this_00[uVar19, 0xb]);
                    lVar18 = this_00.GetLength(1);
                    iVar14 = int.Parse(this_00[uVar19, 0xc]);
                    lVar18 = this_00.GetLength(1);
                    iVar15 = int.Parse(this_00[uVar19, 0xd]);
                    bVar1 = this.BNEDMFDMGGB.ContainsKey(key);
                    if (bVar1)
                    {
                        pLVar17 = this.BNEDMFDMGGB[key];
                        auStack_b0 = new();
                        auStack_b0.mMapTableID = 0;
                        auStack_b0.mEnemyAI = 0;
                        auStack_b0.mTurnLimit = 0;
                        auStack_b0.mUserAP = 0;
                        auStack_b0.mEnemyAP = 0;
                        auStack_b0.mTableID = key;
                        auStack_b0.mTotalWave = iVar3;
                        auStack_b0.mWaveCount = iVar4;
                        auStack_b0.mCharacterID = iVar5;
                        auStack_b0.mIsAppear = (iVar6) != (0);
                        auStack_b0.mDefaultGrade = iVar7;
                        auStack_b0.mDefaultSkillIndex = iVar8;
                        auStack_b0.mStartStatLevel = iVar9;
                        auStack_b0.mLevelUp = iVar10;
                        auStack_b0.mStatUpAttack = iVar11;
                        auStack_b0.mStatUpDefense = iVar12;
                        auStack_b0.mStatUpHp = iVar13;
                        auStack_b0.mStatUpCoopAttack = iVar14;
                        auStack_b0.mUiOrder = iVar15;
                        pLVar17.Add(auStack_b0);
                    }
                    else
                    {
                        pLVar17 = new();
                        auStack_b0 = new();
                        auStack_b0.mMapTableID = 0;
                        auStack_b0.mEnemyAI = 0;
                        auStack_b0.mTurnLimit = 0;
                        auStack_b0.mUserAP = 0;
                        auStack_b0.mEnemyAP = 0;
                        auStack_b0.mTableID = key;
                        auStack_b0.mTotalWave = iVar3;
                        auStack_b0.mWaveCount = iVar4;
                        auStack_b0.mCharacterID = iVar5;
                        auStack_b0.mIsAppear = (iVar6) != (0);
                        auStack_b0.mDefaultGrade = iVar7;
                        auStack_b0.mDefaultSkillIndex = iVar8;
                        auStack_b0.mStartStatLevel = iVar9;
                        auStack_b0.mLevelUp = iVar10;
                        auStack_b0.mStatUpAttack = iVar11;
                        auStack_b0.mStatUpDefense = iVar12;
                        auStack_b0.mStatUpHp = iVar13;
                        auStack_b0.mStatUpCoopAttack = iVar14;
                        auStack_b0.mUiOrder = iVar15;
                        pLVar17.Add(auStack_b0);
                        this.BNEDMFDMGGB.Add(key, pLVar17);
                    }
                    uVar19 = (uVar19) + (1);
                } while ((uVar2) != (uVar19));
            }
        }
        return;
    }

    public void LoadData_CSV_EQUIPMENT_COSTUME(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        string[,] this_00;
        string pSVar11;
        long lVar12;
        string pSVar13;
        long uVar14;
        string pSVar15;
        string pSVar16;
        string pSVar17;
        GameDefine.EquipmentCostumeTableStr auStack_b0;

        var this_01 = this.mEquipmentCostumeDictionary;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar11 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar11, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar14 = 0;
            do
            {
                lVar12 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar14, 0]);
                lVar12 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar14, 1]);
                lVar12 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar14, 2]);
                lVar12 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar14, 3]);
                lVar12 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar14, 4]);
                lVar12 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar14, 5]);
                pSVar11 = this_00[uVar14, 6];
                pSVar15 = this_00[uVar14, 7];
                pSVar13 = this_00[uVar14, 8];
                pSVar16 = this_00[uVar14, 9];
                pSVar17 = this_00[uVar14, 10];
                iVar7 = int.Parse(this_00[uVar14, 0xb]);
                lVar12 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar14, 0xc]);
                auStack_b0 = new();
                auStack_b0.mCharRsc = 0;
                auStack_b0.mID = key;
                auStack_b0.mGrade = iVar2;
                auStack_b0.mSlot = iVar3;
                auStack_b0.mCharGroup = iVar4;
                auStack_b0.mMainOptionType = iVar5;
                auStack_b0.mMainOptionValue = iVar6;
                auStack_b0.mDescTitle = pSVar11;
                auStack_b0.mDescDetail = pSVar15;
                auStack_b0.mIcon = pSVar13;
                auStack_b0.mCharIcon = pSVar17;
                auStack_b0.mReleasePrice = iVar7;
                auStack_b0.mSellPrice = iVar8;
                auStack_b0.mCharRscStr = pSVar16;
                this.mEquipmentCostumeDictionary.Add(key, auStack_b0);
                uVar14 = (uVar14) + (1);
            } while ((uVar1) != (uVar14));
        }
        return;
    }

    public void LoadData_CSV_EQUIPMENT_COSTUME_SKILL_RSC(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        string[,] this_00;
        RscData pGVar5;
        List<RscData> this_01;
        string message;
        long lVar6;
        long uVar7;
        GameDefine.EquipmentCostumeSkillRscTableStr GVar8;

        var this_02 = this.EEKFADCGCBI;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar7, 0]);
                GVar8 = new();
                GVar8.mID = key;
                bVar1 = this.EEKFADCGCBI.ContainsKey(key);
                if (bVar1)
                {
                    GVar8 = this.EEKFADCGCBI[key];
                    pGVar5 = new();
                    lVar6 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar7, 1]);
                    pGVar5.mSkillID = iVar3;
                    lVar6 = this_00.GetLength(1);
                    pGVar5.mSkillRscIDStr = this_00[uVar7, 2];
                    lVar6 = this_00.GetLength(1);
                    pGVar5.mSkillIcon = this_00[uVar7, 3];
                    GVar8.mDataList.Add(pGVar5);
                    this.EEKFADCGCBI[key] = GVar8;
                }
                else
                {
                    this_01 = new();
                    pGVar5 = new();
                    lVar6 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar7, 1]);
                    pGVar5.mSkillID = iVar3;
                    lVar6 = this_00.GetLength(1);
                    pGVar5.mSkillRscIDStr = this_00[uVar7, 2];
                    lVar6 = this_00.GetLength(1);
                    pGVar5.mSkillIcon = this_00[uVar7, 3];
                    this_01.Add(pGVar5);
                    GVar8.mDataList = this_01;
                    this.EEKFADCGCBI.Add(key, GVar8);
                }
                uVar7 = (uVar7) + (1);
            } while ((uVar2) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_EQUIPMENT_GRADE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int key_00;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        string[,] this_00;
        Dictionary<int, EquipmentGradeTable> pDVar19;
        string message;
        long lVar20;
        Dictionary<int, Dictionary<int, EquipmentGradeTable>> this_01;
        long uVar21;
        GameDefine.EquipmentGradeTable GStack_a8;

        var this_02 = this.OLPEENHGFBN;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar21 = 0;
            do
            {
                lVar20 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar21, 0]);
                lVar20 = this_00.GetLength(1);
                key_00 = int.Parse(this_00[uVar21, 1]);
                lVar20 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar21, 3]);
                lVar20 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar21, 4]);
                lVar20 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar21, 5]);
                lVar20 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar21, 6]);
                lVar20 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar21, 7]);
                lVar20 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar21, 8]);
                lVar20 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar21, 9]);
                lVar20 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar21, 10]);
                lVar20 = this_00.GetLength(1);
                iVar11 = int.Parse(this_00[uVar21, 0xb]);
                lVar20 = this_00.GetLength(1);
                iVar12 = int.Parse(this_00[uVar21, 0xc]);
                lVar20 = this_00.GetLength(1);
                iVar13 = int.Parse(this_00[uVar21, 0xd]);
                lVar20 = this_00.GetLength(1);
                iVar14 = int.Parse(this_00[uVar21, 0xe]);
                lVar20 = this_00.GetLength(1);
                iVar15 = int.Parse(this_00[uVar21, 0xf]);
                lVar20 = this_00.GetLength(1);
                iVar16 = int.Parse(this_00[uVar21, 0x10]);
                lVar20 = this_00.GetLength(1);
                iVar17 = int.Parse(this_00[uVar21, 0x11]);
                bVar1 = this.OLPEENHGFBN.ContainsKey(key);
                if (!(bVar1))
                {
                    this_01 = this.OLPEENHGFBN;
                    pDVar19 = new();
                    this_01.Add(key, pDVar19);
                }
                pDVar19 = this.OLPEENHGFBN[key];
                GStack_a8 = new();
                GStack_a8.mId = key;
                GStack_a8.mEnchant_level = key_00;
                GStack_a8.mEnchant_price = iVar3;
                GStack_a8.mEnchant_max_level = iVar4;
                GStack_a8.mRelease_price = iVar5;
                GStack_a8.mRelease_price_01 = iVar6;
                GStack_a8.mRelease_price_02 = iVar7;
                GStack_a8.mRelease_price_03 = iVar8;
                GStack_a8.mRelease_price_04 = iVar9;
                GStack_a8.mSell_price = iVar10;
                GStack_a8.mExtract_price = iVar11;
                GStack_a8.mExtract_price_01 = iVar12;
                GStack_a8.mExtract_price_02 = iVar13;
                GStack_a8.mExtract_price_03 = iVar14;
                GStack_a8.mExtract_price_04 = iVar15;
                GStack_a8.mAwaken_price = iVar16;
                GStack_a8.mAwaken_set_piece = iVar17;
                pDVar19.Add(key_00, GStack_a8);
                uVar21 = (uVar21) + (1);
            } while ((uVar2) != (uVar21));
        }
        return;
    }

    public void LoadData_CSV_EQUIPMENT_MAIN(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        string[,] this_00;
        string pSVar19;
        string pSVar20;
        long lVar21;
        long uVar22;
        GameDefine.EquipmentMainStr auStack_c8;

        var this_01 = this.EGNLNNPMLDC;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar19 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar19, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar22 = 0;
                do
                {
                    lVar21 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar22, 0]);
                    lVar21 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar22, 1]);
                    lVar21 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar22, 2]);
                    lVar21 = this_00.GetLength(1);
                    pSVar19 = this.SafeToString(this_00[uVar22, 3]);
                    lVar21 = this_00.GetLength(1);
                    pSVar20 = this.SafeToString(this_00[uVar22, 4]);
                    lVar21 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar22, 5]);
                    lVar21 = this_00.GetLength(1);
                    iVar6 = int.Parse(this_00[uVar22, 6]);
                    lVar21 = this_00.GetLength(1);
                    iVar7 = int.Parse(this_00[uVar22, 7]);
                    lVar21 = this_00.GetLength(1);
                    iVar8 = int.Parse(this_00[uVar22, 8]);
                    lVar21 = this_00.GetLength(1);
                    iVar9 = int.Parse(this_00[uVar22, 9]);
                    lVar21 = this_00.GetLength(1);
                    iVar10 = int.Parse(this_00[uVar22, 10]);
                    lVar21 = this_00.GetLength(1);
                    iVar11 = int.Parse(this_00[uVar22, 0xb]);
                    lVar21 = this_00.GetLength(1);
                    iVar12 = int.Parse(this_00[uVar22, 0xc]);
                    lVar21 = this_00.GetLength(1);
                    iVar13 = int.Parse(this_00[uVar22, 0xd]);
                    lVar21 = this_00.GetLength(1);
                    iVar14 = int.Parse(this_00[uVar22, 0xe]);
                    lVar21 = this_00.GetLength(1);
                    iVar15 = int.Parse(this_00[uVar22, 0xf]);
                    lVar21 = this_00.GetLength(1);
                    iVar16 = int.Parse(this_00[uVar22, 0x11]);
                    lVar21 = this_00.GetLength(1);
                    iVar17 = int.Parse(this_00[uVar22, 0x12]);
                    bVar1 = this.EGNLNNPMLDC.ContainsKey(key);
                    if (bVar1)
                    {
                        pSVar19 = string.Concat("[EQUIPMENT_MAIN] already exist key : ", key.ToString());
                        LogClass.DebugLogError(pSVar19, null);
                    }
                    else
                    {
                        auStack_c8 = new();
                        auStack_c8.mSlot = (EEQUIPMENT_SLOT)iVar4;
                        auStack_c8.mNameDesStr = null;
                        auStack_c8.mResource = 0;
                        auStack_c8.mSetType = (EEQUIPMENT_SET_TYPE)iVar5;
                        auStack_c8.mPackageId = 0;
                        auStack_c8.mMainOptionType = (EEQUIPMENT_STAT_TYPE)iVar6;
                        auStack_c8.mID = key;
                        auStack_c8.mGrade = iVar3;
                        auStack_c8.mResourceStr = pSVar19;
                        auStack_c8.mNameDesIdStr = pSVar20;
                        auStack_c8.mMainOptionValue = iVar7;
                        auStack_c8.mPrefix_option_rate = iVar8;
                        auStack_c8.mOptionCount_id = iVar9;
                        auStack_c8.mOptionId = iVar10;
                        auStack_c8.mEnchant_option_id = iVar11;
                        auStack_c8.mAwaken_option_id = iVar12;
                        auStack_c8.mSetPieceId = iVar13;
                        auStack_c8.mSkill_id = iVar14;
                        auStack_c8.mEquipmentType = (EQUIPMENT_TYPE)iVar15;
                        auStack_c8.mEnchant_count = iVar16;
                        auStack_c8.mIsWorldBoss = (iVar17) == (1);
                        this.EGNLNNPMLDC.Add(key, auStack_c8);
                    }
                    uVar22 = (uVar22) + (1);
                } while ((uVar2) != (uVar22));
            }
        }
        return;
    }

    public void LoadData_CSV_EQUIPMENT_OPTION(string NKHOBNCEKHD)
    {
        bool bVar2;
        int uVar3;
        int key;
        EEQUIPMENT_STAT_TYPE key_00;
        int iVar4;
        int iVar5;
        string[,] this_00;
        Dictionary<EEQUIPMENT_STAT_TYPE, EquipmentOptionStr> pDVar7;
        string message;
        long lVar8;
        Dictionary<int, Dictionary<EEQUIPMENT_STAT_TYPE, EquipmentOptionStr>> this_02;
        long uVar9;
        GameDefine.EquipmentOptionStr value;

        var this_01 = this.NMNOLKNOFBF;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar3 = this_00.GetLength(0);
        if ((0) < (uVar3))
        {
            uVar9 = 0;
            do
            {
                lVar8 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar9, 0]);
                lVar8 = this_00.GetLength(1);
                key_00 = (EEQUIPMENT_STAT_TYPE)int.Parse(this_00[uVar9, 1]);
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar9, 2]);
                lVar8 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar9, 3]);
                bVar2 = this.NMNOLKNOFBF.ContainsKey(key);
                if (!(bVar2))
                {
                    this_02 = this.NMNOLKNOFBF;
                    pDVar7 = new();
                    this_02.Add(key, pDVar7);
                }
                value = new();
                value.mValueMax = iVar5;
                value.mValueMin = iVar4;
                pDVar7 = this.NMNOLKNOFBF[key];
                value.mID = key;
                value.mType = key_00;
                pDVar7.Add(key_00, value);
                uVar9 = (uVar9) + (1);
            } while ((uVar3) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_EQUIPMENT_OPTION_COUNT(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int key_00;
        int iVar3;
        string[,] this_00;
        Dictionary<int, EquipmentOptionCountStr> pDVar5;
        string message;
        long lVar6;
        Dictionary<int, Dictionary<int, EquipmentOptionCountStr>> this_02;
        long uVar7;
        GameDefine.EquipmentOptionCountStr value;

        var this_01 = this.NOMNDMGMFNF;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar7, 0]);
                lVar6 = this_00.GetLength(1);
                key_00 = int.Parse(this_00[uVar7, 1]);
                lVar6 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar7, 3]);
                bVar1 = this.NOMNDMGMFNF.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.NOMNDMGMFNF;
                    pDVar5 = new();
                    this_02.Add(key, pDVar5);
                }
                pDVar5 = this.NOMNDMGMFNF[key];
                value = new();
                value.mOption_count = key_00;
                value.mId = key;
                value.mOption_count_weight = iVar3;
                pDVar5.Add(key_00, value);
                uVar7 = (uVar7) + (1);
            } while ((uVar2) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_EQUIPMENT_RELIC(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int key_00;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        Dictionary<int, EquipmentRelicTable> pDVar8;
        string message;
        long uVar9;
        long lVar10;
        Dictionary<int, Dictionary<int, EquipmentRelicTable>> this_02;
        GameDefine.EquipmentRelicTable GStack_78;

        var this_01 = this.IHNJDKJNOCG;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar9 = 0;
            do
            {
                lVar10 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar9, 0]);
                lVar10 = this_00.GetLength(1);
                key_00 = int.Parse(this_00[uVar9, 1]);
                lVar10 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar9, 2]);
                lVar10 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar9, 3]);
                lVar10 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar9, 4]);
                lVar10 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar9, 5]);
                bVar1 = this.IHNJDKJNOCG.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.IHNJDKJNOCG;
                    pDVar8 = new();
                    this_02.Add(key, pDVar8);
                }
                pDVar8 = this.IHNJDKJNOCG[key];
                GStack_78 = new();
                GStack_78.mId = key;
                GStack_78.mBase_relic_option_count = key_00;
                GStack_78.mBase_core_id = iVar3;
                GStack_78.mBase_core_count = iVar4;
                GStack_78.mAdditional_item_id = iVar5;
                GStack_78.mAdditional_item_count = iVar6;
                pDVar8.Add(key_00, GStack_78);
                uVar9 = (uVar9) + (1);
            } while ((uVar2) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_EQUIPMENT_SET(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        EEQUIPMENT_SET_TYPE key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        string[,] this_00;
        int[] pIVar9;
        List<EquipmentSet> pLVar10;
        string message;
        long uVar11;
        long lVar12;
        long uVar13;
        Dictionary<EEQUIPMENT_SET_TYPE, List<EquipmentSet>> this_02;
        long uVar14;
        EquipmentSet auStack_80;

        var this_01 = this.OLNONPEIJPM;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar11 = 0;
                do
                {
                    lVar12 = this_00.GetLength(1);
                    key = (EEQUIPMENT_SET_TYPE)int.Parse(this_00[uVar11, 0]);
                    lVar12 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar11, 1]);
                    lVar12 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar11, 2]);
                    lVar12 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar11, 3]);
                    lVar12 = this_00.GetLength(1);
                    iVar6 = int.Parse(this_00[uVar11, 4]);
                    pIVar9 = new int[5];
                    uVar14 = 0;
                    do
                    {
                        uVar13 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar11, uVar14 + 5]);
                        uVar13 = (uVar14) + (1);
                        pIVar9[uVar14] = iVar7;
                        uVar14 = uVar13;
                    } while ((uVar13) != (5));
                    bVar1 = this.OLNONPEIJPM.ContainsKey(key);
                    if (!(bVar1))
                    {
                        this_02 = this.OLNONPEIJPM;
                        pLVar10 = new();
                        this_02.Add(key, pLVar10);
                    }
                    pLVar10 = this.OLNONPEIJPM[key];
                    auStack_80 = new();
                    auStack_80.mId = key;
                    auStack_80.mType = (EEQUIPMENT_SET_TYPE)iVar4;
                    auStack_80.mVolume = iVar3;
                    auStack_80.mValue = iVar5;
                    auStack_80.mSkilId = iVar6;
                    auStack_80.mSet_weights = pIVar9;
                    pLVar10.Add(auStack_80);
                    uVar11 = (uVar11) + (1);
                } while ((uVar11) != (uVar2));
            }
        }
        return;
    }

    public void LoadData_CSV_FRIENDSHIP(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        string[,] this_00;
        string pSVar6;
        long lVar7;
        long uVar8;
        FriendshipStr auStack_78;

        var this_01 = this.FKODEKGDLCI;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar6 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar6, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar8, 2]);
                lVar7 = this_00.GetLength(1);
                pSVar6 = this.SafeToString(this_00[uVar8, 3]);
                auStack_78 = new();
                auStack_78.mId = iVar2;
                auStack_78.mValue = iVar3;
                auStack_78.mMailLimitDay = iVar4;
                auStack_78.mMailText = pSVar6;
                this.FKODEKGDLCI.Add(auStack_78);
                uVar8 = (uVar8) + (1);
            } while ((uVar1) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_GAME(string NKHOBNCEKHD)
    {
        bool bVar2;
        int uVar3;
        int key;
        int key_00;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        Dictionary<int, GameTableDataStr> this_01;
        string message;
        long lVar8;
        long uVar9;
        GameDefine.GameTableStr GVar10;
        GameDefine.GameTableDataStr value;
        GameDefine.GameTableDataStr value_00;

        var this_02 = this.HJLJJLKDBJJ;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar3 = this_00.GetLength(0);
        if ((0) < (uVar3))
        {
            uVar9 = 0;
            do
            {
                lVar8 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar9, 0]);
                lVar8 = this_00.GetLength(1);
                key_00 = int.Parse(this_00[uVar9, 1]);
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar9, 2]);
                lVar8 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar9, 3]);
                lVar8 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar9, 4]);
                bVar2 = this.HJLJJLKDBJJ.ContainsKey(key);
                if (bVar2)
                {
                    GVar10 = this.HJLJJLKDBJJ[key];
                    value = new();
                    value.mValue02 = iVar5;
                    value.mValue01 = iVar4;
                    value.mValue03 = iVar6;
                    GVar10.mDict_DataByType.Add(key_00, value);
                }
                else
                {
                    this_01 = new();
                    value_00 = new();
                    value_00.mValue02 = iVar5;
                    value_00.mValue01 = iVar4;
                    value_00.mValue03 = iVar6;
                    this_01.Add(key_00, value_00);
                    GVar10 = new();
                    GVar10.mDict_DataByType = this_01;
                    GVar10.mTableID = 0;
                    this.HJLJJLKDBJJ.Add(key, GVar10);
                }
                uVar9 = (uVar9) + (1);
            } while ((uVar3) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_GOODS(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        string[,] this_00;
        string pSVar4;
        string pSVar5;
        string pSVar6;
        string pSVar7;
        GameDefine.GoodsStr method_00;
        long lVar8;
        long uVar9;
        GameDefine.GoodsStr iStack_a8;

        var this_01 = this.PKIKOOCDKFP;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar4 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar4, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar9 = 0;
            do
            {
                lVar8 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar9, 0]);
                lVar8 = this_00.GetLength(1);
                pSVar4 = this.SafeToString(this_00[uVar9, 1]);
                lVar8 = this_00.GetLength(1);
                pSVar5 = this.SafeToString(this_00[uVar9, 2]);
                lVar8 = this_00.GetLength(1);
                iVar2 = this.SafeToInt32(this_00[uVar9, 3]);
                lVar8 = this_00.GetLength(1);
                pSVar6 = this.SafeToString(this_00[uVar9, 4]);
                lVar8 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar9, 5]);
                iStack_a8 = new();
                iStack_a8.mResourceID = 0;
                iStack_a8.mReward_ResourceId = 0;
                iStack_a8.mNameDesStr = null;
                iStack_a8.mDescriptionStr = null;
                iStack_a8.mID = key;
                iStack_a8.mResourceIDStr = pSVar4;
                iStack_a8.mReward_ResourceIdStr = pSVar5;
                iStack_a8.mLimit = iVar2;
                iStack_a8.mNameDesIDStr = pSVar6;
                iStack_a8.mDescriptionIDStr = pSVar7;
                this.PKIKOOCDKFP.Add(key, iStack_a8);
                uVar9 = (uVar9) + (1);
            } while ((uVar1) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_GUARDIAN_MISSION(string NKHOBNCEKHD)
    {
        int DACPJPKFMAG;
        int uVar1;
        string[,] this_00;
        bool uVar5;
        long plVar6;
        string message;
        long lVar8;
        List<GuardianMissionStr> this_02;
        long uVar9;
        GuardianMissionStr aEStack_180;
        GuardianMissionStr iStack_138;
        GuardianMissionStr auStack_ec;

        var this_01 = this.CLLPIFMECPA;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar9 = 0;
                do
                {
                    iStack_138 = new();
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mID = this.SafeToInt32(this_00[uVar9, 0]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mSetID = this.SafeToInt32(this_00[uVar9, 1]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mGroupID = this.SafeToInt32(this_00[uVar9, 2]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mTitle = this.SafeToString(this_00[uVar9, 3]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mIconRes = this.SafeToString(this_00[uVar9, 4]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mOpenCondition = this.SafeToInt32(this_00[uVar9, 5]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mOpenValue = this.SafeToInt32(this_00[uVar9, 6]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mConditionMode = this.SafeToInt32(this_00[uVar9, 7]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mConditionType = this.SafeToInt32(this_00[uVar9, 8]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mConditionValue = this.SafeToInt32(this_00[uVar9, 9]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mRewardID = this.SafeToInt32(this_00[uVar9, 10]);
                    lVar8 = this_00.GetLength(1);
                    iStack_138.mPoint = this.SafeToInt32(this_00[uVar9, 0xb]);
                    DACPJPKFMAG = iStack_138.mID;
                    GuardianMissionStr GStack_a8 = this.GetGuardianMission(DACPJPKFMAG);
                    aEStack_180 = new();
                    uVar5 = aEStack_180.Equals(GStack_a8);
                    if (uVar5)
                    {
                        this_02 = this.CLLPIFMECPA;
                        this_02.Add(iStack_138);
                    }
                    uVar9 = (uVar9) + (1);
                } while ((uVar1) != (uVar9));
            }
        }
        return;
    }

    public void LoadData_CSV_GUARDIAN_MISSION_REWARD(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        string pSVar8;
        string pSVar9;
        long uVar10;
        long lVar11;
        GuardianMissionRewardStr auStack_88;

        var this_01 = this.JGIJNPHKJIO;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar8 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar8, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar10 = 0;
            do
            {
                lVar11 = this_00.GetLength(1);
                iVar2 = this.SafeToInt32(this_00[uVar10, 0]);
                lVar11 = this_00.GetLength(1);
                iVar3 = this.SafeToInt32(this_00[uVar10, 1]);
                lVar11 = this_00.GetLength(1);
                iVar4 = this.SafeToInt32(this_00[uVar10, 2]);
                lVar11 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar10, 3]);
                lVar11 = this_00.GetLength(1);
                pSVar9 = this.SafeToString(this_00[uVar10, 4]);
                lVar11 = this_00.GetLength(1);
                iVar5 = this.SafeToInt32(this_00[uVar10, 5]);
                lVar11 = this_00.GetLength(1);
                iVar6 = this.SafeToInt32(this_00[uVar10, 6]);
                auStack_88 = new();
                auStack_88.mID = iVar2;
                auStack_88.mSetID = iVar3;
                auStack_88.mGroupID = iVar4;
                auStack_88.mTitle = pSVar8;
                auStack_88.mIconRes = pSVar9;
                auStack_88.mRewardID = iVar5;
                auStack_88.mPoint = iVar6;
                this.JGIJNPHKJIO.Add(auStack_88);
                uVar10 = (uVar10) + (1);
            } while ((uVar1) != (uVar10));
        }
        return;
    }

    public void LoadData_CSV_GUILD_ATTENDANCE(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string pSVar7;
        long lVar8;
        long uVar9;
        GuildAttendanceStr GStack_80;

        var this_01 = this.CCMBIGLDABF;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar9 = 0;
            do
            {
                lVar8 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar9, 0]);
                lVar8 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar9, 1]);
                lVar8 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar9, 2]);
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar9, 3]);
                lVar8 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar9, 4]);
                GStack_80 = new();
                GStack_80.mDescription = null;
                GStack_80.mId = iVar2;
                GStack_80.mNum = iVar3;
                GStack_80.mDescriptionId = pSVar7;
                GStack_80.mReward_1 = iVar4;
                GStack_80.mReward_2 = iVar5;
                this.CCMBIGLDABF.Add(GStack_80);
                uVar9 = (uVar9) + (1);
            } while ((uVar1) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_GUILD_BATTLE(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        string[,] this_00;
        string message;
        long lVar10;
        long uVar11;
        GameDefine.GuildBattleTableDataStr GStack_80;

        var this_01 = this.MMMJFGKFPPI;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar11 = 0;
            do
            {
                lVar10 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar11, 0]);
                lVar10 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar11, 1]);
                lVar10 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar11, 2]);
                lVar10 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar11, 3]);
                lVar10 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar11, 4]);
                lVar10 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar11, 5]);
                lVar10 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar11, 6]);
                lVar10 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar11, 7]);
                GStack_80 = new();
                GStack_80.mOpenDay = key;
                GStack_80.mBattleScale = iVar2;
                GStack_80.mStageBoss = iVar3;
                GStack_80.mStageRook = iVar4;
                GStack_80.mStageBishop = iVar5;
                GStack_80.mStageKing = iVar6;
                GStack_80.mStageKnight = iVar7;
                GStack_80.mStageQueen = iVar8;
                this.MMMJFGKFPPI.Add(key, GStack_80);
                uVar11 = (uVar11) + (1);
            } while ((uVar1) != (uVar11));
        }
        return;
    }

    public void LoadData_CSV_GUILD_BATTLE_PVP(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int uVar7;
        string[,] this_00;
        List<int> this_01;
        List<int> this_02;
        string message;
        long uVar9;
        long lVar10;
        GameDefine.GuildBattlePvp auStack_90;

        var this_03 = this.FNPFHEPHCPD;
        this_03.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar9 = 0;
            do
            {
                lVar10 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar9, 0]);
                lVar10 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar9, 1]);
                lVar10 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar9, 2]);
                lVar10 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar9, 3]);
                lVar10 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar9, 4]);
                this_01 = new();
                lVar10 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar9, 5]);
                this_01.Add(iVar6);
                lVar10 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar9, 6]);
                this_01.Add(iVar6);
                this_02 = new();
                lVar10 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar9, 7]);
                this_02.Add(iVar6);
                lVar10 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar9, 8]);
                this_02.Add(iVar6);
                lVar10 = this_00.GetLength(1);
                uVar7 = int.Parse(this_00[uVar9, 9]);
                auStack_90 = new();
                auStack_90.mGuildGrade = key;
                auStack_90.mMinGradePercent = iVar2;
                auStack_90.mMaxGradePercent = iVar3;
                auStack_90.mMinusScore = iVar4;
                auStack_90.mBasePoint = iVar5;
                auStack_90.mRevisedPointWinList = this_01;
                auStack_90.mRevisedPointDefeatList = this_02;
                auStack_90.mSuccessivePoint = uVar7;
                this.FNPFHEPHCPD.Add(key, auStack_90);
                uVar9 = (uVar9) + (1);
            } while ((uVar1) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_GUILD_BATTLE_SLOT(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        string[,] this_00;
        string message;
        long lVar6;
        long uVar7;
        GameDefine.GuildBattleSlot value;

        var this_01 = this.PDNEIMGGDMA;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar7, 0]);
                lVar6 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar7, 1]);
                lVar6 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar7, 2]);
                lVar6 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar7, 3]);
                value = new();
                value.mFormation_order = iVar4;
                value.mSlot = iVar3;
                value.mRange_type = iVar2;
                value.mId = key;
                this.PDNEIMGGDMA.Add(key, value);
                uVar7 = (uVar7) + (1);
            } while ((uVar1) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_GUILD_SCORE_BONUS(string NKHOBNCEKHD)
    {
        GameDefine.GuildScoreBonus value;
        int uVar1;
        int key;
        int iVar2;
        string[,] this_00;
        string message;
        long lVar4;
        long uVar5;

        var this_01 = this.DAKFFLCFKBK;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar5 = 0;
            do
            {
                lVar4 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar5, 0]);
                lVar4 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar5, 1]);
                value = new();
                value.mBonus_value = iVar2;
                value.mId = key;
                this.DAKFFLCFKBK.Add(key, value);
                uVar5 = (uVar5) + (1);
            } while ((uVar1) != (uVar5));
        }
        return;
    }

    public void LoadData_CSV_GUILDBATTLE_REWARD(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        string[,] this_00;
        List<GuildBattleReward> pLVar13;
        string message;
        long lVar14;
        Dictionary<int, List<GuildBattleReward>> this_02;
        long uVar15;
        GuildBattleReward GStack_88;

        var this_01 = this.MALLCLJOCOJ;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar15 = 0;
            do
            {
                lVar14 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar15, 0]);
                lVar14 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar15, 1]);
                lVar14 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar15, 2]);
                lVar14 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar15, 3]);
                lVar14 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar15, 4]);
                lVar14 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar15, 5]);
                lVar14 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar15, 6]);
                lVar14 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar15, 7]);
                lVar14 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar15, 8]);
                lVar14 = this_00.GetLength(1);
                iVar11 = int.Parse(this_00[uVar15, 9]);
                bVar1 = this.MALLCLJOCOJ.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.MALLCLJOCOJ;
                    pLVar13 = new();
                    this_02.Add(key, pLVar13);
                }
                pLVar13 = this.MALLCLJOCOJ[key];
                GStack_88 = new();
                GStack_88.mId = key;
                GStack_88.mGrade = iVar3;
                GStack_88.mUpper_rank = iVar4;
                GStack_88.mLower_rank = iVar5;
                GStack_88.mReward_1 = iVar6;
                GStack_88.mReward_2 = iVar7;
                GStack_88.mSlotCoin = iVar8;
                GStack_88.mBossCoin = iVar9;
                GStack_88.mDefenceCoin = iVar10;
                GStack_88.mVictiryCoin = iVar11;
                pLVar13.Add(GStack_88);
                uVar15 = (uVar15) + (1);
            } while ((uVar2) != (uVar15));
        }
        return;
    }

    public void LoadData_CSV_HELP(string NKHOBNCEKHD)
    {
        InnerHelpStr ppSVar1;
        bool bVar2;
        int uVar3;
        int key;
        int iVar4;
        string[,] this_00;
        InnerHelpStr[] pGVar5;
        string pSVar7;
        char[] separator;
        string[] pSVar8;
        string value;
        string pSVar9;
        long lVar10;
        long uVar11;
        string pSVar12;
        long uVar13;
        string pSVar14;
        long uVar15;
        long uVar16;
        GameDefine.HelpStr iStack_88;

        var this_01 = this.GJMFBGLICOL;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
            return;
        }
        uVar3 = this_00.GetLength(0);
        if ((0) < (uVar3))
        {
            uVar15 = 0;
            do
            {
                pGVar5 = new InnerHelpStr[5];
                lVar10 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar15, 0]);
                lVar10 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar15, 1]);
                uVar13 = 0;
                lVar10 = 0;
                uVar16 = 4;
                do
                {
                    uVar11 = this_00.GetLength(1);
                    pSVar14 = this_00[uVar15, uVar16 - 2];
                    separator = new char[1];
                    separator[0] = '#';
                    pSVar8 = pSVar14.Split(separator);
                    if ((pSVar8) == (null))
                    {
                        pSVar12 = string.Empty;
                        pSVar14 = pSVar12;
                    }
                    else
                    {
                        pSVar12 = pSVar8[0];
                        if ((pSVar8.Length) < (2))
                        {
                            pSVar14 = string.Empty;
                        }
                        else
                        {
                            pSVar14 = pSVar8[1];
                        }
                    }
                    uVar11 = this_00.GetLength(1);
                    value = this.SafeToString(this_00[uVar15, uVar16 - 1]);
                    bVar2 = string.IsNullOrEmpty(value);
                    if (bVar2)
                    {
                        value = String.Empty;
                    }
                    else
                    {
                        iVar4 = value.Length;
                        if ((iVar4) < (2))
                        {
                            value = string.Empty;
                        }
                    }
                    uVar11 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar15, uVar16]);
                    uVar13 = (uVar13) + (1);
                    ppSVar1 = pGVar5[lVar10];
                    uVar16 = (uVar16) + (3);
                    lVar10 = (lVar10) + 1;
                    ppSVar1.mSubTitleDescriptionIDStr = value;
                    ppSVar1.mDescriptionIDStr = pSVar9;
                    ppSVar1.mAtlasStr = pSVar12;
                    ppSVar1.mSpriteStr = pSVar14;
                    ppSVar1.mDescritionStr = null;
                    ppSVar1.mSubTitleDescriptionStr = null;
                    pGVar5[lVar10 - 1] = ppSVar1;
                } while ((uVar13) != (5));
                lVar10 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar15, 0x11]);
                iStack_88 = new();
                iStack_88.mHelpTitleDescription = null;
                iStack_88.mID = key;
                iStack_88.mHelpTitleDescriptionID = pSVar7;
                iStack_88.mBattle_hide = iVar4;
                iStack_88.mInnerDataArray = pGVar5;
                this.GJMFBGLICOL.Add(key, iStack_88);
                uVar15 = (uVar15) + (1);
            } while ((uVar15) != (uVar3));
        }
        return;
    }

    public void LoadData_CSV_ITEM(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        EITEM_TYPE BVar2;
        int iVar3;
        string[,] this_00;
        string pSVar5;
        string pSVar6;
        string pSVar7;
        string pSVar8;
        long lVar9;
        long uVar10;
        Dictionary<int, ItemTableStr> this_02;
        ItemTableStr auStack_b0;

        var this_01 = this.FBMBIEOKOKO;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar5 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar5, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar10 = 0;
                do
                {
                    lVar9 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar10, 0]);
                    lVar9 = this_00.GetLength(1);
                    BVar2 = this.SafeToEnum<GameDefine.EITEM_TYPE>(this_00[uVar10, 1]);
                    lVar9 = this_00.GetLength(1);
                    pSVar5 = this.SafeToString(this_00[uVar10, 2]);
                    lVar9 = this_00.GetLength(1);
                    pSVar6 = this.SafeToString(this_00[uVar10, 4]);
                    lVar9 = this_00.GetLength(1);
                    pSVar7 = this.SafeToString(this_00[uVar10, 5]);
                    lVar9 = this_00.GetLength(1);
                    pSVar8 = this.SafeToString(this_00[uVar10, 6]);
                    lVar9 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar10, 7]);
                    this_02 = this.FBMBIEOKOKO;
                    auStack_b0 = new();
                    auStack_b0.mType = BVar2;
                    auStack_b0.mCommonRscTableId = 0;
                    auStack_b0.mNameStr = null;
                    auStack_b0.mDescriptionStr = null;
                    auStack_b0.mDrop_infoStr = null;
                    auStack_b0.mTableID = key;
                    auStack_b0.mCommonRscTableIDStr = pSVar5;
                    auStack_b0.mNameDescriptionIDStr = pSVar6;
                    auStack_b0.mDescriptionTableIDStr = pSVar7;
                    auStack_b0.mDrop_infoTableIdStr = pSVar8;
                    auStack_b0.mPackageId = iVar3;
                    this_02.Add(key, auStack_b0);
                    uVar10 = (uVar10) + (1);
                } while ((uVar1) != (uVar10));
            }
        }
        return;
    }

    public void LoadData_CSV_ITEM_LVUP_MATERIAL(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        string[,] this_00;
        string message;
        long lVar5;
        long uVar6;
        GameDefine.ItemLvUpMaterialTable value;

        var this_01 = this.GEFMBGFIFIN;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                lVar5 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar6, 0]);
                lVar5 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar6, 1]);
                lVar5 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar6, 2]);
                value = new();
                value.mPrice = iVar2;
                value.mID = key;
                value.mExp = iVar3;
                this.GEFMBGFIFIN.Add(key, value);
                uVar6 = (uVar6) + (1);
            } while ((uVar1) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_ITEM_BOOST(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        string[,] this_00;
        long iVar5;
        string message;
        long lVar6;
        long uVar7;
        GameDefine.itemBoostInfo auStack_78;

        var this_01 = this.JKCJABBBNIF;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar7, 0]);
                lVar6 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar7, 1]);
                lVar6 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar7, 2]);
                lVar6 = this_00.GetLength(1);
                iVar5 = long.Parse(this_00[uVar7, 3]);
                auStack_78 = new();
                auStack_78.mID = key;
                auStack_78.mType = iVar2;
                auStack_78.mHourTime = iVar3;
                auStack_78.mSecTime = iVar5;
                this.JKCJABBBNIF.Add(key, auStack_78);
                uVar7 = (uVar7) + (1);
            } while ((uVar1) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_LETTER_COLLECTALL(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        string[,] this_00;
        string message;
        long lVar5;
        long uVar6;

        var this_01 = this.OGFCGMPAPEJ;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                lVar5 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar6, 0]);
                lVar5 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar6, 1]);
                LetterCollectAllStr value = new();
                value.mType = (EGAME_GOODS_TYPE)iVar2;
                value.mId = iVar3;
                this.OGFCGMPAPEJ.Add(value, true);
                uVar6 = (uVar6) + (1);
            } while ((uVar1) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_LEVELUP_PACKAGE(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        string[,] this_00;
        string message;
        long lVar6;
        long uVar7;
        LevelupPackageStr item;

        var this_01 = this.ICAGIOFFKCC;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar7, 0]);
                lVar6 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar7, 1]);
                lVar6 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar7, 2]);
                item = new();
                item.mUserLevel = iVar3;
                item.mShopId = iVar2;
                item.mPackageId = iVar4;
                this.ICAGIOFFKCC.Add(item);
                uVar7 = (uVar7) + (1);
            } while ((uVar1) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_LOADING(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string pSVar7;
        string pSVar8;
        long lVar9;
        long uVar10;
        LoadingTable GStack_80;

        var this_01 = this.BCAJNCLNHKO;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar10 = 0;
            do
            {
                lVar9 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar10, 0]);
                lVar9 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar10, 1]);
                lVar9 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar10, 2]);
                lVar9 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 3]);
                lVar9 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar10, 4]);
                lVar9 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar10, 5]);
                GStack_80 = new();
                GStack_80.mId = pSVar7;
                GStack_80.mLevel_min = iVar2;
                GStack_80.mLevel_max = iVar3;
                GStack_80.mCondition = (LoadingTable.CONDITION)iVar4;
                GStack_80.mContdition_value = iVar5;
                GStack_80.mDescription = pSVar8;
                this.BCAJNCLNHKO.Add(GStack_80);
                uVar10 = (uVar10) + (1);
            } while ((uVar1) != (uVar10));
        }
        return;
    }

    public void LoadData_CSV_LOADING_RSC(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        string pSVar8;
        string pSVar9;
        string pSVar10;
        long lVar11;
        long uVar12;
        Loading_rscTable auStack_90;

        var this_01 = this.CIJHLNAJAIB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar8 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar8, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar12 = 0;
            do
            {
                lVar11 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar12, 0]);
                lVar11 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar12, 1]);
                lVar11 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar12, 2]);
                lVar11 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar12, 3]);
                lVar11 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar12, 4]);
                lVar11 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar12, 5]);
                lVar11 = this_00.GetLength(1);
                pSVar9 = this.SafeToString(this_00[uVar12, 6]);
                lVar11 = this_00.GetLength(1);
                pSVar10 = this.SafeToString(this_00[uVar12, 7]);
                auStack_90 = new();
                auStack_90.mId = pSVar8;
                auStack_90.mLevel_min = iVar2;
                auStack_90.mLevel_max = iVar3;
                auStack_90.mCondition = (Loading_rscTable.CONDITION)iVar4;
                auStack_90.mCondition_value = iVar5;
                auStack_90.mChar_id = iVar6;
                auStack_90.mChar_rsc = pSVar9;
                auStack_90.mTitle_Desc = pSVar10;
                this.CIJHLNAJAIB.Add(auStack_90);
                uVar12 = (uVar12) + (1);
            } while ((uVar1) != (uVar12));
        }
        return;
    }

    public void LoadData_CSV_LOBBY_UI_ORDER(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        string[,] this_00;
        Type enumType;
        string message;
        long lVar5;
        long uVar6;
        LobbyIconOrder.eLobbyIconOrder IVar7;
        GameDefine.LobbyIconOrder auStack_80;

        var this_01 = this.MDGBAMHGHIL;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar6 = 0;
                do
                {
                    lVar5 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar6, 0]);
                    lVar5 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar6, 1]);
                    var mUseTime = (iVar3) == (1);
                    lVar5 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar6, 2]);
                    enumType = typeof(LobbyIconOrder.eLobbyIconOrder);
                    bVar1 = Enum.IsDefined(enumType, key);
                    IVar7 = (eLobbyIconOrder)key;
                    if (!(bVar1))
                    {
                        IVar7 = eLobbyIconOrder.BTN_NONE;
                    }
                    var mUsePurchase = (iVar3) == (1);
                    bVar1 = this.MDGBAMHGHIL.ContainsKey((eLobbyIconOrder)key);
                    if (!(bVar1))
                    {
                        auStack_80 = new();
                        auStack_80.mIconType = (int)IVar7;
                        auStack_80.mUsePurchase = mUsePurchase;
                        auStack_80.mUseTime = mUseTime;
                        auStack_80.mRemainTime = 0;
                        this.MDGBAMHGHIL.Add((eLobbyIconOrder)key, auStack_80);
                    }
                    uVar6 = (uVar6) + (1);
                } while ((uVar2) != (uVar6));
            }
        }
        return;
    }

    public void LoadData_CSV_LOGIN_REWARD(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        string[,] this_00;
        string message;
        long lVar5;
        long uVar6;
        LoginRewardStr item;

        var this_01 = this.FNKGMMBIGPA;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                lVar5 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar6, 0]);
                lVar5 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar6, 1]);
                lVar5 = this_00.GetLength(1);
                var method_00 = this.SafeToString(this_00[uVar6, 2]);
                item = new();
                item.mRewardID = iVar3;
                item.mID = iVar2;
                item.mGoodsNameDescID = method_00;
                this.FNKGMMBIGPA.Add(item);
                uVar6 = (uVar6) + (1);
            } while ((uVar1) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_MAGIC_SHOP_UNLOCKPRICE(string NKHOBNCEKHD)
    {
        long uVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string message;
        long lVar7;
        long uVar8;
        MagicShopUnlockPriceStr item;

        var this_01 = this.OKPNOCHPELI;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar8, 2]);
                item.mPriceValue = iVar5;
                item.mId = iVar3;
                item.mPriceType = (EGAME_GOODS_TYPE)iVar4;
                this.OKPNOCHPELI.Add(item);
                uVar8 = (uVar8) + (1);
            } while ((uVar2) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_MANUFACTURING(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        string[,] this_00;
        string pSVar12;
        string pSVar13;
        string pSVar14;
        string pSVar15;
        ManufacturingTable value;
        long lVar16;
        long uVar17;
        ManufacturingTable GStack_b0;

        var this_01 = this.AEHDOCPLKEJ;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar12 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar12, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar17 = 0;
            do
            {
                lVar16 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar17, 0]);
                lVar16 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar17, 1]);
                lVar16 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar17, 2]);
                lVar16 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar17, 3]);
                lVar16 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar17, 4]);
                lVar16 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar17, 5]);
                lVar16 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar17, 6]);
                lVar16 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar17, 7]);
                lVar16 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar17, 8]);
                lVar16 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar17, 9]);
                lVar16 = this_00.GetLength(1);
                pSVar12 = this.SafeToString(this_00[uVar17, 10]);
                lVar16 = this_00.GetLength(1);
                pSVar13 = this.SafeToString(this_00[uVar17, 0xb]);
                lVar16 = this_00.GetLength(1);
                pSVar14 = this.SafeToString(this_00[uVar17, 0xc]);
                lVar16 = this_00.GetLength(1);
                pSVar15 = this.SafeToString(this_00[uVar17, 0xd]);
                GStack_b0 = new();
                GStack_b0.mManufacturing_rsc1_common = 0;
                GStack_b0.mManufacturing_rsc2_common = 0;
                GStack_b0.mId = key;
                GStack_b0.mBase_material_type = iVar2;
                GStack_b0.mBase_material_id = iVar3;
                GStack_b0.mBase_material_count = iVar4;
                GStack_b0.mAdditional_material_type = iVar5;
                GStack_b0.mAdditional_material_id = iVar6;
                GStack_b0.mAdditional_material_count = iVar7;
                GStack_b0.mManufacturing_price = iVar8;
                GStack_b0.mResult = iVar9;
                GStack_b0.mManufacturing_type = (EMANUFACTURING_TYPE)iVar10;
                GStack_b0.mManufacturing_title = pSVar12;
                GStack_b0.mManufacturing_info = pSVar13;
                GStack_b0.mManufacturing_rsc1 = pSVar14;
                GStack_b0.mManufacturing_rsc2 = pSVar15;
                this.AEHDOCPLKEJ.Add(key, GStack_b0);
                uVar17 = (uVar17) + (1);
            } while ((uVar1) != (uVar17));
        }
        return;
    }

    public void LoadData_CSV_NEXUS_LEVEL(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        string[,] this_00;
        List<NexusLevelTable> pLVar10;
        string message;
        long lVar11;
        long uVar12;
        Dictionary<int, List<NexusLevelTable>> this_02;
        NexusLevelTable auStack_80;

        var this_01 = this.HHFJOCMJEJB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar12 = 0;
                do
                {
                    lVar11 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar12, 0]);
                    lVar11 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar12, 1]);
                    lVar11 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar12, 2]);
                    lVar11 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar12, 3]);
                    lVar11 = this_00.GetLength(1);
                    iVar6 = int.Parse(this_00[uVar12, 4]);
                    lVar11 = this_00.GetLength(1);
                    iVar7 = int.Parse(this_00[uVar12, 5]);
                    lVar11 = this_00.GetLength(1);
                    iVar8 = int.Parse(this_00[uVar12, 6]);
                    bVar1 = this.HHFJOCMJEJB.ContainsKey(key);
                    if (!(bVar1))
                    {
                        this_02 = this.HHFJOCMJEJB;
                        pLVar10 = new();
                        this_02.Add(key, pLVar10);
                    }
                    pLVar10 = this.HHFJOCMJEJB[key];
                    auStack_80 = new();
                    auStack_80.mStat_type = (ECHAR_STAT_TYPE)iVar7;
                    auStack_80.mId = key;
                    auStack_80.mMin_stat_level = iVar3;
                    auStack_80.mMax_stat_level = iVar4;
                    auStack_80.mEvo_price = iVar5;
                    auStack_80.mStat_level = iVar6;
                    auStack_80.mStat_lvup_price = iVar8;
                    pLVar10.Add(auStack_80);
                    uVar12 = (uVar12) + (1);
                } while ((uVar2) != (uVar12));
            }
        }
        return;
    }

    public void LoadData_CSV_NEXUS_STAT(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        string[,] this_00;
        string message;
        long lVar6;
        long uVar7;
        ObscuredInt OVar8;
        ObscuredInt OVar9;
        ObscuredInt OVar10;
        ObscuredInt OVar11;
        ObscuredInt OVar12;
        ObscuredInt OVar13;
        ObscuredInt OVar14;
        ObscuredInt OVar15;
        NexusStatTableStr auStack_108;

        var this_01 = this.KIGEACBMLHO;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar7 = 0;
                do
                {
                    lVar6 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar7, 0]);
                    lVar6 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar7, 1]);
                    lVar6 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar7, 2]);
                    OVar8 = (iVar4);
                    lVar6 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar7, 3]);
                    OVar9 = (iVar4);
                    lVar6 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar7, 4]);
                    OVar10 = (iVar4);
                    lVar6 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar7, 5]);
                    OVar11 = (iVar4);
                    lVar6 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar7, 6]);
                    OVar12 = (iVar4);
                    lVar6 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar7, 7]);
                    OVar13 = (iVar4);
                    lVar6 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar7, 8]);
                    OVar14 = (iVar4);
                    lVar6 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar7, 9]);
                    OVar15 = (iVar4);
                    auStack_108 = new();
                    auStack_108.mStatTableInfo.mCriticalDefenseRate = 0;
                    auStack_108.mStatTableInfo.mCriticalDamageDecreaseRate = 0;
                    auStack_108.mGrade = iVar2;
                    auStack_108.mLevel = iVar3;
                    auStack_108.mStatTableInfo.mSpellHitRate = OVar14;
                    auStack_108.mStatTableInfo.mSpellResistanceRate = OVar15;
                    auStack_108.mStatTableInfo.mCriticalDamageRate = OVar13;
                    auStack_108.mStatTableInfo.mAttackValue = OVar8;
                    auStack_108.mStatTableInfo.mDefenseValue = OVar9;
                    auStack_108.mStatTableInfo.mCoopAttackValue = OVar10;
                    auStack_108.mStatTableInfo.mHPValue = OVar11;
                    auStack_108.mStatTableInfo.mCriticalRate = OVar12;
                    this.KIGEACBMLHO.Add(auStack_108);
                    uVar7 = (uVar7) + (1);
                } while ((uVar1) != (uVar7));
            }
        }
        return;
    }

    public void LoadData_CSV_NEXUS_UPGRADE(string NKHOBNCEKHD)
    {
        this.JLLKOHFLHIG.Clear();
        return;
    }

    public void LoadData_CSV_GAME_START_VALUE(string NKHOBNCEKHD)
    {
        return;
    }

    public void LoadData_CSV_DAILYPACK_REWARD(string NKHOBNCEKHD)
    {
        return;
    }

    public void LoadData_CSV_MAGIC_SHOP(string NKHOBNCEKHD)
    {
        return;
    }

    public void LoadData_CSV_NOTICE_REWARD(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string pSVar7;
        string pSVar8;
        string pSVar9;
        List<NoticeReward> pLVar10;
        long lVar11;
        long uVar12;
        Dictionary<int, List<NoticeReward>> this_02;
        NoticeReward GStack_88;

        var this_01 = this.IPMACLJNBNB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar12 = 0;
                do
                {
                    lVar11 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar12, 0]);
                    lVar11 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar12, 1]);
                    lVar11 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar12, 2]);
                    lVar11 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar12, 3]);
                    lVar11 = this_00.GetLength(1);
                    pSVar7 = this.SafeToString(this_00[uVar12, 4]);
                    lVar11 = this_00.GetLength(1);
                    pSVar8 = this.SafeToString(this_00[uVar12, 5]);
                    lVar11 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar12, 6]);
                    bVar1 = this.IPMACLJNBNB.ContainsKey(key);
                    if (!(bVar1))
                    {
                        this_02 = this.IPMACLJNBNB;
                        pLVar10 = new();
                        this_02.Add(key, pLVar10);
                    }
                    pLVar10 = this.IPMACLJNBNB[key];
                    GStack_88 = new();
                    GStack_88.mType = (EGAME_GOODS_TYPE)iVar3;
                    GStack_88.mID = key;
                    GStack_88.mRewardID = iVar4;
                    GStack_88.mRewardValue = iVar5;
                    GStack_88.mDescription_1 = pSVar7;
                    GStack_88.mDescription_2 = pSVar8;
                    GStack_88.mDescription_3 = pSVar9;
                    pLVar10.Add(GStack_88);
                    uVar12 = (uVar12) + (1);
                } while ((uVar2) != (uVar12));
            }
        }
        return;
    }

    public void LoadData_CSV_OBJECT_BUFF(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        List<ObjectBuffTable> pLVar7;
        string message;
        long lVar8;
        Dictionary<int, List<ObjectBuffTable>> this_02;
        long uVar9;
        ObjectBuffTable item;

        var this_01 = this.DMOMBCAOLGL;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar9 = 0;
            do
            {
                lVar8 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar9, 0]);
                lVar8 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar9, 2]);
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar9, 3]);
                lVar8 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar9, 4]);
                bVar1 = this.DMOMBCAOLGL.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.DMOMBCAOLGL;
                    pLVar7 = new();
                    this_02.Add(key, pLVar7);
                }
                item = new();
                item.mLvup_price = iVar5;
                item.mMax_level = iVar4;
                pLVar7 = this.DMOMBCAOLGL[key];
                item.mLevel = iVar3;
                item.mId = key;
                pLVar7.Add(item);
                uVar9 = (uVar9) + (1);
            } while ((uVar2) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_PACKAGE(string NKHOBNCEKHD)
    {
        PackageStr auVar1;
        bool bVar2;
        int uVar3;
        int key;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        string[,] this_00;
        List<InnerPackageDataStr> this_01;
        string message;
        long lVar11;
        long uVar12;
        PackageStr value;
        InnerPackageDataStr GStack_78;

        var this_02 = this.PGFIPGFNBEE;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar3 = this_00.GetLength(0);
        if ((0) < (uVar3))
        {
            uVar12 = 0;
            do
            {
                lVar11 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar12, 0]);
                lVar11 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar12, 1]);
                lVar11 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar12, 2]);
                lVar11 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar12, 3]);
                lVar11 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar12, 4]);
                lVar11 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar12, 5]);
                lVar11 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar12, 6]);
                bVar2 = this.PGFIPGFNBEE.ContainsKey(key);
                if (bVar2)
                {
                    value = this.PGFIPGFNBEE[key];
                    GStack_78 = new();
                    GStack_78.mRewardTableID = iVar4;
                    GStack_78.mRewardValue = iVar5;
                    GStack_78.mQuantity = iVar6;
                    GStack_78.mButtonOrder = iVar7;
                    GStack_78.mFormType = iVar8;
                    GStack_78.mRandomBoxId = iVar9;
                    value.mRewards.Add(GStack_78);
                    this.PGFIPGFNBEE[key] = value;
                }
                else
                {
                    this_01 = new();
                    GStack_78 = new();
                    GStack_78.mRewardTableID = iVar4;
                    GStack_78.mRewardValue = iVar5;
                    GStack_78.mQuantity = iVar6;
                    GStack_78.mButtonOrder = iVar7;
                    GStack_78.mFormType = iVar8;
                    GStack_78.mRandomBoxId = iVar9;
                    this_01.Add(GStack_78);
                    auVar1 = new();
                    auVar1.mRewards = this_01;
                    auVar1.mTableID = key;
                    this.PGFIPGFNBEE.Add(key, auVar1);
                }
                uVar12 = (uVar12) + (1);
            } while ((uVar3) != (uVar12));
        }
        return;
    }

    public void LoadData_CSV_PACKAGE_RSC(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        string[,] this_00;
        string pSVar3;
        string pSVar4;
        string pSVar5;
        string pSVar6;
        string pSVar7;
        string pSVar8;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        string pSVar12;
        string pSVar13;
        string pSVar14;
        string pSVar15;
        GameDefine.PackageRscStr value;
        long lVar16;
        long uVar17;
        GameDefine.PackageRscStr GStack_118;

        var this_01 = this.DODNAAFEBJL;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar3 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar3, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar17 = 0;
                do
                {
                    lVar16 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar17, 0]);
                    lVar16 = this_00.GetLength(1);
                    pSVar3 = this.SafeToString(this_00[uVar17, 1]);
                    lVar16 = this_00.GetLength(1);
                    pSVar4 = this.SafeToString(this_00[uVar17, 2]);
                    lVar16 = this_00.GetLength(1);
                    pSVar5 = this.SafeToString(this_00[uVar17, 3]);
                    lVar16 = this_00.GetLength(1);
                    pSVar6 = this.SafeToString(this_00[uVar17, 4]);
                    lVar16 = this_00.GetLength(1);
                    pSVar7 = this.SafeToString(this_00[uVar17, 5]);
                    lVar16 = this_00.GetLength(1);
                    pSVar8 = this.SafeToString(this_00[uVar17, 6]);
                    lVar16 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar17, 7]);
                    lVar16 = this_00.GetLength(1);
                    pSVar10 = this.SafeToString(this_00[uVar17, 8]);
                    lVar16 = this_00.GetLength(1);
                    pSVar11 = this.SafeToString(this_00[uVar17, 9]);
                    lVar16 = this_00.GetLength(1);
                    pSVar12 = this.SafeToString(this_00[uVar17, 10]);
                    lVar16 = this_00.GetLength(1);
                    pSVar13 = this.SafeToString(this_00[uVar17, 0xb]);
                    lVar16 = this_00.GetLength(1);
                    pSVar14 = this.SafeToString(this_00[uVar17, 0xc]);
                    lVar16 = this_00.GetLength(1);
                    pSVar15 = this.SafeToString(this_00[uVar17, 0xd]);
                    GStack_118 = new();
                    GStack_118.mRscID_Prt = 0;
                    GStack_118.mRscID_Tha = 0;
                    GStack_118.mRscID_Rus = 0;
                    GStack_118.mRscID_Esp = 0;
                    GStack_118.mRscID_Eng = 0;
                    GStack_118.mRscID_Frn = 0;
                    GStack_118.mRscID = 0;
                    GStack_118.mRscID_Kor = 0;
                    GStack_118.mRscID_Zhcn = 0;
                    GStack_118.mRscID_Zhtw = 0;
                    GStack_118.mRscID_Ger = 0;
                    GStack_118.mRscID_Jpn = 0;
                    GStack_118.mNameDescription = null;
                    GStack_118.mDescription = null;
                    GStack_118.mTableID = key;
                    GStack_118.mRscTableID = pSVar3;
                    GStack_118.mRscTableID_Kor = pSVar3;
                    GStack_118.mRscTableID_Eng = pSVar4;
                    GStack_118.mRscTableID_Frn = pSVar5;
                    GStack_118.mRscTableID_Ger = pSVar6;
                    GStack_118.mRscTableID_Jpn = pSVar7;
                    GStack_118.mRscTableID_Zhcn = pSVar8;
                    GStack_118.mRscTableID_Zhtw = pSVar9;
                    GStack_118.mRscTableID_Rus = pSVar12;
                    GStack_118.mRscTableID_Esp = pSVar13;
                    GStack_118.mRscTableID_Prt = pSVar14;
                    GStack_118.mRscTableID_Tha = pSVar15;
                    GStack_118.mNameDescriptionTableID = pSVar10;
                    GStack_118.mDescriptionDescriptionTableID = pSVar11;
                    this.DODNAAFEBJL.Add(key, GStack_118);
                    uVar17 = (uVar17) + (1);
                } while ((uVar1) != (uVar17));
            }
        }
        return;
    }

    public void LoadData_CSV_PVP_DAILY_REWARD(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int key_00;
        int iVar3;
        int iVar4;
        string[,] this_00;
        Dictionary<int, Pvp_Daily_Reward> pDVar6;
        string message;
        long lVar7;
        Dictionary<int, Dictionary<int, Pvp_Daily_Reward>> this_02;
        long uVar8;
        Pvp_Daily_Reward value;

        var this_01 = this.PCODEKCCBEB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                key_00 = int.Parse(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar8, 2]);
                lVar7 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar8, 3]);
                bVar1 = this.PCODEKCCBEB.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.PCODEKCCBEB;
                    pDVar6 = new();
                    this_02.Add(key, pDVar6);
                }
                value = new();
                value.mReward2 = iVar4;
                value.mReward1 = iVar3;
                pDVar6 = this.PCODEKCCBEB[key];
                value.mWin = key_00;
                value.mId = key;
                pDVar6.Add(key_00, value);
                uVar8 = (uVar8) + (1);
            } while ((uVar2) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_PVP_GRADE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        string[,] this_00;
        string pSVar11;
        List<PvpGrade> pLVar12;
        long lVar13;
        Dictionary<int, List<PvpGrade>> this_02;
        long uVar14;
        PvpGrade GStack_88;

        var this_01 = this.GKPFLDDMJJF;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar11 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar11, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar14 = 0;
            do
            {
                lVar13 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar14, 0]);
                lVar13 = this_00.GetLength(1);
                iVar3 = this.SafeToInt32(this_00[uVar14, 1]);
                lVar13 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar14, 2]);
                lVar13 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar14, 3]);
                lVar13 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar14, 4]);
                lVar13 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar14, 5]);
                lVar13 = this_00.GetLength(1);
                pSVar11 = this.SafeToString(this_00[uVar14, 6]);
                lVar13 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar14, 7]);
                lVar13 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar14, 8]);
                bVar1 = this.GKPFLDDMJJF.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.GKPFLDDMJJF;
                    pLVar12 = new();
                    this_02.Add(key, pLVar12);
                }
                pLVar12 = this.GKPFLDDMJJF[key];
                GStack_88 = new();
                GStack_88.mId = key;
                GStack_88.mPvp_grade = iVar3;
                GStack_88.mStart_score = iVar4;
                GStack_88.mMin_score = iVar5;
                GStack_88.mMax_score = iVar6;
                GStack_88.mHonor_point = iVar7;
                GStack_88.mDescription = pSVar11;
                GStack_88.mReset_score = iVar8;
                GStack_88.mGuild_coin = iVar9;
                pLVar12.Add(GStack_88);
                uVar14 = (uVar14) + (1);
            } while ((uVar2) != (uVar14));
        }
        return;
    }

    public void LoadData_CSV_PVP_REWARD(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        string[,] this_00;
        List<PvpReward> pLVar11;
        string message;
        long lVar12;
        Dictionary<int, List<PvpReward>> this_02;
        long uVar13;
        PvpReward GStack_80;

        var this_01 = this.DBOJPIDIMNA;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar13 = 0;
            do
            {
                lVar12 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar13, 0]);
                lVar12 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar13, 1]);
                lVar12 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar13, 2]);
                lVar12 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar13, 3]);
                lVar12 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar13, 4]);
                lVar12 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar13, 5]);
                lVar12 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar13, 6]);
                lVar12 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar13, 7]);
                bVar1 = this.DBOJPIDIMNA.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.DBOJPIDIMNA;
                    pLVar11 = new();
                    this_02.Add(key, pLVar11);
                }
                pLVar11 = this.DBOJPIDIMNA[key];
                GStack_80 = new();
                GStack_80.mId = key;
                GStack_80.mGrade = iVar3;
                GStack_80.mUpper_rank = iVar4;
                GStack_80.mLower_rank = iVar5;
                GStack_80.mReward_1 = iVar6;
                GStack_80.mReward_2 = iVar7;
                GStack_80.mUpper_rank_percent = iVar8;
                GStack_80.mLower_rank_percent = iVar9;
                pLVar11.Add(GStack_80);
                uVar13 = (uVar13) + (1);
            } while ((uVar2) != (uVar13));
        }
        return;
    }

    public void LoadData_CSV_PVP_WINNING_STREAK(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        PVP_GRADE_TYPE key;
        int key_00;
        int iVar3;
        int iVar4;
        string[,] this_00;
        Dictionary<int, PvpWinningStreak> pDVar6;
        string message;
        long lVar7;
        Dictionary<PVP_GRADE_TYPE, Dictionary<int, PvpWinningStreak>> this_02;
        long uVar8;
        GameDefine.PvpWinningStreak value;

        var this_01 = this.AAIADKDJOOA;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                key = (PVP_GRADE_TYPE)int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                key_00 = int.Parse(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar8, 2]);
                lVar7 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar8, 3]);
                bVar1 = this.AAIADKDJOOA.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.AAIADKDJOOA;
                    pDVar6 = new();
                    this_02.Add(key, pDVar6);
                }
                value = new();
                value.mKeep_time = iVar4;
                value.mAdd_score = iVar3;
                pDVar6 = this.AAIADKDJOOA[key];
                value.mWinning_streak = key_00;
                value.mId = (int)key;
                pDVar6.Add(key_00, value);
                uVar8 = (uVar8) + (1);
            } while ((uVar2) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_QUEST_ACHIEVEMENT(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        string[,] this_00;
        string pSVar14;
        string pSVar15;
        string pSVar16;
        long lVar17;
        long uVar18;
        QuestArchievementStr auStack_a8;

        var this_01 = this.AANJGHPPAAL;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar14 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar14, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar18 = 0;
            do
            {
                lVar17 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar18, 0]);
                lVar17 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar18, 1]);
                lVar17 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar18, 2]);
                lVar17 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar18, 3]);
                lVar17 = this_00.GetLength(1);
                pSVar14 = this.SafeToString(this_00[uVar18, 4]);
                lVar17 = this_00.GetLength(1);
                pSVar15 = this.SafeToString(this_00[uVar18, 5]);
                lVar17 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar18, 7]);
                lVar17 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar18, 8]);
                lVar17 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar18, 9]);
                lVar17 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar18, 10]);
                lVar17 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar18, 0xb]);
                lVar17 = this_00.GetLength(1);
                iVar11 = int.Parse(this_00[uVar18, 0xc]);
                lVar17 = this_00.GetLength(1);
                pSVar16 = this.SafeToString(this_00[uVar18, 0xd]);
                lVar17 = this_00.GetLength(1);
                iVar12 = int.Parse(this_00[uVar18, 0xe]);
                auStack_a8 = new();
                auStack_a8.mID = iVar2;
                auStack_a8.mSubjectID = iVar3;
                auStack_a8.mType = iVar4;
                auStack_a8.mGroupID = iVar5;
                auStack_a8.mTitle = pSVar14;
                auStack_a8.mIcon_Res = pSVar15;
                auStack_a8.mOpenValue = iVar6;
                auStack_a8.mGotoType = iVar7;
                auStack_a8.mGotoValue = iVar8;
                auStack_a8.mCondition_Mode = (HighCond)iVar9;
                auStack_a8.mCondition_Type = iVar10;
                auStack_a8.mCondition_Value = iVar11;
                auStack_a8.mCondition_Desc = pSVar16;
                auStack_a8.mReward_ID = iVar12;
                this.AANJGHPPAAL.Add(auStack_a8);
                uVar18 = (uVar18) + (1);
            } while ((uVar1) != (uVar18));
        }
        return;
    }

    public void LoadData_CSV_QUEST_ACHIEVEMENT_SUBJECT(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        string[,] this_00;
        string pSVar4;
        string pSVar5;
        long lVar6;
        long uVar7;
        QuestAchievementSubjectStr auStack_78;

        var this_01 = this.EAFGMIFIJJP;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar4 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar4, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar7, 0]);
                lVar6 = this_00.GetLength(1);
                pSVar4 = this.SafeToString(this_00[uVar7, 1]);
                lVar6 = this_00.GetLength(1);
                pSVar5 = this.SafeToString(this_00[uVar7, 2]);
                auStack_78 = new();
                auStack_78.mID = iVar2;
                auStack_78.mSubjectTextID = pSVar4;
                auStack_78.mBarIconRsc = pSVar5;
                this.EAFGMIFIJJP.Add(auStack_78);
                uVar7 = (uVar7) + (1);
            } while ((uVar1) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_QUEST_LIMITED(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        string[,] this_00;
        string pSVar13;
        string pSVar14;
        string pSVar15;
        long uVar16;
        long lVar17;
        QuestLimitedStr auStack_a8;

        var this_01 = this.DHEGLHPLGOB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar13 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar13, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar16 = 0;
            do
            {
                lVar17 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar16, 0]);
                lVar17 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar16, 1]);
                lVar17 = this_00.GetLength(1);
                pSVar13 = this.SafeToString(this_00[uVar16, 2]);
                lVar17 = this_00.GetLength(1);
                pSVar14 = this.SafeToString(this_00[uVar16, 3]);
                lVar17 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar16, 4]);
                lVar17 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar16, 5]);
                lVar17 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar16, 6]);
                lVar17 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar16, 7]);
                lVar17 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar16, 8]);
                lVar17 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar16, 9]);
                lVar17 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar16, 10]);
                lVar17 = this_00.GetLength(1);
                pSVar15 = this.SafeToString(this_00[uVar16, 0xb]);
                lVar17 = this_00.GetLength(1);
                iVar11 = int.Parse(this_00[uVar16, 0xc]);
                auStack_a8 = new();
                auStack_a8.mID = iVar2;
                auStack_a8.mType = iVar3;
                auStack_a8.mTitle = pSVar13;
                auStack_a8.mIcon_Res = pSVar14;
                auStack_a8.mOpenCondition = iVar4;
                auStack_a8.mOpenValue = iVar5;
                auStack_a8.mGotoType = iVar6;
                auStack_a8.mGotoValue = iVar7;
                auStack_a8.mCondition_Mode = (HighCond)iVar8;
                auStack_a8.mCondition_Type = iVar9;
                auStack_a8.mCondition_Value = iVar10;
                auStack_a8.mCondition_Desc = pSVar15;
                auStack_a8.mReward_ID = iVar11;
                this.DHEGLHPLGOB.Add(auStack_a8);
                uVar16 = (uVar16) + (1);
            } while ((uVar1) != (uVar16));
        }
        return;
    }

    public void LoadData_CSV_QUEST_MAIN(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        string[,] this_00;
        string pSVar14;
        string pSVar15;
        string pSVar16;
        string pSVar17;
        long uVar18;
        long lVar19;
        QuestMainStr GStack_b0;

        var this_01 = this.EGPEJLJDLCI;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar14 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar14, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar18 = 0;
            do
            {
                lVar19 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar18, 0]);
                lVar19 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar18, 1]);
                lVar19 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar18, 2]);
                lVar19 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar18, 3]);
                lVar19 = this_00.GetLength(1);
                pSVar14 = this.SafeToString(this_00[uVar18, 4]);
                lVar19 = this_00.GetLength(1);
                pSVar15 = this.SafeToString(this_00[uVar18, 5]);
                lVar19 = this_00.GetLength(1);
                pSVar16 = this.SafeToString(this_00[uVar18, 6]);
                lVar19 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar18, 7]);
                lVar19 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar18, 8]);
                lVar19 = this_00.GetLength(1);
                iVar8 = int.Parse(this_00[uVar18, 9]);
                lVar19 = this_00.GetLength(1);
                iVar9 = int.Parse(this_00[uVar18, 10]);
                lVar19 = this_00.GetLength(1);
                pSVar17 = this.SafeToString(this_00[uVar18, 0xb]);
                lVar19 = this_00.GetLength(1);
                iVar10 = int.Parse(this_00[uVar18, 0xc]);
                lVar19 = this_00.GetLength(1);
                iVar11 = int.Parse(this_00[uVar18, 0xd]);
                lVar19 = this_00.GetLength(1);
                iVar12 = int.Parse(this_00[uVar18, 0xe]);
                GStack_b0 = new();
                GStack_b0.mReward_Exp = 0;
                GStack_b0.mID = iVar2;
                GStack_b0.mChapter = iVar3;
                GStack_b0.mPrev = iVar4;
                GStack_b0.mType = (MainQuestType)iVar5;
                GStack_b0.mTitle = pSVar14;
                GStack_b0.mDescription = pSVar15;
                GStack_b0.mIcon_Res = pSVar16;
                GStack_b0.mGoto_Type = iVar6;
                GStack_b0.mGoto_Value = iVar7;
                GStack_b0.mCondition_Mode = (HighCond)iVar8;
                GStack_b0.mCondition_Type = iVar9;
                GStack_b0.mCondition_Desc = pSVar17;
                GStack_b0.mCondition_Value = iVar10;
                GStack_b0.mReward_ID = iVar11;
                GStack_b0.mScenario_ID = iVar12;
                this.EGPEJLJDLCI.Add(GStack_b0);
                uVar18 = (uVar18) + (1);
            } while ((uVar1) != (uVar18));
        }
        return;
    }

    public void LoadData_CSV_RANDOM_BOX(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        string[,] this_00;
        List<RandomBoxItemInfo> this_01;
        long lVar6;
        long uVar7;
        string pSVar8;
        string pSVar9;
        long uVar10;
        string pSVar11;
        RandomBoxItemInfo auStack_80;

        var this_02 = this.mBoxInfoDic;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar9 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar9, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar10 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar10, 0]);
                this_01 = new();
                uVar7 = 4;
                do
                {
                    pSVar9 = this_00[uVar10, uVar7 - 3];
                    pSVar11 = this_00[uVar10, uVar7 - 2];
                    pSVar8 = this_00[uVar10, uVar7 - 1];
                    iVar3 = int.Parse(this_00[uVar10, uVar7]);
                    bVar1 = pSVar9.Equals("0");
                    if (!(bVar1))
                    {
                        auStack_80 = new();
                        auStack_80.mTitle = pSVar9;
                        auStack_80.mDescription = pSVar11;
                        auStack_80.mCommonRscId = pSVar8;
                        auStack_80.mCount = iVar3;
                        this_01.Add(auStack_80);
                    }
                    uVar7 = (uVar7) + (4);
                } while ((uVar7) != (0x14));
                this.mBoxInfoDic.Add(key, this_01);
                uVar10 = (uVar10) + (1);
            } while ((uVar10) != (uVar2));
        }
        return;
    }

    public void LoadData_CSV_REGULAR_SCHEDULE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        string pSVar8;
        string pSVar9;
        List<RegularScheduleTable> pLVar10;
        long lVar11;
        long uVar12;
        Dictionary<int, List<RegularScheduleTable>> this_02;
        RegularScheduleTable auStack_88;

        var this_01 = this.AHENGMNBLIG;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar8 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar8, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar12 = 0;
            do
            {
                lVar11 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar12, 0]);
                lVar11 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar12, 1]);
                lVar11 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar12, 2]);
                lVar11 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar12, 3]);
                lVar11 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar12, 4]);
                lVar11 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar12, 5]);
                lVar11 = this_00.GetLength(1);
                pSVar9 = this.SafeToString(this_00[uVar12, 6]);
                bVar1 = this.AHENGMNBLIG.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.AHENGMNBLIG;
                    pLVar10 = new();
                    this_02.Add(key, pLVar10);
                }
                pLVar10 = this.AHENGMNBLIG[key];
                auStack_88 = new();
                auStack_88.mId = key;
                auStack_88.mScheduleType = (RegularScheduleTable.eSCHEDULE_TYPE)iVar3;
                auStack_88.mStartDay = (GameDefine.DayOfWeek)iVar4;
                auStack_88.mStartTime = pSVar8;
                auStack_88.mStartDate = iVar5;
                auStack_88.mEndDate = iVar6;
                auStack_88.mEndTime = pSVar9;
                pLVar10.Add(auStack_88);
                uVar12 = (uVar12) + (1);
            } while ((uVar2) != (uVar12));
        }
        return;
    }

    public void LoadData_CSV_REWARD(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        string[,] this_00;
        List<RewardTableStr> pLVar9;
        string pSVar10;
        long lVar13;
        long uVar14;
        RewardTableStr auStack_98;

        var this_01 = this.KHIAINPBEEP;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar10 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar10, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar14 = 0;
                do
                {
                    lVar13 = this_00.GetLength(1);
                    key = int.Parse(this_00[uVar14, 0]);
                    bVar1 = this.KHIAINPBEEP.ContainsKey(key);
                    if (bVar1)
                    {
                        pLVar9 = this.KHIAINPBEEP[key];
                        lVar13 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar14, 1]);
                        lVar13 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar14, 2]);
                        lVar13 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar14, 3]);
                        lVar13 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar14, 4]);
                        lVar13 = this_00.GetLength(1);
                        pSVar10 = this.SafeToString(this_00[uVar14, 5]);
                        lVar13 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar14, 7]);
                        auStack_98 = new();
                        auStack_98.mType = (EGAME_GOODS_TYPE)iVar3;
                        auStack_98.mID = key;
                        auStack_98.mRewardID = iVar4;
                        auStack_98.mReward_value = iVar5;
                        auStack_98.mRate = iVar6;
                        auStack_98.mTitle = pSVar10;
                        auStack_98.mEvent = iVar7;
                        pLVar9.Add(auStack_98);
                        this.KHIAINPBEEP[key] = pLVar9;
                    }
                    else
                    {
                        lVar13 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar14, 1]);
                        lVar13 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar14, 2]);
                        lVar13 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar14, 3]);
                        lVar13 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar14, 4]);
                        lVar13 = this_00.GetLength(1);
                        pSVar10 = this.SafeToString(this_00[uVar14, 5]);
                        lVar13 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar14, 7]);
                        pLVar9 = new();
                        auStack_98 = new();
                        auStack_98.mType = (EGAME_GOODS_TYPE)iVar3;
                        auStack_98.mID = key;
                        auStack_98.mRewardID = iVar4;
                        auStack_98.mReward_value = iVar5;
                        auStack_98.mRate = iVar6;
                        auStack_98.mTitle = pSVar10;
                        auStack_98.mEvent = iVar7;
                        pLVar9.Add(auStack_98);
                        this.KHIAINPBEEP.Add(key, pLVar9);
                    }
                    uVar14 = (uVar14) + (1);
                } while ((uVar2) != (uVar14));
            }
        }
        return;
    }

    public void LoadData_CSV_SCENARIO(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        Narrator[] pGVar6;
        string[] pSVar7;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        string pSVar12;
        long lVar13;
        long uVar14;
        long uVar15;
        long uVar16;
        StoryTableStr auStack_b0;

        var this_01 = this.DDNPKOLJKFD;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar9 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar9, null);
        }
        else
        {
            uVar1 = this_00.GetLength(0);
            if ((0) < (uVar1))
            {
                uVar15 = 0;
                do
                {
                    pGVar6 = new StoryTableStr.Narrator[3];
                    pSVar7 = new string[4];
                    lVar13 = this_00.GetLength(1);
                    iVar2 = int.Parse(this_00[uVar15, 0]);
                    lVar13 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar15, 1]);
                    lVar13 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar15, 2]);
                    lVar13 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar15, 3]);
                    pGVar6[0].mState = (Story.Enum.NarratorState)iVar5;
                    lVar13 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar15, 4]);
                    pGVar6[0].mRscName = pSVar9;
                    lVar13 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar15, 5]);
                    pGVar6[0].mEmotion = (Story.Enum.EmotionType)iVar5;
                    lVar13 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar15, 6]);
                    pGVar6[1].mState = (Story.Enum.NarratorState)iVar5;
                    lVar13 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar15, 7]);
                    pGVar6[1].mRscName = pSVar9;
                    lVar13 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar15, 8]);
                    pGVar6[1].mEmotion = (Story.Enum.EmotionType)iVar5;
                    lVar13 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar15, 9]);
                    pGVar6[2].mState = (Story.Enum.NarratorState)iVar5;
                    lVar13 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar15, 10]);
                    pGVar6[2].mRscName = pSVar9;
                    lVar13 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar15, 0xb]);
                    pGVar6[2].mEmotion = (Story.Enum.EmotionType)iVar5;
                    lVar13 = this_00.GetLength(1);
                    pSVar9 = this.SafeToString(this_00[uVar15, 0xc]);
                    lVar13 = this_00.GetLength(1);
                    pSVar10 = this.SafeToString(this_00[uVar15, 0xd]);
                    lVar13 = this_00.GetLength(1);
                    pSVar11 = this.SafeToString(this_00[uVar15, 0xe]);
                    uVar14 = 0;
                    do
                    {
                        uVar16 = this_00.GetLength(1);
                        pSVar12 = this.SafeToString(this_00[uVar15, uVar14 + 0xf]);
                        uVar16 = (uVar14) + (1);
                        pSVar7[uVar14] = pSVar12;
                        uVar14 = uVar16;
                    } while ((uVar16) != (4));
                    lVar13 = this_00.GetLength(1);
                    pSVar12 = this.SafeToString(this_00[uVar15, 0x13]);
                    auStack_b0 = new();
                    auStack_b0.mBgSpriteName = null;
                    auStack_b0.mBgAtalsPath = null;
                    auStack_b0.mID = iVar2;
                    auStack_b0.mMainType = (Story.Enum.MainType)iVar3;
                    auStack_b0.mOrder = iVar4;
                    auStack_b0.mText = pSVar10;
                    auStack_b0.mName = pSVar9;
                    auStack_b0.mValues = pSVar7;
                    auStack_b0.mNarrators = pGVar6;
                    auStack_b0.mAssetRsc = pSVar11;
                    auStack_b0.mVoiceSoundTableID = pSVar12;
                    this.DDNPKOLJKFD.Add(auStack_b0);
                    uVar15 = (uVar15) + (1);
                } while ((uVar15) != (uVar1));
            }
        }
        return;
    }

    public void LoadData_CSV_SCENARIO_RSC(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        string[,] this_00;
        int[] pIVar3;
        string pSVar5;
        string pSVar6;
        string pSVar7;
        long lVar10;
        long uVar11;
        long uVar12;
        StoryRscTableStr GStack_80;

        var this_01 = this.HACDJCIBMGB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar5 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar5, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar12 = 0;
            do
            {
                pIVar3 = new int[5];
                lVar10 = this_00.GetLength(1);
                pSVar5 = this.SafeToString(this_00[uVar12, 0]);
                uVar11 = 0;
                do
                {
                    iVar2 = int.Parse(this_00[uVar12, uVar11 + 1]);
                    pIVar3[uVar11] = iVar2;
                    uVar11 = (uVar11) + (1);
                } while ((uVar11) != (5));
                pSVar6 = this.SafeToString(this_00[uVar12, 6]);
                lVar10 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar12, 7]);
                GStack_80 = new();
                GStack_80.textID = pSVar5;
                GStack_80.mAwakenIDs = pIVar3;
                GStack_80.mNormalCharRscID = pSVar6;
                GStack_80.mAwakenCharRscID = pSVar7;
                this.HACDJCIBMGB.Add(GStack_80);
                uVar12 = (uVar12) + (1);
            } while ((uVar12) != (uVar1));
        }
        return;
    }

    public void LoadData_CSV_SCENARIO_SCLASS_REWARD(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        string message;
        long lVar8;
        long uVar9;
        Scenario_SClass_Reward GStack_78;

        var this_01 = this.JPHGGCOPMFN;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar9 = 0;
            do
            {
                lVar8 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar9, 0]);
                lVar8 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar9, 1]);
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar9, 2]);
                lVar8 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar9, 3]);
                lVar8 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar9, 4]);
                GStack_78 = new();
                GStack_78.mId = iVar2;
                GStack_78.mDifficulty = iVar3;
                GStack_78.mCount = iVar4;
                GStack_78.mReward_id = iVar5;
                GStack_78.mReward_value = iVar6;
                this.JPHGGCOPMFN.Add(GStack_78);
                uVar9 = (uVar9) + (1);
            } while ((uVar1) != (uVar9));
        }
        return;
    }

    public void LoadData_CSV_SEASONAL_SCHEDULE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int key;
        int key_00;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string pSVar7;
        string pSVar8;
        long iVar9;
        Dictionary<int, SeasonalScheduleTable> pDVar10;
        long lVar11;
        long uVar12;
        Dictionary<int, Dictionary<int, SeasonalScheduleTable>> this_02;
        SeasonalScheduleTable iStack_90;

        var this_01 = this.CFCCDMKONPB;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar12 = 0;
            do
            {
                lVar11 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar12, 0]);
                lVar11 = this_00.GetLength(1);
                key_00 = int.Parse(this_00[uVar12, 1]);
                lVar11 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar12, 2]);
                lVar11 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar12, 3]);
                lVar11 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar12, 4]);
                lVar11 = this_00.GetLength(1);
                pSVar7 = this.SafeToString(this_00[uVar12, 5]);
                lVar11 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar12, 6]);
                lVar11 = this_00.GetLength(1);
                iVar9 = this.SafeToInt64(this_00[uVar12, 7]);
                bVar1 = this.CFCCDMKONPB.ContainsKey(key);
                if (!(bVar1))
                {
                    this_02 = this.CFCCDMKONPB;
                    pDVar10 = new();
                    this_02.Add(key, pDVar10);
                }
                pDVar10 = this.CFCCDMKONPB[key];
                iStack_90 = new();
                iStack_90.mId = key;
                iStack_90.mSeason = key_00;
                iStack_90.mSeason_schedule_type = (SEASON_SCHEDULE_TYPE)iVar3;
                iStack_90.mSeason_weeks = iVar4;
                iStack_90.mSeason_start_day = (System.DayOfWeek)iVar5;
                iStack_90.mSeason_start_time = pSVar7;
                iStack_90.mSeason_start_date = pSVar8;
                iStack_90.mDuringtime_sec = iVar9;
                pDVar10.Add(key_00, iStack_90);
                uVar12 = (uVar12) + (1);
            } while ((uVar2) != (uVar12));
        }
        return;
    }

    public void LoadData_CSV_SERVER_CODE(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        EGAME_SERVER value;
        string[,] this_00;
        string pSVar5;
        long uVar6;

        var this_01 = this.mCountryServerDictionary;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, true);
        if ((this_00) == (null))
        {
            pSVar5 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar5, null);
            return;
        }
        uVar2 = this_00.GetLength(0);
        if ((0) < (uVar2))
        {
            uVar6 = 0;
            do
            {
                pSVar5 = this_00[uVar6, 0];
                value = (EGAME_SERVER)int.Parse(this_00[uVar6, 1]);
                bVar1 = this.mCountryServerDictionary.ContainsKey(pSVar5);
                if (!(bVar1))
                {
                    this.mCountryServerDictionary.Add(pSVar5, value);
                }
                uVar6 = (uVar6) + (1);
            } while ((uVar2) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_SHOP(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int uVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        int iVar18;
        int iVar19;
        int iVar20;
        int iVar21;
        int iVar22;
        int iVar23;
        int iVar24;
        int iVar25;
        int iVar26;
        int iVar27;
        string[,] this_00;
        long iVar29;
        string pSVar30;
        string pSVar31;
        string pSVar32;
        string pSVar33;
        string pSVar34;
        string pSVar35;
        string pSVar36;
        string pSVar37;
        string pSVar38;
        string pSVar39;
        long lVar40;
        long uVar41;
        double dVar42;
        ShopStr auStack_170;

        var this_01 = this.BNOHKHBEBEI;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar30 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar30, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar41 = 0;
                do
                {
                    lVar40 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar41, 0]);
                    bVar1 = this.IsBlockShopTable(iVar3);
                    if (!(bVar1))
                    {
                        lVar40 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar41, 0]);
                        lVar40 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar41, 1]);
                        lVar40 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar41, 2]);
                        lVar40 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar41, 3]);
                        lVar40 = this_00.GetLength(1);
                        iVar29 = long.Parse(this_00[uVar41, 4]);
                        lVar40 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar41, 5]);
                        lVar40 = this_00.GetLength(1);
                        iVar8 = int.Parse(this_00[uVar41, 6]);
                        lVar40 = this_00.GetLength(1);
                        iVar9 = int.Parse(this_00[uVar41, 7]);
                        lVar40 = this_00.GetLength(1);
                        pSVar30 = this.SafeToString(this_00[uVar41, 8]);
                        lVar40 = this_00.GetLength(1);
                        pSVar31 = this.SafeToString(this_00[uVar41, 9]);
                        lVar40 = this_00.GetLength(1);
                        pSVar32 = this.SafeToString(this_00[uVar41, 10]);
                        lVar40 = this_00.GetLength(1);
                        pSVar33 = this.SafeToString(this_00[uVar41, 0xb]);
                        lVar40 = this_00.GetLength(1);
                        pSVar34 = this.SafeToString(this_00[uVar41, 0xc]);
                        lVar40 = this_00.GetLength(1);
                        pSVar35 = this.SafeToString(this_00[uVar41, 0xd]);
                        lVar40 = this_00.GetLength(1);
                        iVar10 = int.Parse(this_00[uVar41, 0xe]);
                        lVar40 = this_00.GetLength(1);
                        uVar11 = int.Parse(this_00[uVar41, 0xf]);
                        lVar40 = this_00.GetLength(1);
                        dVar42 = this.SafeToDouble(this_00[uVar41, 0x10]);
                        lVar40 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar41, 0x11]);
                        lVar40 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar41, 0x12]);
                        lVar40 = this_00.GetLength(1);
                        iVar14 = int.Parse(this_00[uVar41, 0x13]);
                        lVar40 = this_00.GetLength(1);
                        iVar15 = int.Parse(this_00[uVar41, 0x16]);
                        lVar40 = this_00.GetLength(1);
                        pSVar36 = this.SafeToString(this_00[uVar41, 0x17]);
                        lVar40 = this_00.GetLength(1);
                        pSVar37 = this.SafeToString(this_00[uVar41, 0x18]);
                        lVar40 = this_00.GetLength(1);
                        iVar16 = int.Parse(this_00[uVar41, 0x19]);
                        lVar40 = this_00.GetLength(1);
                        iVar17 = int.Parse(this_00[uVar41, 0x1a]);
                        lVar40 = this_00.GetLength(1);
                        pSVar38 = this.SafeToString(this_00[uVar41, 0x1c]);
                        lVar40 = this_00.GetLength(1);
                        pSVar39 = this.SafeToString(this_00[uVar41, 0x1d]);
                        lVar40 = this_00.GetLength(1);
                        iVar18 = int.Parse(this_00[uVar41, 0x1e]);
                        lVar40 = this_00.GetLength(1);
                        iVar19 = int.Parse(this_00[uVar41, 0x1f]);
                        lVar40 = this_00.GetLength(1);
                        iVar20 = int.Parse(this_00[uVar41, 0x20]);
                        lVar40 = this_00.GetLength(1);
                        iVar21 = int.Parse(this_00[uVar41, 0x22]);
                        lVar40 = this_00.GetLength(1);
                        iVar22 = int.Parse(this_00[uVar41, 0x24]);
                        lVar40 = this_00.GetLength(1);
                        iVar23 = int.Parse(this_00[uVar41, 0x25]);
                        lVar40 = this_00.GetLength(1);
                        iVar24 = int.Parse(this_00[uVar41, 0x26]);
                        lVar40 = this_00.GetLength(1);
                        iVar25 = int.Parse(this_00[uVar41, 0x27]);
                        lVar40 = this_00.GetLength(1);
                        iVar26 = int.Parse(this_00[uVar41, 0x29]);
                        lVar40 = this_00.GetLength(1);
                        iVar27 = int.Parse(this_00[uVar41, 0x2a]);
                        auStack_170 = new();
                        auStack_170.mProductTitle = null;
                        auStack_170.mProductDescription = null;
                        auStack_170.mProductDescription2 = null;
                        auStack_170.mProductDescription3 = null;
                        auStack_170.mPopupDescription = null;
                        auStack_170.mId = iVar3;
                        auStack_170.mShopType = (Shop_Type)iVar4;
                        auStack_170.mDisplayCondition = iVar6;
                        auStack_170.mDisplayTime = iVar29;
                        auStack_170.mPackageId = iVar7;
                        auStack_170.mDisplayOrder = iVar8;
                        auStack_170.mProductSize = (Shop_Product_Size)iVar9;
                        auStack_170.mProductRsc = pSVar30;
                        auStack_170.mProductTitleTableId = pSVar31;
                        auStack_170.mProductDescriptionTableId = pSVar32;
                        auStack_170.mProductDescription2TableId = pSVar33;
                        auStack_170.mProductDescription3TableId = pSVar34;
                        auStack_170.mPopupDescriptionTableId = pSVar35;
                        auStack_170.mProductBadge = (Shop_Product_Badge)iVar10;
                        auStack_170.mPriceId = uVar11;
                        auStack_170.mPriceValue = dVar42;
                        auStack_170.mRepeatPurchaseLimit = iVar12;
                        auStack_170.mRepeatPurchaseCount = iVar13;
                        auStack_170.mReceiveMail = (iVar14) != (0);
                        auStack_170.mOfferCount = iVar15;
                        auStack_170.mDisplayStartTime = pSVar36;
                        auStack_170.mDisplayEndTime = pSVar37;
                        auStack_170.mDetailPopup = iVar16;
                        auStack_170.mSpotScene = iVar17;
                        auStack_170.mPidIOS = pSVar39;
                        auStack_170.mPidAnd = pSVar38;
                        auStack_170.mPackageRsc = iVar18;
                        auStack_170.mPricePos = iVar19;
                        auStack_170.mDailyPackageId = iVar20;
                        auStack_170.mPackageRsc2 = iVar21;
                        auStack_170.mHotItemOrder = iVar22;
                        auStack_170.mShopTabTmp = iVar5;
                        auStack_170.mOrderFix = (iVar23) == (1);
                        auStack_170.mCostume = iVar24;
                        auStack_170.mBackground = iVar25;
                        auStack_170.mIsRePurchase = iVar26;
                        auStack_170.mHideGroup = iVar27;
                        this.BNOHKHBEBEI.Add(auStack_170);
                    }
                    uVar41 = (uVar41) + (1);
                } while ((uVar2) != (uVar41));
            }
        }
        return;
    }

    public void LoadData_CSV_SOUND(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        string pSVar10;
        string[,] this_00;
        string value;
        string pSVar13;
        string[] pSVar14;
        int uVar16;
        long lVar18;
        string pSVar19;
        long uVar20;
        float fVar21;
        float fVar22;
        SystemLanguage SStack_a4;
        GameDefine.SoundStr pSStack_a0;

        SStack_a4 = Application.systemLanguage;
        pSVar10 = SStack_a4.ToString();
        var pTVar17 = this.JOCPLLLPCBI;
        this.IAOCLHJMCCH = pSVar10;
        pTVar17.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar10 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar10, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar20 = 0;
                do
                {
                    lVar18 = this_00.GetLength(1);
                    pSVar10 = this.SafeToString(this_00[uVar20, 0]);
                    lVar18 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar20, 1]);
                    lVar18 = this_00.GetLength(1);
                    value = this.SafeToString(this_00[uVar20, 2]);
                    pSVar19 = this.IAOCLHJMCCH;
                    SStack_a4 = SystemLanguage.Japanese;
                    pSVar13 = SStack_a4.ToString();
                    bVar1 = pSVar19.Equals(pSVar13);
                    if (bVar1)
                    {
                        lVar18 = this_00.GetLength(1);
                        value = this.SafeToString(this_00[uVar20, 3]);
                    }
                    else
                    {
                        pSVar19 = this.IAOCLHJMCCH;
                        SStack_a4 = SystemLanguage.ChineseTraditional;
                        pSVar13 = SStack_a4.ToString();
                        bVar1 = pSVar19.Equals(pSVar13);
                        if (bVar1)
                        {
                            lVar18 = this_00.GetLength(1);
                            value = this.SafeToString(this_00[uVar20, 3]);
                        }
                    }
                    bVar1 = string.IsNullOrEmpty(value);
                    List<string> pTVar17_1 = null;
                    if (!(bVar1))
                    {
                        pTVar17_1 = new();
                        pSVar14 = SafeToSplit(value, ';', -(1));
                        if (((pSVar14) != (null)))
                        {
                            var iVar15 = pSVar14.Length;
                            if (0 < iVar15)
                            {
                                uVar16 = 0;
                                do
                                {
                                    pTVar17_1.Add(pSVar14[uVar16]);
                                    iVar15 = pSVar14.Length;
                                    uVar16 = (uVar16) + (1);
                                } while ((uVar16) < (iVar15));
                            }
                        }
                    }
                    lVar18 = this_00.GetLength(1);
                    fVar21 = float.Parse(this_00[uVar20, 4], NumberStyles.Any, CultureInfo.InvariantCulture);
                    lVar18 = this_00.GetLength(1);
                    iVar4 = int.Parse(this_00[uVar20, 5]);
                    lVar18 = this_00.GetLength(1);
                    iVar5 = int.Parse(this_00[uVar20, 6]);
                    lVar18 = this_00.GetLength(1);
                    iVar6 = int.Parse(this_00[uVar20, 7]);
                    lVar18 = this_00.GetLength(1);
                    iVar7 = int.Parse(this_00[uVar20, 8]);
                    lVar18 = this_00.GetLength(1);
                    iVar8 = int.Parse(this_00[uVar20, 9]);
                    lVar18 = this_00.GetLength(1);
                    fVar22 = float.Parse(this_00[uVar20, 10], NumberStyles.Any, CultureInfo.InvariantCulture);
                    pSStack_a0 = new();
                    pSStack_a0.mTextID = pSVar10;
                    pSStack_a0.mType = (UPSoundManager.Type)iVar3;
                    pSStack_a0.mListFileName = pTVar17_1;
                    pSStack_a0.mDelay = fVar21;
                    pSStack_a0.mPriority = iVar4;
                    pSStack_a0.mLoop = (iVar5) != (0);
                    pSStack_a0.mFade = (iVar6) != (0);
                    pSStack_a0.mMapProperty = (iVar7) != (0);
                    pSStack_a0.mUseRandom = iVar8;
                    pSStack_a0.mLimitOverlap = fVar22;
                    this.JOCPLLLPCBI[pSVar10] = pSStack_a0;
                    uVar20 = (uVar20) + (1);
                } while ((uVar20) != (uVar2));
            }
        }
        return;
    }

    public void LoadData_CSV_SPECIAL_MISSION(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        string[,] this_00;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        string pSVar12;
        long lVar13;
        long uVar14;
        SpecialMissionStr GStack_a8;

        var this_01 = this.CGAODGNIEKF;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar9 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar9, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar14 = 0;
            do
            {
                lVar13 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar14, 0]);
                lVar13 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar14, 1]);
                lVar13 = this_00.GetLength(1);
                pSVar9 = this.SafeToString(this_00[uVar14, 2]);
                lVar13 = this_00.GetLength(1);
                pSVar10 = this.SafeToString(this_00[uVar14, 3]);
                lVar13 = this_00.GetLength(1);
                pSVar11 = this.SafeToString(this_00[uVar14, 4]);
                lVar13 = this_00.GetLength(1);
                pSVar12 = this.SafeToString(this_00[uVar14, 5]);
                lVar13 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar14, 6]);
                lVar13 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar14, 7]);
                lVar13 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar14, 8]);
                lVar13 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar14, 9]);
                GStack_a8 = new();
                GStack_a8.mCondition = null;
                GStack_a8.mCondition_1 = null;
                GStack_a8.mId = iVar2;
                GStack_a8.mClearValue = iVar3;
                GStack_a8.mConditionDescId = pSVar9;
                GStack_a8.mConditionDescId_1 = pSVar10;
                GStack_a8.mIconRes = pSVar11;
                GStack_a8.mIconRes_1 = pSVar12;
                GStack_a8.mRewardId = iVar4;
                GStack_a8.mPackageId = iVar5;
                GStack_a8.mSpecialType = iVar6;
                GStack_a8.mSpecialDay = iVar7;
                this.CGAODGNIEKF.Add(GStack_a8);
                uVar14 = (uVar14) + (1);
            } while ((uVar1) != (uVar14));
        }
        return;
    }

    public void LoadData_CSV_STAT_FORMULA(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string message;
        long lVar7;
        long uVar8;
        StatFormual item;

        var this_01 = this.IOKCBJAJFHE;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar8, 2]);
                lVar7 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar8, 3]);
                item = new();
                item.mReferenceValue = iVar5;
                item.mLevel = iVar4;
                item.mGrade = iVar3;
                item.mBornGrade = iVar2;
                this.IOKCBJAJFHE.Add(item);
                uVar8 = (uVar8) + (1);
            } while ((uVar1) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_SUB_TITLE(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        string[,] this_00;
        string pSVar3;
        string pSVar4;
        long lVar5;
        long uVar6;
        GameDefine.SubTitle iStack_78;

        var this_01 = this.DBHGOGKNFKI;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar3 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar3, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                lVar5 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar6, 0]);
                lVar5 = this_00.GetLength(1);
                pSVar3 = this.SafeToString(this_00[uVar6, 1]);
                lVar5 = this_00.GetLength(1);
                pSVar4 = this.SafeToString(this_00[uVar6, 2]);
                iStack_78 = new();
                iStack_78.mId = key;
                iStack_78.mDescription = pSVar3;
                iStack_78.mVoiceSoundTableID = pSVar4;
                this.DBHGOGKNFKI.Add(key, iStack_78);
                uVar6 = (uVar6) + (1);
            } while ((uVar1) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_SUDDEN_DEATH(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        string[,] this_00;
        string message;
        long lVar6;
        long uVar7;
        GameDefine.SuddenDeathStr value;

        var this_01 = this.KKBKBGFEMOL;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar7, 0]);
                lVar6 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar7, 1]);
                lVar6 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar7, 2]);
                lVar6 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar7, 3]);
                value = new();
                value.mIncrease_damage_rate = iVar4;
                value.mAccumulate_interval = iVar3;
                value.mActivate_timing = iVar2;
                value.mID = key;
                this.KKBKBGFEMOL.Add(key, value);
                uVar7 = (uVar7) + (1);
            } while ((uVar1) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_SUMMON(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        string[,] this_00;
        List<int> pLVar19;
        string pSVar20;
        string pSVar21;
        string pSVar22;
        string pSVar23;
        string pSVar24;
        string pSVar25;
        string pSVar26;
        long lVar27;
        long uVar28;
        SummonInfoStr auStack_100;

        var this_01 = this.DFGAGHCLFJP;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar20 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar20, null);
        }
        else
        {
            uVar2 = this_00.GetLength(0);
            if ((0) < (uVar2))
            {
                uVar28 = 0;
                do
                {
                    lVar27 = this_00.GetLength(1);
                    iVar3 = int.Parse(this_00[uVar28, 0]);
                    bVar1 = this.DFGAGHCLFJP.ContainsKey(iVar3);
                    if (bVar1)
                    {
                        auStack_100 = this.DFGAGHCLFJP[iVar3];
                        pLVar19 = auStack_100.mRewardProductList;
                        lVar27 = this_00.GetLength(1);
                        iVar3 = int.Parse(this_00[uVar28, 2]);
                        pLVar19.Add(iVar3);
                    }
                    else
                    {
                        lVar27 = this_00.GetLength(1);
                        iVar4 = int.Parse(this_00[uVar28, 1]);
                        pLVar19 = new();
                        lVar27 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar28, 2]);
                        pLVar19.Add(iVar5);
                        lVar27 = this_00.GetLength(1);
                        iVar5 = int.Parse(this_00[uVar28, 4]);
                        lVar27 = this_00.GetLength(1);
                        iVar6 = int.Parse(this_00[uVar28, 7]);
                        lVar27 = this_00.GetLength(1);
                        iVar7 = int.Parse(this_00[uVar28, 8]);
                        lVar27 = this_00.GetLength(1);
                        iVar8 = int.Parse(this_00[uVar28, 9]);
                        lVar27 = this_00.GetLength(1);
                        iVar9 = int.Parse(this_00[uVar28, 10]);
                        lVar27 = this_00.GetLength(1);
                        iVar10 = int.Parse(this_00[uVar28, 0xb]);
                        lVar27 = this_00.GetLength(1);
                        iVar11 = int.Parse(this_00[uVar28, 0xc]);
                        lVar27 = this_00.GetLength(1);
                        iVar12 = int.Parse(this_00[uVar28, 0xd]);
                        lVar27 = this_00.GetLength(1);
                        iVar13 = int.Parse(this_00[uVar28, 0xe]);
                        lVar27 = this_00.GetLength(1);
                        pSVar20 = this.SafeToString(this_00[uVar28, 0xf]);
                        lVar27 = this_00.GetLength(1);
                        pSVar21 = this.SafeToString(this_00[uVar28, 0x10]);
                        lVar27 = this_00.GetLength(1);
                        pSVar22 = this.SafeToString(this_00[uVar28, 0x11]);
                        lVar27 = this_00.GetLength(1);
                        iVar14 = int.Parse(this_00[uVar28, 0x12]);
                        lVar27 = this_00.GetLength(1);
                        iVar15 = int.Parse(this_00[uVar28, 0x13]);
                        lVar27 = this_00.GetLength(1);
                        iVar16 = int.Parse(this_00[uVar28, 0x14]);
                        lVar27 = this_00.GetLength(1);
                        pSVar23 = this.SafeToString(this_00[uVar28, 0x15]);
                        lVar27 = this_00.GetLength(1);
                        pSVar24 = this.SafeToString(this_00[uVar28, 0x16]);
                        lVar27 = this_00.GetLength(1);
                        iVar17 = int.Parse(this_00[uVar28, 0x18]);
                        lVar27 = this_00.GetLength(1);
                        pSVar25 = this.SafeToString(this_00[uVar28, 0x19]);
                        lVar27 = this_00.GetLength(1);
                        pSVar26 = this.SafeToString(this_00[uVar28, 0x1a]);
                        auStack_100 = new();
                        auStack_100.mTabType = 0;
                        auStack_100.mPriceType = (EGAME_GOODS_TYPE)iVar8;
                        auStack_100.mShopDimRsc = 0;
                        auStack_100.mShopRsc = 0;
                        auStack_100.mTitleStr = null;
                        auStack_100.mHavePriceTypeTextStr = null;
                        auStack_100.mId = iVar3;
                        auStack_100.mType = iVar4;
                        auStack_100.mRewardProductList = pLVar19;
                        auStack_100.mResultEffect = iVar5;
                        auStack_100.mTutorialFlag = iVar6;
                        auStack_100.mOrder = iVar7;
                        auStack_100.mPriceValue = iVar9;
                        auStack_100.mGoldValue = iVar10;
                        auStack_100.mButtonRepeatValue = iVar11;
                        auStack_100.mStartDate = iVar12;
                        auStack_100.mEndDate = iVar13;
                        auStack_100.mShopRscTableIDStr = pSVar20;
                        auStack_100.mTitleDescriptionTableIDStr = pSVar21;
                        auStack_100.mHavePriceTypeTextDescriptionTableIDStr = pSVar22;
                        auStack_100.mHide = iVar14;
                        auStack_100.mOfferwallHour = iVar15;
                        auStack_100.mSummonRetry = iVar16;
                        auStack_100.mResultRscTableIDStr = pSVar23;
                        auStack_100.mShopDimRscTableIDStr = pSVar24;
                        auStack_100.mPoint = iVar17;
                        auStack_100.mPointTitle = pSVar25;
                        auStack_100.mPointRsc = pSVar26;
                        this.DFGAGHCLFJP.Add(iVar3, auStack_100);
                    }
                    uVar28 = (uVar28) + (1);
                } while ((uVar2) != (uVar28));
            }
        }
        return;
    }

    public void LoadData_CSV_TRAINING_MISSION(string NKHOBNCEKHD)
    {
        TrainingMissionStr pGVar1;
        bool bVar2;
        int uVar3;
        int iVar4;
        string[,] this_00;
        string pSVar6;
        long lVar8;
        List<TrainingMissionStr> pLVar9;
        long uVar10;
        TrainingMissionStr auStack_f0;
        TrainingMissionStr GStack_a8;

        var this_03 = this.PODCKFOCBDD;
        this_03.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar6 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar6, null);
            return;
        }
        uVar3 = this_00.GetLength(0);
        if ((0) < (uVar3))
        {
            uVar10 = 0;
            do
            {
                pGVar1 = new();
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 0]);
                pGVar1.mId = iVar4;
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 1]);
                pGVar1.mGroupId = iVar4;
                lVar8 = this_00.GetLength(1);
                pSVar6 = this.SafeToString(this_00[uVar10, 2]);
                pGVar1.mTitle = pSVar6;
                lVar8 = this_00.GetLength(1);
                pSVar6 = this.SafeToString(this_00[uVar10, 3]);
                pGVar1.mSubTitle = pSVar6;
                lVar8 = this_00.GetLength(1);
                pSVar6 = this.SafeToString(this_00[uVar10, 4]);
                pGVar1.mIconSprite = pSVar6;
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 5]);
                pGVar1.mOpenCondition = iVar4;
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 6]);
                pGVar1.mOpenValue = iVar4;
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 7]);
                pGVar1.mConditionMode = iVar4;
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 8]);
                pGVar1.mConditionType = iVar4;
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 9]);
                pGVar1.mConditionValue = iVar4;
                lVar8 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar10, 10]);
                pGVar1.mRewardId = iVar4;
                pLVar9 = this.PODCKFOCBDD;
                bVar2 = pLVar9.Exists((LGMPNDOONNL) => LGMPNDOONNL.mId == pGVar1.mId);
                if (!(bVar2))
                {
                    pLVar9 = this.PODCKFOCBDD;
                    auStack_f0 = pGVar1;
                    GStack_a8 = auStack_f0;
                    pLVar9.Add(GStack_a8);
                }
                uVar10 = (uVar10) + (1);
            } while ((uVar3) != (uVar10));
        }
        return;
    }

    public void LoadData_CSV_TUTORIAL(string NKHOBNCEKHD)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        UPTutorialManager this_00;
        string[,] this_01;
        string pSVar11;
        string pSVar13;
        string pSVar14;
        string pSVar15;
        string pSVar16;
        string pSVar17;
        string pSVar18;
        string pSVar19;
        string pSVar20;
        string pSVar21;
        string pSVar22;
        string pSVar23;
        string pSVar24;
        string pSVar25;
        string pSVar26;
        string pSVar27;
        string pSVar28;
        string pSVar29;
        string pSVar30;
        long lVar31;
        long uVar32;
        TutorialTableStr auStack_130;

        this.BLDLCGGNDIO.Clear();
        this_00 = UPTutorialManager.Instance;
        this_00.Release();
        bVar1 = EditorGameOption.IsValidTutorial;
        if (bVar1)
        {
            this_01 = LoadCsvData(NKHOBNCEKHD, false);
            if ((this_01) == (null))
            {
                pSVar11 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
                LogClass.DebugLogError(pSVar11, null);
            }
            else
            {
                pSVar11 = LocalPlayerData.GetString(LocalPlayerData.Type.LANGUAGE);
                bVar1 = string.IsNullOrEmpty(pSVar11);
                if (bVar1)
                {
                    pSVar11 = UtilityClass.GetLanguageByDeviceLanguage();
                }
                uVar2 = this_01.GetLength(0);
                if ((0) < (uVar2))
                {
                    uVar32 = 0;
                    do
                    {
                        lVar31 = this_01.GetLength(1);
                        iVar3 = int.Parse(this_01[uVar32, 0]);
                        lVar31 = this_01.GetLength(1);
                        iVar4 = int.Parse(this_01[uVar32, 1]);
                        lVar31 = this_01.GetLength(1);
                        iVar5 = int.Parse(this_01[uVar32, 2]);
                        lVar31 = this_01.GetLength(1);
                        iVar6 = int.Parse(this_01[uVar32, 3]);
                        lVar31 = this_01.GetLength(1);
                        pSVar11 = this.SafeToString(this_01[uVar32, 4]);
                        lVar31 = this_01.GetLength(1);
                        pSVar13 = this.SafeToString(this_01[uVar32, 5]);
                        lVar31 = this_01.GetLength(1);
                        pSVar14 = this.SafeToString(this_01[uVar32, 6]);
                        lVar31 = this_01.GetLength(1);
                        pSVar15 = this.SafeToString(this_01[uVar32, 7]);
                        lVar31 = this_01.GetLength(1);
                        pSVar16 = this.SafeToString(this_01[uVar32, 8]);
                        lVar31 = this_01.GetLength(1);
                        pSVar17 = this.SafeToString(this_01[uVar32, 9]);
                        lVar31 = this_01.GetLength(1);
                        pSVar18 = this.SafeToString(this_01[uVar32, 10]);
                        lVar31 = this_01.GetLength(1);
                        pSVar19 = this.SafeToString(this_01[uVar32, 0xb]);
                        lVar31 = this_01.GetLength(1);
                        pSVar20 = this.SafeToString(this_01[uVar32, 0xc]);
                        lVar31 = this_01.GetLength(1);
                        pSVar21 = this.SafeToString(this_01[uVar32, 0xd]);
                        lVar31 = this_01.GetLength(1);
                        pSVar22 = this.SafeToString(this_01[uVar32, 0xe]);
                        lVar31 = this_01.GetLength(1);
                        pSVar23 = this.SafeToString(this_01[uVar32, 0xf]);
                        lVar31 = this_01.GetLength(1);
                        pSVar24 = this.SafeToString(this_01[uVar32, 0x10]);
                        lVar31 = this_01.GetLength(1);
                        pSVar25 = this.SafeToString(this_01[uVar32, 0x11]);
                        lVar31 = this_01.GetLength(1);
                        iVar7 = int.Parse(this_01[uVar32, 0x12]);
                        lVar31 = this_01.GetLength(1);
                        iVar8 = int.Parse(this_01[uVar32, 0x13]);
                        lVar31 = this_01.GetLength(1);
                        iVar9 = int.Parse(this_01[uVar32, 0x14]);
                        lVar31 = this_01.GetLength(1);
                        pSVar26 = this.SafeToString(this_01[uVar32, 0x15]);
                        lVar31 = this_01.GetLength(1);
                        iVar10 = int.Parse(this_01[uVar32, 0x16]);
                        lVar31 = this_01.GetLength(1);
                        pSVar27 = this.SafeToString(this_01[uVar32, 0x17]);
                        lVar31 = this_01.GetLength(1);
                        pSVar28 = this.SafeToString(this_01[uVar32, 0x18]);
                        lVar31 = this_01.GetLength(1);
                        pSVar29 = this.SafeToString(this_01[uVar32, 0x19]);
                        lVar31 = this_01.GetLength(1);
                        pSVar30 = this.SafeToString(this_01[uVar32, 0x1a]);
                        auStack_130 = new();
                        auStack_130.mID = iVar3;
                        auStack_130.mOrder = iVar4;
                        auStack_130.mRewardID = iVar5;
                        auStack_130.mIsRepeat = (iVar6) != (0);
                        auStack_130.mCond_1 = pSVar11;
                        auStack_130.mCond_Value_1 = pSVar13;
                        auStack_130.mCond_2 = pSVar14;
                        auStack_130.mCond_Value_2 = pSVar15;
                        auStack_130.mCond_3 = pSVar16;
                        auStack_130.mCond_Value_3 = pSVar17;
                        auStack_130.mEnter_Action = pSVar18;
                        auStack_130.mEnter_Action_Value = pSVar19;
                        auStack_130.mPost_Action_1 = pSVar20;
                        auStack_130.mPost_Action_Value_1 = pSVar21;
                        auStack_130.mPost_Action_2 = pSVar22;
                        auStack_130.mPost_Action_Value_2 = pSVar23;
                        auStack_130.mPost_Action_3 = pSVar24;
                        auStack_130.mPost_Action_Value_3 = pSVar25;
                        auStack_130.mInputState = (Tutorial.Enum.InputType)iVar7;
                        auStack_130.mFocusType = (Tutorial.Enum.UIFocusType)iVar8;
                        auStack_130.mIndicatorType = iVar9;
                        auStack_130.mPortraitSpriteName = pSVar26;
                        auStack_130.mDialogueYOffset = iVar10;
                        auStack_130.mDialogueTextID = pSVar27;
                        auStack_130.mPopupImage = pSVar29;
                        auStack_130.mTargetObjectName = pSVar28;
                        auStack_130.mVoiceSoundTableID = pSVar30;
                        this.BLDLCGGNDIO.Add(auStack_130);
                        uVar32 = (uVar32) + (1);
                    } while ((uVar2) != (uVar32));
                }
            }
        }
        return;
    }

    public void LoadData_CSV_ULTIMATE_TRANSCENDENCE(string NKHOBNCEKHD)
    {
        int uVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        string[,] this_00;
        List<int> this_01;
        char[] pCVar12;
        string[] pSVar13;
        List<int> this_02;
        string pSVar14;
        long lVar16;
        string pSVar17;
        long uVar18;
        int uVar19;
        Ultimate_Transcendence GStack_a8;

        var this_03 = this.AJMNGHANAEC;
        this_03.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar17 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar17, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar18 = 0;
            do
            {
                lVar16 = this_00.GetLength(1);
                uVar2 = this.SafeToInt32(this_00[uVar18, 0]);
                this_01 = new();
                lVar16 = this_00.GetLength(1);
                pSVar17 = this_00[uVar18, 1];
                pCVar12 = new char[1];
                pCVar12[0] = ';';
                pSVar13 = pSVar17.Split(pCVar12);
                uVar19 = 0;
                while (true)
                {
                    if ((pSVar13.Length) <= (uVar19))
                    {
                        break;
                    }
                    iVar3 = this.SafeToInt32(pSVar13[uVar19]);
                    this_01.Add(iVar3);
                    uVar19 = (uVar19) + (1);
                }
                lVar16 = this_00.GetLength(1);
                iVar3 = this.SafeToInt32(this_00[uVar18, 2]);
                lVar16 = this_00.GetLength(1);
                iVar4 = this.SafeToInt32(this_00[uVar18, 3]);
                this_02 = new();
                lVar16 = this_00.GetLength(1);
                pSVar17 = this_00[uVar18, 4];
                pCVar12 = new char[1];
                pCVar12[0] = ';';
                pSVar13 = pSVar17.Split(pCVar12);
                uVar19 = 0;
                while (true)
                {
                    if ((pSVar13.Length) <= (uVar19))
                    {
                        break;
                    }
                    iVar5 = this.SafeToInt32(pSVar13[uVar19]);
                    this_02.Add(iVar5);
                    uVar19 = (uVar19) + (1);
                }
                lVar16 = this_00.GetLength(1);
                iVar5 = this.SafeToInt32(this_00[uVar18, 5]);
                lVar16 = this_00.GetLength(1);
                iVar6 = this.SafeToInt32(this_00[uVar18, 6]);
                lVar16 = this_00.GetLength(1);
                iVar7 = this.SafeToInt32(this_00[uVar18, 7]);
                lVar16 = this_00.GetLength(1);
                iVar8 = this.SafeToInt32(this_00[uVar18, 8]);
                lVar16 = this_00.GetLength(1);
                iVar9 = this.SafeToInt32(this_00[uVar18, 9]);
                lVar16 = this_00.GetLength(1);
                iVar10 = this.SafeToInt32(this_00[uVar18, 10]);
                lVar16 = this_00.GetLength(1);
                pSVar17 = this.SafeToString(this_00[uVar18, 0xb]);
                lVar16 = this_00.GetLength(1);
                pSVar14 = this.SafeToString(this_00[uVar18, 0xc]);
                GStack_a8 = new();
                GStack_a8.mId = uVar2;
                GStack_a8.mAttack_range_id_list = this_01;
                GStack_a8.mLegend_ult_material_1_id = iVar3;
                GStack_a8.mLegend_ult_material_1_count = iVar4;
                GStack_a8.mLegend_ult_material_2_id_list = this_02;
                GStack_a8.mLegend_ult_material_2_count = iVar5;
                GStack_a8.mLegend_ult_gold_price = iVar6;
                GStack_a8.mMin_level = iVar7;
                GStack_a8.mMax_level = iVar8;
                GStack_a8.mBonus_stat = iVar9;
                GStack_a8.mChain_skill = iVar10;
                GStack_a8.mDesc_1 = pSVar17;
                GStack_a8.mDesc_2 = pSVar14;
                this.AJMNGHANAEC.Add(GStack_a8);
                uVar18 = (uVar18) + (1);
            } while ((uVar18) != (uVar1));
        }
        return;
    }

    public void LoadData_CSV_UPDATE_NOTICE(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        string[,] this_00;
        string pSVar4;
        string pSVar5;
        string pSVar6;
        long lVar7;
        long uVar8;
        UpdateNoticeObj auStack_80;

        var this_01 = this.MMEONMLHGCG;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar4 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar4, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                pSVar4 = this.SafeToString(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                pSVar5 = this.SafeToString(this_00[uVar8, 2]);
                lVar7 = this_00.GetLength(1);
                pSVar6 = this.SafeToString(this_00[uVar8, 3]);
                auStack_80 = new();
                auStack_80.mId = iVar2;
                auStack_80.mAppVersion = pSVar4;
                auStack_80.mPatchVersion = pSVar5;
                auStack_80.mDescriptionID = pSVar6;
                this.MMEONMLHGCG.Add(auStack_80);
                uVar8 = (uVar8) + (1);
            } while ((uVar1) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_USER_LEVEL(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string message;
        long lVar7;
        long uVar8;
        GameDefine.UserExpStr GStack_78;

        var this_01 = this.LMCOJOGDICK;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar8 = 0;
            do
            {
                lVar7 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar8, 0]);
                lVar7 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar8, 1]);
                lVar7 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar8, 2]);
                lVar7 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar8, 3]);
                lVar7 = this_00.GetLength(1);
                iVar5 = int.Parse(this_00[uVar8, 4]);
                GStack_78 = new();
                GStack_78.mLevel = key;
                GStack_78.mMax_level = iVar2;
                GStack_78.mExp = iVar3;
                GStack_78.mPVP_Ticket_Max = iVar5;
                GStack_78.mPVE_Ticket_Max = iVar4;
                this.LMCOJOGDICK.Add(key, GStack_78);
                uVar8 = (uVar8) + (1);
            } while ((uVar1) != (uVar8));
        }
        return;
    }

    public void LoadData_CSV_VOICE_CONTROL(string NKHOBNCEKHD)
    {
        int uVar1;
        SystemLanguage key;
        int iVar2;
        int iVar3;
        string[,] this_00;
        string message;
        long lVar5;
        long uVar6;
        GameDefine.VoiceControl value;

        var this_01 = this.POACPKFHKEI;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, true);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                lVar5 = this_00.GetLength(1);
                key = (SystemLanguage)int.Parse(this_00[uVar6, 0]);
                lVar5 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar6, 1]);
                lVar5 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar6, 2]);
                value = new();
                value.mSeparate_voice = (eSEPARATE_VOICE)iVar2;
                value.mLanguage = key;
                value.mDownload_voice = (eDOWNLOAD_VOICE)iVar3;
                this.POACPKFHKEI.Add(key, value);
                uVar6 = (uVar6) + (1);
            } while ((uVar1) != (uVar6));
        }
        return;
    }

    public void LoadData_CSV_WAVE_REWARD(string NKHOBNCEKHD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        string[,] this_00;
        string message;
        long lVar6;
        long uVar7;
        WaveRewardStr item;

        var this_01 = this.NIIDIDPPHGP;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar7 = 0;
            do
            {
                lVar6 = this_00.GetLength(1);
                iVar2 = int.Parse(this_00[uVar7, 0]);
                lVar6 = this_00.GetLength(1);
                iVar3 = int.Parse(this_00[uVar7, 1]);
                lVar6 = this_00.GetLength(1);
                iVar4 = int.Parse(this_00[uVar7, 2]);
                item = new();
                item.mWaveCount = iVar3;
                item.mId = iVar2;
                item.mReward = iVar4;
                this.NIIDIDPPHGP.Add(item);
                uVar7 = (uVar7) + (1);
            } while ((uVar1) != (uVar7));
        }
        return;
    }

    public void LoadData_CSV_WORLDBOSS(string NKHOBNCEKHD)
    {
        byte bVar1;
        bool bVar2;
        int uVar3;
        int key;
        int iVar4;
        int iVar5;
        string[,] this_00;
        string pSVar7;
        string pSVar8;
        List<WorldBoss> pLVar9;
        long lVar10;
        Dictionary<int, List<WorldBoss>> this_02;
        long uVar11;
        WorldBoss auStack_80;

        var this_01 = this.MCOKIKMBDEA;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar7 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar7, null);
        }
        else
        {
            uVar3 = this_00.GetLength(0);
            if ((0) < (uVar3))
            {
                uVar11 = 0;
                do
                {
                    lVar10 = this_00.GetLength(1);
                    key = this.SafeToInt32(this_00[uVar11, 0]);
                    lVar10 = this_00.GetLength(1);
                    iVar4 = this.SafeToInt32(this_00[uVar11, 1]);
                    lVar10 = this_00.GetLength(1);
                    pSVar7 = this.SafeToString(this_00[uVar11, 2]);
                    lVar10 = this_00.GetLength(1);
                    pSVar8 = this.SafeToString(this_00[uVar11, 3]);
                    lVar10 = this_00.GetLength(1);
                    iVar5 = this.SafeToInt32(this_00[uVar11, 4]);
                    lVar10 = this_00.GetLength(1);
                    auStack_80.mId = this.SafeToInt32(this_00[uVar11, 5]);
                    bVar2 = this.MCOKIKMBDEA.ContainsKey(key);
                    if (!(bVar2))
                    {
                        this_02 = this.MCOKIKMBDEA;
                        pLVar9 = new();
                        this_02.Add(key, pLVar9);
                    }
                    pLVar9 = this.MCOKIKMBDEA[key];
                    auStack_80 = new();
                    auStack_80.mId = key;
                    auStack_80.mOpen_day = iVar4;
                    auStack_80.mStart_time = pSVar7;
                    auStack_80.mEnd_time = pSVar8;
                    auStack_80.mWorldboss = iVar5;
                    auStack_80.mFever_time = key != 0;
                    pLVar9.Add(auStack_80);
                    uVar11 = (uVar11) + (1);
                } while ((uVar3) != (uVar11));
            }
        }
        return;
    }

    public void LoadData_CSV_WORLDBOSS_ATTACK(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int item;
        int item_00;
        int item_01;
        int iVar6;
        string[,] this_00;
        string pSVar8;
        List<int> this_01;
        GameDefine.WorldBossAttack method_00;
        long lVar9;
        long uVar10;
        GameDefine.WorldBossAttack iStack_98;

        var this_02 = this.HCPPFOKCELC;
        this_02.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar8 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar8, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar10 = 0;
            do
            {
                lVar9 = this_00.GetLength(1);
                key = this.SafeToInt32(this_00[uVar10, 0]);
                lVar9 = this_00.GetLength(1);
                iVar2 = this.SafeToInt32(this_00[uVar10, 1]);
                lVar9 = this_00.GetLength(1);
                iVar3 = this.SafeToInt32(this_00[uVar10, 2]);
                lVar9 = this_00.GetLength(1);
                iVar4 = this.SafeToInt32(this_00[uVar10, 3]);
                lVar9 = this_00.GetLength(1);
                iVar5 = this.SafeToInt32(this_00[uVar10, 10]);
                lVar9 = this_00.GetLength(1);
                item = this.SafeToInt32(this_00[uVar10, 0xb]);
                lVar9 = this_00.GetLength(1);
                item_00 = this.SafeToInt32(this_00[uVar10, 0xc]);
                lVar9 = this_00.GetLength(1);
                item_01 = this.SafeToInt32(this_00[uVar10, 0xd]);
                lVar9 = this_00.GetLength(1);
                iVar6 = this.SafeToInt32(this_00[uVar10, 0x12]);
                lVar9 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar10, 0x13]);
                this_01 = new();
                this_01.Add(item_01);
                this_01.Add(item_00);
                this_01.Add(item);
                iStack_98 = new();
                iStack_98.mID = key;
                iStack_98.mDifficulty = (eWORLD_BOSS_ATTACK_DIFFICULTY_TYPE)iVar2;
                iStack_98.mWorldBossType = (eWORLD_BOSS_ATTACK_TYPE)iVar3;
                iStack_98.mAttackStage = iVar4;
                iStack_98.mJoinReward = iVar5;
                iStack_98.mClearRewardBronze = item;
                iStack_98.mClearRewardSilver = item_00;
                iStack_98.mClearRewardGold = item_01;
                iStack_98.mLastAttackReward = iVar6;
                iStack_98.mWorldBossIcon = pSVar8;
                iStack_98.mClearRewardList = this_01;
                this.HCPPFOKCELC.Add(key, iStack_98);
                uVar10 = (uVar10) + (1);
            } while ((uVar1) != (uVar10));
        }
        return;
    }

    public void LoadData_CSV_WORLDBOSS_GRADE(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        string[,] this_00;
        string pSVar8;
        string pSVar9;
        WorldBoss_Grade method_00;
        long lVar10;
        long uVar11;
        WorldBoss_Grade iStack_90;

        var this_01 = this.AIIJKALEINJ;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar8 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar8, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar11 = 0;
            do
            {
                lVar10 = this_00.GetLength(1);
                key = this.SafeToInt32(this_00[uVar11, 0]);
                lVar10 = this_00.GetLength(1);
                pSVar8 = this.SafeToString(this_00[uVar11, 1]);
                lVar10 = this_00.GetLength(1);
                iVar2 = this.SafeToInt32(this_00[uVar11, 2]);
                lVar10 = this_00.GetLength(1);
                iVar3 = this.SafeToInt32(this_00[uVar11, 3]);
                lVar10 = this_00.GetLength(1);
                iVar4 = this.SafeToInt32(this_00[uVar11, 4]);
                lVar10 = this_00.GetLength(1);
                iVar5 = this.SafeToInt32(this_00[uVar11, 5]);
                lVar10 = this_00.GetLength(1);
                iVar6 = this.SafeToInt32(this_00[uVar11, 6]);
                lVar10 = this_00.GetLength(1);
                pSVar9 = this.SafeToString(this_00[uVar11, 7]);
                iStack_90 = new();
                iStack_90.mWorldboss_grade = key;
                iStack_90.mGrade_desc = pSVar8;
                iStack_90.mGrade_score = iVar2;
                iStack_90.mGrade_score_season = iVar3;
                iStack_90.mGrade_reward_once = iVar4;
                iStack_90.mGrade_reward_boss = iVar5;
                iStack_90.mGrade_reward_season = iVar6;
                iStack_90.mGrade_rsc = pSVar9;
                this.AIIJKALEINJ.Add(key, iStack_90);
                uVar11 = (uVar11) + (1);
            } while ((uVar1) != (uVar11));
        }
        return;
    }

    public void LoadData_CSV_WORLDBOSS_RANK(string NKHOBNCEKHD)
    {
        int uVar1;
        int key;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        string[,] this_00;
        string message;
        WorldBoss_Rank method_00;
        long uVar11;
        long lVar12;
        WorldBoss_Rank iStack_88;

        var this_01 = this.AKHDGCCEAHF;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            message = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(message, null);
            return;
        }
        uVar1 = this_00.GetLength(0);
        if ((0) < (uVar1))
        {
            uVar11 = 0;
            do
            {
                lVar12 = this_00.GetLength(1);
                key = this.SafeToInt32(this_00[uVar11, 0]);
                lVar12 = this_00.GetLength(1);
                iVar2 = this.SafeToInt32(this_00[uVar11, 1]);
                lVar12 = this_00.GetLength(1);
                iVar3 = this.SafeToInt32(this_00[uVar11, 2]);
                lVar12 = this_00.GetLength(1);
                iVar4 = this.SafeToInt32(this_00[uVar11, 3]);
                lVar12 = this_00.GetLength(1);
                iVar5 = this.SafeToInt32(this_00[uVar11, 4]);
                lVar12 = this_00.GetLength(1);
                iVar6 = this.SafeToInt32(this_00[uVar11, 5]);
                lVar12 = this_00.GetLength(1);
                iVar7 = this.SafeToInt32(this_00[uVar11, 6]);
                lVar12 = this_00.GetLength(1);
                iVar8 = this.SafeToInt32(this_00[uVar11, 7]);
                lVar12 = this_00.GetLength(1);
                iVar9 = this.SafeToInt32(this_00[uVar11, 8]);
                iStack_88 = new();
                iStack_88.mId = key;
                iStack_88.mMin_rank = iVar2;
                iStack_88.mMax_rank = iVar3;
                iStack_88.mMin_rank_percent = iVar4;
                iStack_88.mMax_rank_percent = iVar5;
                iStack_88.mRank_reward_boss = iVar6;
                iStack_88.mRank_reward_season = iVar7;
                iStack_88.mRank_reward_boss_2 = iVar8;
                iStack_88.mRank_reward_season_2 = iVar9;
                this.AKHDGCCEAHF.Add(key, iStack_88);
                uVar11 = (uVar11) + (1);
            } while ((uVar1) != (uVar11));
        }
        return;
    }

    public void LoadData_CSV_CHAR_SPELL_EVOLUTION(string NKHOBNCEKHD)
    {
        byte uVar1;
        byte uVar2;
        bool bVar3;
        int uVar4;
        int key;
        int uVar5;
        int iVar6;
        int iVar7;
        string[,] this_00;
        string pSVar9;
        long lVar10;
        long uVar11;
        GameDefine.SpellEvolutionTableStr value;
        int iStack_64;

        var this_01 = this.mSpellEvolutionTableDictionary;
        this_01.Clear();
        this_00 = LoadCsvData(NKHOBNCEKHD, false);
        if ((this_00) == (null))
        {
            pSVar9 = string.Concat("Table Load Error : ", NKHOBNCEKHD);
            LogClass.DebugLogError(pSVar9, null);
            return;
        }
        uVar4 = this_00.GetLength(0);
        if ((0) < (uVar4))
        {
            uVar11 = 0;
            do
            {
                lVar10 = this_00.GetLength(1);
                key = int.Parse(this_00[uVar11, 0]);
                lVar10 = this_00.GetLength(1);
                uVar5 = int.Parse(this_00[uVar11, 1]);
                lVar10 = this_00.GetLength(1);
                uVar1 = byte.Parse(this_00[uVar11, 2]);
                lVar10 = this_00.GetLength(1);
                iVar6 = int.Parse(this_00[uVar11, 3]);
                lVar10 = this_00.GetLength(1);
                iVar7 = int.Parse(this_00[uVar11, 4]);
                lVar10 = this_00.GetLength(1);
                uVar2 = byte.Parse(this_00[uVar11, 5]);
                bVar3 = this.mSpellEvolutionTableDictionary.ContainsKey(key);
                if (bVar3)
                {
                    iStack_64 = key;
                    pSVar9 = string.Concat("SpellEvolutionTable already contains key : ", iStack_64);
                    LogClass.DebugLogError(pSVar9, null);
                }
                else
                {
                    value = new();
                    value.mChangeValue02 = iVar7;
                    value.mChangeValue01 = iVar6;
                    value.mTableID = key;
                    value.mActiveRate = uVar1;
                    value.mTargetTypeEnum = (ESPELL_TARGET_TYPE)uVar5;
                    value.mKeepTurn = uVar2;
                    this.mSpellEvolutionTableDictionary.Add(key, value);
                }
                uVar11 = (uVar11) + (1);
            } while ((uVar4) != (uVar11));
        }
        return;
    }

    public GuardianMissionStr GetGuardianMission(int DACPJPKFMAG)
    {
        List<GuardianMissionStr> this_02;
        this_02 = this.CLLPIFMECPA;
        return this_02.Find((LBMMGPPOFME) => LBMMGPPOFME.mID == DACPJPKFMAG);
    }

    public void InnerOnDestroy_DISPLAY_PRODUCT()
    {
        bool uVar1;
        DisplayProductStr auStack_120;
        KeyValuePair<int, DisplayProductStr> local_100;
        KeyValuePair<int, DisplayProductStr> local_c0;
        Dictionary<int, DisplayProductStr>.Enumerator local_90;

        var local_100_1 = this.HMELGDPMFPG.GetEnumerator();
        local_90 = local_100_1;
        uVar1 = local_90.MoveNext();
        while (uVar1)
        {
            local_100 = local_90.Current;
            local_c0 = local_100;
            auStack_120 = local_c0.Value;
            auStack_120.mShopIdList.Clear();
            uVar1 = local_90.MoveNext();
        }
        this.HMELGDPMFPG.Clear();
        return;
    }

    public bool IsNeedLoadClient(ETableFileName MBPNNAOKPEG)
    {
        return (MBPNNAOKPEG) != (TableManager.ETableFileName.GAME_START_VALUE);
    }

    public void SetDescriptionFileNameByLanguage(string NKHOBNCEKHD)
    {
        bool bVar1;
        int length;
        string pSVar3;
        string ppSVar5;
        StringBuilder pSVar6;
        string pSVar7;
        SystemLanguage local_44;

        pSVar6 = this.CJJBMMIHAFD;
        length = pSVar6.Length;
        pSVar6.Remove(0, length);
        pSVar7 = this.AHENHAPBAPI;
        local_44 = SystemLanguage.Korean;
        pSVar3 = local_44.ToString();
        bVar1 = pSVar7.Equals(pSVar3);
        if (bVar1)
        {
            pSVar6 = this.CJJBMMIHAFD;
            ppSVar5 = "{0}";
        }
        else
        {
            pSVar7 = this.AHENHAPBAPI;
            local_44 = SystemLanguage.Japanese;
            pSVar3 = local_44.ToString();
            bVar1 = pSVar7.Equals(pSVar3);
            if (bVar1)
            {
                pSVar6 = this.CJJBMMIHAFD;
                ppSVar5 = "{0}_jpn";
            }
            else
            {
                pSVar7 = this.AHENHAPBAPI;
                local_44 = SystemLanguage.ChineseSimplified;
                pSVar3 = local_44.ToString();
                bVar1 = pSVar7.Equals(pSVar3);
                if (bVar1)
                {
                    pSVar6 = this.CJJBMMIHAFD;
                    ppSVar5 = "{0}_zhcn";
                }
                else
                {
                    pSVar7 = this.AHENHAPBAPI;
                    local_44 = SystemLanguage.ChineseTraditional;
                    pSVar3 = local_44.ToString();
                    bVar1 = pSVar7.Equals(pSVar3);
                    if (bVar1)
                    {
                        pSVar6 = this.CJJBMMIHAFD;
                        ppSVar5 = "{0}_zhtw";
                    }
                    else
                    {
                        pSVar7 = this.AHENHAPBAPI;
                        local_44 = SystemLanguage.French;
                        pSVar3 = local_44.ToString();
                        bVar1 = pSVar7.Equals(pSVar3);
                        if (bVar1)
                        {
                            pSVar6 = this.CJJBMMIHAFD;
                            ppSVar5 = "{0}_frn";
                        }
                        else
                        {
                            pSVar7 = this.AHENHAPBAPI;
                            local_44 = SystemLanguage.German;
                            pSVar3 = local_44.ToString();
                            bVar1 = pSVar7.Equals(pSVar3);
                            if (bVar1)
                            {
                                pSVar6 = this.CJJBMMIHAFD;
                                ppSVar5 = "{0}_ger";
                            }
                            else
                            {
                                pSVar7 = this.AHENHAPBAPI;
                                local_44 = SystemLanguage.Thai;
                                pSVar3 = local_44.ToString();
                                bVar1 = pSVar7.Equals(pSVar3);
                                if (bVar1)
                                {
                                    pSVar6 = this.CJJBMMIHAFD;
                                    ppSVar5 = "{0}_tha";
                                }
                                else
                                {
                                    pSVar7 = this.AHENHAPBAPI;
                                    local_44 = SystemLanguage.Spanish;
                                    pSVar3 = local_44.ToString();
                                    bVar1 = pSVar7.Equals(pSVar3);
                                    if (bVar1)
                                    {
                                        pSVar6 = this.CJJBMMIHAFD;
                                        ppSVar5 = "{0}_esp";
                                    }
                                    else
                                    {
                                        pSVar7 = this.AHENHAPBAPI;
                                        local_44 = SystemLanguage.Portuguese;
                                        pSVar3 = local_44.ToString();
                                        bVar1 = pSVar7.Equals(pSVar3);
                                        if (bVar1)
                                        {
                                            pSVar6 = this.CJJBMMIHAFD;
                                            ppSVar5 = "{0}_prt";
                                        }
                                        else
                                        {
                                            pSVar7 = this.AHENHAPBAPI;
                                            local_44 = SystemLanguage.Russian;
                                            pSVar3 = local_44.ToString();
                                            bVar1 = pSVar7.Equals(pSVar3);
                                            pSVar6 = this.CJJBMMIHAFD;
                                            if (bVar1)
                                            {
                                                ppSVar5 = "{0}_rus";
                                            }
                                            else
                                            {
                                                ppSVar5 = "{0}_eng";
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        pSVar6.AppendFormat(ppSVar5, NKHOBNCEKHD);
        return;
    }

    public void SetDescriptionLanguage()
    {
        bool bVar1;
        string pSVar2;

        pSVar2 = LocalPlayerData.GetString(LocalPlayerData.Type.LANGUAGE);
        this.AHENHAPBAPI = pSVar2;
        bVar1 = string.IsNullOrEmpty(pSVar2);
        if (bVar1)
        {
            pSVar2 = UtilityClass.GetLanguageByDeviceLanguage();
            this.AHENHAPBAPI = pSVar2;
        }
        return;
    }

    public void Start_Load_ClientTableData()
    {
        IEnumerator routine;
        routine = this.Load_ClientTableData();
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator Load_ClientTableData()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        EDevicePerformanceType GVar3;
        string pSVar6;
        string pSVar7;
        UPResourceManager pUVar8;
        TableManager this_00;
        string this_01;
        int iStack_64;

        while(true)
        {
            bVar1 = false;
            if ((DKPPOLODFOJ) == (1))
            {
                iVar2 = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = this;
                this_01 = String.Empty;
                iStack_64 = 0;
                do
                {
                    iVar2 = this_01.Length;
                    this_01.Remove(0, iVar2);
                    this_01 = ((ELocalTableFileName) iStack_64).ToString();
                    pSVar6 = this_01.ToUpper();
                    pSVar6 = string.Concat("LoadData_CSV_", pSVar6);
                    pSVar7 = this_01.ToLower();
                    pSVar7 = UtilityClass.StrFormat("{0}", pSVar7);
                    this_00.SendMessage(pSVar6, pSVar7, SendMessageOptions.RequireReceiver);
                    GVar3 = DeviceInfo.GetDeviceMemoryType();
                    if ((GVar3) < (GameDefine.EDevicePerformanceType.Normal))
                    {
                        pUVar8 = UPResourceManager.Instance;
                        pUVar8.ClearMemoryAndResource();
                    }
                    iStack_64 = (iStack_64) + (1);
                } while ((iStack_64) < (5));
                pUVar8 = UPResourceManager.Instance;
                pUVar8.ClearMemoryAndResource();
                iVar2 = 1;
                bVar1 = true;
                HNDLHAEMIJF = null;
            }
            DKPPOLODFOJ = iVar2;
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public string GetCharacterName(int PLBNEMIOIHO)
    {
        bool uVar1;
        CharacterTableStr auStack_368;
        Dictionary<int, CharacterTableStr>.Enumerator auStack_2b0;
        KeyValuePair<int, CharacterTableStr> auStack_1d8;
        Dictionary<int, CharacterTableStr>.Enumerator auStack_118;

        auStack_2b0 = this.mCharacterTableDictionary.GetEnumerator();
        auStack_118 = auStack_2b0;
        do
        {
            uVar1 = auStack_118.MoveNext();
            if (!uVar1)
            {
                return this.GetCharacterTable(0).mCharNameStr;
            }
            auStack_1d8 = auStack_118.Current;
            auStack_368 = auStack_1d8.Value;
        } while ((auStack_368.mCharacterGroupUID) != (PLBNEMIOIHO));
        auStack_1d8 = auStack_118.Current;
        auStack_368 = auStack_1d8.Value;
        return this.GetCharacterTable(auStack_368.mID).mCharNameStr;
    }

    public GameDefine.ECHAR_ATTACK_RANGE_TYPE GetAttackRangeType(int CKNCLBKBLOG)
    {
        CharacterAttackRangeTableStr GStack_40;
        if ((CKNCLBKBLOG) != (0))
        {
            GStack_40 = this.GetAttackRangeTable(CKNCLBKBLOG);
            return GStack_40.mAttackRangeTypeEnum;
        }
        return GameDefine.ECHAR_ATTACK_RANGE_TYPE.NONE;
    }

    public FriendshipStr GetFriendshipTable(int DACPJPKFMAG)
    {
        List<FriendshipStr> this_02;

        this_02 = this.FKODEKGDLCI;
        return this_02.Find((LGMPNDOONNL) => LGMPNDOONNL.mId == DACPJPKFMAG);
    }

    public GoodsStr GetGoodsTable(EGAME_GOODS_TYPE MONLJJHCJDM)
    {
        bool bVar1;
        string message;

        bVar1 = this.PKIKOOCDKFP.ContainsKey((int)MONLJJHCJDM);
        if (!(bVar1))
        {
            message = UtilityClass.StrFormat("Find Not item. goods_type({0})", MONLJJHCJDM.ToString());
            LogClass.DebugLogError(message, null);
            return new();
        }
        return this.PKIKOOCDKFP[(int)MONLJJHCJDM];
    }

    public SkillTableStr GetSkillTable(int CKNCLBKBLOG)
    {
        bool bVar1;
        string message;
        int local_34;

        bVar1 = this.mSkillTableDictionary.ContainsKey(CKNCLBKBLOG);
        if (!(bVar1))
        {
            local_34 = CKNCLBKBLOG;
            message = string.Concat("GetSkillTable ID not Found : ", local_34.ToString());
            LogClass.DebugLogError(message, null);
            return new();
        }
        return this.mSkillTableDictionary[CKNCLBKBLOG];
    }

    public StageUserPlacementTableStr GetStageUserPlacementTable(int DFBGOIHJNKO)
    {
        StageUserPlacementTableStr GVar1;

        GVar1 = this.BFMBPMNEKGL[DFBGOIHJNKO];
        return GVar1;
    }

    public List<WaveTableStr> GetWaveTable(int MILIDGAJGPL)
    {
        bool bVar1;
        string message;
        List<WaveTableStr> pLVar2;
        int local_24;

        bVar1 = this.BNEDMFDMGGB.ContainsKey(MILIDGAJGPL);
        if (!(bVar1))
        {
            local_24 = MILIDGAJGPL;
            message = string.Concat("Not Exist Wave Table ID ", local_24.ToString());
            LogClass.DebugLogError(message, null);
        }
        pLVar2 = this.BNEDMFDMGGB[MILIDGAJGPL];
        return pLVar2;
    }

    public bool IsBlockedFunctionControlInt(string NBFKAKBLABM, int FMMGKJGOMID)
    {
        bool bVar1;
        FunctionControlStr GStack_58;

        bVar1 = this.IsBlockedFunctionControl(NBFKAKBLABM);
        if (bVar1)
        {
            GStack_58 = this.CBODMJPCIHG[NBFKAKBLABM];
            if ((GStack_58.mListControlInt) != (null))
            {
                GStack_58 = this.CBODMJPCIHG[NBFKAKBLABM];
                bVar1 = GStack_58.mListControlInt.Contains(FMMGKJGOMID);
                if (bVar1)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void SetPlacementTableForWave(StageStr KGLIBNHAPHA)
    {
        float fVar1;
        bool bVar2;
        int iVar3;
        string message;
        List<Vector2> this_00;
        List<CharacterPlacementTableStr> this_01;
        int index;
        PlacementTableStr GVar4;
        Vector2 aVStack_4d0;
        CharacterPlacementTableStr GStack_488;
        CharacterPlacementTableStr GStack_1e8;

        iVar3 = KGLIBNHAPHA.mRoundTableIDList[0];
        var GStack_1e8_rnd = this.COIPCJNHPKE[iVar3];
        this.GetWaveTable(KGLIBNHAPHA.mWaveID);
        bVar2 = this.MMJLINNLMFC.ContainsKey(GStack_1e8_rnd.mPlacementTableID);
        if (!(bVar2))
        {
            message = string.Concat("Not Exist Placement Table ID ", GStack_1e8_rnd.mPlacementTableID);
            LogClass.DebugLogError(message, null);
        }
        GVar4 = this.MMJLINNLMFC[GStack_1e8_rnd.mPlacementTableID];
        this_01 = GVar4.mCharacterPlacementList;
        this_00 = new();
        index = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            GStack_1e8 = this_01[index];
            fVar1 = GStack_1e8.mStartPositionX;
            if ((this_01) == (null))
            {
                break;
            }
            GStack_488 = this_01[index];
            aVStack_4d0 = new(fVar1, GStack_488.mStartPositionY);
            this_00.Add(aVStack_4d0);
            index = (index) + (1);
        }
    }

    public CharacterAttackRangeTableStr GetAttackRangeTable(int CKNCLBKBLOG)
    {
        bool bVar1;
        string message;
        int local_34;

        bVar1 = this.DAOJHFIBOJE.ContainsKey(CKNCLBKBLOG);
        if (!(bVar1))
        {
            local_34 = CKNCLBKBLOG;
            message = string.Concat("No such attack range table : ", local_34.ToString());
            LogClass.DebugLogError(message, null);
            return new();
        }
        return this.DAOJHFIBOJE[CKNCLBKBLOG];
    }

    public DungeonRankMissionTableStr GetDungeonRankMissionTable(int NBFKAKBLABM)
    {
        DungeonRankMissionTableStr GVar1;
        GVar1 = this.COPPFKAIABA[NBFKAKBLABM];
        return GVar1;
    }

    public ItemTableStr GetItemInfo(int NBFKAKBLABM)
    {
        bool bVar1;
        bVar1 = this.FBMBIEOKOKO.ContainsKey(NBFKAKBLABM);
        if (!(bVar1))
        {
            return new();
        }
        return this.FBMBIEOKOKO[NBFKAKBLABM];
    }

    public List<RewardTableStr> GetRewardTable(int NBFKAKBLABM)
    {
        bool bVar1;
        List<RewardTableStr> pLVar2;

        bVar1 = this.KHIAINPBEEP.ContainsKey(NBFKAKBLABM);
        if (!(bVar1))
        {
            pLVar2 = new();
            return pLVar2;
        }
        pLVar2 = this.KHIAINPBEEP[NBFKAKBLABM];
        return pLVar2;
    }

    public SkillTableLevelDataStr GetSkillTableLevelData(int CKNCLBKBLOG, int JAGEBEIHFIP)
    {
        bool bVar1;
        int iVar2;
        object[] pOVar3;
        string pSVar7;
        int index;
        SkillTableStr local_140;
        int local_d4;
        int local_d0;
        int local_cc;
        SkillTableStr local_c8;

        bVar1 = this.mSkillTableDictionary.ContainsKey(CKNCLBKBLOG);
        if (!(bVar1))
        {
            pOVar3 = new object[4];
            pOVar3[0] = "GetSkillTabelLevelData ID not found: ";
            pOVar3[1] = CKNCLBKBLOG.ToString();
            pOVar3[2] = ", ";
            pOVar3[3] = JAGEBEIHFIP.ToString();
            pSVar7 = string.Concat(pOVar3);
            LogClass.DebugLogError(pSVar7, null);
        }
        local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
        if ((local_c8.mObjectBuffType) == OBJECT_BUFF_TYPE.NEXUS)
        {
            JAGEBEIHFIP = 1;
            local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
            iVar2 = local_c8.mLevelDataList.Count;
            if ((JAGEBEIHFIP) <= (iVar2))
            {
                local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
                index = (JAGEBEIHFIP) + (-(1));
                local_140.mLevelDataList = local_c8.mLevelDataList;
                return local_140.mLevelDataList[index];
            }
        }
        else
        {
            local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
            if ((local_c8.mObjectBuffType) == OBJECT_BUFF_TYPE.GUILD)
            {
                JAGEBEIHFIP = 1;
                local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
                iVar2 = local_c8.mLevelDataList.Count;
                if ((JAGEBEIHFIP) <= (iVar2))
                {
                    local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
                    index = (JAGEBEIHFIP) + (-(1));
                    local_140.mLevelDataList = local_c8.mLevelDataList;
                    return local_140.mLevelDataList[index];
                }
            }
            else if ((0) < (JAGEBEIHFIP))
            {
                local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
                iVar2 = local_c8.mLevelDataList.Count;
                if ((JAGEBEIHFIP) <= (iVar2))
                {
                    local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
                    index = (JAGEBEIHFIP) + (-(1));
                    local_140.mLevelDataList = local_c8.mLevelDataList;
                    return local_140.mLevelDataList[index];
                }
            }
        }
        pOVar3 = new object[6];
        pOVar3[0] = "GetSkillTableLevelData index wrong : ";
        local_cc = CKNCLBKBLOG;
        pOVar3[1] = local_cc.ToString();
        pOVar3[2] = ", ";
        local_d0 = JAGEBEIHFIP;
        pOVar3[3] = local_d0.ToString();
        pOVar3[4] = ", ";
        local_c8 = this.mSkillTableDictionary[CKNCLBKBLOG];
        local_d4 = local_c8.mLevelDataList.Count;
        pOVar3[5] = local_d4.ToString();
        pSVar7 = string.Concat(pOVar3);
        LogClass.DebugLogError(pSVar7, null);
        local_140 = this.mSkillTableDictionary[CKNCLBKBLOG];
        index = 0;
        return local_140.mLevelDataList[index];
    }

    public List<CharacterTableStr> GetCharacterTableListByGroupId(int PLBNEMIOIHO)
    {
        bool bVar1;
        List<CharacterTableStr> this_00;
        bool uVar2;
        Dictionary<int, CharacterTableStr>.Enumerator DStack_388;
        CharacterTableStr GStack_118;

        this_00 = new();
        DStack_388 = this.mCharacterTableDictionary.GetEnumerator();
        var auStack_1f0 = DStack_388;
        uVar2 = auStack_1f0.MoveNext();
        do
        {
            if (!uVar2)
            {
                return this_00;
            }
            var auStack_2b0 = auStack_1f0.Current;
            GStack_118 = auStack_2b0.Value;
            if ((GStack_118.mCharacterGroupUID) == (PLBNEMIOIHO))
            {
                auStack_2b0 = auStack_1f0.Current;
                GStack_118 = auStack_2b0.Value;
                bVar1 = this.IsBlockedHideCharInCollection(GStack_118.mID);
                if (!(bVar1))
                {
                    auStack_2b0 = auStack_1f0.Current;
                    GStack_118 = auStack_2b0.Value;
                    if ((((GStack_118.mHideColliection) != (1)) || EditorGameOption.IsAbiMode || Application.isEditor))
                    {
                        auStack_2b0 = auStack_1f0.Current;
                        var auStack_440 = auStack_2b0.Value;
                        GStack_118 = auStack_440;
                        this_00.Add(GStack_118);
                    }
                }
            }
            uVar2 = auStack_1f0.MoveNext();
        } while (true);
    }

    public CommonRscStr GetCommonRscInfoByKeyWithLanguage(string LHMIFGOPIPP)
    {
        bool bVar1;
        int key;
        Dictionary<int, CommonRscStr> this_00;

        bVar1 = this.DKKAOCDEGFJ.ContainsKey(LHMIFGOPIPP);
        this_00 = this.KNEBPFLHHMC;
        if (bVar1)
        {
            key = this.GetCommonRscUID(LHMIFGOPIPP);
        }
        else
        {
            key = this.GetCommonRscIDByLang(LHMIFGOPIPP);
        }
        return this_00[key];
    }

    public int GetCommonRscIDByLang(string LHMIFGOPIPP)
    {
        bool bVar1;
        int iVar2;
        StringBuilder this_00;
        string value;
        Dictionary<string, int> pDVar4;

        this_00 = new();
        this_00.Append(LHMIFGOPIPP);
        this_00.Append("_");
        value = UtilityClass.GetLangStringForUIResources();
        if ((this_00) != (null))
        {
            this_00.Append(value);
            pDVar4 = this.DKKAOCDEGFJ;
            var pOVar3 = this_00.ToString();
            bVar1 = pDVar4.ContainsKey(pOVar3);
            if (bVar1)
            {
                pDVar4 = this.DKKAOCDEGFJ;
                pOVar3 = this_00.ToString();
                iVar2 = pDVar4[pOVar3];
                return iVar2;
            }
            return 0;
        }
        return 0;
    }

    public Dictionary<EEQUIPMENT_STAT_TYPE, EquipmentOptionStr> GetOptionAll(int JGFBHGCBGEO)
    {
        bool bVar1;
        Dictionary<EEQUIPMENT_STAT_TYPE, EquipmentOptionStr> pDVar2;

        bVar1 = this.NMNOLKNOFBF.ContainsKey(JGFBHGCBGEO);
        if (!(bVar1))
        {
            pDVar2 = new();
            return pDVar2;
        }
        pDVar2 = this.NMNOLKNOFBF[JGFBHGCBGEO];
        return pDVar2;
    }

    public DungeonLimitTalbeStr GetDungeonLimitTable(int NBFKAKBLABM)
    {
        DungeonLimitTalbeStr GVar1;
        GVar1 = this.MMCLCMOOMMC[NBFKAKBLABM];
        return GVar1;
    }

    internal SpellTableStr GetSpellTable(int CKNCLBKBLOG)
    {
        int iVar1;
        int key;
        bool bVar2;
        int iVar3;
        string message;
        object[] args;
        SpellEvolutionTableStr GVar7;

        bVar2 = this.mSpellTableDictionary.ContainsKey(CKNCLBKBLOG);
        if (!(bVar2))
        {
            iVar3 = Mathf.RoundToInt((CKNCLBKBLOG) * (0.0001f));
            iVar1 = (CKNCLBKBLOG) + ((iVar3) * (-(10000)));
            if ((iVar1) < (1000))
            {
                message = string.Concat("GetSpellTable Error : ", CKNCLBKBLOG);
            }
            else
            {
                key = (CKNCLBKBLOG) + (-(1000));
                bVar2 = this.mSpellTableDictionary.ContainsKey(key);
                if (bVar2)
                {
                    if ((this.mSpellTableDictionary) != (null))
                    {
                        var local_f8 = this.mSpellTableDictionary[key];
                        iVar3 = Mathf.RoundToInt((iVar1) * (0.01f));
                        GVar7 = this.GetSpellEvolutionTable(CKNCLBKBLOG, (CKNCLBKBLOG) + (((iVar3) * (-(100))) + (100)));

                        local_f8.mActiveRate = (byte)((GVar7.mActiveRate) + (local_f8.mActiveRate));
                        local_f8.mTargetTypeEnum = GVar7.mTargetTypeEnum;
                        local_f8.mKeepTurn = (byte)((local_f8.mKeepTurn) + (GVar7.mKeepTurn));
                        local_f8.mTableID = CKNCLBKBLOG;
                        local_f8.mChangeValue01 = (local_f8.mChangeValue01) + (GVar7.mChangeValue01);
                        local_f8.mChangeValue02 = (local_f8.mChangeValue02) + (GVar7.mChangeValue02);

                        return local_f8;
                    }
                }
                args = new object[4];
                args[0] = "GetSpellTable Error Spell ID:";
                args[1] = CKNCLBKBLOG;
                args[2] = ", Evolution: ";
                args[3] = key;
                message = string.Concat(args);
            }
            LogClass.DebugLogError(message, null);
        }
        if ((this.mSpellTableDictionary) != (null))
        {
            return this.mSpellTableDictionary[CKNCLBKBLOG];
        }
        return new();
    }

    public SpellEvolutionTableStr GetSpellEvolutionTable(int AMFMKALHDLF, int EOINJNGAJPB)
    {
        bool bVar1;
        object[] args;
        string message;
        SpellEvolutionTableStr GVar5;
        int local_38;
        int local_34;

        bVar1 = this.mSpellEvolutionTableDictionary.ContainsKey(EOINJNGAJPB);
        if (bVar1)
        {
            GVar5 = this.mSpellEvolutionTableDictionary[EOINJNGAJPB];
        }
        else
        {
            args = new object[4];
            args[0] = "GetSpellEvolutionTable Error : ";
            local_34 = AMFMKALHDLF;
            args[1] = local_34;
            args[2] = ", Evolution: ";
            local_38 = EOINJNGAJPB;
            args[3] = local_38;
            message = string.Concat(args);
            LogClass.DebugLogError(message, null);
            GVar5 = new();
        }
        return GVar5;
    }


    public PvpGrade GetPvpGradeByScore(GameDefine.PVP_GRADE_TYPE OMFLOJFMKNO, int KINPMMEHMJP)
    {
        int iVar1;
        List<PvpGrade> this_00;
        int index;
        PvpGrade GStack_78;

        this_00 = this.GKPFLDDMJJF[(int)OMFLOJFMKNO];
        index = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                index = 0;
                return this_00[index];
            }
            GStack_78 = this_00[index];
            if ((GStack_78.mMin_score) <= (KINPMMEHMJP))
            {
                GStack_78 = this_00[index];
                if ((KINPMMEHMJP) <= (GStack_78.mMax_score))
                {
                    return this_00[index];
                }
            }
            index = (index) + (1);
        } while (true);
    }


    public IEnumerator Load_AssetBundlesTableData()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        StringBuilder ACAJLFHPPNB = null;
        StringBuilder IOEIOJKAPIP = null;
        string GDAPOOBHGNI = string.Empty;
        UI_Title JMHCOIGENCD = null;
        float FLFJKLFIKHB = 0;
        int MIHOOCHPFGO = 0;
        TableManager.ETableFileName CDLNJBKJEBL = TableManager.ETableFileName.DESCRIPTION;

        int iVar1;
        int uVar2;
        bool bVar5;
        int iVar6;
        EDevicePerformanceType GVar7;
        StringBuilder pSVar8;
        UIManager this_00;
        UI_Title pUVar9;
        string pSVar12;
        CommonMessageBox pCVar13;
        TableManager this_01;
        object value;
        UPResourceManager pUVar14;
        IEnumerator routine;
        Coroutine pCVar15;
        string ppSVar16;
        TableManager this_02;
        TableManager.ETableFileName piVar18;
        ETableFileName MBPNNAOKPEG;
        string pSVar19;
        string pSVar20;
        float fVar21;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            bVar5 = false;
            if ((iVar1) == (2))
            {
                iVar6 = -(1);
                DKPPOLODFOJ = iVar6;

                if (bVar5)
                {
                    yield return HNDLHAEMIJF;
                    continue;
                }
                else
                {
                    yield break;
                }
            }
            this_02 = this;
            if ((iVar1) == (1))
            {
                DKPPOLODFOJ = -(1);
                MBPNNAOKPEG = (CDLNJBKJEBL) + 1;
                CDLNJBKJEBL = MBPNNAOKPEG;
                goto TopOfLoop;
            }
            if ((iVar1) != (0))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            pSVar8 = new();
            ACAJLFHPPNB = pSVar8;
            pSVar8 = new();
            IOEIOJKAPIP = pSVar8;
            GDAPOOBHGNI = String.Empty;
            this_00 = UIManager.Instance;
            pUVar9 = this_00.GetCurrentMainUI() as UI_Title;
            JMHCOIGENCD = pUVar9;
            fVar21 = Time.realtimeSinceStartup;
            MBPNNAOKPEG = TableManager.ETableFileName.DESCRIPTION;
            FLFJKLFIKHB = fVar21;
            MIHOOCHPFGO = 0;
            CDLNJBKJEBL = 0;
        TopOfLoop:
            while (MBPNNAOKPEG < ETableFileName.MAX_COUNT)
            {
                piVar18 = CDLNJBKJEBL;
                bVar5 = this_02.IsNeedLoadClient(MBPNNAOKPEG);
                if (bVar5)
                {
                    pSVar8 = IOEIOJKAPIP;
                    iVar6 = pSVar8.Length;
                    pSVar8.Remove(0, iVar6);
                    pSVar19 = GDAPOOBHGNI;
                    iVar6 = pSVar19.Length;
                    pSVar19.Remove(0, iVar6);
                    pSVar19 = piVar18.ToString();
                    pSVar8 = IOEIOJKAPIP;
                    GDAPOOBHGNI = pSVar19;
                    pSVar19 = Application.persistentDataPath;
                    iVar1 = (int)piVar18;
#if CSDP_BUNDLES_AS_TEXT
                    if (iVar1 == 70 || iVar1 == 71 || iVar1 == 72 || iVar1 == 73 || iVar1 == 74)
                    {
                        pSVar20 = Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                        pSVar12 = GDAPOOBHGNI.ToLower();
                        pSVar8.AppendFormat("{0}/{1}/{2}.bytes", pSVar19, pSVar20, pSVar12);
                        pSVar8 = ACAJLFHPPNB;
                        iVar6 = pSVar8.Length;
                        pSVar8.Remove(0, iVar6);
                        pSVar8 = ACAJLFHPPNB;
                        pSVar19 = Application.persistentDataPath;
                        pSVar20 = Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                        pSVar12 = GDAPOOBHGNI.ToLower();
                        pSVar8.AppendFormat("{0}/{1}/{2}.bytes", pSVar19, pSVar20, pSVar12);
                    }
                    else
                    {
                        pSVar20 = Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                        pSVar12 = GDAPOOBHGNI.ToLower();
                        pSVar8.AppendFormat("{0}/{1}/{2}.txt", pSVar19, pSVar20, pSVar12);
                        pSVar8 = ACAJLFHPPNB;
                        iVar6 = pSVar8.Length;
                        pSVar8.Remove(0, iVar6);
                        pSVar8 = ACAJLFHPPNB;
                        pSVar19 = GDAPOOBHGNI.ToLower();
                        pSVar8.AppendFormat("Table/{0}", pSVar19);
                    }
#else
                    if (iVar1 == 70 || iVar1 == 71 || iVar1 == 72 || iVar1 == 73 || iVar1 == 74)
                    {
                        pSVar20 = Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                        pSVar12 = GDAPOOBHGNI.ToLower();
                        pSVar8.AppendFormat("{0}/{1}/data_{2}.bytes", pSVar19, pSVar20, pSVar12);
                        pSVar8 = ACAJLFHPPNB;
                        iVar6 = pSVar8.Length;
                        pSVar8.Remove(0, iVar6);
                        pSVar8 = ACAJLFHPPNB;
                        pSVar19 = Application.persistentDataPath;
                        pSVar20 = Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                        pSVar12 = GDAPOOBHGNI.ToLower();
                        pSVar8.AppendFormat("{0}/{1}/data_{2}.bytes", pSVar19, pSVar20, pSVar12);
                    }
                    else
                    {
                        pSVar20 = Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                        pSVar12 = GDAPOOBHGNI.ToLower();
                        pSVar8.AppendFormat("{0}/{1}/data_{2}.ab", pSVar19, pSVar20, pSVar12);
                        pSVar8 = ACAJLFHPPNB;
                        iVar6 = pSVar8.Length;
                        pSVar8.Remove(0, iVar6);
                        pSVar8 = ACAJLFHPPNB;
                        pSVar19 = GDAPOOBHGNI.ToLower();
                        pSVar8.AppendFormat("Table/{0}", pSVar19);
                    }
#endif
                    pSVar8 = IOEIOJKAPIP;
                    pSVar19 = pSVar8.ToString();
                    bVar5 = File.Exists(pSVar19);
                    if (!(bVar5))
                    {
                        pSVar8 = ACAJLFHPPNB;
                        pSVar19 = UtilityClass.StrFormat("Not exist Table File: {0}", pSVar8);
                        LogClass.DebugLogWarning(pSVar19, null);
                        pCVar13 = CommonMessageBox.Instance;
                        pSVar19 = GDAPOOBHGNI;
                        this_01 = TableManager.Instance;
                        pSVar20 = this_01.GetDescription("common0003");
                        pSVar12 = "Not exist Table File";
                        pCVar13 = pCVar13.ShowOk(pSVar12, pSVar19, pSVar20, (HAIGDEJKPGC) =>
                        {
                            UPSceneManager this_00;
                            if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                            {
                                return;
                            }
                            this_00 = UPSceneManager.Instance;
                            this_00.GameStart(true);
                            return;
                        });
                        pCVar13.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                        break;
                    }
                    pSVar19 = GDAPOOBHGNI;
                    if ((int)piVar18 == 70 || (int)piVar18 == 71 || (int)piVar18 == 72 || (int)piVar18 == 73 || (int)piVar18 == 74)
                    {
                        pSVar19 = pSVar19.ToUpper();
                        ppSVar16 = "LoadData_Binary_";
                    }
                    else
                    {
                        pSVar19 = pSVar19.ToUpper();
                        ppSVar16 = "LoadData_CSV_";
                    }
                    pSVar19 = string.Concat(ppSVar16, pSVar19);
                    pSVar8 = ACAJLFHPPNB;
                    value = pSVar8.ToString();
                    this_02.SendMessage(pSVar19, value, SendMessageOptions.RequireReceiver);
                    GVar7 = DeviceInfo.GetDeviceMemoryType();
                    if ((GVar7) < (GameDefine.EDevicePerformanceType.Normal))
                    {
                        pUVar14 = UPResourceManager.Instance;
                        pUVar14.ClearMemoryAndResource();
                    }
                    fVar21 = Time.realtimeSinceStartup;
                    if ((0.15f) < ((fVar21) - (FLFJKLFIKHB)))
                    {
                        uVar2 = (int)piVar18;
                        fVar21 = Time.realtimeSinceStartup;
                        FLFJKLFIKHB = fVar21;
                        pUVar9 = JMHCOIGENCD;
                        bVar5 = pUVar9 != null;
                        if (bVar5)
                        {
                            if (((uVar2) & (1)) == (0))
                            {
                                fVar21 = 1.0f;
                            }
                            else
                            {
                                fVar21 = 0.0f;
                            }
                            JMHCOIGENCD.SetLoadingProgress(fVar21, ((((int)piVar18) / (122.0f)) * (0.49f)) + (0.3f));
                        }
                        if ((MIHOOCHPFGO) == (0))
                        {
                            iVar6 = 1;
                            if (((int)piVar18) < (0x39))
                            {
                                pCVar15 = null;
                                goto LAB_01858c20;
                            }
                            MIHOOCHPFGO = 1;
                            pUVar9 = JMHCOIGENCD;
                            pUVar9.PatchEventHandler(Patch.Enum.State.MakeInfo, 2, null, null, null, null, null);
                        }
                        pCVar15 = null;
                        iVar6 = 1;
                        goto LAB_01858c20;
                    }
                }
                MBPNNAOKPEG = (CDLNJBKJEBL) + 1;
                CDLNJBKJEBL = MBPNNAOKPEG;
            }
            pUVar14 = UPResourceManager.Instance;
            pUVar14.ClearMemoryAndResource();
            routine = this_02.ConnectTableDatas();
            pCVar15 = this_02.StartCoroutine(routine);
            iVar6 = 2;
        LAB_01858c20:
            HNDLHAEMIJF = pCVar15;
            bVar5 = true;
            DKPPOLODFOJ = iVar6;
            
            if (bVar5)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public List<ContentsDownloadRsc> GetContentsDownloadRscTables()
    {
        return this.HEAMFBJCGOE;
    }

    public void SetTestFunctionControlStr()
    {
        return;
    }

    public void ParseFunctionControl(Dictionary<string, object> JBMDFANLJNF)
    {
        byte bVar1;
        bool bVar2;
        int iVar3;
        Dictionary<string, object> pDVar4;
        string pSVar4;
        bool uVar5;
        Dictionary<string, object> this_00;
        object pUVar6;
        List<object> pLVar7;
        object pDVar8;
        string pSVar9;
        char[] pCVar10;
        string[] pSVar12;
        List<object> this_01;
        List<string> this_02;
        List<int> this_03;
        List<string> pLVar7_li = new();
        uint uVar14;
        int iVar15;
        KeyValuePair<string, object> KVar16;
        Dictionary<string, object>.Enumerator auStack_c8;
        FunctionControlStr auStack_c8_fn;
        KeyValuePair<string, object> auStack_a0;
        Dictionary<string, object>.Enumerator pDStack_90;

        if (((JBMDFANLJNF) != (null)) && JBMDFANLJNF.ContainsKey("control_list") && JBMDFANLJNF["control_list"] != null)
        {
            pDVar4 = JBMDFANLJNF["control_list"] as Dictionary<string, object>;
            pSVar4 = SystemInfo.deviceModel;
            pSVar4 = pSVar4.ToLower();
            this.OLEMNFFNGHE = pSVar4;
            pSVar4 = pSVar4.Replace(',', '_');
            this.OLEMNFFNGHE = pSVar4;
            this.CBODMJPCIHG.Clear();
            auStack_c8 = pDVar4.GetEnumerator();
            pDStack_90 = auStack_c8;
            uVar5 = pDStack_90.MoveNext();
            while (uVar5)
            {
                KVar16 = pDStack_90.Current;
                auStack_a0 = KVar16;
                pSVar4 = auStack_a0.Key;
                KVar16 = pDStack_90.Current;
                auStack_a0 = KVar16;
                this_00 = auStack_a0.Value as Dictionary<string, object>;
                bVar2 = pSVar4.Equals("Version");
                if (!(bVar2))
                {
                    pUVar6 = this_00["device"];
                    if ((pUVar6) == (null))
                    {
                        this_02 = null;
                    }
                    else
                    {
                        pLVar7 = this_00["device"] as List<object>;
                        pDVar8 = pLVar7[0];
                        pSVar9 = this.SafeToString(pDVar8);
                        bVar2 = string.IsNullOrEmpty(pSVar9);
                        this_02 = null;
                        if (!(bVar2))
                        {
                            this_02 = new();
                            pCVar10 = new char[1];
                            pCVar10[0] = ';';
                            pSVar12 = pSVar9.Split(pCVar10);
                            uVar14 = 0;
                            while (true)
                            {
                                if ((pSVar12.Length) <= (uVar14))
                                {
                                    break;
                                }
                                var pDVar8_s = pSVar12[uVar14].ToLower();
                                this_02.Add(pDVar8_s);
                                uVar14 = (uVar14) + (1);
                            }
                        }
                    }
                    pUVar6 = this_00["control_int"];
                    if ((pUVar6) == (null))
                    {
                        this_03 = null;
                    }
                    else
                    {
                        pLVar7 = this_00["control_int"] as List<object>;
                        this_03 = null;
                        iVar15 = 0;
                        while (true)
                        {
                            iVar3 = pLVar7.Count;
                            if ((iVar3) <= (iVar15))
                            {
                                break;
                            }
                            pDVar8 = pLVar7[iVar15];
                            pSVar9 = this.SafeToString(pDVar8);
                            bVar2 = string.IsNullOrEmpty(pSVar9);
                            if (!(bVar2))
                            {
                                if ((this_03) == (null))
                                {
                                    this_03 = new();
                                }
                                pCVar10 = new char[1];
                                pCVar10[0] = ';';
                                pSVar12 = pSVar9.Split(pCVar10);
                                uVar14 = 0;
                                while (true)
                                {
                                    if ((pSVar12.Length) <= (uVar14))
                                    {
                                        break;
                                    }
                                    iVar3 = this.SafeToInt32(pSVar12[uVar14]);
                                    this_03.Add(iVar3);
                                    uVar14 = (uVar14) + (1);
                                }
                            }
                            iVar15 = (iVar15) + (1);
                        }
                    }
                    pUVar6 = this_00["control_string"];
                    if ((pUVar6) == (null))
                    {
                        pLVar7 = null;
                    }
                    else
                    {
                        this_01 = this_00["control_string"] as List<object>;
                        pLVar7_li = null;
                        iVar15 = 0;
                        while (true)
                        {
                            iVar3 = this_01.Count;
                            if ((iVar3) <= (iVar15))
                            {
                                break;
                            }
                            pDVar8 = this_01[iVar15];
                            pSVar9 = this.SafeToString(pDVar8);
                            bVar2 = string.IsNullOrEmpty(pSVar9);
                            if (!(bVar2))
                            {
                                if ((pLVar7_li) == (null))
                                {
                                    pLVar7_li = new();
                                }
                                pCVar10 = new char[1];
                                pCVar10[0] = ';';
                                pSVar12 = pSVar9.Split(pCVar10);
                                uVar14 = 0;
                                while (true)
                                {
                                    if ((pSVar12.Length) <= (uVar14))
                                    {
                                        break;
                                    }
                                    pLVar7_li.Add(pSVar12[uVar14]);
                                    uVar14 = (uVar14) + (1);
                                }
                            }
                            iVar15 = (iVar15) + (1);
                        }
                    }
                    bVar2 = this.CBODMJPCIHG.ContainsKey(pSVar4);
                    if (bVar2)
                    {
                        pUVar6 = this_00["control_int"];
                        if ((pUVar6) != (null))
                        {
                            pLVar7 = this_00["control_int"] as List<object>;
                            iVar15 = 0;
                            while (true)
                            {
                                iVar3 = pLVar7.Count;
                                if ((iVar3) <= (iVar15))
                                {
                                    break;
                                }
                                pDVar8 = pLVar7[iVar15];
                                iVar3 = this.SafeToInt32(pDVar8);
                                auStack_c8_fn = this.CBODMJPCIHG[pSVar4];
                                auStack_c8_fn.mListControlInt.Add(iVar3);
                                iVar15 = (iVar15) + (1);
                            }
                        }
                        pUVar6 = this_00["control_string"];
                        if ((pUVar6) != (null))
                        {
                            pLVar7 = this_00["control_string"] as List<object>;
                            iVar15 = 0;
                            while (true)
                            {
                                iVar3 = pLVar7.Count;
                                if ((iVar3) <= (iVar15))
                                {
                                    break;
                                }
                                pDVar8 = pLVar7[iVar15];
                                var pDVar8_s = this.SafeToString(pDVar8);
                                auStack_c8_fn = this.CBODMJPCIHG[pSVar4];
                                auStack_c8_fn.mListControlString.Add(pDVar8_s);
                                iVar15 = (iVar15) + (1);
                            }
                        }
                    }
                    else
                    {
                        auStack_c8_fn.mListDevice = this_02;
                        auStack_c8_fn.mListControlInt = this_03;
                        auStack_c8_fn.mListControlString = pLVar7_li;
                        this.CBODMJPCIHG.Add(pSVar4, auStack_c8_fn);
                    }
                }
                uVar5 = pDStack_90.MoveNext();
            }
        }
        return;
    }

    public void ConnectTableData_BG_SKIN()
    {
        string pSVar3;
        string pSVar4;
        int iVar5;
        Dictionary<int, BG_SkinStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar6;
        string pSVar7;
        string pSVar8;
        int index;
        Dictionary<int, BG_SkinStr> pDVar9;
        BG_SkinStr auStack_d0;
        BG_SkinStr auStack_90;

        collection = this.AMKBEPDCFCF.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar5 = this_00.Count;
            if ((iVar5) <= (index))
            {
                return;
            }
            pDVar9 = this.AMKBEPDCFCF;
            iVar5 = this_00[index];
            if ((pDVar9) == (null))
            {
                break;
            }
            auStack_d0 = pDVar9[iVar5];
            pSVar4 = auStack_d0.mRscStr;
            pSVar3 = auStack_d0.mThumbNailRscStr;
            pSVar8 = auStack_d0.mDetailStr;
            pSVar7 = auStack_d0.mTargetStr;
            pSVar6 = this.GetDescription(auStack_d0.mTitleStr);
            pSVar7 = this.GetDescription(pSVar7);
            pSVar8 = this.GetDescription(pSVar8);
            pDVar9 = this.AMKBEPDCFCF;
            iVar5 = this_00[index];
            auStack_90 = auStack_d0;
            auStack_90.mRscStr = pSVar4;
            auStack_90.mThumbNailRscStr = pSVar3;
            auStack_90.mTitleStr = pSVar6;
            auStack_90.mTargetStr = pSVar7;
            auStack_90.mDetailStr = pSVar8;
            pDVar9[iVar5] = auStack_90;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_CHAR_SPELL()
    {
        int iVar17;
        Dictionary<int, SpellTableStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar18;
        int index;
        Dictionary<int, SpellTableStr> pDVar19;
        SpellTableStr auStack_138;
        SpellTableStr auStack_b0;

        collection = this.mSpellTableDictionary.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar17 = this_00.Count;
            if ((iVar17) <= (index))
            {
                return;
            }
            pDVar19 = this.mSpellTableDictionary;
            iVar17 = this_00[index];
            if ((pDVar19) == (null))
            {
                break;
            }
            auStack_138 = pDVar19[iVar17];
            pSVar18 = this.GetDescription(auStack_138.mSpellExplanationInDescriptionTableStr);
            pDVar19 = this.mSpellTableDictionary;
            iVar17 = this_00[index];
            auStack_b0.mChangeValue02 = auStack_138.mChangeValue02;
            auStack_b0.mTextColorEnum = auStack_138.mTextColorEnum;
            auStack_b0.mTextShowTypeEnum_WhenApplySpell = auStack_138.mTextShowTypeEnum_WhenApplySpell;
            auStack_b0.mTextShowTypeEnum_WhenDamageState = auStack_138.mTextShowTypeEnum_WhenDamageState;
            auStack_b0.mTypeEnum = auStack_138.mTypeEnum;
            auStack_b0.mCategoryTypeEnum01 = auStack_138.mCategoryTypeEnum01;
            auStack_b0.mFunctionTypeEnum = auStack_138.mFunctionTypeEnum;
            auStack_b0.mBaseValue01Enum = auStack_138.mBaseValue01Enum;
            auStack_b0.mBaseValue02Enum = auStack_138.mBaseValue02Enum;
            auStack_b0.mRemoveTypeEnum = auStack_138.mRemoveTypeEnum;
            auStack_b0.mKeepTurn = auStack_138.mKeepTurn;
            auStack_b0.mEquipmentSkillTypeEnum = auStack_138.mEquipmentSkillTypeEnum;
            auStack_b0.mResistancePriority = auStack_138.mResistancePriority;
            auStack_b0.mMaxOverlayCount = auStack_138.mMaxOverlayCount;
            auStack_b0.mTableID = auStack_138.mTableID;
            auStack_b0.mChangeValue01 = auStack_138.mChangeValue01;
            auStack_b0.mCategoryTypeEnum02 = auStack_138.mCategoryTypeEnum02;
            auStack_b0.mCheckSpellValue = auStack_138.mCheckSpellValue;
            auStack_b0.mResourceTableID = auStack_138.mResourceTableID;
            auStack_b0.mTermsTypeValue = auStack_138.mTermsTypeValue;
            auStack_b0.mActiveRate = auStack_138.mActiveRate;
            auStack_b0.mTargetGroupEnum = auStack_138.mTargetGroupEnum;
            auStack_b0.mTargetTypeEnum = auStack_138.mTargetTypeEnum;
            auStack_b0.mTargetCount = auStack_138.mTargetCount;
            auStack_b0.mIsCanResistance = auStack_138.mIsCanResistance;
            auStack_b0.mIsCanResistanceBoss = auStack_138.mIsCanResistanceBoss;
            auStack_b0.mIsCanResistanceGimmick = auStack_138.mIsCanResistanceGimmick;
            auStack_b0.mIsShowSpellText = auStack_138.mIsShowSpellText;
            auStack_b0.mIsOverlapApply = auStack_138.mIsOverlapApply;
            auStack_b0.mTermsTypeEnum = auStack_138.mTermsTypeEnum;
            auStack_b0.mApplyLimitGroup = auStack_138.mApplyLimitGroup;
            auStack_b0.mSpellExplanationInDescriptionTableStr = pSVar18;
            pDVar19[iVar17] = auStack_b0;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_CHEAT()
    {
        return;
    }

    public void ConnectTableData_DUNGEON_CHAPTER()
    {
        string DACPJPKFMAG;
        string pSVar1;
        string DACPJPKFMAG_00;
        int iVar2;
        Dictionary<int, ChapterStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar3;
        string pSVar4;
        int index;
        Dictionary<int, ChapterStr> pDVar6;
        ChapterStr auStack_1e0;
        ChapterStr auStack_f0;

        collection = this.EEIMKBHNDOD.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pDVar6 = this.EEIMKBHNDOD;
            iVar2 = this_00[index];
            if ((pDVar6) == (null))
            {
                break;
            }
            auStack_1e0 = pDVar6[iVar2];
            DACPJPKFMAG_00 = auStack_1e0.mChapter_nameTableIDStr;
            pSVar1 = auStack_1e0.mMapResourceName;
            DACPJPKFMAG = auStack_1e0.mTapNameTableIDStr;
            pSVar3 = this.GetDescription(DACPJPKFMAG);
            pSVar4 = this.GetDescription(DACPJPKFMAG_00);
            pDVar6 = this.EEIMKBHNDOD;
            iVar2 = this_00[index];
            auStack_f0 = auStack_1e0;
            auStack_f0.mTapNameTableIDStr = DACPJPKFMAG;
            auStack_f0.mMapResourceName = pSVar1;
            auStack_f0.mChapter_nameTableIDStr = DACPJPKFMAG_00;
            auStack_f0.mTapNameStr = pSVar3;
            auStack_f0.mChapter_NameStr = pSVar4;
            pDVar6[iVar2] = auStack_f0;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_DUNGEON_CLEAR_MISSION()
    {
        string pSVar1;
        int iVar2;
        Dictionary<int, DungeonClearMissionTableStr>.KeyCollection collection;
        List<int> this_00;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>>.KeyCollection collection_00;
        List<int> this_01;
        List<InnerDungeonClearMissionTableStr> this_02;
        string pSVar3;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_03;
        Dictionary<int, DungeonClearMissionTableStr> pDVar4;
        int index;
        int index_00;
        int index_01;
        DungeonClearMissionTableStr value;
        InnerDungeonClearMissionTableStr GStack_80;

        collection = this.GJMDKNLPMBD.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pDVar4 = this.GJMDKNLPMBD;
            iVar2 = this_00[index];
            if ((pDVar4) == (null))
            {
                break;
            }
            value = pDVar4[iVar2];
            this_03 = value.mClearMissionInfoByRoundDictionary;
            collection_00 = this_03.Keys;
            this_01 = new(collection_00);
            index_00 = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (index_00))
                {
                    break;
                }
                iVar2 = this_01[index_00];
                this_02 = this_03[iVar2];
                index_01 = 0;
                while (true)
                {
                    iVar2 = this_02.Count;
                    if ((iVar2) <= (index_01))
                    {
                        break;
                    }
                    GStack_80 = this_02[index_01];
                    iVar2 = GStack_80.mDescriptionTableID.Length;
                    if ((iVar2) < (2))
                    {
                        pSVar3 = String.Empty;
                        pSVar1 = GStack_80.mDescriptionStr;
                    }
                    else
                    {
                        pSVar3 = this.GetDescription(GStack_80.mDescriptionTableID);
                        pSVar1 = GStack_80.mDescriptionStr;
                    }
                    GStack_80.mDescriptionStr = pSVar3;
                    if ((this_02) == (null))
                    {
                        GStack_80.mDescriptionStr = pSVar1;
                    }
                    this_02[index_01] = GStack_80;
                    index_01 = (index_01) + (1);
                }
                iVar2 = this_01[index_00];
                this_03[iVar2] = this_02;
                index_00 = (index_00) + (1);
            }
            pDVar4 = this.GJMDKNLPMBD;
            iVar2 = this_00[index];
            pDVar4[iVar2] = value;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_DUNGEON_PLACEMENT()
    {
        bool bVar3;
        int iVar4;
        Dictionary<int, PlacementTableStr>.KeyCollection collection;
        List<int> this_00;
        List<CharacterPlacementTableStr> this_01;
        int index;
        Dictionary<int, PlacementTableStr> pDVar6;
        int index_00;
        PlacementTableStr value;
        CharacterTableStr GStack_578;
        CharacterPlacementTableStr auStack_4c0;
        CharacterPlacementTableStr auStack_1d8;

        collection = this.MMJLINNLMFC.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (index))
            {
                return;
            }
            pDVar6 = this.MMJLINNLMFC;
            iVar4 = this_00[index];
            value = pDVar6[iVar4];
            this_01 = value.mCharacterPlacementList;
            index_00 = 0;
            while (true)
            {
                iVar4 = this_01.Count;
                if ((iVar4) <= (index_00))
                {
                    break;
                }
                auStack_4c0 = this_01[index_00];
                iVar4 = auStack_4c0.mCharacterTableID;
                GStack_578 = this.GetCharacterTable(iVar4);
                bVar3 = (GStack_578.mCharacterStatType) == ECHARACTER_STAT_TYPE.NEXUS;
                auStack_1d8 = auStack_4c0;
                auStack_1d8.mTableID = auStack_4c0.mTableID;
                auStack_1d8.mSlotNumber = auStack_4c0.mSlotNumber;
                auStack_1d8.mCharacterTableID = iVar4;
                auStack_1d8.mIsNexus = bVar3;
                this_01[index_00] = auStack_1d8;
                index_00 = (index_00) + (1);
            }
            pDVar6 = this.MMJLINNLMFC;
            iVar4 = this_00[index];
            if ((pDVar6) == (null))
            {
                break;
            }
            pDVar6[iVar4] = value;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_DUNGEON_RANK_MISSION()
    {
        int iVar1;
        Dictionary<int, DungeonRankMissionTableStr>.KeyCollection collection;
        List<int> this_00;
        List<InnerDungeonRankMissionTableStr> this_01;
        Dictionary<int, DungeonRankMissionTableStr> pDVar2;
        int index;
        int index_00;
        string pSVar3;
        string pSVar4;
        DungeonRankMissionTableStr value;
        InnerDungeonRankMissionTableStr GStack_a0;

        collection = this.COPPFKAIABA.Keys;
        this_00 = new(collection);
        index_00 = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index_00))
            {
                return;
            }
            pDVar2 = this.COPPFKAIABA;
            iVar1 = this_00[index_00];
            value = pDVar2[iVar1];
            this_01 = value.mRankMissionInfoList;
            index = 0;
            while (true)
            {
                iVar1 = this_01.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                GStack_a0 = this_01[index];
                iVar1 = GStack_a0.mDescriptionTableID.Length;
                if ((iVar1) < (2))
                {
                    pSVar3 = String.Empty;
                }
                else
                {
                    pSVar3 = this.GetDescription(GStack_a0.mDescriptionTableID);
                }
                iVar1 = GStack_a0.mReadyDescriptionTableID.Length;
                if ((iVar1) < (2))
                {
                    pSVar4 = String.Empty;
                }
                else
                {
                    pSVar4 = this.GetDescription(GStack_a0.mReadyDescriptionTableID);
                }
                GStack_a0.mDescricptionStr = pSVar3;
                GStack_a0.mReadyDescricptionStr = pSVar4;
                this_01[index] = GStack_a0;
                index = (index) + (1);
            }
            pDVar2 = this.COPPFKAIABA;
            iVar1 = this_00[index_00];
            pDVar2[iVar1] = value;
            index_00 = (index_00) + (1);
        } while (true);
    }

    public void ConnectTableData_DUNGEON_STAGE()
    {
        int key;
        string DACPJPKFMAG;
        string[] JJIFLGFEMEG;
        bool bVar3;
        int key_00;
        int iVar4;
        Dictionary<int, StageStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar5;
        List<StageStr> pLVar6;
        int index;
        Dictionary<int, StageStr> pDVar8;
        StageStr auStack_320;
        StageStr auStack_158;

        collection = this.CBMFHOBBPGI.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (index))
            {
                return;
            }
            pDVar8 = this.CBMFHOBBPGI;
            iVar4 = this_00[index];
            if ((pDVar8) == (null))
            {
                break;
            }
            auStack_320 = pDVar8[iVar4];
            JJIFLGFEMEG = auStack_320.mStage_number;
            DACPJPKFMAG = auStack_320.mStage_nameTableIDStr;
            key = auStack_320.mChapter_id;
            iVar4 = auStack_320.mID;
            pSVar5 = this.GetDescription(DACPJPKFMAG);
            pSVar5 = UtilityClass.GetStageDesc(pSVar5, JJIFLGFEMEG);
            pDVar8 = this.CBMFHOBBPGI;
            key_00 = this_00[index];
            auStack_158 = auStack_320;
            auStack_158.mChapter_id = key;
            auStack_158.mStage_nameTableIDStr = DACPJPKFMAG;
            auStack_158.mStage_number = JJIFLGFEMEG;
            auStack_158.mID = iVar4;
            auStack_158.mSeason = auStack_320.mSeason;
            auStack_158.mStage_button = auStack_320.mStage_button;
            auStack_158.mStage_NameStr = pSVar5;
            pDVar8[key_00] = auStack_158;
            if ((this.JBDIBIBPAAF) != (null))
            {
                bVar3 = this.JBDIBIBPAAF.ContainsKey(key);
                if (!(bVar3))
                {
                    pLVar6 = new();
                    this.JBDIBIBPAAF.Add(key, pLVar6);
                }
                pLVar6 = this.JBDIBIBPAAF[key];
                auStack_158 = auStack_320;
                auStack_158.mChapter_id = key;
                auStack_158.mStage_nameTableIDStr = DACPJPKFMAG;
                auStack_158.mStage_number = JJIFLGFEMEG;
                auStack_158.mID = iVar4;
                auStack_158.mSeason = auStack_320.mSeason;
                auStack_158.mStage_button = auStack_320.mStage_button;
                auStack_158.mStage_NameStr = pSVar5;
                pLVar6.Add(auStack_158);
            }
            index = (index) + (1);
        }
    }

    public void ConnectTableData_EQUIPMENT_COSTUME()
    {
        string pSVar7;
        string pSVar8;
        string pSVar9;
        string pSVar12;
        int iVar13;
        int key;
        int iVar14;
        Dictionary<int, EquipmentCostumeTableStr>.KeyCollection collection;
        List<int> this_00;
        int index;
        Dictionary<int, EquipmentCostumeTableStr> pDVar15;
        EquipmentCostumeTableStr auStack_150;
        EquipmentCostumeTableStr auStack_b0;

        collection = this.mEquipmentCostumeDictionary.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar14 = this_00.Count;
            if ((iVar14) <= (index))
            {
                return;
            }
            pDVar15 = this.mEquipmentCostumeDictionary;
            iVar14 = this_00[index];
            if ((pDVar15) == (null))
            {
                break;
            }
            auStack_150 = pDVar15[iVar14];
            pSVar12 = auStack_150.mCharRscStr;
            iVar14 = auStack_150.mSellPrice;
            pSVar9 = auStack_150.mIcon;
            pSVar8 = auStack_150.mDescDetail;
            pSVar7 = auStack_150.mDescTitle;
            iVar13 = this.GetCharacterResourceTabelID(auStack_150.mCharRscStr);
            pDVar15 = this.mEquipmentCostumeDictionary;
            key = this_00[index];
            auStack_b0 = auStack_150;
            auStack_b0.mDescTitle = pSVar7;
            auStack_b0.mMainOptionType = auStack_150.mMainOptionType;
            auStack_b0.mMainOptionValue = auStack_150.mMainOptionValue;
            auStack_b0.mIcon = pSVar9;
            auStack_b0.mDescDetail = pSVar8;
            auStack_b0.mSlot = auStack_150.mSlot;
            auStack_b0.mCharGroup = auStack_150.mCharGroup;
            auStack_b0.mID = auStack_150.mID;
            auStack_b0.mGrade = auStack_150.mGrade;
            auStack_b0.mSellPrice = iVar14;
            auStack_b0.mCharRscStr = pSVar12;
            auStack_b0.mCharRsc = iVar13;
            pDVar15[key] = auStack_b0;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_EQUIPMENT_COSTUME_SKILL_RSC()
    {
        int iVar1;
        Dictionary<int, EquipmentCostumeSkillRscTableStr>.KeyCollection collection;
        List<int> this_00;
        RscData pDVar2;
        RscData pDVar3;
        List<RscData> this_01;
        Dictionary<int, EquipmentCostumeSkillRscTableStr> pDVar4;
        int index;
        int index_00;
        EquipmentCostumeSkillRscTableStr value;

        collection = this.EEKFADCGCBI.Keys;
        this_00 = new(collection);
        index_00 = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index_00))
            {
                return;
            }
            pDVar4 = this.EEKFADCGCBI;
            iVar1 = this_00[index_00];
            value = pDVar4[iVar1];
            this_01 = value.mDataList;
            index = 0;
            while (true)
            {
                iVar1 = this_01.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                pDVar2 = this_01[index];
                pDVar3 = this_01[index];
                iVar1 = this.GetSkillResourceTabelID(pDVar3.mSkillRscIDStr);
                pDVar2.mSkillRscID = iVar1;
                pDVar2 = this_01[index];
                index = (index) + (1);
                pDVar2.mSkillRscIDStr = String.Empty;
            }
            pDVar4 = this.EEKFADCGCBI;
            iVar1 = this_00[index_00];
            pDVar4[iVar1] = value;
            index_00 = (index_00) + (1);
        } while (true);
    }

    public void ConnectTableData_EQUIPMENT_MAIN()
    {
        string pSVar5;
        string DACPJPKFMAG;
        int key;
        int iVar7;
        Dictionary<int, EquipmentMainStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar8;
        int index;
        Dictionary<int, EquipmentMainStr> pDVar9;
        EquipmentMainStr auStack_188;
        EquipmentMainStr auStack_d0;

        collection = this.EGNLNNPMLDC.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar7 = this_00.Count;
            if ((iVar7) <= (index))
            {
                return;
            }
            pDVar9 = this.EGNLNNPMLDC;
            iVar7 = this_00[index];
            if ((pDVar9) == (null))
            {
                break;
            }
            auStack_188 = pDVar9[iVar7];
            DACPJPKFMAG = auStack_188.mNameDesIdStr;
            pSVar5 = auStack_188.mResourceStr;
            iVar7 = this.GetCommonRscUID(auStack_188.mResourceStr);
            pSVar8 = this.GetDescription(DACPJPKFMAG);
            pDVar9 = this.EGNLNNPMLDC;
            key = this_00[index];
            auStack_d0 = auStack_188;
            auStack_d0.mResourceStr = pSVar5;
            auStack_d0.mSlot = auStack_188.mSlot;
            auStack_d0.mID = auStack_188.mID;
            auStack_d0.mGrade = auStack_188.mGrade;
            auStack_d0.mNameDesIdStr = DACPJPKFMAG;
            auStack_d0.mResource = iVar7;
            auStack_d0.mNameDesStr = pSVar8;
            pDVar9[key] = auStack_d0;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_GOODS()
    {
        string pSVar3;
        string LHMIFGOPIPP;
        string DACPJPKFMAG;
        string DACPJPKFMAG_00;
        int iVar5;
        int iVar6;
        int key;
        int iVar7;
        Dictionary<int, GoodsStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar8;
        string pSVar9;
        int index;
        Dictionary<int, GoodsStr> pDVar10;
        GoodsStr auStack_f0;
        GoodsStr auStack_a8;

        collection = this.PKIKOOCDKFP.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar7 = this_00.Count;
            if ((iVar7) <= (index))
            {
                return;
            }
            pDVar10 = this.PKIKOOCDKFP;
            iVar7 = this_00[index];
            if ((pDVar10) == (null))
            {
                break;
            }
            auStack_f0 = pDVar10[iVar7];
            DACPJPKFMAG_00 = auStack_f0.mDescriptionIDStr;
            DACPJPKFMAG = auStack_f0.mNameDesIDStr;
            iVar7 = auStack_f0.mLimit;
            LHMIFGOPIPP = auStack_f0.mReward_ResourceIdStr;
            pSVar3 = auStack_f0.mResourceIDStr;
            iVar5 = this.GetCommonRscUID(auStack_f0.mResourceIDStr);
            iVar6 = this.GetCommonRscUID(LHMIFGOPIPP);
            pSVar8 = this.GetDescription(DACPJPKFMAG);
            pSVar9 = this.GetDescription(DACPJPKFMAG_00);
            pDVar10 = this.PKIKOOCDKFP;
            key = this_00[index];
            auStack_a8 = auStack_f0;
            auStack_a8.mReward_ResourceIdStr = LHMIFGOPIPP;
            auStack_a8.mDescriptionIDStr = DACPJPKFMAG_00;
            auStack_a8.mID = auStack_f0.mID;
            auStack_a8.mResourceIDStr = pSVar3;
            auStack_a8.mLimit = iVar7;
            auStack_a8.mNameDesIDStr = DACPJPKFMAG;
            auStack_a8.mResourceID = iVar5;
            auStack_a8.mReward_ResourceId = iVar6;
            auStack_a8.mNameDesStr = pSVar8;
            auStack_a8.mDescriptionStr = pSVar9;
            pDVar10[key] = auStack_a8;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_GUARDIAN_MISSION()
    {
        return;
    }

    public void ConnectTableData_GUARDIAN_MISSION_REWARD()
    {
        return;
    }

    public void ConnectTableData_GUILD_ATTENDANCE()
    {
        string pSVar3;
        int iVar6;
        string pSVar7;
        int index;
        GuildAttendanceStr GStack_a0;
        GuildAttendanceStr GStack_80;

        index = 0;
        while (true)
        {
            iVar6 = this.CCMBIGLDABF.Count;
            if ((iVar6) <= (index))
            {
                return;
            }
            GStack_a0 = this.CCMBIGLDABF[index];
            pSVar3 = GStack_a0.mDescriptionId;
            pSVar7 = this.GetDescription(GStack_a0.mDescriptionId);
            if ((this.CCMBIGLDABF) == (null))
            {
                break;
            }
            GStack_80 = GStack_a0;
            GStack_80.mId = GStack_a0.mId;
            GStack_80.mNum = GStack_a0.mNum;
            GStack_80.mDescriptionId = pSVar3;
            GStack_80.mReward_1 = GStack_a0.mReward_1;
            GStack_80.mReward_2 = GStack_a0.mReward_2;
            GStack_80.mDescription = pSVar7;
            this.CCMBIGLDABF[index] = GStack_80;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_HELP()
    {
        bool bVar1;
        int iVar2;
        Dictionary<int, HelpStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar3;
        string pSVar5;
        string CJKIHDINGAE;
        InnerHelpStr ppSVar6;
        int index;
        Dictionary<int, HelpStr> pDVar7;
        ulong uVar8;
        string DACPJPKFMAG;
        string this_01;
        string pSVar9;
        string pSVar10;
        HelpStr GStack_88;

        collection = this.GJMFBGLICOL.Keys;
        this_00 = new(collection);
        index = 0;
        do
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pDVar7 = this.GJMFBGLICOL;
            iVar2 = this_00[index];
            GStack_88 = pDVar7[iVar2];
            pSVar3 = this.GetDescription(GStack_88.mHelpTitleDescriptionID);
            uVar8 = 0;
            do
            {
                ppSVar6 = GStack_88.mInnerDataArray[uVar8];
                DACPJPKFMAG = ppSVar6.mSubTitleDescriptionIDStr;
                pSVar10 = ppSVar6.mSpriteStr;
                pSVar9 = ppSVar6.mAtlasStr;
                this_01 = ppSVar6.mDescriptionIDStr;
                pSVar5 = this.GetDescription(DACPJPKFMAG);
                bVar1 = this_01.Equals("help_161611");
                CJKIHDINGAE = this.GetDescription(this_01);
                if (bVar1)
                {
                    CJKIHDINGAE = UtilityClass.ChangeText(CJKIHDINGAE);
                }
                ppSVar6.mSubTitleDescriptionIDStr = DACPJPKFMAG;
                ppSVar6.mSubTitleDescriptionStr = pSVar5;
                ppSVar6.mDescriptionIDStr = this_01;
                ppSVar6.mDescritionStr = CJKIHDINGAE;
                ppSVar6.mSpriteStr = pSVar10;
                ppSVar6.mAtlasStr = pSVar9;
                GStack_88.mInnerDataArray[uVar8] = ppSVar6;
                uVar8 = (uVar8) + (1);
            } while ((uVar8) != (5));
            pDVar7 = this.GJMFBGLICOL;
            iVar2 = this_00[index];
            GStack_88.mHelpTitleDescription = pSVar3;
            pDVar7[iVar2] = GStack_88;
            index = (index) + (1);
        } while (true);
    }

    public void ConnectTableData_ITEM()
    {
        string LHMIFGOPIPP;
        string pSVar4;
        string DACPJPKFMAG;
        string DACPJPKFMAG_00;
        int key;
        int iVar7;
        Dictionary<int, ItemTableStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar8;
        string pSVar9;
        string pSVar10;
        int index;
        Dictionary<int, ItemTableStr> pDVar11;
        ItemTableStr auStack_100;
        ItemTableStr auStack_b0;

        collection = this.FBMBIEOKOKO.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar7 = this_00.Count;
            if ((iVar7) <= (index))
            {
                return;
            }
            pDVar11 = this.FBMBIEOKOKO;
            iVar7 = this_00[index];
            if ((pDVar11) == (null))
            {
                break;
            }
            auStack_100 = pDVar11[iVar7];
            DACPJPKFMAG_00 = auStack_100.mDrop_infoTableIdStr;
            DACPJPKFMAG = auStack_100.mDescriptionTableIDStr;
            pSVar4 = auStack_100.mNameDescriptionIDStr;
            LHMIFGOPIPP = auStack_100.mCommonRscTableIDStr;
            pSVar8 = this.GetDescription(auStack_100.mNameDescriptionIDStr);
            pSVar9 = this.GetDescription(DACPJPKFMAG);
            iVar7 = this.GetCommonRscUID(LHMIFGOPIPP);
            pSVar10 = this.GetDescription(DACPJPKFMAG_00);
            pDVar11 = this.FBMBIEOKOKO;
            key = this_00[index];
            auStack_b0 = auStack_100;
            auStack_b0.mDrop_infoTableIdStr = DACPJPKFMAG_00;
            auStack_b0.mTableID = auStack_100.mTableID;
            auStack_b0.mType = auStack_100.mType;
            auStack_b0.mCommonRscTableIDStr = LHMIFGOPIPP;
            auStack_b0.mNameDescriptionIDStr = pSVar4;
            auStack_b0.mDescriptionTableIDStr = DACPJPKFMAG;
            auStack_b0.mPackageId = auStack_100.mPackageId;
            auStack_b0.mCommonRscTableId = iVar7;
            auStack_b0.mNameStr = pSVar8;
            auStack_b0.mDescriptionStr = pSVar9;
            auStack_b0.mDrop_infoStr = pSVar10;
            pDVar11[key] = auStack_b0;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_LETTER_COLLECTALL()
    {
        return;
    }

    public void ConnectTableData_LOGIN_REWARD()
    {
        return;
    }

    public void ConnectTableData_MANUFACTURING()
    {
        string pSVar1;
        string LHMIFGOPIPP;
        int iVar2;
        int key;
        int iVar3;
        Dictionary<int, ManufacturingTable>.KeyCollection collection;
        List<int> this_00;
        int index;
        Dictionary<int, ManufacturingTable> pDVar4;
        ManufacturingTable GStack_140;
        string pSStack_c8;
        string pSStack_c0;
        ManufacturingTable GStack_b0;

        collection = this.AEHDOCPLKEJ.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            pDVar4 = this.AEHDOCPLKEJ;
            iVar3 = this_00[index];
            if ((pDVar4) == (null))
            {
                break;
            }
            GStack_140 = pDVar4[iVar3];
            LHMIFGOPIPP = GStack_140.mManufacturing_rsc2;
            pSVar1 = GStack_140.mManufacturing_rsc1;
            pSStack_c0 = GStack_140.mManufacturing_info;
            pSStack_c8 = GStack_140.mManufacturing_title;
            iVar3 = this.GetCommonRscUID(GStack_140.mManufacturing_rsc1);
            iVar2 = this.GetCommonRscUID(LHMIFGOPIPP);
            pDVar4 = this.AEHDOCPLKEJ;
            key = this_00[index];
            GStack_b0 = GStack_140;
            GStack_b0.mManufacturing_title = pSStack_c8;
            GStack_b0.mManufacturing_info = pSStack_c0;
            GStack_b0.mManufacturing_rsc1 = pSVar1;
            GStack_b0.mManufacturing_rsc2 = LHMIFGOPIPP;
            GStack_b0.mManufacturing_rsc1_common = iVar3;
            GStack_b0.mManufacturing_rsc2_common = iVar2;
            pDVar4[key] = GStack_b0;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_PACKAGE_RSC()
    {
        string pSVar3;
        string LHMIFGOPIPP;
        string LHMIFGOPIPP_00;
        string LHMIFGOPIPP_01;
        string LHMIFGOPIPP_02;
        string LHMIFGOPIPP_03;
        string LHMIFGOPIPP_04;
        string LHMIFGOPIPP_05;
        string LHMIFGOPIPP_06;
        string LHMIFGOPIPP_07;
        string LHMIFGOPIPP_08;
        string LHMIFGOPIPP_09;
        string DACPJPKFMAG;
        string DACPJPKFMAG_00;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int key;
        int iVar15;
        Dictionary<int, PackageRscStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar16;
        string pSVar17;
        int index;
        Dictionary<int, PackageRscStr> pDVar18;
        PackageRscStr auStack_1d0;
        PackageRscStr auStack_118;

        collection = this.DODNAAFEBJL.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar15 = this_00.Count;
            if ((iVar15) <= (index))
            {
                return;
            }
            pDVar18 = this.DODNAAFEBJL;
            iVar15 = this_00[index];
            if ((pDVar18) == (null))
            {
                break;
            }
            auStack_1d0 = pDVar18[iVar15];
            DACPJPKFMAG_00 = auStack_1d0.mDescriptionDescriptionTableID;
            DACPJPKFMAG = auStack_1d0.mNameDescriptionTableID;
            LHMIFGOPIPP_09 = auStack_1d0.mRscTableID_Tha;
            LHMIFGOPIPP_08 = auStack_1d0.mRscTableID_Prt;
            LHMIFGOPIPP_07 = auStack_1d0.mRscTableID_Esp;
            LHMIFGOPIPP_06 = auStack_1d0.mRscTableID_Rus;
            LHMIFGOPIPP_05 = auStack_1d0.mRscTableID_Zhtw;
            LHMIFGOPIPP_04 = auStack_1d0.mRscTableID_Zhcn;
            LHMIFGOPIPP_03 = auStack_1d0.mRscTableID_Jpn;
            LHMIFGOPIPP_02 = auStack_1d0.mRscTableID_Ger;
            LHMIFGOPIPP_01 = auStack_1d0.mRscTableID_Frn;
            LHMIFGOPIPP_00 = auStack_1d0.mRscTableID_Eng;
            LHMIFGOPIPP = auStack_1d0.mRscTableID_Kor;
            pSVar3 = auStack_1d0.mRscTableID;
            iVar15 = this.GetCommonRscUID(auStack_1d0.mRscTableID);
            iVar4 = this.GetCommonRscUID(LHMIFGOPIPP);
            iVar5 = this.GetCommonRscUID(LHMIFGOPIPP_00);
            iVar6 = this.GetCommonRscUID(LHMIFGOPIPP_01);
            iVar7 = this.GetCommonRscUID(LHMIFGOPIPP_02);
            iVar8 = this.GetCommonRscUID(LHMIFGOPIPP_03);
            iVar9 = this.GetCommonRscUID(LHMIFGOPIPP_04);
            iVar10 = this.GetCommonRscUID(LHMIFGOPIPP_05);
            iVar11 = this.GetCommonRscUID(LHMIFGOPIPP_06);
            iVar12 = this.GetCommonRscUID(LHMIFGOPIPP_07);
            iVar13 = this.GetCommonRscUID(LHMIFGOPIPP_08);
            iVar14 = this.GetCommonRscUID(LHMIFGOPIPP_09);
            pSVar16 = this.GetDescription(DACPJPKFMAG);
            pSVar17 = this.GetDescription(DACPJPKFMAG_00);
            pDVar18 = this.DODNAAFEBJL;
            key = this_00[index];
            auStack_118 = auStack_1d0;
            auStack_118.mTableID = auStack_1d0.mTableID;
            auStack_118.mRscTableID = pSVar3;
            auStack_118.mRscTableID_Kor = LHMIFGOPIPP;
            auStack_118.mRscTableID_Eng = LHMIFGOPIPP_00;
            auStack_118.mRscTableID_Frn = LHMIFGOPIPP_01;
            auStack_118.mRscTableID_Ger = LHMIFGOPIPP_02;
            auStack_118.mRscTableID_Jpn = LHMIFGOPIPP_03;
            auStack_118.mRscTableID_Zhcn = LHMIFGOPIPP_04;
            auStack_118.mRscTableID_Zhtw = LHMIFGOPIPP_05;
            auStack_118.mRscTableID_Rus = LHMIFGOPIPP_06;
            auStack_118.mRscTableID_Esp = LHMIFGOPIPP_07;
            auStack_118.mRscTableID_Prt = LHMIFGOPIPP_08;
            auStack_118.mRscTableID_Tha = LHMIFGOPIPP_09;
            auStack_118.mNameDescriptionTableID = DACPJPKFMAG;
            auStack_118.mDescriptionDescriptionTableID = DACPJPKFMAG_00;
            auStack_118.mRscID = iVar15;
            auStack_118.mRscID_Kor = iVar4;
            auStack_118.mRscID_Eng = iVar5;
            auStack_118.mRscID_Frn = iVar6;
            auStack_118.mRscID_Ger = iVar7;
            auStack_118.mRscID_Jpn = iVar8;
            auStack_118.mRscID_Zhcn = iVar9;
            auStack_118.mRscID_Zhtw = iVar10;
            auStack_118.mRscID_Rus = iVar11;
            auStack_118.mRscID_Esp = iVar12;
            auStack_118.mRscID_Prt = iVar13;
            auStack_118.mRscID_Tha = iVar14;
            auStack_118.mNameDescription = pSVar16;
            auStack_118.mDescription = pSVar17;
            pDVar18[key] = auStack_118;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_QUEST_ACHIEVEMENT()
    {
        int iVar1;
        int index;
        QuestArchievementStr GStack_d0;
        QuestArchievementStr GStack_88;

        Quest.Table.Achievenment.Clear();
        index = 0;
        while (true)
        {
            iVar1 = this.AANJGHPPAAL.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            GStack_88 = this.AANJGHPPAAL[index];
            if ((GStack_88.mType) != (0))
            {
                GStack_88 = this.AANJGHPPAAL[index];
                GStack_d0 = GStack_88;
                Quest.Table.Achievenment.Add(GStack_d0);
            }
            index = (index) + (1);
        }
        return;
    }

    public void ConnectTableData_QUEST_ACHIEVEMENT_SUBJECT()
    {
        return;
    }

    public void ConnectTableData_QUEST_LIMITED()
    {
        int iVar1;
        int index;
        QuestLimitedStr GStack_d0;
        QuestLimitedStr GStack_88;

        Quest.Table.Limited.Clear();
        index = 0;
        while (true)
        {
            iVar1 = this.DHEGLHPLGOB.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            GStack_88 = this.DHEGLHPLGOB[index];
            if ((GStack_88.mType) != (0))
            {
                GStack_88 = this.DHEGLHPLGOB[index];
                GStack_d0 = GStack_88;
                Quest.Table.Limited.Add(GStack_d0);
            }
            index = (index) + (1);
        }
        return;
    }

    public void ConnectTableData_QUEST_MAIN()
    {
        int iVar1;
        int index;
        QuestMainStr GStack_e0;
        QuestMainStr GStack_90;

        Quest.Table.Main.Clear();
        index = 0;
        while (true)
        {
            iVar1 = this.EGPEJLJDLCI.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            GStack_90 = this.EGPEJLJDLCI[index];
            if ((GStack_90.mType) != (0))
            {
                GStack_90 = this.EGPEJLJDLCI[index];
                GStack_e0 = GStack_90;
                Quest.Table.Main.Add(GStack_e0);
            }
            index = (index) + (1);
        }
        return;
    }

    public void ConnectTableData_SCENARIO()
    {
        int uVar1;
        int iVar2;
        string pSVar3;
        string this_00;
        int this_01;
        string[] pSVar4;
        int index;
        string pSVar6;
        string pSVar7;
        StoryTableStr GStack_140;
        string[] pSStack_f0;
        Narrator[] pGStack_e8;
        string[] pSStack_d0;
        Narrator[] pGStack_c8;
        StoryTableStr auStack_b0;

        Story.Manager.Release();
        index = 0;
        while (true)
        {
            iVar2 = this.DDNPKOLJKFD.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            auStack_b0 = this.DDNPKOLJKFD[index];
            pSVar7 = auStack_b0.mText;
            pGStack_c8 = auStack_b0.mNarrators;
            pSStack_d0 = auStack_b0.mValues;
            pSVar3 = this.GetDescription(auStack_b0.mName);
            this_00 = this.GetDescription(pSVar7);
            uVar1 = this_00.IndexOf("[a_yellow]", StringComparison.OrdinalIgnoreCase);
            this_01 = uVar1;
            if ((-(1)) < (uVar1))
            {
                this_00 = this_00.Replace("[a_yellow]", "[ffef00]");
            }
            pSVar4 = SafeToSplit(auStack_b0.mAssetRsc, '#', 2);
            if ((pSVar4) == (null))
            {
                pSVar6 = String.Empty;
                pSVar7 = pSVar6;
            }
            else
            {
                uVar1 = pSVar4.Length;
                pSVar6 = pSVar4[0];
                pSVar7 = pSVar4[1];
            }
            pGStack_e8 = pGStack_c8;
            pSStack_f0 = pSStack_d0;
            auStack_b0.mNarrators = pGStack_c8;
            auStack_b0.mValues = pSStack_d0;
            auStack_b0.mText = this_00;
            auStack_b0.mName = pSVar3;
            auStack_b0.mBgAtalsPath = pSVar6;
            auStack_b0.mBgSpriteName = pSVar7;
            this.DDNPKOLJKFD[index] = auStack_b0;
            if ((this.DDNPKOLJKFD) == (null))
            {
                break;
            }
            auStack_b0 = this.DDNPKOLJKFD[index];
            GStack_140 = auStack_b0;
            Story.Manager.AddStory(GStack_140);
            index = (index) + (1);
        }
    }

    public void ConnectTableData_SCENARIO_RSC()
    {
        int iVar1;
        int index;
        StoryRscTableStr GStack_80;
        StoryRscTableStr GStack_60;

        Story.Manager.ClearRsc();
        index = 0;
        while (true)
        {
            iVar1 = this.HACDJCIBMGB.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            GStack_60 = this.HACDJCIBMGB[index];
            GStack_80.mAwakenIDs = GStack_60.mAwakenIDs;
            GStack_80.textID = GStack_60.textID;
            GStack_80.mAwakenCharRscID = GStack_60.mAwakenCharRscID;
            GStack_80.mNormalCharRscID = GStack_60.mNormalCharRscID;
            Story.Manager.AddStoryRsc(GStack_80);
            index = (index) + (1);
        }
        return;
    }

    public void ConnectTableData_SHOP()
    {
        string pSVar1;
        bool bVar2;
        int iVar3;
        string pSVar4;
        int index;
        List<ShopStr> this_00;
        ShopStr auStack_360;
        ShopStr auStack_260;
        ShopStr GStack_160;

        auStack_260 = new();
        index = 0;
        while (true)
        {
            iVar3 = this.BNOHKHBEBEI.Count;
            if ((iVar3) <= (index))
            {
                this.SetHideShopProduct();
                return;
            }
            GStack_160 = this.BNOHKHBEBEI[index];
            auStack_260 = GStack_160;
            auStack_260.mProductTitle = this.GetDescription(auStack_260.mProductTitleTableId);
            auStack_260.mProductDescription = this.GetDescription(auStack_260.mProductDescriptionTableId);
            pSVar1 = auStack_260.mProductDescription2TableId;
            bVar2 = string.IsNullOrEmpty(auStack_260.mProductDescription2TableId);
            pSVar4 = string.Empty;
            if (!(bVar2))
            {
                bVar2 = pSVar1.Equals("0");
                pSVar4 = string.Empty;
                if (!(bVar2))
                {
                    pSVar4 = this.GetDescription(pSVar1);
                }
            }
            pSVar1 = auStack_260.mProductDescription3TableId;
            auStack_260.mProductDescription2 = pSVar4;
            bVar2 = string.IsNullOrEmpty(auStack_260.mProductDescription3TableId);
            pSVar4 = string.Empty;
            if (!(bVar2))
            {
                bVar2 = pSVar1.Equals("0");
                pSVar4 = string.Empty;
                if (!(bVar2))
                {
                    pSVar4 = this.GetDescription(pSVar1);
                }
            }
            auStack_260.mProductDescription3 = pSVar4;
            auStack_260.mPopupDescription = this.GetDescription(auStack_260.mPopupDescriptionTableId);
            auStack_260.mCharacterName = this.GetCostumeCharacterName(auStack_260.mCostume);
            this_00 = this.BNOHKHBEBEI;
            auStack_360 = auStack_260;
            if ((this_00) == (null))
            {
                break;
            }
            GStack_160 = auStack_360;
            this_00[index] = GStack_160;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_SPECIAL_MISSION()
    {
        string pSVar3;
        string DACPJPKFMAG;
        int iVar4;
        string pSVar5;
        string pSVar6;
        int index;
        SpecialMissionStr GStack_118;
        string pSStack_d0;
        string pSStack_c8;
        SpecialMissionStr GStack_a8;

        index = 0;
        while (true)
        {
            iVar4 = this.CGAODGNIEKF.Count;
            if ((iVar4) <= (index))
            {
                return;
            }
            GStack_118 = this.CGAODGNIEKF[index];
            DACPJPKFMAG = GStack_118.mConditionDescId_1;
            pSVar3 = GStack_118.mConditionDescId;
            pSStack_c8 = GStack_118.mIconRes_1;
            pSStack_d0 = GStack_118.mIconRes;
            pSVar5 = this.GetDescription(GStack_118.mConditionDescId);
            pSVar6 = this.GetDescription(DACPJPKFMAG);
            if ((this.CGAODGNIEKF) == (null))
            {
                break;
            }
            GStack_a8 = GStack_118;
            GStack_a8.mId = GStack_118.mId;
            GStack_a8.mClearValue = GStack_118.mClearValue;
            GStack_a8.mConditionDescId = pSVar3;
            GStack_a8.mConditionDescId_1 = DACPJPKFMAG;
            GStack_a8.mIconRes_1 = pSStack_c8;
            GStack_a8.mIconRes = pSStack_d0;
            GStack_a8.mCondition = pSVar5;
            GStack_a8.mCondition_1 = pSVar6;
            this.CGAODGNIEKF[index] = GStack_a8;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_SUMMON()
    {
        List<int> pLVar3;
        string pSVar14;
        string DACPJPKFMAG;
        string DACPJPKFMAG_00;
        string pSVar20;
        string LHMIFGOPIPP;
        int iVar24;
        int key;
        int iVar25;
        Dictionary<int, SummonInfoStr>.KeyCollection collection;
        List<int> this_00;
        string pSVar26;
        string pSVar27;
        int index;
        Dictionary<int, SummonInfoStr> pDVar29;
        SummonInfoStr auStack_220;
        SummonInfoStr auStack_100;

        collection = this.DFGAGHCLFJP.Keys;
        this_00 = new(collection);
        index = 0;
        while (true)
        {
            iVar25 = this_00.Count;
            if ((iVar25) <= (index))
            {
                this.SetEventSummon();
                return;
            }
            pDVar29 = this.DFGAGHCLFJP;
            iVar25 = this_00[index];
            if ((pDVar29) == (null))
            {
                break;
            }
            auStack_220 = pDVar29[iVar25];
            LHMIFGOPIPP = auStack_220.mShopDimRscTableIDStr;
            pSVar20 = auStack_220.mResultRscTableIDStr;
            DACPJPKFMAG_00 = auStack_220.mHavePriceTypeTextDescriptionTableIDStr;
            DACPJPKFMAG = auStack_220.mTitleDescriptionTableIDStr;
            pSVar14 = auStack_220.mShopRscTableIDStr;
            pLVar3 = auStack_220.mRewardProductList;
            iVar25 = this.GetCommonRscUID(auStack_220.mShopRscTableIDStr);
            pSVar26 = this.GetDescription(DACPJPKFMAG);
            pSVar27 = this.GetDescription(DACPJPKFMAG_00);
            iVar24 = this.GetCommonRscUID(LHMIFGOPIPP);
            pDVar29 = this.DFGAGHCLFJP;
            key = this_00[index];
            auStack_100 = auStack_220;
            auStack_100.mOrder = auStack_220.mOrder;
            auStack_100.mTabType = auStack_220.mTabType;
            auStack_100.mResultEffect = auStack_220.mResultEffect;
            auStack_100.mTutorialFlag = auStack_220.mTutorialFlag;
            auStack_100.mGoldValue = auStack_220.mGoldValue;
            auStack_100.mButtonRepeatValue = auStack_220.mButtonRepeatValue;
            auStack_100.mPriceType = auStack_220.mPriceType;
            auStack_100.mPriceValue = auStack_220.mPriceValue;
            auStack_100.mStartDate = auStack_220.mStartDate;
            auStack_100.mEndDate = auStack_220.mEndDate;
            auStack_100.mShopRscTableIDStr = pSVar14;
            auStack_100.mRewardProductList = pLVar3;
            auStack_100.mId = auStack_220.mId;
            auStack_100.mType = auStack_220.mType;
            auStack_100.mTitleDescriptionTableIDStr = DACPJPKFMAG;
            auStack_100.mHavePriceTypeTextDescriptionTableIDStr = DACPJPKFMAG_00;
            auStack_100.mResultRscTableIDStr = pSVar20;
            auStack_100.mSummonRetry = auStack_220.mSummonRetry;
            auStack_100.mHide = auStack_220.mHide;
            auStack_100.mOfferwallHour = auStack_220.mOfferwallHour;
            auStack_100.mShopDimRscTableIDStr = LHMIFGOPIPP;
            auStack_100.mShopRsc = iVar25;
            auStack_100.mTitleStr = pSVar26;
            auStack_100.mHavePriceTypeTextStr = pSVar27;
            auStack_100.mShopDimRsc = iVar24;
            pDVar29[key] = auStack_100;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_TRAINING_MISSION()
    {
        string pSVar3;
        string DACPJPKFMAG;
        int iVar4;
        string pSVar5;
        string pSVar6;
        int index;
        TrainingMissionStr GStack_118;
        string pSStack_d0;
        TrainingMissionStr GStack_a8;
        index = 0;

        while (true)
        {
            iVar4 = this.PODCKFOCBDD.Count;
            if ((iVar4) <= (index))
            {
                return;
            }
            GStack_118 = this.PODCKFOCBDD[index];
            DACPJPKFMAG = GStack_118.mSubTitle;
            pSVar3 = GStack_118.mTitle;
            pSStack_d0 = GStack_118.mIconSprite;
            pSVar5 = this.GetDescription(GStack_118.mTitle);
            pSVar6 = this.GetDescription(DACPJPKFMAG);
            if ((this.PODCKFOCBDD) == (null))
            {
                break;
            }
            GStack_a8 = GStack_118;
            GStack_a8.mId = GStack_118.mId;
            GStack_a8.mGroupId = GStack_118.mGroupId;
            GStack_a8.mTitle = pSVar3;
            GStack_a8.mSubTitle = DACPJPKFMAG;
            GStack_a8.mIconSprite = pSStack_d0;
            GStack_a8.mTitleDesc = pSVar5;
            GStack_a8.mSubTitleDesc = pSVar6;
            this.PODCKFOCBDD[index] = GStack_a8;
            index = (index) + (1);
        }
    }

    public void ConnectTableData_TUTORIAL()
    {
        int iVar1;
        UPTutorialManager pUVar2;
        int index;
        TutorialTableStr GStack_1e0;
        TutorialTableStr GStack_120;

        pUVar2 = UPTutorialManager.Instance;
        pUVar2.Release();
        index = 0;
        while (true)
        {
            iVar1 = this.BLDLCGGNDIO.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            pUVar2 = UPTutorialManager.Instance;
            GStack_120 = this.BLDLCGGNDIO[index];
            GStack_1e0 = GStack_120;
            pUVar2.AddItem(GStack_1e0);
            index = (index) + (1);
        }
        return;
    }

    public void ConnectTableData_CHAR()
    {
        int iVar1;
        int iVar10;
        bool bVar11;
        int iVar12;
        int uVar13;
        int uVar14;
        Dictionary<int, CharacterTableStr>.KeyCollection collection;
        List<int> this_00;
        TableManager pTVar15;
        BattleToolManager pBVar17;
        List<SkillInfoInCharacterTableStr> this_01;
        int iVar19;
        int iVar20;
        Dictionary<int, CharacterTableStr> pDVar21;
        Dictionary<int, CharacterTableStr> this_02;
        SkillInfoInCharacterTableStr item;
        SkillInfoInCharacterTableStr item_00;
        SkillInfoInCharacterTableStr item_01;
        SkillInfoInCharacterTableStr GVar22;
        CharacterTableStr pDStack_5d0;
        KeyValuePair<int, CharacterTableStr> GStack_510;
        Dictionary<int, CharacterTableStr>.Enumerator auStack_450;
        KeyValuePair<int, CharacterTableStr> auStack_370;
        Dictionary<int, CharacterTableStr>.Enumerator auStack_1f0;

        collection = this.mCharacterTableDictionary.Keys;
        this_00 = new(collection);
        iVar19 = 0;
        while (true)
        {
            iVar12 = this_00.Count;
            if ((iVar12) <= (iVar19))
            {
                bVar11 = EditorGameOption.IsBattleToolMode;
                if (bVar11)
                {
                    auStack_450 = this.mCharacterTableDictionary.GetEnumerator();
                    auStack_1f0 = auStack_450;
                    auStack_1f0.MoveNext();
                    GStack_510 = auStack_1f0.Current;
                    auStack_370 = GStack_510;
                    pDStack_5d0 = auStack_370.Value;
                    var uStack_220 = pDStack_5d0;
                    pBVar17 = BattleToolManager.Instance;
                    uVar13 = pBVar17.GetSceneCharacterTableID();
                    this_01 = new();
                    iVar19 = 5;
                    do
                    {
                        pBVar17 = BattleToolManager.Instance;
                        uVar14 = pBVar17.GetSceneCharacterSkillID();
                        item_01 = new();
                        item_01.mNaturalTypeEnum = ESKILL_NATURAL_TYPE.NORMAL_SKILL;
                        item_01.mEquipmentTypeEnum = EEQUIPMENT_SKILLTYPE.NONE;
                        item_01.mSkillTableID = uVar14;
                        item_01.mSkillMaxLevel = 1;
                        this_01.Add(item_01);
                        iVar19 = (iVar19) + (-(1));
                    } while ((iVar19) != (0));
                    this_02 = this.mCharacterTableDictionary;
                    var auStack_450_c = uStack_220;
                    auStack_450_c.mID = uVar13;
                    auStack_450_c.mSkillInfoList = this_01;
                    this_02[uVar13] = auStack_450_c;
                }
                this.SetHideCharDataList();
                return;
            }
            pDVar21 = this.mCharacterTableDictionary;
            iVar12 = this_00[iVar19];
            var auStack_450_ct = pDVar21[iVar12];
            var auStack_118 = auStack_450_ct;
            auStack_118.mCharNameStr = this.GetDescription(auStack_118.mCharNameStr);
            auStack_118.mCharSubTitleStr = this.GetDescription(auStack_118.mCharSubTitleStr);
            auStack_118.mCharInfoStr = this.GetDescription(auStack_118.mCharInfoStr);
            auStack_118.mCollectionCharStoryDescStr = this.GetDescription(auStack_118.mCollectionCharStoryDescStr);
            iVar12 = this.GetCharacterResourceTabelID(auStack_118.mResourceTableIDStr);
            auStack_118._mResourceTableID_k__BackingField = iVar12;
            iVar20 = 0;
            while (true)
            {
                iVar12 = auStack_118.mNormalSkillTableIDList.Count;
                iVar10 = auStack_118.mLeaderSkillTableID;
                if ((iVar12) <= (iVar20))
                {
                    break;
                }
                iVar12 = auStack_118.mNormalSkillTableIDList[iVar20];
                pTVar15 = TableManager.Instance;
                var auStack_450_sk = pTVar15.GetSkillTable(iVar12);
                iVar1 = auStack_450_sk.mMaxLevel;
                pTVar15 = TableManager.Instance;
                var GStack_510_sk = pTVar15.GetSkillTable(iVar12);
                GVar22.mEquipmentTypeEnum = GStack_510_sk.mEquimentSkillType;
                GVar22.mNaturalTypeEnum = ESKILL_NATURAL_TYPE.NORMAL_SKILL;
                GVar22.mSkillMaxLevel = iVar1;
                GVar22.mSkillTableID = iVar12;
                auStack_118.mSkillInfoList.Add(GVar22);
                iVar20 = (iVar20) + (1);
            }
            if ((0) < auStack_118.mLeaderSkillTableID)
            {
                pTVar15 = TableManager.Instance;
                var auStack_450_sk = pTVar15.GetSkillTable(auStack_118.mLeaderSkillTableID);
                iVar12 = auStack_450_sk.mMaxLevel;
                pTVar15 = TableManager.Instance;
                var GStack_510_sk = pTVar15.GetSkillTable(auStack_118.mLeaderSkillTableID);
                item.mEquipmentTypeEnum = GStack_510_sk.mEquimentSkillType;
                item.mNaturalTypeEnum = ESKILL_NATURAL_TYPE.LEADER_SKILL;
                item.mSkillMaxLevel = iVar12;
                item.mSkillTableID = iVar10;
                auStack_118.mSkillInfoList.Add(item);
            }
            if ((0) < auStack_118.mCoopSkillTableID)
            {
                auStack_118.mCoopAttackSkill.mSkillTableID = auStack_118.mCoopSkillTableID;
                GVar22 = auStack_118.mSkillInfoList[0];
                auStack_118.mCoopAttackSkill.mSkillMaxLevel = this.SafeToInt32(GVar22.mSkillMaxLevel);
                auStack_118.mCoopAttackSkill.mNaturalTypeEnum = ESKILL_NATURAL_TYPE.NORMAL_SKILL;
                pTVar15 = TableManager.Instance;
                var auStack_450_sk = pTVar15.GetSkillTable(auStack_118.mCoopSkillTableID);
                auStack_118.mCoopAttackSkill.mEquipmentTypeEnum = auStack_450_sk.mEquimentSkillType;
            }
            iVar20 = 0;
            while (true)
            {
                iVar12 = auStack_118.mNexusSkillTableIDLIst.Count;
                if ((iVar12) <= (iVar20))
                {
                    break;
                }
                iVar12 = auStack_118.mNexusSkillTableIDLIst[iVar20];
                uVar13 = this.SafeToInt32(iVar12);
                item_00.mSkillMaxLevel = 0;
                item_00.mSkillTableID = uVar13;
                item_00.mNaturalTypeEnum = ESKILL_NATURAL_TYPE.NEXUS_SKILL;
                item_00.mEquipmentTypeEnum = EEQUIPMENT_SKILLTYPE.NONE;
                auStack_118.mNexusSkillInfoList.Add(item_00);
                iVar20 = (iVar20) + (1);
            }
            pDVar21 = this.mCharacterTableDictionary;
            iVar12 = this_00[iVar19];
            var GStack_510_ct = auStack_118;
            if ((pDVar21) == (null))
            {
                break;
            }
            var auStack_450_ct2 = GStack_510_ct;
            pDVar21[iVar12] = auStack_450_ct2;
            iVar19 = (iVar19) + (1);
        }
    }

    public void ConnectTableData_CHAR_SKILL()
    {
        var collection = mSkillTableDictionary.Keys;
        var this_00 = new List<int>(collection);

        int unaff_w23 = 0;

        while(true)
        {
            if (this_00.Count <= unaff_w23)
            {
                return;
            }

            var pDVar18 = mSkillTableDictionary;
            var iVar4 = this_00[unaff_w23];
            var param_11 = TableManager.Instance;
            var param_12 = pDVar18[iVar4];

            param_12.mNameStr = param_11.GetDescription(param_12.mNameStr);
            param_12.mEvoMessageStr = param_11.GetDescription(param_12.mEvoMessageStr);
            iVar4 = param_11.GetSkillResourceTabelID(param_12.mResourceTableIDStr);
            param_12.mResourceTableID = iVar4;
            param_12.mActiveSkillAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.STAND;
            iVar4 = param_12.mActiveSkillAnimStateStr.Length;
            if (iVar4 < 2)
            {
                param_12.mActiveSkillAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.NONE;
            }
            else
            {
                var pSVar2 = param_12.mActiveSkillAnimStateStr;
                var pTVar5 = TableManager.Instance;
                // TODO: confirm 'mRscInfoStr'
                if (0 < CommonRscEnumData.mStr_AnimStateName_Skill01.mId && pSVar2.Equals(pTVar5.GetCommonRscInfo(CommonRscEnumData.mStr_AnimStateName_Skill01.mId).mRscInfoStr))
                {
                    param_12.mActiveSkillAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.SKILL01;
                }
                else if (0 < CommonRscEnumData.mStr_AnimStateName_Skill02.mId && pSVar2.Equals(pTVar5.GetCommonRscInfo(CommonRscEnumData.mStr_AnimStateName_Skill02.mId).mRscInfoStr))
                {
                    param_12.mActiveSkillAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.SKILL02;
                }
                else if (0 < CommonRscEnumData.mStr_AnimStateName_Skill03.mId && pSVar2.Equals(pTVar5.GetCommonRscInfo(CommonRscEnumData.mStr_AnimStateName_Skill03.mId).mRscInfoStr))
                {
                    param_12.mActiveSkillAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.SKILL03;
                }
                else if (0 < CommonRscEnumData.mStr_AnimStateName_Skill04.mId && pSVar2.Equals(pTVar5.GetCommonRscInfo(CommonRscEnumData.mStr_AnimStateName_Skill04.mId).mRscInfoStr))
                {
                    param_12.mActiveSkillAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.SKILL04;
                }
                else if (0 < CommonRscEnumData.mStr_AnimStateName_Skill05.mId && pSVar2.Equals(pTVar5.GetCommonRscInfo(CommonRscEnumData.mStr_AnimStateName_Skill05.mId).mRscInfoStr))
                {
                    param_12.mActiveSkillAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.SKILL05;
                }
            }
            param_12.mActiveSkillAnimStateStr = string.Empty;

            iVar4 = param_12.mPowerHitSkillReadyAnimStateStr.Length;
            if (iVar4 < 2 || param_12.mPowerHitSkillReadyAnimStateStr.Equals("ready"))
            {
                param_12.mPowerHitSkillReadyAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.SKILL_READY;
            }
            else if (param_12.mPowerHitSkillReadyAnimStateStr.Equals("ready01"))
            {
                param_12.mPowerHitSkillReadyAnimStateTypeEnum = EPAWN_ANIMATION_TYPE.SKILL_READY01;
            }
            param_12.mPowerHitSkillReadyAnimStateStr = string.Empty;

            var index = 0;
            while (true)
            {
                iVar4 = param_12.mLevelDataList.Count;
                if (iVar4 <= index)
                {
                    pDVar18 = mSkillTableDictionary;
                    pDVar18[this_00[unaff_w23]] = param_12;
                    unaff_w23 = unaff_w23 + 1;
                    break;
                }

                var param_13 = param_12.mLevelDataList[index];

                var pSVar13 = UtilityClass.SetSkillDesc(TableManager.Instance.GetDescription(param_13.mDescription), param_13.mDesc_val01, param_13.mDesc_val02);
                var pSVar14 = TableManager.Instance.GetDescription(param_13.mNextLevelExplanationDescriptionTableID);
                var pSVar15 = TableManager.Instance.GetDescription(param_13.mEvoDescriptionTableID);
                pSVar15 = UtilityClass.SetSkillDesc(pSVar15, param_13.mDesc_evo_val01, param_13.mDesc_evo_val02);

                param_13.mDescriptionStr = pSVar13;
                param_13.mNextLevelExplanationDescriptionStr = pSVar14;
                param_13.mEvoDescriptionStr = pSVar15;

                param_12.mLevelDataList[index] = param_13;
                index = index + 1;
            }
        }
    }

    public int GetCommonRscUID(string LHMIFGOPIPP)
    {
        bool bVar1;
        int iVar2;
        bVar1 = this.DKKAOCDEGFJ.ContainsKey(LHMIFGOPIPP);
        if (!(bVar1))
        {
            return 0;
        }
        iVar2 = this.DKKAOCDEGFJ[LHMIFGOPIPP];
        return iVar2;
    }

    public int GetCharacterResourceTabelID(string BJEFENJMLAH)
    {
        bool bVar1;
        int iVar2;
        bool uVar3;
        CharRscTableStr auStack_2a8;
        Dictionary<int, CharRscTableStr>.Enumerator DStack_220;
        KeyValuePair<int, CharRscTableStr> auStack_178;
        Dictionary<int, CharRscTableStr>.Enumerator auStack_e8;

        if ((this.mCharacterResourceTableDictionary) != (null))
        {
            DStack_220 = this.mCharacterResourceTableDictionary.GetEnumerator();
            auStack_e8 = DStack_220;
            while (true)
            {
                uVar3 = auStack_e8.MoveNext();
                if (!uVar3)
                {
                    return 0;
                }
                var DStack_220_kv = auStack_e8.Current;
                auStack_178 = DStack_220_kv;
                auStack_2a8 = auStack_178.Value;
                if ((auStack_2a8.mTableIDStr) == (null))
                {
                    break;
                }
                bVar1 = auStack_2a8.mTableIDStr.Equals(BJEFENJMLAH);
                if (bVar1)
                {
                    DStack_220_kv = auStack_e8.Current;
                    auStack_178 = DStack_220_kv;
                    iVar2 = auStack_178.Key;
                    return iVar2;
                }
            }
        }

        return 0;
    }

    public String GetCostumeCharacterName(int ALDBJDMLJFN)
    {
        bool bVar1;
        string pSVar2;
        EquipmentCostumeTableStr GStack_80;

        if ((this.mEquipmentCostumeDictionary) != (null))
        {
            bVar1 = this.mEquipmentCostumeDictionary.ContainsKey(ALDBJDMLJFN);
            pSVar2 = string.Empty;
            if (bVar1)
            {
                GStack_80 = this.mEquipmentCostumeDictionary[ALDBJDMLJFN];
                pSVar2 = this.GetCharacterName(GStack_80.mCharGroup);
            }
            return pSVar2;
        }
        return string.Empty;
    }

    public int GetSkillResourceTabelID(string BJEFENJMLAH)
    {
        bool bVar1;
        int iVar2;
        bool uVar3;
        Dictionary<int, SkillResourceTableStr>.Enumerator DStack_160;

        if ((this.mSkillResourceTableDictionary) != (null))
        {
            DStack_160 = this.mSkillResourceTableDictionary.GetEnumerator();
            var auStack_a8 = DStack_160;
            while (true)
            {
                uVar3 = auStack_a8.MoveNext();
                if (!uVar3)
                {
                    return 0;
                }
                var DStack_160_kv = auStack_a8.Current;
                var auStack_f8 = DStack_160_kv;
                var auStack_1a8 = auStack_f8.Value;
                if ((auStack_1a8.mTableIDStr) == (null))
                {
                    break;
                }
                bVar1 = auStack_1a8.mTableIDStr.Equals(BJEFENJMLAH);
                if (bVar1)
                {
                    DStack_160_kv = auStack_a8.Current;
                    auStack_f8 = DStack_160_kv;
                    iVar2 = auStack_f8.Key;
                    return iVar2;
                }
            }
        }
        return 0;
    }

    public void SetEventSummon()
    {
        bool bVar1;
        int iVar2;
        string this_00;
        int index;
        List<int> this_01;
        FunctionControlStr GStack_78;

        this.FENCGHJBPKG.Clear();
        bVar1 = this.CBODMJPCIHG.ContainsKey("event_summon");
        if (bVar1)
        {
            GStack_78 = this.CBODMJPCIHG["event_summon"];
            index = 0;
            while (true)
            {
                iVar2 = GStack_78.mListControlInt.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                iVar2 = GStack_78.mListControlInt[index];
                bVar1 = this.IsValidSummonId(iVar2);
                if (((GStack_78.mListControlString) != (null)) && (bVar1))
                {
                    this_00 = GStack_78.mListControlString[index];
                    bVar1 = this_00.Equals("N");
                    if (bVar1)
                    {
                        this_01 = this.FENCGHJBPKG;
                        iVar2 = GStack_78.mListControlInt[index];
                        this_01.Add(iVar2);
                    }
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public bool IsValidSummonId(int IMEAMOALBLN)
    {
        bool bVar1;
        bVar1 = this.DFGAGHCLFJP.ContainsKey(IMEAMOALBLN);
        return bVar1;
    }

    public void SetHideCharDataList()
    {
        bool bVar1;
        int iVar2;
        string OPMCNOALDPM;
        List<int> collection;
        int index;
        List<int> this_00;
        FunctionControlStr GStack_78;

        this.JMHODOPLLGN.Clear();
        bVar1 = this.CBODMJPCIHG.ContainsKey("new_char_hide");
        if (bVar1)
        {
            GStack_78 = this.CBODMJPCIHG["new_char_hide"];
            index = 0;
            while (true)
            {
                iVar2 = GStack_78.mListControlInt.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_00 = this.JMHODOPLLGN;
                iVar2 = GStack_78.mListControlInt[index];
                OPMCNOALDPM = GStack_78.mListControlString[index];
                collection = this.GetCharacterId(iVar2, OPMCNOALDPM);
                this_00.AddRange(collection);
                index = (index) + (1);
            }
        }
        return;
    }

    public List<int> GetCharacterId(int PLBNEMIOIHO, string OPMCNOALDPM)
    {
        bool bVar1;
        bool bVar2;
        List<int> this_00;
        bool uVar3;
        int uVar4;
        Dictionary<int, CharacterTableStr>.Enumerator DStack_2d0;

        this_00 = new();
        bVar1 = OPMCNOALDPM.Equals("normal");
        bVar2 = OPMCNOALDPM.Equals("default");
        uVar4 = 2;
        if (!(bVar2))
        {
            uVar4 = bVar1 ? 1 : 0;
        }
        DStack_2d0 = this.mCharacterTableDictionary.GetEnumerator();
        var auStack_138 = DStack_2d0;
        uVar3 = auStack_138.MoveNext();
        do
        {
            if (!uVar3)
            {
                return this_00;
            }
            if ((uVar4) == (0))
            {
                var DStack_2d0_kp = auStack_138.Current;
                var auStack_1f8 = DStack_2d0_kp;
                var auStack_388 = auStack_1f8.Value;
                if ((auStack_388.mCharacterGroupUID) == (PLBNEMIOIHO))
                {
                    DStack_2d0_kp = auStack_138.Current;
                    auStack_1f8 = DStack_2d0_kp;
                    auStack_388 = auStack_1f8.Value;
                    this_00.Add(auStack_388.mID);
                }
            }
            else
            {
                var DStack_2d0_kp = auStack_138.Current;
                var auStack_1f8 = DStack_2d0_kp;
                var auStack_388 = auStack_1f8.Value;
                if ((auStack_388.mCharacterGroupUID) == (PLBNEMIOIHO))
                {
                    DStack_2d0_kp = auStack_138.Current;
                    auStack_1f8 = DStack_2d0_kp;
                    auStack_388 = auStack_1f8.Value;
                    if ((auStack_388.mLegendType) == ((ELEGEND_CHAR_TYPE) uVar4))
                    {
                        DStack_2d0_kp = auStack_138.Current;
                        auStack_1f8 = DStack_2d0_kp;
                        auStack_388 = auStack_1f8.Value;
                        this_00.Add(auStack_388.mID);
                    }
                }
            }
            uVar3 = auStack_138.MoveNext();
        } while (true);
    }

    public void SetHideShopProduct()
    {
        bool bVar1;
        int iVar2;
        List<int> collection;
        int index;
        List<int> this_00;
        FunctionControlStr GStack_68;

        this.ELCEFCODIOJ.Clear();
        bVar1 = this.CBODMJPCIHG.ContainsKey("shop_hide");
        if (bVar1)
        {
            GStack_68 = this.CBODMJPCIHG["shop_hide"];
            index = 0;
            while (true)
            {
                iVar2 = GStack_68.mListControlInt.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_00 = this.ELCEFCODIOJ;
                iVar2 = GStack_68.mListControlInt[index];
                collection = this.GetBlockedShopId(iVar2);
                this_00.AddRange(collection);
                index = (index) + (1);
            }
        }
        return;
    }

    public List<int> GetBlockedShopId(int PLBNEMIOIHO)
    {
        int iVar1;
        List<int> this_00;
        int index;
        ShopStr GStack_160;

        this_00 = new();
        index = 0;
        do
        {
            iVar1 = this.BNOHKHBEBEI.Count;
            if ((iVar1) <= (index))
            {
                return this_00;
            }
            GStack_160 = this.BNOHKHBEBEI[index];
            if ((GStack_160.mHideGroup) == (PLBNEMIOIHO))
            {
                GStack_160 = this.BNOHKHBEBEI[index];
                this_00.Add(GStack_160.mId);
            }
            index = (index) + (1);
        } while (true);
    }

    public List<Caption> GetCaptionDictionary(string IOGFGAAOCAP)
    {
        List<Caption> pLVar1;
        pLVar1 = this.BKHBHHECJMB[IOGFGAAOCAP];
        return pLVar1;
    }

    public Dictionary<int, SummonInfoStr> GetSummonTableInfo()
    {
        return this.DFGAGHCLFJP;
    }

    public Char_Chainskill GetChainSkillTable(int KKANDMEGDON)
    {
        List<Char_Chainskill> this_02;
        Char_Chainskill GVar1;

        this_02 = this.LPOLCJKHLBD;
        GVar1 = this_02.Find((LGMPNDOONNL) => KKANDMEGDON == LGMPNDOONNL.mId);
        return GVar1;
    }

    public DungeonClearMissionTableStr GetDungeonClearMissionTable(int NBFKAKBLABM)
    {
        DungeonClearMissionTableStr GVar1;

        GVar1 = this.GJMDKNLPMBD[NBFKAKBLABM];
        return GVar1;
    }

    public EquipmentCostumeSkillRscTableStr GetEquipmentCostumeSkillRsc(int DACPJPKFMAG)
    {
        bool bVar1;
        EquipmentCostumeSkillRscTableStr GVar2;
        bVar1 = this.EEKFADCGCBI.ContainsKey(DACPJPKFMAG);
        if (bVar1)
        {
            GVar2 = this.EEKFADCGCBI[DACPJPKFMAG];
        }
        else
        {
            GVar2 = new();
        }
        return GVar2;
    }

    public int GetNexusAttack(int IHPAGGKEFLD, int OMAHPJCPLCM)
    {
        int iVar1;
        NexusStatTableStr GStack_d8;
        GStack_d8 = this.GetNexusStatTableStr(IHPAGGKEFLD, OMAHPJCPLCM);
        iVar1 = (GStack_d8.mStatTableInfo.mAttackValue);
        return iVar1;
    }

    public int GetNexusCriticalDamageRate(int IHPAGGKEFLD, int OMAHPJCPLCM)
    {
        int iVar1;
        NexusStatTableStr GStack_d8;
        GStack_d8 = this.GetNexusStatTableStr(IHPAGGKEFLD, OMAHPJCPLCM);
        iVar1 = (GStack_d8.mStatTableInfo.mCriticalDamageRate);
        return iVar1;
    }

    public int GetNexusCriticalRate(int IHPAGGKEFLD, int OMAHPJCPLCM)
    {
        int iVar1;
        NexusStatTableStr GStack_d8;
        GStack_d8 = this.GetNexusStatTableStr(IHPAGGKEFLD, OMAHPJCPLCM);
        iVar1 = (GStack_d8.mStatTableInfo.mCriticalRate);
        return iVar1;
    }

    public int GetNexusDefense(int IHPAGGKEFLD, int OMAHPJCPLCM)
    {
        int iVar1;
        NexusStatTableStr GStack_d8;
        GStack_d8 = this.GetNexusStatTableStr(IHPAGGKEFLD, OMAHPJCPLCM);
        iVar1 = (GStack_d8.mStatTableInfo.mDefenseValue);
        return iVar1;
    }

    public int GetNexusHP(int IHPAGGKEFLD, int OMAHPJCPLCM)
    {
        int iVar1;
        NexusStatTableStr GStack_d8;
        GStack_d8 = this.GetNexusStatTableStr(IHPAGGKEFLD, OMAHPJCPLCM);
        iVar1 = (GStack_d8.mStatTableInfo.mHPValue);
        return iVar1;
    }

    public int GetNexusSpellResistanceRate(int IHPAGGKEFLD, int OMAHPJCPLCM)
    {
        int iVar1;
        NexusStatTableStr GStack_d8;
        GStack_d8 = this.GetNexusStatTableStr(IHPAGGKEFLD, OMAHPJCPLCM);
        iVar1 = (GStack_d8.mStatTableInfo.mSpellResistanceRate);
        return iVar1;
    }

    public SkillResourceTableStr GetSkillResourceTable(int BNIBFABJFMI)
    {
        bool bVar1;
        string message;
        int local_34;

        bVar1 = this.mSkillResourceTableDictionary.ContainsKey(BNIBFABJFMI);
        if (!(bVar1))
        {
            local_34 = BNIBFABJFMI;
            message = UtilityClass.StrFormat("GetSkillResourceTable ID not Found : {0}", local_34);
            LogClass.DebugLogError(message, null);
        }
        return this.mSkillResourceTableDictionary[BNIBFABJFMI];
    }

    public SpellResourceTableStr GetSpellResourceTableBySpellTableID(int CKNCLBKBLOG)
    {
        bool bVar1;
        string message;
        Dictionary<int, SpellResourceTableStr> pDVar2;
        SpellTableStr GStack_88;

        pDVar2 = this.mSpellResourceTableDictionary;
        GStack_88 = this.GetSpellTable(CKNCLBKBLOG);
        bVar1 = pDVar2.ContainsKey(GStack_88.mResourceTableID);
        if (bVar1)
        {
            pDVar2 = this.mSpellResourceTableDictionary;
            GStack_88 = this.GetSpellTable(CKNCLBKBLOG);
            return pDVar2[GStack_88.mResourceTableID];
        }
        else
        {
            GStack_88 = this.GetSpellTable(CKNCLBKBLOG);
            message = UtilityClass.StrFormat("GetSpellResourceTableBySpellTableID ID not Found : {0}", GStack_88.mResourceTableID);
            LogClass.DebugLogError(message, null);
            return new();
        }
    }

    public GameDefine.EDIRECTION GetStageUserInitRotation(int DFBGOIHJNKO, Vector2 AOBHAHKJLNJ)
    {
        bool bVar1;
        EDIRECTION IVar2;
        Dictionary<UPVector2, EDIRECTION> this_00;
        StageUserPlacementTableStr GVar3;
        UPVector2 local_28;

        local_28 = new();
        GVar3 = this.BFMBPMNEKGL[DFBGOIHJNKO];
        this_00 = GVar3.mLocationInfoDictionary;
        Inlined.FUN_01b28c18(AOBHAHKJLNJ.x, AOBHAHKJLNJ.y, ref local_28);
        bVar1 = this_00.ContainsKey(local_28);
        if (bVar1)
        {
            IVar2 = this_00[local_28];
        }
        else
        {
            IVar2 = 0;
        }
        return IVar2;
    }

    public NexusStatTableStr GetNexusStatTableStr(int IHPAGGKEFLD, int OMAHPJCPLCM)
    {
        int iVar1;
        int index;
        NexusStatTableStr local_108;

        index = 0;
        do
        {
            iVar1 = this.KIGEACBMLHO.Count;
            if ((iVar1) <= (index))
            {
                return new()
                {
                    mStatTableInfo = BattlePawnStatStr.New()
                };
            }
            local_108 = this.KIGEACBMLHO[index];
            if ((local_108.mGrade) == (IHPAGGKEFLD))
            {
                local_108 = this.KIGEACBMLHO[index];
                if ((local_108.mLevel) == (OMAHPJCPLCM))
                {
                    if ((this.KIGEACBMLHO) != (null))
                    {
                        return this.KIGEACBMLHO[index];
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public List<Loading_rscTable> GetLoading_rscTables()
    {
        return this.CIJHLNAJAIB;
    }

    public SubTitle GetSubTitle(int JCCKOJJLIHL)
    {
        bool bVar1;
        bVar1 = this.DBHGOGKNFKI.ContainsKey(JCCKOJJLIHL);
        if (!(bVar1))
        {
            return new();
        }
        return this.DBHGOGKNFKI[JCCKOJJLIHL];
    }

    public List<LoadingTable> GetLoadingTables()
    {
        return this.BCAJNCLNHKO;
    }

    public bool GetTrainingMissionIsComplete(HighCond LFHPMMLDFAN)
    {
        List<TrainingMissionStr> this_02;
        QuestAchievementObj GStack_a0;
        TrainingMissionStr local_78;

        this_02 = this.PODCKFOCBDD;
        // LFHPMMLDFAN
        local_78 = this_02.Find((LGMPNDOONNL) =>
        {
            return ((HighCond)LGMPNDOONNL.mConditionMode) == LFHPMMLDFAN;
        });
        GStack_a0 = Quest.Manager.Get_1(WorkType.TrainingMission, local_78.mId);
        return (local_78.mConditionValue) <= (GStack_a0.mCondition_Value);
    }

    public String GetCameraShakeAssetSettingDataFileName(int DACPJPKFMAG)
    {
        string pTVar1;
        pTVar1 = this.EBBPNEMOCGM[DACPJPKFMAG];
        return pTVar1;
    }

    public Dictionary<int, List<CombinationTableDataStr>> GetCombinationTableInfo()
    {
        return this.DDDFONBGBMD;
    }

    public List<LevelupPackageStr> GetLevelupPackageList()
    {
        return this.ICAGIOFFKCC;
    }

    public ShopStr GetShopTable(int EJKBEAJPKCJ)
    {
        List<ShopStr> this_02;

        this_02 = this.BNOHKHBEBEI;
        // EJKBEAJPKCJ
        return this_02.Find((LGMPNDOONNL) =>
        {
            bool bVar1;
            if ((LGMPNDOONNL.mId) == (EJKBEAJPKCJ))
            {
                bVar1 = this.IsBlockedHideShop(LGMPNDOONNL.mId);
                bVar1 = !(bVar1);
            }
            else
            {
                bVar1 = false;
            }
            return bVar1;
        });
    }

    public List<DisplayProductStr> GetUnSortedDisplayProductList()
    {
        bool bVar1;
        List<DisplayProductStr> this_00;
        bool uVar2;
        DisplayProductStr local_140;

        this_00 = new();
        var local_120 = this.HMELGDPMFPG.GetEnumerator();
        var local_b0 = local_120;
        uVar2 = local_b0.MoveNext();
        do
        {
            if (!uVar2)
            {
                return this_00;
            }
            var local_120_00 = local_b0.Current;
            var local_e0 = local_120_00;
            var local_70 = local_e0.Value;
            local_140 = local_70;
            bVar1 = this.IsEnableToDisplay(local_140);
            if (bVar1)
            {
                local_120_00 = local_b0.Current;
                local_e0 = local_120_00;
                var local_160 = local_e0.Value;
                local_70 = local_160;
                this_00.Add(local_70);
            }
            uVar2 = local_b0.MoveNext();
        } while (true);
    }

    public bool IsEnableToDisplay(DisplayProductStr BGJPPJGAGKJ)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        TableManager pTVar6;
        UserInfo pUVar7;
        string pSVar8;
        DateTime DVar9;
        TimeSpan TVar10;
        GameTableDataStr GVar13;
        DisplayProductStr local_1d0;
        ShopObj local_1b0;
        UserInfoObj local_168;
        ShopStr local_168_shop;
        DateTime local_168_dt;

        if ((BGJPPJGAGKJ.mId) == (0x12d))
        {
            pTVar6 = TableManager.Instance;
            bVar2 = pTVar6.IsBlockedFunctionControl("DirectionSummonPackageHide");
            if (bVar2)
            {
                return false;
            }
        }
        iVar3 = BGJPPJGAGKJ.mShopIdList[0];
        bVar2 = this.IsBlockedHideShop(iVar3);
        if (bVar2)
        {
            return false;
        }
        iVar3 = BGJPPJGAGKJ.mShopIdList[0];
        if ((iVar3) == (0x2746))
        {
            pUVar7 = UserInfo.Instance;
            local_168 = pUVar7.UserInfoObj;
            pTVar6 = TableManager.Instance;
            GVar13 = pTVar6.GetGameInfo(0xc35cb, 0);
            if ((GVar13.mValue01) < (local_168.mLevel))
            {
                return false;
            }
        }
        if ((0x15) < (BGJPPJGAGKJ.mType))
        {
            return false;
        }
        if (!new int[] { 1, 3, 4, 20, 21 }.Contains(BGJPPJGAGKJ.mType))
        {
            return false;
        }
        iVar3 = BGJPPJGAGKJ.mShopIdList[0];
        local_168_shop = this.GetShopTable(iVar3);
        iVar1 = local_168_shop.mId;
        pUVar7 = UserInfo.Instance;
        local_1d0 = BGJPPJGAGKJ;
        if ((pUVar7) != (null))
        {
            local_1b0 = pUVar7.GetShopObj_1(local_1d0);
            if ((local_168_shop.mDisplayCondition) < (1))
            {
                bVar2 = local_168_shop.mDisplayStartTime.Equals(string.Empty);
                if (!(bVar2))
                {
                    pSVar8 = local_168_shop.mDisplayStartTime.Substring(0, 4);
                    iVar3 = int.Parse(pSVar8);
                    pSVar8 = local_168_shop.mDisplayStartTime.Substring(4, 2);
                    iVar4 = int.Parse(pSVar8);
                    pSVar8 = local_168_shop.mDisplayStartTime.Substring(6, 2);
                    iVar5 = int.Parse(pSVar8);
                    local_168_dt = new(iVar3, iVar4, iVar5);
                    DVar9 = ServerTimeInfo.GetServerCurrentTime(true);
                    TVar10 = local_168_dt - DVar9;
                    bVar2 = TVar10 > TimeSpan.Zero;
                    if (bVar2)
                    {
                        return false;
                    }
                }
                bVar2 = local_168_shop.mDisplayStartTime.Equals(string.Empty);
                if (!(bVar2))
                {
                    pSVar8 = local_168_shop.mDisplayStartTime.Substring(0, 4);
                    iVar3 = int.Parse(pSVar8);
                    pSVar8 = local_168_shop.mDisplayStartTime.Substring(4, 2);
                    iVar4 = int.Parse(pSVar8);
                    pSVar8 = local_168_shop.mDisplayStartTime.Substring(6, 2);
                    iVar5 = int.Parse(pSVar8);
                    local_168_dt = new(iVar3, iVar4, iVar5);
                    DVar9 = ServerTimeInfo.GetServerCurrentTime(true);
                    TVar10 = local_168_dt - DVar9;
                    bVar2 = TVar10 > TimeSpan.Zero;
                    if (!(bVar2))
                    {
                        return false;
                    }
                }
            }
            else
            {
                if ((local_1b0.mId) != (iVar1))
                {
                    return false;
                }
                var local_68 = ServerTimeInfo.GetRemainTime(local_1b0.mDisplayEndtime);
                if (((local_168_shop.mDisplayTime) != (0)) && local_68.Ticks <= 0.0f)
                {
                    return false;
                }
            }
            if ((local_168_shop.mRepeatPurchaseLimit) == (0))
            {
                return true;
            }
            if ((local_168_shop.mRepeatPurchaseCount) <= (local_1b0.mPurchaseCount))
            {
                return false;
            }
            return true;
        }
        return true;
    }

    public bool IsBlockedHideShop(int EJKBEAJPKCJ)
    {
        bool bVar1;
        List<int> this_02;

        this_02 = this.ELCEFCODIOJ;
        // EJKBEAJPKCJ
        bVar1 = this_02.Exists((LGMPNDOONNL) =>
        {
            return EJKBEAJPKCJ == (LGMPNDOONNL);
        });
        return bVar1;
    }

    public int GetAITableIDByAICustomizeOption(int BPGINLNMPKC, GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE BIDPDGGPLDG)
    {
        bool bVar1;
        AICustomizeTableStr GStack_48;
        bVar1 = this.AJDGJINIEJE.ContainsKey(BPGINLNMPKC);
        if (bVar1)
        {
            var this_00 = this.AJDGJINIEJE[BPGINLNMPKC];
            GStack_48 = this_00[BIDPDGGPLDG];
        }
        else
        {
            GStack_48.mAITableID = 0;
        }
        return GStack_48.mAITableID;
    }

    public List<AITable_SituationStr> GetAiSituationInfoList(int DACPJPKFMAG, int GBMCLPBKJOK)
    {
        bool bVar1;
        List<AITable_SituationStr> pLVar2;
        AITableStr GVar3;

        bVar1 = this.FEHOAPHPJJO.ContainsKey(DACPJPKFMAG);
        if (bVar1)
        {
            GVar3 = this.FEHOAPHPJJO[DACPJPKFMAG];
            bVar1 = GVar3.mSituationInfoDictionary.ContainsKey(GBMCLPBKJOK);
            if (bVar1)
            {
                GVar3 = this.FEHOAPHPJJO[DACPJPKFMAG];
                if ((GVar3.mSituationInfoDictionary) != (null))
                {
                    pLVar2 = GVar3.mSituationInfoDictionary[GBMCLPBKJOK];
                    return pLVar2;
                }
            }
        }
        pLVar2 = new();
        return pLVar2;
    }

    public List<int> GetAIActionIDList(int DACPJPKFMAG, int GBMCLPBKJOK, int MPMHNBJCEOG)
    {
        bool bVar1;
        List<AITable_SituationStr> this_00;
        List<int> this_01;
        AITableStr GVar2;
        AITable_SituationStr GVar3;

        bVar1 = this.FEHOAPHPJJO.ContainsKey(DACPJPKFMAG);
        if (bVar1)
        {
            GVar2 = this.FEHOAPHPJJO[DACPJPKFMAG];
            bVar1 = GVar2.mSituationInfoDictionary.ContainsKey(GBMCLPBKJOK);
            if (bVar1)
            {
                GVar2 = this.FEHOAPHPJJO[DACPJPKFMAG];
                if ((GVar2.mSituationInfoDictionary) != (null))
                {
                    this_00 = GVar2.mSituationInfoDictionary[GBMCLPBKJOK];
                    if ((this_00) != (null))
                    {
                        GVar3 = this_00[MPMHNBJCEOG];
                        return GVar3.mActionIDList;
                    }
                }
            }
        }
        this_01 = new();
        return this_01;
    }

    public AI_SkillTableStr GetAIActionTable_Skill(int POALDBGOGKE)
    {
        bool bVar1;
        string message;
        int iStack_34;

        bVar1 = this.GPLNDGOJBJJ.ContainsKey(POALDBGOGKE);
        if (!(bVar1))
        {
            iStack_34 = POALDBGOGKE;
            message = string.Concat("AI ActionIDê°? AI SKill í??ì?´ë¸?ì?? ì??ì?? : ", iStack_34);
            LogClass.DebugLogWarning(message, null);
        }
        return this.GPLNDGOJBJJ[POALDBGOGKE];
    }

    public AI_MoveTableStr GetAIActionTable_Move(int POALDBGOGKE)
    {
        bool bVar1;
        string message;
        int iStack_34;
        bVar1 = this.GECDKCFEMDD.ContainsKey(POALDBGOGKE);
        if (!(bVar1))
        {
            iStack_34 = POALDBGOGKE;
            message = string.Concat("AI ActionIDê°? AI Move í??ì?´ë¸?ì?? ì??ì?? : ", iStack_34);
            LogClass.DebugLogWarning(message, null);
        }
        return this.GECDKCFEMDD[POALDBGOGKE];
    }

    public SuddenDeathStr GetSuddenDeath(int NBFKAKBLABM)
    {
        SuddenDeathStr GVar1;
        GVar1 = this.KKBKBGFEMOL[NBFKAKBLABM];
        return GVar1;
    }

    public CronustowerStr GetCronustowerInfo(int BOPIODIANLI)
    {
        List<CronustowerStr> this_02;

        this_02 = this.KGBJKFBFDKJ;
        return this_02.Find((LGMPNDOONNL) => LGMPNDOONNL.mId == BOPIODIANLI);
    }

    public SeasonalScheduleTable GetSeasonalSchedule(int JCCKOJJLIHL, int FOHLGFFGJIJ)
    {
        Dictionary<int, SeasonalScheduleTable> this_00;
        this_00 = this.CFCCDMKONPB[JCCKOJJLIHL];
        return this_00[FOHLGFFGJIJ];
    }

    public bool IsSeasonOpened_LocalTime(SeasonalScheduleTable MOCHKLCKOAH)
    {
        bool bVar1;
        TimeSpan TVar6;
        TimeSpan t2;
        string s;

        if ((MOCHKLCKOAH.mSeason_schedule_type) == SEASON_SCHEDULE_TYPE.MONTH)
        {
            LogClass.DebugLogError("Month ë?°ì?´í?° ì??ì??í??ì??", null);
        }
        else if (MOCHKLCKOAH.mSeason_schedule_type == SEASON_SCHEDULE_TYPE.WEEK)
        {
            var local_38 = ServerTimeInfo.GetServerCurrentTime(true);
            var uVar2 = Inlined.FUN_013a5800(local_38);
            var uVar3 = Inlined.FUN_013a586c(local_38);
            var uVar4 = Inlined.FUN_013a5904(local_38);
            var uVar5 = Inlined.FUN_013a5afc(local_38);
            Inlined.FUN_00fafb3c(out var local_40, uVar2, uVar3, uVar4, uVar5);
            Inlined.FUN_00fafb3c(out var local_48, MOCHKLCKOAH.mSeason_start_day, 0, 0, 0);
            s = MOCHKLCKOAH.mSeason_start_time;
            TVar6 = TimeSpan.Parse(s);
            local_48 = Inlined.FUN_00fafcb4(local_48, TVar6);
            Inlined.FUN_00faf9bc(out var local_50, 0, 0, MOCHKLCKOAH.mDuringtime_sec);
            t2 = Inlined.FUN_00fafcb4(local_48, local_50);
            bVar1 = local_48 <= local_40;
            TVar6 = local_40;
            if (bVar1)
            {
                bVar1 = TVar6 <= t2;
                if (bVar1)
                {
                    return true;
                }
            }
            return false;
        }
        return true;
    }

    public int GetCharacterMaxLevel(int KLNBJIGCNCJ, int MGDMOKAMCKF)
    {
        bool bVar1;
        string message;
        CharacterTableStr local_e8;

        if ((MGDMOKAMCKF) < (1))
        {
            bVar1 = this.mCharacterTableDictionary.ContainsKey(KLNBJIGCNCJ);
            if (bVar1)
            {
                local_e8 = this.mCharacterTableDictionary[KLNBJIGCNCJ];
                return local_e8.mMaxLevel;
            }
            else
            {
                message = string.Concat("Not Exist Character (ID:", KLNBJIGCNCJ, ") in CharacterTable");
                LogClass.DebugLogError(message, null);
                return 1;
            }
        }
        else
        {
            return this.GetUltimateTable(MGDMOKAMCKF).mMax_level;
        }
    }

    public int GetNeedExp(int GJBNPDOIFKG, int OMAHPJCPLCM)
    {
        int iVar1;
        CharacterExpTableStr GVar2;
        CharGradeTable GStack_178;
        CharacterTableStr GStack_f8;

        GStack_f8 = this.GetCharacterTable(GJBNPDOIFKG);
        GStack_178 = this.GetCharGradeTable(GStack_f8.mBorn_grade, GStack_f8.mGrade, GStack_f8.mAttackRangeTableID, GStack_f8.mLegendType);
        GVar2 = this.BJIJLIBGIFC[GStack_178.mChar_exp];
        iVar1 = GVar2.mNeedExpValueByLevel[OMAHPJCPLCM];
        return iVar1;
    }

    public CharGradeTable GetCharGradeTable(int AEPLIAGOBHF, int POFIFLJJOEE, int GILHBGPLAHJ, ELEGEND_CHAR_TYPE FAPCMDDKEON)
    {
        int iVar1;
        iVar1 = 100000;
        if ((FAPCMDDKEON) == (GameDefine.ELEGEND_CHAR_TYPE.NONE))
        {
            iVar1 = 0;
        }
        return this.IANNPJPEEIJ[((AEPLIAGOBHF) * (10000)) + (((POFIFLJJOEE) * (1000)) + ((GILHBGPLAHJ) + (iVar1)))];
    }

    public EquipmentGradeTable GetEquipmentGrade(int MBIPNOLBBLM, int PHBPBNMIEPL)
    {
        Dictionary<int, EquipmentGradeTable> this_00;
        this_00 = this.OLPEENHGFBN[MBIPNOLBBLM];
        return this_00[PHBPBNMIEPL];
    }

    public EquipmentOptionCountStr GetEquipmentOptionCount(int CKMJEBNEMEI)
    {
        Dictionary<int, EquipmentOptionCountStr> this_00;
        EquipmentOptionCountStr GVar1;
        this_00 = this.NOMNDMGMFNF[300000];
        GVar1 = this_00[CKMJEBNEMEI];
        return GVar1;
    }

    public void InnerOnDestroy_AI_SKILL()
    {
        var DStack_198 = this.GPLNDGOJBJJ.GetEnumerator();
        var auStack_d0 = DStack_198;
        var uVar1 = auStack_d0.MoveNext();
        while (true)
        {
            if (!uVar1)
            {
                this.GPLNDGOJBJJ.Clear();
                return;
            }
            var auStack_128 = auStack_d0.Current;
            var auStack_1e8 = auStack_128.Value;
            auStack_1e8.mMustHaveSpellTypeList.Clear();
            var auStack_290 = auStack_128.Value;
            if ((auStack_290.mMustNotHaveSpellTypeList) == (null))
            {
                break;
            }
            auStack_290.mMustNotHaveSpellTypeList.Clear();
            var auStack_338 = auStack_128.Value;
            auStack_338.mTargetPriorityTypeList.Clear();
            var auStack_3e0 = auStack_128.Value;
            auStack_3e0.mSourceExceptTypeList.Clear();
            var auStack_488 = auStack_128.Value;
            auStack_488.mSourcePriorityTypeList.Clear();
            uVar1 = auStack_d0.MoveNext();
        }
    }

    public void InnerOnDestroy_AI_CUSTOMIZE()
    {
        var local_68 = this.AJDGJINIEJE.GetEnumerator();
        var uVar1 = local_68.MoveNext();
        while (uVar1)
        {
            var local_78 = local_68.Current;
            var this_00 = local_78.Value;
            this_00.Clear();
            uVar1 = local_68.MoveNext();
        }
        this.AJDGJINIEJE.Clear();
        return;
    }

    public void InnerOnDestroy_AI_MOVE()
    {
        var local_140 = this.GECDKCFEMDD.GetEnumerator();
        var auStack_b0 = local_140;
        var uVar1 = auStack_b0.MoveNext();
        while (true)
        {
            if (!uVar1)
            {
                this.GECDKCFEMDD.Clear();
                return;
            }
            var local_f0 = auStack_b0.Current;
            var auStack_170 = local_f0.Value;
            auStack_170.mSelectPawnFilteringTypeList.Clear();
            if ((auStack_170.mSelectPawnPriorityTypeList) == (null))
            {
                break;
            }
            auStack_170.mSelectPawnPriorityTypeList.Clear();
            auStack_170.mDestinatonFilteringTypeList.Clear();
            auStack_170.mDestintionPriorityTypeList.Clear();
            uVar1 = auStack_b0.MoveNext();
        }
    }

    public void InnerOnDestroy_AI()
    {
        List<AITable_SituationStr> pLVar3;
        var local_120 = this.FEHOAPHPJJO.GetEnumerator();
        var uVar2 = local_120.MoveNext();
        do
        {
            if (!uVar2)
            {
                this.FEHOAPHPJJO.Clear();
                return;
            }
            var local_138 = local_120.Current;
            var this_00 = local_138.Value;
            var local_c0 = this_00.mSituationInfoDictionary.GetEnumerator();
            while (true)
            {
                uVar2 = local_c0.MoveNext();
                if (!uVar2)
                {
                    break;
                }
                var index = 0;
                while (true)
                {
                    var local_f0 = local_c0.Current;
                    pLVar3 = local_f0.Value;
                    var iVar1 = pLVar3.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    var GVar4 = pLVar3[index];
                    GVar4.mActionIDList.Clear();
                    index = (index) + (1);
                }
                pLVar3.Clear();
            }
            local_138.Value.mSituationInfoDictionary.Clear();
            uVar2 = local_120.MoveNext();
        } while (true);
    }

    public void InnerOnDestroy_ATTACK_RANGE()
    {
        if ((this.DAOJHFIBOJE) != (null))
        {
            var local_130 = this.DAOJHFIBOJE.GetEnumerator();
            var auStack_a0 = local_130;
            var uVar1 = auStack_a0.MoveNext();
            while (true)
            {
                if (!uVar1)
                {
                    this.DAOJHFIBOJE.Clear();
                    return;
                }
                var local_e0 = auStack_a0.Current;
                var auStack_160 = local_e0.Value;
                auStack_160.mCheckPositionXList.Clear();
                if ((auStack_160.mCheckPositionYList) == (null))
                {
                    break;
                }
                auStack_160.mCheckPositionYList.Clear();
                uVar1 = auStack_a0.MoveNext();
            }
        }
    }

    public void InnerOnDestroy_BG_SKIN()
    {
        this.AMKBEPDCFCF.Clear();
        return;
    }

    public void InnerOnDestroy_CAMERA()
    {
        this.EBBPNEMOCGM.Clear();
        return;
    }

    public void InnerOnDestroy_CAPTION()
    {
        this.BKHBHHECJMB.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR_CHAINSKILL()
    {
        this.LPOLCJKHLBD.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR_EXP()
    {
        this.BJIJLIBGIFC.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR_GRADE()
    {
        this.IANNPJPEEIJ.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR_RSC()
    {
        this.mCharacterResourceTableDictionary.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR_SKILL_RSC()
    {
        if ((this.mSkillResourceTableDictionary) != (null))
        {
            var DStack_170 = this.mSkillResourceTableDictionary.GetEnumerator();
            var auStack_b8 = DStack_170;
            var uVar1 = auStack_b8.MoveNext();
            while (true)
            {
                if (!uVar1)
                {
                    this.mSkillResourceTableDictionary.Clear();
                    return;
                }
                var auStack_108 = auStack_b8.Current;
                var auStack_1b8 = auStack_108.Value;
                auStack_1b8.mHitDamageDataNameStrList.Clear();
                if ((auStack_1b8.mProjectileDataNameStrList) == (null))
                {
                    break;
                }
                auStack_1b8.mProjectileDataNameStrList.Clear();
                uVar1 = auStack_b8.MoveNext();
            }
        }
    }

    public void InnerOnDestroy_CHAR_SKILL()
    {
        var GStack_1e0 = this.mSkillTableDictionary.GetEnumerator();
        var auStack_e8 = GStack_1e0;
        var uVar2 = auStack_e8.MoveNext();
        do
        {
            if (!uVar2)
            {
                this.mSkillTableDictionary.Clear();
                return;
            }
            var index = 0;
            while (true)
            {
                var auStack_158 = auStack_e8.Current;
                var auStack_250 = auStack_158.Value;
                var iVar1 = auStack_250.mLevelDataList.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                var index_00 = 0;
                while (true)
                {
                    var auStack_2b8 = auStack_158.Value;
                    var GStack_1e0_1 = auStack_2b8.mLevelDataList[index];
                    iVar1 = GStack_1e0_1.mHitInfoList.Count;
                    if ((iVar1) <= (index_00))
                    {
                        break;
                    }
                    auStack_2b8 = auStack_158.Value;
                    GStack_1e0_1 = auStack_2b8.mLevelDataList[index];
                    var this_00 = GStack_1e0_1.mHitInfoList[index_00];
                    this_00.mSpellTableIDList.Clear();
                    index_00 = (index_00) + (1);
                }
                var auStack_2b8_1 = auStack_158.Value;
                var GStack_1e0_2 = auStack_2b8_1.mLevelDataList[index];
                GStack_1e0_2.mHitInfoList.Clear();
                index = (index) + (1);
            }
            var auStack_158_1 = auStack_e8.Current;
            var auStack_250_1 = auStack_158_1.Value;
            auStack_250_1.mLevelDataList.Clear();
            uVar2 = auStack_e8.MoveNext();
        } while (true);
    }

    public void InnerOnDestroy_CHAR_SPELL_EVOLUTION()
    {
        this.mSpellEvolutionTableDictionary.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR_SPELL_RSC()
    {
        this.mSpellResourceTableDictionary.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR_SPELL()
    {
        this.mSpellTableDictionary.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR_STAT()
    {
        this.HMBFGEPHNBN.Clear();
        return;
    }

    public void InnerOnDestroy_CHAR()
    {
        if ((this.mCharacterTableDictionary) != (null))
        {
            var DStack_2c0 = this.mCharacterTableDictionary.GetEnumerator();
            var auStack_128 = DStack_2c0;
            var uVar1 = auStack_128.MoveNext();
            while (true)
            {
                if (!uVar1)
                {
                    this.mCharacterTableDictionary.Clear();
                    return;
                }
                var auStack_1e8 = DStack_2c0.Current;
                var auStack_378 = auStack_1e8.Value;
                if ((auStack_378.mSkillInfoList) == (null))
                {
                    break;
                }
                auStack_378.mSkillInfoList.Clear();
                if ((auStack_378.mNexusSkillInfoList) == (null))
                {
                    break;
                }
                auStack_378.mNexusSkillInfoList.Clear();
                uVar1 = auStack_128.MoveNext();
            }
        }
    }

    public void InnerOnDestroy_CHEAT()
    {
        this.LEHMBMJBAKJ.Clear();
        return;
    }

    public void InnerOnDestroy_COLLECTION_EFFECT()
    {
        this.GHBOCJDALDD.Clear();
        return;
    }

    public void InnerOnDestroy_COLLECTION()
    {
        this.CNPMFPOFOOB.Clear();
        return;
    }

    public void InnerOnDestroy_COMBAT_POWER()
    {
        this.POLIBIOBAMG.Clear();
        return;
    }

    public void InnerOnDestroy_COMBINATION_CHAR_LIST()
    {
        this.GNGANGNKLDP.Clear();
        return;
    }

    public void InnerOnDestroy_COMBINATION_GRADE()
    {
        this.CNMNDABIOJK.Clear();
        return;
    }

    public void InnerOnDestroy_COMBINATION()
    {
        this.DDDFONBGBMD.Clear();
        return;
    }

    public void InnerOnDestroy_COMMON_RSC()
    {
        this.KNEBPFLHHMC.Clear();
        this.DKKAOCDEGFJ.Clear();
        this.IKKNPILJACB.Clear();
        return;
    }

    public void InnerOnDestroy_CRONUSTOWER()
    {
        this.KGBJKFBFDKJ.Clear();
        return;
    }

    public void InnerOnDestroy_DEFEATED_GUIDE()
    {
        this.PMOJELIJNPO.Clear();
        return;
    }

    public void InnerOnDestroy_DESCRIPTION_IMAGE()
    {
        this.BBBHOIMIKIO.Clear();
        return;
    }

    public void InnerOnDestroy_Description()
    {
        int length;
        StringBuilder this_00;

        this.OPGEHBMFCID.Clear();
        this_00 = this.CJJBMMIHAFD;
        if ((this_00) != (null))
        {
            length = this_00.Length;
            this_00.Remove(0, length);
            return;
        }
        return;
    }

    public void InnerOnDestroy_DIMENSION_SHIFT()
    {
        int iVar1;
        bool uVar2;
        List<DimensionShiftTableDataStr> pLVar3;
        DimensionShiftTableDataStr GStack_250;
        DimensionShiftTableDataStr GStack_1f8;
        DimensionShiftTableDataStr GStack_1a0;
        DimensionShiftTableDataStr GStack_148;
        DimensionShiftTableDataStr GStack_f0;

        var local_88 = this.EKCAGOHJHBP.GetEnumerator();
        uVar2 = local_88.MoveNext();
        do
        {
            if (!uVar2)
            {
                this.EKCAGOHJHBP.Clear();
                return;
            }
            var index = 0;
            while (true)
            {
                var local_98 = local_88.Current;
                pLVar3 = local_98.Value;
                iVar1 = pLVar3.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                GStack_f0 = pLVar3[index];
                GStack_f0.mBornGrade.Clear();
                GStack_148 = pLVar3[index];
                GStack_148.mRequiredGrade.Clear();
                GStack_1a0 = pLVar3[index];
                GStack_1a0.mRequiredAwaken.Clear();
                GStack_1f8 = pLVar3[index];
                GStack_1f8.mRequiredTranscendence.Clear();
                GStack_250 = pLVar3[index];
                GStack_250.mRequiredLegend.Clear();
                index = (index) + (1);
            }
            pLVar3.Clear();
            uVar2 = local_88.MoveNext();
        } while (true);
    }

    public void InnerOnDestroy_DUNGEON_CHAPTER()
    {
        this.EEIMKBHNDOD.Clear();
        this.FNNGOBCHMHC.Clear();
        this.KHDAJIKLJGB.Clear();
        this.BHDNNPJONON.Clear();
        return;
    }

    public void InnerOnDestroy_DUNGEON_CLEAR_MISSION()
    {
        var local_120 = this.GJMDKNLPMBD.GetEnumerator();
        var uVar1 = local_120.MoveNext();
        while (uVar1)
        {
            var local_138 = local_120.Current;
            var this_01 = local_138.Value.mClearMissionInfoByRoundDictionary;
            var local_c0 = this_01.GetEnumerator();
            while (true)
            {
                uVar1 = local_c0.MoveNext();
                if (!uVar1)
                {
                    break;
                }
                var local_f0 = local_c0.Current;
                var this_00 = local_f0.Value;
                this_00.Clear();
            }
            this_01.Clear();
            uVar1 = local_120.MoveNext();
        }
        this.GJMDKNLPMBD.Clear();
        return;
    }

    public void InnerOnDestroy_DUNGEON_MAP()
    {
        var DStack_170 = this.LDCOGEFIAMP.GetEnumerator();
        var auStack_b8 = DStack_170;
        var uVar1 = auStack_b8.MoveNext();
        while (uVar1)
        {
            var auStack_108 = auStack_b8.Current;
            var auStack_1b8 = auStack_108.Value;
            auStack_1b8.mBlockTileList.Clear();
            uVar1 = uVar1 = auStack_b8.MoveNext();
        }
        this.LDCOGEFIAMP.Clear();
        return;
    }

    public void InnerOnDestroy_DUNGEON_PLACEMENT()
    {
        var local_90 = this.MMJLINNLMFC.GetEnumerator();
        var uVar2 = local_90.MoveNext();
        do
        {
            if (!uVar2)
            {
                this.MMJLINNLMFC.Clear();
                return;
            }
            var index = 0;
            while (true)
            {
                var local_b0 = local_90.Current;
                var this_01 = local_b0.Value.mCharacterPlacementList;
                var iVar1 = this_01.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                var local_240 = this_01[index];
                local_240.mNormalSkillLevelList.Clear();
                index = (index) + (1);
            }
            var local_b0_1 = local_90.Current;
            var this_02 = local_b0_1.Value.mCharacterPlacementList;
            this_02.Clear();
            uVar2 = local_90.MoveNext();
        } while (true);
    }

    public void InnerOnDestroy_DUNGEON_RANK_MISSION()
    {
        var local_70 = this.COPPFKAIABA.GetEnumerator();
        var uVar1 = local_70.MoveNext();
        while (uVar1)
        {
            var local_90 = local_70.Current;
            var this_00 = local_90.Value.mRankMissionInfoList;
            this_00.Clear();
            uVar1 = local_70.MoveNext();
        }
        this.COPPFKAIABA.Clear();
        return;
    }

    public void InnerOnDestroy_DUNGEON_ROUND()
    {
        this.COIPCJNHPKE.Clear();
        return;
    }

    public void InnerOnDestroy_DUNGEON_STAGE()
    {
        this.CBMFHOBBPGI.Clear();
        return;
    }

    public void InnerOnDestroy_DUNGEON_USER_PLACEMENT()
    {
        var local_70 = this.BFMBPMNEKGL.GetEnumerator();
        var uVar1 = local_70.MoveNext();
        while (uVar1)
        {
            var local_90 = local_70.Current;
            var this_00 = local_90.Value.mLocationInfoDictionary;
            this_00.Clear();
            uVar1 = local_70.MoveNext();
        }
        this.BFMBPMNEKGL.Clear();
        return;
    }

    public void InnerOnDestroy_DUNGEON_WAVE()
    {
        this.BNEDMFDMGGB.Clear();
        return;
    }

    public void InnerOnDestroy_EQUIPMENT_COSTUME_SKILL_RSC()
    {
        var local_60 = this.EEKFADCGCBI.GetEnumerator();
        var uVar1 = local_60.MoveNext();
        while (uVar1)
        {
            var local_80 = local_60.Current;
            var local_90 = local_80.Value;
            Inlined.FUN_01a26abc(ref local_90);
            uVar1 = local_60.MoveNext();
        }
        this.EEKFADCGCBI.Clear();
        return;
    }

    public void InnerOnDestroy_EQUIPMENT_COSTUME()
    {
        this.mEquipmentCostumeDictionary.Clear();
        return;
    }

    public void InnerOnDestroy_EQUIPMENT_GRADE()
    {
        this.OLPEENHGFBN.Clear();
        return;
    }

    public void InnerOnDestroy_EQUIPMENT_MAIN()
    {
        this.EGNLNNPMLDC.Clear();
        return;
    }

    public void InnerOnDestroy_EQUIPMENT_OPTION()
    {
        this.NMNOLKNOFBF.Clear();
        return;
    }

    public void InnerOnDestroy_EQUIPMENT_RELIC()
    {
        this.IHNJDKJNOCG.Clear();
        return;
    }

    public void InnerOnDestroy_EQUIPMENT_SET()
    {
        this.OLNONPEIJPM.Clear();
        return;
    }

    public void InnerOnDestroy_FRIENDSHIP()
    {
        this.FKODEKGDLCI.Clear();
        return;
    }

    public void InnerOnDestroy_FUNCTION_CONTROL()
    {
        this.CBODMJPCIHG.Clear();
        return;
    }

    public void InnerOnDestroy_GAME()
    {
        this.HJLJJLKDBJJ.Clear();
        return;
    }

    public void InnerOnDestroy_GUARDIAN_MISSION_REWARD()
    {
        this.JGIJNPHKJIO.Clear();
        return;
    }

    public void InnerOnDestroy_GUARDIAN_MISSION()
    {
        this.CLLPIFMECPA.Clear();
        return;
    }

    public void InnerOnDestroy_GUILD_ATTENDANCE()
    {
        this.CCMBIGLDABF.Clear();
        return;
    }

    public void InnerOnDestroy_GUILD_BATTLE_PVP()
    {
        this.FNPFHEPHCPD.Clear();
        return;
    }

    public void InnerOnDestroy_GUILD_BATTLE_SLOT()
    {
        this.PDNEIMGGDMA.Clear();
        return;
    }

    public void InnerOnDestroy_GUILD_BATTLE()
    {
        this.MMMJFGKFPPI.Clear();
        return;
    }

    public void InnerOnDestroy_GUILD_SCORE_BONUS()
    {
        this.DAKFFLCFKBK.Clear();
        return;
    }

    public void InnerOnDestroy_GUILDBATTLE_REWARD()
    {
        this.MALLCLJOCOJ.Clear();
        return;
    }

    public void InnerOnDestroy_HELP()
    {
        this.GJMFBGLICOL.Clear();
        return;
    }

    public void InnerOnDestroy_ITEM_BOOST()
    {
        this.JKCJABBBNIF.Clear();
        return;
    }

    public void InnerOnDestroy_ITEM_LVUP_MATERIAL()
    {
        this.GEFMBGFIFIN.Clear();
        return;
    }

    public void InnerOnDestroy_ITEM()
    {
        this.FBMBIEOKOKO.Clear();
        return;
    }

    public void InnerOnDestroy_LETTER_COLLECTALL()
    {
        this.OGFCGMPAPEJ.Clear();
        return;
    }

    public void InnerOnDestroy_LEVELUP_PACKAGE()
    {
        this.ICAGIOFFKCC.Clear();
        return;
    }

    public void InnerOnDestroy_LOGIN_REWARD()
    {
        this.DDNPKOLJKFD.Clear();
        return;
    }

    public void InnerOnDestroy_MAGIC_SHOP_UNLOCKPRICE()
    {
        this.OKPNOCHPELI.Clear();
        return;
    }

    public void InnerOnDestroy_MANUFACTURING()
    {
        this.AEHDOCPLKEJ.Clear();
        return;
    }

    public void InnerOnDestroy_NEXUS_LEVEL()
    {
        this.HHFJOCMJEJB.Clear();
        return;
    }

    public void InnerOnDestroy_NEXUS_UPGRADE()
    {
        this.JLLKOHFLHIG.Clear();
        return;
    }

    public void InnerOnDestroy_NOTICE_REWARD()
    {
        this.IPMACLJNBNB.Clear();
        return;
    }

    public void InnerOnDestroy_OBJECT_BUFF()
    {
        this.DMOMBCAOLGL.Clear();
        return;
    }

    public void InnerOnDestroy_PROHIBITWORD_NAME()
    {
        this.KGLBJBHMIOM.Clear();
        return;
    }

    public void InnerOnDestroy_PROHIBITWORD_RECEIVE()
    {
        this.PHJPKLKDENG.Clear();
        return;
    }

    public void InnerOnDestroy_PROHIBITWORD_SEND()
    {
        this.IMIPCCINAJB.Clear();
        return;
    }

    public void InnerOnDestroy_PVP_DAILY_REWARD()
    {
        this.PCODEKCCBEB.Clear();
        return;
    }

    public void InnerOnDestroy_PVP_GRADE()
    {
        this.GKPFLDDMJJF.Clear();
        return;
    }

    public void InnerOnDestroy_PVP_REWARD()
    {
        this.DBOJPIDIMNA.Clear();
        return;
    }

    public void InnerOnDestroy_QUEST_ACHIEVEMENT_SUBJECT()
    {
        this.EAFGMIFIJJP.Clear();
        return;
    }

    public void InnerOnDestroy_QUEST_ACHIEVEMENT()
    {
        this.AANJGHPPAAL.Clear();
        return;
    }

    public void InnerOnDestroy_QUEST_LIMITED()
    {
        this.DHEGLHPLGOB.Clear();
        return;
    }

    public void InnerOnDestroy_QUEST_MAIN()
    {
        this.EGPEJLJDLCI.Clear();
        return;
    }

    public void InnerOnDestroy_RANDOM_BOX()
    {
        this.mBoxInfoDic.Clear();
        return;
    }

    public void InnerOnDestroy_REGULAR_SCHEDULE()
    {
        this.AHENGMNBLIG.Clear();
        return;
    }

    public void InnerOnDestroy_REWARD()
    {
        this.KHIAINPBEEP.Clear();
        return;
    }

    public void InnerOnDestroy_SCENARIO_RSC()
    {
        this.HACDJCIBMGB.Clear();
        return;
    }

    public void InnerOnDestroy_SCENARIO_SCLASS_REWARD()
    {
        this.JPHGGCOPMFN.Clear();
        return;
    }

    public void InnerOnDestroy_SCENARIO()
    {
        this.DDNPKOLJKFD.Clear();
        return;
    }

    public void InnerOnDestroy_SHOP()
    {
        this.BNOHKHBEBEI.Clear();
        return;
    }

    public void InnerOnDestroy_SOUND()
    {
        this.JOCPLLLPCBI.Clear();
        return;
    }

    public void InnerOnDestroy_SPECIAL_MISSION()
    {
        this.CGAODGNIEKF.Clear();
        return;
    }

    public void InnerOnDestroy_SUDDEN_DEATH()
    {
        this.KKBKBGFEMOL.Clear();
        return;
    }

    public void InnerOnDestroy_SUMMON()
    {
        this.DFGAGHCLFJP.Clear();
        return;
    }

    public void InnerOnDestroy_TRAINING_MISSION()
    {
        this.PODCKFOCBDD.Clear();
        return;
    }

    public void InnerOnDestroy_ULTIMATE_TRANSCENDENCE()
    {
        this.AJMNGHANAEC.Clear();
        return;
    }

    public void InnerOnDestroy_UPDATE_NOTICE()
    {
        this.MMEONMLHGCG.Clear();
        return;
    }

    public void InnerOnDestroy_USER_LEVEL()
    {
        this.LMCOJOGDICK.Clear();
        return;
    }

    public void InnerOnDestroy_VOICE_CONTROL()
    {
        this.POACPKFHKEI.Clear();
        return;
    }

    public void InnerOnDestroy_WAVE_REWARD()
    {
        this.NIIDIDPPHGP.Clear();
        return;
    }

    public void InnerOnDestroy_WORLDBOSS_ATTACK()
    {
        this.HCPPFOKCELC.Clear();
        return;
    }

    public void InnerOnDestroy_WORLDBOSS_GRADE()
    {
        this.AIIJKALEINJ.Clear();
        return;
    }

    public void InnerOnDestroy_WORLDBOSS_RANK()
    {
        this.AKHDGCCEAHF.Clear();
        return;
    }

    public void InnerOnDestroy_WORLDBOSS()
    {
        this.MCOKIKMBDEA.Clear();
        return;
    }

    public List<ShopStr> GetShopTable_1(GameDefine.Shop_Type OMFLOJFMKNO)
    {
        List<ShopStr> pLVar2;

        var type = OMFLOJFMKNO;
        if ((OMFLOJFMKNO) != (GameDefine.Shop_Type.Event))
        {
            if ((OMFLOJFMKNO) != (GameDefine.Shop_Type.EventPermanent))
            {
                pLVar2 = this.BNOHKHBEBEI;
                pLVar2 = pLVar2.FindAll((LGMPNDOONNL) =>
                {
                    bool bVar1;
                    ShopStr GStack_220;

                    if ((LGMPNDOONNL.mShopType) == (type))
                    {
                        var auStack_120 = LGMPNDOONNL;
                        GStack_220 = auStack_120;
                        bVar1 = this.IsDisplay(GStack_220);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                });
                return pLVar2;
            }
        }
        pLVar2 = this.BNOHKHBEBEI;
        pLVar2 = pLVar2.FindAll((LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mShopType) == (type);
        });
        return pLVar2;
    }

    public bool IsDisplay(ShopStr PHCIOFDAIAM)
    {
        ShopStr pGVar1;
        int iVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        UserInfo pUVar7;
        string pSVar8;
        DateTime DVar9;
        TimeSpan TVar10;
        TableManager this_02;
        List<int> this_03;
        string pSVar12;
        double dVar13;

        var aGStack_150 = PHCIOFDAIAM;
        pGVar1 = aGStack_150;
        var info = pGVar1;
        this_03 = this.ELCEFCODIOJ;
        bVar3 = this_03.Exists((LGMPNDOONNL) => info.mId == LGMPNDOONNL);
        if (!(bVar3))
        {
            iVar2 = info.mCostume;
            if ((iVar2) != (0))
            {
                var aGStack_150_1 = this.GetEquipmentCostumeTable(iVar2);
                bVar3 = this.CheckBlockedChar(aGStack_150_1.mCharGroup);
                if (bVar3)
                {
                    return false;
                }
            }
            if ((info.mDisplayCondition) < (1))
            {
                pSVar12 = info.mDisplayStartTime;
                bVar3 = pSVar12.Equals(String.Empty);
                if (!(bVar3))
                {
                    pSVar12 = info.mDisplayStartTime;
                    pSVar8 = pSVar12.Substring(0, 4);
                    iVar4 = int.Parse(pSVar8);
                    pSVar8 = pSVar12.Substring(4, 2);
                    iVar5 = int.Parse(pSVar8);
                    pSVar12 = pSVar12.Substring(6, 2);
                    iVar6 = int.Parse(pSVar12);
                    var aGStack_150_2 = new DateTime();
                    Inlined.FUN_013a39e8(ref aGStack_150_2, iVar4, iVar5, iVar6);
                    DVar9 = ServerTimeInfo.GetServerCurrentTime(true);
                    TVar10 = aGStack_150_2 - DVar9;
                    bVar3 = TVar10 > TimeSpan.Zero;
                    if (bVar3)
                    {
                        return false;
                    }
                }
                pSVar12 = info.mDisplayEndTime;
                bVar3 = pSVar12.Equals(String.Empty);
                if (bVar3)
                {
                    if ((info.mShopType) == Shop_Type.Levelup)
                    {
                        pUVar7 = UserInfo.Instance;
                        var aGStack_150_3 = pUVar7.GetShopObj(pGVar1.mId);
                        iVar2 = aGStack_150_3.mId;
                        if ((0) < (aGStack_150_3.mId))
                        {
                            this_02 = TableManager.Instance;
                            bVar3 = this_02.CompleteLevelupPackage(iVar2);
                            return !(bVar3);
                        }
                    }
                }
                else
                {
                    pSVar12 = info.mDisplayEndTime;
                    pSVar8 = pSVar12.Substring(0, 4);
                    iVar4 = int.Parse(pSVar8);
                    pSVar8 = pSVar12.Substring(4, 2);
                    iVar5 = int.Parse(pSVar8);
                    pSVar12 = pSVar12.Substring(6, 2);
                    iVar6 = int.Parse(pSVar12);
                    var aGStack_150_2 = new DateTime();
                    Inlined.FUN_013a39e8(ref aGStack_150_2, iVar4, iVar5, iVar6);
                    DVar9 = ServerTimeInfo.GetServerCurrentTime(true);
                    TVar10 = aGStack_150_2 - DVar9;
                    bVar3 = TVar10 > TimeSpan.Zero;
                    if (!(bVar3))
                    {
                        return false;
                    }
                }
                return true;
            }
            pUVar7 = UserInfo.Instance;
            var aGStack_150_4 = pUVar7.GetShopObj(pGVar1.mId);
            if ((aGStack_150_4.mId) == (pGVar1.mId))
            {
                var TStack_48 = ServerTimeInfo.GetRemainTime(aGStack_150_4.mDisplayEndtime);
                if ((info.mDisplayTime) == (0))
                {
                    return true;
                }
                dVar13 = TStack_48.Ticks;
                if ((0.0) < (dVar13))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool CheckBlockedChar(int PLBNEMIOIHO)
    {
        bool bVar1;
        List<CharacterTableStr> this_00;
        bool uVar2;

        this_00 = new();
        if ((this.mCharacterTableDictionary) != (null))
        {
            var DStack_2b0 = this.mCharacterTableDictionary.GetEnumerator();
            var auStack_118 = DStack_2b0;
            uVar2 = auStack_118.MoveNext();
            do
            {
                if (!uVar2)
                {
                    return false;
                }
                var auStack_1d8 = auStack_118.Current;
                var auStack_368 = auStack_1d8.Value;
                if ((auStack_368.mCharacterGroupUID) == (PLBNEMIOIHO))
                {
                    auStack_1d8 = auStack_118.Current;
                    auStack_368 = auStack_1d8.Value;
                    bVar1 = this.IsBlockedHideCharInCollection(auStack_368.mID);
                    if (bVar1)
                    {
                        return true;
                    }
                }
                uVar2 = auStack_118.MoveNext();
            } while (true);
        }
        return false;
    }

    public bool CompleteLevelupPackage(int EJKBEAJPKCJ)
    {
        int iVar1;
        int iVar2;
        UserInfo this_02;
        List<LevelupPackageObj> this_03;
        List<LevelupPackageStr> pLVar3;

        var shopId = EJKBEAJPKCJ;
        pLVar3 = this.ICAGIOFFKCC;
        pLVar3 = pLVar3.FindAll((LGMPNDOONNL) => shopId == LGMPNDOONNL.mShopId);
        iVar1 = pLVar3.Count;
        this_02 = UserInfo.Instance;
        this_03 = this_02.GetLevelupPackageList(shopId);
        iVar2 = this_03.Count;
        return (iVar1) == (iVar2);
    }

    public bool IsBlockedHideCharInCollection(int EEMBMICGNJJ)
    {
        bool bVar1;
        List<int> this_02;

        var charId = EEMBMICGNJJ;
        this_02 = this.JMHODOPLLGN;
        bVar1 = this_02.Exists((LGMPNDOONNL) => LGMPNDOONNL == charId);
        return bVar1;
    }

    public bool IsBlockedFunctionControlIntString(string NBFKAKBLABM, string JKNNAABKNEJ)
    {
        bool bVar1;
        FunctionControlStr GStack_58;

        bVar1 = this.IsBlockedFunctionControl(NBFKAKBLABM);
        if (bVar1)
        {
            GStack_58 = this.CBODMJPCIHG[NBFKAKBLABM];
            if ((GStack_58.mListControlString) != (null))
            {
                GStack_58 = this.CBODMJPCIHG[NBFKAKBLABM];
                bVar1 = GStack_58.mListControlString.Contains(JKNNAABKNEJ);
                if (bVar1)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public string GetFindNewPatchDesId()
    {
        bool bVar1;
        int iVar2;
        List<UpdateNoticeObj> pLVar5;
        UpdateNoticeObj GStack_70;

        iVar2 = LocalPlayerData.GetInt(LocalPlayerData.Type.UPDATE_IDX);
        var savedIdx = iVar2;
        pLVar5 = this.MMEONMLHGCG;
        bVar1 = pLVar5.Exists((LGMPNDOONNL) => savedIdx < LGMPNDOONNL.mId);
        if (bVar1)
        {
            pLVar5 = this.MMEONMLHGCG;
            pLVar5 = pLVar5.FindAll((LGMPNDOONNL) => savedIdx < LGMPNDOONNL.mId);
            iVar2 = pLVar5.Count;
            pLVar5 = this.MMEONMLHGCG;
            if ((iVar2) < (2))
            {
                GStack_70 = pLVar5.Find((LGMPNDOONNL) => savedIdx < LGMPNDOONNL.mId);
            }
            else
            {
                pLVar5 = pLVar5.FindAll((LGMPNDOONNL) => savedIdx < LGMPNDOONNL.mId);
                pLVar5.Sort((AMOPNDFJNNK, IAPKMNEACKA) =>
                {
                    int iVar1;
                    bool uVar2;

                    uVar2 = Inlined.FUN_024e61bc(AMOPNDFJNNK.mId, IAPKMNEACKA.mId);
                    if (!uVar2)
                    {
                        iVar1 = Inlined.FUN_024e6118(IAPKMNEACKA.mId, AMOPNDFJNNK.mId);
                        iVar1 = -(iVar1);
                    }
                    else
                    {
                        iVar1 = 0;
                    }
                    return iVar1;
                });
                iVar2 = pLVar5.Count;
                GStack_70 = pLVar5[(iVar2) + (-(1))];
            }
        }
        else
        {
            iVar2 = savedIdx;
            LogClass.DebugLog("there is no Pathch idx : {0}", (LogClass.EDEBUG_CATEGORY)iVar2, 0, null);
            GStack_70.mDescriptionID = String.Empty;
        }
        return GStack_70.mDescriptionID;
    }

    public LobbyIconOrder GetIconValues(string NBABEGECFDE)
    {
        bool bVar2;
        string value;
        object pOVar4;
        LobbyIconOrder.eLobbyIconOrder key;

        value = NBABEGECFDE.ToUpper();
        bVar2 = Enum.IsDefined(typeof(LobbyIconOrder.eLobbyIconOrder), value);
        if (bVar2)
        {
            pOVar4 = Enum.Parse(typeof(LobbyIconOrder.eLobbyIconOrder), value);
            key = (LobbyIconOrder.eLobbyIconOrder) pOVar4;
            bVar2 = this.MDGBAMHGHIL.ContainsKey(key);
            if (bVar2)
            {
                return this.MDGBAMHGHIL[key];
            }
        }
        else
        {
            key = eLobbyIconOrder.BTN_NONE;
        }
        Inlined.FUN_01b272ec(out var result, false, 999999999, (int)key, false);
        return result;
    }

    public GameDefine.ChapterIndex GetStartChapterIndex(GameDefine.ChapterGroup HKOKDPMCGKH)
    {
        bool bVar1;

        bVar1 = this.FNNGOBCHMHC.ContainsKey(HKOKDPMCGKH);
        if (!(bVar1))
        {
            return GameDefine.ChapterIndex.Chapter1;
        }
        var IVar2 = this.FNNGOBCHMHC[HKOKDPMCGKH];
        return IVar2;
    }

    public bool IsNewApp()
    {
        bool bVar1;
        int iVar2;
        List<UpdateNoticeObj> this_02;

        iVar2 = LocalPlayerData.GetInt(LocalPlayerData.Type.UPDATE_IDX);
        var savedIdx = iVar2;
        if ((iVar2) == (0))
        {
            return true;
        }
        this_02 = this.MMEONMLHGCG;
        bVar1 = this_02.Exists((LGMPNDOONNL) => savedIdx < LGMPNDOONNL.mId);
        return bVar1;
    }

    public GameDefine.ChapterIndex GetEndChapterIndex(GameDefine.ChapterGroup HKOKDPMCGKH)
    {
        bool bVar1;

        bVar1 = this.KHDAJIKLJGB.ContainsKey(HKOKDPMCGKH);
        if (!(bVar1))
        {
            return GameDefine.ChapterIndex.Chapter1;
        }
        return this.KHDAJIKLJGB[HKOKDPMCGKH];
    }

    public List<LoginRewardStr> GetLoginRewardList()
    {
        return this.FNKGMMBIGPA;
    }

    public int GetUpdateIdxByDesId(string OEFKFMBJIHA)
    {
        int iVar1;
        List<UpdateNoticeObj> pLVar4;
        UpdateNoticeObj GStack_60;

        var desId = OEFKFMBJIHA;
        pLVar4 = this.MMEONMLHGCG;
        pLVar4 = pLVar4.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mDescriptionID == desId);
        iVar1 = pLVar4.Count;
        if ((iVar1) < (2))
        {
            pLVar4 = this.MMEONMLHGCG;
            GStack_60 = pLVar4.Find((LGMPNDOONNL) => LGMPNDOONNL.mDescriptionID == desId);
        }
        else
        {
            pLVar4.Sort((UpdateNoticeObj AMOPNDFJNNK, UpdateNoticeObj IAPKMNEACKA) =>
            {
                int iVar1;
                bool uVar2;

                uVar2 = Inlined.FUN_024e61bc(AMOPNDFJNNK.mId, IAPKMNEACKA.mId);
                if (!uVar2)
                {
                    iVar1 = Inlined.FUN_024e6118(IAPKMNEACKA.mId, AMOPNDFJNNK.mId);
                    iVar1 = -(iVar1);
                }
                else
                {
                    iVar1 = 0;
                }
                return iVar1;
            });
            iVar1 = pLVar4.Count;
            GStack_60 = pLVar4[(iVar1) + (-(1))];
        }
        return GStack_60.mId;
    }

    public DisplayProductStr GetLobbygoods()
    {
        int iVar1;
        int iVar2;
        List<DisplayProductStr> pLVar3;
        DisplayProductStr GStack_80;

        iVar1 = LocalPlayerData.GetInt(LocalPlayerData.Type.LOBBY_SHOP_POPUP_ORDER);
        var showOrder = iVar1;
        pLVar3 = this.GetUnSortedDisplayProductList();
        pLVar3 = pLVar3.FindAll((LGMPNDOONNL) => 0 < LGMPNDOONNL.mLobbyOrder);
        pLVar3.Sort((DisplayProductStr OAOFHECPFFP, DisplayProductStr MMPNOKBLHED) => Inlined.FUN_024e6118(OAOFHECPFFP.mLobbyOrder, MMPNOKBLHED.mLobbyOrder));
        iVar1 = pLVar3.FindIndex((LGMPNDOONNL) =>
        {
            if (((0) < (LGMPNDOONNL.mLobbyOrder)) && ((showOrder) <= (LGMPNDOONNL.mLobbyOrder)))
            {
                return (LGMPNDOONNL.mType) == (1);
            }
            return false;
        });
        if ((iVar1) < (0))
        {
            LocalPlayerData.SetData_3(LocalPlayerData.Type.LOBBY_SHOP_POPUP_ORDER, 0);
            return new();
        }
        else
        {
            GStack_80 = pLVar3[iVar1];
            var nextOrder = (GStack_80.mLobbyOrder) + (1);
            iVar2 = pLVar3.FindIndex((LGMPNDOONNL) => nextOrder <= LGMPNDOONNL.mLobbyOrder);
            if ((iVar2) < (0))
            {
                iVar2 = 0;
            }
            else
            {
                iVar2 = nextOrder;
            }
            LocalPlayerData.SetData_3(LocalPlayerData.Type.LOBBY_SHOP_POPUP_ORDER, iVar2);
            return pLVar3[iVar1];
        }
    }

    public List<ShopStr> GetShopDisplayTable(GameDefine.Shop_Type OMFLOJFMKNO, GameDefine.Shop_Tab_Tmp HOIKKBKLGCF)
    {
        Shop_Tab_Tmp iVar1;
        List<ShopStr> pLVar3;

        var tab = HOIKKBKLGCF;
        var type = OMFLOJFMKNO;
        if ((OMFLOJFMKNO) == (GameDefine.Shop_Type.Normal))
        {
            iVar1 = tab;
            if ((iVar1) != (Shop_Tab_Tmp.Item))
            {
                if ((iVar1) != (Shop_Tab_Tmp.Cat_Hot))
                {
                    pLVar3 = this.BNOHKHBEBEI;
                    pLVar3 = pLVar3.FindAll((LGMPNDOONNL) =>
                    {
                        bool bVar1;
                        ShopStr GStack_220;

                        if (((LGMPNDOONNL.mShopType) == (type)) && ((LGMPNDOONNL.mShopTabTmp) == ((int)tab)))
                        {
                            var auStack_120 = LGMPNDOONNL;
                            GStack_220 = auStack_120;
                            bVar1 = this.IsDisplay(GStack_220);
                        }
                        else
                        {
                            bVar1 = false;
                        }
                        return bVar1;
                    });
                    return pLVar3;
                }
            }
            pLVar3 = this.BNOHKHBEBEI;
            pLVar3 = pLVar3.FindAll((LGMPNDOONNL) =>
            {
                bool bVar1;
                ShopStr GStack_220;

                if (((LGMPNDOONNL.mShopType) == (type)) && ((0) < (LGMPNDOONNL.mHotItemOrder)))
                {
                    var auStack_120 = LGMPNDOONNL;
                    GStack_220 = auStack_120;
                    bVar1 = this.IsDisplay(GStack_220);
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            });
            return pLVar3;
        }
        else
        {
            pLVar3 = this.BNOHKHBEBEI;
            pLVar3 = pLVar3.FindAll((LGMPNDOONNL) =>
            {
                bool bVar1;
                ShopStr GStack_220;

                if (((LGMPNDOONNL.mShopType) == (type)) && ((LGMPNDOONNL.mShopTabTmp) == ((int)tab)))
                {
                    var auStack_120 = LGMPNDOONNL;
                    GStack_220 = auStack_120;
                    bVar1 = this.IsDisplay(GStack_220);
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            });
            return pLVar3;
        }
    }

    public GuardianMissionRewardStr GetGuardianMissionReward(int DACPJPKFMAG)
    {
        List<GuardianMissionRewardStr> this_02;

        var id = DACPJPKFMAG;
        this_02 = this.JGIJNPHKJIO;
        return this_02.Find((LGMPNDOONNL) => LGMPNDOONNL.mID == id);
    }

    public PackageStr GetPackageTable(int JCCKOJJLIHL)
    {
        bool bVar1;
        PackageStr GVar2;

        bVar1 = this.PGFIPGFNBEE.ContainsKey(JCCKOJJLIHL);
        if (bVar1)
        {
            return this.PGFIPGFNBEE[JCCKOJJLIHL];
        }
        else
        {
            return new();
        }
    }

    public List<DisplayProductStr> GetSortedDisplayProductList_2(int IFCJKGHCNEB, int OMFLOJFMKNO)
    {
        int index;
        List<DisplayProductStr> pLVar1;
        DisplayProductStr GStack_a0;
        DisplayProductStr GStack_60;

        var type = OMFLOJFMKNO;
        var firstDisplayID = IFCJKGHCNEB;
        pLVar1 = this.GetSortedDisplayProductList();
        pLVar1 = pLVar1.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mType == type);
        if ((0) < (firstDisplayID))
        {
            index = pLVar1.FindIndex((LGMPNDOONNL) => LGMPNDOONNL.mId == firstDisplayID);
            if ((0) < (index))
            {
                GStack_a0 = pLVar1[index];
                var uStack_80 = GStack_a0;
                pLVar1.RemoveAt(index);
                GStack_60 = uStack_80;
                pLVar1.Insert(0, GStack_60);
            }
        }
        return pLVar1;
    }

    public PackageRscStr GetPackageRscTable(int JCCKOJJLIHL)
    {
        this.DODNAAFEBJL.ContainsKey(JCCKOJJLIHL);
        return this.DODNAAFEBJL[JCCKOJJLIHL];
    }

    public List<DisplayProductStr> GetSortedDisplayProductList()
    {
        List<DisplayProductStr> this_00;

        this_00 = this.GetUnSortedDisplayProductList();
        this_00.Sort((DisplayProductStr PNMFAPOKHCN, DisplayProductStr PEODPIBBAEK) =>
        {
            if ((PEODPIBBAEK.mOrder) <= (PNMFAPOKHCN.mOrder))
            {
                if ((PEODPIBBAEK.mOrder) < (PNMFAPOKHCN.mOrder))
                {
                    return 1;
                }
                if ((PEODPIBBAEK.mId) <= (PNMFAPOKHCN.mId))
                {
                    return (PEODPIBBAEK.mId) < (PNMFAPOKHCN.mId) ? 1 : 0;
                }
            }
            return -(1);
        });
        return this_00;
    }

    public List<SpecialMissionStr> GetSpecialMissionTable(int DACPJPKFMAG)
    {
        List<SpecialMissionStr> pLVar1;
       
        var id = DACPJPKFMAG;
        pLVar1 = this.CGAODGNIEKF;
        pLVar1 = pLVar1.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == id);
        return pLVar1;
    }

    public int GetTrainingMissionRewardCount()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int index;
        QuestAchievementObj GStack_c0;
        TrainingMissionStr local_98;

        index = 0;
        iVar3 = 0;
        while (true)
        {
            iVar2 = this.PODCKFOCBDD.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            local_98 = this.PODCKFOCBDD[index];
            iVar2 = local_98.mId;
            GStack_c0 = Quest.Manager.Get_1(WorkType.TrainingMission, iVar2);
            iVar1 = GStack_c0.mCondition_Value;
            if ((GStack_c0.mReward_ID) == (0))
            {
                local_98 = this.PODCKFOCBDD[index];
                if ((local_98.mConditionValue) <= (iVar1))
                {
                    iVar3 = (iVar3) + (1);
                }
            }
            index = (index) + (1);
        }
        return iVar3;
    }

    public Scenario_SClass_Reward GetScenarioSClassReward(ComplexType LNIJFEPBLEF)
    {
        List<Scenario_SClass_Reward> this_02;
        
        var complex = LNIJFEPBLEF;
        this_02 = this.JPHGGCOPMFN;
        return this_02.Find((LGMPNDOONNL) => (ComplexType)LGMPNDOONNL.mDifficulty == complex);
    }

    public QuestAchievementSubjectStr GetQuestArchievementSubject(int DACPJPKFMAG)
    {
        int iVar1;
        int index;
        QuestAchievementSubjectStr GStack_68;

        index = 0;
        while (true)
        {
            iVar1 = this.EAFGMIFIJJP.Count;
            if ((iVar1) <= (index))
            {
                return new();
            }
            GStack_68 = this.EAFGMIFIJJP[index];
            if ((GStack_68.mID) == (DACPJPKFMAG))
            {
                break;
            }
            index = (index) + (1);
        }
        if ((this.EAFGMIFIJJP) != (null))
        {
            return this.EAFGMIFIJJP[index];
        }
        return new();
    }

    public SeasonalScheduleTable GetSeasonalScheduleByStartDay(int JCCKOJJLIHL, System.DayOfWeek NDHDPAFBIAI)
    {
        bool bVar1;
        Dictionary<int, SeasonalScheduleTable> this_00;
        bool uVar2;
        Dictionary<int, Dictionary<int, SeasonalScheduleTable>> LKOBEGMOCCD;

        bVar1 = this.CFCCDMKONPB.ContainsKey(JCCKOJJLIHL);
        if (bVar1)
        {
            LKOBEGMOCCD = this.CFCCDMKONPB;
            this_00 = LKOBEGMOCCD[JCCKOJJLIHL];
            var local_170 = this_00.GetEnumerator();
            var auStack_b0 = local_170;
            do
            {
                uVar2 = auStack_b0.MoveNext();
                if (!uVar2)
                {
                    return new();
                }
                var local_170_1 = auStack_b0.Current;
                var local_120_1 = local_170_1;
                var local_1a0 = local_120_1.Value;
                var local_e0 = local_1a0;
                var local_1a4 = NDHDPAFBIAI;
                uVar2 = local_e0.mSeason_start_day.Equals(local_1a4);
            } while (!uVar2);
            var local_170_2 = auStack_b0.Current;
            var local_120 = local_170_2;
            return local_120.Value;
        }
        return new();
    }

    public List<DimensionShiftTableDataStr> GetDimensionShiftTableInfo_1(int ALDBJDMLJFN)
    {
        bool bVar1;
        List<DimensionShiftTableDataStr> pLVar2;

        bVar1 = this.EKCAGOHJHBP.ContainsKey(ALDBJDMLJFN);
        if (bVar1)
        {
            pLVar2 = this.EKCAGOHJHBP[ALDBJDMLJFN];
        }
        else
        {
            pLVar2 = null;
        }
        return pLVar2;
    }

    public List<CombinationCharListTableDataStr> GetCombinationCharListTableInfo_1(int ALDBJDMLJFN)
    {
        bool bVar1;
        List<CombinationCharListTableDataStr> pLVar2;

        bVar1 = this.GNGANGNKLDP.ContainsKey(ALDBJDMLJFN);
        if (bVar1)
        {
            pLVar2 = this.GNGANGNKLDP[ALDBJDMLJFN];
        }
        else
        {
            pLVar2 = null;
        }
        return pLVar2;
    }

    public Dictionary<int, List<GameDefine.DimensionShiftTableDataStr>> GetDimensionShiftTableInfo()
    {
        return this.EKCAGOHJHBP;
    }

    public List<DefaultLegendaryListStr> GetDefaultLegendaryListEventStrList()
    {
        return this.OGBIANOPNHJ;
    }

    public Dictionary<int, HelpStr> GetHelpDictionary()
    {
        return this.GJMFBGLICOL;
    }

    public bool IsProhibitWordName(string NNAHIDHNOAG)
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        GameInfo this_01;
        string pSVar3;
        object pOVar4;
        SystemLanguage pSVar5;
        int iVar6;
        ProhibitWordStr GVar7;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("609001");
        if (bVar1)
        {
            iVar6 = 0;
            while (true)
            {
                iVar2 = this.KGLBJBHMIOM.Count;
                if ((iVar2) <= (iVar6))
                {
                    return false;
                }
                GVar7 = this.KGLBJBHMIOM[iVar6];
                if ((NNAHIDHNOAG) == (null))
                {
                    break;
                }
                iVar2 = NNAHIDHNOAG.IndexOf(GVar7.mText, StringComparison.OrdinalIgnoreCase);
                iVar6 = (iVar6) + (1);
                if ((-(1)) < (iVar2))
                {
                    return true;
                }
            }
        }
        this_01 = GameInfo.Instance;
        pSVar3 = this_01.CurrentLanguage;
        pOVar4 = Enum.Parse(typeof(SystemLanguage), pSVar3);
        pSVar5 = (SystemLanguage)pOVar4;
        pSVar3 = UtilityClass.GetSystemLanguage_To_ISO639Code(pSVar5);
        iVar6 = 0;
        do
        {
            iVar2 = this.KGLBJBHMIOM.Count;
            if ((iVar2) <= (iVar6))
            {
                return false;
            }
            GVar7 = this.KGLBJBHMIOM[iVar6];
            iVar2 = NNAHIDHNOAG.IndexOf(GVar7.mText, StringComparison.OrdinalIgnoreCase);
            if ((-(1)) < (iVar2))
            {
                GVar7 = this.KGLBJBHMIOM[iVar6];
                bVar1 = GVar7.mLanguage.Equals(pSVar3);
                if (bVar1)
                {
                    return true;
                }
                GVar7 = this.KGLBJBHMIOM[iVar6];
                bVar1 = GVar7.mLanguage.Equals("ALL");
                if (bVar1)
                {
                    return true;
                }
            }
            iVar6 = (iVar6) + (1);
        } while (true);
    }

    public bool IsBlockedEventSummon(int IMEAMOALBLN)
    {
        bool bVar1;
        List<int> this_02;

        var summonId = IMEAMOALBLN;
        this_02 = this.FENCGHJBPKG;
        bVar1 = this_02.Exists((LGMPNDOONNL) => summonId == LGMPNDOONNL);
        return bVar1;
    }

    public CommonRscStr GetCommonRscInfoByKey(string LHMIFGOPIPP)
    {
        int key;
        Dictionary<int, CommonRscStr> this_00;
        this_00 = this.KNEBPFLHHMC;
        key = this.GetCommonRscUID(LHMIFGOPIPP);
        return this_00[key];
    }

    public List<CharacterTableStr> GetLegendCharacterTableListByGroupId(int PLBNEMIOIHO, int AEPLIAGOBHF, bool IKCNPOINBFH)
    {
        bool bVar1;
        List<CharacterTableStr> this_00;
        bool uVar2;

        this_00 = new();
        var DStack_388 = this.mCharacterTableDictionary.GetEnumerator();
        var auStack_1f0 = DStack_388;
        uVar2 = auStack_1f0.MoveNext();
        do
        {
            if (!uVar2)
            {
                return this_00;
            }
            var auStack_2b0 = auStack_1f0.Current;
            var GStack_118 = auStack_2b0.Value;
            if ((GStack_118.mCharacterGroupUID) == (PLBNEMIOIHO))
            {
                auStack_2b0 = auStack_1f0.Current;
                GStack_118 = auStack_2b0.Value;
                if ((0) < (GStack_118.mLegendType))
                {
                    auStack_2b0 = auStack_1f0.Current;
                    GStack_118 = auStack_2b0.Value;
                    if ((GStack_118.mGrade) == (AEPLIAGOBHF))
                    {
                        auStack_2b0 = auStack_1f0.Current;
                        GStack_118 = auStack_2b0.Value;
                        if (((GStack_118.mIsAwaken) != (false)) == (IKCNPOINBFH))
                        {
                            auStack_2b0 = auStack_1f0.Current;
                            GStack_118 = auStack_2b0.Value;
                            bVar1 = this.IsBlockedHideCharInCollection(GStack_118.mID);
                            if (!(bVar1))
                            {
                                auStack_2b0 = auStack_1f0.Current;
                                GStack_118 = auStack_2b0.Value;
                                if (GStack_118.mHideColliection != 1 || EditorGameOption.IsAbiMode || Application.isEditor)
                                {
                                    auStack_2b0 = auStack_1f0.Current;
                                    var auStack_440 = auStack_2b0.Value;
                                    GStack_118 = auStack_440;
                                    this_00.Add(GStack_118);
                                }
                            }
                        }
                    }
                }
            }
            uVar2 = auStack_1f0.MoveNext();
        } while (true);
    }

    public TutorialTableStr GetTutorialInfo(int LCGDOCKGKMG)
    {
        bool bVar1;
        string message;
        List<TutorialTableStr> pLVar3;

        var idx = LCGDOCKGKMG;
        pLVar3 = this.BLDLCGGNDIO;
        bVar1 = pLVar3.Exists((LGMPNDOONNL) => LGMPNDOONNL.mID == idx);
        if (!(bVar1))
        {
            bVar1 = EditorGameOption.IsValidTutorial;
            if (bVar1)
            {
                message = "no tutorial data";
            }
            else
            {
                message = UtilityClass.StrFormat("EditorGameOption.IsValidTutorial {0}", EditorGameOption.IsValidTutorial);
            }
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return new();
        }
        pLVar3 = this.BLDLCGGNDIO;
        return pLVar3.Find((LGMPNDOONNL) => LGMPNDOONNL.mID == idx);
    }

    public bool IsCollectAllMail(EGAME_GOODS_TYPE OMFLOJFMKNO, int DACPJPKFMAG)
    {
        bool bVar1;
        LetterCollectAllStr key;

        key = new()
        {
            mId = 0,
            mType = OMFLOJFMKNO
        };
        if ((OMFLOJFMKNO != EGAME_GOODS_TYPE.ITEM) || ((DACPJPKFMAG) != (0x1389)))
        {
            bVar1 = this.OGFCGMPAPEJ.ContainsKey(key);
            if (!(bVar1))
            {
                bVar1 = this.OGFCGMPAPEJ.ContainsKey(new() { mId = DACPJPKFMAG, mType = OMFLOJFMKNO });
                return bVar1;
            }
        }
        return true;
    }

    public List<DisplayProductStr> GetDailyProductList()
    {
        bool bVar1;
        int EJKBEAJPKCJ;
        List<DisplayProductStr> this_00;
        UserInfo this_01;
        TableManager pTVar2;
        bool uVar3;
        int iVar4;
        GameTableDataStr GVar5;

        this_00 = new();
        var auStack_110 = this.HMELGDPMFPG.GetEnumerator();
        var pDStack_a0 = auStack_110;
        this_01 = UserInfo.Instance;
        var auStack_250 = this_01.UserInfoObj;
        pTVar2 = TableManager.Instance;
        GVar5 = pTVar2.GetGameInfo(0xc35c9, 0);
        iVar4 = 0x14;
        if ((GVar5.mValue01) < (auStack_250.mLevel))
        {
            iVar4 = 0x15;
        }
        uVar3 = pDStack_a0.MoveNext();
        do
        {
            if (!uVar3)
            {
                return this_00;
            }
            var pDStack_d0 = pDStack_a0.Current;
            var auStack_110_1 = pDStack_d0.Value;
            if ((auStack_110_1.mType) == (iVar4))
            {
                pDStack_d0 = pDStack_a0.Current;
                auStack_110_1 = pDStack_d0.Value;
                var pDStack_130 = auStack_110_1;
                bVar1 = this.IsEnableToDisplay(pDStack_130);
                if (bVar1)
                {
                    pTVar2 = TableManager.Instance;
                    pDStack_d0 = pDStack_a0.Current;
                    var pDStack_150 = pDStack_d0.Value;
                    EJKBEAJPKCJ = pDStack_150.mShopIdList[0];
                    var auStack_250_1 = pTVar2.GetShopTable(EJKBEAJPKCJ);
                    if ((auStack_250_1.mRepeatPurchaseLimit) == (5))
                    {
                        pDStack_d0 = pDStack_a0.Current;
                        pDStack_150 = pDStack_d0.Value;
                        auStack_110_1 = pDStack_150;
                        this_00.Add(auStack_110_1);
                    }
                }
            }
            uVar3 = pDStack_a0.MoveNext();
        } while (true);
    }

    public CollectionEffectTableDataStr GetCollectionEffectTableInfo_1(ECHARACTER_STAT_TYPE AAABOICJFBE, ECHARACTER_STAT_TYPE HFGKJGGEGHD)
    {
        bool bVar1;
        Dictionary<ECHARACTER_STAT_TYPE, CollectionEffectTableDataStr> pDVar2;

        bVar1 = this.GHBOCJDALDD.ContainsKey(AAABOICJFBE);
        if (bVar1)
        {
            pDVar2 = this.GHBOCJDALDD[AAABOICJFBE];
            bVar1 = pDVar2.ContainsKey(HFGKJGGEGHD);
            if (bVar1)
            {
                pDVar2 = this.GHBOCJDALDD[AAABOICJFBE];
                return pDVar2[HFGKJGGEGHD];
            }
        }
        return new();
    }

    public ItemLvUpMaterialTable GetItemLvUpMaterialTable(int NBFKAKBLABM)
    {
        bool bVar1;
        string message;
        ItemLvUpMaterialTable GVar2;
        int local_24;

        bVar1 = this.GEFMBGFIFIN.ContainsKey(NBFKAKBLABM);
        if (!(bVar1))
        {
            local_24 = NBFKAKBLABM;
            message = string.Concat("ItemLvUpMaterialTable ID ì??ì?? : ", local_24);
            LogClass.DebugLogError(message, null);
        }
        GVar2 = this.GEFMBGFIFIN[NBFKAKBLABM];
        return GVar2;
    }

    public int GetCharEnchantExp(int EEKAKJJGMOP, int NIFONIMPPDO, int GILHBGPLAHJ, int KBMJNAPLJIF, ELEGEND_CHAR_TYPE FAPCMDDKEON)
    {
        string message;
        CharGradeTable local_d0;

        local_d0 = this.GetCharGradeTable(EEKAKJJGMOP, NIFONIMPPDO, GILHBGPLAHJ, FAPCMDDKEON);
        switch (KBMJNAPLJIF)
        {
            case 1:
                local_d0.mEnchant_exp_gr_6 = local_d0.mEnchant_exp_gr_1;
                break;
            case 2:
                local_d0.mEnchant_exp_gr_6 = local_d0.mEnchant_exp_gr_2;
                break;
            case 3:
                local_d0.mEnchant_exp_gr_6 = local_d0.mEnchant_exp_gr_3;
                break;
            case 4:
                local_d0.mEnchant_exp_gr_6 = local_d0.mEnchant_exp_gr_4;
                break;
            case 5:
                local_d0.mEnchant_exp_gr_6 = local_d0.mEnchant_exp_gr_5;
                break;
            case 6:
                break;
            default:
                message = string.Concat("ì?¬ë£? ë?±ê¸?ì?´ 1~6ì?±ì?´ ì??ë?? : ", KBMJNAPLJIF);
                LogClass.DebugLogError(message, null);
                local_d0.mEnchant_exp_gr_6 = 0;
                break;
        }
        return local_d0.mEnchant_exp_gr_6;
    }

    public BattlePawnStatStr GetCharStat_Enchant_For_UI(int JCCKOJJLIHL, int ABHFMFJJJKM)
    {
        int iVar1;
        int iVar2;
        ObscuredInt OVar6;
        ObscuredInt OVar7;
        ObscuredInt OVar8;
        ObscuredInt OVar9;
        ObscuredInt OVar10;
        ObscuredInt OVar11;
        ObscuredInt OVar12;
        ObscuredInt OVar13;
        ObscuredInt OVar14;
        ObscuredInt OVar15;
        CharacterStatTableStr GStack_3a8;
        CharacterStatTableStr GStack_308;
        CharacterStatTableStr GStack_268;
        CharacterStatTableStr local_1c8;
        CharacterTableStr GStack_128;

        GStack_128 = this.GetCharacterTable(JCCKOJJLIHL);
        iVar1 = this.GetStatFormual_Enchant(JCCKOJJLIHL, ABHFMFJJJKM);
        local_1c8 = this.HMBFGEPHNBN[GStack_128.mStatTableID];
        iVar2 = (local_1c8.mStatTableInfo.mAttackValue);
        iVar2 = Mathf.FloorToInt(((iVar2) * (iVar1)) * (0.0001f));
        OVar6 = (iVar2);
        GStack_268 = this.HMBFGEPHNBN[GStack_128.mStatTableID];
        iVar2 = (GStack_268.mStatTableInfo.mDefenseValue);
        iVar2 = Mathf.FloorToInt(((iVar2) * (iVar1)) * (0.0001f));
        OVar7 = (iVar2);
        GStack_308 = this.HMBFGEPHNBN[GStack_128.mStatTableID];
        iVar2 = (GStack_308.mStatTableInfo.mHPValue);
        iVar2 = Mathf.FloorToInt(((iVar2) * (iVar1)) * (0.0001f));
        OVar8 = (iVar2);
        GStack_3a8 = this.HMBFGEPHNBN[GStack_128.mStatTableID];
        iVar2 = (GStack_3a8.mStatTableInfo.mCoopAttackValue);
        iVar1 = Mathf.FloorToInt(((iVar2) * (iVar1)) * (0.0001f));
        OVar9 = (iVar1);
        OVar10 = (0);
        OVar11 = (0);
        OVar12 = (0);
        OVar13 = (0);
        OVar14 = (0);
        OVar15 = (0);
        var __return_storage_ptr__ = new BattlePawnStatStr();
        __return_storage_ptr__.mCriticalDefenseRate = OVar12;
        __return_storage_ptr__.mCriticalDamageDecreaseRate = OVar13;
        __return_storage_ptr__.mSpellHitRate = OVar14;
        __return_storage_ptr__.mAttackValue = OVar6;
        __return_storage_ptr__.mSpellResistanceRate = OVar15;
        __return_storage_ptr__.mDefenseValue = OVar7;
        __return_storage_ptr__.mHPValue = OVar8;
        __return_storage_ptr__.mCoopAttackValue = OVar9;
        __return_storage_ptr__.mCriticalRate = OVar10;
        __return_storage_ptr__.mCriticalDamageRate = OVar11;
        return __return_storage_ptr__;
    }

    public NoticeReward GetNoticeReward(int IFBHGDMGBEM, EGAME_GOODS_TYPE BPNAGFPLDCE, int MJAPFAOHEPC)
    {
        bool bVar1;
        List<NoticeReward> this_01;

        var _eType = BPNAGFPLDCE;
        var _nRewardID = MJAPFAOHEPC;
        bVar1 = this.IPMACLJNBNB.ContainsKey(IFBHGDMGBEM);
        if (bVar1)
        {
            this_01 = this.IPMACLJNBNB[IFBHGDMGBEM];
            return this_01.Find((LGMPNDOONNL) => LGMPNDOONNL.mType == _eType && LGMPNDOONNL.mRewardID == _nRewardID);
        }
        return new();
    }

    public string GetUrl(COMMON_CHAT_REQ_PACKET AMAIOBIOBOB)
    {
        bool bVar1;
        string pSVar2;

        bVar1 = this.GIIJJNLAJNK.ContainsKey(AMAIOBIOBOB);
        if (bVar1)
        {
            pSVar2 = this.GIIJJNLAJNK[AMAIOBIOBOB];
        }
        else
        {
            pSVar2 = string.Empty;
        }
#if CSDP_EXTEND_URLS
        if (!string.IsNullOrEmpty(DecompDefine.Instance.ChatWebUrl))
        {
            var suffix = pSVar2.Split("/")[^1];
            pSVar2 = $"{DecompDefine.Instance.ChatWebUrl}/{suffix}";
        }
#endif
        return pSVar2;
    }

    public String CheckProhibitWordReceive(string NNAHIDHNOAG)
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        string pSVar3;
        string pSVar4;
        GameInfo this_01;
        object pOVar5;
        SystemLanguage pSVar6;
        string replacement;
        int iVar8;
        ProhibitWordStr GVar9;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("609001");
        if (bVar1)
        {
            iVar8 = 0;
            while (true)
            {
                iVar2 = this.PHJPKLKDENG.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                GVar9 = this.PHJPKLKDENG[iVar8];
                iVar2 = NNAHIDHNOAG.IndexOf(GVar9.mText, StringComparison.OrdinalIgnoreCase);
                if ((-(1)) < (iVar2))
                {
                    GVar9 = this.PHJPKLKDENG[iVar8];
                    pSVar3 = Regex.Escape(GVar9.mText);
                    GVar9 = this.PHJPKLKDENG[iVar8];
                    pSVar4 = this.MaskWord(GVar9.mText);
                    NNAHIDHNOAG = Regex.Replace(NNAHIDHNOAG, pSVar3, pSVar4, RegexOptions.IgnoreCase);
                }
                iVar8 = (iVar8) + (1);
            }
        }
        else
        {
            this_01 = GameInfo.Instance;
            pSVar3 = this_01.CurrentLanguage;
            pOVar5 = Enum.Parse<SystemLanguage>(pSVar3);
            pSVar6 = (SystemLanguage)pOVar5;
            pSVar3 = UtilityClass.GetSystemLanguage_To_ISO639Code(pSVar6);
            iVar8 = 0;
            while (true)
            {
                iVar2 = this.PHJPKLKDENG.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                GVar9 = this.PHJPKLKDENG[iVar8];
                iVar2 = NNAHIDHNOAG.IndexOf(GVar9.mText, StringComparison.OrdinalIgnoreCase);
                if ((-(1)) < (iVar2))
                {
                    GVar9 = this.PHJPKLKDENG[iVar8];
                    bVar1 = GVar9.mLanguage.Equals(pSVar3);
                    if (!(bVar1))
                    {
                        GVar9 = this.PHJPKLKDENG[iVar8];
                        bVar1 = GVar9.mLanguage.Equals("ALL");
                        if (!(bVar1))
                        {
                            iVar8 = (iVar8) + (1);
                            continue;
                        }
                    }
                    GVar9 = this.PHJPKLKDENG[iVar8];
                    pSVar4 = Regex.Escape(GVar9.mText);
                    GVar9 = this.PHJPKLKDENG[iVar8];
                    replacement = this.MaskWord(GVar9.mText);
                    NNAHIDHNOAG = Regex.Replace(NNAHIDHNOAG, pSVar4, replacement, RegexOptions.IgnoreCase);
                }
                iVar8 = (iVar8) + (1);
            }
        }
        return NNAHIDHNOAG;
    }

    public string MaskWord(string LAPGDGPJLFL)
    {
        int iVar1;
        StringBuilder this_00;
        string pSVar2;
        int iVar3;

        this_00 = new();
        iVar3 = 0;
        while (true)
        {
            iVar1 = LAPGDGPJLFL.Length;
            if ((this_00) == (null))
            {
                break;
            }
            if ((iVar1) <= (iVar3))
            {
                pSVar2 = this_00.ToString();
                return pSVar2;
            }
            this_00.Append("*");
            iVar3 = (iVar3) + (1);
        }
        return LAPGDGPJLFL;
    }

    public int GetUltimateMat2Id(int KODCNCBHADG, int LEFFDGDJLMK)
    {
        int iVar1;
        Ultimate_Transcendence GStack_78;

        var attackRange = LEFFDGDJLMK;
        GStack_78 = this.GetUltimateTable(KODCNCBHADG);
        iVar1 = GStack_78.mAttack_range_id_list.FindIndex((LGMPNDOONNL) => attackRange == LGMPNDOONNL);
        iVar1 = GStack_78.mLegend_ult_material_2_id_list[iVar1];
        return iVar1;
    }

    public EquipmentRelicTable GetEquipmentRelicTable(int JCCKOJJLIHL, int CFGEJKFCILB)
    {
        bool bVar1;
        Dictionary<int, EquipmentRelicTable> pDVar2;
        object[] args;
        string message;
        string ppSVar6;
        int iStack_48;
        int iStack_44;

        bVar1 = this.IHNJDKJNOCG.ContainsKey(JCCKOJJLIHL);
        if (bVar1)
        {
            pDVar2 = this.IHNJDKJNOCG[JCCKOJJLIHL];
            bVar1 = pDVar2.ContainsKey(CFGEJKFCILB);
            if (bVar1)
            {
                pDVar2 = this.IHNJDKJNOCG[JCCKOJJLIHL];
                return pDVar2[CFGEJKFCILB];
            }
            args = new object[4];
            ppSVar6 = "GetEquipmentRelicTable enchant not Found : ";
        }
        else
        {
            args = new object[4];
            ppSVar6 = "GetEquipmentRelicTable ID not Found : ";
        }
        args[0] = ppSVar6;
        iStack_44 = JCCKOJJLIHL;
        args[1] = iStack_44;
        args[2] = "enchant: ";
        iStack_48 = CFGEJKFCILB;
        args[3] = iStack_48;
        message = string.Concat(args);
        LogClass.DebugLogError(message, null);
        return new();
    }

    public EquipmentOptionStr GetEquipmentOption(int JGFBHGCBGEO, GameDefine.EEQUIPMENT_STAT_TYPE OMFLOJFMKNO)
    {
        EquipmentOptionStr GVar1;

        var this_00 = this.NMNOLKNOFBF[JGFBHGCBGEO];
        GVar1 = this_00[OMFLOJFMKNO];
        return GVar1;
    }

    public CharacterTableStr GetCharacterTableByGroupId(int PLBNEMIOIHO)
    {
        int iVar3;
        List<CharacterTableStr> this_00;
        int index;

        this_00 = this.GetCharacterTableListByGroupId(PLBNEMIOIHO);
        var auStack_1d0 = this_00[0];
        var iVar4 = auStack_1d0.mLegendType;
        var uStack_80 = auStack_1d0;
        index = 1;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            auStack_1d0 = this_00[index];
            if ((iVar4) < (auStack_1d0.mLegendType))
            {
                auStack_1d0 = this_00[index];
                iVar4 = auStack_1d0.mLegendType;
                uStack_80 = auStack_1d0;
            }
            index = (index) + (1);
        }
        return uStack_80;
    }

    public List<ManufacturingTable> GetManufacturings(GameDefine.EMANUFACTURING_TYPE EODEHPPLFGM)
    {
        List<ManufacturingTable> this_00;
        Dictionary<int, ManufacturingTable>.Enumerator DStack_1d8;
        ManufacturingTable GStack_a0;

        this_00 = new();
        DStack_1d8 = this.AEHDOCPLKEJ.GetEnumerator();
        var auStack_110 = DStack_1d8;
        var uVar1 = auStack_110.MoveNext();
        do
        {
            if (!uVar1)
            {
                return this_00;
            }
            var auStack_168 = auStack_110.Current;
            GStack_a0 = auStack_168.Value;
            if ((GStack_a0.mManufacturing_type) == (EODEHPPLFGM))
            {
                auStack_168 = auStack_110.Current;
                var auStack_228 = auStack_168.Value;
                GStack_a0 = auStack_228;
                this_00.Add(GStack_a0);
            }
            uVar1 = auStack_110.MoveNext();
        } while (true);
    }

    public List<ItemTableStr> GetItemTables(GameDefine.EITEM_TYPE EODEHPPLFGM)
    {
        List<ItemTableStr> this_00;
        ItemTableStr GStack_a0;

        this_00 = new();
        var DStack_1d8 = this.FBMBIEOKOKO.GetEnumerator();
        var auStack_110 = DStack_1d8;
        var uVar1 = auStack_110.MoveNext();
        do
        {
            if (!uVar1)
            {
                return this_00;
            }
            var auStack_168 = auStack_110.Current;
            GStack_a0 = auStack_168.Value;
            if ((GStack_a0.mType) == EODEHPPLFGM)
            {
                auStack_168 = auStack_110.Current;
                var auStack_228 = auStack_168.Value;
                GStack_a0 = auStack_228;
                this_00.Add(GStack_a0);
            }
            uVar1 = auStack_110.MoveNext();
        } while (true);
    }

    public ManufacturingTable GetManufacturingTable(int JCCKOJJLIHL)
    {
        return this.AEHDOCPLKEJ[JCCKOJJLIHL];
    }

    public Dictionary<int, CharacterTableStr> GetAllCharacterTable()
    {
        return this.mCharacterTableDictionary;
    }

    public List<CollectionStoryStr> GetCollectionStoryList()
    {
        return this.CNPMFPOFOOB;
    }

    public List<TrainingMissionInfo> GetSortedTrainigMissionInfoByGroupId(int PLBNEMIOIHO)
    {
        List<TrainingMissionInfo> pLVar1;

        pLVar1 = Inlined.FUN_016947c8(PLBNEMIOIHO, this);
        return pLVar1;
    }

    public bool GetTrainingMissionCanGetRewardByGroupId(int PLBNEMIOIHO)
    {
        int iVar1;
        int iVar2;
        int index;
        QuestAchievementObj GStack_c0;
        TrainingMissionStr GStack_98;

        index = 0;
        do
        {
            iVar2 = this.PODCKFOCBDD.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            GStack_98 = this.PODCKFOCBDD[index];
            if ((GStack_98.mGroupId) == (PLBNEMIOIHO))
            {
                GStack_98 = this.PODCKFOCBDD[index];
                iVar2 = GStack_98.mId;
                GStack_c0 = Quest.Manager.Get_1(WorkType.TrainingMission, iVar2);
                iVar1 = GStack_c0.mCondition_Value;
                if ((GStack_c0.mReward_ID) == (0))
                {
                    GStack_98 = this.PODCKFOCBDD[index];
                    if ((GStack_98.mConditionValue) <= (iVar1))
                    {
                        return true;
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public List<int> GetTrainingMissionGroupOpenLevel()
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        int iVar3;
        TrainingMissionStr GStack_a8;

        this_00 = new();
        iVar3 = 0;
        do
        {
            var i = iVar3;
            iVar2 = this.PODCKFOCBDD.Count;
            if ((iVar2) <= (iVar3))
            {
                return this_00;
            }
            bVar1 = this_00.Exists((int LGMPNDOONNL) =>
            {
                List<TrainingMissionStr> this_00;
                TrainingMissionStr GStack_78;

                this_00 = this.PODCKFOCBDD;
                GStack_78 = this_00[i];
                return (GStack_78.mOpenValue) == (LGMPNDOONNL);
            });
            if (!(bVar1))
            {
                GStack_a8 = this.PODCKFOCBDD[i];
                this_00.Add(GStack_a8.mOpenValue);
            }
            iVar3 = (i) + (1);
        } while (true);
    }

    public int GetTrainingMissionRewardCount_1(int PLBNEMIOIHO)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int index;
        QuestAchievementObj GStack_d0;
        TrainingMissionStr GStack_a8;

        index = 0;
        iVar3 = 0;
        while (true)
        {
            iVar2 = this.PODCKFOCBDD.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            GStack_a8 = this.PODCKFOCBDD[index];
            if ((GStack_a8.mGroupId) == (PLBNEMIOIHO))
            {
                GStack_a8 = this.PODCKFOCBDD[index];
                iVar2 = GStack_a8.mId;
                GStack_d0 = Quest.Manager.Get_1(WorkType.TrainingMission, iVar2);
                iVar1 = GStack_d0.mCondition_Value;
                if ((GStack_d0.mReward_ID) == (0))
                {
                    GStack_a8 = this.PODCKFOCBDD[index];
                    if ((GStack_a8.mConditionValue) <= (iVar1))
                    {
                        iVar3 = (iVar3) + (1);
                    }
                }
            }
            index = (index) + (1);
        }
        return iVar3;
    }

    public List<GuardianMissionStr> GetGurardianMissionList(int EGLHNEONNIE, int CNGBHGMMELO)
    {
        List<GuardianMissionStr> pLVar1;

        var setID = EGLHNEONNIE;
        var groupID = CNGBHGMMELO;
        pLVar1 = this.CLLPIFMECPA;
        pLVar1 = pLVar1.FindAll((LBMMGPPOFME) =>
        {
            if ((LBMMGPPOFME.mSetID == setID) && ((groupID == 0 || (LBMMGPPOFME.mGroupID == groupID))))
            {
                return true;
            }
            return false;
        });
        return pLVar1;
    }

    public List<StageStr> GetCronousNormalStageList(int GHNEBJKDGDI, int IHPAGGKEFLD)
    {
        List<StageStr> this_01;

        var unaff_w22 = GHNEBJKDGDI;
        var unaff_w20 = IHPAGGKEFLD;
        var season = unaff_w22;
        var grade = unaff_w20;

        var pLVar3 = KGBJKFBFDKJ;
        pLVar3 = pLVar3.FindAll((CronustowerStr LGMPNDOONNL) =>
        {
            if (((LGMPNDOONNL.mSeason) == (season)) && ((LGMPNDOONNL.mIsHidden) == (0)))
            {
                return (LGMPNDOONNL.mGrade) == (grade);
            }
            return false;
        });
        this_01 = new List<StageStr>();
        var index = 0;

        while(true)
        {
            var iVar1 = pLVar3.Count;
            if (iVar1 <= index)
            {
                return this_01;
            }

            var stackf8 = pLVar3[index];
            var stack00 = GetStage_1(stackf8.mId);
            var stack128 = stack00;
            this_01.Add(stack128);
            index++;
        }
    }

    public List<StageStr> GetCronousHiddenStageList(int GHNEBJKDGDI, int IHPAGGKEFLD)
    {
        int iVar1;
        List<StageStr> this_02;
        List<CronustowerStr> pLVar3;
        int index;
        StageStr GStack_280;
        CronustowerStr GStack_188;
        StageStr GStack_158;

        var season = GHNEBJKDGDI;
        var grade = IHPAGGKEFLD;
        pLVar3 = this.KGBJKFBFDKJ;
        pLVar3 = pLVar3.FindAll((CronustowerStr LGMPNDOONNL) =>
        {
            if (((LGMPNDOONNL.mSeason) == (season)) && ((LGMPNDOONNL.mIsHidden) == (1)))
            {
                return (LGMPNDOONNL.mGrade) == (grade);
            }
            return false;
        });
        this_02 = new();
        index = 0;
        while (true)
        {
            iVar1 = pLVar3.Count;
            if ((iVar1) <= (index))
            {
                return this_02;
            }
            GStack_188 = pLVar3[index];
            GStack_280 = this.GetStage_1(GStack_188.mId);
            if ((this_02) == (null))
            {
                break;
            }
            GStack_158 = GStack_280;
            this_02.Add(GStack_158);
            index = (index) + (1);
        }
        return null;
    }

    public List<StageStr> GetCronousAllStageList(int GHNEBJKDGDI, int IHPAGGKEFLD)
    {
        int iVar1;
        int iVar2;
        List<StageStr> this_02;
        List<CronustowerStr> pLVar4;
        int index;
        CronustowerStr GStack_2b0;
        StageStr GStack_280;
        CronustowerStr GStack_188;
        StageStr GStack_158;
        
        var season = GHNEBJKDGDI;
        var grade = IHPAGGKEFLD;
        pLVar4 = this.KGBJKFBFDKJ;
        pLVar4 = pLVar4.FindAll((CronustowerStr LGMPNDOONNL) =>
        {
            if (((LGMPNDOONNL.mSeason) == (season)) && ((LGMPNDOONNL.mIsHidden) == (0)))
            {
                return (LGMPNDOONNL.mGrade) == (grade);
            }
            return false;
        });
        this_02 = new();
        index = 0;
        while (true)
        {
            iVar2 = pLVar4.Count;
            if ((iVar2) <= (index))
            {
                return this_02;
            }
            GStack_188 = pLVar4[index];
            GStack_280 = this.GetStage_1(GStack_188.mId);
            if ((this_02) == (null))
            {
                break;
            }
            GStack_158 = GStack_280;
            this_02.Add(GStack_158);
            var GStack_158_00 = pLVar4[index];
            iVar1 = GStack_158_00.mId;
            GStack_2b0 = pLVar4[index];
            if ((iVar1) == (GStack_2b0.mHiddenOpenStageId))
            {
                GStack_188 = pLVar4[index];
                GStack_280 = this.GetStage_1(GStack_188.mHiddenStageId);
                GStack_158 = GStack_280;
                this_02.Add(GStack_158);
            }
            index = (index) + (1);
        }
        return null;
    }

    public int GetWaveReward(int HLILPMCIGDK)
    {
        List<WaveRewardStr> this_02;
        WaveRewardStr GVar1;
        
        var waveCount = HLILPMCIGDK;
        this_02 = this.NIIDIDPPHGP;
        GVar1 = this_02.Find((WaveRewardStr LGMPNDOONNL) =>
        {
            return (waveCount) == (LGMPNDOONNL.mWaveCount);
        });
        return GVar1.mReward;
    }


    public List<DisplayProductStr> GetBestgoodsList()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        List<DisplayProductStr> this_00;
        List<DisplayProductStr> this_03;
        int iVar9;
        int iVar10;
        GameTableDataStr GVar11;

        this_00 = new();
        var auStack_130_00 = this.HMELGDPMFPG.GetEnumerator();
        var pDStack_c0 = auStack_130_00;
        var uVar5 = pDStack_c0.MoveNext();
        while (uVar5)
        {
            var auStack_130 = pDStack_c0.Current;
            var pDStack_f0 = auStack_130;
            var GStack_80 = pDStack_f0.Value;
            var pDStack_150 = GStack_80;
            bVar2 = this.IsEnableBestgoods(pDStack_150);
            if (bVar2)
            {
                auStack_130 = pDStack_c0.Current;
                pDStack_f0 = auStack_130;
                var pDStack_170 = pDStack_f0.Value;
                GStack_80 = pDStack_170;
                this_00.Add(GStack_80);
            }
            uVar5 = pDStack_c0.MoveNext();
        }
        var pTVar6 = TableManager.Instance;
        if ((pTVar6) != (null))
        {
            bVar2 = pTVar6.IsBlockedFunctionControl("Disable_Bestgoods_Ordering");
            this_03 = this_00;
            if (!(bVar2))
            {
                this_00.Sort((DisplayProductStr OAOFHECPFFP, DisplayProductStr MMPNOKBLHED) =>
                {
                    int iVar1;
                    iVar1 = Inlined.FUN_024e6118(OAOFHECPFFP.mOrder, MMPNOKBLHED.mOrder);
                    return iVar1;
                });
                pTVar6 = TableManager.Instance;
                GVar11 = pTVar6.GetGameInfo(0xc35c8, 0);
                iVar3 = this_00.Count;
                iVar9 = GVar11.mValue01;
                if ((iVar9) < (iVar3))
                {
                    iVar3 = LocalPlayerData.GetInt(LocalPlayerData.Type.BESTGOODS_SHOW_ORDER);
                    var showOrder = iVar3;
                    iVar3 = this_00.FindIndex((DisplayProductStr LGMPNDOONNL) =>
                    {
                        return (showOrder) <= (LGMPNDOONNL.mOrder);
                    });
                    if ((-(1)) < (iVar3))
                    {
                        iVar4 = this_00.Count;
                        iVar10 = 0;
                        if ((iVar4) != (0))
                        {
                            iVar10 = ((iVar3) + (iVar9)) / (iVar4);
                        }
                        var auStack_130 = this_00[((iVar3) + (iVar9)) - ((iVar10) * (iVar4))];
                        iVar4 = auStack_130.mOrder;
                        LocalPlayerData.SetData_3(LocalPlayerData.Type.BESTGOODS_SHOW_ORDER, iVar4);
                        this_03 = new();
                        iVar10 = 0;
                        while (true)
                        {
                            if ((iVar9) <= (iVar10))
                            {
                                break;
                            }
                            iVar4 = this_00.Count;
                            iVar1 = 0;
                            if ((iVar4) != (0))
                            {
                                iVar1 = ((iVar3) + (iVar10)) / (iVar4);
                            }
                            var GStack_80 = this_00[((iVar3) + (iVar10)) - ((iVar1) * (iVar4))];
                            this_03.Add(GStack_80);
                            iVar10 = (iVar10) + (1);
                        }
                        this_00.Clear();
                    }
                }
            }
            return this_03;
        }
        return null;
    }

    public bool IsEnableBestgoods(DisplayProductStr BGJPPJGAGKJ)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        UserInfo this_00;
        GameInfo this_01;
        string pSVar6;
        DateTime DVar7;
        TimeSpan TVar8;
        DisplayProductStr GStack_1d0;
        ShopObj GStack_1b0;
        ShopStr GStack_168;
        TimeSpan TStack_68;

        if ((BGJPPJGAGKJ.mType) == (2))
        {
            iVar3 = BGJPPJGAGKJ.mShopIdList[0];
            bVar2 = this.IsBlockedHideShop(iVar3);
            if (bVar2)
            {
                return false;
            }
            iVar3 = BGJPPJGAGKJ.mShopIdList[0];
            GStack_168 = this.GetShopTable(iVar3);
            iVar1 = GStack_168.mId;
            this_00 = UserInfo.Instance;
            GStack_1d0 = BGJPPJGAGKJ;
            GStack_1b0 = this_00.GetShopObj_1(GStack_1d0);
            this_01 = GameInfo.Instance;
            bVar2 = this_01.IsEnableBestgoods(BGJPPJGAGKJ.mId);
            if (bVar2)
            {
                if ((GStack_168.mDisplayCondition) < (1))
                {
                    bVar2 = GStack_168.mDisplayStartTime.Equals(string.Empty);
                    if (!(bVar2))
                    {
                        pSVar6 = GStack_168.mDisplayStartTime.Substring(0, 4);
                        iVar3 = int.Parse(pSVar6);
                        pSVar6 = GStack_168.mDisplayStartTime.Substring(4, 2);
                        iVar4 = int.Parse(pSVar6);
                        pSVar6 = GStack_168.mDisplayStartTime.Substring(6, 2);
                        iVar5 = int.Parse(pSVar6);
                        DateTime GStack_168_00 = new();
                        Inlined.FUN_013a39e8(ref GStack_168_00, iVar3, iVar4, iVar5);
                        DVar7 = ServerTimeInfo.GetServerCurrentTime(true);
                        TVar8 = GStack_168_00 - DVar7;
                        bVar2 = TVar8 > TimeSpan.Zero;
                        if (bVar2)
                        {
                            return false;
                        }
                    }
                    bVar2 = GStack_168.mDisplayEndTime.Equals(string.Empty);
                    if (!(bVar2))
                    {
                        pSVar6 = GStack_168.mDisplayEndTime.Substring(0, 4);
                        iVar3 = int.Parse(pSVar6);
                        pSVar6 = GStack_168.mDisplayEndTime.Substring(4, 2);
                        iVar4 = int.Parse(pSVar6);
                        pSVar6 = GStack_168.mDisplayEndTime.Substring(6, 2);
                        iVar5 = int.Parse(pSVar6);
                        DateTime GStack_168_00 = new();
                        Inlined.FUN_013a39e8(ref GStack_168_00, iVar3, iVar4, iVar5);
                        DVar7 = ServerTimeInfo.GetServerCurrentTime(true);
                        TVar8 = GStack_168_00 - DVar7;
                        bVar2 = TVar8 > TimeSpan.Zero;
                        if (!(bVar2))
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    if ((GStack_1b0.mId) != (iVar1))
                    {
                        return false;
                    }
                    TStack_68 = ServerTimeInfo.GetRemainTime(GStack_1b0.mDisplayEndtime);
                    if (((GStack_168.mDisplayTime) != (0)) && TStack_68.Ticks <= 0)
                    {
                        return false;
                    }
                }
                if ((GStack_168.mRepeatPurchaseLimit) == (0))
                {
                    return true;
                }
                if ((GStack_1b0.mPurchaseCount) < (GStack_168.mRepeatPurchaseCount))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public List<DisplayProductStr> GetSortedDisplayProductList_1(GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE OMFLOJFMKNO, List<ShopStr> CLPCNOCINAL)
    {
        bool bVar1;
        int iVar2;
        List<DisplayProductStr> this_00;
        int index;
        DisplayProductStr GStack_1c0;
        DisplayProductStr GStack_80;

        this_00 = new();
        index = 0;
        do
        {
            iVar2 = CLPCNOCINAL.Count;
            if ((iVar2) <= (index))
            {
                this_00.Sort((DisplayProductStr DBFMOBHCKND, DisplayProductStr ELGBOHIPGNI) =>
                {
                    int iVar1;

                    var unaff_x19 = ELGBOHIPGNI;
                    var unaff_x20 = DBFMOBHCKND;

                    var pUVar8 = UserInfo.Instance;
                    var uVar11 = unaff_x20;

                    var x29_90 = pUVar8.GetShopObj_1(uVar11);
                    var iVar2 = x29_90.mId;
                    var stack0c = x29_90.mPurchaseCount;
                    uVar11 = unaff_x19;

                    var x29_f0 = pUVar8.GetShopObj_1(uVar11);
                    var iVar3 = x29_f0.mId;
                    var stack08 = x29_f0.mPurchaseCount;

                    var iVar7 = unaff_x20.mShopIdList[0];
                    var param_2 = GetShopTable(iVar7);
                    iVar7 = unaff_x19.mShopIdList[0];
                    var param_1 = GetShopTable(iVar7);

                    var bVar6 = iVar2 == 0;
                    var bVar1 = true;
                    if (iVar3 != 0 && param_1.mRepeatPurchaseLimit != 0)
                    {
                        bVar1 = stack08 < param_1.mRepeatPurchaseCount;
                    }
                    if (((bVar6 || param_2.mRepeatPurchaseLimit == 0) || stack0c < param_2.mRepeatPurchaseCount) || !bVar1)
                    {
                        if (bVar1 || (!bVar6 && param_2.mRepeatPurchaseLimit != 0 && stack0c >= param_2.mRepeatPurchaseCount))
                        {
                            if (unaff_x19.mOrder <= unaff_x20.mOrder)
                            {
                                if (unaff_x19.mOrder < unaff_x20.mOrder) return 1;
                                if (unaff_x19.mId <= unaff_x20.mId)
                                {
                                    return (unaff_x19.mId < unaff_x20.mId) ? 1 : 0;
                                }
                            }
                        }
                        return -1;
                    }

                    return 1;
                });
                return this_00;
            }
            var auStack_1a0 = CLPCNOCINAL[index];
            bVar1 = this.IsBlockedHideShop(auStack_1a0.mId);
            if (!(bVar1))
            {
                auStack_1a0 = CLPCNOCINAL[index];
                GStack_1c0 = this.GetDisplayProduct(OMFLOJFMKNO, auStack_1a0.mId);
                var lStack_a0 = GStack_1c0;
                GStack_80 = GStack_1c0;
                bVar1 = this_00.Contains(GStack_80);
                if (!(bVar1))
                {
                    var uVar5 = lStack_a0.Equals(new DisplayProductStr());
                    if (!uVar5)
                    {
                        var auStack_1a0_00 = lStack_a0;
                        this_00.Add(auStack_1a0_00);
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public DisplayProductStr GetDisplayProduct(GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE OMFLOJFMKNO, int EJKBEAJPKCJ)
    {
        bool bVar1;
        object IPJKHGDPJFJ;
        string message;
        int iStack_54 = EJKBEAJPKCJ;

        var auStack_110_00 = this.HMELGDPMFPG.GetEnumerator();
        var pDStack_a0 = auStack_110_00;
        var uVar2 = pDStack_a0.MoveNext();
        do
        {
            if (!uVar2)
            {
                IPJKHGDPJFJ = Inlined.FUN_024e61d4(iStack_54);
                message = UtilityClass.StrFormat("Display_Product í??ì?´ë¸?ì?? í?´ë?¹ ê°?ì?´ ì¡´ì?¬í??ì§? ì??ì?µë??ë?¤(Shop id={0}", IPJKHGDPJFJ);
                LogClass.DebugLogError(message, null);
                return new();
            }
            var auStack_110 = pDStack_a0.Current;
            var pDStack_d0 = auStack_110;
            var auStack_130 = pDStack_d0.Value;
            if (((EDISPLAY_PRODUCT_DISPLAY_TYPE)auStack_130.mType) == (OMFLOJFMKNO))
            {
                bVar1 = auStack_130.mShopIdList.Contains(iStack_54);
                if (bVar1)
                {
                    auStack_110 = pDStack_a0.Current;
                    pDStack_d0 = auStack_110;
                    return pDStack_d0.Value;
                }
            }
            uVar2 = pDStack_a0.MoveNext();
        } while (true);
    }

    public List<ShopStr> GetCostumeShopSortDisplayOrder(GameDefine.Shop_Type OMFLOJFMKNO, GameDefine.Shop_Tab_Tmp HOIKKBKLGCF, string NCPCJGLFEDP)
    {
        List<ShopStr> this_00;

        this_00 = this.GetCostumeShopDisplayTable(OMFLOJFMKNO, HOIKKBKLGCF, NCPCJGLFEDP);
        this_00.Sort((ShopStr LEMPMCEDILC, ShopStr NJMBLOOJCCK) =>
        {
            bool bVar1;
            int iVar2;
            bool uVar3;

            uVar3 = Inlined.FUN_024e61bc(LEMPMCEDILC.mDisplayOrder, NJMBLOOJCCK.mDisplayOrder);
            if (!uVar3)
            {
                iVar2 = Inlined.FUN_024e6118(LEMPMCEDILC.mDisplayOrder, NJMBLOOJCCK.mDisplayOrder);
                return iVar2;
            }
            bVar1 = LEMPMCEDILC.mCharacterName.Equals(NJMBLOOJCCK.mCharacterName);
            if (bVar1)
            {
                return 0;
            }
            iVar2 = LEMPMCEDILC.mCharacterName.CompareTo(NJMBLOOJCCK.mCharacterName);
            return iVar2;
        });
        return this_00;
    }

    public List<ShopStr> GetCostumeShopDisplayTable(GameDefine.Shop_Type OMFLOJFMKNO, GameDefine.Shop_Tab_Tmp HOIKKBKLGCF, string NCPCJGLFEDP)
    {
        int iVar1;
        List<ShopStr> pLVar3;
        
        var tab = HOIKKBKLGCF;
        var type = OMFLOJFMKNO;
        var strSearch = NCPCJGLFEDP;
        if ((OMFLOJFMKNO) == (Shop_Type.Normal))
        {
            iVar1 = (int)tab;
            if ((iVar1) != (1))
            {
                if ((iVar1) != (10))
                {
                    pLVar3 = this.BNOHKHBEBEI;
                    pLVar3 = pLVar3.FindAll((ShopStr LGMPNDOONNL) =>
                    {
                        bool bVar1;
                        string this_00;
                        ShopStr GStack_230;

                        if (((LGMPNDOONNL.mShopType) == (type)) && ((LGMPNDOONNL.mShopTabTmp) == ((int)tab)))
                        {
                            var auStack_130 = LGMPNDOONNL;
                            GStack_230 = auStack_130;
                            bVar1 = this.IsDisplay(GStack_230);
                            if (bVar1)
                            {
                                this_00 = LGMPNDOONNL.mCharacterName.ToLower();
                                if ((this_00) != (null))
                                {
                                    bVar1 = this_00.Contains(strSearch);
                                    return bVar1;
                                }
                            }
                        }
                        return false;
                    });
                    return pLVar3;
                }
            }
            pLVar3 = this.BNOHKHBEBEI;
            pLVar3 = pLVar3.FindAll((ShopStr LGMPNDOONNL) =>
            {
                bool bVar1;
                ShopStr GStack_230;

                if (((LGMPNDOONNL.mShopType) == (type)) && ((0) < (LGMPNDOONNL.mHotItemOrder)))
                {
                    var auStack_130 = LGMPNDOONNL;
                    GStack_230 = auStack_130;
                    bVar1 = this.IsDisplay(GStack_230);
                    if (bVar1)
                    {
                        if ((LGMPNDOONNL.mCharacterName) != (null))
                        {
                            bVar1 = LGMPNDOONNL.mCharacterName.Contains(strSearch);
                            return bVar1;
                        }
                    }
                }
                return false;
            });
            return pLVar3;
        }
        else
        {
            pLVar3 = this.BNOHKHBEBEI;
            pLVar3 = pLVar3.FindAll((ShopStr LGMPNDOONNL) =>
            {
                bool bVar1;
                string this_00;
                ShopStr GStack_230;

                if (((LGMPNDOONNL.mShopType) == (type)) && ((LGMPNDOONNL.mShopTabTmp) == ((int)tab)))
                {
                    var auStack_130 = LGMPNDOONNL;
                    GStack_230 = auStack_130;
                    bVar1 = this.IsDisplay(GStack_230);
                    if (bVar1)
                    {
                        this_00 = LGMPNDOONNL.mCharacterName.ToLower();
                        if ((this_00) != (null))
                        {
                            bVar1 = this_00.Contains(strSearch);
                            return bVar1;
                        }
                    }
                }
                return false;
            });
            return pLVar3;
        }
    }

    public itemBoostInfo GetItemBoostInfo(int NBFKAKBLABM)
    {
        bool bVar1;
        string message;
        int iStack_34;

        bVar1 = this.JKCJABBBNIF.ContainsKey(NBFKAKBLABM);
        if (!(bVar1))
        {
            iStack_34 = NBFKAKBLABM;
            message = string.Concat("doesn't exist data : ", iStack_34);
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return new();
        }
        return this.JKCJABBBNIF[NBFKAKBLABM];
    }

    public void GetRandomboxList(int LCGDOCKGKMG, out List<RandomBoxItemInfo> GKMEFHBPPKM)
    {
        bool bVar1;
        string message;
        int iStack_34;

        bVar1 = this.mBoxInfoDic.TryGetValue(LCGDOCKGKMG, out GKMEFHBPPKM);
        if (!(bVar1))
        {
            iStack_34 = LCGDOCKGKMG;
            message = string.Format("it doesn't exist key : {0}", iStack_34);
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        return;
    }

    public int GetTableId(int LPHFOHAHILF)
    {
        bool uVar1;
        string message;
        ItemTableStr aiStack_1c8;

        if ((this.FBMBIEOKOKO) != (null))
        {
            var iStack_178 = this.FBMBIEOKOKO.GetEnumerator();
            var auStack_b0 = iStack_178;
            do
            {
                uVar1 = auStack_b0.MoveNext();
                if (!uVar1)
                {
                    message = string.Concat(" doesn't exist packageID : ", LPHFOHAHILF);
                    LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    return 0;
                }
                var auStack_108 = auStack_b0.Current;
                aiStack_1c8 = auStack_108.Value;
            } while ((aiStack_1c8.mPackageId) != (LPHFOHAHILF));
            var auStack_108_00 = auStack_b0.Current;
            aiStack_1c8 = auStack_108_00.Value;
            return aiStack_1c8.mTableID;
        }
        return 0;
    }

    public List<WorldBoss_Grade> GetWorldBoss_Grade()
    {
        List<WorldBoss_Grade> this_00;
        bool uVar1;

        this_00 = new();
        var local_150_00 = this.AIIJKALEINJ.GetEnumerator();
        var auStack_c0 = local_150_00;
        uVar1 = auStack_c0.MoveNext();
        while (true)
        {
            if (!uVar1)
            {
                return this_00;
            }
            var local_150 = auStack_c0.Current;
            var local_100 = local_150;
            var local_180 = local_100.Value;
            if ((this_00) == (null))
            {
                break;
            }
            var local_70 = local_180;
            this_00.Add(local_70);
            uVar1 = auStack_c0.MoveNext();
        }
        return null;
    }

    public List<ShopStr> SortShopStrListByDisplayOrder(List<ShopStr> GKMEFHBPPKM)
    {
        GKMEFHBPPKM.Sort((ShopStr LGMPNDOONNL, ShopStr OAFDACCHLCL) =>
        {
            int iVar1;

            var uVar2 = Inlined.FUN_024e61bc(LGMPNDOONNL.mDisplayOrder, OAFDACCHLCL.mDisplayOrder);
            if (uVar2)
            {
                return 0;
            }
            iVar1 = Inlined.FUN_024e6118(LGMPNDOONNL.mDisplayOrder, OAFDACCHLCL.mDisplayOrder);
            return iVar1;
        });
        return GKMEFHBPPKM;
    }

    public MagicShopUnlockPriceStr GetMagicShopUnlockPrice(int OMAAIPIHBPC)
    {
        List<MagicShopUnlockPriceStr> this_02;
        MagicShopUnlockPriceStr GVar1;

        var slot = OMAAIPIHBPC;
        this_02 = this.OKPNOCHPELI;
        GVar1 = this_02.Find((MagicShopUnlockPriceStr LGMPNDOONNL) =>
        {
            return (slot) == (LGMPNDOONNL.mId);
        });
        return GVar1;
    }

    public ItemTableStr GetItemTableStr(string OBODOMNKPNJ)
    {
        bool bVar1;
        string message;
        string local_1c0;

        if ((this.FBMBIEOKOKO) != (null))
        {
            var DStack_178 = this.FBMBIEOKOKO.GetEnumerator();
            var auStack_b0 = DStack_178;
            do
            {
                var uVar2 = auStack_b0.MoveNext();
                if (!uVar2)
                {
                    message = string.Concat(" doesn't exist packageID : ", OBODOMNKPNJ);
                    LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    return new();
                }
                var auStack_108_00 = auStack_b0.Current;
                var auStack_1c8 = auStack_108_00.Value;
                bVar1 = auStack_1c8.mCommonRscTableIDStr == OBODOMNKPNJ;
            } while (!(bVar1));
            var auStack_108 = auStack_b0.Current;
            return auStack_108.Value;
        }
        return new();
    }

    public PvpGrade GetPvpGradeByGrade(GameDefine.PVP_GRADE_TYPE OMFLOJFMKNO, int MBIPNOLBBLM)
    {
        int iVar1;
        List<PvpGrade> this_00;
        int index;
        PvpGrade GStack_78;

        this_00 = this.GKPFLDDMJJF[(int)OMFLOJFMKNO];
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            GStack_78 = this_00[index];
            if ((GStack_78.mPvp_grade) == (MBIPNOLBBLM))
            {
                return this_00[index];
            }
            index = (index) + (1);
        }
        index = 0;
        return this_00[index];
    }

    public Dictionary<int, Dictionary<int, Pvp_Daily_Reward>> GetPvpDailyRewards()
    {
        return this.PCODEKCCBEB;
    }

    public ObjectBuffTable GetObjectBuffTable(int JCCKOJJLIHL, int ABHFMFJJJKM)
    {
        int iVar1;
        List<ObjectBuffTable> this_00;
        int index;
        ObjectBuffTable GVar2;

        this_00 = this.DMOMBCAOLGL[JCCKOJJLIHL];
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return new();
            }
            GVar2 = this_00[index];
            if ((GVar2.mLevel) == (ABHFMFJJJKM))
            {
                break;
            }
            index = (index) + (1);
        }
        GVar2 = this_00[index];
        return GVar2;
    }

    public NexusLevelTable GetNexusLevelTable(int JCCKOJJLIHL, int AHMBBNFILPJ, GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD)
    {
        int iVar1;
        List<NexusLevelTable> this_00;
        int index;
        NexusLevelTable GStack_70;

        this_00 = this.HHFJOCMJEJB[JCCKOJJLIHL];
        index = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return new();
            }
            GStack_70 = this_00[index];
            if ((GStack_70.mStat_level) == (AHMBBNFILPJ))
            {
                GStack_70 = this_00[index];
                if ((GStack_70.mStat_type) == HFGKJGGEGHD)
                {
                    if ((this_00) != (null))
                    {
                        return this_00[index];
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public List<PvpReward> GetPvpReward(GameDefine.PVP_GRADE_TYPE OMFLOJFMKNO)
    {
        List<PvpReward> pLVar1;

        pLVar1 = this.DBOJPIDIMNA[(int)OMFLOJFMKNO];
        return pLVar1;
    }

    public void SetPlacementTableForPvP(StageStr KGLIBNHAPHA, BattleListData OHJMHFMPHOJ)
    {
        Vector2 pVVar1;
        Vector2 VVar2;
        int uVar3;
        int iVar4;
        int key;
        bool bVar10;
        bool bVar11;
        int iVar12;
        int iVar14;
        int iVar15;
        int iVar16;
        string message;
        List<int> pLVar17;
        Dictionary<int, NexusBuffObj> pDVar18;
        List<int> pLVar19;
        List<EquipmentObj> pLVar21;
        UserCharacterSkillStr GVar22;
        List<int> this_00;
        List<CharacterPlacementTableStr> this_01;
        int iVar26;
        int index;
        List<PvPBattleCharacterInfoStr> this_02;
        int uVar28;
        float fVar29;
        float fVar30;
        PlacementTableStr value;

        iVar12 = KGLIBNHAPHA.mRoundTableIDList[0];
        var local_1e8 = this.COIPCJNHPKE[iVar12];
        key = local_1e8.mPlacementTableID;
        var GStack_6f8_00 = this.COIPCJNHPKE[iVar12];
        bVar11 = this.MMJLINNLMFC.ContainsKey(local_1e8.mPlacementTableID);
        if (!(bVar11))
        {
            message = string.Concat("Not Exist Placement Table ID ", local_1e8.mPlacementTableID);
            LogClass.DebugLogError(message, null);
        }
        value = this.MMJLINNLMFC[local_1e8.mPlacementTableID];
        this_01 = value.mCharacterPlacementList;
        this_01.Clear();
        var GStack_6f8_01 = this.GetMapTable(GStack_6f8_00.mMapTableID);
        var auStack_230 = GStack_6f8_01;
        var local_1e8_00 = OHJMHFMPHOJ;
        var local_260 = local_1e8_00.mNexusInfo.mNexus;
        iVar12 = OHJMHFMPHOJ.mNexusInfo.mNexus.mId;
        pLVar17 = new();
        pDVar18 = new();
        pVVar1 = OHJMHFMPHOJ.mNexusInfo.mDeckLocation.mLocation;
        fVar29 = pVVar1.x;
        fVar30 = OHJMHFMPHOJ.mNexusInfo.mDeckLocation.mLocation.y;
        VVar2 = pVVar1;
        var local_810 = auStack_230;
        var GStack_5e8 = local_810;
        VVar2 = BattleUtility.GetReversePosition(VVar2, GStack_5e8);
        var uVar13 = Inlined.FUN_01b27328(local_260);
        pLVar19 = new();
        pLVar19.Clear();
        iVar14 = local_260.mAttack_level;
        var OVar31 = iVar14;
        var OVar32 = local_260.mDefense_level;
        var OVar33 = local_260.mHp_level;
        var OVar34 = local_260.mCritical_rate_level;
        var OVar35 = local_260.mCritical_damage_rate_level;
        var OVar36 = local_260.mSpell_resistance_rate_level;
        var uVar27 = 0;
        do
        {
            pLVar19.Add(local_260.mSkillLevels[uVar27]);
            uVar27 = (uVar27) + (1);
        } while ((uVar27) != (7));
        var local_1e8_01 = local_260.mBuff_list.GetEnumerator();
        var local_360 = local_1e8_01;
        var uVar27_00 = local_360.MoveNext();
        while (uVar27_00)
        {
            var auVar37 = local_360.Current;
            var local_370 = auVar37;
            iVar14 = local_370.Key;
            auVar37 = local_360.Current;
            local_370 = auVar37;
            var auVar37_00 = local_370.Value;
            pDVar18.Add(iVar14, auVar37_00);
            uVar27_00 = local_360.MoveNext();
        }
        pLVar21 = new();
        CharacterPlacementTableStr local_1e8_02 = new()
        {
            mTableID = 0,
            mSlotNumber = 1,
            mPartyTypeEnum = EPARTY_TYPE.ENEMY_FRIEND,
            mStartRotationEnum = EDIRECTION.DIRECTION_DOWN,
            mIsActiveLeaderSkill = false,
            mLeaderSkillLevel = 1,
            mChainSkillLevelList = new(),
            mUltimate_Transcendence_Level = 0,
            mIsNexus = true,
            mEnchantLevel = 0,
            mCharacterTableID = iVar12,
            mStartPositionX = VVar2.x,
            mStartPositionY = VVar2.y,
            mLevel = uVar13,
            mNormalSkillLevelList = pLVar19,
            mNexusBuffDictionary = pDVar18,
            mEquipmentList = pLVar21,
            mNexusStatLevel_Attack = OVar31,
            mNexusStatLevel_Defense = OVar32,
            mNexusStatLevel_HP = OVar33,
            mNexusStatLevel_CriticalRate = OVar34,
            mNexusStatLevel_CriticalDamageRate = OVar35,
            mNexusStatLevel_SpellResistanceRate = OVar36,
            mAddEquipmentSkillTableIDList = pLVar17,
            mAddEquipmentStat_HP = 0,
            mAddEquipmentStat_Attack = 0,
            mAddEquipmentStat_CoopAttack = 0,
            mAddEquipmentStat_CriticalDamageRate = 0,
            mAddEquipmentStat_CriticalRate = 0,
            mAddEquipmentStat_Defense = 0,
            mAddEquipmentStat_SpellHitRate = 0,
            mAddEquipmentStat_SpellResistanceRate = 0
        };
        this_01.Add(local_1e8_02);
        index = 0;
        uVar28 = 2;
        while (true)
        {
            iVar12 = OHJMHFMPHOJ.mCharacterInfos.Count;
            if ((iVar12) <= (index))
            {
                this.MMJLINNLMFC[key] = value;
                return;
            }
            var local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
            uVar13 = local_1e8_03.mCharObj.mID;
            var GStack_6f8 = OHJMHFMPHOJ.mCharacterInfos[index];
            bVar11 = (GStack_6f8.mDeckLocation.mIsLeader) != (false);
            var local_810_00 = OHJMHFMPHOJ.mCharacterInfos[index];
            iVar12 = local_810_00.mCharObj.mSkill_leader_level;
            var local_920 = OHJMHFMPHOJ.mCharacterInfos[index];
            uVar3 = local_920.mCharObj.mUltimate_transcendence_level;
            pLVar17 = new();
            pDVar18 = new();
            var local_a30 = OHJMHFMPHOJ.mCharacterInfos[index];
            bVar10 = (local_a30.mCharObj.mChar_type) == EPvPCharacterType.NEXUS;
            EPARTY_TYPE uVar24 = EPARTY_TYPE.ENEMY_FRIEND;
            if (!(bVar10))
            {
                uVar24 = EPARTY_TYPE.ENEMY;
            }
            if ((OHJMHFMPHOJ.mCharacterInfos) == (null))
            {
                break;
            }
            local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
            fVar29 = local_1e8_03.mDeckLocation.mLocation.y;
            var iVar14_00 = local_1e8_03.mDeckLocation.mLocation.x;
            VVar2.y = local_1e8_03.mDeckLocation.mLocation.y;
            VVar2.x = local_1e8_03.mDeckLocation.mLocation.x;
            local_810 = auStack_230;
            var GStack_a78 = local_810;
            VVar2 = BattleUtility.GetReversePosition(VVar2, GStack_a78);
            GStack_6f8 = OHJMHFMPHOJ.mCharacterInfos[index];
            iVar4 = GStack_6f8.mCharObj.mLevel;
            pLVar19 = new();
            pLVar19.Clear();
            iVar26 = 0;
            while (true)
            {
                local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
                iVar15 = local_1e8_03.mCharObj.mSkillInfoList.Count;
                if ((iVar15) <= (iVar26))
                {
                    break;
                }
                local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
                GVar22 = local_1e8_03.mCharObj.mSkillInfoList[iVar26];
                if (GVar22.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
                {
                    local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
                    GVar22 = local_1e8_03.mCharObj.mSkillInfoList[iVar26];
                    pLVar19.Add(GVar22.mLevel);
                }
                iVar26 = (iVar26) + (1);
            }
            this_00 = new();
            this_00.Clear();
            iVar26 = 0;
            while (true)
            {
                local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
                iVar15 = local_1e8_03.mCharObj.mChain_skill_level_list.Count;
                if ((iVar15) <= (iVar26))
                {
                    break;
                }
                local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
                iVar15 = local_1e8_03.mCharObj.mChain_skill_level_list[iVar26];
                this_00.Add(iVar15);
                iVar26 = (iVar26) + (1);
            }
            pLVar21 = new();
            local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
            iVar15 = local_1e8_03.mCharObj.mEnchant_level;
            iVar26 = 0;
            while (true)
            {
                local_1e8_03 = OHJMHFMPHOJ.mCharacterInfos[index];
                iVar16 = local_1e8_03.mEquipments.Count;
                this_02 = OHJMHFMPHOJ.mCharacterInfos;
                if ((iVar16) <= (iVar26))
                {
                    break;
                }
                local_1e8_03 = this_02[index];
                var local_810_01 = local_1e8_03.mEquipments[iVar26];
                var GStack_6f8_02 = local_810_01;
                pLVar21.Add(GStack_6f8_02);
                iVar26 = (iVar26) + (1);
            }
            GStack_6f8 = this_02[index];
            var uVar5 = GStack_6f8.mCharObj.mCharacterStatType;
            local_810_00 = OHJMHFMPHOJ.mCharacterInfos[index];
            iVar16 = local_810_00.mCharObj.mDirectionList.Count;
            local_920 = OHJMHFMPHOJ.mCharacterInfos[index];
            var GStack_5a0 = local_920;
            var local_aa0 = Inlined.FUN_01a25344(GStack_5a0.mCharObj);

            var local_1e8_04 = new CharacterPlacementTableStr()
            {
                mCharacterTableID = uVar13,
                mStartRotationEnum = EDIRECTION.DIRECTION_DOWN,
                mLevel = iVar4,
                mLeaderSkillLevel = iVar12,
                mUltimate_Transcendence_Level = uVar3,
                mEnchantLevel = iVar15,
                mPartyTypeEnum = uVar24,
                mStartPositionX = VVar2.x,
                mStartPositionY = VVar2.y,
                mIsActiveLeaderSkill = bVar11,
                mNormalSkillLevelList = pLVar19,
                mChainSkillLevelList = this_00,
                mNexusBuffDictionary = pDVar18,
                mEquipmentList = pLVar21,
                mIsNexus = bVar10,
                mCollectionEffectApplyStatTypeEnum = uVar5,
                mCollectionEffectApplyCount = iVar16,
                mAddEquipmentSkillTableIDList = pLVar17,
                mEquipmentCostume = local_aa0,
                mAddEquipmentStat_HP = 0,
                mAddEquipmentStat_Attack = 0,
                mAddEquipmentStat_CoopAttack = 0,
                mAddEquipmentStat_CriticalDamageRate = 0,
                mAddEquipmentStat_CriticalRate = 0,
                mAddEquipmentStat_Defense = 0,
                mAddEquipmentStat_SpellHitRate = 0,
                mAddEquipmentStat_SpellResistanceRate = 0
            };
            this_01.Add(local_1e8_04);
            index = (index) + (1);
            uVar28 = (uVar28) + (1);
        }
    }

    public void LoadData_CSV_EVENTS_LIST(string NKHOBNCEKHD)
    {
        eventBannerList.Clear();
        var content = LoadCsvData(NKHOBNCEKHD, false);
        if ((content) == (null))
        {
            LogClass.DebugLogError(string.Concat("Table Load Error : ", NKHOBNCEKHD), null);
        }
        else
        {
            for (var row = 0; row < content.GetLength(0); row++)
            {
                // event_id,starts_at,ends_at,title_str,subtitle_str,background_res,icon_res
                var eventID = SafeToInt32(content[row, 0]);
                var topColor = content[row, 7].Split(";");
                var bottomColor = content[row, 8].Split(";");
                eventBannerList[eventID] = new()
                {
                    eventID = eventID,
                    startsAt = SafeToInt64(content[row, 1]),
                    endsAt = SafeToInt64(content[row, 2]),
                    titleStr = content[row, 3],
                    descriptionStr = content[row, 4],
                    backgroundRes = content[row, 5],
                    iconRes = content[row, 6],
                    titleGradientTop = new Color32(SafeToByte(topColor[0]), SafeToByte(topColor[1]), SafeToByte(topColor[2]), 255),
                    titleGradientBottom = new Color32(SafeToByte(bottomColor[0]), SafeToByte(bottomColor[1]), SafeToByte(bottomColor[2]), 255)
                };
            }
        }
        return;
    }

    public void LoadData_CSV_EVENTS_SECTIONS(string NKHOBNCEKHD)
    {
        eventSectionList.Clear();
        var content = LoadCsvData(NKHOBNCEKHD, false);
        if ((content) == (null))
        {
            LogClass.DebugLogError(string.Concat("Table Load Error : ", NKHOBNCEKHD), null);
        }
        else
        {
            for (var row = 0; row < content.GetLength(0); row++)
            {
                // event_id,section_type,section_extra_data (semicolon separated)
                var eventID = SafeToInt32(content[row, 0]);
                eventSectionList.TryAdd(eventID, new());
                eventSectionList[eventID].Add(new()
                {
                    eventID = eventID,
                    sectionType = (UI_EventView.SectionType)SafeToInt32(content[row, 1]),
                    sectionParameters = content[row, 2].Split(";"),
                    lockTrackingID = SafeToInt32(content[row, 3]),
                    lockTrackingKey = content[row, 4],
                    lockTrackingValue = content[row, 5]
                });
            }
        }
        return;
    }

    public void LoadData_CSV_EVENTS_QUESTS(string NKHOBNCEKHD)
    {
        eventQuestList.Clear();
        var content = LoadCsvData(NKHOBNCEKHD, false);
        if ((content) == (null))
        {
            LogClass.DebugLogError(string.Concat("Table Load Error : ", NKHOBNCEKHD), null);
        }
        else
        {
            for (var row = 0; row < content.GetLength(0); row++)
            {
                // event_id,quest_id,condition_mode,condition_type,required_progress
                var eventID = SafeToInt32(content[row, 0]);
                eventQuestList.TryAdd(eventID, new());
                eventQuestList[eventID].Add(new()
                {
                    eventID = eventID,
                    questID = SafeToInt32(content[row, 1]),
                    conditionMode = SafeToInt32(content[row, 2]),
                    conditionType = SafeToInt32(content[row, 3]),
                    requirement = SafeToInt32(content[row, 4])
                });
            }
        }
        return;
    }

    public void LoadData_CSV_EVENT_REWARDS(string NKHOBNCEKHD)
    {
        eventRewardList.Clear();
        var content = LoadCsvData(NKHOBNCEKHD, false);
        if ((content) == (null))
        {
            LogClass.DebugLogError(string.Concat("Table Load Error : ", NKHOBNCEKHD), null);
        }
        else
        {
            for (var row = 0; row < content.GetLength(0); row++)
            {
                // event_id,claim_id,quest_list,point_id,point_count,reward_package
                var eventID = SafeToInt32(content[row, 0]);
                eventRewardList.TryAdd(eventID, new());
                eventRewardList[eventID].Add(new()
                {
                    eventID = eventID,
                    claimID = SafeToInt32(content[row, 1]),
                    claimType = SafeToInt32(content[row, 2]),
                    questList = content[row, 3].Split(";").Select(x => SafeToInt32(x)).ToList(),
                    pointID = SafeToInt32(content[row, 4]),
                    pointReward = SafeToInt32(content[row, 5]),
                    packageReward = SafeToInt32(content[row, 6]),
                    claimLimit = SafeToInt32(content[row, 7])
                });
            }
        }
        return;
    }

    public List<GameDefineExtend.EventBannerObj> GetActiveEventBanners()
    {
        var timestamp = ServerTimeInfo.TempGetUnixTimeStamp();
        return eventBannerList.Values.Where(x => x.startsAt <= timestamp).ToList();
    }

    public List<GameDefineExtend.EventSectionObj> GetEventSections(int eventID)
    {
        if (!eventSectionList.TryGetValue(eventID, out var result)) return new();
        return result;
    }

    public GameDefineExtend.EventQuestObj GetEventQuestDetail(int eventID, int questID)
    {
        if (eventQuestList.TryGetValue(eventID, out var questList))
        {
            return questList.FirstOrDefault(x => x.questID == questID);
        }
        return new();
    }

    public GameDefineExtend.EventRewardObj GetEventClaim(int eventID, int claimID)
    {
        if (!eventRewardList.TryGetValue(eventID, out var result)) return new();
        return result.FirstOrDefault(x => x.claimID == claimID);
    }

    public Dictionary<int, EquipmentMainStr> GetEquipmentTable()
    {
        return EGNLNNPMLDC;
    }

    public WorldBossAttack GetWorldBossAttack(int DACPJPKFMAG)
    {
        if ((0) < (DACPJPKFMAG))
        {
            return this.HCPPFOKCELC[DACPJPKFMAG];
        }
        return new();
    }

    public List<WorldBoss_Rank> GetWorldBoss_Rank()
    {
        List<WorldBoss_Rank> this_00;
        bool uVar1;

        this_00 = new();
        var auStack_130 = this.AKHDGCCEAHF.GetEnumerator();
        var pDStack_c0 = auStack_130;
        uVar1 = pDStack_c0.MoveNext();
        while (true)
        {
            if (!uVar1)
            {
                return this_00;
            }
            var auStack_130_00 = pDStack_c0.Current;
            var pDStack_f0 = auStack_130_00;
            var uStack_158 = pDStack_f0.Value;
            if ((this_00) == (null))
            {
                break;
            }
            var GStack_80 = uStack_158;
            this_00.Add(GStack_80);
            uVar1 = pDStack_c0.MoveNext();
        }
        return this_00;
    }
}
