using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class Round
{
    private Map GCHBKAMHCHC;
    private List<List<int>> NJLDHFDENFG;
    private int PBLCDMIKIHB;
    private bool CDBCLMJBGOM;

    public Round(int NIAOLDPKEHA)
    {
        List<List<int>> this_00;
        GameInfo this_01;
        Map this_02;
        GameDefine.MapTableStr GStack_98;

        this_00 = new();
        this.NJLDHFDENFG = this_00;
        this_01 = GameInfo.Instance;
        GStack_98 = this_01.GetMapTableByRound(NIAOLDPKEHA);
        this.PBLCDMIKIHB = GStack_98.mTableID;
        this_02 = new(GStack_98.mMapPrefabNameStr, GStack_98.mWidth, GStack_98.mHeight, GStack_98.mAdditionalEffectCamera, NIAOLDPKEHA);
        this.GCHBKAMHCHC = this_02;
        this.CDBCLMJBGOM = false;
    }

    public void HideAttackRange(bool PLANKJMLMDI)
    {
        this.GCHBKAMHCHC.HideAttackRange(PLANKJMLMDI);
        return;
    }

    public void ShowAttackRange(bool PLANKJMLMDI, List<Vector2> LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF, BattlePawn IGBLBAECHJP, BattlePawnSkillStr NMFCICMOPHD)
    {
        Map this_00;
        BattlePawnSkillStr GStack_190;
        BattlePawnSkillStr auStack_e8;

        this_00 = this.GCHBKAMHCHC;
        auStack_e8 = NMFCICMOPHD;
        GStack_190 = auStack_e8;
        this_00.ShowAttackRange(PLANKJMLMDI, LEFFDGDJLMK, MNHMJBLHNJF, IGBLBAECHJP, GStack_190);
        return;
    }

    public void HideTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        this.GCHBKAMHCHC.HideTileMarkForTutorial(ILFONPCPNGD);
        return;
    }

    public void ShowTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        this.GCHBKAMHCHC.ShowTileMarkForTutorial(ILFONPCPNGD);
        return;
    }

    public void CreateTileMarkEffectForTutorial()
    {
        this.GCHBKAMHCHC.CreateTileMarkEffectForTutorial();
        return;
    }

    public void CreateTileTargetMarkEffect()
    {
        this.GCHBKAMHCHC.CreateTileTargetMarkEffect();
        return;
    }

    public void CreateWarningTileEffect()
    {
        this.GCHBKAMHCHC.CreateWarningTileEffect();
        return;
    }

    public void SetActive_MapResource(bool KFANMCOGEGM)
    {
        this.GCHBKAMHCHC.SetActive_Resource(KFANMCOGEGM);
        return;
    }

    public int GetTile(Vector2 CGBNABAHNKJ)
    {
        int iVar1;
        List<int> this_00;

        this_00 = this.NJLDHFDENFG[(int)CGBNABAHNKJ.y];
        iVar1 = this_00[(int)CGBNABAHNKJ.x];
        return iVar1;
    }

    public void HideTileMarkAllForTutorial()
    {
        this.GCHBKAMHCHC.HideTileMarkAllForTutorial();
        return;
    }

    public void NotifyPrepare()
    {
        bool bVar1;
        BackImage pBVar2;

        this.GCHBKAMHCHC.NotifyPrepare();
        pBVar2 = this.GCHBKAMHCHC.GetBackImage();
        bVar1 = pBVar2 != null;
        if (bVar1)
        {
            pBVar2 = this.GCHBKAMHCHC.GetBackImage();
            pBVar2.SetVisible(true);
            return;
        }
        return;
    }

    public void InitTile()
    {
        int iVar1;
        int iVar2;
        List<int> pLVar3;
        TableManager this_00;
        int iVar4;
        int index;
        List<List<int>> this_01;
        int iVar5;
        Vector2 CGBNABAHNKJ;
        MapTableStr GStack_a8;

        iVar4 = 0;
        while (true)
        {
            iVar1 = this.NJLDHFDENFG.Count;
            this_01 = this.NJLDHFDENFG;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            pLVar3 = this_01[iVar4];
            pLVar3.Clear();
            iVar4 = (iVar4) + (1);
        }
        this_01.Clear();
        iVar1 = this.GCHBKAMHCHC.GetMapWidth();
        if ((this.GCHBKAMHCHC) != (null))
        {
            iVar2 = this.GCHBKAMHCHC.GetMapHeight();
            if ((0) < (iVar2))
            {
                iVar4 = 0;
                do
                {
                    pLVar3 = new();
                    iVar5 = iVar1;
                    if ((0) < (iVar1))
                    {
                        do
                        {
                            pLVar3.Add(0);
                            iVar5 = (iVar5) + (-(1));
                        } while ((iVar5) != (0));
                    }
                    this.NJLDHFDENFG.Add(pLVar3);
                    iVar4 = (iVar4) + (1);
                } while ((iVar4) != (iVar2));
            }
            this_00 = TableManager.Instance;
            if ((this_00) != (null))
            {
                GStack_a8 = this_00.GetMapTable(this.PBLCDMIKIHB);
                index = 0;
                while (true)
                {
                    iVar1 = GStack_a8.mBlockTileList.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    CGBNABAHNKJ = GStack_a8.mBlockTileList[index];
                    this.SetBlockTile(CGBNABAHNKJ);
                    index = (index) + (1);
                }
                if ((GStack_a8.mBlockTileList) != (null))
                {
                    iVar1 = GStack_a8.mBlockTileList.Count;
                    this.CDBCLMJBGOM = (0) < (iVar1);
                    return;
                }
            }
        }
    }

    public void NotifyPrepareRound()
    {
        this.GCHBKAMHCHC.NotifyPrepareRound();
        return;
    }

    public float GetCurrentMap_CharacterLightProbeSetValue()
    {
        float fVar1;
        fVar1 = this.GCHBKAMHCHC.GetCharacterLightProbeSetValue();
        return fVar1;
    }

    public Color GetCurrentMap_CharacterOutRimColor()
    {
        Color CVar1;
        CVar1 = this.GCHBKAMHCHC.GetCharacterOutRimColor();
        return CVar1;
    }

    public float GetCurrentMap_CharacterShadowLengthX()
    {
        float fVar1;
        fVar1 = this.GCHBKAMHCHC.GetCharacterShadowLengthX();
        return fVar1;
    }

    public float GetCurrentMap_CharacterShadowLengthY()
    {
        float fVar1;
        fVar1 = this.GCHBKAMHCHC.GetCharacterShadowLengthY();
        return fVar1;
    }

    public float GetCurrentMap_CharacterShadowPower()
    {
        float fVar1;
        fVar1 = this.GCHBKAMHCHC.GetCharacterShadowPower();
        return fVar1;
    }

    public float GetMapBloom_Intensity()
    {
        float fVar1;
        fVar1 = this.GCHBKAMHCHC.GetMapBloom_Intensity();
        return fVar1;
    }

    public float GetMapBloom_Radius()
    {
        float fVar1;
        fVar1 = this.GCHBKAMHCHC.GetMapBloom_Radius();
        return fVar1;
    }

    public float GetMapBloom_SoftKnee()
    {
        float fVar1;
        fVar1 = this.GCHBKAMHCHC.GetMapBloom_SoftKnee();
        return fVar1;
    }

    public float GetMapBloom_ThresholdGamma()
    {
        float fVar1;
        fVar1 = this.GCHBKAMHCHC.GetMapBloom_ThresholdGamma();
        return fVar1;
    }

    public int GetMapHeight()
    {
        int iVar1;
        iVar1 = this.GCHBKAMHCHC.GetMapHeight();
        return iVar1;
    }

    public int GetMapWidth()
    {
        int iVar1;
        iVar1 = this.GCHBKAMHCHC.GetMapWidth();
        return iVar1;
    }

    public bool IsMapBloom_AntiFlicker()
    {
        bool bVar1;
        bVar1 = this.GCHBKAMHCHC.IsMapBloom_AntiFlicker();
        return bVar1;
    }

    public void SetBlockTile(Vector2 CGBNABAHNKJ)
    {
        List<int> this_00;
        this_00 = this.NJLDHFDENFG[(int) CGBNABAHNKJ.y];
        this_00[(int)CGBNABAHNKJ.x] = 10000;
        return;
    }

    public void SetTile(Vector2 CGBNABAHNKJ, List<Vector2> MBABIMEILAI, int LAGADCPBHJG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        List<int> this_00;
        int index;
        int index_00;
        int index_01;
        Vector2 VVar4;
        Vector2 VVar5;

        iVar1 = this.GCHBKAMHCHC.GetMapWidth();
        iVar2 = this.GCHBKAMHCHC.GetMapHeight();
        index = 0;
        while (true)
        {
            iVar3 = MBABIMEILAI.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            VVar4 = MBABIMEILAI[index];
            if ((MBABIMEILAI) == (null))
            {
                break;
            }
            VVar5 = MBABIMEILAI[index];
            index_01 = (int)((CGBNABAHNKJ.y) + (VVar5.y));
            if ((index_01) < (iVar2))
            {
                index_00 = (int)((CGBNABAHNKJ.x) + (VVar4.x));
                if (((index_00) < (iVar1)) && ((-(1)) < ((index_01) | (index_00))))
                {
                    this_00 = this.NJLDHFDENFG[index_01];
                    this_00[index_00] = LAGADCPBHJG;
                }
            }
            index = (index) + (1);
        }
    }

    public void HideWarningTileEffect(int GIEFNOMKNBA)
    {
        this.GCHBKAMHCHC.HideWarningTileEffect(GIEFNOMKNBA);
        return;
    }

    public void NotifyDieEnemyPartyPawn(int PFKCOOFLJKJ)
    {
        this.GCHBKAMHCHC.NotifyDieEnemyPartyPawn(PFKCOOFLJKJ);
        return;
    }

    public void StartMapAnimation_End()
    {
        this.GCHBKAMHCHC.StartMapAnimation_End();
        return;
    }

    public void StartMapAnimation_Start()
    {
        this.GCHBKAMHCHC.StartMapAnimation_Start();
        return;
    }

    public void PlayEffect_RoundStart()
    {
        this.GCHBKAMHCHC.PlayEffect_RoundStart();
        return;
    }

    public void SetScreenEffect(GameDefine.ESCREEN_DIRECTION_TYPE GFDCMHJJHFD)
    {
        bool bVar1;
        BackImage pBVar2;

        this.GCHBKAMHCHC.SetScreenEffect(GFDCMHJJHFD);
        pBVar2 = this.GCHBKAMHCHC.GetBackImage();
        bVar1 = pBVar2 != null;
        if (bVar1)
        {
            pBVar2 = this.GCHBKAMHCHC.GetBackImage();
            pBVar2.SetScreenEffect(GFDCMHJJHFD);
            return;
        }
        return;
    }

    public void PlayDafaultMapAnimation()
    {
        this.GCHBKAMHCHC.PlayDafaultMapAnimation();
        return;
    }

    public Transform GetMapResourceTransform()
    {
        Transform pTVar1;
        pTVar1 = this.GCHBKAMHCHC.GetMapResourceTransform();
        return pTVar1;
    }

    public void ResetShowHide()
    {
        this.GCHBKAMHCHC.ResetShowHide();
        return;
    }

    public void ShowWarningTileEffect_ScreenDirection(bool ONABENKMFJP)
    {
        this.GCHBKAMHCHC.ShowWarningTileEffect_ScreenDirection(ONABENKMFJP);
        return;
    }

    public void NotifyClear()
    {
        bool bVar1;
        BackImage pBVar2;

        this.GCHBKAMHCHC.NotifyClear();
        pBVar2 = this.GCHBKAMHCHC.GetBackImage();
        bVar1 = pBVar2 != null;
        if (bVar1)
        {
            pBVar2 = this.GCHBKAMHCHC.GetBackImage();
            pBVar2.SetVisible(false);
            return;
        }
        return;
    }

    public void ShowTileTargetMark(Vector2 ILFONPCPNGD)
    {
        this.GCHBKAMHCHC.ShowTileTargetMark(ILFONPCPNGD);
        return;
    }

    public void GuildbossPhasechangeShader()
    {
        this.GCHBKAMHCHC.GuildbossPhasechangeShader();
        return;
    }

    public IntRect GetMapRectWithoutBigBoss()
    {
        IntRect GVar1;

        GVar1 = this.GCHBKAMHCHC.GetMapRectWithoutBigBoss();
        return GVar1;
    }

    public bool GetIsTouchInTile(Vector2 HCDMIDFEIBA)
    {
        bool bVar1;
        bVar1 = this.GCHBKAMHCHC.GetIsTouchInTile(HCDMIDFEIBA);
        return bVar1;
    }

    public bool IsWarningTile(Vector2 ILFONPCPNGD)
    {
        bool bVar1;
        bVar1 = this.GCHBKAMHCHC.IsWarningTile(ILFONPCPNGD);
        return bVar1;
    }

    public void ShowWarningTileEffect(int GIEFNOMKNBA, List<Vector2> LGFIPLCALIN)
    {
        this.GCHBKAMHCHC.ShowWarningTileEffect(GIEFNOMKNBA, LGFIPLCALIN);
        return;
    }

    public void HideTileTargetMarkAll()
    {
        this.GCHBKAMHCHC.HideTileTargetMarkAll();
        return;
    }

}