using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TerrainUtils;
using static GameDefine;
using static UIManager;
using static UPSceneManager;

public class RealTimePvPManager : MonoSingletonT<RealTimePvPManager>
{
    private EREALTIMEPVP_STATE CMAHGBLPKCE;
    private const int KDKCGNFBGMB = 5;
    private const int BJDILFGMFEB = 4;
    public int THREEGRADEBATTLE_GRADE;
    private Dictionary<int, TCPRealTimePVPClient> PCFNFIBLOLH;
    private List<GameDefine.PvPBattleCharacterInfoStr> PKJEBJLGLLB;
    private List<GameDefine.PvPBattleCharacterInfoStr> GCHEKBPNNED;
    private List<GameDefine.PvPBattleCharacterInfoStr> HMODHCFHBMO;
    private int BIFEPFPMFGE;
    private int PFKGJBLKNCN;
    public ETURN_ORDER POLIMJIFNIF;
    private bool NAKADMPHACE;
    private float IEAKAELCGJO;
    private int OOOBOLJFIBM;
    private bool NAKJHHNEFDP;
    private bool HGAFMNLDEPM;
    private int PCKFFCLAMCM;
    private bool FBIDNGJPBIN;
    private string KBILDKMEKDO;
    private int IBGFPGOKPNK;
    private int CFCHJBIGBMB;
    private float PGLLEGNGCDC;
    private float GIMHJILHBKL;
    private bool CGCKGHJFMJB;
    private bool DBFNOLAGDNC;
    private bool FDLIJPEIECP;
    private GameDefine.RealTimeBattleRankObj KDPJEMCHICG;
    private GameDefine.RealTimeBattleRankObj OPBBDHNLDMM;
    private GameDefine.RealTimeBattleRankObj DGEOIKBJPPI;
    private GameDefine.RealTimeBattleRankObj IPPOJLLKMHE;
    private GameDefine.RealTimeBattleRankObj GPKKHGONEMF;
    private GameDefine.FriendShipBattleInfo HMLMDAFHHGA;
    private float KIFIFBKAEBA;
    private float CMDLMKCNFEE;
    private int LFJLJBMIHJA;
    private int CBLKFPHGLPO;
    private int PDBANPNNLFL;
    private int NKNBKLGFELH;
    private List<GameDefine.RealTimePvpOpenTimeInfo> GJPGNGAPKHO;
    private UI_Ready_Arena DEEECHPNBAB;
    private GameDefine.RealTimePvpRank _APMJBAAKFKE_k__BackingField;
    private GameDefine.RealTimePvpRank _BFDFKLELOME_k__BackingField;
    private int _AMAPHILEEOC_k__BackingField;

    public FriendShipBattleInfo FriendShipBattleInfo { get => HMLMDAFHHGA; }

    public enum ArenaConnectType
    {
        PUBLIC_SERVER = 0,
        PUBLIC_SERVER_AUTO = 1,
        LOCAL_SERVER = 2,
        LOCAL_SERVER_AUTO = 3
    }

    public enum EREALTIMEPVP_STATE
    {
        NONE = -1,
        MATCHING = 0,
        BATTLE = 1,
        WATCHING = 2,
        REPLAY = 3,
        DEBUG_REPLAY = 4,
        MAX = 5
    }

    public enum ETURN_ORDER
    {
        FIRST = 0,
        SECOND = 1
    }

    public enum ETCP_SERVER_TYPE
    {
        MATCHING = 0,
        BATTLE = 1,
        MAX = 2
    }

    public enum EARRANGED_CHAR_TYPE
    {
        BASE = 0,
        AUTO = 1,
        LEADER = 2
    }

    public RealTimeBattleRankObj MatchingUserInfo
    {
        get => this.GPKKHGONEMF;
    }

    public RealTimeBattleRankObj MyOrWatchUserInfo
    {
        get => this.OPBBDHNLDMM;
    }

    public int mPrevHonorPoint
    {
        get => _AMAPHILEEOC_k__BackingField;
        set => _AMAPHILEEOC_k__BackingField = value;
    }

    public RealTimePvPManager()
    {
        CMAHGBLPKCE = EREALTIMEPVP_STATE.NONE;
        THREEGRADEBATTLE_GRADE = 3;
        POLIMJIFNIF = ETURN_ORDER.SECOND;
        OOOBOLJFIBM = -1;
        PCKFFCLAMCM = -1;
        PDBANPNNLFL = -1;
        NKNBKLGFELH = -1;
        KBILDKMEKDO = string.Empty;
    }

    public void ShowRealTimePvpUI()
    {
        throw new NotImplementedException();
    }

    public void Disconnect(ETCP_SERVER_TYPE EODEHPPLFGM)
    {
        TCPRealTimePVPClient pTVar1 = PCFNFIBLOLH[(int)EODEHPPLFGM];
        pTVar1.Disconnect();
    }

    public EREALTIMEPVP_STATE GetRealTimePvpState()
    {
        return CMAHGBLPKCE;
    }

    public void Init()
    {
        SceneType UVar1;
        UPSceneManager this_00;
        Dictionary<int, TCPRealTimePVPClient> this_01;
        TCPRealTimePVPClient_Matching this_02;
        TCPRealTimePVPClient_Battle this_03;
        List<PvPBattleCharacterInfoStr> pLVar2;
        List<RealTimePvpOpenTimeInfo> this_04;

        this_00 = UPSceneManager.Instance;
        UVar1 = this_00.LoadSceneCompleteType;
        if ((UVar1) != (SceneType.BattleLoading))
        {
            if ((this.PCFNFIBLOLH) == (null))
            {
                this_01 = new();
                this.PCFNFIBLOLH = this_01;
                this_02 = new();
                this_02.Init();
                this.PCFNFIBLOLH.Add(0, this_02);
                this_03 = new();
                this_03.Init();
                this.PCFNFIBLOLH.Add(1, this_03);
            }
            if ((this.PKJEBJLGLLB) == (null))
            {
                pLVar2 = new();
                this.PKJEBJLGLLB = pLVar2;
                pLVar2 = new();
                this.GCHEKBPNNED = pLVar2;
                pLVar2 = new();
                this.HMODHCFHBMO = pLVar2;
            }
            if ((this.GJPGNGAPKHO) == (null))
            {
                this_04 = new();
                this.GJPGNGAPKHO = this_04;
            }
            this.PKJEBJLGLLB.Clear();
            this.GCHEKBPNNED.Clear();
            this.HMODHCFHBMO.Clear();
            this.PFKGJBLKNCN = -(1);
            this.POLIMJIFNIF = ETURN_ORDER.SECOND;
            this.CGCKGHJFMJB = false;
            this.PGLLEGNGCDC = 0.0f;
            this.GIMHJILHBKL = 0.0f;
            this.KIFIFBKAEBA = 0.0f;
            this.CMDLMKCNFEE = 0.0f;
            this.LFJLJBMIHJA = 0;
            this.CBLKFPHGLPO = 0;
            this.NAKADMPHACE = false;
            this.NAKJHHNEFDP = false;
            this.HGAFMNLDEPM = false;
            this.FBIDNGJPBIN = false;
            this.CMAHGBLPKCE = EREALTIMEPVP_STATE.NONE;
            this.BIFEPFPMFGE = -(1);
            this.NKNBKLGFELH = -(1);
            this.IEAKAELCGJO = 0.0f;
            this.OOOBOLJFIBM = -(1);
            this.PCKFFCLAMCM = -(1);
            this.DEEECHPNBAB = null;
        }
        return;
    }

    public void Reset()
    {
        this.CancelMatching();
        if ((this.CMAHGBLPKCE) != EREALTIMEPVP_STATE.MATCHING)
        {
            if ((this.CMAHGBLPKCE) != EREALTIMEPVP_STATE.BATTLE)
            {
                return;
            }
            this.Disconnect(ETCP_SERVER_TYPE.BATTLE);
        }
        this.Disconnect(ETCP_SERVER_TYPE.MATCHING);
        return;
    }

    public void CancelMatching()
    {
        bool bVar2;
        UI_Arena_Matching.eSTATE UVar3;
        UIManager pUVar4;
        BaseSubUI pBVar5;
        UI_Goodwill_Battle_Request_Popup this_00;
        UI_Arena_Matching this_01;
        ChatManager this_02;

        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Goodwill_Battle_Request_Popup) as UI_Goodwill_Battle_Request_Popup;
        bVar2 = this_00 != null;
        if (bVar2)
        {
            this_00.ClickCancel();
        }
        pUVar4 = UIManager.Instance;
        pBVar5 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Arena_Matching);
        bVar2 = pBVar5 != null;
        if (!(bVar2))
        {
            return;
        }
        pUVar4 = UIManager.Instance;
        this_01 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Arena_Matching) as UI_Arena_Matching;
        UVar3 = this_01.GetState();
        if ((UVar3) == (UI_Arena_Matching.eSTATE.FRIENDSHIP_WAITING))
        {
            this_02 = ChatManager.Instance;
            this_02.SendFriendShipRealtimePvp(TCPRealTimePVPDefine.EFRIEND_SHIP_REALTIME_PVP_TYPE.BATTLE_REQUEST_CANCEL, GameDefine.FRIENDLY_PVP_TYPE.NONE);
        }
        pUVar4 = UIManager.Instance;
        if ((pUVar4) != (null))
        {
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Arena_Matching);
            return;
        }
    }


    public void MatchingUserDisConnected()
    {
        throw new NotImplementedException();
    }

    public List<GameDefine.RealTimePvpOpenTimeInfo> GetListOpenTimeInfo()
    {
        return this.GJPGNGAPKHO;
    }

    public bool IsArenaOpen()
    {
        int iVar1;
        int iVar2;
        RealTimePvpOpenTimeInfo GVar3;
        int index;
        DateTime local_48;

        local_48 = ServerTimeInfo.GetServerCurrentTime(false);
        iVar1 = local_48.Hour; // probably not correct btw.
        index = 0;
        do
        {
            iVar2 = this.GJPGNGAPKHO.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            GVar3 = this.GJPGNGAPKHO[index];
            if ((GVar3.mStartTime) <= (iVar1))
            {
                GVar3 = this.GJPGNGAPKHO[index];
                if ((iVar1) < (GVar3.mEntTime))
                {
                    return true;
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetOpenTimeList(List<object> EPMMNJCLKLD)
    {
        RealTimePvpOpenTimeInfo item;
        int iVar2;
        int iVar3;
        List<object> this_00;
        object pDVar4;
        int index;

        this.GJPGNGAPKHO.Clear();
        if (EPMMNJCLKLD != null)
        {
            iVar2 = EPMMNJCLKLD.Count;
            if (iVar2 != 0 && 0 < iVar2)
            {
                index = 0;
                do
                {
                    this_00 = EPMMNJCLKLD[index] as List<object>;
                    pDVar4 = this_00[0];
                    iVar2 = Convert.ToInt32(pDVar4);
                    pDVar4 = this_00[1];
                    iVar3 = Convert.ToInt32(pDVar4);
                    if ((iVar2) != (-(1)))
                    {
                        item.mEntTime = iVar3;
                        item.mStartTime = iVar2;
                        this.GJPGNGAPKHO.Add(item);
                    }
                    index = (index) + (1);
                    iVar2 = EPMMNJCLKLD.Count;
                } while ((index) < (iVar2));
            }
        }
        return;
    }

    public void Send(RealTimePvPManager.ETCP_SERVER_TYPE EODEHPPLFGM, TCPRealTimePVPData ACDGBFAHHAO)
    {
        TCPRealTimePVPClient this_00;
        this_00 = this.PCFNFIBLOLH[(int) EODEHPPLFGM];
        this_00.Send(ACDGBFAHHAO);
        return;
    }

    public void ShowArenaBlock()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Arena_Block);
        this.PGLLEGNGCDC = 0.0f;
        return;
    }

    public int GetBattleCommandIndex()
    {
        return this.LFJLJBMIHJA;
    }

    internal bool GetThreeGradeBattle()
    {
        throw new NotImplementedException();
    }

    public void Awake()
    {
        GameObject target;

        target = this.gameObject;
        GameObject.DontDestroyOnLoad(target);
        return;
    }

    public void OnApplicationPause(bool PHFCNFINDBI)
    {
        TCPRealTimePVPClient this_00;
        int key;
        Dictionary<int, TCPRealTimePVPClient> this_01;

        this_01 = this.PCFNFIBLOLH;
        if ((this_01) != (null))
        {
            key = 0;
            while (true)
            {
                this_00 = this_01[key];
                this_00.OnApplicationPause(PHFCNFINDBI);
                if ((key) == (1))
                {
                    break;
                }
                this_01 = this.PCFNFIBLOLH;
                key = (key) + (1);
            }
        }
        if (PHFCNFINDBI)
        {
            CancelMatching();
            return;
        }
        return;
    }

    public new void OnApplicationQuit()
    {
        TCPRealTimePVPClient pTVar1;
        int key;
        Dictionary<int, TCPRealTimePVPClient> this_00;

        CancelMatching();
        this_00 = this.PCFNFIBLOLH;
        if ((this_00) != (null))
        {
            key = 0;
            while (true)
            {
                pTVar1 = this_00[key];
                pTVar1.OnApplicationQuit();
                if ((key) == (1))
                {
                    break;
                }
                this_00 = this.PCFNFIBLOLH;
                key = (key) + (1);
            }
        }
        return;
    }

    public void Update()
    {
        // this is converted, but to avoid a bunch of NotImplementedException on each Update,
        // will comment it out for now.
        /*
        TCPRealTimePVPClient this_00;
        int key;
        Dictionary<int, TCPRealTimePVPClient> this_01;

        this_01 = this.PCFNFIBLOLH;
        if ((this_01) != (null))
        {
            key = 0;
            while (true)
            {
                this_00 = this_01[key];
                this_00.OnUpdate();
                if ((key) == (1))
                {
                    break;
                }
                this_01 = this.PCFNFIBLOLH;
                key = (key) + (1);
            }
        }
        this.UpdateArrangeWaitingTime();
        this.UpdateBattleTurnWaitingTime();
        this.UpdateArenaBlock();
        this.UpdateCharArrangeOverTime();
        if (((this.FBIDNGJPBIN) != (false)) && ((this.NAKJHHNEFDP) == (false)))
        {
            this.FBIDNGJPBIN = false;
            this.EndRealTimePvp();
            return;
        }
        return;
        */
    }

    public List<ArrangedChar> GetUserArrangedCharList()
    {
        float fVar1;
        bool bVar16;
        int iVar17;
        List<ArrangedChar> this_00;
        int index;
        float iVar18;
        PvPBattleCharacterInfoStr GStack_7c8;
        PvPBattleCharacterInfoStr GStack_6b8;
        PvPBattleCharacterInfoStr GStack_5a8;
        PvPBattleCharacterInfoStr GStack_498;
        PvPBattleCharacterInfoStr local_388;
        NexusObj local_270;
        ArrangedChar local_178;

        this_00 = new();
        index = 0;
        while (true)
        {
            iVar17 = this.PKJEBJLGLLB.Count;
            if ((iVar17) <= (index))
            {
                return this_00;
            }
            local_388 = this.PKJEBJLGLLB[index];
            iVar17 = local_388.mCharObj.mUID;
            GStack_498 = this.PKJEBJLGLLB[index];
            local_270 = GStack_498.mNexusObj;
            GStack_5a8 = this.PKJEBJLGLLB[index];
            fVar1 = GStack_5a8.mDeckLocation.mLocation.x;
            GStack_6b8 = this.PKJEBJLGLLB[index];
            iVar18 = GStack_6b8.mDeckLocation.mLocation.y;
            GStack_7c8 = this.PKJEBJLGLLB[index];
            bVar16 = (GStack_7c8.mDeckLocation.mIsLeader) != (false);
            if ((this_00) == (null))
            {
                break;
            }
            local_178 = new();
            local_178.mCharUid = iVar17;
            local_178.mCharObj = local_388.mCharObj;
            local_178.mX = (int)fVar1;
            local_178.mY = (int)iVar18;
            local_178.mIsNexus = false;
            local_178.mNexusObj = local_270;
            local_178.mIsFriend = false;
            local_178.mPartyTypeForBattleTool = EPARTY_TYPE.NEUTRAL;
            local_178.mIsLeader = bVar16;
            this_00.Add(local_178);
            index = (index) + (1);
        }
        return this_00;
    }

    internal bool GetMatchingUserDungeonLoadingComplete()
    {
        throw new NotImplementedException();
    }

    internal List<EquipmentObj> GetUserInstalledEquipList(int FCPIJADDPDE)
    {
        throw new NotImplementedException();
    }

    public bool GetDoingSynchronization()
    {
        return this.NAKJHHNEFDP;
    }

    public RealTimePvPManager.ETURN_ORDER GetTurnOrder()
    {
        return this.POLIMJIFNIF;
    }

    public bool GetFriendShipBattle()
    {
        return this.DBFNOLAGDNC;
    }

    public string GetBattleRoomName()
    {
        return this.KBILDKMEKDO;
    }

    public bool GetMatchingUserDisconnected()
    {
        return this.NAKADMPHACE;
    }

    public void EnableTurnBattleRule()
    {
        int AGPPIFAPBJM;
        EPARTY_TYPE KEKGGPKAPND;
        BattlePartyManager this_00;
        BattleRule this_01;
        BattleParty this_02;
        UI_Battle this_03;

        this.CMDLMKCNFEE = 0.0f;
        this.SendBattleCheck();
        this.ShowArenaWaitingTimeUI(true);
        this_00 = BattlePartyManager.Instance;
        this_01 = BattleRule.Instance;
        AGPPIFAPBJM = this_01.GetCurrentTurnPartyUID();
        this_02 = this_00.GetPartyByUID(AGPPIFAPBJM);
        this_03 = UI_Battle.Instance;
        KEKGGPKAPND = this_02.GetPartyType();
        this_03.SetArenaWaitingTime(KEKGGPKAPND, 1.0f);
        return;
    }

    public void EndTurnBattleRule()
    {
        this.ShowArenaWaitingTimeUI(false);
        return;
    }

    public void StartTurnBattleRule()
    {
        if (((this.CMAHGBLPKCE) == EREALTIMEPVP_STATE.BATTLE) && ((this.NAKADMPHACE) != (false)))
        {
            this.ChangeMatchingUserControlType(BattleController.EControlType.AI);
            return;
        }
        return;
    }

    public void ChangeMatchingUserControlType(BattleController.EControlType EODEHPPLFGM)
    {
        int iVar1;
        BattlePartyManager pBVar2;
        BattleParty pBVar3;
        int IDMNGAEOCBB;

        pBVar2 = BattlePartyManager.Instance;
        pBVar3 = pBVar2.GetEnemyParty();
        if ((pBVar3) != (null))
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetEnemyParty();
            pBVar3.ChangeControlType(EODEHPPLFGM);
            IDMNGAEOCBB = 0;
            while (true)
            {
                pBVar2 = BattlePartyManager.Instance;
                iVar1 = pBVar2.GetEnemyFriendPartyCount();
                if ((iVar1) <= (IDMNGAEOCBB))
                {
                    break;
                }
                pBVar2 = BattlePartyManager.Instance;
                pBVar3 = pBVar2.GetEnemyFriendPartyByIndex(IDMNGAEOCBB);
                pBVar3.ChangeControlType(EODEHPPLFGM);
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
        }
        return;
    }

    public void SendBattleCheck()
    {
        throw new NotImplementedException();
    }

    public void ShowArenaWaitingTimeUI(bool ONABENKMFJP)
    {
        int AGPPIFAPBJM;
        EPARTY_TYPE GVar1;
        BattlePartyManager this_00;
        BattleRule this_01;
        BattleParty this_02;
        UI_Battle this_03;

        this_00 = BattlePartyManager.Instance;
        this_01 = BattleRule.Instance;
        AGPPIFAPBJM = this_01.GetCurrentTurnPartyUID();
        this_02 = this_00.GetPartyByUID(AGPPIFAPBJM);
        GVar1 = this_02.GetPartyType();
        if (GVar1 != (GameDefine.EPARTY_TYPE.USER))
        {
            GVar1 = this_02.GetPartyType();
            if (GVar1 != (GameDefine.EPARTY_TYPE.ENEMY))
            {
                return;
            }
        }
        this_03 = UI_Battle.Instance;
        this_03.ShowArenaWaitingTime(ONABENKMFJP);
        return;
    }

    internal bool IsAutoConnect()
    {
        throw new NotImplementedException();
    }

    public void ResetFriendShipBattle()
    {
        this.DBFNOLAGDNC = false;
        return;
    }

    public void ResetThreeGradeBattle()
    {
        this.FDLIJPEIECP = false;
        return;
    }

    public void DebugReplayRealTimePvP(byte[] DJAGLOHJFKI)
    {
        TCPRealTimePVPClient this_00;

        this.Init();
        this.CMAHGBLPKCE = EREALTIMEPVP_STATE.DEBUG_REPLAY;
        this_00 = this.PCFNFIBLOLH[1];
        this_00.SetReplayData(DJAGLOHJFKI);
        return;
    }

    public void ReplayRealTimePvP(string BHCHLJOKDLC, byte[] DJAGLOHJFKI, string POHLJIFLMCP)
    {
        TCPRealTimePVPClient pTVar1;

        this.Init();
        this.CMAHGBLPKCE = EREALTIMEPVP_STATE.REPLAY;
        this.OPBBDHNLDMM.mUserId = BHCHLJOKDLC;
        this.KBILDKMEKDO = POHLJIFLMCP;
        pTVar1 = this.PCFNFIBLOLH[1];
        pTVar1.SetReplayData(DJAGLOHJFKI);
        pTVar1 = this.PCFNFIBLOLH[1];
        pTVar1.SetCryptoKey(POHLJIFLMCP);
        return;
    }

    public void ReStartRealTimePvP()
    {
        throw new NotImplementedException();
    }

    public void HideArenaBlock()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Arena_Block);
        this.PGLLEGNGCDC = 0.0f;
        return;
    }

    public void SetCharBanMy(int MONJFKNKBEP)
    {
        throw new NotImplementedException();
    }

    public String GetCharBanText(int MONJFKNKBEP)
    {
        TableManager pTVar2;
        string pSVar3;
        string BCLIJBDDECA;

        if ((0) < (MONJFKNKBEP))
        {
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetCharacterName(MONJFKNKBEP);
            pTVar2 = TableManager.Instance;
            BCLIJBDDECA = pTVar2.GetDescription("arena_0228");
            pSVar3 = UtilityClass.StrFormat(BCLIJBDDECA, pSVar3);
            return pSVar3;
        }
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("arena_0227");
        return pSVar3;
    }

    public void Receive_FriendShipBattle(Dictionary<string, object> GDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    internal void RequestFriendShipBattle(long mUserId, string mUserGlobalId, FRIENDLY_PVP_TYPE nORMAL)
    {
        throw new NotImplementedException();
    }
}
