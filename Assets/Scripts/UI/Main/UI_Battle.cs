using Goto;
using Quest.Struct;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;
using static Goto.ToMove;
using static Story.Enum;
using static UI_Battle_Timebar;
using static UPResourceManager;
using static WorldBossAttackManager;

public class UI_Battle : BaseMainUI
{
    // Fields
    public static Vector3 HidePos;
    private Camera GFFKHJCBHBL;
    private Camera IIFNNAHLBMH;
    private UI_Battle_RoundAni AOBLJBFOLLO;
    private UI_Battle_Boss_Appear PNOFLOGGOIL;
    private UI_Battle_Boss_Appear_Big CJMHJIDDGLG;
    private UI_Battle_Boss_Appear_Big_Phase AJEAKPKGOGN;
    private UI_Battle_Boss_Appear_Guild EHELOCNHMKG;
    private UI_Battle_Boss_Appear_Guild_Phase CPLMDLANBGD;
    private UI_Battle_MidBoss_Appear BBLHGAPANDK;
    private UI_Battle_Pause PHAIKMLMGJI;
    private UI_Battle_Pause_Arena LKGEMBPMPFA;
    private UI_Battle_SystemMenu IJDKOEDNKNK;
    private UI_Battle_Portraits CIOICHDIEAK;
    private UI_Battle_Character CLJDIHNGHEG;
    private UI_Battle_BossHp HENMCHOMMMH;
    private UI_Battle_Btn_BossSkill NLLBMHGJLPL;
    private UI_Battle_DamageGroup EEJAPJPGIDP;
    private UI_Battle_Mission MOCLJFOGDJK;
    private UI_Battle_PlayerInfo AKOPDKPLLNL;
    private UI_Battle_EnemyInfo JGCNNLIODOA;
    private UI_Battle_Notification CHOGLBOFJJG;
    private UI_Battle_Revival NBJAEOFFJPB;
    private UI_Battle_NoMoreTurn NOILKHIOAJJ;
    private UI_Battle_SuddenDeath PMLCNDOBEOO;
    private UI_Fade2 CGGAPBFEEFP;
    private UI_Screen_Flash CKNDHLGGLNC;
    private UI_Battle_Goal MGPNDHJMMLA;
    private UI_Battle_Ap PAAJNDFDNIJ;
    private Plane ENNJDDJPFFC;
    private UI_Battle_Hp[] LJEEOPMKFOJ;
    private UI_Battle_Debug_GraphicQuality MNGKCFIJPBO;
    private UI_Battle_TurnEnd NPNANDHPEID;
    private UI_Battle_Stage BMLIHKIJGII;
    private UI_Battle_Timebar KLJPALPBHBF;
    private UI_Battle_View LLOEIJDHKJA;
    private UI_Battle_IsAuto DMHFHKMLIFE;
    private UI_Battle_Rage MANOHKJIALD;
    private UI_Battle_WaitingCoolSkillCancel NCMNFMMNCCP;
    private UI_Battle_BossShield KPBAOMJDLFL;
    private UI_Battle_WeakPoint APLPCCFGDIF;
    private UI_Battle_Combo KFFBOFKJKPN;
    private UI_Battle_SpecialAttack FIPMICBDBKA;
    private UI_Battle_Target_Boss HHHBNDCHKHB;
    private UI_Battle_Notification_Repeat FFHHALMAMLF;
    private UIButton CFKNKGOCDGH;
    private UIButton CKDIPJPPMDD;
    private bool BECLONGMKLB;
    private bool NLBGHJDMEHL;
    private TweenColor APKBHGLIBOC;
    private TweenColor IAGFMFCOGMH;
    private bool JPEBHGNLHPP;
    private bool DPJCBOAEAJC;
    private GameObject LKDIGAIMHPM;
    private UIProgressBar KGLHHBLFCJC;
    private UILabel KCAGBJMOBOG;

    private bool _ILDEJFGEGOP_k__BackingField;

    public static UI_Battle Instance
    {
        get
        {
            var this_00 = UIManager.Instance;
            var pUVar2 = this_00.GetCurrentMainUI() as UI_Battle;
            return pUVar2;
        }
    }

    public void OnDestroy()
    {
        UI_Battle_Hp[] pUVar3;
        int uVar4;

        pUVar3 = this.LJEEOPMKFOJ;
        if (((pUVar3) != (null)) && pUVar3.Length > 0)
        {
            uVar4 = 0;
            while (true)
            {
                pUVar3[uVar4] = null;
                if (pUVar3.Length - 1 == uVar4)
                {
                    break;
                }
                pUVar3 = this.LJEEOPMKFOJ;
                uVar4 = (uVar4) + (1);
            }
        }
        this.GFFKHJCBHBL = null;
        this.IIFNNAHLBMH = null;
        this.CFKNKGOCDGH = null;
        this.CKDIPJPPMDD = null;
        return;
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        GameObject this_00;
        UPTutorialManager this_01;
        CommonMessageBox this_02;
        TableManager this_03;
        string NIALLLEJJJA;
        string AACDGMKJPIM;

        if ((this._ILDEJFGEGOP_k__BackingField) == (false))
        {
            this_01 = UPTutorialManager.Instance;
            bVar1 = this_01.IsRunning;
            if (bVar1)
            {
                this_02 = CommonMessageBox.Instance;
                this_03 = TableManager.Instance;
                NIALLLEJJJA = this_03.GetDescription("common_msg0029");
                AACDGMKJPIM = String.Empty;
                this_02.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, null);
                return;
            }
        }
        else
        {
            this_00 = this.IJDKOEDNKNK.gameObject;
            bVar1 = this_00.activeSelf;
            if (bVar1)
            {
                this.ShowPause();
                return;
            }
        }
        return;
    }

    static UI_Battle()
    {
        HidePos = new(10000, 0, 0);
    }

    public void OffEnemyInfo()
    {
        GameObject BGPFPBHEKJL;
        UPTutorialManager this_00;

        BGPFPBHEKJL = this.JGCNNLIODOA.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = UPTutorialManager.Instance;
        this_00.ShowSkipButtonPrequel(true);
        return;
    }

    public void OffPlayerInfo()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.AKOPDKPLLNL.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void ShowPause()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        BattlePartyManager pBVar3;
        BattleParty this_00;
        GameInfo this_01;
        TimeController this_02;
        GameObject pGVar4;
        Camera x;
        UIManager this_03;
        UICamera this_04;
        UI_Battle_Pause x_00;
        UI_Battle_Pause_Arena x_01;

        pBVar3 = BattlePartyManager.Instance;
        this_00 = pBVar3.GetUserParty();
        this_00.HideNotUserPawnInfo();
        this_01 = GameInfo.Instance;
        GVar2 = this_01.GetStageType();
        if (GVar2 != GameDefine.ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_02 = TimeController.Instance;
            this_02.NotifyGamePause(true);
        }
        x_00 = this.PHAIKMLMGJI;
        bVar1 = x_00 != null;
        if (bVar1)
        {
            pGVar4 = this.PHAIKMLMGJI.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, true);
        }
        x_01 = this.LKGEMBPMPFA;
        bVar1 = x_01 != null;
        if (bVar1)
        {
            pGVar4 = this.LKGEMBPMPFA.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, true);
        }
        pBVar3 = BattlePartyManager.Instance;
        x = pBVar3.GetCurSkillCamera();
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_03 = UIManager.Instance;
        this_04 = this_03.mUiCamera;
        pGVar4 = this_04.gameObject;
        pGVar4.SetActive(true);
        return;
    }

    public void OffTargetMark()
    {
        UI_Battle_Hp[] pUVar2;
        uint uVar3;
        uVar3 = 0;
        while (true)
        {
            if ((this.LJEEOPMKFOJ.Length) <= (uVar3))
            {
                this.HHHBNDCHKHB.Show(null, UI_Battle_Target_Boss.eCOLOR.NONE);
                return;
            }
            pUVar2 = this.LJEEOPMKFOJ;
            if ((pUVar2.Length) <= (uVar3))
            {
                break;
            }
            pUVar2[uVar3].ShowTargetMark(false);
            uVar3 = (uVar3) + (1);
        }
    }

    public void ShowIngameUI(bool HMJKFJGNEOP)
    {
        bool bVar1;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        UPTutorialManager this_00;
        RealTimePvPManager pRVar4;
        GameObject pGVar5;
        TableManager this_01;
        UIManager pUVar6;
        CommonMessageBox this_02;
        BattlePawn x;
        GameObject pUVar7;
        IEnumerator routine;
        GameInfo pGVar8;
        Transform pTVar9;
        UI_Battle_Pause x_00;
        UI_Battle_Pause_Arena x_01;
        UI_Battle_Rage x_02;
        UI_Battle_Boss_Appear_Guild_Phase x_03;
        UI_Battle_Ap this_03;
        UI_Battle_Stage this_04;
        UI_Battle_WaitingCoolSkillCancel pUVar11;
        UI_Battle_BossShield pUVar12;
        UI_Battle_WeakPoint pUVar13;
        Vector3 VVar14;
        StageStr GStack_158;

        this.NLBGHJDMEHL = HMJKFJGNEOP;
        this.ShowBossSkill(HMJKFJGNEOP);
        this_00 = UPTutorialManager.Instance;
        this_00.ShowSkipButtonPrequel((this.NLBGHJDMEHL) != (false));
        this._ILDEJFGEGOP_k__BackingField = HMJKFJGNEOP;
        if (!(HMJKFJGNEOP))
        {
            this.IJDKOEDNKNK.ShowChat(false);
            this_01 = TableManager.Instance;
            bVar1 = this_01.IsBlockedFunctionControl("chat_auto_close_disable");
            if (!(bVar1))
            {
                pUVar6 = UIManager.Instance;
                pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_Community_Info_Popup);
                pUVar6 = UIManager.Instance;
                pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo);
                pUVar6 = UIManager.Instance;
                pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip);
                pUVar6 = UIManager.Instance;
                pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Relic);
                pUVar6 = UIManager.Instance;
                pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
            }
            this_02 = CommonMessageBox.Instance;
            this_02.Close(CommonMessageBox.MessageBoxID.Battle_001);
            pRVar4 = RealTimePvPManager.Instance;
            RVar2 = pRVar4.GetRealTimePvpState();
            if ((RVar2) == (RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING) || RVar2 == RealTimePvPManager.EREALTIMEPVP_STATE.REPLAY)
            {
                pGVar5 = this.LLOEIJDHKJA.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
            }
            pGVar5 = this.CIOICHDIEAK.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.CLJDIHNGHEG.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            x_00 = this.PHAIKMLMGJI;
            bVar1 = x_00 != null;
            if (bVar1)
            {
                pGVar5 = this.PHAIKMLMGJI.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
            }
            x_01 = this.LKGEMBPMPFA;
            bVar1 = x_01 != null;
            if (bVar1)
            {
                pGVar5 = this.LKGEMBPMPFA.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
            }
            pGVar5 = this.IJDKOEDNKNK.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.JGCNNLIODOA.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.AKOPDKPLLNL.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.NBJAEOFFJPB.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.MOCLJFOGDJK.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            this.ShowHps(false);
            pGVar5 = this.PAAJNDFDNIJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.NPNANDHPEID.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.MGPNDHJMMLA.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.PMLCNDOBEOO.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.BMLIHKIJGII.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.KLJPALPBHBF.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pGVar5 = this.DMHFHKMLIFE.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            this.StopAllCoroutines();
            x_02 = this.MANOHKJIALD;
            bVar1 = x_02 != null;
            if (bVar1)
            {
                pGVar5 = this.MANOHKJIALD.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
            }
            x_03 = this.CPLMDLANBGD;
            bVar1 = x_03 != null;
            if (bVar1)
            {
                pGVar5 = this.CPLMDLANBGD.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
            }
            pUVar11 = this.NCMNFMMNCCP;
            bVar1 = pUVar11 != null;
            if (bVar1)
            {
                pTVar9 = this.NCMNFMMNCCP.transform;
                pTVar9.localPosition = UI_Battle.HidePos;
            }
            pUVar12 = this.KPBAOMJDLFL;
            bVar1 = pUVar12 != null;
            if (bVar1)
            {
                pTVar9 = this.KPBAOMJDLFL.transform;
                pTVar9.localPosition = UI_Battle.HidePos;
            }
            pUVar13 = this.APLPCCFGDIF;
            bVar1 = pUVar13 != null;
            if (bVar1)
            {
                pTVar9 = this.APLPCCFGDIF.transform;
                pTVar9.localPosition = UI_Battle.HidePos;
            }
            pGVar8 = GameInfo.Instance;
            GVar3 = pGVar8.GetStageType();
            if (GVar3 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                return;
            }
            if ((this.LKDIGAIMHPM) != (null))
            {
                this.LKDIGAIMHPM.SetActive(false);
                return;
            }
        }
        pRVar4 = RealTimePvPManager.Instance;
        RVar2 = pRVar4.GetRealTimePvpState();
        if (RVar2 == RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING)
        {
            pGVar5 = this.LLOEIJDHKJA.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
        }
        else
        {
            pGVar5 = this.IJDKOEDNKNK.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            bVar1 = Flag.IsOpenning;
            if (!(bVar1))
            {
                this.IJDKOEDNKNK.ShowChat(true);
            }
            pGVar5 = this.MGPNDHJMMLA.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            this.MGPNDHJMMLA.ShowGoalButtonEffect();
            pUVar7 = this.PAAJNDFDNIJ.gameObject;
            UtilityClass.SetActiveSafe(pUVar7, true);
            this_03 = this.PAAJNDFDNIJ;
            x = GetFixedBoss();
            bVar1 = x == null;
            this_03.ShowEnemyAp(bVar1);
            pGVar8 = GameInfo.Instance;
            GStack_158 = pGVar8.CurrentStage;
            if (GStack_158.mStage_type != ESTAGE_TYPE.REALTIME_PVP_STAGE)
            {
                pGVar5 = this.BMLIHKIJGII.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, true);
                this.BMLIHKIJGII.SetStageName();
                pGVar8 = GameInfo.Instance;
                GStack_158 = pGVar8.CurrentStage;
                if (GStack_158.mStage_type == ESTAGE_TYPE.RIVAL)
                {
                    this_04 = this.BMLIHKIJGII;
                    bVar1 = false;
                }
                else
                {
                    pGVar8 = GameInfo.Instance;
                    GStack_158 = pGVar8.CurrentStage;
                    if (GStack_158.mStage_type == ESTAGE_TYPE.PVP_STAGE)
                    {
                        this_04 = this.BMLIHKIJGII;
                        bVar1 = false;
                    }
                    else
                    {
                        pGVar8 = GameInfo.Instance;
                        GStack_158 = pGVar8.CurrentStage;
                        if (GStack_158.mStage_type == ESTAGE_TYPE.WORLD_BOSS)
                        {
                            this_04 = this.BMLIHKIJGII;
                            bVar1 = false;
                        }
                        else
                        {
                            pGVar8 = GameInfo.Instance;
                            GStack_158 = pGVar8.CurrentStage;
                            if (GStack_158.mStage_type == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                            {
                                this_04 = this.BMLIHKIJGII;
                                bVar1 = false;
                            }
                            else
                            {
                                this_04 = this.BMLIHKIJGII;
                                bVar1 = true;
                            }
                        }
                    }
                }
                this_04.SetCurRound(bVar1);
            }
            pGVar8 = GameInfo.Instance;
            bVar1 = pGVar8.IsAutoBattle;
            if (bVar1)
            {
                this.ShowPortraits(true);
            }
        }
        pGVar5 = this.MOCLJFOGDJK.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        this.MOCLJFOGDJK.SetTurn();
        this.ShowHps(true);
        pUVar7 = this.DMHFHKMLIFE.gameObject;
        UtilityClass.SetActiveSafe(pUVar7, true);
        routine = UpdateHpbars(this.LJEEOPMKFOJ);
        this.StartCoroutine(routine);
        pGVar5 = this.PMLCNDOBEOO.gameObject;
        pGVar5.SetActive(true);
        pGVar8 = GameInfo.Instance;
        bVar1 = pGVar8.IsPlayingRepeatBattle();
        if ((!(bVar1)) || ((this.JPEBHGNLHPP) != (false)))
        {
            pGVar8 = GameInfo.Instance;
            bVar1 = pGVar8.IsPlayingCronusSeriesBattle();
            if ((!(bVar1)) || ((this.JPEBHGNLHPP) != (false)))
            {
                pGVar8 = GameInfo.Instance;
                bVar1 = pGVar8.IsPlayingPvpSeriesBattle();
                if ((!(bVar1)) || ((this.JPEBHGNLHPP) != (false)))
                {
                    goto LAB_0181b8d0;
                }
            }
        }
        this.ClickAuto(true);
        this.JPEBHGNLHPP = true;
    LAB_0181b8d0:
        pUVar11 = this.NCMNFMMNCCP;
        bVar1 = pUVar11 != null;
        if (bVar1)
        {
            pTVar9 = this.NCMNFMMNCCP.transform;
            VVar14 = Vector3.zero;
            pTVar9.localPosition = VVar14;
        }
        pUVar12 = this.KPBAOMJDLFL;
        bVar1 = pUVar12 != null;
        if (bVar1)
        {
            pTVar9 = this.KPBAOMJDLFL.transform;
            VVar14 = Vector3.zero;
            pTVar9.localPosition = VVar14;
        }
        pUVar13 = this.APLPCCFGDIF;
        bVar1 = pUVar13 != null;
        if (bVar1)
        {
            pTVar9 = this.APLPCCFGDIF.transform;
            VVar14 = Vector3.zero;
            pTVar9.localPosition = VVar14;
        }
        pGVar8 = GameInfo.Instance;
        if ((pGVar8) != (null))
        {
            GVar3 = pGVar8.GetStageType();
            if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                this.LKDIGAIMHPM.SetActive(true);
            }
            return;
        }
    }

    public IEnumerator UpdateHpbars(UI_Battle_Hp[] hps)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1 = false;
        UI_Battle_Hp[] pUVar3;
        uint uVar4;

        while (true)
        {
            if ((DKPPOLODFOJ) < (2))
            {
                uVar4 = 0;
                DKPPOLODFOJ = -(1);
                while (true)
                {
                    if ((hps.Length) <= (uVar4))
                    {
                        break;
                    }
                    pUVar3 = hps;
                    pUVar3[uVar4].UpdateState();
                    uVar4 = (uVar4) + (1);
                }
                bVar1 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else yield break;
        }
    }

    public void ClickAuto(bool AMFGANDCBNN)
    {
        this.IJDKOEDNKNK.ClickAuto(AMFGANDCBNN);
        return;
    }

    public void ShowBossSkill(bool EHBAEIFKANF)
    {
        bool bVar1;
        UI_Battle_Btn_BossSkill x;
        x = this.NLLBMHGJLPL;
        bVar1 = x != null;
        if (bVar1)
        {
            this.NLLBMHGJLPL.Show(EHBAEIFKANF);
            return;
        }
        return;
    }

    public void ShowHps(bool POCNBNHDDBG)
    {
        int iVar1;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn AJJEPFPPHON;
        GameObject pGVar3;
        UI_Battle_Hp[] pUVar4;
        int index;
        uint uVar5;
        GameDefine.DamageStr GStack_88;

        if (POCNBNHDDBG)
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetCurrentRoundAllPawnList(false);
            index = 0;
            while (true)
            {
                iVar1 = this_01.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                AJJEPFPPHON = this_01[index];
                GStack_88 = new();
                this.SetHP(AJJEPFPPHON, true, GStack_88, false);
                index = (index) + (1);
            }
            return;
        }
        uVar5 = 0;
        while (true)
        {
            if ((this.LJEEOPMKFOJ.Length) <= (uVar5))
            {
                pGVar3 = this.HENMCHOMMMH.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                return;
            }
            pUVar4 = this.LJEEOPMKFOJ;
            if ((pUVar4.Length) <= (uVar5))
            {
                break;
            }
            pGVar3 = pUVar4[uVar5].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            uVar5 = (uVar5) + (1);
        }
    }

    public void SetHP(BattlePawn AJJEPFPPHON, bool DEDFADGOJLP, GameDefine.DamageStr OHHLEPDKMCN, bool FNLABJLIBFA)
    {
        bool bVar1;
        UI_Battle this_00;
        GameObject pGVar2;
        UI_Battle_Hp this_01;
        UI_Battle_BossHp this_02;
        GameDefine.DamageStr GStack_d0;
        DamageStr auStack_88;

        this_00 = this;
        bVar1 = this_00.IsStaticBoss(AJJEPFPPHON);
        if (bVar1)
        {
            if (DEDFADGOJLP)
            {
                pGVar2 = this.HENMCHOMMMH.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
            }
            this_02 = this.HENMCHOMMMH;
            auStack_88 = OHHLEPDKMCN;
            GStack_d0 = auStack_88;
            this_02.SetHp(AJJEPFPPHON, GStack_d0, FNLABJLIBFA);
        }
        else
        {
            this_01 = this.GetHpBar(AJJEPFPPHON);
            bVar1 = this_01 != null;
            if (bVar1)
            {
                if (DEDFADGOJLP)
                {
                    pGVar2 = this_01.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, true);
                    bVar1 = false;
                }
                else
                {
                    bVar1 = true;
                }
                this_01.SetHp(AJJEPFPPHON, bVar1);
                return;
            }
        }
        return;
    }

    public UI_Battle_Hp GetHpBar(BattlePawn AJJEPFPPHON)
    {
        int iVar1;
        int iVar2;
        UI_Battle_Hp[] pUVar4;
        uint uVar5;
        uVar5 = 0;
        while (true)
        {
            if ((this.LJEEOPMKFOJ.Length) <= (uVar5))
            {
                return null;
            }
            iVar1 = AJJEPFPPHON.GetUID();
            pUVar4 = this.LJEEOPMKFOJ;
            iVar2 = pUVar4[uVar5].mBattlePawnUID;
            if ((iVar1) == (iVar2))
            {
                break;
            }
            uVar5 = (uVar5) + (1);
        }
        pUVar4 = this.LJEEOPMKFOJ;
        if ((uVar5) < (pUVar4.Length))
        {
            return pUVar4[uVar5];
        }
        return null;
    }

    public bool IsStaticBoss(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        GVar2 = IGBLBAECHJP.GetCharacterTypeEnum();
        if (GVar2 == (GameDefine.ECHARACTER_TYPE.BOSS))
        {
            bVar1 = IGBLBAECHJP.IsFixedMoveType();
            if (bVar1)
            {
                return true;
            }
        }
        return false;
    }

    public void ShowPortraits(bool POCNBNHDDBG)
    {
        bool bVar2;
        BattleController.EControlType BVar3;
        GameObject pGVar4;
        BattlePartyManager this_00;
        BattleParty this_01;

        if ((this.NLBGHJDMEHL) == (false))
        {
            return;
        }
        pGVar4 = this.CIOICHDIEAK.gameObject;
        if (POCNBNHDDBG)
        {
            UtilityClass.SetActiveSafe(pGVar4, true);
            this.CIOICHDIEAK.SetData();
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetUserParty();
            BVar3 = this_01.GetControllerType();
            if ((BVar3) == (BattleController.EControlType.PLAYER))
            {
                this.PAAJNDFDNIJ.Hide(false);
            }
            pGVar4 = this.AKOPDKPLLNL.gameObject;
            bVar2 = pGVar4.activeSelf;
            if (bVar2)
            {
                this.AKOPDKPLLNL.Refresh();
            }
            else
            {
                pGVar4 = this.JGCNNLIODOA.gameObject;
                bVar2 = pGVar4.activeSelf;
                if (bVar2)
                {
                    this.JGCNNLIODOA.Refresh();
                }
            }
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar4, false);
        }
        this.ShowCharInfo(0);
        return;
    }

    public void ShowCharInfo(int FMNLJMNIOCN)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattleController.EControlType BVar3;
        BattlePartyManager pBVar4;
        BattlePawn this_00;
        GameObject pGVar5;
        BattleParty this_01;

        pBVar4 = BattlePartyManager.Instance;
        this_00 = pBVar4.GetPawnByUID(FMNLJMNIOCN, false);
        bVar1 = this_00 == null;
        if (bVar1)
        {
            pGVar5 = this.CLJDIHNGHEG.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            this.CLJDIHNGHEG.SetData(null);
            return;
        }
        GVar2 = this_00.GetPartyType();
        if (GVar2 != (GameDefine.EPARTY_TYPE.USER))
        {
            GVar2 = this_00.GetPartyType_Origin();
            if (GVar2 != (GameDefine.EPARTY_TYPE.USER))
            {
                return;
            }
        }
        pBVar4 = BattlePartyManager.Instance;
        this_01 = pBVar4.GetUserParty();
        BVar3 = this_01.GetControllerType();
        if ((BVar3) == (BattleController.EControlType.PLAYER))
        {
            pGVar5 = this.CLJDIHNGHEG.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            this.CLJDIHNGHEG.SetData(this_00);
            pGVar5 = this.CIOICHDIEAK.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            return;
        }
        this.PAAJNDFDNIJ.Hide(true);
        return;
    }

    public BattlePawn GetFixedBoss()
    {
        ECHARACTER_TYPE GVar1;
        GameDefine.EMOVE_TYPE GVar2;
        int iVar3;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn pBVar4;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return null;
            }
            pBVar4 = this_01[index];
            if ((pBVar4) == (null))
            {
                break;
            }
            GVar1 = pBVar4.GetCharacterTypeEnum();
            if (GVar1 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                pBVar4 = this_01[index];
                GVar2 = pBVar4.GetMoveTypeEnum();
                if (GVar2 == EMOVE_TYPE.FIXED)
                {
                    if ((this_01) != (null))
                    {
                        pBVar4 = this_01[index];
                        return pBVar4;
                    }
                }
            }
            index = (index) + (1);
        }
        return null;
    }

    public void Init()
    {
        bool value;
        GameDefine.ESTAGE_TYPE GVar2;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar3;
        Transform pTVar4;
        UIManager pUVar6;
        UICamera this_00;
        Camera pUVar7;
        GameObject pGVar8;
        UI_Battle_RoundAni this_01;
        GameInfo pGVar9;
        UI_Battle_Pause_Arena this_02;
        UI_Battle_SystemMenu this_03;
        UI_Battle_Portraits this_04;
        UI_Battle_Character this_05;
        UI_Battle_Hp[] pUVar12;
        UI_Battle_BossHp this_06;
        UI_Battle_Btn_BossSkill this_07;
        UI_Battle_DamageGroup this_08;
        UI_Battle_Mission this_09;
        UI_Battle_PlayerInfo this_10;
        UI_Battle_EnemyInfo this_11;
        UI_Battle_Notification this_12;
        UI_Battle_Revival this_13;
        UI_Battle_NoMoreTurn this_14;
        UI_Battle_SuddenDeath this_15;
        UI_Battle_TurnEnd this_16;
        UI_Battle_Debug_GraphicQuality pUVar13;
        UI_Fade2 pUVar14;
        UI_Screen_Flash pUVar15;
        UI_Battle_Goal this_17;
        UI_Battle_Ap this_18;
        UI_Battle_Stage this_19;
        UI_Battle_Timebar this_20;
        RealTimePvPManager pRVar16;
        UI_Battle_View pUVar17;
        UI_Battle_IsAuto this_21;
        UI_Battle_Rage pUVar18;
        Transform pTVar19;
        UI_Battle_Combo this_22;
        UI_Battle_SpecialAttack this_23;
        UI_Battle_Target_Boss pUVar20;
        TweenColor pTVar21;
        UI_Battle_Notification_Repeat pUVar22;
        BaseSubUI this_24;
        UILabel pUVar23;
        UISprite this_25;
        WorldBossAttackManager pWVar24;
        string LNENGBAHBKI;
        MonoBehaviour pUVar44;
        UI_Battle_Boss_Appear_Guild_Phase ppUVar45;
        UI_Battle_PlayerInfo ppUVar47;
        UI_Battle_EnemyInfo ppUVar48;
        UI_Battle_Revival ppUVar49;
        UI_Battle_NoMoreTurn ppUVar50;
        UI_Battle_Goal ppUVar51;
        Vector3 VStack_90;

        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Combo/Player/Combo");
        UIUtilityClass.SetTextImageSprite(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Combo/Enemy/Combo");
        UIUtilityClass.SetTextImageSprite(pTVar4);
        var pMVar5 = this.transform;
        pUVar6 = UIManager.Instance;
        this_00 = pUVar6.mUiCamera;
        pUVar7 = this_00.GetComponent<Camera>();
        this.GFFKHJCBHBL = pUVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("HpCamera");
        pUVar7 = pTVar4.GetComponent<Camera>();
        this.IIFNNAHLBMH = pUVar7;
        pGVar8 = pUVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_RoundAni");
        pGVar8 = pTVar4.gameObject;
        this_01 = pGVar8.AddComponent<UI_Battle_RoundAni>();
        this.AOBLJBFOLLO = this_01;
        this_01.Init();
        pGVar9 = GameInfo.Instance;
        GVar2 = pGVar9.GetStageType();
        if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            pUVar6 = UIManager.Instance;
            this_02 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Pause_Arena) as UI_Battle_Pause_Arena;
            this.LKGEMBPMPFA = this_02;
            this_02.Init(StopBattle);
            pGVar8 = this.LKGEMBPMPFA.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pUVar44 = this.LKGEMBPMPFA;
        }
        else
        {
            pGVar9 = GameInfo.Instance;
            GVar2 = pGVar9.GetStageType();
            if (GVar2 == ESTAGE_TYPE.PVP_STAGE || GVar2 == ESTAGE_TYPE.RIVAL || GVar2 == ESTAGE_TYPE.GUILD_WAR_STONE || GVar2 == ESTAGE_TYPE.GUILD_WAR_BOSS || GVar2 == ESTAGE_TYPE.WORLD_BOSS || GVar2 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                pUVar6 = UIManager.Instance;
                this_02 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Pause_Arena) as UI_Battle_Pause_Arena;
                this.LKGEMBPMPFA = this_02;
                this_02.Init(StopBattle);
                pGVar8 = this.LKGEMBPMPFA.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
                pUVar44 = this.LKGEMBPMPFA;
            }
            else
            {
                pUVar6 = UIManager.Instance;
                pUVar44 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Pause);
                this.PHAIKMLMGJI = pUVar44 as UI_Battle_Pause;
                this.PHAIKMLMGJI.Init(StopBattle);
                pGVar8 = this.PHAIKMLMGJI.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
                pUVar44 = this.PHAIKMLMGJI;
            }
        }
        pTVar4 = pUVar44.transform;
        pTVar4.parent = pMVar5;
        pUVar6 = UIManager.Instance;
        this_03 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_SystemMenu) as UI_Battle_SystemMenu;
        this.IJDKOEDNKNK = this_03;
        this_03.Init(ShowPause);
        pGVar8 = this.IJDKOEDNKNK.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = this.IJDKOEDNKNK.transform;
        pTVar4.parent = pMVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Portraits");
        pGVar8 = pTVar4.gameObject;
        this_04 = pGVar8.AddComponent<UI_Battle_Portraits>();
        this.CIOICHDIEAK = this_04;
        this_04.Init();
        pGVar8 = this.CIOICHDIEAK.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Character");
        pGVar8 = pTVar4.gameObject;
        this_05 = pGVar8.AddComponent<UI_Battle_Character>();
        this.CLJDIHNGHEG = this_05;
        this_05.Init();
        pGVar8 = this.CLJDIHNGHEG.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar12 = this.InitHpBar();
        this.LJEEOPMKFOJ = pUVar12;
        this_06 = this.InitBossHpBar();
        this.HENMCHOMMMH = this_06;
        pGVar8 = this_06.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = this.HENMCHOMMMH.transform;
        pTVar4.parent = pMVar5;
        this_07 = this.InitBossSkill();
        this.NLLBMHGJLPL = this_07;
        pGVar8 = this_07.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = this.NLLBMHGJLPL.transform;
        pTVar4.parent = pMVar5;
        pUVar6 = UIManager.Instance;
        this_08 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_DamageGroup) as UI_Battle_DamageGroup;
        if ((this_08) == (null))
        {
            this.EEJAPJPGIDP = null;
        }
        this.EEJAPJPGIDP = this_08;
        this_08.Init(this.GFFKHJCBHBL);
        pGVar8 = this.EEJAPJPGIDP.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, true);
        pTVar4 = this.EEJAPJPGIDP.transform;
        pTVar4.parent = pMVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Mission");
        pGVar8 = pTVar4.gameObject;
        this_09 = pGVar8.AddComponent<UI_Battle_Mission>();
        this.MOCLJFOGDJK = this_09;
        this_09.Init();
        pGVar8 = this.MOCLJFOGDJK.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar6 = UIManager.Instance;
        this_10 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_PlayerInfo) as UI_Battle_PlayerInfo;
        if ((this_10) == (null))
        {
            this.AKOPDKPLLNL = null;
        }
        this.AKOPDKPLLNL = this_10;
        ppUVar47 = this.AKOPDKPLLNL;
        this_10.Init();
        pGVar8 = ppUVar47.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = ppUVar47.transform;
        pTVar4.parent = pMVar5;
        pUVar6 = UIManager.Instance;
        this_11 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_EnemyInfo) as UI_Battle_EnemyInfo;
        if ((this_11) == (null))
        {
            this.JGCNNLIODOA = null;
        }
        this.JGCNNLIODOA = this_11;
        ppUVar48 = this.JGCNNLIODOA;
        this_11.Init();
        pGVar8 = ppUVar48.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = ppUVar48.transform;
        pTVar4.parent = pMVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Notification");
        pGVar8 = pTVar4.gameObject;
        this_12 = pGVar8.AddComponent<UI_Battle_Notification>();
        this.CHOGLBOFJJG = this_12;
        this_12.Init();
        pGVar8 = this.CHOGLBOFJJG.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar6 = UIManager.Instance;
        this_13 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Revival) as UI_Battle_Revival;
        if ((this_13) == (null))
        {
            this.NBJAEOFFJPB = null;
        }
        this.NBJAEOFFJPB = this_13;
        ppUVar49 = this.NBJAEOFFJPB;
        this_13.Init();
        pGVar8 = ppUVar49.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = ppUVar49.transform;
        pTVar4.parent = pMVar5;
        pUVar6 = UIManager.Instance;
        this_14 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_NoMoreTurn) as UI_Battle_NoMoreTurn;
        if ((this_14) == (null))
        {
            this.NOILKHIOAJJ = null;
        }
        this.NOILKHIOAJJ = this_14;
        ppUVar50 = this.NOILKHIOAJJ;
        this_14.Init();
        pGVar8 = ppUVar50.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = ppUVar50.transform;
        pTVar4.parent = pMVar5;
        pUVar6 = UIManager.Instance;
        this_15 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_SuddenDeath) as UI_Battle_SuddenDeath;
        this.PMLCNDOBEOO = this_15;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_SuddenDeath_Description");
        this_15.Init(pTVar4);
        pTVar4 = this.PMLCNDOBEOO.transform;
        pTVar4.parent = pMVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_TurnEnd");
        pGVar8 = pTVar4.gameObject;
        this_16 = pGVar8.AddComponent<UI_Battle_TurnEnd>();
        this.NPNANDHPEID = this_16;
        this_16.Init();
        pGVar8 = this.NPNANDHPEID.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar6 = UIManager.Instance;
        pUVar13 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Debug_GraphicQuality) as UI_Battle_Debug_GraphicQuality;
        if ((pUVar13) == (null))
        {
            this.MNGKCFIJPBO = null;
        }
        this.MNGKCFIJPBO = pUVar13;
        pUVar13.Init();
        pUVar13 = this.MNGKCFIJPBO;
        pGVar8 = pUVar13.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar13 = this.MNGKCFIJPBO;
        pTVar4 = pUVar13.transform;
        pTVar4.parent = pMVar5;
        pUVar6 = UIManager.Instance;
        pUVar14 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Fade2) as UI_Fade2;
        this.CGGAPBFEEFP = pUVar14;
        pUVar6 = UIManager.Instance;
        pUVar15 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Screen_Flash) as UI_Screen_Flash;
        if ((pUVar15) == (null))
        {
            this.CKNDHLGGLNC = null;
        }
        this.CKNDHLGGLNC = pUVar15;
        pUVar15.Init();
        pUVar15 = this.CKNDHLGGLNC;
        pTVar4 = pUVar15.transform;
        pTVar4.parent = pMVar5;
        pUVar6 = UIManager.Instance;
        this_17 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Goal) as UI_Battle_Goal;
        if ((this_17) == (null))
        {
            this.MGPNDHJMMLA = null;
        }
        this.MGPNDHJMMLA = this_17;
        ppUVar51 = this.MGPNDHJMMLA;
        this_17.Init();
        pGVar8 = ppUVar51.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = ppUVar51.transform;
        pTVar4.parent = pMVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Ap");
        pGVar8 = pTVar4.gameObject;
        this_18 = pGVar8.AddComponent<UI_Battle_Ap>();
        this.PAAJNDFDNIJ = this_18;
        this_18.Init();
        pGVar8 = this.PAAJNDFDNIJ.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        var up = Vector3.up;
        VStack_90 = new(1, 0, 0);
        this.ENNJDDJPFFC = new(up, VStack_90);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Stage");
        pGVar8 = pTVar4.gameObject;
        this_19 = pGVar8.AddComponent<UI_Battle_Stage>();
        this.BMLIHKIJGII = this_19;
        this_19.Init();
        pGVar8 = this.BMLIHKIJGII.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Timebar");
        pGVar8 = pTVar4.gameObject;
        this_20 = pGVar8.AddComponent<UI_Battle_Timebar>();
        this.KLJPALPBHBF = this_20;
        pGVar8 = this_20.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pGVar9 = GameInfo.Instance;
        GVar2 = pGVar9.GetStageType();
        if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this.KLJPALPBHBF.Init();
        }
        pRVar16 = RealTimePvPManager.Instance;
        RVar3 = pRVar16.GetRealTimePvpState();
        if ((RVar3) != (RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING))
        {
            pRVar16 = RealTimePvPManager.Instance;
            RVar3 = pRVar16.GetRealTimePvpState();
            if ((RVar3) != (RealTimePvPManager.EREALTIMEPVP_STATE.REPLAY))
            {
                goto LAB_01817cc0;
            }
        }
        pUVar6 = UIManager.Instance;
        pUVar17 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_View) as UI_Battle_View;
        if ((pUVar17) == (null))
        {
            this.LLOEIJDHKJA = null;
        }
        this.LLOEIJDHKJA = pUVar17;
        pUVar17.Init();
        pUVar17 = this.LLOEIJDHKJA;
        pGVar8 = pUVar17.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar17 = this.LLOEIJDHKJA;
        pTVar4 = pUVar17.transform;
        pTVar4.parent = pMVar5;
    LAB_01817cc0:
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_IsAuto");
        pGVar8 = pTVar4.gameObject;
        this_21 = pGVar8.AddComponent<UI_Battle_IsAuto>();
        this.DMHFHKMLIFE = this_21;
        this_21.Init();
        pGVar8 = this.DMHFHKMLIFE.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar6 = UIManager.Instance;
        pUVar18 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Rage) as UI_Battle_Rage;
        if ((pUVar18) == (null))
        {
            this.MANOHKJIALD = null;
        }
        this.MANOHKJIALD = pUVar18;
        pUVar18.Init();
        pUVar18 = this.MANOHKJIALD;
        pGVar8 = pUVar18.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar18 = this.MANOHKJIALD;
        pTVar4 = pUVar18.transform;
        pTVar19 = this.transform;
        pTVar4.parent = pTVar19;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Combo");
        pGVar8 = pTVar4.gameObject;
        this_22 = pGVar8.AddComponent<UI_Battle_Combo>();
        this.KFFBOFKJKPN = this_22;
        this_22.Init();
        pUVar6 = UIManager.Instance;
        this_23 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_SpecialAttack) as UI_Battle_SpecialAttack;
        if ((this_23) == (null))
        {
            this.FIPMICBDBKA = null;
        }
        this.FIPMICBDBKA = this_23;
        this_23.Init();
        pTVar4 = this.FIPMICBDBKA.transform;
        pTVar19 = this.transform;
        pTVar4.parent = pTVar19;
        pUVar6 = UIManager.Instance;
        pUVar20 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Target_Boss) as UI_Battle_Target_Boss;
        if ((pUVar20) == (null))
        {
            this.HHHBNDCHKHB = null;
        }
        this.HHHBNDCHKHB = pUVar20;
        pUVar20.Init(this.GFFKHJCBHBL);
        pUVar20 = this.HHHBNDCHKHB;
        pGVar8 = pUVar20.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pUVar20 = this.HHHBNDCHKHB;
        pTVar4 = pUVar20.transform;
        pMVar5 = this.transform;
        pTVar4.parent = pMVar5;
        this.InitBossAppear();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_TargetRimColor/Tween_User");
        pTVar21 = pTVar4.GetComponent<TweenColor>();
        this.APKBHGLIBOC = pTVar21;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_TargetRimColor/Tween_Enemy");
        pTVar21 = pTVar4.GetComponent<TweenColor>();
        this.IAGFMFCOGMH = pTVar21;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Notification_Repeat");
        pGVar8 = pTVar4.gameObject;
        pUVar22 = pGVar8.AddComponent<UI_Battle_Notification_Repeat>();
        this.FFHHALMAMLF = pUVar22;
        pGVar9 = GameInfo.Instance;
        var currentChapter_1 = pGVar9.CurrentChapter;
        if (currentChapter_1.mType == ChapterType.Cronous)
        {
            this.FFHHALMAMLF.InitCronousSeries(false);
            pGVar8 = this.FFHHALMAMLF.gameObject;
            pGVar9 = GameInfo.Instance;
            value = pGVar9.IsPlayingCronusSeriesBattle();
        }
        else
        {
            pGVar9 = GameInfo.Instance;
            var currentChapter = pGVar9.CurrentChapter;
            pUVar22 = this.FFHHALMAMLF;
            if (currentChapter.mType == ChapterType.PVP)
            {
                pUVar22.InitPvpSeries(false);
                pGVar8 = this.FFHHALMAMLF.gameObject;
                pGVar9 = GameInfo.Instance;
                value = pGVar9.IsPlayingPvpSeriesBattle();
            }
            else
            {
                pUVar22.Init();
                pGVar8 = this.FFHHALMAMLF.gameObject;
                pGVar9 = GameInfo.Instance;
                value = pGVar9.IsPlayingRepeatBattle();
            }
        }
        pGVar8.SetActive(value);
        pGVar9 = GameInfo.Instance;
        GVar2 = pGVar9.GetStageType();
        if (GVar2 == ESTAGE_TYPE.GUILD_WAR_BOSS)
        {
            pUVar6 = UIManager.Instance;
            this_24 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Appear_Guild_Phase);
            if ((this_24) == (null))
            {
                this.CPLMDLANBGD = null;
            }
            ppUVar45 = this_24 as UI_Battle_Boss_Appear_Guild_Phase;
            this.CPLMDLANBGD = ppUVar45;
            ppUVar45.Init();
            pGVar8 = ppUVar45.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pTVar4 = ppUVar45.transform;
            pTVar19 = this.transform;
            pTVar4.parent = pTVar19;
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Battle_Boss_S_Gauge");
        pGVar8 = pTVar4.gameObject;
        this.LKDIGAIMHPM = pGVar8;
        pTVar4 = pGVar8.transform;
        pTVar4 = pTVar4.Find("Gauge");
        var pUVar7_1 = pTVar4.GetComponent<UIProgressBar>();
        this.KGLHHBLFCJC = pUVar7_1;
        pTVar4 = this.LKDIGAIMHPM.transform;
        pTVar4 = pTVar4.Find("Label_Num");
        pUVar23 = pTVar4.GetComponent<UILabel>();
        this.KCAGBJMOBOG = pUVar23;
        pTVar4 = this.LKDIGAIMHPM.transform;
        pTVar4 = pTVar4.Find("Icon_Boss");
        this_25 = pTVar4.GetComponent<UISprite>();
        pWVar24 = WorldBossAttackManager.Instance;
        var auStack_118 = pWVar24.mWorldBossAttackSeasonObj;
        var bossId = (auStack_118.mBossID) % (100);
        LNENGBAHBKI = UtilityClass.StrFormat("ui_icon_boss0{0}", bossId.ToString());
        this_25.spriteName = LNENGBAHBKI;
        this_25.MakePixelPerfect();
        pMVar5 = null;
        this.LKDIGAIMHPM.SetActive(false);
        this.UpdateWorldBossAttackHP();
        pGVar9 = GameInfo.Instance;
        GVar2 = pGVar9.GetStageType();
        if (GVar2 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            pWVar24 = WorldBossAttackManager.Instance;
            pWVar24.InitTurnDamage();
        }
        return;
    }

    public void InitBossAppear()
    {
        bool bVar3;
        UIManager pUVar4;
        UI_Battle_Boss_Appear this_00;
        GameObject pGVar6;
        GameInfo this_01;
        UI_Battle_Boss_Appear_Guild this_02;
        UI_Battle_Boss_Appear_Big this_03;
        Transform value;
        UI_Battle_Boss_Appear_Big_Phase this_04;
        Transform pTVar8;
        UI_Battle_MidBoss_Appear this_05;
        MonoBehaviour ppUVar13;
        UI_Battle_Boss_Appear ppUVar14;
        UI_Battle_Boss_Appear_Big ppUVar15;
        StageStr local_138;

        bVar3 = IsContainEffect_BossAppear();
        if (bVar3)
        {
            pUVar4 = UIManager.Instance;
            this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Appear) as UI_Battle_Boss_Appear;
            if ((this_00) == (null))
            {
                this.PNOFLOGGOIL = null;
            }
            this.PNOFLOGGOIL = this_00;
            ppUVar14 = this.PNOFLOGGOIL;
            this_00.Init();
            pGVar6 = ppUVar14.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            ppUVar14.transform.parent = this.transform;
        }
        bVar3 = IsContainEffect_BossBig();
        if (bVar3)
        {
            this_01 = GameInfo.Instance;
            local_138 = this_01.CurrentStage;
            if (local_138.mStage_type == ESTAGE_TYPE.GUILD_WAR_BOSS)
            {
                pUVar4 = UIManager.Instance;
                this_02 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Appear_Guild) as UI_Battle_Boss_Appear_Guild;
                if ((this_02) == (null))
                {
                    this.EHELOCNHMKG = null;
                }
                this.EHELOCNHMKG = this_02;
                ppUVar13 = this.EHELOCNHMKG;
                this_02.Init();
                pGVar6 = ppUVar13.gameObject;
            }
            else
            {
                pUVar4 = UIManager.Instance;
                this_03 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Appear_Big) as UI_Battle_Boss_Appear_Big;
                if ((this_03) == (null))
                {
                    this.CJMHJIDDGLG = null;
                }
                this.CJMHJIDDGLG = this_03;
                ppUVar15 = this.CJMHJIDDGLG;
                this_03.Init();
                pGVar6 = ppUVar15.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
                pTVar8 = ppUVar15.transform;
                value = this.transform;
                pTVar8.parent = value;
                pUVar4 = UIManager.Instance;
                this_04 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Appear_Big_Phase) as UI_Battle_Boss_Appear_Big_Phase;
                if ((this_04) == (null))
                {
                    this.AJEAKPKGOGN = null;
                }
                this.AJEAKPKGOGN = this_04;
                ppUVar13 = this.AJEAKPKGOGN;
                this_04.Init();
                pGVar6 = ppUVar13.gameObject;
            }
            UtilityClass.SetActiveSafe(pGVar6, false);
            ppUVar13.transform.parent = this.transform;
        }
        bVar3 = IsContainEffect_MidBoss();
        if (bVar3)
        {
            pTVar8 = this.transform;
            pTVar8 = pTVar8.Find("UI_Battle_MidBoss_Appear");
            pGVar6 = pTVar8.gameObject;
            this_05 = pGVar6.AddComponent<UI_Battle_MidBoss_Appear>();
            this.BBLHGAPANDK = this_05;
            this_05.Init();
            pGVar6 = this.BBLHGAPANDK.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
        }
        return;
    }

    public bool IsContainEffect_MidBoss()
    {
        ECHARACTER_TYPE GVar1;
        GameDefine.EMOVE_TYPE GVar2;
        int iVar3;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn pBVar4;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetAllRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return false;
            }
            pBVar4 = this_01[index];
            if ((pBVar4) == (null))
            {
                break;
            }
            GVar1 = pBVar4.GetCharacterTypeEnum();
            if (GVar1 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                pBVar4 = this_01[index];
                GVar2 = pBVar4.GetMoveTypeEnum();
                if (GVar2 == EMOVE_TYPE.NORMAL_MOVE)
                {
                    return true;
                }
            }
            index = (index) + (1);
        }
        return false;
    }


    public bool IsContainEffect_BossBig()
    {
        int iVar1;
        Stage this_00;
        TableManager this_01;
        GameInfo this_02;
        int LILCPCEJMAP;
        StageStr GStack_278;
        RoundTableStr GStack_180;
        StageStr GStack_158;

        LILCPCEJMAP = 0;
        while (true)
        {
            this_00 = Stage.Instance;
            iVar1 = this_00.TotalRoundCount;
            if ((iVar1) <= (LILCPCEJMAP))
            {
                return false;
            }
            this_01 = TableManager.Instance;
            this_02 = GameInfo.Instance;
            if ((this_02) == (null))
            {
                break;
            }
            GStack_158 = this_02.CurrentStage;
            GStack_278 = GStack_158;
            GStack_180 = this_01.GetRoundTable(GStack_278, LILCPCEJMAP);
            LILCPCEJMAP = (LILCPCEJMAP) + (1);
            if ((GStack_180.mIsAppearDirection) != (false))
            {
                return true;
            }
        }
        return false;
    }


    public bool IsContainEffect_BossAppear()
    {
        ECHARACTER_TYPE GVar1;
        GameDefine.EMOVE_TYPE GVar2;
        int iVar3;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn pBVar4;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetAllRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return false;
            }
            pBVar4 = this_01[index];
            if ((pBVar4) == (null))
            {
                break;
            }
            GVar1 = pBVar4.GetCharacterTypeEnum();
            if (GVar1 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                pBVar4 = this_01[index];
                GVar2 = pBVar4.GetMoveTypeEnum();
                if (GVar2 != EMOVE_TYPE.NORMAL_MOVE)
                {
                    return true;
                }
            }
            index = (index) + (1);
        }
        return false;
    }

    public UI_Battle_BossHp InitBossHpBar()
    {
        Transform pTVar1;
        GameObject this_00;
        UI_Battle_BossHp this_01;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Battle_BossHp");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_Battle_BossHp>();
        this_01.Init();
        return this_01;
    }

    public UI_Battle_Btn_BossSkill InitBossSkill()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject this_00;
        UI_Battle_Btn_BossSkill this_01;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_Btn_BossSkill");
        bVar1 = pTVar2 == null;
        this_01 = null;
        if (!(bVar1))
        {
            this_00 = pTVar2.gameObject;
            this_01 = this_00.AddComponent<UI_Battle_Btn_BossSkill>();
            this_01.Init();
        }
        return this_01;
    }

    public UI_Battle_Hp[] InitHpBar()
    {
        bool bVar1;
        int iVar2;
        List<UI_Battle_Hp> this_00;
        BattlePartyManager this_01;
        List<BattlePawn> this_02;
        BattlePawn IGBLBAECHJP;
        UPResourceManager this_03;
        GameObject this_04;
        UI_Battle_Hp this_05;
        BattlePawn IGBLBAECHJP_00;
        Transform pTVar3;
        Transform value;
        UI_Battle_Hp[] pUVar4;
        int index;
        Vector3 value_00;

        this_00 = new();
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetAllRoundAllPawnList(true);
        index = 0;
        do
        {
            iVar2 = this_02.Count;
            if ((iVar2) <= (index))
            {
                pUVar4 = this_00.ToArray();
                return pUVar4;
            }
            IGBLBAECHJP = this_02[index];
            bVar1 = IsStaticBoss(IGBLBAECHJP);
            if (!(bVar1))
            {
                this_03 = UPResourceManager.Instance;
                this_04 = this_03.LoadResource<GameObject>("UI/Prefab/Battle_Stat_Item", null, -(1), null, UPSoundManager.Type.None);
                this_05 = this_04.AddComponent<UI_Battle_Hp>();
                IGBLBAECHJP_00 = this_02[index];
                this_05.Init(IGBLBAECHJP_00, this.IIFNNAHLBMH);
                pTVar3 = this_05.transform;
                value = this.transform;
                pTVar3.parent = value;
                pTVar3 = this_05.transform;
                value_00 = Vector3.one;
                pTVar3.localScale = value_00;
                this_00.Add(this_05);
            }
            index = (index) + (1);
        } while (true);
    }

    public void UpdateWorldBossAttackHP()
    {
        WorldBossAttackManager pAVar1;
        string LNENGBAHBKI;
        UIProgressBar this_00;
        UILabel this_01;

        this_01 = this.KCAGBJMOBOG;
        pAVar1 = WorldBossAttackManager.Instance;
        LNENGBAHBKI = pAVar1.mCurrentHP.ToString();
        this_01.text = LNENGBAHBKI;
        this_00 = this.KGLHHBLFCJC;
        pAVar1 = WorldBossAttackManager.Instance;
        this_00.value = pAVar1.mProgressBarValue;
        return;
    }

    public void StopBattle()
    {
        TimeController this_00;
        BattleRule this_01;
        BattlePartyManager this_02;

        LogClass.DebugLog("Pause (StopBattle)", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        this_00 = TimeController.Instance;
        this_00.NotifyGamePause(false);
        this.ShowIngameUI(false);
        this_01 = BattleRule.Instance;
        this_01.NotifyBattleGiveUp();
        this_02 = BattlePartyManager.Instance;
        this_02.NotifyCnageValueForShowAttackRangeFromUI(false);
        this.BECLONGMKLB = true;
        return;
    }

    public void DeactiveRevivalUI()
    {
        bool bVar1;
        TableManager this_00;
        GameObject BGPFPBHEKJL;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("137_3_2");
        if (bVar1)
        {
            return;
        }
        BGPFPBHEKJL = this.NBJAEOFFJPB.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void ShowNotification_CanNotRevival()
    {
        this.CHOGLBOFJJG.SetData_CanNotRevival();
        return;
    }

    public void ShowTurnEndButton(bool EHBAEIFKANF)
    {
        this.NPNANDHPEID.Show(EHBAEIFKANF);
        return;
    }

    public void SetDefaultSkill()
    {
        bool bVar1;
        GameObject this_00;

        this_00 = this.CLJDIHNGHEG.gameObject;
        bVar1 = this_00.activeSelf;
        if (!(bVar1))
        {
            return;
        }
        this.CLJDIHNGHEG.SelectFirstSkill();
        return;
    }
    public void ShowNotification_NonRevival()
    {
        this.CHOGLBOFJJG.SetData_NonRevival();
        return;
    }

    public void ShowNotification_Revival()
    {
        this.CHOGLBOFJJG.SetData_Revival();
        return;
    }

    public void ShowRevival(BattlePawn AJJEPFPPHON)
    {
        this.NBJAEOFFJPB.SetData(AJJEPFPPHON, false);
        return;
    }
    public void ShowNotification_RevivalAll()
    {
        this.CHOGLBOFJJG.SetData_RevivalAll();
        return;
    }

    public void ShowRevivalAll(BattlePawn AJJEPFPPHON)
    {
        this.NBJAEOFFJPB.SetData(AJJEPFPPHON, true);
        return;
    }

    public void SetVisible_UI_ForTutorial(bool PDGPAHHFJCA)
    {
        this._ILDEJFGEGOP_k__BackingField = PDGPAHHFJCA;
        this.IJDKOEDNKNK.SetVisible_UI_ForTutorial(PDGPAHHFJCA);
        this.MGPNDHJMMLA.SetVisible_UI_ForTutorial(PDGPAHHFJCA);
        return;
    }

    public void ShowNotification_NonMove(EPARTY_TYPE KEKGGPKAPND)
    {
        this.CHOGLBOFJJG.SetData_NonMove(KEKGGPKAPND);
        return;
    }

    public void ShowTargetMark(BattlePawn IGBLBAECHJP, UI_Battle_Target_Boss.eCOLOR NHIGPGMIFJA)
    {
        bool bVar1;
        GameInfo this_00;
        UI_Battle_Hp pUVar2;

        bVar1 = IGBLBAECHJP != null;
        if (bVar1)
        {
            bVar1 = IGBLBAECHJP.GetBigBossShape();
            if (bVar1)
            {
                this_00 = GameInfo.Instance;
                bVar1 = this_00.IsAutoBattle;
                if (!(bVar1))
                {
                    this.HHHBNDCHKHB.Show(IGBLBAECHJP, NHIGPGMIFJA);
                    return;
                }
            }
            else
            {
                pUVar2 = this.GetHpBar(IGBLBAECHJP);
                bVar1 = pUVar2 != null;
                if (bVar1)
                {
                    pUVar2 = this.GetHpBar(IGBLBAECHJP);
                    pUVar2.ShowTargetMark(true);
                    return;
                }
            }
        }
        return;
    }

    public void NotifyBossPawn(BattlePawn NNLFILHJENA)
    {
        bool bVar1;
        bVar1 = NNLFILHJENA.GetBigBossShape();
        if (bVar1)
        {
            bVar1 = NNLFILHJENA.IsExistSkillPattern();
            if (bVar1)
            {
                this.NLLBMHGJLPL.SetBossPawn(NNLFILHJENA);
                return;
            }
        }
        return;
    }

    public void RefreshHpBar()
    {
        GameObject obj;
        UI_Battle_Hp[] pUVar2;
        int uVar3;

        uVar3 = 0;
        while (true)
        {
            if ((this.LJEEOPMKFOJ.Length) <= (uVar3))
            {
                pUVar2 = this.InitHpBar();
                this.LJEEOPMKFOJ = pUVar2;
                return;
            }
            pUVar2 = this.LJEEOPMKFOJ;
            if ((pUVar2.Length) <= (uVar3))
            {
                break;
            }
            obj = pUVar2[uVar3].gameObject;
            GameObject.Destroy(obj);
            uVar3 = (uVar3) + (1);
        }
    }

    public void ShowHpBar(BattlePawn AJJEPFPPHON, bool EFAKPPHOECD)
    {
        bool bVar1;
        EBATTLE_RESULT_TYPE GVar2;
        BattleRule this_00;
        UI_Battle_Hp x;
        GameObject BGPFPBHEKJL;

        if (EFAKPPHOECD)
        {
            bVar1 = AJJEPFPPHON.IsDead();
            if (bVar1)
            {
                return;
            }
            this_00 = BattleRule.Instance;
            GVar2 = this_00.GetBattleResultTypeEnum();
            if ((GVar2) != (GameDefine.EBATTLE_RESULT_TYPE.NONE))
            {
                return;
            }
        }
        x = this.GetHpBar(AJJEPFPPHON);
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        if ((x) != (null))
        {
            BGPFPBHEKJL = x.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
            return;
        }
    }

    public void ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE CJKANPFFKIJ, BattlePawn AJJEPFPPHON, SpellTableStr JKAPBKMDFHI, int GJFGDJHLAGM, DamageStr OHHLEPDKMCN)
    {
        ESPELL_TEXT_SHOW_TYPE uVar1;
        SpellTableStr GStack_160;
        SpellTableStr GStack_118;
        DamageStr GStack_d0;
        DamageStr GStack_88;

        uVar1 = CJKANPFFKIJ;
        if ((uVar1) == ESPELL_TEXT_SHOW_TYPE.SHOW_SPELL_TEXT)
        {
            this.SetHpBarSpellIcon(AJJEPFPPHON, true);
            this.ShowSpellTxt(AJJEPFPPHON, ref JKAPBKMDFHI);
            GStack_160 = JKAPBKMDFHI;
            this.ShowSpellEffect(AJJEPFPPHON, GStack_160);
        }
        else if (uVar1 == ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE_AND_SPELL_TEXT)
        {
            GStack_118 = JKAPBKMDFHI;
            this.ShowSpell(AJJEPFPPHON, GStack_118, GJFGDJHLAGM);
        }
        else if (uVar1 == ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE)
        {
            GStack_88 = OHHLEPDKMCN;
            this.ShowDamage(AJJEPFPPHON, GStack_88);
            GStack_d0 = OHHLEPDKMCN;
            this.SetHP(AJJEPFPPHON, false, GStack_d0, false);
        }
        return;
    }

    public void DoStrike(bool KEFOPNLKPKH, bool GBGKILJLIJP)
    {
        bool uVar1;
        bool bVar2;
        UIManager this_00;
        UI_Community_Chat this_01;
        GameObject pGVar3;
        IEnumerator routine;
        int uVar5;
        UI_Battle_Hp[] pUVar6;
        bool bVar7;

        if ((!(KEFOPNLKPKH)) && ((this.DPJCBOAEAJC) == (false)))
        {
            return;
        }
        this.DPJCBOAEAJC = KEFOPNLKPKH;
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            bVar2 = this_01.isActiveAndEnabled;
            if (bVar2)
            {
                this_01.SetCamera(false);
                bVar7 = false;
                goto LAB_01822c08;
            }
        }
        bVar7 = true;
    LAB_01822c08:
        pGVar3 = this.GFFKHJCBHBL.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, !KEFOPNLKPKH);
        pGVar3 = this.IIFNNAHLBMH.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, KEFOPNLKPKH);
        bVar2 = this_01 != null;
        if (((bVar7) || (!bVar2)) == false)
        {
            this_01.SetCamera(true);
        }
        uVar5 = 0;
        while (true)
        {
            if ((this.LJEEOPMKFOJ.Length) <= (uVar5))
            {
                break;
            }
            pUVar6 = this.LJEEOPMKFOJ;
            pUVar6[uVar5].mIsStrike = KEFOPNLKPKH;
            uVar5 = (uVar5) + (1);
        }
        uVar5 = 0x13;
        if (!(KEFOPNLKPKH))
        {
            uVar5 = 5;
        }
        this.EEJAPJPGIDP.SetStrikeMode(KEFOPNLKPKH, uVar5);
        if (!(GBGKILJLIJP))
        {
            this.FIPMICBDBKA.Show(KEFOPNLKPKH);
        }
        uVar1 = !KEFOPNLKPKH;
        this.ShowIngameUI(uVar1);
        routine = this.CoroutineCheckBattlePause();
        this.StartCoroutine(routine);
        if ((this.FFHHALMAMLF) != (null))
        {
            this.FFHHALMAMLF.SetLayer(uVar5);
            return;
        }
    }

    public void SetHpBarSpellIcon(BattlePawn AJJEPFPPHON, bool ABGFFMBNPMC)
    {
        bool bVar1;
        UI_Battle this_00;
        UI_Battle_Hp this_01;

        this_00 = this;
        bVar1 = this_00.IsStaticBoss(AJJEPFPPHON);
        if (bVar1)
        {
            this.HENMCHOMMMH.SetSpell(AJJEPFPPHON);
            return;
        }
        this_01 = this.GetHpBar(AJJEPFPPHON);
        bVar1 = this_01 != null;
        if (bVar1)
        {
            this_01.SetSpell(AJJEPFPPHON, ABGFFMBNPMC);
            return;
        }
        return;
    }

    public void SetShield(BattlePawn AJJEPFPPHON, int AEFDBCOBABA, bool OHEFFFCCAHP)
    {
        bool bVar1;
        UI_Battle this_00;
        UI_Battle_Hp this_01;

        this_00 = this;
        bVar1 = this_00.IsStaticBoss(AJJEPFPPHON);
        if (bVar1)
        {
            this.HENMCHOMMMH.SetShield(AEFDBCOBABA, OHEFFFCCAHP);
            return;
        }
        this_01 = this.GetHpBar(AJJEPFPPHON);
        bVar1 = this_01 != null;
        if (bVar1)
        {
            this_01.SetShield(AEFDBCOBABA, OHEFFFCCAHP);
            return;
        }
        return;
    }

    public void ShowDamage(BattlePawn AJJEPFPPHON, DamageStr OHHLEPDKMCN)
    {
        UI_Battle_DamageGroup this_00;
        DamageStr GStack_b0;
        DamageStr auStack_68;

        this_00 = this.EEJAPJPGIDP;
        auStack_68 = OHHLEPDKMCN;
        GStack_b0 = auStack_68;
        this_00.ShowDamage(AJJEPFPPHON, GStack_b0);
        return;
    }

    public void ShowPortraitEffect(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        GameInfo this_00;
        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsAutoBattle;
        if (bVar1)
        {
            return;
        }
        this.CIOICHDIEAK.ShowPortraitEffect(IGBLBAECHJP);
        return;
    }

    public void ShowSpell(BattlePawn AJJEPFPPHON, SpellTableStr JKAPBKMDFHI, int GJFGDJHLAGM)
    {
        UI_Battle_DamageGroup this_00;
        SpellTableStr auStack_118;
        DamageStr GStack_d0;
        SpellTableStr auStack_88;

        this_00 = this.EEJAPJPGIDP;
        auStack_88 = JKAPBKMDFHI;
        auStack_118 = auStack_88;
        this_00.ShowSpell(AJJEPFPPHON, auStack_118, GJFGDJHLAGM);
        GStack_d0 = new();
        this.SetHP(AJJEPFPPHON, false, GStack_d0, false);
        this.SetHpBarSpellIcon(AJJEPFPPHON, true);
        return;
    }

    public void ShowSpellEffect(BattlePawn AJJEPFPPHON, SpellTableStr PDJEHDKOFFI)
    {
        bool bVar1;
        UI_Battle_Hp this_00;
        SpellTableStr GStack_c0;
        SpellTableStr auStack_78;

        this_00 = this.GetHpBar(AJJEPFPPHON);
        bVar1 = this_00 != null;
        if (bVar1)
        {
            auStack_78 = PDJEHDKOFFI;
            GStack_c0 = auStack_78;
            this_00.ShowSpellEffect(GStack_c0);
        }
        return;
    }

    public void ShowSpellTxt(BattlePawn AJJEPFPPHON, ref SpellTableStr PDJEHDKOFFI)
    {
        this.EEJAPJPGIDP.ShowText(AJJEPFPPHON, ref PDJEHDKOFFI);
        return;
    }

    public IEnumerator CoroutineCheckBattlePause()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2 = 0;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn x;
        BattlePawn pBVar3;
        BattlePawnResource pBVar4;
        GameObject x_00;
        GameObject pGVar5;
        TimeController pTVar6;
        UI_Battle_Pause x_01;
        UI_Battle_Pause_Arena x_02;
        int index;
        UI_Battle pUVar7;

        while (true)
        {
            switch (DKPPOLODFOJ)
            {
                case 0:
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                case 1:
                    DKPPOLODFOJ = -(1);
                    pUVar7 = this;
                    this_00 = BattlePartyManager.Instance;
                    this_01 = this_00.GetCurrentRoundAllPawnList(false);
                    index = 0;
                    while (true)
                    {
                        iVar2 = this_01.Count;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        x = this_01[index];
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            pBVar3 = this_01[index];
                            pBVar4 = pBVar3.GetResourceInfo();
                            if ((pBVar4) != (null))
                            {
                                pBVar3 = this_01[index];
                                pBVar4 = pBVar3.GetResourceInfo();
                                x_00 = pBVar4.GetGameobjectProvation();
                                bVar1 = x_00 != null;
                                if (bVar1)
                                {
                                    pBVar3 = this_01[index];
                                    pBVar4 = pBVar3.GetResourceInfo();
                                    pGVar5 = pBVar4.GetGameobjectProvation();
                                    UtilityClass.SetActiveSafe(pGVar5, false);
                                }
                            }
                        }
                        index = (index) + (1);
                    }
                    x_01 = pUVar7.PHAIKMLMGJI;
                    bVar1 = x_01 != null;
                    if (bVar1)
                    {
                        pGVar5 = pUVar7.PHAIKMLMGJI.gameObject;
                        bVar1 = pGVar5.activeSelf;
                        if (bVar1)
                        {
                            pUVar7.PHAIKMLMGJI.ClickResume();
                        }
                    }
                    x_02 = pUVar7.LKGEMBPMPFA;
                    bVar1 = x_02 != null;
                    if (bVar1)
                    {
                        pGVar5 = pUVar7.LKGEMBPMPFA.gameObject;
                        bVar1 = pGVar5.activeSelf;
                        if (bVar1)
                        {
                            pUVar7.LKGEMBPMPFA.ClickResume();
                        }
                    }
                    iVar2 = 2;
                    HNDLHAEMIJF = null;
                    break;
                case 2:
                    HNDLHAEMIJF = null;
                    iVar2 = 3;
                    break;
                case 3:
                    HNDLHAEMIJF = null;
                    iVar2 = 4;
                    break;
                case 4:
                    DKPPOLODFOJ = -(1);
                    pTVar6 = TimeController.Instance;
                    pTVar6.NotifyGamePause(false);
                    pTVar6 = TimeController.Instance;
                    pTVar6.NotifyGameStop(false, 0.0f);
                    yield break;
                default:
                    yield break;
            }
            DKPPOLODFOJ = iVar2;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void SetFade(bool BIFKCFNICBO, Action ACNMKHLKKMF)
    {
        this.CGGAPBFEEFP.Play(BIFKCFNICBO, ACNMKHLKKMF);
        return;
    }

    public void SetLevel(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        int ABHFMFJJJKM;
        UI_Battle_Hp pUVar2;

        pUVar2 = this.GetHpBar(AJJEPFPPHON);
        bVar1 = pUVar2 != null;
        if (!(bVar1))
        {
            return;
        }
        pUVar2 = this.GetHpBar(AJJEPFPPHON);
        ABHFMFJJJKM = AJJEPFPPHON.GetCurrentLevel();
        pUVar2.SetLevel(ABHFMFJJJKM);
        return;
    }

    public void ShowStart(UI_Battle_RoundAni.eSTATE DJGCFHHJPLL, Action IFPABIPOPIC)
    {
        bool bVar1;
        BattlePawn IGBLBAECHJP;
        BattlePawn HLIPFBEGJFP;
        Stage this_01;
        GameInfo this_02;
        StageStr GStack_148;
        UI_Battle this_00;

        this_00 = this;
        IGBLBAECHJP = this_00.GetBoss();
        HLIPFBEGJFP = this_00.GetMidBoss();
        bVar1 = IGBLBAECHJP != null;
        if (!(bVar1))
        {
            bVar1 = HLIPFBEGJFP != null;
            if (bVar1)
            {
                this.BBLHGAPANDK.Show(HLIPFBEGJFP, IFPABIPOPIC);
                return;
            }
            this.AOBLJBFOLLO.Show(DJGCFHHJPLL, IFPABIPOPIC);
            return;
        }
        this_01 = Stage.Instance;
        bVar1 = this_01.IsBossAppearDirection();
        if (!(bVar1))
        {
            this.PNOFLOGGOIL.Show(IGBLBAECHJP, IFPABIPOPIC);
            return;
        }
        this_02 = GameInfo.Instance;
        GStack_148 = this_02.CurrentStage;
        if ((GStack_148.mStage_type) == ESTAGE_TYPE.GUILD_WAR_BOSS)
        {
            this.EHELOCNHMKG.Show(IGBLBAECHJP, IFPABIPOPIC);
        }
        else
        {
            this.CJMHJIDDGLG.Show(IGBLBAECHJP, IFPABIPOPIC);
        }
        return;
    }

    public BattlePawn GetBoss()
    {
        ECHARACTER_TYPE GVar1;
        GameDefine.EMOVE_TYPE GVar2;
        int iVar3;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn pBVar4;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return null;
            }
            pBVar4 = this_01[index];
            if ((pBVar4) == (null))
            {
                break;
            }
            GVar1 = pBVar4.GetCharacterTypeEnum();
            if (GVar1 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                pBVar4 = this_01[index];
                GVar2 = pBVar4.GetMoveTypeEnum();
                if (GVar2 != EMOVE_TYPE.NORMAL_MOVE)
                {
                    if ((this_01) != (null))
                    {
                        pBVar4 = this_01[index];
                        return pBVar4;
                    }
                }
            }
            index = (index) + (1);
        }
        return null;
    }

    public void HideWaitingCoolSkillCancelHP(bool FPONBGBKPFM)
    {
        bool bVar1;
        UI_Battle_WaitingCoolSkillCancel x;

        x = this.NCMNFMMNCCP;
        bVar1 = x != null;
        if (bVar1)
        {
            this.NCMNFMMNCCP.Hide(FPONBGBKPFM);
            return;
        }
        return;
    }

    public void SetScreenFlash(float FLPFOMNADLJ, float MJAFHDDBMID, float BEJJHEMFKDB, Color EBABLLOEBML, string DAJPGGGHDHI)
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.CKNDHLGGLNC.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.CKNDHLGGLNC.DoFade(FLPFOMNADLJ, MJAFHDDBMID, BEJJHEMFKDB, EBABLLOEBML, DAJPGGGHDHI);
        return;
    }

    public void ResetAIPriority(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        UI_Battle_Hp this_00;

        bVar1 = this.IsStaticBoss(IGBLBAECHJP);
        if (bVar1)
        {
            return;
        }
        this_00 = this.GetHpBar(IGBLBAECHJP);
        this_00.ResetPriority();
        return;
    }

    public void SetCoolTime(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        UI_Battle_Hp this_00;
        UI_Battle_Portraits x;

        this_00 = this.GetHpBar(AJJEPFPPHON);
        bVar1 = this_00 != null;
        if (bVar1)
        {
            this_00.SetCoolTime(AJJEPFPPHON);
        }
        x = this.CIOICHDIEAK;
        bVar1 = x != null;
        if (bVar1)
        {
            this.CIOICHDIEAK.UpdatePortraitSkill(AJJEPFPPHON);
            return;
        }
        return;
    }

    public BattlePawn GetMidBoss()
    {
        ECHARACTER_TYPE GVar1;
        GameDefine.EMOVE_TYPE GVar2;
        int iVar3;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn pBVar4;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return null;
            }
            pBVar4 = this_01[index];
            if ((pBVar4) == (null))
            {
                break;
            }
            GVar1 = pBVar4.GetCharacterTypeEnum();
            if (GVar1 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                pBVar4 = this_01[index];
                GVar2 = pBVar4.GetMoveTypeEnum();
                if (GVar2 == EMOVE_TYPE.NORMAL_MOVE)
                {
                    if ((this_01) != (null))
                    {
                        pBVar4 = this_01[index];
                        return pBVar4;
                    }
                }
            }
            index = (index) + (1);
        }
        return null;
    }

    public void ShowMiss(BattlePawn AJJEPFPPHON)
    {
        this.EEJAPJPGIDP.ShowMiss(AJJEPFPPHON);
        return;
    }

    public void SetAp(EPARTY_TYPE EODEHPPLFGM, int GJFGDJHLAGM, bool LKHEJIEOAHH)
    {
        RealTimePvPManager.EREALTIMEPVP_STATE RVar1;
        EBATTLE_RESULT_TYPE GVar2;
        RealTimePvPManager pRVar3;
        BattleRule this_00;

        pRVar3 = RealTimePvPManager.Instance;
        RVar1 = pRVar3.GetRealTimePvpState();
        if ((RVar1) != (RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING))
        {
            pRVar3 = RealTimePvPManager.Instance;
            RVar1 = pRVar3.GetRealTimePvpState();
            if ((RVar1) != (RealTimePvPManager.EREALTIMEPVP_STATE.REPLAY))
            {
                this_00 = BattleRule.Instance;
                GVar2 = this_00.GetForceBattleEnd();
                if ((GVar2) != (GameDefine.EBATTLE_RESULT_TYPE.NONE))
                {
                    return;
                }
                this.PAAJNDFDNIJ.SetAp(EODEHPPLFGM, GJFGDJHLAGM, LKHEJIEOAHH);
                return;
            }
        }
        this.LLOEIJDHKJA.SetAp(EODEHPPLFGM, GJFGDJHLAGM);
        return;
    }

    public void ShowCombo(EPARTY_TYPE KEKGGPKAPND, int NPKGEJBHFOE, AppliedSpellStr JKAPBKMDFHI, int LHKNLIHHPLM, int FKEFEGDKGHK)
    {
        bool EDIFHAKIJBE;
        UI_Battle_Combo this_00;

        if ((JKAPBKMDFHI.mIsCoopAttack) == (false))
        {
            if ((NPKGEJBHFOE) < (2))
            {
                return;
            }
            if ((JKAPBKMDFHI.mIsFinalHit) == (false))
            {
                return;
            }
            this_00 = this.KFFBOFKJKPN;
            EDIFHAKIJBE = true;
        }
        else
        {
            if ((NPKGEJBHFOE) < (1))
            {
                return;
            }
            this_00 = this.KFFBOFKJKPN;
            EDIFHAKIJBE = false;
        }
        this_00.ShowCombo(KEKGGPKAPND, NPKGEJBHFOE, EDIFHAKIJBE, LHKNLIHHPLM, FKEFEGDKGHK);
        return;
    }

    public void ShowGuildbossPhasechange()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UI_Battle_Boss_Appear_Guild_Phase x;

        x = this.CPLMDLANBGD;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.CPLMDLANBGD.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        }
        return;
    }

    public void HideBossShield()
    {
        bool bVar1;
        UI_Battle_BossShield x;

        x = this.KPBAOMJDLFL;
        bVar1 = x != null;
        if (bVar1)
        {
            this.KPBAOMJDLFL.Hide();
            return;
        }
        return;
    }

    public void ShowBossShield(BattlePawn AJJEPFPPHON, int GGJDEINLHHK, int GEDOOHMKIAN, bool MLCMBHMMJDG)
    {
        bool bVar1;
        UPResourceManager this_00;
        GameObject this_01;
        Transform pTVar2;
        Transform value;
        UI_Battle_BossShield pUVar3;
        Vector3 value_00;

        pUVar3 = this.KPBAOMJDLFL;
        bVar1 = pUVar3 == null;
        if (bVar1)
        {
            this_00 = UPResourceManager.Instance;
            this_01 = this_00.LoadResource<GameObject>("UI/Prefab/Battle_Stat_Item_Shield", null, -(1), null, UPSoundManager.Type.None);
            pUVar3 = this_01.AddComponent<UI_Battle_BossShield>();
            this.KPBAOMJDLFL = pUVar3;
            pUVar3.Init(AJJEPFPPHON, this.IIFNNAHLBMH);
            pTVar2 = this.KPBAOMJDLFL.transform;
            value = this.transform;
            pTVar2.parent = value;
            pTVar2 = this.KPBAOMJDLFL.transform;
            value_00 = Vector3.one;
            pTVar2.localScale = value_00;
            this.KPBAOMJDLFL.Update();
        }
        if ((this.KPBAOMJDLFL) != (null))
        {
            this.KPBAOMJDLFL.SetShield(GGJDEINLHHK, GEDOOHMKIAN, !(MLCMBHMMJDG));
            return;
        }
    }

    public void ShowSpellStr(BattlePawn AJJEPFPPHON, string AGGGAEMKNJN)
    {
        this.EEJAPJPGIDP.ShowSpellStr(AJJEPFPPHON, AGGGAEMKNJN);
        return;
    }

    public void ShowWaitingCoolSkillCancelHP(int EJMHNPHBIGB, int CGMAMCAKCKG, string PNINFDBMGCF, bool ALCIFLKIKBP)
    {
        bool bVar2;
        UIManager this_00;
        Transform this_01;
        Transform value;
        UI_Battle_WaitingCoolSkillCancel pUVar5;

        pUVar5 = this.NCMNFMMNCCP;
        bVar2 = pUVar5 == null;
        if (bVar2)
        {
            this_00 = UIManager.Instance;
            pUVar5 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Battle_WaitingCoolSkillCancel) as UI_Battle_WaitingCoolSkillCancel;
            this.NCMNFMMNCCP = pUVar5;
            pUVar5.Init();
            this_01 = this.NCMNFMMNCCP.transform;
            value = this.transform;
            this_01.parent = value;
        }
        this.NCMNFMMNCCP.SetHP(EJMHNPHBIGB, CGMAMCAKCKG, ALCIFLKIKBP, PNINFDBMGCF);
        return;
    }

    public Vector3 GetApWorldPosition(bool EDKAPBPKMJD)
    {
        bool bVar1;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar2;
        RealTimePvPManager pRVar3;
        Camera this_00;
        float fVar6;
        float fVar8;
        float fVar10;
        Vector3 VVar12;
        Vector3 VVar13;
        Ray local_a0;
        Ray local_88;
        Ray local_70;
        float local_54;
        Ray pRVar4;

        VVar12 = Vector3.zero;
        pRVar3 = RealTimePvPManager.Instance;
        RVar2 = pRVar3.GetRealTimePvpState();
        if ((RVar2) != (RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING))
        {
            pRVar3 = RealTimePvPManager.Instance;
            RVar2 = pRVar3.GetRealTimePvpState();
            if ((RVar2) != (RealTimePvPManager.EREALTIMEPVP_STATE.REPLAY))
            {
                VVar12 = this.PAAJNDFDNIJ.GetChangeApPosition(EDKAPBPKMJD);
                fVar10 = VVar12.z;
                fVar8 = VVar12.y;
                fVar6 = VVar12.x;
                goto LAB_0181ca54;
            }
        }
        VVar12 = this.LLOEIJDHKJA.GetChangeApPosition(EDKAPBPKMJD);
        fVar10 = VVar12.z;
        fVar8 = VVar12.y;
        fVar6 = VVar12.x;
    LAB_0181ca54:
        VVar12.y = fVar8;
        VVar12.x = fVar6;
        VVar12.z = fVar10;
        VVar12 = this.GFFKHJCBHBL.WorldToScreenPoint(VVar12);
        this_00 = Camera.main;
        local_88 = this_00.ScreenPointToRay(VVar12);
        local_70 = local_88;
        local_a0 = local_88;
        bVar1 = Inlined.FUN_026629dc(this.ENNJDDJPFFC, local_a0, out local_54);
        if (bVar1)
        {
            pRVar4 = local_70;
            VVar13 = Inlined.FUN_026674bc(local_54, pRVar4);
            return VVar13;
        }
        // this is questionable.
        return VVar12;
    }

    public void StopScreenFlash()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.CKNDHLGGLNC.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void ShowWeakPoint(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        UPResourceManager this_00;
        GameObject this_01;
        Transform pTVar2;
        Transform value;
        UI_Battle_WeakPoint pUVar3;
        Vector3 value_00;

        pUVar3 = this.APLPCCFGDIF;
        bVar1 = pUVar3 == null;
        if (bVar1)
        {
            this_00 = UPResourceManager.Instance;
            this_01 = this_00.LoadResource<GameObject>("UI/Prefab/UI_Battle_WeakPoint", null, -(1), null, UPSoundManager.Type.None);
            pUVar3 = this_01.AddComponent<UI_Battle_WeakPoint>();
            this.APLPCCFGDIF = pUVar3;
            pUVar3.Init();
            pTVar2 = this.APLPCCFGDIF.transform;
            value = this.transform;
            pTVar2.parent = value;
            pTVar2 = this.APLPCCFGDIF.transform;
            value_00 = Vector3.one;
            pTVar2.localScale = value_00;
        }
        this.APLPCCFGDIF.Show(AJJEPFPPHON);
        return;
    }

    public override void Awake()
    {
        base.Awake();
    }

    public Color GetTargetRimColor(EPARTY_TYPE KEKGGPKAPND)
    {
        TweenColor this_00;
        Color CVar1;

        if (KEKGGPKAPND == GameDefine.EPARTY_TYPE.USER || KEKGGPKAPND == GameDefine.EPARTY_TYPE.USER_FRIEND)
        {
            this_00 = this.APKBHGLIBOC;
        }
        else
        {
            this_00 = this.IAGFMFCOGMH;
        }
        CVar1 = this_00.value;
        return CVar1;
    }

    public void ShowBigBossPhase(Action IFPABIPOPIC)
    {
        bool bVar1;
        BattlePawn IGBLBAECHJP;
        UI_Battle_Boss_Appear_Big_Phase pUVar2;

        pUVar2 = this.AJEAKPKGOGN;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            pUVar2 = this.AJEAKPKGOGN;
            IGBLBAECHJP = GetBoss();
            pUVar2.Show(IGBLBAECHJP, IFPABIPOPIC);
            return;
        }
        return;
    }

    public void ShowHpText(bool ONABENKMFJP)
    {
        UI_Battle_Hp[] pUVar2;
        uint uVar3;
        uVar3 = 0;
        while (true)
        {
            if ((this.LJEEOPMKFOJ.Length) <= (uVar3))
            {
                this.HENMCHOMMMH.ShowHpText(ONABENKMFJP);
                return;
            }
            pUVar2 = this.LJEEOPMKFOJ;
            if ((pUVar2.Length) <= (uVar3))
            {
                break;
            }
            pUVar2[uVar3].ShowHpText(ONABENKMFJP);
            uVar3 = (uVar3) + (1);
        }
    }

    public void SetAIPriority(int MKNMIOGMMGI)
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattlePawn IGBLBAECHJP;
        UI_Battle_Hp this_01;

        this_00 = BattlePartyManager.Instance;
        IGBLBAECHJP = this_00.GetPawnByUID(MKNMIOGMMGI, false);
        bVar1 = IsStaticBoss(IGBLBAECHJP);
        if (bVar1)
        {
            return;
        }
        this_01 = this.GetHpBar(IGBLBAECHJP);
        this_01.SetPriority(IGBLBAECHJP);
        return;
    }

    public void NotifyEnableTurn()
    {
        bool bVar1;
        UI_Battle_Btn_BossSkill x;

        x = this.NLLBMHGJLPL;
        bVar1 = x != null;
        if (bVar1)
        {
            this.NLLBMHGJLPL.Refresh();
            return;
        }
        return;
    }

    public void ReadyPortraitsEffect()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        GameInfo pGVar3;
        GameObject this_00;

        pGVar3 = GameInfo.Instance;
        bVar1 = pGVar3.IsAutoBattle;
        if (!(bVar1))
        {
            this.CIOICHDIEAK.SetData();
            this.CIOICHDIEAK.ReadyEffect();
            this.PAAJNDFDNIJ.ReadyEffect_Player();
        }
        pGVar3 = GameInfo.Instance;
        GVar2 = pGVar3.GetStageType();
        if (GVar2 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            this.UpdateWorldBossAttackHP();
            this_00 = this.LKDIGAIMHPM;
            bVar1 = true;
        }
        else
        {
            this_00 = this.LKDIGAIMHPM;
            bVar1 = false;
        }
        this_00.SetActive(bVar1);
        return;
    }

    public void SendTurnWorldBossAttack()
    {
        int PACMNEKBPAP;
        int iVar1;
        BattleRule this_00;
        NetworkManager this_01;
        WorldBossAttackManager pWVar2;
        GameInfo this_02;
        WorldBossAttackManager pAVar3;
        BattlePartyManager this_03;
        HttpData_TurnWorldBossAttack this_04;
        string BDEKMHNDDFF;
        StageStr GStack_1a8;
        WorldBossAttackSeasonObj WStack_b0;

        this_00 = BattleRule.Instance;
        PACMNEKBPAP = this_00.GetUserCurrentSpendTurnCount();
        this_01 = NetworkManager.Instance;
        pWVar2 = WorldBossAttackManager.Instance;
        WStack_b0 = pWVar2.mWorldBossAttackSeasonObj;
        this_02 = GameInfo.Instance;
        GStack_1a8 = this_02.CurrentStage;
        pAVar3 = WorldBossAttackManager.Instance;
        BDEKMHNDDFF = pAVar3.mDungeon_unique_key;
        this_03 = BattlePartyManager.Instance;
        iVar1 = this_03.GetGuildBossAccrueDamage();
        pAVar3 = WorldBossAttackManager.Instance;
        var FLMGGMCJHHP = pAVar3.mTurnDamage;
        this_04 = new(WStack_b0.mSeason, GStack_1a8.mID, BDEKMHNDDFF, PACMNEKBPAP, iVar1, FLMGGMCJHHP);
        this_01.SendPacket<HttpData_TurnWorldBossAttack>(this_04, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            WorldBossAttackManager pWVar1;

            pWVar1 = WorldBossAttackManager.Instance;
            pWVar1.ParseTurnWorldBossAttack(KPKFOPLHEJN);
            this.UpdateWorldBossAttackHP();
            pWVar1 = WorldBossAttackManager.Instance;
            pWVar1.CheckSuccess();
            return;
        }, true);
        pWVar2 = WorldBossAttackManager.Instance;
        pWVar2.InitTurnDamage();
        return;
    }

    public void SendTurnWorldBoss()
    {
        int iVar1;
        int iVar2;
        int PACMNEKBPAP;
        int iVar3;
        int iVar4;
        int iVar5;
        BattleRule this_00;
        List<Deck_Info> this_01;
        BattleChartManager this_02;
        Dictionary<int, BattleChartStr> this_03;
        bool uVar6;
        BattlePartyManager pBVar7;
        BattlePawn this_04;
        NetworkManager this_05;
        GameInfo this_06;
        WorldBossManager pAVar8;
        HttpData_TurnWorldBoss this_07;
        string BDEKMHNDDFF;

        this_00 = BattleRule.Instance;
        PACMNEKBPAP = this_00.GetUserCurrentSpendTurnCount();
        this_01 = new();
        this_02 = BattleChartManager.Instance;
        this_03 = this_02.GetBattleCharDictionary();
        var GStack_358 = this_03.GetEnumerator();
        var auStack_c0 = GStack_358;
        uVar6 = auStack_c0.MoveNext();
        while (uVar6)
        {
            pBVar7 = BattlePartyManager.Instance;
            var GStack_358_00 = auStack_c0.Current;
            var uStack_100 = GStack_358_00;
            iVar3 = uStack_100.Key;
            this_04 = pBVar7.GetPawnByUID(iVar3, true);
            iVar4 = this_04.GetCharacterTableID();
            var uStack_138 = auStack_c0.Current;
            uStack_100 = uStack_138;
            var auStack_168 = uStack_100.Value;
            iVar2 = auStack_168.mTotalAttackValue;
            var uStack_1a0 = auStack_c0.Current;
            uStack_100 = uStack_1a0;
            var auStack_1d0 = uStack_100.Value;
            iVar1 = auStack_1d0.mTotalAssistValue;
            var uStack_208 = auStack_c0.Current;
            uStack_100 = uStack_208;
            var auStack_238 = uStack_100.Value;
            iVar3 = auStack_238.mTotalGiveHealValue;
            iVar5 = this_04.GetCurrentLevel();
            var GStack_260 = this_04.GetCostume();
            var GStack_78 = new Deck_Info();
            GStack_78.to_damage = iVar2;
            GStack_78.assist = iVar1;
            GStack_78.heal = iVar3;
            GStack_78.costume_id = GStack_260.mTableID;
            GStack_78.char_id = iVar4;
            GStack_78.level = iVar5;
            this_01.Add(GStack_78);
            uVar6 = auStack_c0.MoveNext();
        }
        this_05 = NetworkManager.Instance;
        this_06 = GameInfo.Instance;
        var GStack_358_01 = this_06.CurrentStage;
        pAVar8 = WorldBossManager.Instance;
        BDEKMHNDDFF = pAVar8.mDungeon_unique_key;
        pBVar7 = BattlePartyManager.Instance;
        iVar3 = pBVar7.GetGuildBossAccrueDamage();
        this_07 = new(GStack_358_01.mID, BDEKMHNDDFF, PACMNEKBPAP, iVar3, this_01);
        this_05.SendPacket<HttpData_TurnWorldBoss>(this_07, null, true);
        return;
    }

    public void SetTrun()
    {
        this.MOCLJFOGDJK.SetTurn();
        return;
    }

    public void ShowAp(bool ONABENKMFJP)
    {
        this.PAAJNDFDNIJ.Hide(!ONABENKMFJP);
        return;
    }

    public void HideStartBoss()
    {
        bool bVar1;
        BattlePawn x;
        GameInfo this_00;
        StageStr GStack_128;

        x = GetBoss();
        bVar1 = x != null;
        if (bVar1)
        {
            this_00 = GameInfo.Instance;
            GStack_128 = this_00.CurrentStage;
            if ((GStack_128.mStage_type) == ESTAGE_TYPE.GUILD_WAR_BOSS)
            {
                this.EHELOCNHMKG.HideBoss();
            }
            else
            {
                this.CJMHJIDDGLG.HideBoss();
            }
        }
        return;
    }

    public void SetArenaWaitingTime(EPARTY_TYPE KEKGGPKAPND, float IJMABHLMILL)
    {
        this.KLJPALPBHBF.SetGauge(KEKGGPKAPND, IJMABHLMILL);
        return;
    }

    public void SetTurnEffect(EPARTY_TYPE KEKGGPKAPND)
    {
        this.MOCLJFOGDJK.SetTurnEffect(KEKGGPKAPND);
        return;
    }

    public void ShowMission()
    {
        this.MOCLJFOGDJK.SetMission();
        return;
    }

    public void ShowMultiActionMode(EPARTY_TYPE MHFOPKHOGND, bool ONABENKMFJP)
    {
        ushort uVar1;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar2;
        GameObject BGPFPBHEKJL;
        RealTimePvPManager pRVar3;

        BGPFPBHEKJL = this.MANOHKJIALD.gameObject;
        if (ONABENKMFJP)
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this.MANOHKJIALD.Show(MHFOPKHOGND);
        }
        else
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        }
        pRVar3 = RealTimePvPManager.Instance;
        RVar2 = pRVar3.GetRealTimePvpState();
        if ((RVar2) != (RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING))
        {
            pRVar3 = RealTimePvPManager.Instance;
            RVar2 = pRVar3.GetRealTimePvpState();
            if ((RVar2) != (RealTimePvPManager.EREALTIMEPVP_STATE.REPLAY))
            {
                this.PAAJNDFDNIJ.ShowMultiActionMode(MHFOPKHOGND, ONABENKMFJP);
                return;
            }
        }
        this.LLOEIJDHKJA.ShowMultiActionMode(MHFOPKHOGND, ONABENKMFJP);
        return;
    }

    public void ShowSkillName(BattlePawn AJJEPFPPHON, BattlePawnSkillStr JLAEHBJFNMH)
    {
        UI_Battle_DamageGroup this_00;
        BattlePawnSkillStr GStack_180;

        this_00 = this.EEJAPJPGIDP;
        var auStack_d8 = JLAEHBJFNMH;
        GStack_180 = auStack_d8;
        this_00.ShowSkillName(AJJEPFPPHON, GStack_180);
        return;
    }

    public void ShowTurnOver()
    {
        this.NOILKHIOAJJ.Show();
        return;
    }

    public void RefreshGoal()
    {
        this.MGPNDHJMMLA.Refresh();
        return;
    }

    public void ShowArenaWaitingTime(bool ONABENKMFJP)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.KLJPALPBHBF.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, ONABENKMFJP);
        return;
    }

    public void ShowCoopAtt(BattlePawn IGBLBAECHJP)
    {
        UI_Battle_Hp this_00;
        this_00 = this.GetHpBar(IGBLBAECHJP);
        this_00.ShowCoopAtt();
        return;
    }

    public void ShowNotification_Attack(BattlePawn AJJEPFPPHON)
    {
        this.CHOGLBOFJJG.SetData_Attack(AJJEPFPPHON);
        return;
    }

    public void ShowResult()
    {
        ActionPack HOEKIKJFBFP;
        bool bVar3;
        bool IJKCPKGAIEF;
        bool bVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        GameDefine.ESTAGE_TYPE GVar8;
        GameDefine.EPVP_STATE GVar9;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar10;
        EBATTLE_RESULT_TYPE GVar11;
        int iVar12;
        int iVar13;
        GameInfo pGVar14;
        GameObject BGPFPBHEKJL;
        TableManager pTVar15;
        UIManager pUVar16;
        List<Deck_Info> pLVar17;
        BattleChartManager this_01;
        Dictionary<int, BattleChartStr> this_02;
        bool uVar18;
        BattlePartyManager pBVar19;
        BattlePawn pBVar20;
        PvPManager pPVar21;
        UI_Result_PVP this_03;
        RealTimePvPManager pRVar22;
        UserGoodsObj pGVar23;
        TCPRealTimePVPData this_04;
        WaveManager this_05;
        Stage this_06;
        IEnumerator routine;
        WorldBossAttackManager this_07;
        List<int> pLVar24;
        BattleParty pBVar25;
        BattleRule pBVar26;
        DungeonClearMissionManager this_09;
        DungeonRankMissionManager this_10;
        List<InnerDungeonRankMissionTableStr> this_11;
        ChapterStr[] pGVar27;
        GameInfo pGVar29;
        NetworkManager pUVar30;
        UI_Result_Story this_12;
        HttpData this_14;
        Action<Dictionary<string, object>> this_15;
        BattleParty pBVar31;
        GuildWarManager pAVar32;
        GuildWarManager pGVar33;
        List<CountSet> pLVar34;
        UserInfo pUVar35;
        CommonMessageBox this_16;
        string pSVar36;
        RealTimePvPManager.ETCP_SERVER_TYPE EODEHPPLFGM;
        string AACDGMKJPIM;
        uint uVar41;
        List<int> pLVar42;
        List<int> pLVar43;
        List<int> NPJNCPOIJDH;
        int iVar44;
        double dVar45;
        EquipmentCostumeStr GStack_238;
        TimeSpan local_110;
        TimeSpan local_108;
        Deck_Info local_78;
        long local_3f0;
        long local_3f8;

        pGVar14 = GameInfo.Instance;
        iVar5 = pGVar14.ContentsSceneChangedCount;
        pGVar14.ContentsSceneChangedCount = (iVar5) + (1);
        UtilityClass.DeviceTestLogger("ì ?í?¬ ì¢?ë£? ë¡?ì§?", "Calling ShowResult");
        BGPFPBHEKJL = this.GFFKHJCBHBL.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        pTVar15 = TableManager.Instance;
        bVar3 = pTVar15.IsBlockedFunctionControl("chat_auto_close_disable");
        if (bVar3)
        {
            pUVar16 = UIManager.Instance;
            pUVar16.DeleteSubUI(UIManager.eSUB_UI.UI_Community_Info_Popup);
            pUVar16 = UIManager.Instance;
            pUVar16.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo);
            pUVar16 = UIManager.Instance;
            pUVar16.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip);
            pUVar16 = UIManager.Instance;
            pUVar16.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Relic);
            pUVar16 = UIManager.Instance;
            pUVar16.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        }
        pLVar17 = new();
        this_01 = BattleChartManager.Instance;
        this_02 = this_01.GetBattleCharDictionary();
        var local_388 = this_02.GetEnumerator();
        var auStack_c0 = local_388;
        uVar18 = auStack_c0.MoveNext();
        while (uVar18)
        {
            pBVar19 = BattlePartyManager.Instance;
            var local_388_1 = auStack_c0.Current;
            var local_100 = local_388_1;
            iVar5 = local_100.Key;
            pBVar20 = pBVar19.GetPawnByUID(iVar5, true);
            iVar6 = pBVar20.GetCharacterTableID();
            var local_3d8 = auStack_c0.Current;
            local_100 = local_3d8;
            var auStack_140 = local_100.Value;
            iVar12 = auStack_140.mTotalAttackValue;
            var local_178 = auStack_c0.Current;
            local_100 = local_178;
            var auStack_1a8 = local_100.Value;
            iVar13 = auStack_140.mTotalAssistValue;
            var local_1e0 = auStack_c0.Current;
            local_100 = local_1e0;
            var auStack_210 = local_100.Value;
            iVar5 = auStack_140.mTotalGiveHealValue;
            iVar7 = pBVar20.GetCurrentLevel();
            GStack_238 = pBVar20.GetCostume();
            local_78.to_damage = iVar12;
            local_78.assist = iVar13;
            local_78.heal = iVar5;
            local_78.costume_id = GStack_238.mTableID;
            local_78.char_id = iVar6;
            local_78.level = iVar7;
            pLVar17.Add(local_78);
            uVar18 = auStack_c0.MoveNext();
        }
        pGVar14 = GameInfo.Instance;
        GVar8 = pGVar14.GetStageType();
        switch (GVar8)
        {
            case GameDefine.ESTAGE_TYPE.PVP_STAGE:
                pPVar21 = PvPManager.Instance;
                GVar9 = pPVar21.mPvpState;
                if ((GVar9) == (GameDefine.EPVP_STATE.FRIEND))
                {
                    pUVar16 = UIManager.Instance;
                    this_03 = pUVar16.CreateSubUI(UIManager.eSUB_UI.UI_Result_PVP) as UI_Result_PVP;
                }
                pPVar21 = PvPManager.Instance;
                GVar9 = pPVar21.mPvpState;
                if ((GVar9) == (GameDefine.EPVP_STATE.NORMAL))
                {
                    pPVar21 = PvPManager.Instance;
                    var local_388_2 = pPVar21.mSelectedEnemyBattleList;
                    pBVar26 = BattleRule.Instance;
                    GVar11 = pBVar26.GetBattleResultTypeEnum();
                    if ((GVar11) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                    {
                        pUVar35 = UserInfo.Instance;
                        var local_388_11 = pUVar35.UserInfoObj;
                        local_3f8 = local_388_11.mUserId;
                    }
                    else
                    {
                        local_3f8 = local_388_2.mUser_id;
                        if ((GVar11) != (GameDefine.EBATTLE_RESULT_TYPE.FAIL))
                        {
                            local_3f8 = 0;
                        }
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    pBVar25 = pBVar19.GetUserParty();
                    pBVar19 = BattlePartyManager.Instance;
                    pBVar31 = pBVar19.GetEnemyParty();
                    iVar5 = pBVar25.GetMemberCount(true, true);
                    iVar13 = pBVar25.GetMemberCount(false, true);
                    iVar12 = pBVar31.GetMemberCount(true, true);
                    iVar6 = pBVar31.GetMemberCount(false, true);
                    pPVar21 = PvPManager.Instance;
                    pUVar35 = UserInfo.Instance;
                    pGVar23 = pUVar35.Goods;
                    //pBVar25 = pGVar23.mHonorPoint;
                    pPVar21.mPrevHonorPoint = pGVar23.mHonorPoint;
                    pUVar30 = NetworkManager.Instance;
                    // the behaviour of this is weird. maybe it was different before. right now both of these are set based on enemy nexus dying.
                    bVar4 = this.IsNexusDie(pBVar25);
                    IJKCPKGAIEF = this.IsNexusDie(pBVar25);
                    bVar3 = this.BECLONGMKLB;
                    this_14 = new HttpData_EndBattleRank(local_388_2.mUser_id, local_3f8, iVar5, iVar13, iVar12, iVar6, bVar4, IJKCPKGAIEF, bVar3, pLVar17);
                    this_15 = this.ReceiveResult_PVP_Normal;
                }
                else
                {
                    pPVar21 = PvPManager.Instance;
                    GVar9 = pPVar21.mPvpState;
                    if ((GVar9) != (GameDefine.EPVP_STATE.REVENGE))
                    {
                        pGVar14 = GameInfo.Instance;
                        if ((pGVar14) != (null))
                        {
                            bVar3 = pGVar14.IsVibration;
                            if (bVar3)
                            {
                                pGVar14 = GameInfo.Instance;
                                bVar3 = pGVar14.IsPlayingRepeatBattle();
                                if (!(bVar3))
                                {
                                    Handheld.Vibrate();
                                }
                            }
                            return;
                        }
                        return;
                    }
                    pPVar21 = PvPManager.Instance;
                    var local_388_11 = pPVar21.mSelectedEnemyBattleList;
                    pBVar26 = BattleRule.Instance;
                    GVar11 = pBVar26.GetBattleResultTypeEnum();
                    if ((GVar11) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                    {
                        pUVar35 = UserInfo.Instance;
                        var local_388_2 = pUVar35.UserInfoObj;
                        local_3f0 = local_388_2.mUserId;
                    }
                    else
                    {
                        local_3f0 = local_388_11.mUser_id;
                        if ((GVar11) != (GameDefine.EBATTLE_RESULT_TYPE.FAIL))
                        {
                            local_3f0 = 0;
                        }
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    pBVar25 = pBVar19.GetUserParty();
                    pBVar19 = BattlePartyManager.Instance;
                    pBVar31 = pBVar19.GetEnemyParty();
                    iVar5 = pBVar25.GetMemberCount(true, true);
                    iVar13 = pBVar25.GetMemberCount(false, true);
                    iVar12 = pBVar31.GetMemberCount(true, true);
                    iVar6 = pBVar31.GetMemberCount(false, true);
                    pPVar21 = PvPManager.Instance;
                    pUVar35 = UserInfo.Instance;
                    pGVar23 = pUVar35.Goods;
                    //pBVar25 = pGVar23.mHonorPoint;
                    pPVar21.mPrevHonorPoint = pGVar23.mHonorPoint;
                    pUVar30 = NetworkManager.Instance;
                    bVar3 = this.IsNexusDie(pBVar25);
                    bVar4 = this.IsNexusDie(pBVar25);
                    this_14 = new HttpData_EndRevengeBattle(local_388_11.mUser_id, local_3f0, iVar5, iVar13, iVar12, iVar6, bVar3, bVar4, pLVar17);
                    this_15 = this.ReceiveResult_PVP_Revenge;
                }
                break;
            case GameDefine.ESTAGE_TYPE.REALTIME_PVP_STAGE:
                pRVar22 = RealTimePvPManager.Instance;
                RVar10 = pRVar22.GetRealTimePvpState();
                if ((RVar10) == (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
                {
                    pRVar22 = RealTimePvPManager.Instance;
                    pUVar35 = UserInfo.Instance;
                    pGVar23 = pUVar35.Goods;
                    pRVar22.mPrevHonorPoint = pGVar23.mHonorPoint;
                    bVar3 = EditorGameOption.ProtoBufRealTimePvp;
                    if (bVar3)
                    {
                        pRVar22 = RealTimePvPManager.Instance;
                        this_04 = new TCPRealTimePVPData_ProtoEndGame();
                        EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.MATCHING;
                    }
                    else
                    {
                        pRVar22 = RealTimePvPManager.Instance;
                        this_04 = new TCPRealTimePVPData_EndGame();
                        EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.BATTLE;
                    }
                    pRVar22.Send(EODEHPPLFGM, this_04);
                    pUVar16 = UIManager.Instance;
                    pUVar16.CreateSubUI(UIManager.eSUB_UI.UI_Arena_Synchronization);
                }
                else
                {
                    pBVar26 = BattleRule.Instance;
                    GVar11 = pBVar26.GetBattleResultTypeEnum();
                    if ((GVar11) == (GameDefine.EBATTLE_RESULT_TYPE.DRAW))
                    {
                        pGVar14 = GameInfo.Instance;
                        var local_388_11 = pGVar14.CurrentStage;
                        ActionPack local_3d8_1 = new();
                        Inlined.FUN_01c238e4(ref local_3d8_1, Goto.Type.StageNotReady, local_388_11.mID, 0);
                        HOEKIKJFBFP = local_3d8_1;
                        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    }
                    else
                    {
                        this_16 = CommonMessageBox.Instance;
                        pTVar15 = TableManager.Instance;
                        pSVar36 = pTVar15.GetDescription("arena_0065");
                        AACDGMKJPIM = String.Empty;
                        this_16.ShowOk(pSVar36, AACDGMKJPIM, AACDGMKJPIM, (HAIGDEJKPGC) =>
                        {
                            ActionPack HOEKIKJFBFP;
                            GameInfo this_00;
                            ActionPack TStack_138;
                            StageStr GStack_128;
                            if ((HAIGDEJKPGC) == (UI_MessageBox.Action.OKorNO))
                            {
                                this_00 = GameInfo.Instance;
                                GStack_128 = this_00.CurrentStage;
                                TStack_138 = new();
                                Inlined.FUN_01c238e4(ref TStack_138, Goto.Type.StageNotReady, GStack_128.mID, 0);
                                HOEKIKJFBFP = TStack_138;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            return;
                        });
                    }
                }
                pGVar14 = GameInfo.Instance;
                if ((pGVar14) != (null))
                {
                    bVar3 = pGVar14.IsVibration;
                    if (bVar3)
                    {
                        pGVar14 = GameInfo.Instance;
                        bVar3 = pGVar14.IsPlayingRepeatBattle();
                        if (!(bVar3))
                        {
                            Handheld.Vibrate();
                        }
                    }
                    return;
                }
                return;
            case GameDefine.ESTAGE_TYPE.WAVE_STAGE:
                this_05 = WaveManager.Instance;
                pLVar24 = this_05.GetUserCharServerUIDList();
                pGVar14 = GameInfo.Instance;
                var local_388_1 = pGVar14.CurrentStage;
                iVar5 = local_388_1.mID;
                this_06 = Stage.Instance;
                iVar13 = this_06.CurrentWaveIndex;
                pBVar26 = BattleRule.Instance;
                GVar11 = pBVar26.GetBattleResultTypeEnum();
                if ((GVar11) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                {
                    iVar13 = (iVar13) + (1);
                }
                pBVar19 = BattlePartyManager.Instance;
                iVar12 = pBVar19.GetTotalEnemyKillCount();
                pTVar15 = TableManager.Instance;
                pGVar27 = pTVar15.GetChapters(GameDefine.ChapterType.Cronous);
                uVar41 = 0;
                do
                {
                    if ((pGVar27.Length) <= (uVar41))
                    {
                        pGVar14 = GameInfo.Instance;
                        var local_388_2 = pGVar14.CurrentChapter;
                        if ((local_388_2.mType) != ChapterType.Event)
                        {
                            pGVar14 = GameInfo.Instance;
                            if ((pGVar14) != (null))
                            {
                                bVar3 = pGVar14.IsVibration;
                                if (bVar3)
                                {
                                    pGVar14 = GameInfo.Instance;
                                    bVar3 = pGVar14.IsPlayingRepeatBattle();
                                    if (!(bVar3))
                                    {
                                        Handheld.Vibrate();
                                    }
                                }
                                return;
                            }
                            return;
                        }
                        pBVar26 = BattleRule.Instance;
                        iVar6 = pBVar26.GetUserCurrentSpendTurnCount();
                        pUVar30 = NetworkManager.Instance;
                        this_14 = new HttpData_EndEventDungeon(iVar5, pLVar24, iVar12, iVar6, iVar13, pLVar17);
                        this_15 = this.ReceiveResult_EventDungeon;
                        goto LAB_01820020;
                    }
                    iVar44 = pGVar27[uVar41].mID;
                    pGVar14 = GameInfo.Instance;
                    local_388_1 = pGVar14.CurrentStage;
                    uVar41 = (uVar41) + (1);
                } while ((iVar44) != (local_388_1.mChapter_id));
                pBVar26 = BattleRule.Instance;
                iVar6 = pBVar26.GetUserCurrentSpendTurnCount();
                pLVar42 = new();
                pBVar19 = BattlePartyManager.Instance;
                pBVar25 = pBVar19.GetUserParty();
                pGVar14 = GameInfo.Instance;
                pGVar29 = GameInfo.Instance;
                local_388_1 = pGVar29.CurrentStage;
                var local_3d8 = pGVar14.GetStageInProgress(local_388_1.mID);
                if ((local_3d8.mRank) == (0))
                {
                    iVar44 = 0;
                    while (true)
                    {
                        iVar7 = pBVar25.GetMemberCount(true, true);
                        if ((iVar7) <= (iVar44))
                        {
                            break;
                        }
                        pBVar20 = pBVar25.GetMemberByIndex(iVar44, true, true);
                        iVar7 = pBVar20.GetServerUID();
                        bVar3 = pLVar24.Contains(iVar7);
                        if (!(bVar3))
                        {
                            bVar3 = pBVar20.IsDead();
                            if (bVar3)
                            {
                                iVar7 = pBVar20.GetServerUID();
                                pLVar42.Add(iVar7);
                            }
                        }
                        iVar44 = (iVar44) + (1);
                    }
                }
                pUVar30 = NetworkManager.Instance;
                this_14 = new HttpData_CronusHiddenDungeonEnd(iVar5, pLVar24, pLVar42, iVar12, iVar6, iVar13, pLVar17);
                this_15 = this.ReceiveResult_CronusDungeon;
            LAB_01820020:
                break;
            default:
                bVar3 = Flag.IsOpenning;
                if (bVar3)
                {
                    bVar3 = Flag.IsSkipPrequelBattle;
                    if (bVar3)
                    {
                        Flag.EnumBattleResult = GameDefine.EBATTLE_RESULT_TYPE.SUCCESS;
                        routine = this.CheckTutorialOpenningBattle();
                        this.StartCoroutine(routine);
                    }
                    else
                    {
                        // binds pLVar17?
                        Story.Manager.Check(Story.Enum.MainType.GameLeave, () =>
                        {
                            IEnumerator routine;

                            Flag.EnumBattleResult = GameDefine.EBATTLE_RESULT_TYPE.SUCCESS;
                            routine = this.CheckTutorialOpenningBattle();
                            this.StartCoroutine(routine);
                            return;
                        });
                    }
                    pGVar14 = GameInfo.Instance;
                    if ((pGVar14) != (null))
                    {
                        bVar3 = pGVar14.IsVibration;
                        if (bVar3)
                        {
                            pGVar14 = GameInfo.Instance;
                            bVar3 = pGVar14.IsPlayingRepeatBattle();
                            if (!(bVar3))
                            {
                                Handheld.Vibrate();
                            }
                        }
                        return;
                    }
                    return;
                }
                pLVar24 = new();
                var charUids = pLVar24;
                pLVar24 = new();
                var dieCharUids = pLVar24;
                pBVar19 = BattlePartyManager.Instance;
                pBVar25 = pBVar19.GetUserParty();
                iVar44 = 0;
                while (true)
                {
                    iVar5 = pBVar25.GetMemberCount(true, true);
                    if ((iVar5) <= (iVar44))
                    {
                        break;
                    }
                    pBVar20 = pBVar25.GetMemberByIndex(iVar44, true, true);
                    pLVar24 = charUids;
                    iVar5 = pBVar20.GetServerUID();
                    bVar3 = pLVar24.Contains(iVar5);
                    if (!(bVar3))
                    {
                        bVar3 = pBVar20.IsFriend();
                        if (!(bVar3))
                        {
                            pLVar24 = charUids;
                            iVar5 = pBVar20.GetServerUID();
                            pLVar24.Add(iVar5);
                            bVar3 = pBVar20.IsDead();
                            if (bVar3)
                            {
                                pLVar24 = dieCharUids;
                                iVar5 = pBVar20.GetServerUID();
                                pLVar24.Add(iVar5);
                            }
                        }
                    }
                    iVar44 = (iVar44) + (1);
                }
                pGVar14 = GameInfo.Instance;
                local_388_1 = pGVar14.CurrentStage;
                var nStageId = local_388_1.mID;
                pBVar19 = BattlePartyManager.Instance;
                iVar5 = pBVar19.GetTotalEnemyKillCount();
                pBVar26 = BattleRule.Instance;
                iVar13 = pBVar26.GetUserCurrentSpendTurnCount();
                var nTurn = iVar13;
                this_09 = DungeonClearMissionManager.Instance;
                pLVar24 = this_09.GetSuccessClearMissionTypeList();
                var nCearMissions = pLVar24;
                this_10 = DungeonRankMissionManager.Instance;
                this_11 = this_10.GetDungeonRankMissions();
                pLVar24 = new();
                var nRankMissions = pLVar24;
                iVar44 = 0;
                while (true)
                {
                    iVar13 = this_11.Count;
                    if ((iVar13) <= (iVar44))
                    {
                        break;
                    }
                    var local_388_2 = this_11[iVar44];
                    if ((local_388_2.mResultTypeEnum) == EDungeonRankMissionResultType.SUCCESS)
                    {
                        pLVar24 = nRankMissions;
                        local_388_2 = this_11[iVar44];
                        pLVar24.Add((int)local_388_2.mRankMissionTypeEnum);
                    }
                    iVar44 = (iVar44) + (1);
                }
                pTVar15 = TableManager.Instance;
                pGVar27 = pTVar15.GetChapters(GameDefine.ChapterType.Cronous);
                uVar41 = 0;
                do
                {
                    if ((pGVar27.Length) <= (uVar41))
                    {
                        if ((this.BECLONGMKLB) != (false))
                        {
                            pLVar24 = new();
                            nCearMissions = pLVar24;
                            pLVar24 = new();
                            nRankMissions = pLVar24;
                        }
                        if ((LocalPlayerData.mSeason2) != (false))
                        {
                            pUVar16 = UIManager.Instance;
                            this_12 = pUVar16.CreateSubUI(UIManager.eSUB_UI.UI_Result_Story) as UI_Result_Story;
                        }
                        pGVar14 = GameInfo.Instance;
                        var local_388_2 = pGVar14.CurrentChapter;
                        if ((local_388_2.mType) == (ChapterType.GuildWarGod))
                        {
                            pGVar33 = GuildWarManager.Instance;
                            var local_388_3 = pGVar33.GetGuildBattleCommonInfo();
                            local_110 = ServerTimeInfo.TempGetRemainTimeSpan(local_388_3.mNextStepRemainSecond);
                            dVar45 = local_110.Ticks;
                            if ((dVar45) <= (0.0))
                            {
                                pAVar32 = GuildWarManager.Instance;
                                if (pAVar32.mPractice == false)
                                {
                                    pGVar33 = GuildWarManager.Instance;
                                    var local_388_4 = pGVar33.GetGuildBattleCommonInfo();
                                    if ((local_388_4.mDay) != (6))
                                    {
                                        pAVar32 = GuildWarManager.Instance;
                                        pAVar32.mIsOverTime = true;
                                        this_16 = CommonMessageBox.Instance;
                                        pTVar15 = TableManager.Instance;
                                        pSVar36 = pTVar15.GetDescription("guild_default_41");
                                        AACDGMKJPIM = String.Empty;
                                        this_16.ShowOk(pSVar36, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
                                        {
                                            this.SendGuildBattleGod(nStageId, charUids, dieCharUids, nCearMissions, nRankMissions, nTurn, pLVar17);
                                            return;
                                        });
                                        pGVar14 = GameInfo.Instance;
                                        if ((pGVar14) != (null))
                                        {
                                            bVar3 = pGVar14.IsVibration;
                                            if (bVar3)
                                            {
                                                pGVar14 = GameInfo.Instance;
                                                bVar3 = pGVar14.IsPlayingRepeatBattle();
                                                if (!(bVar3))
                                                {
                                                    Handheld.Vibrate();
                                                }
                                            }
                                            return;
                                        }
                                        return;
                                    }
                                }
                            }
                            this.SendGuildBattleGod(nStageId, charUids, dieCharUids, nCearMissions, nRankMissions, nTurn, pLVar17);
                            pGVar14 = GameInfo.Instance;
                            if ((pGVar14) != (null))
                            {
                                bVar3 = pGVar14.IsVibration;
                                if (bVar3)
                                {
                                    pGVar14 = GameInfo.Instance;
                                    bVar3 = pGVar14.IsPlayingRepeatBattle();
                                    if (!(bVar3))
                                    {
                                        Handheld.Vibrate();
                                    }
                                }
                                return;
                            }
                            return;
                        }
                        if ((local_388_2.mType) != ChapterType.GuildWarStone)
                        {
                            if ((local_388_2.mType) == ChapterType.Week)
                            {
                                pUVar30 = NetworkManager.Instance;
                                iVar13 = nStageId;
                                pLVar24 = nCearMissions;
                                pLVar42 = nRankMissions;
                                pLVar43 = charUids;
                                iVar12 = nTurn;
                                pLVar34 = Quest.Manager.GetCountedList();
                                this_14 = new HttpData_DayDungeonEnd(iVar13, pLVar24, pLVar42, pLVar43, iVar5, iVar12, pLVar34);
                                this_15 = this.ReceiveResult_Dungeon;
                            }
                            else
                            {
                                pUVar30 = NetworkManager.Instance;
                                iVar13 = nStageId;
                                pLVar24 = nCearMissions;
                                pLVar42 = nRankMissions;
                                pLVar43 = charUids;
                                iVar12 = nTurn;
                                pLVar34 = Quest.Manager.GetCountedList();
                                pUVar35 = UserInfo.Instance;
                                var local_388_4 = pUVar35.mFriendRepObj;
                                this_14 = new HttpData_EndDungeon(iVar13, pLVar24, pLVar42, pLVar43, iVar5, iVar12, pLVar34, local_388_4.mUser_id, pLVar17);
                                this_15 = this.ReceiveResult_Dungeon;
                            }
                            goto LAB_01820f20;
                        }
                        pGVar33 = GuildWarManager.Instance;
                        var local_388_6 = pGVar33.GetGuildBattleCommonInfo();
                        local_108 = ServerTimeInfo.TempGetRemainTimeSpan(local_388_6.mNextStepRemainSecond);
                        dVar45 = local_108.Ticks;
                        if ((dVar45) <= (0.0))
                        {
                            pGVar33 = GuildWarManager.Instance;
                            local_388_6 = pGVar33.GetGuildBattleCommonInfo();
                            if ((local_388_6.mDay) != (6))
                            {
                                this_16 = CommonMessageBox.Instance;
                                pTVar15 = TableManager.Instance;
                                pSVar36 = pTVar15.GetDescription("guild_default_41");
                                AACDGMKJPIM = String.Empty;
                                this_16.ShowOk(pSVar36, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
                                {
                                    this.SendGuildBattleGuildWarStone(nStageId, charUids, dieCharUids, nCearMissions, nRankMissions, nTurn, pLVar17);
                                    return;
                                });
                                pGVar14 = GameInfo.Instance;
                                if ((pGVar14) != (null))
                                {
                                    bVar3 = pGVar14.IsVibration;
                                    if (bVar3)
                                    {
                                        pGVar14 = GameInfo.Instance;
                                        bVar3 = pGVar14.IsPlayingRepeatBattle();
                                        if (!(bVar3))
                                        {
                                            Handheld.Vibrate();
                                        }
                                    }
                                    return;
                                }
                                return;
                            }
                        }
                        this.SendGuildBattleGuildWarStone(nStageId, charUids, dieCharUids, nCearMissions, nRankMissions, nTurn, pLVar17);
                        pGVar14 = GameInfo.Instance;
                        if ((pGVar14) != (null))
                        {
                            bVar3 = pGVar14.IsVibration;
                            if (bVar3)
                            {
                                pGVar14 = GameInfo.Instance;
                                bVar3 = pGVar14.IsPlayingRepeatBattle();
                                if (!(bVar3))
                                {
                                    Handheld.Vibrate();
                                }
                            }
                            return;
                        }
                        return;
                    }
                    iVar44 = pGVar27[uVar41].mID;
                    pGVar14 = GameInfo.Instance;
                    local_388_1 = pGVar14.CurrentStage;
                    uVar41 = (uVar41) + (1);
                } while ((iVar44) != (local_388_1.mChapter_id));
                pGVar14 = GameInfo.Instance;
                pGVar29 = GameInfo.Instance;
                local_388_1 = pGVar29.CurrentStage;
                local_3d8 = pGVar14.GetStageInProgress(local_388_1.mID);
                if ((local_3d8.mRank) != (0))
                {
                    dieCharUids.Clear();
                }
                if ((this.BECLONGMKLB) != (false))
                {
                    pLVar24 = new();
                    nCearMissions = pLVar24;
                    pLVar24 = new();
                    nRankMissions = pLVar24;
                }
                pUVar30 = NetworkManager.Instance;
                iVar13 = nStageId;
                pLVar24 = nCearMissions;
                pLVar42 = nRankMissions;
                pLVar43 = charUids;
                NPJNCPOIJDH = dieCharUids;
                iVar12 = nTurn;
                this_14 = new HttpData_CronusDungeonEnd(iVar13, pLVar24, pLVar42, pLVar43, NPJNCPOIJDH, iVar5, iVar12, pLVar17);
                this_15 = this.ReceiveResult_CronusDungeon;
            LAB_01820f20:
                break;
            case GameDefine.ESTAGE_TYPE.WORLD_BOSS:
                pLVar24 = new();
                pBVar19 = BattlePartyManager.Instance;
                pBVar25 = pBVar19.GetUserParty();
                iVar44 = 0;
                while (true)
                {
                    iVar5 = pBVar25.GetMemberCount(true, true);
                    if ((iVar5) <= (iVar44))
                    {
                        break;
                    }
                    pBVar20 = pBVar25.GetMemberByIndex(iVar44, true, true);
                    iVar5 = pBVar20.GetServerUID();
                    bVar3 = pLVar24.Contains(iVar5);
                    if (!(bVar3))
                    {
                        bVar3 = pBVar20.IsFriend();
                        if (!(bVar3))
                        {
                            iVar5 = pBVar20.GetServerUID();
                            pLVar24.Add(iVar5);
                        }
                    }
                    iVar44 = (iVar44) + (1);
                }
                pBVar26 = BattleRule.Instance;
                iVar5 = pBVar26.GetUserCurrentSpendTurnCount();
                pUVar30 = NetworkManager.Instance;
                pGVar14 = GameInfo.Instance;
                local_388_1 = pGVar14.CurrentStage;
                WorldBossManager pAVar32_1 = WorldBossManager.Instance;
                pSVar36 = pAVar32_1.mDungeon_unique_key;
                pBVar19 = BattlePartyManager.Instance;
                iVar13 = pBVar19.GetGuildBossAccrueDamage();
                this_14 = new HttpData_EndWorldBoss(local_388_1.mID, pSVar36, pLVar24, iVar5, iVar13, pLVar17);
                bVar3 = true;
                pUVar30.SendPacket(this_14, (KPKFOPLHEJN) =>
                {
                    UIManager this_00;
                    UI_Result_WorldBoss this_01;
                    UserInfo this_02;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_WorldBoss) as UI_Result_WorldBoss;
                    this_01.Init(KPKFOPLHEJN);
                    this_02 = UserInfo.Instance;
                    if ((this_02) != (null))
                    {
                        this_02.AddDungeonEnterLimit(KPKFOPLHEJN);
                        return;
                    }
                }, bVar3);
                pGVar14 = GameInfo.Instance;
                if ((pGVar14) != (null))
                {
                    bVar3 = pGVar14.IsVibration;
                    if (bVar3)
                    {
                        pGVar14 = GameInfo.Instance;
                        bVar3 = pGVar14.IsPlayingRepeatBattle();
                        if (!(bVar3))
                        {
                            Handheld.Vibrate();
                        }
                    }
                    return;
                }
                return;
            case GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK:
                pLVar24 = new();
                pBVar19 = BattlePartyManager.Instance;
                pBVar25 = pBVar19.GetUserParty();
                iVar44 = 0;
                while (true)
                {
                    iVar5 = pBVar25.GetMemberCount(true, true);
                    if ((iVar5) <= (iVar44))
                    {
                        break;
                    }
                    pBVar20 = pBVar25.GetMemberByIndex(iVar44, true, true);
                    iVar5 = pBVar20.GetServerUID();
                    bVar3 = pLVar24.Contains(iVar5);
                    if (!(bVar3))
                    {
                        bVar3 = pBVar20.IsFriend();
                        if (!(bVar3))
                        {
                            iVar5 = pBVar20.GetServerUID();
                            pLVar24.Add(iVar5);
                        }
                    }
                    iVar44 = (iVar44) + (1);
                }
                pBVar26 = BattleRule.Instance;
                iVar5 = pBVar26.GetUserCurrentSpendTurnCount();
                pUVar30 = NetworkManager.Instance;
                this_07 = WorldBossAttackManager.Instance;
                var local_3d8_2 = this_07.mWorldBossAttackSeasonObj;
                iVar13 = local_3d8_2.mSeason;
                pGVar14 = GameInfo.Instance;
                local_388_1 = pGVar14.CurrentStage;
                var pAVar32_2 = WorldBossAttackManager.Instance;
                pSVar36 = pAVar32_2.mDungeon_unique_key;
                pBVar19 = BattlePartyManager.Instance;
                iVar12 = pBVar19.GetGuildBossAccrueDamage();
                pAVar32_2 = WorldBossAttackManager.Instance;
                var FLMGGMCJHHP = pAVar32_2.mTurnDamage;
                this_14 = new HttpData_EndWorldBossAttack(iVar13, local_388_1.mID, pSVar36, pLVar24, iVar5, iVar12, FLMGGMCJHHP, pLVar17);
                bVar3 = true;
                pUVar30.SendPacket(this_14, (KPKFOPLHEJN) =>
                {
                    UIManager this_00;
                    UI_Result_WorldBoss this_01;
                    WorldBossAttackManager pWVar2;
                    List<object> KPKFOPLHEJN_00;
                    Dictionary<string, object> KPKFOPLHEJN_01;
                    UserInfo this_02;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_WorldBoss) as UI_Result_WorldBoss;
                    this_01.Init(KPKFOPLHEJN);
                    pWVar2 = WorldBossAttackManager.Instance;
                    KPKFOPLHEJN_00 = KPKFOPLHEJN["ban_info_list"] as List<object>;
                    pWVar2.SetBanCharIDList(KPKFOPLHEJN_00);
                    pWVar2 = WorldBossAttackManager.Instance;
                    KPKFOPLHEJN_01 = KPKFOPLHEJN["goods_buy_info"] as Dictionary<string, object>;
                    pWVar2.SetWorldBossAttackGoodsBuyInfoObj(KPKFOPLHEJN_01);
                    this_02 = UserInfo.Instance;
                    if ((this_02) != (null))
                    {
                        this_02.AddDungeonEnterLimit(KPKFOPLHEJN);
                        return;
                    }
                }, bVar3);
                pGVar14 = GameInfo.Instance;
                if ((pGVar14) != (null))
                {
                    bVar3 = pGVar14.IsVibration;
                    if (bVar3)
                    {
                        pGVar14 = GameInfo.Instance;
                        bVar3 = pGVar14.IsPlayingRepeatBattle();
                        if (!(bVar3))
                        {
                            Handheld.Vibrate();
                        }
                    }
                    return;
                }
                return;
        }
        bVar3 = false;
        pUVar30.SendPacket(this_14, this_15, bVar3);
        pGVar14 = GameInfo.Instance;
        if ((pGVar14) != (null))
        {
            bVar3 = pGVar14.IsVibration;
            if (bVar3)
            {
                pGVar14 = GameInfo.Instance;
                bVar3 = pGVar14.IsPlayingRepeatBattle();
                if (!(bVar3))
                {
                    Handheld.Vibrate();
                }
            }
            return;
        }
        return;
    }

    public IEnumerator CheckTutorialOpenningBattle()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UPSceneManager this_00;
        WaitForSeconds this_01;

        while (true)
        {
            if (((DKPPOLODFOJ) - (1U)) < (2))
            {
                DKPPOLODFOJ = -(1);
                bVar1 = Flag.IsEndedOpenningBattle;
                if (!(bVar1))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
                Flag.IsSkipPrequelBattle = false;
                this_00 = UPSceneManager.Instance;
                this_00.BeginFade(() =>
                {
                    ToMove.Excute(Goto.Type.StageReady, false, 111, 0);
                    return;
                }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_01 = new(1.0f);
                HNDLHAEMIJF = this_01;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }

    }

    public void ShowSuddenDeath()
    {
        this.PMLCNDOBEOO.Show();
        return;
    }

    public bool GetActive_RepeatBattle()
    {
        bool bVar1;
        GameObject this_00;
        this_00 = this.FFHHALMAMLF.gameObject;
        bVar1 = this_00.activeSelf;
        return bVar1;
    }

    public void TurnOff_RepeatBattle()
    {
        this.FFHHALMAMLF.TurnOff();
        this.FFHHALMAMLF.TurnOffCronousSeriesBattle();
        this.FFHHALMAMLF.TurnOffPvpSeriesBattle();
        return;
    }

    public void ShowIsAuto(bool ONABENKMFJP)
    {
        this.DMHFHKMLIFE.Show(ONABENKMFJP);
        return;
    }

    public void ShowPlayerInfo(BattlePawn AJJEPFPPHON)
    {
        int MKNMIOGMMGI;
        GameObject pGVar1;
        UI_Battle_PlayerInfo this_00;

        if ((this.NLBGHJDMEHL) == (false))
        {
            return;
        }
        pGVar1 = this.JGCNNLIODOA.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.AKOPDKPLLNL.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this_00 = this.AKOPDKPLLNL;
        MKNMIOGMMGI = AJJEPFPPHON.GetUID();
        this_00.SetData(MKNMIOGMMGI);
        return;
    }

    public void ShowEnemyInfo(BattlePawn AJJEPFPPHON)
    {
        int MKNMIOGMMGI;
        GameObject pGVar1;
        UPTutorialManager this_00;
        UI_Battle_EnemyInfo this_01;

        if ((this.NLBGHJDMEHL) == (false))
        {
            return;
        }
        pGVar1 = this.AKOPDKPLLNL.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.JGCNNLIODOA.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this_01 = this.JGCNNLIODOA;
        MKNMIOGMMGI = AJJEPFPPHON.GetUID();
        this_01.SetData(MKNMIOGMMGI);
        this_00 = UPTutorialManager.Instance;
        this_00.ShowSkipButtonPrequel(false);
        return;
    }

    public bool IsNexusDie(BattleParty GPHGFFEOMMD)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        int iVar3;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn pBVar4;
        BattlePawnStatus this_02;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetAllRoundAllPawnList(true);
        index = 0;
        do
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return false;
            }
            pBVar4 = this_01[index];
            bVar1 = pBVar4.IsNexus();
            if (bVar1)
            {
                pBVar4 = this_01[index];
                GVar2 = pBVar4.GetPartyType();
                if (GVar2 == (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                {
                    pBVar4 = this_01[index];
                    this_02 = pBVar4.GetStatus();
                    iVar3 = this_02.GetHPValue_Current();
                    if ((iVar3) < (1))
                    {
                        return true;
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void ReceiveResult_CronusDungeon(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        EBATTLE_RESULT_TYPE GVar3;
        TableManager this_01;
        GameInfo pGVar5;
        Dictionary<string, object> pDVar6;
        object pUVar8;
        UserInfo this_02;
        Dictionary<string, object> ppDVar10;
        CronustowerStr GStack_178;
        StageStr GStack_148;

        var mIWhisper = GDCDAPAAKAG;
        ppDVar10 = mIWhisper;
        var mIUiTabType = this;
        GVar3 = this.GetResult(GDCDAPAAKAG);
        //this_00.m_CachedPtr = GVar3;
        if ((GVar3) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            this.DoFade(() =>
            {
                UIManager this_00;
                UI_Result_Cronous this_01;

                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Cronous) as UI_Result_Cronous;
                    if ((this_01) != (null))
                    {
                        this_01.Init();
                        this_01.Show(GVar3, GDCDAPAAKAG);
                        this.CheckPlatformSocial();
                        return;
                    }
                }
            });
            this_01 = TableManager.Instance;
            pGVar5 = GameInfo.Instance;
            GStack_148 = pGVar5.CurrentStage;
            GStack_178 = this_01.GetCronustowerInfo(GStack_148.mID);
            if ((GStack_178.mIsHidden) == (0))
            {
                bVar2 = ppDVar10.ContainsKey("dungeon_stage_info");
                if (bVar2)
                {
                    pGVar5 = GameInfo.Instance;
                    pDVar6 = ppDVar10["dungeon_stage_info"] as Dictionary<string, object>;
                    pGVar5.UpdateClearedStage(pDVar6);
                }
            }
        }
        else
        {
            this.DoFade(() =>
            {
                UIManager this_00;
                UI_Result_Cronous this_01;

                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Cronous) as UI_Result_Cronous;
                    if ((this_01) != (null))
                    {
                        this_01.Init();
                        this_01.Show(GVar3, GDCDAPAAKAG);
                        return;
                    }
                }
            });
        }
        bVar2 = ppDVar10.ContainsKey("cronus_record");
        if (bVar2)
        {
            pUVar8 = ppDVar10["cronus_record"];
            if ((pUVar8) != (null))
            {
                pGVar5 = GameInfo.Instance;
                pDVar6 = ppDVar10["cronus_record"] as Dictionary<string, object>;
                pGVar5.SetCronusRecordData(pDVar6);
            }
        }
        bVar2 = ppDVar10.ContainsKey("cronus_hidden_stage");
        if (!(bVar2))
        {
            this_02 = UserInfo.Instance;
            if ((this_02) != (null))
            {
                this_02.SetGmsHotTimeEvent(ppDVar10);
                return;
            }
            return;
        }
        pUVar8 = ppDVar10["cronus_hidden_stage"];
        if ((pUVar8) == (null))
        {
            this_02 = UserInfo.Instance;
            if ((this_02) != (null))
            {
                this_02.SetGmsHotTimeEvent(ppDVar10);
                return;
            }
            return;
        }
        pGVar5 = GameInfo.Instance;
        pDVar6 = ppDVar10["cronus_hidden_stage"] as Dictionary<string, object>;
        pGVar5.SetCronusHiddenStage(pDVar6);
        this_02 = UserInfo.Instance;
        if ((this_02) != (null))
        {
            this_02.SetGmsHotTimeEvent(ppDVar10);
            return;
        }
        return;
    }

    public void CheckPlatformSocial()
    {
        bool bVar1;
        RuntimePlatform RVar2;
        int iVar3;
        GameInfo pGVar4;
        GameInfo this_00;
        bool uVar7;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (!(bVar1))
        {
            return;
        }
        bVar1 = Flag.IsOpenning;
        if (bVar1)
        {
            return;
        }
        pGVar4 = GameInfo.Instance;
        var auStack_3c8 = pGVar4.CurrentStage;
        if ((auStack_3c8.mChapter_id) == (0xb4))
        {
            pGVar4 = GameInfo.Instance;
            auStack_3c8 = pGVar4.CurrentStage;
            if ((auStack_3c8.mStage_button) == (10))
            {
                Achievement.Clear(4);
            }
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            auStack_3c8 = pGVar4.CurrentStage;
            if ((auStack_3c8.mChapter_id) == (0xb5))
            {
                pGVar4 = GameInfo.Instance;
                auStack_3c8 = pGVar4.CurrentStage;
                if ((auStack_3c8.mStage_button) == (10))
                {
                    Achievement.Clear(4);
                }
            }
        }
        pGVar4 = GameInfo.Instance;
        auStack_3c8 = pGVar4.CurrentStage;
        if ((auStack_3c8.mID) == (0x77))
        {
            Achievement.Clear(0xb);
        }
        pGVar4 = GameInfo.Instance;
        auStack_3c8 = pGVar4.CurrentStage;
        if ((auStack_3c8.mID) == (0xbd))
        {
            Achievement.Clear(0x11);
        }
        pGVar4 = GameInfo.Instance;
        auStack_3c8 = pGVar4.CurrentStage;
        if ((auStack_3c8.mID) == (0x185))
        {
            Achievement.Clear(0x1d);
        }
        pGVar4 = GameInfo.Instance;
        auStack_3c8 = pGVar4.CurrentStage;
        if ((auStack_3c8.mID) == (0xfaa))
        {
            Achievement.Clear(0x13);
        }
        pGVar4 = GameInfo.Instance;
        auStack_3c8 = pGVar4.CurrentStage;
        if ((auStack_3c8.mID) == (0x1392))
        {
            Achievement.Clear(0x14);
        }
        RVar2 = Application.platform;
        if ((RVar2) == (RuntimePlatform.IPhonePlayer))
        {
            pGVar4 = GameInfo.Instance;
            var pLVar9 = pGVar4.GetClearedStageRankList();
            iVar3 = pLVar9.Count;
            iVar3 = Mathf.FloorToInt(((iVar3) / (40.0f)) * (100.0f));
            Achievement.Increment(0x18, iVar3);
        }
        else if (RVar2 == RuntimePlatform.Android)
        {
            iVar3 = 1;
            Achievement.Increment(0x18, iVar3);
        }
        pGVar4 = GameInfo.Instance;
        var auStack_3c8_1 = pGVar4.CurrentChapter;
        if ((auStack_3c8_1.mType) == ChapterType.NormalBattle)
        {
            RVar2 = Application.platform;
            if ((RVar2) == (RuntimePlatform.IPhonePlayer))
            {
                pGVar4 = GameInfo.Instance;
                var pLVar9 = pGVar4.GetClearedStageRankList();
                pLVar9 = pLVar9.FindAll((EFJNFCBLEFK) => EFJNFCBLEFK == BattleRank.S);
                iVar3 = pLVar9.Count;
                iVar3 = Mathf.FloorToInt(((iVar3) / (40.0f)) * (100.0f));
                Achievement.Increment(0x10, iVar3);
            }
            else
            {
                if ((RVar2) == (RuntimePlatform.Android))
                {
                    pGVar4 = GameInfo.Instance;
                    this_00 = GameInfo.Instance;
                    auStack_3c8 = this_00.CurrentStage;
                    var auStack_400 = pGVar4.GetStageInProgress(auStack_3c8.mID);
                    var pSStack_2d0 = auStack_400;
                    uVar7 = pSStack_2d0.mRank.Equals(BattleRank.S);
                    if (uVar7)
                    {
                        iVar3 = 1;
                        Achievement.Increment(0x10, iVar3);
                    }
                }   
            }
        }
        pGVar4 = GameInfo.Instance;
        var auStack_3c8_2 = pGVar4.GetStageInProgress(0xfd2);
        var auStack_90 = auStack_3c8_2;
        pGVar4 = GameInfo.Instance;
        var auStack_400_1 = pGVar4.GetStageInProgress(0x1036);
        var auStack_d0 = auStack_400_1;
        pGVar4 = GameInfo.Instance;
        var uStack_438 = pGVar4.GetStageInProgress(0x109a);
        var auStack_110 = uStack_438;
        pGVar4 = GameInfo.Instance;
        var auStack_470 = pGVar4.GetStageInProgress(0x10fe);
        var auStack_150 = auStack_470;
        pGVar4 = GameInfo.Instance;
        var auStack_4a8 = pGVar4.GetStageInProgress(0x1162);
        var auStack_190 = auStack_4a8;
        pGVar4 = GameInfo.Instance;
        var auStack_4e0 = pGVar4.GetStageInProgress(0x11c6);
        var auStack_1d0 = auStack_4e0;
        if (Inlined.FUN_01a269d0(auStack_90) && Inlined.FUN_01a269d0(auStack_d0) && Inlined.FUN_01a269d0(auStack_110) && Inlined.FUN_01a269d0(auStack_150) &&
            Inlined.FUN_01a269d0(auStack_190) && Inlined.FUN_01a269d0(auStack_1d0) && auStack_90.mRank != BattleRank.None && auStack_d0.mRank != BattleRank.None
            && auStack_110.mRank != BattleRank.None && auStack_150.mRank != BattleRank.None && auStack_190.mRank != BattleRank.None && auStack_1d0.mRank != BattleRank.None)
        {
            Achievement.Clear(0x1a);
        }
        pGVar4 = GameInfo.Instance;
        if ((pGVar4) != (null))
        {
            var auStack_3c8_3 = pGVar4.GetStageInProgress(0x13ec);
            var auStack_210 = auStack_3c8_3;
            pGVar4 = GameInfo.Instance;
            var auStack_400 = pGVar4.GetStageInProgress(0x1450);
            var auStack_250 = auStack_400;
            pGVar4 = GameInfo.Instance;
            if ((pGVar4) != (null))
            {
                uStack_438 = pGVar4.GetStageInProgress(0x14b4);
                var auStack_290 = uStack_438;
                if (Inlined.FUN_01a269d0(auStack_210) && Inlined.FUN_01a269d0(auStack_250) && Inlined.FUN_01a269d0(auStack_290))
                {
                    Achievement.Clear(0x1b);
                }
                return;
            }
        }
    }

    public void ReceiveResult_Dungeon(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        EBATTLE_RESULT_TYPE GVar4;
        MainType OMFLOJFMKNO;
        UserInfo pUVar6;
        GameInfo pGVar7;
        Action this_00;
        Dictionary<string, object> HHHAAPFAKPI;
        Dictionary<string, object> pDVar12;
        Dictionary<string, object> ppDVar13;

        var receiveData = GDCDAPAAKAG;
        ppDVar13 = receiveData;
        pUVar6 = UserInfo.Instance;
        pUVar6.AddDungeonEnterLimit(ppDVar13);
        pUVar6 = UserInfo.Instance;
        pUVar6.SetCollectionStoryRewardCount(ppDVar13);
        pUVar6 = UserInfo.Instance;
        pUVar6.SetGmsHotTimeEvent(ppDVar13);
        pUVar6 = UserInfo.Instance;
        pUVar6.SetUserBoosterObj(ppDVar13);
        pGVar7 = GameInfo.Instance;
        GVar3 = pGVar7.GetStageType();
        if (GVar3 == ESTAGE_TYPE.STORY_STAGE)
        {
            GVar4 = this.GetResult(receiveData);
            //pUVar8.m_CachedPtr = GVar4;
            if ((GVar4) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
            {
                this_00 = () => ReceiveResult_Dungeon_b__0(receiveData, GVar4);
                OMFLOJFMKNO = Story.Enum.MainType.GameLeave;
            }
            else
            {
                this_00 = () => ReceiveResult_Dungeon_b__1(receiveData, GVar4);
                OMFLOJFMKNO = Story.Enum.MainType.GameLeave_Small;
            }
            Story.Manager.Check(OMFLOJFMKNO, this_00);
            return;
        }
        pGVar7 = GameInfo.Instance;
        GVar3 = pGVar7.GetStageType();
        if (GVar3 == ESTAGE_TYPE.RIVAL)
        {
            GVar4 = this.GetResult(receiveData);
            //pUVar8.m_CachedPtr = GVar4;
            if ((GVar4) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
            {
                this_00 = () => ReceiveResult_Dungeon_b__0(receiveData, GVar4);
                OMFLOJFMKNO = Story.Enum.MainType.GameLeave;
            }
            else
            {
                this_00 = () => ReceiveResult_Dungeon_b__1(receiveData, GVar4);
                OMFLOJFMKNO = Story.Enum.MainType.GameLeave_Small;
            }
            Story.Manager.Check(OMFLOJFMKNO, this_00);
            return;
        }
        pGVar7 = GameInfo.Instance;
        GVar3 = pGVar7.GetStageType();
        if (GVar3 == ESTAGE_TYPE.WEEK)
        {
            GVar4 = this.GetResult(receiveData);
            //pUVar8.m_CachedPtr = GVar4;
            if ((GVar4) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
            {
                this_00 = () => ReceiveResult_Dungeon_b__0(receiveData, GVar4);
                OMFLOJFMKNO = Story.Enum.MainType.GameLeave;
            }
            else
            {
                this_00 = () => ReceiveResult_Dungeon_b__1(receiveData, GVar4);
                OMFLOJFMKNO = Story.Enum.MainType.GameLeave_Small;
            }
            Story.Manager.Check(OMFLOJFMKNO, this_00);
            return;
        }
        GVar4 = this.GetResult(receiveData);
        //pUVar8.m_CachedPtr = GVar4;
        if ((GVar4) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            this.DoFade(() =>
            {
                UIManager this_00;
                UI_Result_Challenge this_01;

                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Challenge) as UI_Result_Challenge;
                    if ((this_01) != (null))
                    {
                        this_01.Init();
                        this_01.Show(GVar4, receiveData);
                        return;
                    }
                }
            });
            return;
        }
        this.DoFade(() =>
        {
            UIManager this_00;
            UI_Result_Challenge this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Challenge) as UI_Result_Challenge;
            if ((this_01) != (null))
            {
                this_01.Init();
                this_01.Show(GVar4, receiveData);
                this.CheckMarketTrackingEvent();
                this.CheckPlatformSocial();
                return;
            }
        });
        pDVar12 = receiveData;
        bVar2 = pDVar12.ContainsKey("dungeon_stage_info");
        if (!(bVar2))
        {
            return;
        }
        pGVar7 = GameInfo.Instance;
        pDVar12 = receiveData;
        HHHAAPFAKPI = pDVar12["dungeon_stage_info"] as Dictionary<string, object>;
        pGVar7.UpdateClearedStage(HHHAAPFAKPI);
        return;
    }

    private void ReceiveResult_Dungeon_b__1(Dictionary<string, object> receiveData, EBATTLE_RESULT_TYPE eResult)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        GameInfo pGVar2;

        pGVar2 = GameInfo.Instance;
        GVar1 = pGVar2.GetStageType();
        if (GVar1 == ESTAGE_TYPE.STORY_STAGE)
        {
            this.DoFade(() =>
            {
                EBATTLE_RESULT_TYPE ABGAJNCDLLL;
                GameInfo this_00;
                GameInfo this_01;
                UIManager this_02;
                UI_Result_Story this_03;
                DungeonStageObj GStack_180;
                StageStr GStack_148;

                this_00 = GameInfo.Instance;
                this_01 = GameInfo.Instance;
                GStack_148 = this_01.CurrentStage;
                GStack_180 = this_00.GetStageInProgress(GStack_148.mID);
                this_02 = UIManager.Instance;
                if ((this_02) != (null))
                {
                    this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Result_Story) as UI_Result_Story;
                    if ((this_03) != (null))
                    {
                        this_03.Init();
                        ABGAJNCDLLL = this.GetResult(receiveData);
                        this_03.Show(ABGAJNCDLLL, receiveData, (this.BECLONGMKLB) != (false), (GStack_180.mRank) != BattleRank.S);
                        return;
                    }
                }
            });
            return;
        }
        else
        {
            pGVar2 = GameInfo.Instance;
            GVar1 = pGVar2.GetStageType();
            if (GVar1 == ESTAGE_TYPE.RIVAL)
            {
                this.DoFade(() =>
                {
                    UIManager this_00;
                    UI_Result_Rival this_01;

                    this_00 = UIManager.Instance;
                    if ((this_00) != (null))
                    {
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Rival) as UI_Result_Rival;
                        this_01.Init();
                        this_01.Show(eResult, receiveData);
                        return;
                    }
                });
                return;
            }
            else
            {
                pGVar2 = GameInfo.Instance;
                GVar1 = pGVar2.GetStageType();
                if (GVar1 != ESTAGE_TYPE.WEEK)
                {
                    return;
                }
                this.DoFade(() =>
                {
                    EBATTLE_RESULT_TYPE ABGAJNCDLLL;
                    GameInfo this_00;
                    GameInfo this_01;
                    UIManager this_02;
                    UI_Result_Story this_03;
                    DungeonStageObj GStack_180;
                    StageStr GStack_148;

                    this_00 = GameInfo.Instance;
                    this_01 = GameInfo.Instance;
                    GStack_148 = this_01.CurrentStage;
                    GStack_180 = this_00.GetStageInProgress(GStack_148.mID);
                    this_02 = UIManager.Instance;
                    if ((this_02) != (null))
                    {
                        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Result_Story) as UI_Result_Story;
                        if ((this_03) != (null))
                        {
                            this_03.Init();
                            ABGAJNCDLLL = this.GetResult(receiveData);
                            this_03.Show(ABGAJNCDLLL, receiveData, (this.BECLONGMKLB) != (false), (GStack_180.mRank) != BattleRank.S);
                            return;
                        }
                    }
                });
                return;
            }
        }
    }

    private void ReceiveResult_Dungeon_b__0(Dictionary<string, object> receiveData, EBATTLE_RESULT_TYPE eResult)
    {
        Story.Manager.Check(Story.Enum.MainType.GameLeave_Dialogue, () =>
        {
            Story.Manager.Check(Story.Enum.MainType.GameLeave_Movie, () =>
            {
                bool bVar2;
                GameDefine.ESTAGE_TYPE GVar3;
                GameInfo pGVar4;
                GameInfo this_01;
                Dictionary<string, object> HHHAAPFAKPI;
                Dictionary<string, object> pDVar6;
                DungeonStageObj GStack_180;
                StageStr GStack_148;

                pGVar4 = GameInfo.Instance;
                this_01 = GameInfo.Instance;
                GStack_148 = this_01.CurrentStage;
                GStack_180 = pGVar4.GetStageInProgress(GStack_148.mID);
                pDVar6 = receiveData;
                bVar2 = pDVar6.ContainsKey("dungeon_stage_info");
                if (bVar2)
                {
                    pGVar4 = GameInfo.Instance;
                    pDVar6 = receiveData;
                    HHHAAPFAKPI = pDVar6["dungeon_stage_info"] as Dictionary<string, object>;
                    pGVar4.UpdateClearedStage(HHHAAPFAKPI);
                }
                pGVar4 = GameInfo.Instance;
                GVar3 = pGVar4.GetStageType();
                if (GVar3 == ESTAGE_TYPE.STORY_STAGE)
                {
                    // binds '(GStack_180.mRank) != (3)'
                    this.DoFade(() =>
                    {
                        UPTutorialManager this_00;
                        UIManager this_01;
                        UI_Result_Story this_02;

                        this_00 = UPTutorialManager.Instance;
                        this_00.Skip();
                        this_01 = UIManager.Instance;
                        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Result_Story) as UI_Result_Story;
                        this_02.Init();
                        this_02.Show(eResult, receiveData, (BECLONGMKLB) != (false), (GStack_180.mRank) != BattleRank.S);
                        this.CheckPlatformSocial();
                        this.CheckMarketTrackingEvent();
                        return;
                    });
                    return;
                }
                else
                {
                    pGVar4 = GameInfo.Instance;
                    GVar3 = pGVar4.GetStageType();
                    if (GVar3 == ESTAGE_TYPE.RIVAL)
                    {
                        // binds '(GStack_180.mRank) != (3)'
                        this.DoFade(() =>
                        {
                            UIManager this_00;
                            UI_Result_Rival this_01;

                            this_00 = UIManager.Instance;
                            if ((this_00) != (null))
                            {
                                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Rival) as UI_Result_Rival;
                                this_01.Init();
                                this_01.Show(eResult, receiveData);
                                return;
                            }
                        });
                        return;
                    }
                    pGVar4 = GameInfo.Instance;
                    GVar3 = pGVar4.GetStageType();
                    if (GVar3 != ESTAGE_TYPE.WEEK)
                    {
                        return;
                    }
                    // binds '(GStack_180.mRank) != (3)'
                    this.DoFade(() =>
                    {
                        UPTutorialManager this_00;
                        UIManager this_01;
                        UI_Result_Story this_02;

                        this_00 = UPTutorialManager.Instance;
                        this_00.Skip();
                        this_01 = UIManager.Instance;
                        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Result_Story) as UI_Result_Story;
                        this_02.Init();
                        this_02.Show(eResult, receiveData, (BECLONGMKLB) != (false), (GStack_180.mRank) != BattleRank.S);
                        this.CheckPlatformSocial();
                        this.CheckMarketTrackingEvent();
                        return;
                    });
                    return;
                }
            });
            return;
        });
        return;
    }

    public void ReceiveResult_EventDungeon(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        EBATTLE_RESULT_TYPE GVar3;
        GameInfo this_01;
        Dictionary<string, object> HHHAAPFAKPI;
        UserInfo pUVar6;
        Dictionary<string, object> ppDVar8;

        ppDVar8 = GDCDAPAAKAG;
        GVar3 = this.GetResult(GDCDAPAAKAG);
        if ((GVar3) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            this.DoFade(() =>
            {
                UIManager this_00;
                UI_Result_Cronous this_01;

                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Cronous) as UI_Result_Cronous;
                    if ((this_01) != (null))
                    {
                        this_01.Init();
                        this_01.Show(GVar3, GDCDAPAAKAG);
                        return;
                    }
                }
            });
            pUVar6 = UserInfo.Instance;
            pUVar6.AddDungeonEnterLimit(ppDVar8);
            pUVar6 = UserInfo.Instance;
            if ((pUVar6) != (null))
            {
                pUVar6.SetGmsHotTimeEvent(ppDVar8);
                return;
            }
            return;
        }
        this.DoFade(() =>
        {
            UIManager this_00;
            UI_Result_Cronous this_01;

            this_00 = UIManager.Instance;
            if ((this_00) != (null))
            {
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Cronous) as UI_Result_Cronous;
                if ((this_01) != (null))
                {
                    this_01.Init();
                    this_01.Show(GVar3, GDCDAPAAKAG);
                    this.CheckPlatformSocial();
                    return;
                }
            }
        });
        bVar2 = ppDVar8.ContainsKey("dungeon_stage_info");
        if (!(bVar2))
        {
            pUVar6 = UserInfo.Instance;
            pUVar6.AddDungeonEnterLimit(ppDVar8);
            pUVar6 = UserInfo.Instance;
            if ((pUVar6) != (null))
            {
                pUVar6.SetGmsHotTimeEvent(ppDVar8);
                return;
            }
            return;
        }
        this_01 = GameInfo.Instance;
        HHHAAPFAKPI = ppDVar8["dungeon_stage_info"] as Dictionary<string, object>;
        this_01.UpdateClearedStage(HHHAAPFAKPI);
        pUVar6 = UserInfo.Instance;
        pUVar6.AddDungeonEnterLimit(ppDVar8);
        pUVar6 = UserInfo.Instance;
        if ((pUVar6) != (null))
        {
            pUVar6.SetGmsHotTimeEvent(ppDVar8);
            return;
        }
    }

    public void DoFade(Action IJNLAECMHFK)
    {
        UPSceneManager this_01;

        this_01 = UPSceneManager.Instance;
        this_01.BeginFade(() =>
        {
            IJNLAECMHFK.Invoke();
            UPSceneManager.Instance.EndFade(null, 0.5f);
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public GameDefine.EBATTLE_RESULT_TYPE GetResult(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        object value;
        EBATTLE_RESULT_TYPE GVar3;

        if ((GDCDAPAAKAG) != (null))
        {
            bVar1 = GDCDAPAAKAG.ContainsKey("dungeon_clear_rank");
            if (bVar1)
            {
                value = GDCDAPAAKAG["dungeon_clear_rank"];
                iVar2 = Convert.ToInt32(value);
                GVar3 = GameDefine.EBATTLE_RESULT_TYPE.SUCCESS;
                if ((iVar2 - 1 < 0) || (iVar2 > 3))
                {
                    GVar3 = GameDefine.EBATTLE_RESULT_TYPE.FAIL;
                }
            }
            else
            {
                GVar3 = GameDefine.EBATTLE_RESULT_TYPE.FAIL;
            }
            return GVar3;
        }
        return EBATTLE_RESULT_TYPE.NONE;
    }

    public void ReceiveResult_PVP_Normal(Dictionary<string, object> GDCDAPAAKAG)
    {
        this.DoFade(() =>
        {
            EBATTLE_RESULT_TYPE ABGAJNCDLLL;
            UIManager this_00;
            UI_Result_PVP this_01;
            BattleRule this_02;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_PVP) as UI_Result_PVP;
            if ((this_01) != (null))
            {
                this_01.Init();
                this_02 = BattleRule.Instance;
                if ((this_02) != (null))
                {
                    ABGAJNCDLLL = this_02.GetBattleResultTypeEnum();
                    this_01.Show(ABGAJNCDLLL, GDCDAPAAKAG, null);
                    return;
                }
            }
        });
        return;
    }

    public void ReceiveResult_PVP_Revenge(Dictionary<string, object> GDCDAPAAKAG)
    {
        this.DoFade(() =>
        {
            EBATTLE_RESULT_TYPE ABGAJNCDLLL;
            UIManager this_00;
            UI_Result_PVP this_01;
            BattleRule this_02;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_PVP) as UI_Result_PVP;
            if ((this_01) != (null))
            {
                this_01.Init();
                this_02 = BattleRule.Instance;
                if ((this_02) != (null))
                {
                    ABGAJNCDLLL = this_02.GetBattleResultTypeEnum();
                    this_01.Show(ABGAJNCDLLL, GDCDAPAAKAG, null);
                    return;
                }
            }
        });
        return;
    }

    public void SendGuildBattleGod(int JDBNKMAIGHI, List<int> BMEPFAGEOKB, List<int> BMLIGGIBEKD, List<int> GBABMBHMKAH, List<int> BDCLLLKCKPE, int NDNFJPIDPDO, List<Deck_Info> BNBJGDKKEMK)
    {
        bool AMKKFDMIOKK;
        int LLEANCNNGCL;
        GuildWarManager pAVar2;
        UIManager this_00;
        UI_Result_Guild_Battle_God this_01;
        NetworkManager this_02;
        GuildWarManager this_03;
        BattlePartyManager this_04;
        HttpData_GuildBattleEnd this_05;
        GuildBattleStart GVar3;

        pAVar2 = GuildWarManager.Instance;
        if ((pAVar2.mPractice) != false)
        {
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Guild_Battle_God) as UI_Result_Guild_Battle_God;
            if ((this_01) != (null))
            {
                this_01.Init();
                this_01.ShowPractice(GameDefine.EBATTLE_RESULT_TYPE.SUCCESS);
                return;
            }
        }
        this_02 = NetworkManager.Instance;
        this_03 = GuildWarManager.Instance;
        GVar3 = this_03.GetGuildBattleStart();
        this_04 = BattlePartyManager.Instance;
        LLEANCNNGCL = this_04.GetGuildBossAccrueDamage();
        AMKKFDMIOKK = this.BECLONGMKLB;
        this_05 = new HttpData_GuildBattleEnd(1, JDBNKMAIGHI, BMEPFAGEOKB, BMLIGGIBEKD, GBABMBHMKAH, BDCLLLKCKPE, NDNFJPIDPDO, GVar3.mDungeonUniqueKey, LLEANCNNGCL, AMKKFDMIOKK, BNBJGDKKEMK);
        this_02.SendPacket<HttpData_GuildBattleEnd>(this_05, (GDCDAPAAKAG) =>
        {
            EBATTLE_RESULT_TYPE ABGAJNCDLLL;
            UIManager this_00;
            UI_Result_Guild_Battle_God this_01;
            GuildWarManager pGVar2;
            GameDefine.GuildBattleEnd GStack_d0;
            GameDefine.GuildBattleEnd GStack_88;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Guild_Battle_God) as UI_Result_Guild_Battle_God;
            if ((this_01) != (null))
            {
                this_01.Init();
                pGVar2 = GuildWarManager.Instance;
                if ((pGVar2) != (null))
                {
                    pGVar2.ParseGuildBattleEnd(GDCDAPAAKAG);
                    ABGAJNCDLLL = pGVar2.GetResult(GDCDAPAAKAG);
                    pGVar2 = GuildWarManager.Instance;
                    if ((pGVar2) != (null))
                    {
                        GStack_88 = pGVar2.GetGuildBattleEnd();
                        GStack_d0 = GStack_88;
                        this_01.Show(ABGAJNCDLLL, GStack_d0);
                        return;
                    }
                }
            }
        }, true);
        return;
    }

    public void SendGuildBattleGuildWarStone(int JDBNKMAIGHI, List<int> BMEPFAGEOKB, List<int> BMLIGGIBEKD, List<int> GBABMBHMKAH, List<int> BDCLLLKCKPE, int NDNFJPIDPDO, List<Deck_Info> BNBJGDKKEMK)
    {
        bool AMKKFDMIOKK;
        NetworkManager this_00;
        GuildWarManager this_01;
        HttpData_GuildBattleEnd this_02;
        GuildBattleStart GVar1;

        this_00 = NetworkManager.Instance;
        this_01 = GuildWarManager.Instance;
        GVar1 = this_01.GetGuildBattleStart();
        AMKKFDMIOKK = this.BECLONGMKLB;
        this_02 = new HttpData_GuildBattleEnd(0, JDBNKMAIGHI, BMEPFAGEOKB, BMLIGGIBEKD, GBABMBHMKAH, BDCLLLKCKPE, NDNFJPIDPDO, GVar1.mDungeonUniqueKey, 0, AMKKFDMIOKK, BNBJGDKKEMK);
        this_00.SendPacket<HttpData_GuildBattleEnd>(this_02, (GDCDAPAAKAG) =>
        {
            EBATTLE_RESULT_TYPE ABGAJNCDLLL;
            UIManager this_00;
            UI_Result_Guild_Battle_Stone this_01;
            GuildWarManager pGVar2;
            GameDefine.GuildBattleEnd GStack_d0;
            GameDefine.GuildBattleEnd GStack_88;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Guild_Battle_Stone) as UI_Result_Guild_Battle_Stone;
            if ((this_01) != (null))
            {
                this_01.Init();
                pGVar2 = GuildWarManager.Instance;
                if ((pGVar2) != (null))
                {
                    pGVar2.ParseGuildBattleEnd(GDCDAPAAKAG);
                    ABGAJNCDLLL = pGVar2.GetResult(GDCDAPAAKAG);
                    pGVar2 = GuildWarManager.Instance;
                    if ((pGVar2) != (null))
                    {
                        GStack_88 = pGVar2.GetGuildBattleEnd();
                        GStack_d0 = GStack_88;
                        this_01.Show(ABGAJNCDLLL, GStack_d0);
                        return;
                    }
                }
            }
        }, true);
        return;
    }

    public void SetActive_RepeatBattleBlock(bool HMJKFJGNEOP)
    {
        this.FFHHALMAMLF.SetBlock(HMJKFJGNEOP);
        return;
    }

    public void CheckMarketTrackingEvent()
    {
        bool bVar1;
        GameInfo pGVar2;
        bool uVar3;
        GameInfo pPVar4;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            var auStack_278 = pGVar2.GetStageInProgress(0x95);
            var auStack_80 = auStack_278;
            uVar3 = Inlined.FUN_01a269d0(auStack_80);
            if (uVar3 && ((auStack_80.mRank) != (0)))
            {
                MarketAnalytics.SendEvent(MarketAnalytics.Event.Forgotten_Open);
            }
            pGVar2 = GameInfo.Instance;
            auStack_278 = pGVar2.GetStageInProgress(0xfd2);
            auStack_80 = auStack_278;
            uVar3 = Inlined.FUN_01a269d0(auStack_80);
            if (uVar3 && ((auStack_80.mRank) != (0)))
            {
                MarketAnalytics.SendEvent(MarketAnalytics.Event.UnknownLand_5_Complete);
            }
            pGVar2 = GameInfo.Instance;
            auStack_278 = pGVar2.GetStageInProgress(0x1036);
            auStack_80 = auStack_278;
            uVar3 = Inlined.FUN_01a269d0(auStack_80);
            if (uVar3 && ((auStack_80.mRank) != (0)))
            {
                MarketAnalytics.SendEvent(MarketAnalytics.Event.UnknownLand_5_Complete);
            }
            pGVar2 = GameInfo.Instance;
            auStack_278 = pGVar2.GetStageInProgress(0x109a);
            auStack_80 = auStack_278;
            uVar3 = Inlined.FUN_01a269d0(auStack_80);
            if (uVar3 && ((auStack_80.mRank) != (0)))
            {
                MarketAnalytics.SendEvent(MarketAnalytics.Event.UnknownLand_5_Complete);
            }
            pGVar2 = GameInfo.Instance;
            auStack_278 = pGVar2.GetStageInProgress(0x10fe);
            auStack_80 = auStack_278;
            uVar3 = Inlined.FUN_01a269d0(auStack_80);
            if (uVar3 && ((auStack_80.mRank) != (0)))
            {
                MarketAnalytics.SendEvent(MarketAnalytics.Event.UnknownLand_5_Complete);
            }
            pGVar2 = GameInfo.Instance;
            auStack_278 = pGVar2.GetStageInProgress(0x1162);
            auStack_80 = auStack_278;
            uVar3 = Inlined.FUN_01a269d0(auStack_80);
            if (uVar3 && ((auStack_80.mRank) != (0)))
            {
                MarketAnalytics.SendEvent(MarketAnalytics.Event.UnknownLand_5_Complete);
            }
            pGVar2 = GameInfo.Instance;
            auStack_278 = pGVar2.GetStageInProgress(0x11c6);
            auStack_80 = auStack_278;
            uVar3 = Inlined.FUN_01a269d0(auStack_80);
            if (uVar3 && ((auStack_80.mRank) != (0)))
            {
                MarketAnalytics.SendEvent(MarketAnalytics.Event.UnknownLand_5_Complete);
            }
            pGVar2 = GameInfo.Instance;
            auStack_278 = pGVar2.GetStageInProgress(0xb3);
            auStack_80 = auStack_278;
            uVar3 = Inlined.FUN_01a269d0(auStack_80);
            if (uVar3 && ((auStack_80.mRank) != (0)))
            {
                MarketAnalytics.SendEvent(MarketAnalytics.Event.Chapter_7_Complete);
                pPVar4 = GameInfo.Instance;
                if ((pPVar4.mIsOpenAwakenDungeon) != (false))
                {
                    MarketAnalytics.SendEvent(MarketAnalytics.Event.All_Contents_Open);
                }
            }
        }
        return;
    }

    public void SetPanelDepth_RepeatBattle(int MPFFGBMJENO)
    {
        this.FFHHALMAMLF.SetDepth(MPFFGBMJENO);
        return;
    }

    public void SetActive_RepeatBattle(bool HMJKFJGNEOP)
    {
        GameObject this_00;
        this_00 = this.FFHHALMAMLF.gameObject;
        this_00.SetActive(HMJKFJGNEOP);
        return;
    }
}