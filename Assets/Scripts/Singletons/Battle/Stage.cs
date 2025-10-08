using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class Stage : MonoSingletonT<Stage>
{
    private int NKGAAGJPCAN;
    private int NEOJPJEOJDG;
    private List<Round> INPDIIAIACC;
    private ScreenDecoManager LMFMNCDLHDM; 
    private WaitForSeconds NEFDENBJMKC;
    private List<GameDefine.CacheFont> CHGIPELDMDA;
    private EStageState NBHJNBMGHPM;

    public int CurrentRoundIndex { get => NKGAAGJPCAN; }
    public int CurrentWaveIndex { get => NEOJPJEOJDG; }
    public int TotalRoundCount { get => INPDIIAIACC.Count; }

    public enum EStageState
    {
        None = 0,
        PrepareRound = 1,
        BeginRound = 2,
        PlayRound = 3,
        ClearRound = 4,
        Ending = 5
    }

    private void Awake()
    {
        return;
    }

    private void Start()
    {
        return;
    }

    private new void OnDestroy()
    {
        bool bVar1;
        int iVar2;
        ScreenDecoManager pSVar3;
        int index;
        List<CacheFont> this_00;
        CacheFont GStack_68;

        this.StopAllCoroutines();
        pSVar3 = this.LMFMNCDLHDM;
        bVar1 = pSVar3 != null;
        if (bVar1)
        {
            pSVar3 = this.LMFMNCDLHDM;
            Destroy(pSVar3);
            this.LMFMNCDLHDM = null;
        }
        this.INPDIIAIACC.Clear();
        this.INPDIIAIACC = null;
        if ((this.CHGIPELDMDA) != (null))
        {
            iVar2 = this.CHGIPELDMDA.Count;
            index = 0;
            while (true)
            {
                this_00 = this.CHGIPELDMDA;
                if ((iVar2) <= (index))
                {
                    break;
                }
                GStack_68 = this_00[index];
                GStack_68.font = null;
                GStack_68.bitmapFont = null;
                this.CHGIPELDMDA[index] = GStack_68;
                index = (index) + (1);
            }
            this_00.Clear();
            this.CHGIPELDMDA = null;
        }
        return;
    }

    public Stage()
    {
        List<Round> this_00;
        List<CacheFont> this_01;

        this.NKGAAGJPCAN = -(1);
        this.NEOJPJEOJDG = -(1);
        this_00 = new();
        this.INPDIIAIACC = this_00;
        this_01 = new();
        this.CHGIPELDMDA = this_01;
    }

    public int GetCurrentStageLimitTurnCount()
    {
        TableManager this_00;
        GameInfo this_01;
        StageStr GStack_220;
        StageStr local_128;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        local_128 = this_01.CurrentStage;
        GStack_220 = this_00.GetStage_1(local_128.mID);
        return GStack_220.mLimitTurnCount;
    }

    public void HideAttackRange(bool PLANKJMLMDI)
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = pRVar2 == null;
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.HideAttackRange(PLANKJMLMDI);
        return;
    }

    public Round GetRound(int NIAOLDPKEHA)
    {
        int iVar1;
        Round pDVar2;
        Round pRVar3;
        if ((-(1)) < (NIAOLDPKEHA))
        {
            iVar1 = this.INPDIIAIACC.Count;
            if ((NIAOLDPKEHA) < (iVar1))
            {
                pDVar2 = this.INPDIIAIACC[NIAOLDPKEHA];
                if ((pDVar2) == (null))
                {
                    return null;
                }
                if ((this.INPDIIAIACC) != (null))
                {
                    pRVar3 = this.INPDIIAIACC[NIAOLDPKEHA];
                    return pRVar3;
                }
            }
        }
        return null;
    }

    public void ShowAttackRange(bool PLANKJMLMDI, List<Vector2> LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF, BattlePawn IGBLBAECHJP, BattlePawnSkillStr NMFCICMOPHD)
    {
        bool bVar1;
        Round pRVar2;
        BattlePawnSkillStr GStack_1a0;
        BattlePawnSkillStr auStack_f8;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (!(bVar1))
        {
            pRVar2 = this.GetRound(this.NKGAAGJPCAN);
            auStack_f8 = NMFCICMOPHD;
            GStack_1a0 = auStack_f8;
            pRVar2.ShowAttackRange(PLANKJMLMDI, LEFFDGDJLMK, MNHMJBLHNJF, IGBLBAECHJP, GStack_1a0);
        }
        return;
    }

    internal void HideTileTargetMarkAll()
    {
        throw new NotImplementedException();
    }

    public void HideTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        bool bVar1;
        Round pRVar2;
        Vector2 ILFONPCPNGD_00;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        ILFONPCPNGD_00 = ILFONPCPNGD;
        pRVar2.HideTileMarkForTutorial(ILFONPCPNGD_00);
        return;
    }

    public void ShowTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        bool bVar1;
        Round pRVar2;
        Vector2 ILFONPCPNGD_00;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        ILFONPCPNGD_00 = ILFONPCPNGD;
        pRVar2.ShowTileMarkForTutorial(ILFONPCPNGD_00);
        return;
    }

}