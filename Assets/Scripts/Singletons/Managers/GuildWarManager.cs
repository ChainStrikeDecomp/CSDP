using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static Goto.ToMove;
using static UPResourceManager;
using static UPSceneManager;

public class GuildWarManager : MonoSingletonT<GuildWarManager>
{
    private GameDefine.GuildBattleCommonInfo LPJPEEOGLEJ;
    private GameDefine.GuildBattleStepReserve MCKHONECKGD;
    private GameDefine.GuildBattleStepReady GCFCKGGKNIE;
    private GameDefine.GuildBattleStepBattle PGOPODCMGKG;
    private GameDefine.GuildBattleReserveLineup EEDBHLIOGJD;
    private GameDefine.BattleListData HPDAMBHJEOD;
    private GameDefine.GuildBattleStart KLBDJKANMNG;
    private GameDefine.GuildBattleEnd ALKENAJPCPN;
    public eSCREEN_TYPE mScreenType;
    public eSTEP_TYPE mNetworkCurrentStep;
    public eSTEP_TYPE mNetworkNextStep;
    public GameDefine.ECHAR_ATTACK_RANGE_TYPE mGuildWarStoneType;
    public GameDefine.OpponentGuardStone mOpponentGuardStoneInfo;
    public GameDefine.DestroyGuardStone mDestroyGuardStoneInfo;
    public bool mIsGuildBattleClickBackButton;
    public bool mIsOverTime;
    public bool mPerviousLobby;
    private int AAOJKNIIHDJ;
    public bool mStopPacket;
    public bool mPractice;

    public enum eSCREEN_TYPE
    {
        NONE = 0,
        RESERVATION_READY = 1,
        RESERVATION_WAIT = 2,
        MATCHING_READY = 3,
        BATTLE_READY = 4,
        BATTLE = 5,
        TEMP = 6
    }

    public enum eSTEP_TYPE
    {
        SEASON_START_BEFORE = 0,
        RESERVE = 1,
        BATTLE_READY = 2,
        BATTLE = 3,
        FINISH = 4,
        WINBYDEFAULT = 10,
        NONE = 999999
    }

    public enum eChangeScreen_ActionType
    {
        NONE = 0,
        MEMBER_POPUP = 1,
        BATTLE_EXIT = 2,
        BATTLE_EXIT_REGAME = 3
    }

    public void Awake()
    {
        GameObject target;
        target = this.gameObject;
        DontDestroyOnLoad(target);
        return;
    }

    public GuildWarManager()
    {
        this.mNetworkCurrentStep = eSTEP_TYPE.NONE;
        this.mNetworkNextStep = eSTEP_TYPE.NONE;
    }

    public void ChangeScreen(GuildWarManager.eSCREEN_TYPE CDHGFNIGNBG, bool MBIFLMCOLOE)
    {
        UIManager this_01;
        UPSceneManager this_02;

        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this_02 = UPSceneManager.Instance;
        this_02.BeginFade(() =>
        {
            string MIKHKKCGIMP;
            SceneType UVar1;
            UIManager this_00;
            UPSceneManager pUVar2;
            int uVar3;
            eSCREEN_TYPE iVar4;
            ActionPack HOEKIKJFBFP;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            pUVar2 = UPSceneManager.Instance;
            UVar1 = pUVar2.CurrentSceneType;
            if ((UVar1) == (UPSceneManager.SceneType.Battle))
            {
                iVar4 = CDHGFNIGNBG;
                if (((iVar4) == eSCREEN_TYPE.BATTLE) && ((MBIFLMCOLOE) != (false)))
                {
                    uVar3 = 0x3;
                    iVar4 = eSCREEN_TYPE.BATTLE;
                }
                else
                {
                    uVar3 = 0x2;
                }
                HOEKIKJFBFP = new()
                {
                    mType = Goto.Type.GUILD_BATTLE,
                    mValue1 = uVar3,
                    mValue2 = (int) iVar4
                };
                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.GUILD_WAR);
                return;
            }
            pUVar2 = UPSceneManager.Instance;
            MIKHKKCGIMP = "Guild_lobby";
            pUVar2.LoadSceneLobbyOther(MIKHKKCGIMP, () =>
            {
                UIManager this_00;
                UI_Guild_Battle this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Guild_Battle) as UI_Guild_Battle;
                this_01.ScreenChange(CDHGFNIGNBG);
                return;
            });
            return;
        }, 0.1f, true, GameDefine.ELOADING_DESCRIPTION_TYPE.GUILD_WAR);
        return;
    }

    public GuildWarManager.eSCREEN_TYPE GetCurrentStepType()
    {
        GuildWarManager pAVar1;
        GuildWarManager pAVar2;
        GuildWarManager.eSCREEN_TYPE GVar1;

        pAVar1 = GuildWarManager.Instance;
        GVar1 = GuildWarManager.eSCREEN_TYPE.NONE;
        switch (pAVar1.LPJPEEOGLEJ.mCurrentStep)
        {
            case 0:
                pAVar2 = GuildWarManager.Instance;
                GVar1 = GuildWarManager.eSCREEN_TYPE.RESERVATION_READY;
                if ((pAVar2.MCKHONECKGD.mReserved) != (0))
                {
                    GVar1 = GuildWarManager.eSCREEN_TYPE.RESERVATION_WAIT;
                }
                break;
            case 1:
            case 4:
            case 10:
                GVar1 = GuildWarManager.eSCREEN_TYPE.MATCHING_READY;
                break;
            case 2:
                GVar1 = GuildWarManager.eSCREEN_TYPE.BATTLE_READY;
                break;
            case 3:
                GVar1 = GuildWarManager.eSCREEN_TYPE.BATTLE;
                break;
        }
        return GVar1;
    }

    public void ParseGuildBattleMain(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        bool bVar3;
        int iVar4;
        object pUVar5;
        Dictionary<string, object> pDVar6;
        UserInfo this_00;
        TableManager pTVar7;
        List<GameDefine.OpponentGuardStone> pLVar9;
        long INDNKFEEBAG;
        double dVar12;
        GameDefine.GuildBattleStepReady GVar13;
        GameDefine.GuildBattleCommonInfo GStack_c0;
        TimeSpan local_48;

        bVar3 = GDCDAPAAKAG.ContainsKey("guild_battle_common_info_obj");
        if (bVar3)
        {
            pUVar5 = GDCDAPAAKAG["guild_battle_common_info_obj"];
            if ((pUVar5) != (null))
            {
                pDVar6 = GDCDAPAAKAG["guild_battle_common_info_obj"] as Dictionary<string, object>;
                GStack_c0 = ServerObjectParser.ParseGuildBattleCommonInfoObj(pDVar6);
                this.LPJPEEOGLEJ = GStack_c0;
            }
        }
        this.ParseGuildBattleStepReserveObj(GDCDAPAAKAG);
        bVar3 = GDCDAPAAKAG.ContainsKey("guild_battle_step_ready_obj");
        if (bVar3)
        {
            pUVar5 = GDCDAPAAKAG["guild_battle_step_ready_obj"];
            if ((pUVar5) != (null))
            {
                pDVar6 = GDCDAPAAKAG["guild_battle_step_ready_obj"] as Dictionary<string, object>;
                GVar13 = ServerObjectParser.ParseGuildBattleStepReadyObj(pDVar6);
                this.GCFCKGGKNIE = GVar13;
                GVar13.GuardStoneList.Sort((LGMPNDOONNL, OAFDACCHLCL) =>
                {
                    if (LGMPNDOONNL.mID < OAFDACCHLCL.mID) return -1;
                    return OAFDACCHLCL.mID < LGMPNDOONNL.mID ? 1 : 0;
                });
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("guild_battle_step_battle_obj");
        if (bVar3)
        {
            pUVar5 = GDCDAPAAKAG["guild_battle_step_battle_obj"];
            if ((pUVar5) != (null))
            {
                pDVar6 = GDCDAPAAKAG["guild_battle_step_battle_obj"] as Dictionary<string, object>;
                var GStack_c0_1 = ServerObjectParser.ParseGuildBattleStepBattleObj(pDVar6);
                this.PGOPODCMGKG = GStack_c0_1;
                pLVar9 = this.PGOPODCMGKG.mOpponentGuardStoneList;
                pLVar9.Sort((LGMPNDOONNL, OAFDACCHLCL) =>
                {
                    if (LGMPNDOONNL.mID < OAFDACCHLCL.mID) return -1;
                    return OAFDACCHLCL.mID < LGMPNDOONNL.mID ? 1 : 0;
                });
                pLVar9 = this.PGOPODCMGKG.mMyGuardStoneList;
                pLVar9.Sort((LGMPNDOONNL, OAFDACCHLCL) =>
                {
                    if (LGMPNDOONNL.mID < OAFDACCHLCL.mID) return -1;
                    return OAFDACCHLCL.mID < LGMPNDOONNL.mID ? 1 : 0;
                });
            }
        }
        iVar1 = this.LPJPEEOGLEJ.mClearCharacter;
        iVar4 = this.LPJPEEOGLEJ.mNextStep;
        this.mNetworkCurrentStep = (eSTEP_TYPE) this.LPJPEEOGLEJ.mCurrentStep;
        this.mNetworkNextStep = (eSTEP_TYPE) iVar4;
        if ((iVar1) == (1))
        {
            this_00 = UserInfo.Instance;
            this_00.ResetGuildWarCharacterDie();
        }
        iVar1 = this.LPJPEEOGLEJ.mDay;
        iVar4 = LocalPlayerData.GetInt(LocalPlayerData.Type.LAST_GUILD_BATTLE_DAY);
        if ((iVar1) != (iVar4))
        {
            iVar4 = this.LPJPEEOGLEJ.mDay;
            LocalPlayerData.SetData_3(LocalPlayerData.Type.LAST_GUILD_BATTLE_DAY, iVar4);
            LocalPlayerData.SetData_1(LocalPlayerData.Type.GUILD_WAR_FX_START, false);
        }
        pTVar7 = TableManager.Instance;
        bVar3 = pTVar7.IsBlockedFunctionControl("guildBattleRePacket");
        if (bVar3)
        {
            INDNKFEEBAG = this.LPJPEEOGLEJ.mNextStepRemainSecond;
            local_48 = ServerTimeInfo.TempGetRemainTimeSpan(INDNKFEEBAG);
            dVar12 = local_48.Seconds;
            if ((dVar12) <= (-(1.0f)))
            {
                this.AAOJKNIIHDJ = (this.AAOJKNIIHDJ) + (1);
            }
            else
            {
                this.AAOJKNIIHDJ = 0;
                this.mStopPacket = false;
            }
            pTVar7 = TableManager.Instance;
            iVar4 = pTVar7.GetBlockedFunctionControlInt("guildBattleRePacket");
            if ((iVar4) != (-(1)))
            {
                iVar1 = this.AAOJKNIIHDJ;
                pTVar7 = TableManager.Instance;
                iVar4 = pTVar7.GetBlockedFunctionControlInt("guildBattleRePacket");
                if ((iVar4) < (iVar1))
                {
                    this.mStopPacket = true;
                }
            }
        }
        return;
    }

    public void ParseGuildBattleStepReserveObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        byte bVar1;
        bool bVar2;
        object pUVar3;
        Dictionary<string, object> GDCDAPAAKAG_00;
        GameDefine.GuildBattleStepReserve GStack_b8;

        if ((GDCDAPAAKAG) != (null))
        {
            bVar2 = GDCDAPAAKAG.ContainsKey("guild_battle_step_reserve_obj");
            if (bVar2)
            {
                pUVar3 = GDCDAPAAKAG["guild_battle_step_reserve_obj"];
                if ((pUVar3) != (null))
                {
                    GDCDAPAAKAG_00 = GDCDAPAAKAG["guild_battle_step_reserve_obj"] as Dictionary<string, object>;
                    GStack_b8 = ServerObjectParser.ParseGuildBattleStepReserveObj(GDCDAPAAKAG_00);
                    this.MCKHONECKGD = GStack_b8;
                }
            }
            return;
        }
    }

    public void UpdateSword(int FDJGGHMGLID, int IOBILIFMAEN)
    {
        this.LPJPEEOGLEJ.mStoneTicket = FDJGGHMGLID;
        this.LPJPEEOGLEJ.mGodTicket = IOBILIFMAEN;
        return;
    }

    public String GetStoneName()
    {
        int uVar1;
        TableManager pTVar2;
        string BCLIJBDDECA;
        string pSVar4;

        var opts = new string[] { "rook_name", "bishop_name", "king_name", "knight_name", "queen_name" };

        uVar1 = ((int)this.mGuildWarStoneType) - (1);
        if ((uVar1) < (5))
        {
            pSVar4 = opts[uVar1];
        }
        else
        {
            pSVar4 = string.Empty;
        }
        pTVar2 = TableManager.Instance;
        BCLIJBDDECA = pTVar2.GetDescription("guild_battle_01");
        pTVar2 = TableManager.Instance;
        pSVar4 = pTVar2.GetDescription(pSVar4);
        pSVar4 = UtilityClass.StrFormat(BCLIJBDDECA, pSVar4);
        return pSVar4;
    }

    public OpponentGuardStone GetEnemyGuildWarStoneInfo()
    {
        return this.mOpponentGuardStoneInfo;
    }

    public GuildBattleStepBattle GetGuildBattleStepBattle()
    {
        return this.PGOPODCMGKG;
    }

    public GuildBattleCommonInfo GetGuildBattleCommonInfo()
    {
        return this.LPJPEEOGLEJ;
    }

    internal GuildBattleEnd GetGuildBattleEnd()
    {
        throw new NotImplementedException();
    }

    internal GuildBattleStart GetGuildBattleStart()
    {
        throw new NotImplementedException();
    }

    internal EBATTLE_RESULT_TYPE GetResult(Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    internal void ParseGuildBattleEnd(Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }
}