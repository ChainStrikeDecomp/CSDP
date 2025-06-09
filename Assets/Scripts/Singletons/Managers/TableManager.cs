using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static GameDefine.LobbyIconOrder;
using static GameDefine;
using Newtonsoft.Json.Linq;
using System.Linq;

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
    private Dictionary<string, GameDefine.DescriptionTableStr> OPGEHBMFCID;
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
    private List<GameDefine.TrainingMissionStr> PODCKFOCBDD;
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
        MAX_COUNT = 122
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

        return;
    }


    private new void OnDestroy()
    {
        throw new NotImplementedException();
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
}
