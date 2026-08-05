using System.Collections.Generic;
using static GameDefine;

public class TCPRealTimePVPData_EndGame : TCPRealTimePVPData
{
    public TCPRealTimePVPData_EndGame() : base()
    {
        bool bVar1;
        EBATTLE_RESULT_TYPE GVar2;
        int iVar3;
        RealTimePvPManager.ETURN_ORDER RVar4;
        BattleRule this_00;
        RealTimePvPManager pRVar5;
        BattlePartyManager pBVar6;
        int local_88_1;
        BattleParty pBVar8;
        int iVar10;
        Dictionary<string, object> pDVar11;
        RealTimeBattleRankObj local_88;
        int local_44;

        this.KPHMNHJPJKM = 0xc9;
        this_00 = BattleRule.Instance;
        GVar2 = this_00.GetBattleResultTypeEnum();
        if ((GVar2) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pDVar11 = this.KNEBDOMGANF;
            pRVar5 = RealTimePvPManager.Instance;
            local_88 = pRVar5.MyOrWatchUserInfo;
            pDVar11["win_user_gid"] = local_88.mUserId;
            pRVar5 = RealTimePvPManager.Instance;
            bVar1 = pRVar5.IsAutoConnect();
            pDVar11 = this.KNEBDOMGANF;
            if (bVar1)
            {
                pDVar11["win_user_kill_char_count"] = 0;
                pDVar11 = this.KNEBDOMGANF;
                local_44 = 0;
                pDVar11["win_user_die_char_count"] = local_44;
                pDVar11 = this.KNEBDOMGANF;
                if ((pDVar11) != (null))
                {
                    pDVar11["win_user_kill_nexus"] = 0;
                    return;
                }
                return;
            }
            pBVar6 = BattlePartyManager.Instance;
            local_88.mRank = pBVar6.GetTotalEnemyKillCount();
            pDVar11["win_user_kill_char_count"] = local_88;
            pDVar11 = this.KNEBDOMGANF;
            pBVar6 = BattlePartyManager.Instance;
            pBVar8 = pBVar6.GetUserParty();
            local_44 = pBVar8.GetDeadMemberCount(true);
            pDVar11["win_user_die_char_count"] = local_44;
            iVar10 = 0;
            do
            {
                pBVar6 = BattlePartyManager.Instance;
                iVar3 = pBVar6.GetEnemyFriendPartyCount();
                if ((iVar3) <= (iVar10))
                {
                    local_88_1 = 0;
                    pDVar11 = this.KNEBDOMGANF;
                    if ((pDVar11) != (null))
                    {
                        pDVar11["win_user_kill_nexus"] = local_88_1;
                        return;
                    }
                    return;
                }
                pBVar6 = BattlePartyManager.Instance;
                pBVar8 = pBVar6.GetEnemyFriendPartyByIndex(iVar10);
                bVar1 = pBVar8.IsNexusDead();
                iVar10 = (iVar10) + (1);
            } while (!(bVar1));
        }
        else
        {
            pRVar5 = RealTimePvPManager.Instance;
            bVar1 = pRVar5.IsAutoConnect();
            if (bVar1)
            {
                pRVar5 = RealTimePvPManager.Instance;
                RVar4 = pRVar5.GetTurnOrder();
                if ((RVar4) == (RealTimePvPManager.ETURN_ORDER.FIRST))
                {
                    pDVar11 = this.KNEBDOMGANF;
                    pRVar5 = RealTimePvPManager.Instance;
                    local_88 = pRVar5.MyOrWatchUserInfo;
                    pDVar11["win_user_gid"] = local_88.mUserId;
                    pRVar5 = RealTimePvPManager.Instance;
                    bVar1 = pRVar5.IsAutoConnect();
                    pDVar11 = this.KNEBDOMGANF;
                    if (bVar1)
                    {
                        pDVar11["win_user_kill_char_count"] = 0;
                        pDVar11 = this.KNEBDOMGANF;
                        local_44 = 0;
                        pDVar11["win_user_die_char_count"] = local_44;
                        pDVar11 = this.KNEBDOMGANF;
                        if ((pDVar11) != (null))
                        {
                            pDVar11["win_user_kill_nexus"] = 0;
                            return;
                        }
                        return;
                    }
                    pBVar6 = BattlePartyManager.Instance;
                    local_88.mRank = pBVar6.GetTotalEnemyKillCount();
                    pDVar11["win_user_kill_char_count"] = local_88;
                    pDVar11 = this.KNEBDOMGANF;
                    pBVar6 = BattlePartyManager.Instance;
                    pBVar8 = pBVar6.GetUserParty();
                    local_44 = pBVar8.GetDeadMemberCount(true);
                    pDVar11["win_user_die_char_count"] = local_44;
                    iVar10 = 0;
                    do
                    {
                        pBVar6 = BattlePartyManager.Instance;
                        iVar3 = pBVar6.GetEnemyFriendPartyCount();
                        if ((iVar3) <= (iVar10))
                        {
                            local_88_1 = 0;
                            pDVar11 = this.KNEBDOMGANF;
                            if ((pDVar11) != (null))
                            {
                                pDVar11["win_user_kill_nexus"] = local_88_1;
                                return;
                            }
                            return;
                        }
                        pBVar6 = BattlePartyManager.Instance;
                        pBVar8 = pBVar6.GetEnemyFriendPartyByIndex(iVar10);
                        bVar1 = pBVar8.IsNexusDead();
                        iVar10 = (iVar10) + (1);
                    } while (!(bVar1));
                }
            }
            pDVar11 = this.KNEBDOMGANF;
            pRVar5 = RealTimePvPManager.Instance;
            local_88 = pRVar5.MatchingUserInfo;
            pDVar11["win_user_gid"] = local_88.mUserId;
            pRVar5 = RealTimePvPManager.Instance;
            bVar1 = pRVar5.IsAutoConnect();
            pDVar11 = this.KNEBDOMGANF;
            if (bVar1)
            {
                pDVar11["win_user_kill_char_count"] = 0;
                pDVar11 = this.KNEBDOMGANF;
                local_44 = 0;
                pDVar11["win_user_die_char_count"] = local_44;
                pDVar11 = this.KNEBDOMGANF;
                if ((pDVar11) != (null))
                {
                    pDVar11["win_user_kill_nexus"] = 0;
                    return;
                }
                return;
            }
            pBVar6 = BattlePartyManager.Instance;
            pBVar8 = pBVar6.GetUserParty();
            local_88.mRank = pBVar8.GetDeadMemberCount(true);
            pDVar11["win_user_kill_char_count"] = local_88;
            pDVar11 = this.KNEBDOMGANF;
            pBVar6 = BattlePartyManager.Instance;
            pBVar8 = pBVar6.GetEnemyParty();
            local_44 = pBVar8.GetDeadMemberCount(true);
            pDVar11["win_user_die_char_count"] = local_44;
            iVar10 = 0;
            do
            {
                pBVar6 = BattlePartyManager.Instance;
                iVar3 = pBVar6.GetUserFriendPartyCount();
                if ((iVar3) <= (iVar10))
                {
                    local_88_1 = 0;
                    pDVar11 = this.KNEBDOMGANF;
                    if ((pDVar11) != (null))
                    {
                        pDVar11["win_user_kill_nexus"] = local_88_1;
                        return;
                    }
                    return;
                }
                pBVar6 = BattlePartyManager.Instance;
                pBVar8 = pBVar6.GetUserFriendPartyByIndex(iVar10);
                bVar1 = pBVar8.IsNexusDead();
                iVar10 = (iVar10) + (1);
            } while (!(bVar1));
        }
        local_88_1 = 1;
        pDVar11 = this.KNEBDOMGANF;
        if ((pDVar11) != (null))
        {
            pDVar11["win_user_kill_nexus"] = local_88_1;
            return;
        }
        local_88_1 = 0;
        pDVar11 = this.KNEBDOMGANF;
        if ((pDVar11) != (null))
        {
            pDVar11["win_user_kill_nexus"] = local_88_1;
            return;
        }
        return;
    }

}