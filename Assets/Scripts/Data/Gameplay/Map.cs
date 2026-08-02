using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;

public class Map
{

    private GameObject[] GKBBEBFIMKI;
    private MeshRenderer[] CFGOEFILLOG;
    private GameObject[] CAHFKLLIIGJ;
    private MeshRenderer[] PJNPCCHFAIH;
    private GameObject FKDEHPCOFPC;
    private MapData FBOEEPOKGLK;
    private MapData_Extend ACKAFMACNJB;
    private MeshRenderer ABLFIKDPHPO;
    private BackImage HMDDIDAANFA;
    private EffectData[] BIOMMDAMBGL;
    private EffectData[] ICIHDDICGAC;
    private WarningTileInfo[] IJKCBJOLJEB;
    private int HOEBGKOHCJD;
    private int GPALPMBAOHK;
    private GameDefine.IntRect BGCNKKNPJMA;
    private List<Animator> HGCMEFPEDDD;
    private List<EffectData> BBPJEICENJD;
    private List<GameObject> MDGMKJFHNJH;
    private MapAnimation IOAOBINFGJN;
    private GameObject KPEELIOAEIA;
    private BattlePawn JGIJGBGEHPJ;
    private int IHNKPIAAMAO;

    public struct WarningTileInfo
    {

        public EffectData mWarningTileEffect;
        public List<int> mListPawnUID;
        public bool mIsScreenDirectionHide;
    }

    public Map(string KMLDOHHALMP, int GNGIKHOCIPA, int CGLMKHKNBPA, string ONGEHIIKOBB, int NIAOLDPKEHA)
    {
        int iVar1;
        bool bVar2;
        UPResourceManager pUVar3;
        GameObject pOVar4;
        RuntimeAnimatorController pOVar5;
        string pSVar5;
        List<GameObject> pLVar6;
        List<Animator> pLVar7;
        List<EffectData> this_00;
        GameObject[] pGVar7;
        MeshRenderer[] pMVar8;
        GameObject this_01;
        Animator this_02;
        GameObject pGVar9;

        pUVar3 = UPResourceManager.Instance;
        pOVar4 = pUVar3.LoadResource<GameObject>(KMLDOHHALMP, null, -(1), null, UPSoundManager.Type.None);
        this.FKDEHPCOFPC = pOVar4;
        bVar2 = pOVar4 == null;
        if (bVar2)
        {
            pSVar5 = string.Concat("failed instance map: ", KMLDOHHALMP);
            LogClass.DebugLogError(pSVar5, null);
            return;
        }
        pGVar9 = this.FKDEHPCOFPC;
        UtilityClass.SetActiveSafe(pGVar9, false);
        this.HOEBGKOHCJD = GNGIKHOCIPA;
        this.GPALPMBAOHK = CGLMKHKNBPA;
        pLVar7 = new();
        this.HGCMEFPEDDD = pLVar7;
        this_00 = new();
        this.BBPJEICENJD = this_00;
        pLVar6 = new();
        this.MDGMKJFHNJH = pLVar6;
        iVar1 = (this.GPALPMBAOHK) * (this.HOEBGKOHCJD);
        pGVar7 = new GameObject[iVar1];
        this.GKBBEBFIMKI = pGVar7;
        pMVar8 = new MeshRenderer[iVar1];
        this.CFGOEFILLOG = pMVar8;
        pGVar7 = new GameObject[iVar1];
        this.CAHFKLLIIGJ = pGVar7;
        pMVar8 = new MeshRenderer[iVar1];
        this.PJNPCCHFAIH = pMVar8;
        this.IOAOBINFGJN = null;
        this.JGIJGBGEHPJ = null;
        this.IHNKPIAAMAO = 5;
        bVar2 = string.IsNullOrEmpty(ONGEHIIKOBB);
        if (!(bVar2))
        {
            pUVar3 = UPResourceManager.Instance;
            this_01 = pUVar3.LoadResource<GameObject>(GameDefine.ADDITIONAL_EFFECT_CAMERA, null, -(1), null, UPSoundManager.Type.None);
            this.KPEELIOAEIA = this_01;
            this_02 = this_01.GetComponentInChildren<Animator>();
            pUVar3 = UPResourceManager.Instance;
            pOVar5 = pUVar3.LoadResource<RuntimeAnimatorController>(ONGEHIIKOBB, null, -(1), null, UPSoundManager.Type.None);
            bVar2 = pOVar5 == null;
            if (bVar2)
            {
                pSVar5 = UtilityClass.StrFormat("AdditionalEffectCamera Controller Null: {0}", ONGEHIIKOBB);
                LogClass.DebugLogError(pSVar5, null);
            }
            this_02.runtimeAnimatorController = pOVar5;
            pGVar9 = this.KPEELIOAEIA;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        this.SetTransform();
    }

    public void SetTransform()
    {
        UPResourceManager pUVar1;
        TableManager pTVar2;
        GameObject pMVar3;
        MeshRenderer pMVar5;
        Transform pTVar7;
        string pSVar9;
        int uVar11;
        GameObject[] pGVar12;
        GameObject pOVar13;
        MeshRenderer[] pMVar14;
        CommonRscEnumData.Data pCVar15;
        Vector3 VVar16;
        CommonRscStr GStack_a0;
        int uStack_74;

        pGVar12 = this.GKBBEBFIMKI;
        if ((pGVar12) != (null))
        {
            uVar11 = 0;
            while (true)
            {
                if ((pGVar12.Length) <= (uVar11))
                {
                    break;
                }
                pGVar12 = this.GKBBEBFIMKI;
                pUVar1 = UPResourceManager.Instance;
                pTVar2 = TableManager.Instance;
                pCVar15 = CommonRscEnumData.mResourceName_UnSelectTile;
                GStack_a0 = pTVar2.GetCommonRscInfo(pCVar15.mId);
                pMVar3 = pUVar1.LoadResource<GameObject>(GStack_a0.mRsc1, null, this.GKBBEBFIMKI.Length, "UnSelectTile", UPSoundManager.Type.None);
                pGVar12[uVar11] = pMVar3;
                pGVar12 = this.GKBBEBFIMKI;
                pMVar14 = this.CFGOEFILLOG;
                pMVar5 = pGVar12[uVar11].GetComponentInChildren<MeshRenderer>();
                pMVar14[uVar11] = pMVar5;
                pGVar12 = this.GKBBEBFIMKI;
                pTVar7 = pGVar12[uVar11].transform;
                VVar16 = this.GetTilePosition(uVar11);
                pTVar7.position = VVar16;
                pGVar12 = this.GKBBEBFIMKI;
                pOVar13 = pGVar12[uVar11];
                uStack_74 = uVar11;
                pSVar9 = UtilityClass.StrFormat("UnSelectTile_{0:00}", uStack_74);
                pOVar13.name = pSVar9;
                pGVar12 = this.GKBBEBFIMKI;
                UtilityClass.SetActiveSafe(pGVar12[uVar11], false);
                pGVar12 = this.GKBBEBFIMKI;
                uVar11 = (uVar11) + (1);
            }
        }
        pGVar12 = this.CAHFKLLIIGJ;
        if ((pGVar12) != (null))
        {
            uVar11 = 0;
            while (true)
            {
                if ((pGVar12.Length) <= (uVar11))
                {
                    break;
                }
                pGVar12 = this.CAHFKLLIIGJ;
                pUVar1 = UPResourceManager.Instance;
                pTVar2 = TableManager.Instance;
                pCVar15 = CommonRscEnumData.mResourceName_UnSelectTile;
                GStack_a0 = pTVar2.GetCommonRscInfo(pCVar15.mId);
                pMVar3 = pUVar1.LoadResource<GameObject>(GStack_a0.mRsc1, null, this.CAHFKLLIIGJ.Length, "AttackRange", UPSoundManager.Type.None);
                pGVar12[uVar11] = pMVar3;
                pGVar12 = this.CAHFKLLIIGJ;
                pMVar14 = this.PJNPCCHFAIH;
                pMVar5 = pGVar12[uVar11].GetComponentInChildren<MeshRenderer>();
                pMVar14[uVar11] = pMVar5;
                pGVar12 = this.CAHFKLLIIGJ;
                pTVar7 = pGVar12[uVar11].transform;
                VVar16 = this.GetTilePosition(uVar11);
                pTVar7.position = VVar16;
                pGVar12 = this.CAHFKLLIIGJ;
                pOVar13 = pGVar12[uVar11];
                uStack_74 = uVar11;
                pSVar9 = UtilityClass.StrFormat("AttackRange_{0:00}", uStack_74);
                pOVar13.name = pSVar9;
                pGVar12 = this.CAHFKLLIIGJ;
                UtilityClass.SetActiveSafe(pGVar12[uVar11], false);
                pGVar12 = this.CAHFKLLIIGJ;
                uVar11 = (uVar11) + (1);
            }
        }
        return;
    }

    public void HideAttackRange(bool PLANKJMLMDI)
    {
        if (PLANKJMLMDI)
        {
            this.HideAttackRange_SelectPawn();
            return;
        }
        this.HideAttackRange_UnSelectPawn();
        return;
    }

    public void HideAttackRange_SelectPawn()
    {
        bool bVar1;
        UI_Battle this_00;
        BattlePawn x;
        GameObject[] pGVar3;
        GameObject BGPFPBHEKJL;
        uint uVar4;
        uVar4 = 0;
        while (true)
        {
            if ((this.GKBBEBFIMKI.Length) <= (uVar4))
            {
                break;
            }
            pGVar3 = this.GKBBEBFIMKI;
            BGPFPBHEKJL = pGVar3[uVar4];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            uVar4 = (uVar4) + (1);
        }
        x = this.JGIJGBGEHPJ;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = UI_Battle.Instance;
        this_00.OffTargetMark();
        return;
    }

    public void HideAttackRange_UnSelectPawn()
    {
        GameObject[] pGVar2;
        GameObject BGPFPBHEKJL;
        uint uVar3;
        uVar3 = 0;
        while (true)
        {
            if ((this.CAHFKLLIIGJ.Length) <= (uVar3))
            {
                return;
            }
            pGVar2 = this.CAHFKLLIIGJ;
            if ((pGVar2.Length) <= (uVar3))
            {
                break;
            }
            BGPFPBHEKJL = pGVar2[uVar3];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            uVar3 = (uVar3) + (1);
        }
    }

    internal void ShowAttackRange(bool PLANKJMLMDI, List<Vector2> LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF, BattlePawn IGBLBAECHJP = null, GameDefine.BattlePawnSkillStr NMFCICMOPHD = default)
    {
        int iVar1;
        List<int> this_00;
        int index;
        Vector2 IMPDMNPAFLN;
        BattlePawnSkillStr GStack_108;

        this_00 = new();
        index = 0;
        while (true)
        {
            iVar1 = LEFFDGDJLMK.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            IMPDMNPAFLN = LEFFDGDJLMK[index];
            iVar1 = this.GetIndex(IMPDMNPAFLN);
            if ((-(1)) < (iVar1))
            {
                this_00.Add(iVar1);
            }
            index = (index) + (1);
        }
        if (PLANKJMLMDI)
        {
            GStack_108 = NMFCICMOPHD;
            this.ShowAttackRange_SelectPawn(this_00, MNHMJBLHNJF, IGBLBAECHJP, GStack_108);
            return;
        }
        this.ShowAttackRange_UnSelectPawn(this_00, MNHMJBLHNJF);
        return;
    }

    public void ShowAttackRange_SelectPawn(List<int> LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF, BattlePawn IGBLBAECHJP, BattlePawnSkillStr NMFCICMOPHD)
    {
        int iVar2;
        int iVar3;
        Color pCVar4;
        Color pCVar5;
        Color pCVar6;
        bool bVar7;
        EPARTY_TYPE GVar8;
        int iVar9;
        int uVar10;
        EPARTY_TYPE GVar11;
        GameDefine.EFRIEND_FOE_TYPE GVar12;
        int iVar13;
        List<int> pLVar14;
        BattlePartyManager pBVar15;
        Stage pSVar16;
        BattlePawn pBVar17;
        UI_Battle this_00;
        Pawn this_01;
        Material this_02;
        Color pCVar20;
        GameObject[] pGVar21;
        MeshRenderer[] pMVar22;
        List<BattlePawn> this_03 = new();
        int iVar23;
        int iVar24;
        GameObject pGVar25;
        float fVar26;
        float fVar27;
        float fVar28;
        float fVar29;
        Color value;
        Vector2 local_90;
        Vector2 local_88;

        switch (MNHMJBLHNJF)
        {
            case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_ENEMY:
            case GameDefine.ETILE_SHOW_COLOR_TYPE.FOE_SIDE:
                pBVar15 = BattlePartyManager.Instance;
                GVar8 = IGBLBAECHJP.GetPartyType();
                pLVar14 = pBVar15.GetCurrentRoundFoeAllPawnUIDList(GVar8, false);
                this_03 = new();
                iVar23 = 0;
                while (true)
                {
                    iVar9 = pLVar14.Count;
                    if ((iVar9) <= (iVar23))
                    {
                        break;
                    }
                    pBVar15 = BattlePartyManager.Instance;
                    iVar9 = pLVar14[iVar23];
                    pBVar17 = pBVar15.GetPawnByUID(iVar9, false);
                    this_03.Add(pBVar17);
                    iVar23 = (iVar23) + (1);
                }
                break;
            case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_FRIEND:
            case GameDefine.ETILE_SHOW_COLOR_TYPE.FRIEND_SIDE:
                pBVar15 = BattlePartyManager.Instance;
                GVar8 = IGBLBAECHJP.GetPartyType();
                pLVar14 = pBVar15.GetCurrentRoundFriendAllPawnUIDList(GVar8, false);
                this_03 = new();
                iVar23 = 0;
                while (true)
                {
                    iVar9 = pLVar14.Count;
                    if ((iVar9) <= (iVar23))
                    {
                        break;
                    }
                    pBVar15 = BattlePartyManager.Instance;
                    iVar9 = pLVar14[iVar23];
                    pBVar17 = pBVar15.GetPawnByUID(iVar9, false);
                    this_03.Add(pBVar17);
                    iVar23 = (iVar23) + (1);
                }
                break;
        }
        iVar23 = 0;
        iVar9 = 0;
        do
        {
            iVar13 = LEFFDGDJLMK.Count;
            if ((iVar13) <= (iVar23))
            {
                return;
            }
            this.JGIJGBGEHPJ = null;
            iVar13 = LEFFDGDJLMK[iVar23];
            bVar7 = this.IsBigBossTile(iVar13);
            if (bVar7)
            {
                pBVar15 = BattlePartyManager.Instance;
                pSVar16 = Stage.Instance;
                iVar13 = LEFFDGDJLMK[iVar23];
                iVar24 = this.HOEBGKOHCJD;
                iVar2 = 0;
                if ((iVar24) != (0))
                {
                    iVar2 = (iVar13) / (iVar24);
                }
                local_88 = new((iVar13) - ((iVar2) * (iVar24)), iVar2);
                iVar13 = pSVar16.GetCurrentMapTile(local_88);
                pBVar17 = pBVar15.GetPawnByUID(iVar13, true);
                if (((MNHMJBLHNJF) == (GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_ONLY_NOT_MOVE)) || ((MNHMJBLHNJF) == (GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_MOVE)))
                {
                    iVar13 = pBVar17.GetScaleType();
                    if ((iVar13) == (2))
                    {
                        this.JGIJGBGEHPJ = pBVar17;
                        this_00 = UI_Battle.Instance;
                        this_00.ShowTargetMark(this.JGIJGBGEHPJ, UI_Battle_Target_Boss.eCOLOR.RED);
                    }
                    if (((MNHMJBLHNJF) == (GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_ONLY_NOT_MOVE)) || ((MNHMJBLHNJF) == (GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_MOVE)))
                    {
                        iVar13 = pBVar17.GetScaleType();
                        if ((iVar13) != (2))
                        {
                            goto LAB_01981898;
                        }
                    }
                }
                iVar23 = (iVar23) + (1);
                continue;
            }
        LAB_01981898:
            pGVar21 = this.GKBBEBFIMKI;
            uVar10 = LEFFDGDJLMK[iVar23];
            pGVar25 = pGVar21[uVar10];
            UtilityClass.SetActiveSafe(pGVar25, true);
            fVar26 = 0.0f;
            switch (MNHMJBLHNJF)
            {
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_MOVE:
                    pSVar16 = Stage.Instance;
                    iVar9 = LEFFDGDJLMK[iVar23];
                    iVar24 = this.HOEBGKOHCJD;
                    iVar2 = 0;
                    if ((iVar24) != (0))
                    {
                        iVar2 = (iVar9) / (iVar24);
                    }
                    local_88 = new((iVar9) - ((iVar2) * (iVar24)), iVar2);
                    iVar9 = pSVar16.GetCurrentMapTile(local_88);
                    if ((iVar9) < (1))
                    {
                        fVar26 = TILE_COLOR_GREEN.r;
                        fVar27 = TILE_COLOR_GREEN.g;
                        fVar28 = TILE_COLOR_GREEN.b;
                        fVar29 = TILE_COLOR_GREEN.a;
                        break;
                    }
                    bVar7 = IGBLBAECHJP == null;
                    if (bVar7)
                    {
                        fVar26 = TILE_COLOR_GREEN.r;
                        fVar27 = TILE_COLOR_GREEN.g;
                        fVar28 = TILE_COLOR_GREEN.b;
                        fVar29 = TILE_COLOR_GREEN.a;
                        break;
                    }
                    pBVar15 = BattlePartyManager.Instance;
                    pBVar17 = pBVar15.GetPawnByUID(iVar9, false);
                    GVar8 = IGBLBAECHJP.GetPartyType();
                    GVar11 = pBVar17.GetPartyType();
                    GVar12 = BattleUtility.IsFriendOrFoe(GVar8, GVar11);
                    if (GVar12 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
                    {
                        fVar27 = 0.0f;
                        fVar28 = 0.0f;
                        fVar29 = 0.0f;
                        break;
                    }
                    bVar7 = IGBLBAECHJP.CheckProvocation(iVar9);
                    if (bVar7)
                    {
                        fVar26 = TILE_COLOR_RED.r;
                        fVar27 = TILE_COLOR_RED.g;
                        fVar28 = TILE_COLOR_RED.b;
                        fVar29 = TILE_COLOR_RED.a;
                        break;
                    }
                    fVar26 = TILE_COLOR_BLACK.r;
                    fVar27 = TILE_COLOR_BLACK.g;
                    fVar28 = TILE_COLOR_BLACK.b;
                    fVar29 = TILE_COLOR_BLACK.a;
                    break;
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_ENEMY:
                case GameDefine.ETILE_SHOW_COLOR_TYPE.FOE_SIDE:
                    fVar26 = TILE_COLOR_RED.r;
                    fVar27 = TILE_COLOR_RED.g;
                    fVar28 = TILE_COLOR_RED.b;
                    fVar29 = TILE_COLOR_RED.a;
                    bVar7 = IGBLBAECHJP != null;
                    if (bVar7)
                    {
                        iVar24 = 0;
                        do
                        {
                            iVar13 = this_03.Count;
                            if ((iVar13) <= (iVar24))
                            {
                                if ((NMFCICMOPHD.mRangeTypeEnum) == ESKILL_RANGE_TYPE.ALL)
                                {
                                    pGVar21 = this.GKBBEBFIMKI;
                                    uVar10 = LEFFDGDJLMK[iVar23];
                                    pGVar25 = pGVar21[uVar10];
                                    UtilityClass.SetActiveSafe(pGVar25, false);
                                }
                                else if (NMFCICMOPHD.mTargetCount == 1)
                                {
                                    fVar26 = TILE_COLOR_ORANGE.r;
                                    fVar27 = TILE_COLOR_ORANGE.g;
                                    fVar28 = TILE_COLOR_ORANGE.b;
                                    fVar29 = TILE_COLOR_ORANGE.a;
                                }
                                break;
                            }
                            pBVar17 = this_03[iVar24];
                            local_90 = pBVar17.GetStandTile();
                            iVar13 = LEFFDGDJLMK[iVar23];
                            iVar2 = this.HOEBGKOHCJD;
                            iVar3 = 0;
                            if ((iVar2) != (0))
                            {
                                iVar3 = (iVar13) / (iVar2);
                            }
                            local_88 = new((iVar13) - ((iVar3) * (iVar2)), iVar3);
                            bVar7 = Inlined.FUN_031e904c(local_90, local_88);
                            if (bVar7)
                            {
                                this_01 = this_03[iVar24];
                                iVar13 = this_01.GetUID();
                                bVar7 = IGBLBAECHJP.CheckProvocation(iVar13);
                                if (!(bVar7))
                                {
                                    fVar26 = TILE_COLOR_BLACK.r;
                                    fVar27 = TILE_COLOR_BLACK.g;
                                    fVar28 = TILE_COLOR_BLACK.b;
                                    fVar29 = TILE_COLOR_BLACK.a;
                                    break;
                                }
                                break;
                            }
                            iVar24 = (iVar24) + (1);
                        } while (true);
                    }
                    break;
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_FRIEND:
                case GameDefine.ETILE_SHOW_COLOR_TYPE.FRIEND_SIDE:
                    fVar26 = TILE_COLOR_BLUE.r;
                    fVar27 = TILE_COLOR_BLUE.g;
                    fVar28 = TILE_COLOR_BLUE.b;
                    fVar29 = TILE_COLOR_BLUE.a;
                    bVar7 = IGBLBAECHJP != null;
                    if (bVar7)
                    {
                        iVar24 = 0;
                        while (true)
                        {
                            iVar13 = this_03.Count;
                            if ((iVar13) <= (iVar24))
                            {
                                if ((NMFCICMOPHD.mRangeTypeEnum) == ESKILL_RANGE_TYPE.ALL)
                                {
                                    pGVar21 = this.GKBBEBFIMKI;
                                    uVar10 = LEFFDGDJLMK[iVar23];
                                    pGVar25 = pGVar21[uVar10];
                                    UtilityClass.SetActiveSafe(pGVar25, false);
                                    goto LAB_019822f4;
                                }
                                if ((NMFCICMOPHD.mTargetCount) == (1))
                                {
                                    fVar26 = TILE_COLOR_SKY_BLUE.r;
                                    fVar27 = TILE_COLOR_SKY_BLUE.g;
                                    fVar28 = TILE_COLOR_SKY_BLUE.b;
                                    fVar29 = TILE_COLOR_SKY_BLUE.a;
                                }
                                goto LAB_019822f4;
                            }
                            pBVar17 = this_03[iVar24];
                            local_90 = pBVar17.GetStandTile();
                            iVar13 = LEFFDGDJLMK[iVar23];
                            iVar2 = this.HOEBGKOHCJD;
                            iVar3 = 0;
                            if ((iVar2) != (0))
                            {
                                iVar3 = (iVar13) / (iVar2);
                            }
                            local_88 = new((iVar13) - ((iVar3) * (iVar2)), iVar3);
                            bVar7 = Inlined.FUN_031e904c(local_90, local_88);
                            if (bVar7)
                            {
                                break;
                            }
                            iVar24 = (iVar24) + (1);
                        }
                        this_01 = this_03[iVar24];
                        iVar13 = this_01.GetUID();
                        bVar7 = IGBLBAECHJP.CheckProvocation(iVar13);
                        if (!(bVar7))
                        {
                            fVar26 = TILE_COLOR_BLACK.r;
                            fVar27 = TILE_COLOR_BLACK.g;
                            fVar28 = TILE_COLOR_BLACK.b;
                            fVar29 = TILE_COLOR_BLACK.a;
                            break;
                        }
                    }
                    break;
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_NOT_ANYTHING:
                    bVar7 = IGBLBAECHJP != null;
                    if (bVar7)
                    {
                        bVar7 = IGBLBAECHJP.GetDidMoveForMultiActionModeInCurrentTurn();
                        if (bVar7)
                        {
                            pSVar16 = Stage.Instance;
                            iVar13 = LEFFDGDJLMK[iVar23];
                            iVar24 = this.HOEBGKOHCJD;
                            iVar2 = 0;
                            if ((iVar24) != (0))
                            {
                                iVar2 = (iVar13) / (iVar24);
                            }
                            local_88 = new((iVar13) - ((iVar2) * (iVar24)), iVar2);
                            iVar13 = pSVar16.GetCurrentMapTile(local_88);
                            if ((0) < (iVar13))
                            {
                                pBVar15 = BattlePartyManager.Instance;
                                pBVar17 = pBVar15.GetPawnByUID(iVar13, false);
                                bVar7 = pBVar17.IsDead();
                                if (!(bVar7))
                                {
                                    GVar8 = IGBLBAECHJP.GetPartyType();
                                    GVar11 = pBVar17.GetPartyType();
                                    GVar12 = BattleUtility.IsFriendOrFoe(GVar8, GVar11);
                                    if (GVar12 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                                    {
                                        bVar7 = IGBLBAECHJP.CheckProvocation(iVar9);
                                        if (bVar7)
                                        {
                                            pCVar20 = TILE_COLOR_RED;
                                            pCVar4 = TILE_COLOR_RED;
                                            pCVar5 = TILE_COLOR_RED;
                                            pCVar6 = TILE_COLOR_RED;
                                        }
                                        else
                                        {
                                            pCVar20 = TILE_COLOR_BLACK;
                                            pCVar4 = TILE_COLOR_BLACK;
                                            pCVar5 = TILE_COLOR_BLACK;
                                            pCVar6 = TILE_COLOR_BLACK;
                                        }
                                        fVar28 = pCVar5.b;
                                        fVar27 = pCVar4.g;
                                        fVar26 = pCVar20.r;
                                        fVar29 = pCVar6.a;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    fVar26 = TILE_COLOR_BLACK.r;
                    fVar27 = TILE_COLOR_BLACK.g;
                    fVar28 = TILE_COLOR_BLACK.b;
                    fVar29 = TILE_COLOR_BLACK.a;
                    break;
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_ONLY_NOT_MOVE:
                    pSVar16 = Stage.Instance;
                    iVar9 = LEFFDGDJLMK[iVar23];
                    iVar24 = this.HOEBGKOHCJD;
                    iVar2 = 0;
                    if ((iVar24) != (0))
                    {
                        iVar2 = (iVar9) / (iVar24);
                    }
                    local_88 = new((iVar9) - ((iVar2) * (iVar24)), iVar2);
                    iVar9 = pSVar16.GetCurrentMapTile(local_88);
                    if ((0) < (iVar9))
                    {
                        bVar7 = IGBLBAECHJP == null;
                        if (!(bVar7))
                        {
                            pBVar15 = BattlePartyManager.Instance;
                            pBVar17 = pBVar15.GetPawnByUID(iVar9, false);
                            GVar8 = IGBLBAECHJP.GetPartyType();
                            GVar11 = pBVar17.GetPartyType();
                            GVar12 = BattleUtility.IsFriendOrFoe(GVar8, GVar11);
                            if (GVar12 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
                            {
                                fVar27 = 0.0f;
                                fVar28 = 0.0f;
                                fVar29 = 0.0f;
                                break;
                            }
                            bVar7 = IGBLBAECHJP.CheckProvocation(iVar9);
                            if (bVar7)
                            {
                                fVar26 = TILE_COLOR_RED.r;
                                fVar27 = TILE_COLOR_RED.g;
                                fVar28 = TILE_COLOR_RED.b;
                                fVar29 = TILE_COLOR_RED.a;
                                break;
                            }
                            fVar26 = TILE_COLOR_BLACK.r;
                            fVar27 = TILE_COLOR_BLACK.g;
                            fVar28 = TILE_COLOR_BLACK.b;
                            fVar29 = TILE_COLOR_BLACK.a;
                            break;
                        }
                    }
                    fVar26 = TILE_COLOR_BLACK.r;
                    fVar27 = TILE_COLOR_BLACK.g;
                    fVar28 = TILE_COLOR_BLACK.b;
                    fVar29 = TILE_COLOR_BLACK.a;
                    break;
                default:
                    fVar27 = 0.0f;
                    fVar28 = 0.0f;
                    fVar29 = 0.0f;
                    break;
            }
        LAB_019822f4:
            pMVar22 = this.CFGOEFILLOG;
            uVar10 = LEFFDGDJLMK[iVar23];
            this_02 = pMVar22[uVar10].material;
            value.g = fVar27;
            value.r = fVar26;
            value.a = fVar29;
            value.b = fVar28;
            this_02.SetColor(CommonRscEnumData.mID_TintColor_ShaderName, value);
            iVar23 = (iVar23) + (1);
        } while (true);
    }

    public void ShowAttackRange_UnSelectPawn(List<int> LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF)
    {
        int uVar1;
        int iVar2;
        Material this_00;
        Color pCVar4;
        float pfVar5;
        float pfVar6;
        float pfVar8;
        int index;
        GameObject BGPFPBHEKJL;
        GameObject[] pGVar9;
        MeshRenderer[] pMVar10;
        float fVar11;
        float fVar12;
        float fVar13;
        float fVar14;
        Color value;

        index = 0;
        do
        {
            iVar2 = LEFFDGDJLMK.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pGVar9 = this.CAHFKLLIIGJ;
            uVar1 = LEFFDGDJLMK[index];
            BGPFPBHEKJL = pGVar9[uVar1];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            switch (MNHMJBLHNJF)
            {
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_MOVE:
                    pCVar4 = TILE_COLOR_GREEN;
                    pfVar5 = TILE_COLOR_GREEN.g;
                    pfVar6 = TILE_COLOR_GREEN.b;
                    pfVar8 = TILE_COLOR_GREEN.a;
                    break;
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_ENEMY:
                case GameDefine.ETILE_SHOW_COLOR_TYPE.FOE_SIDE:
                    pCVar4 = TILE_COLOR_RED;
                    pfVar5 = TILE_COLOR_RED.g;
                    pfVar6 = TILE_COLOR_RED.b;
                    pfVar8 = TILE_COLOR_RED.a;
                    break;
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_FRIEND:
                case GameDefine.ETILE_SHOW_COLOR_TYPE.FRIEND_SIDE:
                    pCVar4 = TILE_COLOR_BLUE;
                    pfVar5 = TILE_COLOR_BLUE.g;
                    pfVar6 = TILE_COLOR_BLUE.b;
                    pfVar8 = TILE_COLOR_BLUE.a;
                    break;
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_NOT_ANYTHING:
                case GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_ONLY_NOT_MOVE:
                    pCVar4 = TILE_COLOR_BLACK;
                    pfVar5 = TILE_COLOR_BLACK.g;
                    pfVar6 = TILE_COLOR_BLACK.b;
                    pfVar8 = TILE_COLOR_BLACK.a;
                    break;
                default:
                    fVar11 = 0.0f;
                    fVar12 = 0.0f;
                    fVar13 = 0.0f;
                    fVar14 = 0.0f;
                    pMVar10 = this.PJNPCCHFAIH;
                    uVar1 = LEFFDGDJLMK[index];
                    this_00 = pMVar10[uVar1].material;
                    value.g = fVar13;
                    value.r = fVar14;
                    value.a = fVar11;
                    value.b = fVar12;
                    this_00.SetColor(CommonRscEnumData.mID_TintColor_ShaderName, value);
                    index = (index) + (1);
                    continue;
            }
            fVar12 = pfVar6;
            fVar13 = pfVar5;
            fVar14 = pCVar4.r;
            fVar11 = pfVar8;
            pMVar10 = this.PJNPCCHFAIH;
            uVar1 = LEFFDGDJLMK[index];
            this_00 = pMVar10[uVar1].material;
            value.g = fVar13;
            value.r = fVar14;
            value.a = fVar11;
            value.b = fVar12;
            this_00.SetColor(CommonRscEnumData.mID_TintColor_ShaderName, value);
            index = (index) + (1);
        } while (true);
    }

    public void HideTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        int uVar1;
        EffectData[] pEVar3;

        if ((this.ICIHDDICGAC) != (null))
        {
            uVar1 = this.GetIndex(ILFONPCPNGD);
            if ((-(1)) < (uVar1))
            {
                pEVar3 = this.ICIHDDICGAC;
                pEVar3[uVar1].Stop(false);
                return;
            }
        }
        return;
    }

    public int GetIndex(Vector2 IMPDMNPAFLN)
    {
        int iVar1;
        int iVar2;
        int iVar3;

        iVar1 = Mathf.FloorToInt(IMPDMNPAFLN.x);
        iVar2 = Mathf.FloorToInt(IMPDMNPAFLN.y);
        iVar3 = -(1);
        if (((-(1)) < (iVar1)) && ((iVar1) < (this.HOEBGKOHCJD)))
        {
            iVar3 = -1;
            if (-1 < iVar2 && iVar2 < GPALPMBAOHK)
            {
                iVar3 = (iVar1) + ((this.HOEBGKOHCJD) * (iVar2));
            }
        }
        return iVar3;
    }

    public void ShowTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        int IDMNGAEOCBB;
        EffectData[] pEVar3;
        EffectData this_00;
        Vector3 VVar6;

        if ((this.ICIHDDICGAC) != (null))
        {
            IDMNGAEOCBB = this.GetIndex(ILFONPCPNGD);
            if ((-(1)) < (IDMNGAEOCBB))
            {
                pEVar3 = this.ICIHDDICGAC;
                this_00 = pEVar3[IDMNGAEOCBB];
                VVar6 = this.GetTilePosition(IDMNGAEOCBB);
                this_00.Play_1(null, string.Empty, VVar6, 1.0f, Vector3.zero, false);
                return;
            }
        }
        return;
    }

    public Vector3 GetTilePosition(int IDMNGAEOCBB)
    {
        int iVar1;
        int iVar2;
        Vector3 VVar3;
        Vector3 other;
        Vector3 local_20;

        iVar1 = this.HOEBGKOHCJD;
        iVar2 = 0;
        if ((iVar1) != (0))
        {
            iVar2 = (IDMNGAEOCBB) / (iVar1);
        }
        other.x = ((IDMNGAEOCBB) - ((iVar2) * (iVar1))) + (0.5f);
        other.z = (iVar2) + (0.5f);
        other.y = 0.01f;
        local_20 = other;
        VVar3 = local_20;
        return VVar3;
    }

    public void CreateTileMarkEffectForTutorial()
    {
        bool bVar1;
        EffectData[] pEVar2;
        TableManager this_00;
        UPResourceManager this_01;
        EffectData pEVar3;
        Transform this_02;
        string pSVar6;
        int IDMNGAEOCBB;
        CommonRscEnumData.Data pCVar7;
        Vector3 value;
        CommonRscStr local_a0;

        if ((this.ICIHDDICGAC) == (null))
        {
            pEVar2 = new EffectData[(this.GPALPMBAOHK) * (this.HOEBGKOHCJD)];
            this.ICIHDDICGAC = pEVar2;
            IDMNGAEOCBB = 0;
            while (true)
            {
                if ((pEVar2.Length) <= (IDMNGAEOCBB))
                {
                    break;
                }
                this_00 = TableManager.Instance;
                pCVar7 = CommonRscEnumData.mResourceName_Mark_GoalCell;
                local_a0 = this_00.GetCommonRscInfo(pCVar7.mId);
                pSVar6 = local_a0.mRsc1;
                pEVar2 = this.ICIHDDICGAC;
                this_01 = UPResourceManager.Instance;
                pEVar3 = this_01.LoadComponent<EffectData>(pSVar6, this.ICIHDDICGAC.Length, "mResourceName_Mark_GoalCell");
                pEVar2[IDMNGAEOCBB] = pEVar3;
                pEVar2 = this.ICIHDDICGAC;
                pEVar3 = pEVar2[IDMNGAEOCBB];
                bVar1 = pEVar3 != null;
                if (bVar1)
                {
                    pEVar2 = this.ICIHDDICGAC;
                    this_02 = pEVar2[IDMNGAEOCBB].transform;
                    value = this.GetTilePosition(IDMNGAEOCBB);
                    this_02.position = value;
                    pEVar2 = this.ICIHDDICGAC;
                    pEVar3 = pEVar2[IDMNGAEOCBB];
                    pSVar6 = UtilityClass.StrFormat("Tile_GoalMark_{0:00}", IDMNGAEOCBB);
                    pEVar3.name = pSVar6;
                }
                pEVar2 = this.ICIHDDICGAC;
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
        }
        return;
    }

    public void CreateTileTargetMarkEffect()
    {
        int MCEKLEHKBAF;
        EffectData[] pEVar1;
        UPResourceManager this_00;
        TableManager this_01;
        EffectData pEVar2;
        Transform this_02;
        string value;
        int IDMNGAEOCBB;
        CommonRscEnumData.Data pCVar5;
        Vector3 value_00;
        CommonRscStr GStack_a0;

        if ((this.BIOMMDAMBGL) == (null))
        {
            pEVar1 = new EffectData[(this.GPALPMBAOHK) * (this.HOEBGKOHCJD)];
            this.BIOMMDAMBGL = pEVar1;
            IDMNGAEOCBB = 0;
            while (true)
            {
                if ((pEVar1.Length) <= (IDMNGAEOCBB))
                {
                    break;
                }
                pEVar1 = this.BIOMMDAMBGL;
                this_00 = UPResourceManager.Instance;
                this_01 = TableManager.Instance;
                pCVar5 = CommonRscEnumData.mResourceName_TargetMark_EmptyTile;
                GStack_a0 = this_01.GetCommonRscInfo(pCVar5.mId);
                MCEKLEHKBAF = this.BIOMMDAMBGL.Length;
                pEVar2 = this_00.LoadComponent<EffectData>(GStack_a0.mRsc1, MCEKLEHKBAF, "mResourceName_TargetMark_EmptyTile");
                pEVar1[IDMNGAEOCBB] = pEVar2;
                pEVar1 = this.BIOMMDAMBGL;
                this_02 = pEVar1[IDMNGAEOCBB].transform;
                value_00 = this.GetTilePosition(IDMNGAEOCBB);
                this_02.position = value_00;
                pEVar1 = this.BIOMMDAMBGL;
                pEVar2 = pEVar1[IDMNGAEOCBB];
                value = UtilityClass.StrFormat("Tile_TargetMark_{0:00}", IDMNGAEOCBB);
                pEVar2.name = value;
                pEVar1 = this.BIOMMDAMBGL;
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
        }
        return;
    }

    public void CreateWarningTileEffect()
    {
        int MCEKLEHKBAF;
        WarningTileInfo[] pMVar1;
        UPResourceManager this_00;
        TableManager this_01;
        EffectData pEVar2;
        Transform this_02;
        string value;
        List<int> this_03;
        int IDMNGAEOCBB;
        CommonRscEnumData.Data pCVar4;
        Vector3 value_00;
        CommonRscStr GStack_a0;

        if ((this.IJKCBJOLJEB) == (null))
        {
            pMVar1 = new WarningTileInfo[(this.GPALPMBAOHK) * (this.HOEBGKOHCJD)];
            this.IJKCBJOLJEB = pMVar1;
            IDMNGAEOCBB = 0;
            while (true)
            {
                if ((pMVar1.Length) <= (IDMNGAEOCBB))
                {
                    break;
                }
                pMVar1 = this.IJKCBJOLJEB;
                this_00 = UPResourceManager.Instance;
                this_01 = TableManager.Instance;
                pCVar4 = CommonRscEnumData.mResourceName_PatternReady;
                GStack_a0 = this_01.GetCommonRscInfo(pCVar4.mId);
                MCEKLEHKBAF = this.IJKCBJOLJEB.Length;
                pEVar2 = this_00.LoadComponent<EffectData>(GStack_a0.mRsc1, MCEKLEHKBAF, "mResourceName_PatternReady");
                pMVar1[IDMNGAEOCBB].mWarningTileEffect = pEVar2;
                pMVar1 = this.IJKCBJOLJEB;
                pEVar2 = pMVar1[IDMNGAEOCBB].mWarningTileEffect;
                this_02 = pEVar2.transform;
                value_00 = this.GetTilePosition(IDMNGAEOCBB);
                this_02.position = value_00;
                pMVar1 = this.IJKCBJOLJEB;
                pEVar2 = pMVar1[IDMNGAEOCBB].mWarningTileEffect;
                value = UtilityClass.StrFormat("Tile_Warning_{0:00}", IDMNGAEOCBB);
                pEVar2.name = value;
                pMVar1 = this.IJKCBJOLJEB;
                this_03 = new();
                pMVar1[IDMNGAEOCBB].mListPawnUID = this_03;
                pMVar1 = this.IJKCBJOLJEB;
                pMVar1[IDMNGAEOCBB].mIsScreenDirectionHide = false;
                pMVar1 = this.IJKCBJOLJEB;
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
        }
        return;
    }

    public void SetActive_Resource(bool KFANMCOGEGM)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.FKDEHPCOFPC;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, KFANMCOGEGM);
        return;
    }

    public void HideTileMarkAllForTutorial()
    {
        EffectData[] pEVar2;
        uint uVar3;

        pEVar2 = this.ICIHDDICGAC;
        if ((pEVar2) != (null))
        {
            uVar3 = 0;
            while (true)
            {
                if ((pEVar2.Length) <= (uVar3))
                {
                    break;
                }
                pEVar2 = this.ICIHDDICGAC;
                pEVar2[uVar3].Stop(false);
                pEVar2 = this.ICIHDDICGAC;
                uVar3 = (uVar3) + (1);
            }
        }
        return;
    }

    public BackImage GetBackImage()
    {
        return this.HMDDIDAANFA;
    }

    public void NotifyPrepare()
    {
        bool bVar1;
        int iVar2;
        MapData pMVar3;
        MapData_Extend pMVar3_ext;
        MeshRenderer pMVar3_mesh;
        BackImage pUVar4;
        GameObject pDVar5;
        MapAnimation this_00;
        BattleCamera this_01;
        GameObject pOVar6;
        GameObject pGVar7;
        Transform pTVar8;
        List<GameObject> pLVar9;
        List<Animator> pLVar9_anim;
        int iVar10;
        List<GameObject> this_02;
        MapData pMVar11;
        Animator pMVar3_anim;
        EffectData pMVar3_eff;

        pOVar6 = this.FKDEHPCOFPC;
        bVar1 = pOVar6 == null;
        if (bVar1)
        {
            LogClass.DebugLogError("NotifyPrepare map", null);
            return;
        }
        pGVar7 = this.FKDEHPCOFPC;
        UtilityClass.SetActiveSafe(pGVar7, true);
        pMVar3 = this.FKDEHPCOFPC.GetComponentInChildren<MapData>();
        this.FBOEEPOKGLK = pMVar3;
        bVar1 = pMVar3 != null;
        if (bVar1)
        {
            pTVar8 = this.FBOEEPOKGLK.TileObject;
            bVar1 = pTVar8 != null;
            if (bVar1)
            {
                pGVar7 = pTVar8.gameObject;
                pMVar3_mesh = pGVar7.GetComponentInChildren<MeshRenderer>();
                this.ABLFIKDPHPO = pMVar3_mesh;
            }
            pTVar8 = this.FBOEEPOKGLK.BackImage;
            bVar1 = pTVar8 != null;
            if (bVar1)
            {
                pOVar6 = pTVar8.gameObject;
                bVar1 = pOVar6 != null;
                if (bVar1)
                {
                    pGVar7 = pTVar8.gameObject;
                    pGVar7.AddComponent<BackImage>();
                    pGVar7 = pTVar8.gameObject;
                    pUVar4 = pGVar7.GetComponent<BackImage>();
                    this.HMDDIDAANFA = pUVar4;
                }
            }
            pLVar9 = this.FBOEEPOKGLK.Animation_RoundStart;
            if ((pLVar9) != (null))
            {
                iVar2 = pLVar9.Count;
                if ((0) < (iVar2))
                {
                    iVar10 = 0;
                    do
                    {
                        pDVar5 = pLVar9[iVar10];
                        pMVar3_anim = pDVar5.GetComponentInChildren<Animator>();
                        bVar1 = pMVar3_anim != null;
                        if (bVar1)
                        {
                            this.HGCMEFPEDDD.Add(pMVar3_anim);
                        }
                        iVar10 = (iVar10) + (1);
                        iVar2 = pLVar9.Count;
                    } while ((iVar10) < (iVar2));
                }
            }
            pLVar9 = this.FBOEEPOKGLK.Effect_RoundStart;
            if ((pLVar9) != (null))
            {
                iVar2 = pLVar9.Count;
                if ((0) < (iVar2))
                {
                    iVar10 = 0;
                    do
                    {
                        this_02 = this.MDGMKJFHNJH;
                        pDVar5 = pLVar9[iVar10];
                        this_02.Add(pDVar5);
                        pDVar5 = pLVar9[iVar10];
                        UtilityClass.SetActiveSafe(pDVar5, true);
                        pDVar5 = pLVar9[iVar10];
                        pMVar3_eff = pDVar5.GetComponentInChildren<EffectData>();
                        bVar1 = pMVar3_eff != null;
                        if (bVar1)
                        {
                            pMVar3_eff.Play(1.0f, Vector3.zero, false, null);
                            this.BBPJEICENJD.Add(pMVar3_eff);
                        }
                        iVar10 = (iVar10) + (1);
                        iVar2 = pLVar9.Count;
                    } while ((iVar10) < (iVar2));
                }
            }
            pLVar9_anim = this.FBOEEPOKGLK.MapAnimComponentList;
            iVar2 = pLVar9_anim.Count;
            if ((0) < (iVar2))
            {
                pGVar7 = this.FBOEEPOKGLK.gameObject;
                this_00 = pGVar7.AddComponent<MapAnimation>();
                pMVar11 = this.FBOEEPOKGLK;
                this.IOAOBINFGJN = this_00;
                this_00.Init(pMVar11.MapAnimComponentList, pMVar11.HJDNJHHJIPG, pMVar11.DGHHOCOBKAL, pMVar11.COBJJJIKOHC, pMVar11.JDIFOIAACNI);
            }
        }
        pMVar3_ext = this.FKDEHPCOFPC.GetComponentInChildren<MapData_Extend>();
        this.ACKAFMACNJB = pMVar3_ext;
        this_01 = BattleCamera.Instance;
        this_01.ResetAdditionalEffectObject(this.KPEELIOAEIA);
        return;
    }

    public int GetMapHeight()
    {
        return this.GPALPMBAOHK;
    }

    public int GetMapWidth()
    {
        return this.HOEBGKOHCJD;
    }

    public void NotifyPrepareRound()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        bool bVar4;
        int iVar5;
        Stage pSVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int local_84;
        IntRect local_80;
        Vector2 local_80_vec;

        local_80 = new();
        Inlined.FUN_01a2743c(ref local_80, int.MinValue, int.MinValue, int.MaxValue, int.MaxValue);
        iVar7 = this.HOEBGKOHCJD;
        this.BGCNKKNPJMA = local_80;
        if ((iVar7) < (1))
        {
            iVar5 = this.GPALPMBAOHK;
        }
        else
        {
            iVar5 = this.GPALPMBAOHK;
            iVar8 = 0;
            do
            {
                if ((0) < (iVar5))
                {
                    iVar12 = 0;
                    iVar11 = int.MaxValue;
                    iVar10 = int.MinValue;
                    iVar9 = -(1);
                    while (true)
                    {
                        iVar7 = (iVar8) + ((iVar7) * (iVar12));
                        pSVar6 = Stage.Instance;
                        iVar1 = this.HOEBGKOHCJD;
                        iVar2 = 0;
                        if ((iVar1) != (0))
                        {
                            iVar2 = (iVar7) / (iVar1);
                        }
                        local_80_vec = new((iVar7) - ((iVar2) * (iVar1)), iVar2);
                        iVar5 = pSVar6.GetCurrentMapTile(local_80_vec);
                        if (((iVar5) != (10000)) && !IsBigBossTile(iVar7))
                        {
                            iVar11 = iVar12;
                        }
                        iVar7 = (iVar9) + (this.GPALPMBAOHK);
                        iVar1 = (iVar8) + ((this.HOEBGKOHCJD) * (iVar7));
                        pSVar6 = Stage.Instance;
                        iVar2 = this.HOEBGKOHCJD;
                        iVar3 = 0;
                        if ((iVar2) != (0))
                        {
                            iVar3 = (iVar1) / (iVar2);
                        }
                        local_80_vec = new((iVar1) - ((iVar3) * (iVar2)), iVar3);
                        iVar5 = pSVar6.GetCurrentMapTile(local_80_vec);
                        if (((iVar5) != (10000)) && !IsBigBossTile(iVar1))
                        {
                            iVar10 = iVar7;
                        }
                        iVar5 = this.GPALPMBAOHK;
                        iVar12 = (iVar12) + (1);
                        if ((iVar5) <= (iVar12))
                        {
                            break;
                        }
                        iVar7 = this.HOEBGKOHCJD;
                        iVar9 = (iVar9) + (-(1));
                    }
                    if ((iVar11) < (this.BGCNKKNPJMA.mMaxY))
                    {
                        this.BGCNKKNPJMA.mMaxY = iVar11;
                    }
                    if ((this.BGCNKKNPJMA.mMinY) < (iVar10))
                    {
                        this.BGCNKKNPJMA.mMinY = iVar10;
                    }
                }
                iVar7 = this.HOEBGKOHCJD;
                iVar8 = (iVar8) + (1);
            } while ((iVar8) < (iVar7));
        }
        if ((0) < (iVar5))
        {
            iVar8 = 0;
            iVar12 = 1;
            do
            {
                if ((0) < (iVar7))
                {
                    iVar9 = 0;
                    iVar10 = int.MaxValue;
                    local_84 = int.MinValue;
                    iVar11 = -(1);
                    do
                    {
                        iVar7 = (iVar9) + ((iVar8) * (iVar7));
                        pSVar6 = Stage.Instance;
                        iVar1 = this.HOEBGKOHCJD;
                        iVar2 = 0;
                        if ((iVar1) != (0))
                        {
                            iVar2 = (iVar7) / (iVar1);
                        }
                        local_80_vec = new((iVar7) - ((iVar2) * (iVar1)), iVar2);
                        iVar5 = pSVar6.GetCurrentMapTile(local_80_vec);
                        if (((iVar5) != (10000)) && !IsBigBossTile(iVar7))
                        {
                            iVar10 = iVar9;
                        }
                        iVar7 = this.HOEBGKOHCJD;
                        iVar1 = (iVar11) + ((iVar12) * (iVar7));
                        pSVar6 = Stage.Instance;
                        iVar2 = this.HOEBGKOHCJD;
                        iVar3 = 0;
                        if ((iVar2) != (0))
                        {
                            iVar3 = (iVar1) / (iVar2);
                        }
                        local_80_vec = new((iVar1) - ((iVar3) * (iVar2)), iVar3);
                        iVar5 = pSVar6.GetCurrentMapTile(local_80_vec);
                        if ((iVar5) != (10000))
                        {
                            bVar4 = this.IsBigBossTile(iVar1);
                            if (!(bVar4))
                            {
                                local_84 = (iVar11) + (iVar7);
                            }
                        }
                        iVar7 = this.HOEBGKOHCJD;
                        iVar9 = (iVar9) + (1);
                        iVar11 = (iVar11) + (-(1));
                    } while ((iVar9) < (iVar7));
                    if ((iVar10) < (this.BGCNKKNPJMA.mMaxX))
                    {
                        this.BGCNKKNPJMA.mMaxX = iVar10;
                    }
                    if ((this.BGCNKKNPJMA.mMinX) < (local_84))
                    {
                        this.BGCNKKNPJMA.mMinX = local_84;
                    }
                }
                iVar8 = (iVar8) + (1);
                iVar12 = (iVar12) + (1);
            } while ((iVar8) < (this.GPALPMBAOHK));
        }
        return;
    }

    public float GetCharacterLightProbeSetValue()
    {
        bool bVar1;
        MapData x;
        float fVar2;

        x = this.FBOEEPOKGLK;
        bVar1 = x == null;
        if (bVar1)
        {
            fVar2 = 1.0f;
        }
        else
        {
            fVar2 = this.FBOEEPOKGLK.CharacterLightProbeSetValue;
        }
        return fVar2;
    }

    public Color GetCharacterOutRimColor()
    {
        bool bVar1;
        MapData x;
        Color CVar2;

        x = this.FBOEEPOKGLK;
        bVar1 = x == null;
        if (bVar1)
        {
            CVar2 = Color.white;
            return CVar2;
        }
        return this.FBOEEPOKGLK.CharacterOutRimColor;
    }

    public float GetCharacterShadowLengthX()
    {
        bool bVar1;
        MapData x;
        float fVar2;

        x = this.FBOEEPOKGLK;
        bVar1 = x == null;
        if (bVar1)
        {
            fVar2 = 1.0f;
        }
        else
        {
            fVar2 = this.FBOEEPOKGLK.CharacterShadowLengthX;
        }
        return fVar2;
    }

    public float GetCharacterShadowLengthY()
    {
        bool bVar1;
        MapData x;
        float fVar2;

        x = this.FBOEEPOKGLK;
        bVar1 = x == null;
        if (bVar1)
        {
            fVar2 = 1.0f;
        }
        else
        {
            fVar2 = this.FBOEEPOKGLK.CharacterShadowLengthY;
        }
        return fVar2;
    }

    public float GetCharacterShadowPower()
    {
        bool bVar1;
        MapData x;
        float fVar2;

        x = this.FBOEEPOKGLK;
        bVar1 = x == null;
        if (bVar1)
        {
            fVar2 = 1.0f;
        }
        else
        {
            fVar2 = this.FBOEEPOKGLK.CharacterShadowPower;
        }
        return fVar2;
    }

    public float GetMapBloom_Intensity()
    {
        return this.FBOEEPOKGLK.intensity_Bloom;
    }

    public float GetMapBloom_Radius()
    {
        return this.FBOEEPOKGLK.radius_Bloom;
    }

    public float GetMapBloom_SoftKnee()
    {
        return this.FBOEEPOKGLK.softKnee_Bloom;
    }

    public float GetMapBloom_ThresholdGamma()
    {
        return this.FBOEEPOKGLK.threshold_Bloom;
    }

    public bool IsBigBossTile(int FGNBLEPEEJI)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        int LAGADCPBHJG;
        Stage this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        Vector2 local_28;

        this_00 = Stage.Instance;
        iVar1 = this.HOEBGKOHCJD;
        iVar2 = 0;
        if ((iVar1) != (0))
        {
            iVar2 = (FGNBLEPEEJI) / (iVar1);
        }
        local_28 = new((FGNBLEPEEJI) - ((iVar2) * (iVar1)), iVar2);
        LAGADCPBHJG = this_00.GetCurrentMapTile(local_28);
        if (((0) < (LAGADCPBHJG)) && ((LAGADCPBHJG) != (10000)))
        {
            this_01 = BattlePartyManager.Instance;
            this_02 = this_01.GetPawnByUID(LAGADCPBHJG, false);
            bVar3 = this_02.GetBigBossShape();
            if (bVar3)
            {
                return true;
            }
        }
        return false;
    }

    public bool IsMapBloom_AntiFlicker()
    {
        return this.FBOEEPOKGLK.antiFlicker_Bloom;
    }

    public void HideWarningTileEffect(int GIEFNOMKNBA)
    {
        int iVar1;
        int uVar2;
        int index;
        WarningTileInfo[] pMVar4;
        EffectData this_00;
        List<int> pLVar5;
        int uVar6;

        pMVar4 = this.IJKCBJOLJEB;
        if ((pMVar4) != (null))
        {
            uVar6 = 0;
            while (true)
            {
                if ((pMVar4.Length) <= (uVar6))
                {
                    break;
                }
                index = 0;
                while (true)
                {
                    pMVar4 = this.IJKCBJOLJEB;
                    pLVar5 = pMVar4[uVar6].mListPawnUID;
                    iVar1 = pLVar5.Count;
                    if ((iVar1) <= (index))
                    {
                        goto LAB_0198420c;
                    }
                    pMVar4 = this.IJKCBJOLJEB;
                    pLVar5 = pMVar4[uVar6].mListPawnUID;
                    iVar1 = pLVar5[index];
                    if ((iVar1) == (GIEFNOMKNBA))
                    {
                        break;
                    }
                    index = (index) + (1);
                }
                pMVar4 = this.IJKCBJOLJEB;
                pLVar5 = pMVar4[uVar6].mListPawnUID;
                pLVar5.RemoveAt(index);
                pMVar4 = this.IJKCBJOLJEB;
                pLVar5 = pMVar4[uVar6].mListPawnUID;
                uVar2 = pLVar5.Count;
                pMVar4 = this.IJKCBJOLJEB;
                if ((uVar2) == (0))
                {
                    this_00 = pMVar4[uVar6].mWarningTileEffect;
                    this_00.Stop(false);
                }
                else
                {
                    RefreshWarningTileEffectState(ref pMVar4[uVar6]);
                }
            LAB_0198420c:
                pMVar4 = this.IJKCBJOLJEB;
                uVar6 = (uVar6) + (1);
            }
        }
        return;
    }

    public void NotifyDieEnemyPartyPawn(int PFKCOOFLJKJ)
    {
        bool bVar1;
        MapData_Extend x;

        x = this.ACKAFMACNJB;
        bVar1 = x != null;
        if ((bVar1) && ((PFKCOOFLJKJ) <= (this.IHNKPIAAMAO)))
        {
            this.IHNKPIAAMAO = PFKCOOFLJKJ;
            this.ACKAFMACNJB.NotifyDiePawnByCheckMission(PFKCOOFLJKJ);
            return;
        }
        return;
    }

    public void StartMapAnimation_End()
    {
        bool bVar1;
        MapAnimation x;

        x = this.IOAOBINFGJN;
        bVar1 = x != null;
        if (bVar1)
        {
            this.IOAOBINFGJN.GotoState_End();
            return;
        }
        return;
    }

    public void StartMapAnimation_Start()
    {
        bool bVar1;
        MapAnimation x;

        x = this.IOAOBINFGJN;
        bVar1 = x != null;
        if (bVar1)
        {
            this.IOAOBINFGJN.GotoState_Start();
            return;
        }
        return;
    }

    public void PlayEffect_RoundStart()
    {
        int iVar1;
        TableManager this_00;
        EffectData pDVar2;
        GameObject BGPFPBHEKJL;
        EffectData this_01;
        int iVar3;
        CommonRscEnumData.Data pCVar4;
        CommonRscStr GStack_70;

        this_00 = TableManager.Instance;
        pCVar4 = CommonRscEnumData.mStr_Animation_RoundStart_BackObject;
        GStack_70 = this_00.GetCommonRscInfo(pCVar4.mId);
        iVar3 = 0;
        while (true)
        {
            iVar1 = this.HGCMEFPEDDD.Count;
            if ((iVar1) <= (iVar3))
            {
                iVar3 = 0;
                while (true)
                {
                    iVar1 = this.BBPJEICENJD.Count;
                    if ((iVar1) <= (iVar3))
                    {
                        return;
                    }
                    pDVar2 = this.BBPJEICENJD[iVar3];
                    if ((pDVar2) == (null))
                    {
                        break;
                    }
                    BGPFPBHEKJL = pDVar2.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    this_01 = this.BBPJEICENJD[iVar3];
                    this_01.Play(1.0f, Vector3.zero, false, null);
                    iVar3 = (iVar3) + (1);
                }
            }
            var pDVar2_a = this.HGCMEFPEDDD[iVar3];
            pDVar2_a.enabled = true;
            pDVar2_a = this.HGCMEFPEDDD[iVar3];
            if ((pDVar2_a) == (null))
            {
                break;
            }
            pDVar2_a.Play(GStack_70.mRscInfoStr, 0, 0.0f);
            iVar3 = (iVar3) + (1);
        }
    }

    public void SetScreenEffect(GameDefine.ESCREEN_DIRECTION_TYPE GFDCMHJJHFD)
    {
        GameDefine.ESCREEN_DIRECTION_TYPE GVar1;
        MeshFilter[] GEABPPPCGNP;
        GameObject pGVar3;
        Color fVar4;
        Color MHKJKPCCFEC;

        GVar1 = GFDCMHJJHFD;
        if ((GVar1) == (GameDefine.ESCREEN_DIRECTION_TYPE.HIDE))
        {
            pGVar3 = this.FKDEHPCOFPC;
            UtilityClass.SetActiveSafe(pGVar3, false);
            return;
        }
        if ((GVar1) == (GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED))
        {
            GEABPPPCGNP = this.FKDEHPCOFPC.GetComponentsInChildren<MeshFilter>();
            fVar4 = GameDefine.BRIGHTNESS_HALF;
        }
        else
        {
            if ((GVar1) != (GameDefine.ESCREEN_DIRECTION_TYPE.NONE))
            {
                return;
            }
            pGVar3 = this.FKDEHPCOFPC;
            UtilityClass.SetActiveSafe(pGVar3, true);
            GEABPPPCGNP = this.FKDEHPCOFPC.GetComponentsInChildren<MeshFilter>();
            fVar4 = GameDefine.BRIGHTNESS_NORMAL;
        }
        MHKJKPCCFEC = fVar4;
        ChangeVertexColor(GEABPPPCGNP, MHKJKPCCFEC);
        return;
    }

    public void ChangeVertexColor(MeshFilter[] GEABPPPCGNP, Color MHKJKPCCFEC)
    {
        int iVar1;
        Mesh this_00;
        Color[] value;
        int uVar3;
        int uVar4;

        uVar3 = 0;
        while (true)
        {
            if ((GEABPPPCGNP.Length) <= (uVar3))
            {
                return;
            }
            if ((GEABPPPCGNP[uVar3]) == (null))
            {
                break;
            }
            this_00 = GEABPPPCGNP[uVar3].mesh;
            iVar1 = this_00.vertexCount;
            value = new Color[iVar1];
            uVar4 = 0;
            while (true)
            {
                iVar1 = this_00.vertexCount;
                if ((iVar1) <= (uVar4))
                {
                    break;
                }
                value[uVar4] = MHKJKPCCFEC;
                uVar4 = (uVar4) + (1);
            }
            this_00.colors = value;
            uVar3 = (uVar3) + (1);
        }
    }

    public void PlayDafaultMapAnimation()
    {
        int iVar1;
        Animator pDVar2;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.HGCMEFPEDDD.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            pDVar2 = this.HGCMEFPEDDD[index];
            if ((pDVar2) == (null))
            {
                break;
            }
            pDVar2.enabled = true;
            pDVar2 = this.HGCMEFPEDDD[index];
            pDVar2.Play("none");
            index = (index) + (1);
        }
    }

    public void RefreshWarningTileEffectState(ref WarningTileInfo JCCLMBNNMMH)
    {
        bool bVar1;
        bool bVar2;
        ECHARACTER_TYPE GVar3;
        int iVar4;
        BattlePartyManager this_00;
        BattlePawn this_01;
        Animator this_02;
        string ppSVar5;
        int index;

        index = 0;
        bVar2 = false;
        bVar1 = false;
        while (true)
        {
            iVar4 = JCCLMBNNMMH.mListPawnUID.Count;
            if ((iVar4) <= (index))
            {
                if ((bVar2) & (bVar1))
                {
                    this_02 = JCCLMBNNMMH.mWarningTileEffect.GetAnimator(0);
                    ppSVar5 = "Base Layer.e_a_common_pattern_ready_02";
                }
                else if (bVar1)
                {
                    this_02 = JCCLMBNNMMH.mWarningTileEffect.GetAnimator(0);
                    ppSVar5 = "Base Layer.e_a_common_pattern_ready_00";
                }
                else
                {
                    if (!(bVar2))
                    {
                        return;
                    }
                    this_02 = JCCLMBNNMMH.mWarningTileEffect.GetAnimator(0);
                    ppSVar5 = "Base Layer.e_a_common_pattern_ready_01";
                }
                this_02.Play(ppSVar5);
                return;
            }
            this_00 = BattlePartyManager.Instance;
            iVar4 = JCCLMBNNMMH.mListPawnUID[index];
            this_01 = this_00.GetPawnByUID(iVar4, false);
            if ((this_01) == (null))
            {
                break;
            }
            GVar3 = this_01.GetCharacterTypeEnum();
            if (GVar3 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                bVar1 = true;
            }
            else
            {
                GVar3 = this_01.GetCharacterTypeEnum();
                bVar2 = (bVar2) || (GVar3 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER));
            }
            index = (index) + (1);
        }
    }

    public Transform GetMapResourceTransform()
    {
        Transform pTVar1;
        pTVar1 = this.FKDEHPCOFPC.transform;
        return pTVar1;
    }

    public void ResetShowHide()
    {
        bool bVar1;
        int iVar2;
        EffectData this_00;
        GameInfo this_01;
        int index;
        MapData_Extend x;
        StageStr GStack_138;

        index = 0;
        while (true)
        {
            iVar2 = this.BBPJEICENJD.Count;
            if ((iVar2) <= (index))
            {
                this_01 = GameInfo.Instance;
                GStack_138 = this_01.CurrentStage;
                if ((GStack_138.mStage_type) == ESTAGE_TYPE.GUILD_WAR_STONE)
                {
                    x = this.ACKAFMACNJB;
                    bVar1 = x != null;
                    if (bVar1)
                    {
                        this.NotifyDieEnemyPartyPawn(this.IHNKPIAAMAO);
                    }
                }
                return;
            }
            this_00 = this.BBPJEICENJD[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Stop(false);
            index = (index) + (1);
        }
    }

    public void ShowWarningTileEffect_ScreenDirection(bool ONABENKMFJP)
    {
        int iVar1;
        GameObject pGVar3;
        WarningTileInfo[] pMVar4;
        List<int> this_00;
        EffectData pEVar5;
        int uVar6;

        pMVar4 = this.IJKCBJOLJEB;
        if ((pMVar4) != (null))
        {
            uVar6 = 0;
            while (true)
            {
                if ((pMVar4.Length) <= (uVar6))
                {
                    break;
                }
                pMVar4 = this.IJKCBJOLJEB;
                this_00 = pMVar4[uVar6].mListPawnUID;
                iVar1 = this_00.Count;
                if ((0) < (iVar1))
                {
                    pMVar4 = this.IJKCBJOLJEB;
                    if (ONABENKMFJP)
                    {
                        if ((pMVar4[uVar6].mIsScreenDirectionHide) != (false))
                        {
                            pMVar4 = this.IJKCBJOLJEB;
                            pEVar5 = pMVar4[uVar6].mWarningTileEffect;
                            pGVar3 = pEVar5.gameObject;
                            pGVar3.SetActive(true);
                            pMVar4 = this.IJKCBJOLJEB;
                            pMVar4[uVar6].mIsScreenDirectionHide = false;
                        }
                    }
                    else
                    {
                        pEVar5 = pMVar4[uVar6].mWarningTileEffect;
                        pGVar3 = pEVar5.gameObject;
                        pGVar3.SetActive(false);
                        pMVar4 = this.IJKCBJOLJEB;
                        pMVar4[uVar6].mIsScreenDirectionHide = true;
                    }
                }
                pMVar4 = this.IJKCBJOLJEB;
                uVar6 = (uVar6) + (1);
            }
        }
        return;
    }

    public void NotifyClear()
    {
        EDevicePerformanceType GVar1;
        UPResourceManager this_00;
        GameObject obj;
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.FKDEHPCOFPC;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        GVar1 = DeviceInfo.GetDeviceMemoryType();
        if ((GVar1) < (GameDefine.EDevicePerformanceType.Normal))
        {
            obj = this.FKDEHPCOFPC;
            UnityEngine.Object.Destroy(obj);
            this_00 = UPResourceManager.Instance;
            this_00.ClearMemoryAndResource();
            return;
        }
        return;
    }

    public void ShowTileTargetMark(Vector2 ILFONPCPNGD)
    {
        int IDMNGAEOCBB;
        EffectData[] pEVar2;
        EffectData this_00;
        Vector3 ELKGHHPHIHC;

        if ((this.BIOMMDAMBGL) != (null))
        {
            IDMNGAEOCBB = this.GetIndex(ILFONPCPNGD);
            if ((-(1)) < (IDMNGAEOCBB))
            {
                pEVar2 = this.BIOMMDAMBGL;
                this_00 = pEVar2[IDMNGAEOCBB];
                ELKGHHPHIHC = this.GetTilePosition(IDMNGAEOCBB);
                this_00.Play_1(null, string.Empty, ELKGHHPHIHC, 1.0f, Vector3.zero, false);
                return;
            }
        }
        return;
    }

    public void GuildbossPhasechangeShader()
    {
        Color value;
        Color value_00;
        bool bVar1;
        int iVar2;
        GameObject pDVar3;
        MeshRenderer pUVar4;
        SkinnedMeshRenderer pUVar4_sk;
        Material pMVar5;
        int index;
        List<GameObject> this_00;
        Color local_90;

        this_00 = this.FBOEEPOKGLK.GuildbossPhasechangeShaderList;
        index = 0;
        do
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pDVar3 = this_00[index];
            pUVar4 = pDVar3.GetComponent<MeshRenderer>();
            bVar1 = pUVar4 != null;
            if (bVar1)
            {
                pMVar5 = pUVar4.material;
                local_90 = new(1.0f, 0.65f, 0.65f, 1.0f);
                value = local_90;
                pMVar5.SetColor("_TintColor", value);
                pMVar5 = pUVar4.material;
                pMVar5.SetFloat("_AlphaIntensity", 0.5f);
                pMVar5 = pUVar4.material;
                pMVar5.SetFloat("_ReflectionIntensity", 1.0f);
            }
            pDVar3 = this_00[index];
            pUVar4_sk = pDVar3.GetComponent<SkinnedMeshRenderer>();
            bVar1 = pUVar4_sk != null;
            if (bVar1)
            {
                pMVar5 = pUVar4_sk.material;
                local_90 = new(1.0f, 0.65f, 0.65f, 1.0f);
                value_00 = local_90;
                pMVar5.SetColor("_TintColor", value_00);
                pMVar5 = pUVar4_sk.material;
                pMVar5.SetFloat("_AlphaIntensity", 0.5f);
                pMVar5 = pUVar4_sk.material;
                pMVar5.SetFloat("_ReflectionIntensity", 1.0f);
            }
            index = (index) + (1);
        } while (true);
    }

    public IntRect GetMapRectWithoutBigBoss()
    {
        return this.BGCNKKNPJMA;
    }

    public bool GetIsTouchInTile(Vector2 HCDMIDFEIBA)
    {
        if (((((0.0f) <= (HCDMIDFEIBA.x)) && ((0.0f) <= (HCDMIDFEIBA.y))) && ((HCDMIDFEIBA.x) < (this.HOEBGKOHCJD))) && ((HCDMIDFEIBA.y) < (this.GPALPMBAOHK)))
        {
            return true;
        }
        return false;
    }

    public bool IsWarningTile(Vector2 ILFONPCPNGD)
    {
        int uVar1;
        int iVar2;
        WarningTileInfo[] pMVar4;
        List<int> this_00;

        if (((this.IJKCBJOLJEB) == (null)) || GetIndex(ILFONPCPNGD) < 0)
        {
            return false;
        }
        uVar1 = GetIndex(ILFONPCPNGD);
        pMVar4 = this.IJKCBJOLJEB;
        if ((uVar1) < (pMVar4.Length))
        {
            this_00 = pMVar4[uVar1].mListPawnUID;
            if ((this_00) != (null))
            {
                iVar2 = this_00.Count;
                return (0) < (iVar2);
            }
        }
        return false;
    }

    public void ShowWarningTileEffect(int GIEFNOMKNBA, List<Vector2> LGFIPLCALIN)
    {
        bool bVar1;
        int IDMNGAEOCBB;
        int iVar2;
        int index;
        WarningTileInfo[] pMVar5;
        List<int> pLVar6;
        EffectData pEVar7;
        Vector2 IMPDMNPAFLN;
        Vector3 ELKGHHPHIHC;

        if ((this.IJKCBJOLJEB) != (null))
        {
            index = 0;
            while (true)
            {
                iVar2 = LGFIPLCALIN.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                IMPDMNPAFLN = LGFIPLCALIN[index];
                IDMNGAEOCBB = this.GetIndex(IMPDMNPAFLN);
                if ((-(1)) < (IDMNGAEOCBB))
                {
                    pMVar5 = this.IJKCBJOLJEB;
                    pLVar6 = pMVar5[IDMNGAEOCBB].mListPawnUID;
                    bVar1 = pLVar6.Contains(GIEFNOMKNBA);
                    if (!(bVar1))
                    {
                        pMVar5 = this.IJKCBJOLJEB;
                        pLVar6 = pMVar5[IDMNGAEOCBB].mListPawnUID;
                        pLVar6.Add(GIEFNOMKNBA);
                        pMVar5 = this.IJKCBJOLJEB;
                        pEVar7 = pMVar5[IDMNGAEOCBB].mWarningTileEffect;
                        bVar1 = pEVar7.GetIsPlaying();
                        if (!(bVar1))
                        {
                            pMVar5 = this.IJKCBJOLJEB;
                            pEVar7 = pMVar5[IDMNGAEOCBB].mWarningTileEffect;
                            ELKGHHPHIHC = this.GetTilePosition(IDMNGAEOCBB);
                            pEVar7.Play_1(null, string.Empty, ELKGHHPHIHC, 1.0f, Vector3.zero, false);
                        }
                        pMVar5 = this.IJKCBJOLJEB;
                        RefreshWarningTileEffectState(ref pMVar5[IDMNGAEOCBB]);
                    }
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void HideTileTargetMarkAll()
    {
        EffectData[] pEVar2;
        int uVar3;

        pEVar2 = this.BIOMMDAMBGL;
        if ((pEVar2) != (null))
        {
            uVar3 = 0;
            while (true)
            {
                if ((pEVar2.Length) <= (uVar3))
                {
                    break;
                }
                pEVar2 = this.BIOMMDAMBGL;
                pEVar2[uVar3].Stop(false);
                pEVar2 = this.BIOMMDAMBGL;
                uVar3 = (uVar3) + (1);
            }
        }
        return;
    }
}