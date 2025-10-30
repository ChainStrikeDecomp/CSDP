using System;
using System.Collections.Generic;
using System.Linq;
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

}