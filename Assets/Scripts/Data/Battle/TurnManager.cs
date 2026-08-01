using System;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using static GameDefine;

public class TurnManager
{
    private List<int> BDMNOLPKPHA;
    private int NBLLHOJGJND;
    private int KFCKIPINCKF;
    private int FIPLPPFNDNF;
    private int AKMJAOJPLIJ;
    private int DAKPBILBPCK;
    private bool ONLDEGNJKFE;
    private bool MKIBPKEFEPK;
    private int GPKFDKBKMOD;
    private GameDefine.EFRIEND_FOE_TYPE IHONCMNPKAG;

    public TurnManager()
    {
        int iVar1;
        List<int> this_00;
        Stage this_01;

        this.DAKPBILBPCK = 0;
        this.NBLLHOJGJND = 0;
        this.KFCKIPINCKF = 0;
        this.FIPLPPFNDNF = 0;
        this.AKMJAOJPLIJ = 0;
        this_00 = new();
        this.BDMNOLPKPHA = this_00;
        this.IHONCMNPKAG = 0;
        this_01 = Stage.Instance;
        iVar1 = this_01.GetCurrentStageLimitTurnCount();
        this.GPKFDKBKMOD = iVar1;
    }

    public void OnDestroy()
    {
        this.BDMNOLPKPHA.Clear();
        this.BDMNOLPKPHA = null;
        return;
    }

    public int GetCurrentRoundLimitTurnCount()
    {
        return this.GPKFDKBKMOD;
    }

    public int GetCurrentTurnPartyUID()
    {
        return this.NBLLHOJGJND;
    }

    public int GetUserCurrentSpendTurnCount()
    {
        return this.FIPLPPFNDNF;
    }

    public void NotifyPrepareRound(int NIAOLDPKEHA)
    {
        bool bVar2;
        int iVar3;
        GameDefine.ESTAGE_TYPE GVar4;
        RealTimePvPManager.ETURN_ORDER RVar5;
        int iVar6;
        Stage pSVar7;
        GameInfo pGVar8;
        RealTimePvPManager this_00;
        TableManager this_01;
        RandomClass this_02;
        BattlePartyManager pBVar9;
        BattleParty pBVar10;
        List<int> pLVar11;
        int iVar12;
        StageStr GStack_278;
        RoundTableStr GStack_180;
        StageStr GStack_158;

        this.NBLLHOJGJND = 0;
        if ((NIAOLDPKEHA) < (1))
        {
            pSVar7 = Stage.Instance;
            iVar3 = pSVar7.CurrentWaveIndex;
            if ((iVar3) < (1))
            {
                this.FIPLPPFNDNF = 0;
                this.DAKPBILBPCK = 0;
            }
        }
        this.AKMJAOJPLIJ = 0;
        this.BDMNOLPKPHA.Clear();
        this.MKIBPKEFEPK = false;
        pGVar8 = GameInfo.Instance;
        GVar4 = pGVar8.GetStageType();
        if (GVar4 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_00 = RealTimePvPManager.Instance;
            RVar5 = this_00.GetTurnOrder();
            if ((RVar5) != (RealTimePvPManager.ETURN_ORDER.SECOND))
            {
                if ((this.MKIBPKEFEPK) == (false))
                {
                    pBVar9 = BattlePartyManager.Instance;
                    iVar3 = pBVar9.GetUserFriendPartyCount();
                    if ((0) < (iVar3))
                    {
                        iVar12 = 0;
                        do
                        {
                            pBVar9 = BattlePartyManager.Instance;
                            pBVar10 = pBVar9.GetUserFriendPartyByIndex(iVar12);
                            iVar6 = pBVar10.GetUID();
                            pBVar9 = BattlePartyManager.Instance;
                            pBVar10 = pBVar9.GetPartyByUID(iVar6);
                            bVar2 = pBVar10.IsNotTurnParty();
                            if (!(bVar2))
                            {
                                bVar2 = pBVar10.IsSummoned();
                                if (!(bVar2))
                                {
                                    bVar2 = pBVar10.IsDelayAddTurnGroup();
                                    if (bVar2)
                                    {
                                        iVar12 = (iVar12) + (1);
                                        continue;
                                    }
                                }
                                this.BDMNOLPKPHA.Add(iVar6);
                            }
                            iVar12 = (iVar12) + (1);
                        } while ((iVar3) != (iVar12));
                    }
                    pLVar11 = this.BDMNOLPKPHA;
                    pBVar9 = BattlePartyManager.Instance;
                    pBVar10 = pBVar9.GetUserParty();
                    iVar3 = pBVar10.GetUID();
                    pLVar11.Add(iVar3);
                    pBVar9 = BattlePartyManager.Instance;
                    pBVar10 = pBVar9.GetUserParty();
                    pBVar10.SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE.FIRST_TURN);
                    pBVar9 = BattlePartyManager.Instance;
                    iVar3 = pBVar9.GetEnemyFriendPartyCount();
                    if ((0) < (iVar3))
                    {
                        iVar12 = 0;
                        do
                        {
                            pBVar9 = BattlePartyManager.Instance;
                            pBVar10 = pBVar9.GetEnemyFriendPartyByIndex(iVar12);
                            iVar6 = pBVar10.GetUID();
                            pBVar9 = BattlePartyManager.Instance;
                            pBVar10 = pBVar9.GetPartyByUID(iVar6);
                            bVar2 = pBVar10.IsNotTurnParty();
                            if (!(bVar2))
                            {
                                bVar2 = pBVar10.IsDelayAddTurnGroup();
                                if (!(bVar2))
                                {
                                    this.BDMNOLPKPHA.Add(iVar6);
                                }
                            }
                            iVar12 = (iVar12) + (1);
                        } while ((iVar3) != (iVar12));
                    }
                    pLVar11 = this.BDMNOLPKPHA;
                    pBVar9 = BattlePartyManager.Instance;
                    pBVar10 = pBVar9.GetEnemyParty();
                    iVar3 = pBVar10.GetUID();
                    pLVar11.Add(iVar3);
                    pBVar9 = BattlePartyManager.Instance;
                    pBVar10 = pBVar9.GetEnemyParty();
                    if ((pBVar10) != (null))
                    {
                        pBVar10.SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE.LATER_TURN);
                        return;
                    }
                }
            } else
            {
                this.MKIBPKEFEPK = true;
            }
        }
        else
        {
            this_01 = TableManager.Instance;
            pGVar8 = GameInfo.Instance;
            GStack_158 = pGVar8.CurrentStage;
            pSVar7 = Stage.Instance;
            iVar3 = pSVar7.CurrentRoundIndex;
            GStack_278 = GStack_158;
            GStack_180 = this_01.GetRoundTable(GStack_278, iVar3);
            if ((GStack_180.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.ENEMY_TURN)
            {
                this.MKIBPKEFEPK = true;
            }
            else
            {
                if ((GStack_180.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.RANDOM)
                {
                    this_02 = RandomClass.Instance;
                    RVar5 = (RealTimePvPManager.ETURN_ORDER)this_02.Random_BaseInt(0, 2, false);
                    if ((RVar5) != (RealTimePvPManager.ETURN_ORDER.SECOND))
                    {
                        if ((this.MKIBPKEFEPK) == (false))
                        {
                            pBVar9 = BattlePartyManager.Instance;
                            iVar3 = pBVar9.GetUserFriendPartyCount();
                            if ((0) < (iVar3))
                            {
                                iVar12 = 0;
                                do
                                {
                                    pBVar9 = BattlePartyManager.Instance;
                                    pBVar10 = pBVar9.GetUserFriendPartyByIndex(iVar12);
                                    iVar6 = pBVar10.GetUID();
                                    pBVar9 = BattlePartyManager.Instance;
                                    pBVar10 = pBVar9.GetPartyByUID(iVar6);
                                    bVar2 = pBVar10.IsNotTurnParty();
                                    if (!(bVar2))
                                    {
                                        bVar2 = pBVar10.IsSummoned();
                                        if (!(bVar2))
                                        {
                                            bVar2 = pBVar10.IsDelayAddTurnGroup();
                                            if (bVar2)
                                            {
                                                iVar12 = (iVar12) + (1);
                                                continue;
                                            }
                                        }
                                        this.BDMNOLPKPHA.Add(iVar6);
                                    }
                                    iVar12 = (iVar12) + (1);
                                } while ((iVar3) != (iVar12));
                            }
                            pLVar11 = this.BDMNOLPKPHA;
                            pBVar9 = BattlePartyManager.Instance;
                            pBVar10 = pBVar9.GetUserParty();
                            iVar3 = pBVar10.GetUID();
                            pLVar11.Add(iVar3);
                            pBVar9 = BattlePartyManager.Instance;
                            pBVar10 = pBVar9.GetUserParty();
                            pBVar10.SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE.FIRST_TURN);
                            pBVar9 = BattlePartyManager.Instance;
                            iVar3 = pBVar9.GetEnemyFriendPartyCount();
                            if ((0) < (iVar3))
                            {
                                iVar12 = 0;
                                do
                                {
                                    pBVar9 = BattlePartyManager.Instance;
                                    pBVar10 = pBVar9.GetEnemyFriendPartyByIndex(iVar12);
                                    iVar6 = pBVar10.GetUID();
                                    pBVar9 = BattlePartyManager.Instance;
                                    pBVar10 = pBVar9.GetPartyByUID(iVar6);
                                    bVar2 = pBVar10.IsNotTurnParty();
                                    if (!(bVar2))
                                    {
                                        bVar2 = pBVar10.IsDelayAddTurnGroup();
                                        if (!(bVar2))
                                        {
                                            this.BDMNOLPKPHA.Add(iVar6);
                                        }
                                    }
                                    iVar12 = (iVar12) + (1);
                                } while ((iVar3) != (iVar12));
                            }
                            pLVar11 = this.BDMNOLPKPHA;
                            pBVar9 = BattlePartyManager.Instance;
                            pBVar10 = pBVar9.GetEnemyParty();
                            iVar3 = pBVar10.GetUID();
                            pLVar11.Add(iVar3);
                            pBVar9 = BattlePartyManager.Instance;
                            pBVar10 = pBVar9.GetEnemyParty();
                            if ((pBVar10) != (null))
                            {
                                pBVar10.SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE.LATER_TURN);
                                return;
                            }
                        }
                    } 
                    else
                    {
                        this.MKIBPKEFEPK = true;
                    }
                } 
                else
                {
                    if ((this.MKIBPKEFEPK) == (false))
                    {
                        pBVar9 = BattlePartyManager.Instance;
                        iVar3 = pBVar9.GetUserFriendPartyCount();
                        if ((0) < (iVar3))
                        {
                            iVar12 = 0;
                            do
                            {
                                pBVar9 = BattlePartyManager.Instance;
                                pBVar10 = pBVar9.GetUserFriendPartyByIndex(iVar12);
                                iVar6 = pBVar10.GetUID();
                                pBVar9 = BattlePartyManager.Instance;
                                pBVar10 = pBVar9.GetPartyByUID(iVar6);
                                bVar2 = pBVar10.IsNotTurnParty();
                                if (!(bVar2))
                                {
                                    bVar2 = pBVar10.IsSummoned();
                                    if (!(bVar2))
                                    {
                                        bVar2 = pBVar10.IsDelayAddTurnGroup();
                                        if (bVar2)
                                        {
                                            iVar12 = (iVar12) + (1);
                                            continue;
                                        }
                                    }
                                    this.BDMNOLPKPHA.Add(iVar6);
                                }
                                iVar12 = (iVar12) + (1);
                            } while ((iVar3) != (iVar12));
                        }
                        pLVar11 = this.BDMNOLPKPHA;
                        pBVar9 = BattlePartyManager.Instance;
                        pBVar10 = pBVar9.GetUserParty();
                        iVar3 = pBVar10.GetUID();
                        pLVar11.Add(iVar3);
                        pBVar9 = BattlePartyManager.Instance;
                        pBVar10 = pBVar9.GetUserParty();
                        pBVar10.SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE.FIRST_TURN);
                        pBVar9 = BattlePartyManager.Instance;
                        iVar3 = pBVar9.GetEnemyFriendPartyCount();
                        if ((0) < (iVar3))
                        {
                            iVar12 = 0;
                            do
                            {
                                pBVar9 = BattlePartyManager.Instance;
                                pBVar10 = pBVar9.GetEnemyFriendPartyByIndex(iVar12);
                                iVar6 = pBVar10.GetUID();
                                pBVar9 = BattlePartyManager.Instance;
                                pBVar10 = pBVar9.GetPartyByUID(iVar6);
                                bVar2 = pBVar10.IsNotTurnParty();
                                if (!(bVar2))
                                {
                                    bVar2 = pBVar10.IsDelayAddTurnGroup();
                                    if (!(bVar2))
                                    {
                                        this.BDMNOLPKPHA.Add(iVar6);
                                    }
                                }
                                iVar12 = (iVar12) + (1);
                            } while ((iVar3) != (iVar12));
                        }
                        pLVar11 = this.BDMNOLPKPHA;
                        pBVar9 = BattlePartyManager.Instance;
                        pBVar10 = pBVar9.GetEnemyParty();
                        iVar3 = pBVar10.GetUID();
                        pLVar11.Add(iVar3);
                        pBVar9 = BattlePartyManager.Instance;
                        pBVar10 = pBVar9.GetEnemyParty();
                        if ((pBVar10) != (null))
                        {
                            pBVar10.SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE.LATER_TURN);
                            return;
                        }
                    }
                }
            }
        }
        pBVar9 = BattlePartyManager.Instance;
        iVar3 = pBVar9.GetEnemyFriendPartyCount();
        if ((0) < (iVar3))
        {
            iVar12 = 0;
            do
            {
                pBVar9 = BattlePartyManager.Instance;
                pBVar10 = pBVar9.GetEnemyFriendPartyByIndex(iVar12);
                iVar6 = pBVar10.GetUID();
                pBVar9 = BattlePartyManager.Instance;
                pBVar10 = pBVar9.GetPartyByUID(iVar6);
                bVar2 = pBVar10.IsNotTurnParty();
                if (!(bVar2))
                {
                    bVar2 = pBVar10.IsDelayAddTurnGroup();
                    if (!(bVar2))
                    {
                        this.BDMNOLPKPHA.Add(iVar6);
                    }
                }
                iVar12 = (iVar12) + (1);
            } while ((iVar3) != (iVar12));
        }
        pLVar11 = this.BDMNOLPKPHA;
        pBVar9 = BattlePartyManager.Instance;
        pBVar10 = pBVar9.GetEnemyParty();
        iVar3 = pBVar10.GetUID();
        pLVar11.Add(iVar3);
        pBVar9 = BattlePartyManager.Instance;
        pBVar10 = pBVar9.GetEnemyParty();
        pBVar10.SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE.FIRST_TURN);
        pBVar9 = BattlePartyManager.Instance;
        iVar3 = pBVar9.GetUserFriendPartyCount();
        if ((0) < (iVar3))
        {
            iVar12 = 0;
            do
            {
                pBVar9 = BattlePartyManager.Instance;
                pBVar10 = pBVar9.GetUserFriendPartyByIndex(iVar12);
                iVar6 = pBVar10.GetUID();
                pBVar9 = BattlePartyManager.Instance;
                pBVar10 = pBVar9.GetPartyByUID(iVar6);
                bVar2 = pBVar10.IsNotTurnParty();
                if (!(bVar2))
                {
                    bVar2 = pBVar10.IsSummoned();
                    if (!(bVar2))
                    {
                        bVar2 = pBVar10.IsDelayAddTurnGroup();
                        if (bVar2)
                        {
                            iVar12 = (iVar12) + (1);
                            continue;
                        }
                    }
                    this.BDMNOLPKPHA.Add(iVar6);
                }
                iVar12 = (iVar12) + (1);
            } while ((iVar3) != (iVar12));
        }
        pLVar11 = this.BDMNOLPKPHA;
        pBVar9 = BattlePartyManager.Instance;
        pBVar10 = pBVar9.GetUserParty();
        iVar3 = pBVar10.GetUID();
        pLVar11.Add(iVar3);
        pBVar9 = BattlePartyManager.Instance;
        pBVar10 = pBVar9.GetUserParty();
        if ((pBVar10) != (null))
        {
            pBVar10.SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE.LATER_TURN);
            return;
        }
    }

    public bool IsStartTurn_Enemy()
    {
        return this.MKIBPKEFEPK;
    }

    public void AddTurnParty(int AGPPIFAPBJM)
    {
        EPARTY_TYPE GVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        int index;
        List<int> pLVar4;

        pBVar3 = BattlePartyManager.Instance;
        GVar1 = pBVar3.GetPartyType(AGPPIFAPBJM);
        if (GVar1 == (GameDefine.EPARTY_TYPE.USER_FRIEND))
        {
            index = 0;
            while (true)
            {
                pLVar4 = this.BDMNOLPKPHA;
                iVar2 = pLVar4.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                pLVar4 = this.BDMNOLPKPHA;
                iVar2 = pLVar4[index];
                GVar1 = pBVar3.GetPartyType(iVar2);
                if (GVar1 == (GameDefine.EPARTY_TYPE.USER))
                {
                    break;
                }
                index = (index) + (1);
            }
        }
        else if (GVar1 == GameDefine.EPARTY_TYPE.ENEMY_FRIEND)
        {
            index = 0;
            while (true)
            {
                pLVar4 = this.BDMNOLPKPHA;
                iVar2 = pLVar4.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                pLVar4 = this.BDMNOLPKPHA;
                iVar2 = pLVar4[index];
                GVar1 = pBVar3.GetPartyType(iVar2);
                if (GVar1 == (GameDefine.EPARTY_TYPE.ENEMY))
                {
                    break;
                }
                index = (index) + (1);
            }
        }
        else
        {
            index = 0;
        }
        if ((this.BDMNOLPKPHA) != (null))
        {
            this.BDMNOLPKPHA.Insert(index, AGPPIFAPBJM);
            return;
        }
    }

    public void RemoveTurnParty(int AGPPIFAPBJM)
    {
        this.BDMNOLPKPHA.Remove(AGPPIFAPBJM);
        return;
    }

    public void AddUserSpendTurnCount(bool LBPOPLMAHNH)
    {
        bool bVar1;
        GameDefine.ETURN_START_TYPE GVar2;
        EPARTY_TYPE GVar3;
        BattlePartyManager this_00;
        BattleParty this_01;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPartyByUID(this.NBLLHOJGJND);
        GVar2 = this_01.GetTurnStartTypeEnum();
        if ((GVar2) == (GameDefine.ETURN_START_TYPE.LATER_TURN))
        {
            this.AKMJAOJPLIJ = (this.AKMJAOJPLIJ) + (1);
        }
        GVar3 = this_01.GetPartyType();
        bVar1 = GVar3 == (GameDefine.EPARTY_TYPE.USER);
        if (LBPOPLMAHNH)
        {
            if (bVar1)
            {
                this.FIPLPPFNDNF = (this.FIPLPPFNDNF) + (1);
                return;
            }
            GVar3 = this_01.GetPartyType();
            bVar1 = GVar3 == (GameDefine.EPARTY_TYPE.USER_FRIEND);
        }
        if (!(bVar1))
        {
            return;
        }
        this.FIPLPPFNDNF = (this.FIPLPPFNDNF) + (1);
        return;
    }

    public int DecideTurn(bool HJADNHHFABG, bool HNHAIEICCII, bool LBPOPLMAHNH)
    {
        bool bVar1;
        int iVar2;
        int index;
        EPARTY_TYPE GVar3;
        int iVar4;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar5;
        GameDefine.ESTAGE_TYPE GVar6;
        BattlePartyManager pBVar7;
        BattleParty pBVar8;
        BattleCamera pBVar9;
        object[] args;
        string message;
        UI_Battle pUVar13;
        GameInfo this_00;
        FollowCharacterBoneCamera this_01;
        BattlePawn AJJEPFPPHON;
        List<int> pLVar15;
        int iVar16;
        int local_68;
        int local_64;

        if ((HJADNHHFABG) || (HNHAIEICCII))
        {
            pLVar15 = this.BDMNOLPKPHA;
            if ((this.NBLLHOJGJND) < (1))
            {
                iVar2 = pLVar15[0];
                this.NBLLHOJGJND = iVar2;
                if ((LBPOPLMAHNH) && ((this.IHONCMNPKAG) == EFRIEND_FOE_TYPE.FRIEND))
                {
                    this.AddUserSpendTurnCount(true);
                    pUVar13 = UI_Battle.Instance;
                    pUVar13.SetTrun();
                }
                iVar2 = this.BDMNOLPKPHA[0];
                pLVar15 = this.BDMNOLPKPHA;
                this.KFCKIPINCKF = iVar2;
                iVar2 = 0;
            }
            else
            {
                iVar2 = pLVar15.IndexOf(this.NBLLHOJGJND);
                iVar4 = this.BDMNOLPKPHA[iVar2];
                this.NBLLHOJGJND = iVar4;
                if ((LBPOPLMAHNH) && ((this.IHONCMNPKAG) == EFRIEND_FOE_TYPE.FRIEND))
                {
                    this.AddUserSpendTurnCount(true);
                    pUVar13 = UI_Battle.Instance;
                    pUVar13.SetTrun();
                }
                iVar4 = this.BDMNOLPKPHA[iVar2];
                pLVar15 = this.BDMNOLPKPHA;
                this.KFCKIPINCKF = iVar4;
            }
            iVar2 = pLVar15[iVar2];
            return iVar2;
        }
        pLVar15 = this.BDMNOLPKPHA;
        if ((this.ONLDEGNJKFE) == (false))
        {
            iVar2 = pLVar15.IndexOf(this.NBLLHOJGJND);
            index = (iVar2) + (1);
        }
        else
        {
            pBVar7 = BattlePartyManager.Instance;
            pBVar8 = pBVar7.GetUserParty();
            iVar2 = pBVar8.GetUID();
            index = pLVar15.IndexOf(iVar2);
            this.ONLDEGNJKFE = false;
        }
        iVar2 = this.BDMNOLPKPHA.Count;
        if ((iVar2) <= (index))
        {
            index = 0;
        }
        pBVar7 = BattlePartyManager.Instance;
        GVar3 = pBVar7.GetPartyType(this.NBLLHOJGJND);
        if (GVar3 != (GameDefine.EPARTY_TYPE.USER))
        {
            pBVar9 = BattleCamera.Instance;
            pBVar9.MoveToDefault();
        }
        pLVar15 = new();
        iVar16 = 0;
        while (true)
        {
            iVar2 = this.BDMNOLPKPHA.Count;
            if ((iVar2) <= (iVar16))
            {
                break;
            }
            pBVar7 = BattlePartyManager.Instance;
            iVar2 = this.BDMNOLPKPHA[iVar16];
            bVar1 = pBVar7.IsMemberAllDead(iVar2);
            if (bVar1)
            {
                iVar2 = this.BDMNOLPKPHA[iVar16];
                pLVar15.Add(iVar2);
            }
            iVar16 = (iVar16) + (1);
        }
        iVar2 = pLVar15.Count;
        iVar4 = this.BDMNOLPKPHA.Count;
        if ((iVar4) <= (iVar2))
        {
            args = new object[4];
            args[0] = "모�?� �??�?��? �?� 죽�??�?� : ";
            local_64 = pLVar15.Count;
            args[1] = local_64;
            args[2] = ", ";
            local_68 = this.BDMNOLPKPHA.Count;
            args[3] = local_68;
            message = string.Concat(args);
            LogClass.DebugLogError(message, null);
        }
        iVar16 = 0;
        while (true)
        {
            iVar2 = pLVar15.Count;
            if ((iVar2) <= (iVar16))
            {
                break;
            }
            iVar2 = pLVar15[iVar16];
            iVar4 = this.BDMNOLPKPHA[index];
            if ((iVar2) == (iVar4))
            {
                pBVar7 = BattlePartyManager.Instance;
                pBVar8 = pBVar7.GetPartyByUID(iVar2);
                GVar3 = pBVar8.GetPartyType();
                if (GVar3 == EPARTY_TYPE.USER || GVar3 == EPARTY_TYPE.ENEMY)
                {
                    iVar2 = pBVar8.GetMemberCount(false, false);
                    if ((0) < (iVar2))
                    {
                        pUVar13 = UI_Battle.Instance;
                        pUVar13.ShowNotification_NonMove(GVar3);
                    }
                }
                index = (index) + (1);
                iVar2 = this.BDMNOLPKPHA.Count;
                if ((iVar2) <= (index))
                {
                    index = 0;
                }
            }
            iVar16 = (iVar16) + (1);
        }
        iVar2 = this.BDMNOLPKPHA[index];
        this.NBLLHOJGJND = iVar2;
        pBVar7 = BattlePartyManager.Instance;
        GVar3 = pBVar7.GetPartyType(this.KFCKIPINCKF);
        pBVar7 = BattlePartyManager.Instance;
        OICJEJNOPHB = pBVar7.GetPartyType(this.NBLLHOJGJND);
        GVar5 = BattleUtility.IsFriendOrFoe(GVar3, OICJEJNOPHB);
        if (GVar5 != (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
        {
            GVar5 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, OICJEJNOPHB);
            GVar3 = GameDefine.EPARTY_TYPE.USER;
            if (GVar5 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                GVar3 = GameDefine.EPARTY_TYPE.ENEMY;
            }
            pUVar13 = UI_Battle.Instance;
            pUVar13.SetTurnEffect(GVar3);
        }
        this.KFCKIPINCKF = this.NBLLHOJGJND;
        this_00 = GameInfo.Instance;
        GVar6 = this_00.GetStageType();
        if (GVar6 != ESTAGE_TYPE.GUILD_WAR_BOSS)
        {
            if ((this.BDMNOLPKPHA) != (null))
            {
                iVar2 = this.BDMNOLPKPHA[index];
                return iVar2;
            }
            return 0;
        }
        pBVar7 = BattlePartyManager.Instance;
        pBVar8 = pBVar7.GetPartyByUID(this.NBLLHOJGJND);
        GVar3 = pBVar8.GetPartyType();
        if (GVar3 == (GameDefine.EPARTY_TYPE.NEUTRAL))
        {
            pBVar9 = BattleCamera.Instance;
            pBVar9.TransformViewGuildBossTurn(false);
            this_01 = FollowCharacterBoneCamera.Instance;
            AJJEPFPPHON = null;
        }
        else
        {
            GVar3 = pBVar8.GetPartyType();
            if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
            {
                pBVar9 = BattleCamera.Instance;
                pBVar9.TransformViewGuildBossTurn(false);
                this_01 = FollowCharacterBoneCamera.Instance;
                AJJEPFPPHON = null;
            }
            else
            {
                GVar3 = pBVar8.GetPartyType();
                if (GVar3 == (GameDefine.EPARTY_TYPE.USER_FRIEND))
                {
                    pBVar9 = BattleCamera.Instance;
                    pBVar9.TransformViewGuildBossTurn(false);
                    this_01 = FollowCharacterBoneCamera.Instance;
                    AJJEPFPPHON = null;
                }
                else
                {
                    pBVar9 = BattleCamera.Instance;
                    pBVar9.TransformViewGuildBossTurn(true);
                    this_01 = FollowCharacterBoneCamera.Instance;
                    pUVar13 = UI_Battle.Instance;
                    AJJEPFPPHON = pUVar13.GetBoss();
                }
            }
        }
        this_01.SetCharacterBone(AJJEPFPPHON, false);
        if ((this.BDMNOLPKPHA) != (null))
        {
            iVar2 = this.BDMNOLPKPHA[index];
            return iVar2;
        }
        return iVar2;
    }

    public int GetLaterTurnPartyTurnSpendCountForSuddenDeath()
    {
        return this.AKMJAOJPLIJ;
    }

    public bool IsOverTurnLimit()
    {
        if (((0) < (this.GPKFDKBKMOD)) && ((this.GPKFDKBKMOD) <= (this.FIPLPPFNDNF)))
        {
            return true;
        }
        return false;
    }

    public void SetCurrentUserSpendTurnCountForCheatMode()
    {
        GameInfo pGVar1;
        TableManager this_00;
        StageStr GStack_230;
        StageStr local_138;

        pGVar1 = GameInfo.Instance;
        local_138 = pGVar1.CurrentStage;
        if ((local_138.mID) == (100))
        {
            if ((Flag._EFNADKFDPBN_k__BackingField) != (false))
            {
                this_00 = TableManager.Instance;
                pGVar1 = GameInfo.Instance;
                local_138 = pGVar1.CurrentStage;
                GStack_230 = this_00.GetStage_1(local_138.mID);
                this.FIPLPPFNDNF = GStack_230.mUserSpendTurn_Min;
            }
        }
        return;
    }

    public void SetLastTurnParty(int AGPPIFAPBJM)
    {
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar1;
        BattlePartyManager this_00;

        this_00 = BattlePartyManager.Instance;
        OICJEJNOPHB = this_00.GetPartyType(AGPPIFAPBJM);
        GVar1 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, OICJEJNOPHB);
        this.IHONCMNPKAG = GVar1;
        return;
    }

    public void ReduceCurrentRoundLimitTurnCount(int BFIPFFPCNML)
    {
        int iVar1;
        iVar1 = (this.FIPLPPFNDNF) + (BFIPFFPCNML);
        if ((iVar1) < (this.GPKFDKBKMOD))
        {
            this.GPKFDKBKMOD = iVar1;
        }
        return;
    }

    public void SetContinueInfo()
    {
        TableManager this_00;
        GameInfo this_01;
        ChapterStr GStack_1b0;
        StageStr GStack_128;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_128 = this_01.CurrentStage;
        GStack_1b0 = this_00.GetChapter_1(GStack_128.mChapter_id);
        this.ONLDEGNJKFE = true;
        GStack_1b0.mcontinueAddTurn = (this.DAKPBILBPCK) + (GStack_1b0.mcontinueAddTurn);
        this.DAKPBILBPCK = GStack_1b0.mcontinueAddTurn;
        this.GPKFDKBKMOD = (this.GPKFDKBKMOD) + (GStack_1b0.mcontinueAddTurn);
        return;
    }
}