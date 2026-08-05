using System.Collections.Generic;
using System.Linq;
using static GameDefine;

public class BattleChartManager : MonoSingletonT<BattleChartManager>
{
    private Dictionary<int, GameDefine.BattleChartStr> DPIBMGHGFBN;
    private Dictionary<int, GameDefine.BattleChartStr> CHBPLMFIMBE;

    public new void OnDestroy()
    {
        if ((this.DPIBMGHGFBN) != (null))
        {
            this.DPIBMGHGFBN.Clear();
            this.DPIBMGHGFBN = null;
        }
        if ((this.CHBPLMFIMBE) != (null))
        {
            this.CHBPLMFIMBE.Clear();
            this.CHBPLMFIMBE = null;
        }
        return;
    }

    public void Init()
    {
        int iVar1;
        int key;
        BattlePartyManager pAVar2;
        BattlePawn this_00;
        BattleParty this_01;
        int IDMNGAEOCBB;
        Dictionary<int, BattleChartStr> this_02;
        GameDefine.BattleChartStr GStack_80;

        pAVar2 = BattlePartyManager.Instance;
        this_01 = pAVar2.HJLFDPCPHNE;
        iVar1 = this_01.GetMemberCount(true, true);
        if ((0) < (iVar1))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_00 = this_01.GetMemberByIndex(IDMNGAEOCBB, true, true);
                this_02 = this.DPIBMGHGFBN;
                key = this_00.GetUID();
                GStack_80 = new();
                this_02.Add(key, GStack_80);
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((iVar1) != (IDMNGAEOCBB));
        }
        return;
    }

    public BattleChartManager()
    {
        Dictionary<int, BattleChartStr> pDVar1;

        pDVar1 = new();
        this.DPIBMGHGFBN = pDVar1;
        pDVar1 = new();
        this.CHBPLMFIMBE = pDVar1;
        return;
    }

    public BattleChartStr GetBattleChartEnemyStr(int BHKMHKJDJBJ)
    {
        bool bVar1;
        bVar1 = this.CHBPLMFIMBE.ContainsKey(BHKMHKJDJBJ);
        if (!(bVar1))
        {
            return new();
        }
        return this.CHBPLMFIMBE[BHKMHKJDJBJ];
    }

    public void NotifyJoinCoop(int LAGADCPBHJG)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattleChartStr local_90;
        BattleChartStr local_60;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(LAGADCPBHJG, true);
        bVar1 = this_01 == null;
        if (!(bVar1))
        {
            GVar2 = this_01.GetPartyType_Origin();
            if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
            {
                bVar1 = this.DPIBMGHGFBN.ContainsKey(LAGADCPBHJG);
                if (bVar1)
                {
                    local_90 = this.DPIBMGHGFBN[LAGADCPBHJG];
                    local_60 = local_90;
                    local_60.mJoinCoopCount = (local_90.mJoinCoopCount) + (1);
                    this.DPIBMGHGFBN[LAGADCPBHJG] = local_60;
                }
            }
        }
        return;
    }

    public void NotifyAddAttackValue(int GAOMHIDIAED, int HFJIKLNCCHO)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattleChartStr local_90;
        BattleChartStr local_60;
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(GAOMHIDIAED, true);
        bVar1 = this_01 == null;
        if (!(bVar1))
        {
            GVar2 = this_01.GetPartyType_Origin();
            if (GVar2 == (EPARTY_TYPE.USER))
            {
                bVar1 = this.DPIBMGHGFBN.ContainsKey(GAOMHIDIAED);
                if (bVar1)
                {
                    local_90 = this.DPIBMGHGFBN[GAOMHIDIAED];
                    local_60.mTotalAttackValue = (local_90.mTotalAttackValue) + (HFJIKLNCCHO);
                    local_60.mJoinCoopCount = local_90.mJoinCoopCount;
                    local_60.mUseSkillCount = local_90.mUseSkillCount;
                    local_60.mUseMoveCount = local_90.mUseMoveCount;
                    local_60.mTotalDefenseDamageValue = local_90.mTotalDefenseDamageValue;
                    local_60.mTotalDefensePercent = local_90.mTotalDefensePercent;
                    local_60.mMaxAttackValue = local_90.mMaxAttackValue;
                    local_60.mTotalDamageValue = local_90.mTotalDamageValue;
                    local_60.mTotalBossShieldDamageValue = local_90.mTotalBossShieldDamageValue;
                    local_60.mTotalAssistValue = local_90.mTotalAssistValue;
                    local_60.mTotalHealValue = local_90.mTotalHealValue;
                    local_60.mTotalGiveHealValue = local_90.mTotalGiveHealValue;
                    this.DPIBMGHGFBN[GAOMHIDIAED] = local_60;
                }
            }
        }
        return;
    }

    public void NotifyAddDamageValue(int BHKMHKJDJBJ, int HMFCFKMEJKO)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        Dictionary<int, BattleChartStr> this_02;
        int iVar3;
        float fVar4;
        BattleChartStr local_70;

        if ((0) < (HMFCFKMEJKO))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(BHKMHKJDJBJ, true);
            bVar1 = this_01 == null;
            if (!(bVar1))
            {
                GVar2 = this_01.GetPartyType_Origin();
                if (GVar2 == (EPARTY_TYPE.USER))
                {
                    bVar1 = this.DPIBMGHGFBN.ContainsKey(BHKMHKJDJBJ);
                    if (!(bVar1))
                    {
                        return;
                    }
                    local_70 = this.DPIBMGHGFBN[BHKMHKJDJBJ];
                    iVar3 = (local_70.mTotalDamageValue) + (HMFCFKMEJKO);
                    fVar4 = local_70.mTotalDefensePercent;
                    if ((0) < ((local_70.mTotalDefenseDamageValue) + (iVar3)))
                    {
                        fVar4 = (((float)local_70.mTotalDefenseDamageValue) / ((local_70.mTotalDefenseDamageValue) + (iVar3))) * (100.0f);
                    }
                    this_02 = this.DPIBMGHGFBN;
                }
                else
                {
                    GVar2 = this_01.GetPartyType_Origin();
                    if (GVar2 != (EPARTY_TYPE.ENEMY))
                    {
                        return;
                    }
                    bVar1 = this.CHBPLMFIMBE.ContainsKey(BHKMHKJDJBJ);
                    if (!(bVar1))
                    {
                        local_70 = new();
                        this.CHBPLMFIMBE.Add(BHKMHKJDJBJ, local_70);
                    }
                    local_70 = this.CHBPLMFIMBE[BHKMHKJDJBJ];
                    iVar3 = (local_70.mTotalDamageValue) + (HMFCFKMEJKO);
                    fVar4 = local_70.mTotalDefensePercent;
                    if ((0) < ((local_70.mTotalDefenseDamageValue) + (iVar3)))
                    {
                        fVar4 = (((float)local_70.mTotalDefenseDamageValue) / ((local_70.mTotalDefenseDamageValue) + (iVar3))) * (100.0f);
                    }
                    this_02 = this.CHBPLMFIMBE;
                }
                local_70.mTotalDamageValue = iVar3;
                local_70.mTotalDefensePercent = fVar4;
                this_02[BHKMHKJDJBJ] = local_70;
            }
        }
        return;
    }

    public void NotifyAddDefenseDamageValue(int BHKMHKJDJBJ, int GOAALEIINOB)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattleChartStr local_70;

        if ((0) < (GOAALEIINOB))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(BHKMHKJDJBJ, true);
            bVar1 = this_01 == null;
            if (!(bVar1))
            {
                GVar2 = this_01.GetPartyType_Origin();
                if (GVar2 == (EPARTY_TYPE.USER))
                {
                    bVar1 = this.DPIBMGHGFBN.ContainsKey(BHKMHKJDJBJ);
                    if (bVar1)
                    {
                        local_70 = this.DPIBMGHGFBN[BHKMHKJDJBJ];
                        local_70.mTotalDefenseDamageValue = (local_70.mTotalDefenseDamageValue) + (GOAALEIINOB);
                        if ((0) < ((local_70.mTotalDefenseDamageValue) + (local_70.mTotalDamageValue)))
                        {
                            local_70.mTotalDefensePercent = (((float)local_70.mTotalDefenseDamageValue) / ((local_70.mTotalDefenseDamageValue) + (local_70.mTotalDamageValue))) * (100.0f);
                        }
                        this.DPIBMGHGFBN[BHKMHKJDJBJ] = local_70;
                    }
                }
            }
        }
        return;
    }

    public void NotifyAddGiveHealValue(int GAOMHIDIAED, int PFBFOIKGOKE)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattleChartStr local_90;
        BattleChartStr local_60;
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(GAOMHIDIAED, true);
        bVar1 = this_01 == null;
        if (!(bVar1))
        {
            GVar2 = this_01.GetPartyType_Origin();
            if (GVar2 == (EPARTY_TYPE.USER))
            {
                bVar1 = this.DPIBMGHGFBN.ContainsKey(GAOMHIDIAED);
                if (bVar1)
                {
                    local_90 = this.DPIBMGHGFBN[GAOMHIDIAED];
                    local_60.mTotalGiveHealValue = (local_90.mTotalGiveHealValue) + (PFBFOIKGOKE);
                    local_60.mTotalHealValue = local_90.mTotalHealValue;
                    local_60.mJoinCoopCount = local_90.mJoinCoopCount;
                    local_60.mTotalAttackValue = local_90.mTotalAttackValue;
                    local_60.mUseSkillCount = local_90.mUseSkillCount;
                    local_60.mUseMoveCount = local_90.mUseMoveCount;
                    local_60.mTotalDefenseDamageValue = local_90.mTotalDefenseDamageValue;
                    local_60.mTotalDefensePercent = local_90.mTotalDefensePercent;
                    local_60.mMaxAttackValue = local_90.mMaxAttackValue;
                    local_60.mTotalDamageValue = local_90.mTotalDamageValue;
                    local_60.mTotalBossShieldDamageValue = local_90.mTotalBossShieldDamageValue;
                    local_60.mTotalAssistValue = local_90.mTotalAssistValue;
                    this.DPIBMGHGFBN[GAOMHIDIAED] = local_60;
                }
            }
        }
        return;
    }

    public void NotifyAddHealValue(int BHKMHKJDJBJ, int PFBFOIKGOKE)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattleChartStr local_90;
        BattleChartStr local_60;
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(BHKMHKJDJBJ, true);
        bVar1 = this_01 == null;
        if (!(bVar1))
        {
            GVar2 = this_01.GetPartyType_Origin();
            if (GVar2 == (EPARTY_TYPE.USER))
            {
                bVar1 = this.DPIBMGHGFBN.ContainsKey(BHKMHKJDJBJ);
                if (bVar1)
                {
                    local_90 = this.DPIBMGHGFBN[BHKMHKJDJBJ];
                    local_60.mTotalHealValue = (local_90.mTotalHealValue) + (PFBFOIKGOKE);
                    local_60.mJoinCoopCount = local_90.mJoinCoopCount;
                    local_60.mTotalAttackValue = local_90.mTotalAttackValue;
                    local_60.mUseSkillCount = local_90.mUseSkillCount;
                    local_60.mUseMoveCount = local_90.mUseMoveCount;
                    local_60.mTotalDefenseDamageValue = local_90.mTotalDefenseDamageValue;
                    local_60.mTotalDefensePercent = local_90.mTotalDefensePercent;
                    local_60.mMaxAttackValue = local_90.mMaxAttackValue;
                    local_60.mTotalDamageValue = local_90.mTotalDamageValue;
                    local_60.mTotalAssistValue = local_90.mTotalAssistValue;
                    local_60.mTotalGiveHealValue = local_90.mTotalGiveHealValue;
                    local_60.mTotalBossShieldDamageValue = local_90.mTotalBossShieldDamageValue;
                    this.DPIBMGHGFBN[BHKMHKJDJBJ] = local_60;
                }
            }
        }
        return;
    }

    public void NotifyAddMaxAttackValue(int GAOMHIDIAED, int HFJIKLNCCHO)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattleChartStr local_60;
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(GAOMHIDIAED, true);
        bVar1 = this_01 == null;
        if (!(bVar1))
        {
            GVar2 = this_01.GetPartyType_Origin();
            if (GVar2 == (EPARTY_TYPE.USER))
            {
                bVar1 = this.DPIBMGHGFBN.ContainsKey(GAOMHIDIAED);
                if (bVar1)
                {
                    local_60 = this.DPIBMGHGFBN[GAOMHIDIAED];
                    if ((HFJIKLNCCHO) <= (local_60.mMaxAttackValue))
                    {
                        HFJIKLNCCHO = local_60.mMaxAttackValue;
                    }
                    local_60.mMaxAttackValue = HFJIKLNCCHO;
                    this.DPIBMGHGFBN[GAOMHIDIAED] = local_60;
                }
            }
        }
        return;
    }

    public void NotifyAddBossShieldDamageValue(int BHKMHKJDJBJ, int FMLMOLOJFFG)
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattlePawn x;
        BattleChartStr local_90;
        BattleChartStr local_60;

        if ((0) < (FMLMOLOJFFG))
        {
            this_00 = BattlePartyManager.Instance;
            x = this_00.GetPawnByUID(BHKMHKJDJBJ, true);
            bVar1 = x == null;
            if (!(bVar1))
            {
                bVar1 = this.CHBPLMFIMBE.ContainsKey(BHKMHKJDJBJ);
                if (!(bVar1))
                {
                    local_60 = new();
                    this.CHBPLMFIMBE.Add(BHKMHKJDJBJ, local_60);
                }
                local_90 = this.CHBPLMFIMBE[BHKMHKJDJBJ];
                local_60 = local_90;
                local_60.mTotalBossShieldDamageValue = (local_90.mTotalBossShieldDamageValue) + (FMLMOLOJFFG);
                this.CHBPLMFIMBE[BHKMHKJDJBJ] = local_60;
            }
        }
        return;
    }

    public void NotifyAddAssist(ref AppliedSpellStr JKAPBKMDFHI, int BHKMHKJDJBJ)
    {
        int LAGADCPBHJG;
        ESPELL_CATEGORY_TYPE_01 sVar1;
        bool bVar2;
        EPARTY_TYPE GVar3;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        BattlePartyManager pBVar5;
        BattlePawn this_00;
        BattlePawn this_01;
        BattleChartStr local_b0;
        BattleChartStr local_80;

        LAGADCPBHJG = JKAPBKMDFHI.mActiveSkillPawnUID;
        pBVar5 = BattlePartyManager.Instance;
        this_00 = pBVar5.GetPawnByUID(LAGADCPBHJG, true);
        bVar2 = this_00 == null;
        if (((0) < (BHKMHKJDJBJ)) && (!(bVar2)))
        {
            GVar3 = this_00.GetPartyType_Origin();
            if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
            {
                sVar1 = JKAPBKMDFHI.mSpellInfo.mCategoryTypeEnum01;
                if ((sVar1) == ESPELL_CATEGORY_TYPE_01.DEBUFF)
                {
                    pBVar5 = BattlePartyManager.Instance;
                    this_01 = pBVar5.GetPawnByUID(BHKMHKJDJBJ, false);
                    GVar3 = this_00.GetPartyType();
                    OICJEJNOPHB = this_01.GetPartyType();
                    GVar4 = BattleUtility.IsFriendOrFoe(GVar3, OICJEJNOPHB);
                    if (GVar4 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
                    {
                        return;
                    }
                }
                else
                {
                    if ((sVar1) != ESPELL_CATEGORY_TYPE_01.BUFF)
                    {
                        return;
                    }
                    if ((LAGADCPBHJG) == (BHKMHKJDJBJ))
                    {
                        return;
                    }
                }
                bVar2 = this.DPIBMGHGFBN.ContainsKey(LAGADCPBHJG);
                if (!(bVar2))
                {
                    local_80 = new();
                    this.DPIBMGHGFBN.Add(LAGADCPBHJG, local_80);
                }
                local_b0 = this.DPIBMGHGFBN[LAGADCPBHJG];
                local_80 = local_b0;
                local_80.mTotalAssistValue = (local_b0.mTotalAssistValue) + (1);
                this.DPIBMGHGFBN[LAGADCPBHJG] = local_80;
            }
        }
        return;
    }

    public void NotifyUseMove(int LAGADCPBHJG)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        GameDefine.BattleChartStr local_90;
        GameDefine.BattleChartStr local_60;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(LAGADCPBHJG, true);
        bVar1 = this_01 == null;
        if (!(bVar1))
        {
            GVar2 = this_01.GetPartyType_Origin();
            if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
            {
                bVar1 = this.DPIBMGHGFBN.ContainsKey(LAGADCPBHJG);
                if (bVar1)
                {
                    local_90 = this.DPIBMGHGFBN[LAGADCPBHJG];
                    local_60.mUseMoveCount = (local_90.mUseMoveCount) + (1);
                    local_60.mUseSkillCount = local_90.mUseSkillCount;
                    local_60.mTotalBossShieldDamageValue = local_90.mTotalBossShieldDamageValue;
                    local_60.mTotalAssistValue = local_90.mTotalAssistValue;
                    local_60.mTotalHealValue = local_90.mTotalHealValue;
                    local_60.mTotalGiveHealValue = local_90.mTotalGiveHealValue;
                    local_60.mTotalDefenseDamageValue = local_90.mTotalDefenseDamageValue;
                    local_60.mTotalDefensePercent = local_90.mTotalDefensePercent;
                    local_60.mMaxAttackValue = local_90.mMaxAttackValue;
                    local_60.mTotalDamageValue = local_90.mTotalDamageValue;
                    local_60.mJoinCoopCount = local_90.mJoinCoopCount;
                    local_60.mTotalAttackValue = local_90.mTotalAttackValue;
                    this.DPIBMGHGFBN[LAGADCPBHJG] = local_60;
                }
            }
        }
        return;
    }

    public void NotifyUseActiveSkill(int LAGADCPBHJG)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattleChartStr local_90;
        BattleChartStr local_60;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(LAGADCPBHJG, true);
        bVar1 = this_01 == null;
        if (!(bVar1))
        {
            GVar2 = this_01.GetPartyType_Origin();
            if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
            {
                bVar1 = this.DPIBMGHGFBN.ContainsKey(LAGADCPBHJG);
                if (bVar1)
                {
                    local_90 = this.DPIBMGHGFBN[LAGADCPBHJG];
                    local_60 = new();
                    local_60.mUseSkillCount = (local_90.mUseSkillCount) + (1);
                    local_60.mTotalBossShieldDamageValue = local_90.mTotalBossShieldDamageValue;
                    local_60.mTotalAssistValue = local_90.mTotalAssistValue;
                    local_60.mTotalDamageValue = local_90.mTotalDamageValue;
                    local_60.mTotalDefenseDamageValue = local_90.mTotalDefenseDamageValue;
                    local_60.mTotalAttackValue = local_90.mTotalAttackValue;
                    local_60.mMaxAttackValue = local_90.mMaxAttackValue;
                    local_60.mUseMoveCount = local_90.mUseMoveCount;
                    local_60.mJoinCoopCount = local_90.mJoinCoopCount;
                    this.DPIBMGHGFBN[LAGADCPBHJG] = local_60;
                }
            }
        }
        return;
    }

    public Dictionary<int, BattleChartStr> GetBattleCharDictionary()
    {
        return this.DPIBMGHGFBN;
    }
}