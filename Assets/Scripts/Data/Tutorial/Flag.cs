using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

namespace Tutorial
{
    public class Flag
    {
        public static bool _HGLBDMNPKPO_k__BackingField;
        public static bool _LEHCAACJOFG_k__BackingField;
        public static bool _KJEEILMGLGL_k__BackingField;
        public static bool _JEPAPJDNPFN_k__BackingField;
        public static bool _BKAPCNDHCLF_k__BackingField;
        public static bool _AFGDBEOOIAF_k__BackingField;
        public static GameDefine.EBATTLE_RESULT_TYPE _OHCDLDJMDFL_k__BackingField;
        public static bool _AMEIDMLJPNI_k__BackingField;
        public static bool _EFNADKFDPBN_k__BackingField;
        public static bool _BKMCLHGGIBM_k__BackingField;
        public static int _CJBAGJNPJBO_k__BackingField;
        public static bool _BGIEKKHOBEF_k__BackingField;
        public static GameDefine.ChapterType _JHIMBBJNAKN_k__BackingField;
        public static bool _ONHJBFHPGBH_k__BackingField;
        public static bool _GDFILIPCOFJ_k__BackingField;
        public static bool _CIBKHPKMKJI_k__BackingField;
        public static int _AOPABBLKOOF_k__BackingField;
        public static bool _AENGGCBGEOD_k__BackingField;
        public static bool _KOICNFONOCC_k__BackingField;
        public static bool _MGGKGBMBEBJ_k__BackingField;
        public static bool _AMFMMBNKAPB_k__BackingField;
        public static bool _PMHDFJMAKCL_k__BackingField;
        public static bool _HDNPFBPHOII_k__BackingField;
        public static bool _KFGMFFKJAPJ_k__BackingField;

        public static int NextTutorialID { get => _CJBAGJNPJBO_k__BackingField; set => _CJBAGJNPJBO_k__BackingField = value; }
        public static bool IsOpenning { get => _EFNADKFDPBN_k__BackingField; set => _EFNADKFDPBN_k__BackingField = value; }
        public static bool IsStepSuccess { get => _BKMCLHGGIBM_k__BackingField; set => _BKMCLHGGIBM_k__BackingField = value; }
        public static bool IsBattleStartTurn { get => _BKAPCNDHCLF_k__BackingField; set => _BKAPCNDHCLF_k__BackingField = value; }
        public static bool IsGameLogined { get => _JEPAPJDNPFN_k__BackingField; set => _JEPAPJDNPFN_k__BackingField = value; }
        public static bool IsUserPartyCanCoopAttack { get => _CIBKHPKMKJI_k__BackingField; set => _CIBKHPKMKJI_k__BackingField = value; }
        public static GameDefine.EBATTLE_RESULT_TYPE EnumBattleResult { get => _OHCDLDJMDFL_k__BackingField; set => _OHCDLDJMDFL_k__BackingField = value; }
        public static int GoalReachedCount { get => _AOPABBLKOOF_k__BackingField; }
        public static bool IsEndedOpenningBattle { get => _HDNPFBPHOII_k__BackingField; set => _HDNPFBPHOII_k__BackingField = value; }
        public static bool IsKillAndReched { get => _ONHJBFHPGBH_k__BackingField; set => _ONHJBFHPGBH_k__BackingField = value; }
        public static bool IsBattleMoveEnd { get => _AFGDBEOOIAF_k__BackingField; set => _AFGDBEOOIAF_k__BackingField = value; }
        public static bool IsUserDamaged { get => _GDFILIPCOFJ_k__BackingField; set => _GDFILIPCOFJ_k__BackingField = value; }
        public static bool IsReturnMyTurnInBattle { get => _LEHCAACJOFG_k__BackingField; set => _LEHCAACJOFG_k__BackingField = value; }
        public static bool IsValidAutoState { get => _PMHDFJMAKCL_k__BackingField; set => _PMHDFJMAKCL_k__BackingField = value; }
        public static bool IsReturnEnemyTurnInBattle { get => _KJEEILMGLGL_k__BackingField; set => _KJEEILMGLGL_k__BackingField = value; }
        public static bool IsSkipPrequelBattle { get => _KFGMFFKJAPJ_k__BackingField; set => _KFGMFFKJAPJ_k__BackingField = value; }
        public static ChapterType CurrentChapterType { get => _JHIMBBJNAKN_k__BackingField; set => _JHIMBBJNAKN_k__BackingField = value; }
        public static bool IsActiveLeaderskill { get => _AENGGCBGEOD_k__BackingField; set => _AENGGCBGEOD_k__BackingField = value; }
        public static bool IsSummonSuccess { get => _HGLBDMNPKPO_k__BackingField; set => _HGLBDMNPKPO_k__BackingField = value; }
        public static bool IsEndPowerup { get => _KOICNFONOCC_k__BackingField; set => _KOICNFONOCC_k__BackingField = value; }
        public static bool IsEndRelicsOpenEvent { get => _AMFMMBNKAPB_k__BackingField; set => _AMFMMBNKAPB_k__BackingField = value; }
        public static bool IsEndEvolution { get => _MGGKGBMBEBJ_k__BackingField; set => _MGGKGBMBEBJ_k__BackingField = value; }

        public static void Init()
        {
            Flag._HGLBDMNPKPO_k__BackingField = false;
            Flag._LEHCAACJOFG_k__BackingField = false;
            Flag._KJEEILMGLGL_k__BackingField = false;
            Flag._BKAPCNDHCLF_k__BackingField = false;
            Flag._JEPAPJDNPFN_k__BackingField = false;
            Flag._AFGDBEOOIAF_k__BackingField = false;
            Flag._AMEIDMLJPNI_k__BackingField = false;
            _BKMCLHGGIBM_k__BackingField = true;
            _JHIMBBJNAKN_k__BackingField = 0;
            _GDFILIPCOFJ_k__BackingField = false;
            _ONHJBFHPGBH_k__BackingField = false;
            _CIBKHPKMKJI_k__BackingField = false;
            _AENGGCBGEOD_k__BackingField = false;
            _KOICNFONOCC_k__BackingField = false;
            _MGGKGBMBEBJ_k__BackingField = false;
            _AMFMMBNKAPB_k__BackingField = false;
            _PMHDFJMAKCL_k__BackingField = false;
            if ((_KFGMFFKJAPJ_k__BackingField) == (false))
            {
                _OHCDLDJMDFL_k__BackingField = 0;
            }
            return;
        }

    }
}