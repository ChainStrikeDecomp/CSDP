using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_Battle_Stage : MonoBehaviour
{
    private Round PNEMAOGMCHC;
    private UILabel PFFGLABNHGO;
    private UILabel GFMDDLDONNG;
    private UITable ODAMIKCNFEE;

    public struct Round
    {
        public GameObject mGoThis;
        public List<GameObject> mProgresses;
    }

    public void Init()
    {
        int iVar1;
        Transform pTVar2;
        string pSVar4;
        GameObject pGVar5;
        Stage pSVar6;
        List<GameObject> pLVar7;
        GameObject item;
        UITable pUVar8;
        UILabel pUVar9;
        int iVar10;
        int iStack_64;
        int iStack_58;
        int iStack_54;

        iStack_54 = 0;
        iVar10 = 1;
        do
        {
            pTVar2 = this.transform;
            iStack_58 = iVar10;
            pSVar4 = UtilityClass.StrFormat("Group_Round{0}", iStack_58.ToString());
            pTVar2 = pTVar2.Find(pSVar4);
            pGVar5 = pTVar2.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            iVar10 = (iVar10) + (1);
        } while ((iVar10) != (4));
        this.PNEMAOGMCHC.mGoThis = null;
        this.PNEMAOGMCHC.mProgresses = null;
        pTVar2 = this.transform;
        pSVar6 = Stage.Instance;
        iStack_64 = pSVar6.TotalRoundCount;
        pSVar4 = UtilityClass.StrFormat("Group_Round{0}", iStack_64.ToString());
        pTVar2 = pTVar2.Find(pSVar4);
        pGVar5 = pTVar2.gameObject;
        this.PNEMAOGMCHC.mGoThis = pGVar5;
        UtilityClass.SetActiveSafe(pGVar5, true);
        pLVar7 = new();
        this.PNEMAOGMCHC.mProgresses = pLVar7;
        iStack_54 = 1;
        while (true)
        {
            iVar10 = iStack_54;
            pSVar6 = Stage.Instance;
            iVar1 = pSVar6.TotalRoundCount;
            if ((iVar1) < (iVar10))
            {
                break;
            }
            pGVar5 = this.PNEMAOGMCHC.mGoThis;
            pTVar2 = pGVar5.transform;
            pSVar4 = iStack_54.ToString();
            pTVar2 = pTVar2.Find(pSVar4);
            item = pTVar2.gameObject;
            pLVar7 = this.PNEMAOGMCHC.mProgresses;
            pLVar7.Add(item);
            UtilityClass.SetActiveSafe(item, false);
            iStack_54 = (iStack_54) + (1);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Name");
        pUVar8 = pTVar2.GetComponent<UITable>();
        this.ODAMIKCNFEE = pUVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Name/Label_Stage");
        pUVar9 = pTVar2.GetComponent<UILabel>();
        this.PFFGLABNHGO = pUVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Name/Label_Num");
        pUVar9 = pTVar2.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar9;
        return;
    }

    public void SetCurRound(bool EFAKPPHOECD)
    {
        int iVar2;
        GameInfo this_00;
        GameObject BGPFPBHEKJL;
        Stage this_01;
        int index;
        GameObject BGPFPBHEKJL_00;
        List<GameObject> this_02;
        GameDefine.StageStr GStack_148;

        this_00 = GameInfo.Instance;
        GStack_148 = this_00.CurrentStage;
        BGPFPBHEKJL_00 = this.PNEMAOGMCHC.mGoThis;
        if (((GStack_148.mStage_type) == GameDefine.ESTAGE_TYPE.GUILD_WAR_BOSS) || (!(EFAKPPHOECD)))
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, false);
        }
        else
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, true);
            index = 0;
            while (true)
            {
                this_01 = Stage.Instance;
                iVar2 = this_01.CurrentRoundIndex;
                if ((iVar2) < (index))
                {
                    break;
                }
                this_02 = this.PNEMAOGMCHC.mProgresses;
                BGPFPBHEKJL = this_02[index];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                index = (index) + (1);
            }
        }
        return;
    }

    public void SetStageName()
    {
        bool bVar1;
        int iVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        GameInfo pGVar4;
        TableManager pTVar5;
        string pSVar6;
        Stage this_00;
        PvPManager this_01;
        GameObject pGVar7;
        GuildWarManager this_02;
        WorldBossAttackManager this_03;
        UITable pUVar8;
        UILabel pUVar9;
        UILabel ppUVar10;
        GameDefine.StageStr auStack_1a8;
        int local_54;

        local_54 = 0;
        pGVar4 = GameInfo.Instance;
        auStack_1a8 = pGVar4.CurrentStage;
        if ((auStack_1a8.mBattle_mode) == GameDefine.ESTAGE_BATTLE_TYPE.WAVE)
        {
            pUVar9 = this.PFFGLABNHGO;
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("battle0044");
            pUVar9.text = pSVar6;
            pUVar9 = this.GFMDDLDONNG;
            this_00 = Stage.Instance;
            iVar2 = this_00.CurrentWaveIndex;
            local_54 = (iVar2) + (1);
            pSVar6 = local_54.ToString();
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            GVar3 = pGVar4.GetStageType();
            pUVar9 = this.PFFGLABNHGO;
            if (GVar3 != GameDefine.ESTAGE_TYPE.PVP_STAGE)
            {
                pGVar4 = GameInfo.Instance;
                var auStack_1a8_ch = pGVar4.CurrentChapter;
                pUVar9.text = auStack_1a8_ch.mTapNameStr;
                pGVar7 = this.PFFGLABNHGO.gameObject;
                pSVar6 = this.PFFGLABNHGO.text;
                bVar1 = string.IsNullOrEmpty(pSVar6);
                if (bVar1)
                {
                    bVar1 = false;
                }
                else
                {
                    pGVar4 = GameInfo.Instance;
                    auStack_1a8_ch = pGVar4.CurrentChapter;
                    if ((auStack_1a8_ch.mType) == GameDefine.ChapterType.Equipment)
                    {
                        bVar1 = false;
                    } else
                    {
                        pGVar4 = GameInfo.Instance;
                        auStack_1a8_ch = pGVar4.CurrentChapter;
                        if ((auStack_1a8_ch.mType) == GameDefine.ChapterType.Awaken_Material)
                        {
                            bVar1 = false;
                        } else
                        {
                            pGVar4 = GameInfo.Instance;
                            auStack_1a8_ch = pGVar4.CurrentChapter;
                            bVar1 = (auStack_1a8_ch.mType) != GameDefine.ChapterType.Evolution_Material;
                        }
                    }
                }
                UtilityClass.SetActiveSafe(pGVar7, bVar1);
                pGVar4 = GameInfo.Instance;
                auStack_1a8_ch = pGVar4.CurrentChapter;
                if ((auStack_1a8_ch.mType) == GameDefine.ChapterType.Equipment)
                {
                    pGVar4 = GameInfo.Instance;
                    auStack_1a8 = pGVar4.CurrentStage;
                    if ((auStack_1a8.mTicket_type) == GameDefine.EGAME_GOODS_TYPE.HONOR_POINT)
                    {
                        pGVar4 = GameInfo.Instance;
                        auStack_1a8_ch = pGVar4.CurrentChapter;
                        if ((auStack_1a8_ch.mType) == GameDefine.ChapterType.GuildWarStone)
                        {
                            pUVar9 = this.GFMDDLDONNG;
                            this_02 = GuildWarManager.Instance;
                            auStack_1a8_ch.mTapNameTableIDStr = this_02.GetStoneName();
                        }
                        else
                        {
                            pGVar4 = GameInfo.Instance;
                            auStack_1a8_ch = pGVar4.CurrentChapter;
                            pUVar9 = this.GFMDDLDONNG;
                            if ((auStack_1a8_ch.mType) == GameDefine.ChapterType.World_Boss_Attack)
                            {
                                this_03 = WorldBossAttackManager.Instance;
                                auStack_1a8_ch.mTapNameTableIDStr = this_03.GetBossName();
                            }
                            else
                            {
                                pGVar4 = GameInfo.Instance;
                                auStack_1a8 = pGVar4.CurrentStage;
                            }
                        }
                    } else
                    {
                        pUVar9 = this.GFMDDLDONNG;
                        pTVar5 = TableManager.Instance;
                        auStack_1a8.mStage_NameStr = pTVar5.GetDescription("advanced_dunegeon_03");
                    }
                }
                else
                {
                    pGVar4 = GameInfo.Instance;
                    auStack_1a8_ch = pGVar4.CurrentChapter;
                    if ((auStack_1a8_ch.mType) == GameDefine.ChapterType.GuildWarStone)
                    {
                        pUVar9 = this.GFMDDLDONNG;
                        this_02 = GuildWarManager.Instance;
                        auStack_1a8_ch.mTapNameTableIDStr = this_02.GetStoneName();
                    }
                    else
                    {
                        pGVar4 = GameInfo.Instance;
                        auStack_1a8_ch = pGVar4.CurrentChapter;
                        pUVar9 = this.GFMDDLDONNG;
                        if ((auStack_1a8_ch.mType) == GameDefine.ChapterType.World_Boss_Attack)
                        {
                            this_03 = WorldBossAttackManager.Instance;
                            auStack_1a8_ch.mTapNameTableIDStr = this_03.GetBossName();
                        }
                        else
                        {
                            pGVar4 = GameInfo.Instance;
                            auStack_1a8 = pGVar4.CurrentStage;
                        }
                    }
                }
                ppUVar10 = this.GFMDDLDONNG;
                pUVar9.text = auStack_1a8.mStage_NameStr;
                pGVar7 = ppUVar10.gameObject;
                pSVar6 = ppUVar10.text;
                bVar1 = string.IsNullOrEmpty(pSVar6);
                UtilityClass.SetActiveSafe(pGVar7, !bVar1);
                pGVar7 = this.PFFGLABNHGO.gameObject;
                bVar1 = pGVar7.activeSelf;
                if (bVar1)
                {
                    pGVar7 = ppUVar10.gameObject;
                    bVar1 = pGVar7.activeSelf;
                    if (bVar1)
                    {
                        this.ODAMIKCNFEE.padding.x = 4.0f;
                        pUVar8 = this.ODAMIKCNFEE;
                        if ((pUVar8) != (null))
                        {
                            pUVar8.Reposition();
                        }
                        return;
                    }
                }
                this.ODAMIKCNFEE.padding.x = 0.0f;
                pUVar8 = this.ODAMIKCNFEE;
                if ((pUVar8) != (null))
                {
                    pUVar8.Reposition();
                }
                return;
            }
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("arena_0124");
            this_01 = PvPManager.Instance;
            var auStack_1a8_bl = this_01.mSelectedEnemyBattleList;
            pSVar6 = UtilityClass.StrFormat("{0} {1}", pSVar6, auStack_1a8_bl.mGameNickName);
            pUVar9.text = pSVar6;
            this.PFFGLABNHGO.fontSize = 0x18;
            pUVar9 = this.GFMDDLDONNG;
            pSVar6 = string.Empty;
        }
        pUVar9.text = pSVar6;
        pUVar8 = this.ODAMIKCNFEE;
        if ((pUVar8) != (null))
        {
            pUVar8.Reposition();
            return;
        }
    }

}