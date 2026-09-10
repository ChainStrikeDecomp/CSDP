using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Combination_Result : MonoBehaviour
{
    public UI_Combination AIAFDKEOLHE;
    private UI_Summon_Result.CharInfoUI DPNMMMHCLOH;
    private GameDefine.CharacterObj FNFGNLGLPEC;
    private ViewPawn NIJLCLJGDBC;
    private UI_CommonRolling HJNNPIKBPHB;
    private UI_Char_InfoSkill[] IDBNGPNOMIO;
    private UIGrid IIOLLOEBJGH;
    private UI_Popup_Skill_Tooltip MBBMIOKPGNM;
    private WaitForSeconds ABCMJKIIJCN;
    private WaitForSeconds FMIIAJDMFPK;
    private bool PLCAAACILCN;

    public void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar4;
        TableManager this_00;
        string pSVar5;
        UISprite[] pUVar6;
        UISprite pUVar7;
        GameObject pGVar8;
        UI_CommonRolling pUVar9;
        UI_Char_InfoSkill[] pUVar10;
        UI_Char_InfoSkill pUVar12;
        List<EventDelegate> pLVar15;
        int uVar16;
        int uStack_68;
        int iStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Btn_Once_Ok");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar15 = pUVar2.onClick;
        EventDelegate.Set(pLVar15, this.ClickOK);
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        pSVar5 = this_00.GetDescription("common0001");
        pUVar4.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Btn_User");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar15 = pUVar2.onClick;
        EventDelegate.Set(pLVar15, this.ClickUser);
        pUVar6 = new UISprite[5];
        this.DPNMMMHCLOH.mSpGrades = pUVar6;
        uVar16 = 0;
        while (true)
        {
            if ((pUVar6.Length) <= (uVar16))
            {
                break;
            }
            pUVar6 = this.DPNMMMHCLOH.mSpGrades;
            pTVar1 = this.transform;
            iStack_64 = (uVar16) + (1);
            pSVar5 = UtilityClass.StrFormat("Group_Once/Group_Data/GradeGroup/{0}", iStack_64);
            pTVar1 = pTVar1.Find(pSVar5);
            pUVar7 = pTVar1.GetComponent<UISprite>();
            pUVar6[uVar16] = pUVar7;
            pUVar6 = this.DPNMMMHCLOH.mSpGrades;
            uVar16 = (uVar16) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Group_Data/GradeGroup");
        var pUVar2_1 = pTVar1.GetComponent<UIGrid>();
        this.DPNMMMHCLOH.mGrid = pUVar2_1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Once/Group_Data/Label_Name");
        if ((pTVar1) != (null))
        {
            pUVar4 = pTVar1.GetComponent<UILabel>();
            this.DPNMMMHCLOH.mLbName = pUVar4;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Once/Group_Data/Label_Value");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            this.DPNMMMHCLOH.mLbClass = pUVar4;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Once/Group_Data/Moverange");
            pUVar7 = pTVar1.GetComponent<UISprite>();
            this.DPNMMMHCLOH.mSpRange = pUVar7;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Once/DescriptionBox/Label_Description");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            this.DPNMMMHCLOH.mLbDesc = pUVar4;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Once/Group_Data/GradeGroup");
            if ((pTVar1) != (null))
            {
                var pUVar2_2 = pTVar1.GetComponent<UIPlayTween>();
                this.DPNMMMHCLOH.mPt = pUVar2_2;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("3DChar/Position");
                pGVar8 = pTVar1.gameObject;
                pUVar9 = pGVar8.AddComponent<UI_CommonRolling>();
                this.HJNNPIKBPHB = pUVar9;
                pUVar10 = new UI_Char_InfoSkill[5];
                this.IDBNGPNOMIO = pUVar10;
                uVar16 = 0;
                while (true)
                {
                    if ((pUVar10.Length) <= (uVar16))
                    {
                        pTVar1 = this.transform;
                        pTVar1 = pTVar1.Find("Skills");
                        pUVar2_1 = pTVar1.GetComponent<UIGrid>();
                        this.IIOLLOEBJGH = pUVar2_1;
                        pTVar1 = this.transform;
                        pTVar1 = pTVar1.Find("Characters");
                        if ((pTVar1) != (null))
                        {
                            pGVar8 = pTVar1.gameObject;
                            if ((pGVar8) != (null))
                            {
                                pGVar8.SetActive(false);
                                this.PLCAAACILCN = false;
                                return;
                            }
                        }
                    }
                    uStack_68 = uVar16;
                    pSVar5 = UtilityClass.StrFormat("Skills/Skill{0}", uStack_68);
                    pUVar10 = this.IDBNGPNOMIO;
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find(pSVar5);
                    pGVar8 = pTVar1.gameObject;
                    pUVar12 = pGVar8.AddComponent<UI_Char_InfoSkill>();
                    pUVar10[uVar16] = pUVar12;
                    pUVar10 = this.IDBNGPNOMIO;
                    if ((pUVar10) == (null))
                    {
                        break;
                    }
                    pGVar8 = pUVar10[uVar16].gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, false);
                    pUVar10 = this.IDBNGPNOMIO;
                    uVar16 = (uVar16) + (1);
                }
            }
        }
    }

    public UI_Combination_Result()
    {
        WaitForSeconds pWVar1;

        pWVar1 = new(0.4f);
        this.ABCMJKIIJCN = pWVar1;
        pWVar1 = new(10.0f);
        this.FMIIAJDMFPK = pWVar1;
        return;
    }

    public void ClickOK()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UI_Popup_Skill_Tooltip x;

        this.NIJLCLJGDBC.SetActive(false);
        this.AIAFDKEOLHE.ClickResultOK();
        x = this.MBBMIOKPGNM;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.MBBMIOKPGNM.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        }
        return;
    }

    public void ClickUser()
    {
        TableManager this_00;
        UIManager this_01;
        UI_Collection_Forum_Popup this_02;

        if ((this.PLCAAACILCN) == (false))
        {
            this.PLCAAACILCN = true;
            this_00 = TableManager.Instance;
            var GStack_1b8 = this_00.GetCharacterTable(this.FNFGNLGLPEC.mID);
            var auStack_100 = GStack_1b8;
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Forum_Popup) as UI_Collection_Forum_Popup;
            var auStack_270 = auStack_100;
            var GStack_328 = auStack_270;
            this_02.Set(GStack_328, () => this.PLCAAACILCN = false);
            var pAVar3 = Delegate.Combine(this_02.DoCloser, (Action)(() => this.PLCAAACILCN = false));
            this_02.DoCloser = (Action)pAVar3;
        }
        return;
    }

    public void SetCharInfo(CharacterObj EANLOPNHBIE, GameObject GJGPMOFDBLA, bool HPGGBLNDMAN)
    {
        bool bVar3;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        int iVar4;
        int iVar5;
        int iVar6;
        TableManager pTVar7;
        ViewPawn x;
        GameObject pGVar8;
        Animator this_00;
        Transform this_01;
        Transform value;
        IEnumerator pIVar9;
        string pSVar10;
        UI_Popup_Skill_Tooltip x_00;
        int uVar14;
        UILabel pUVar15;
        UISprite this_03;
        UIGrid pUVar16;
        UIPlayTween x_01;
        UISprite[] pUVar17;
        int uVar18;
        ViewPawn pVVar19;
        int[] pIVar20;
        UI_Char_InfoSkill[] pUVar21;
        UI_Char_InfoSkill pUVar22;
        SkillInfoInCharacterTableStr GVar23;

        pTVar7 = TableManager.Instance;
        var GStack_2a8 = pTVar7.GetCharacterTable(EANLOPNHBIE.mID);
        var GStack_118 = GStack_2a8;
        pVVar19 = this.NIJLCLJGDBC;
        bVar3 = pVVar19 != null;
        if (bVar3)
        {
            this.StopAllCoroutines();
            this.NIJLCLJGDBC = null;
        }
        x = GJGPMOFDBLA.GetComponent<ViewPawn>();
        bVar3 = x == null;
        if (bVar3)
        {
            pVVar19 = GJGPMOFDBLA.AddComponent<ViewPawn>();
        }
        else
        {
            pVVar19 = GJGPMOFDBLA.GetComponent<ViewPawn>();
        }
        this.NIJLCLJGDBC = pVVar19;
        pVVar19.SetCharacterTable(EANLOPNHBIE.mID, false);
        pGVar8 = this.NIJLCLJGDBC.gameObject;
        this_00 = pGVar8.GetComponentInChildren<Animator>();
        this_00.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        this_01 = this.NIJLCLJGDBC.transform;
        value = this.HJNNPIKBPHB.transform;
        this_01.parent = value;
        pIVar9 = this.PlayAni(this.NIJLCLJGDBC);
        this.StartCoroutine(pIVar9);
        pIVar9 = this.EndAni(this.NIJLCLJGDBC);
        this.StartCoroutine(pIVar9);
        if (HPGGBLNDMAN)
        {
            this.NIJLCLJGDBC.StartAnimation_Stand();
        }
        this.FNFGNLGLPEC = EANLOPNHBIE;
        pTVar7 = TableManager.Instance;
        pSVar10 = pTVar7.GetDescription("battleready0021");
        pSVar10 = UtilityClass.StrFormat(pSVar10, EANLOPNHBIE.mLevel);
        pUVar15 = this.DPNMMMHCLOH.mLbName;
        pSVar10 = UtilityClass.StrFormat("{0} {1}", pSVar10, GStack_118.mCharNameStr);
        pUVar15.text = pSVar10;
        pUVar15 = this.DPNMMMHCLOH.mLbClass;
        pSVar10 = UIUtilityClass.GetCharStatType(GStack_118.mCharacterStatType);
        pUVar15.text = pSVar10;
        pTVar7 = TableManager.Instance;
        OMFLOJFMKNO = pTVar7.GetAttackRangeType(GStack_118.mAttackRangeTableID);
        this_03 = this.DPNMMMHCLOH.mSpRange;
        pSVar10 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
        this_03.spriteName = pSVar10;
        pSVar10 = UIUtilityClass.GetSpriteName_Grade((GStack_118.mIsAwaken) != (false));
        uVar18 = 0;
        while (true)
        {
            pUVar17 = this.DPNMMMHCLOH.mSpGrades;
            if ((pUVar17.Length) <= (uVar18))
            {
                break;
            }
            pUVar17 = this.DPNMMMHCLOH.mSpGrades;
            pUVar17[uVar18].spriteName = pSVar10;
            pUVar17 = this.DPNMMMHCLOH.mSpGrades;
            pGVar8 = pUVar17[uVar18].gameObject;
            UtilityClass.SetActiveSafe(pGVar8, (uVar18) < (GStack_118.mGrade));
            uVar18 = (uVar18) + (1);
        }
        pUVar16 = this.DPNMMMHCLOH.mGrid;
        pUVar16.Reposition();
        pUVar15 = this.DPNMMMHCLOH.mLbDesc;
        bVar3 = pUVar15 != null;
        if (bVar3)
        {
            pUVar15 = this.DPNMMMHCLOH.mLbDesc;
            pUVar15.text = GStack_118.mCharInfoStr;
        }
        x_01 = this.DPNMMMHCLOH.mPt;
        bVar3 = x_01 != null;
        if (bVar3)
        {
            pIVar9 = this.CoroutinePlayPTTween(this.DPNMMMHCLOH.mGrid, this.DPNMMMHCLOH.mPt);
            this.StartCoroutine(pIVar9);
        }
        uVar18 = 0;
        while (true)
        {
            if ((this.IDBNGPNOMIO.Length) <= (uVar18))
            {
                break;
            }
            pUVar21 = this.IDBNGPNOMIO;
            pGVar8 = pUVar21[uVar18].gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            uVar18 = (uVar18) + (1);
        }
        iVar5 = 0;
        do
        {
            iVar4 = GStack_118.mSkillInfoList.Count;
            if ((iVar4) <= (iVar5))
            {
                iVar5 = Inlined.FUN_01a258dc(GStack_118);
                if ((0) < (iVar5))
                {
                    uVar14 = 0;
                    uVar18 = 1;
                    do
                    {
                        pIVar20 = EANLOPNHBIE.mSkillLevels;
                        iVar4 = pIVar20[uVar14];
                        pTVar7 = TableManager.Instance;
                        iVar5 = Inlined.FUN_01a259a0(GStack_118, uVar14, out var _);
                        var GStack_2a8_1 = pTVar7.GetSkillTable(iVar5);
                        if ((GStack_2a8_1.mIsHideSkill) == false)
                        {
                            pUVar21 = this.IDBNGPNOMIO;
                            pUVar22 = pUVar21[uVar18];
                            pUVar22.SetData(GStack_2a8_1, iVar4, this.ShowSkillInfo, true, new(), false);
                            pUVar21 = this.IDBNGPNOMIO;
                            pGVar8 = pUVar21[uVar18].gameObject;
                            UtilityClass.SetActiveSafe(pGVar8, true);
                            uVar18 = (uVar18) + (1);
                        }
                        iVar6 = Inlined.FUN_01a258dc(GStack_118);
                        iVar5 = (uVar14) + (2);
                        uVar14 = (uVar14) + (1);
                    } while ((iVar5) <= (iVar6));
                }
                pUVar16 = this.IIOLLOEBJGH;
                pUVar16.Reposition();
                x_00 = this.MBBMIOKPGNM;
                bVar3 = x_00 != null;
                if (bVar3)
                {
                    pGVar8 = this.MBBMIOKPGNM.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, false);
                }
                if ((GStack_118.mGrade) == (5))
                {
                    Achievement.Clear(0xe);
                }
                return;
            }
            GVar23 = GStack_118.mSkillInfoList[iVar5];
            if (GVar23.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
            {
                pTVar7 = TableManager.Instance;
                iVar4 = Inlined.FUN_01a257f8(GStack_118);
                var GStack_2a8_1 = pTVar7.GetSkillTable(iVar4);
                var auStack_180 = GStack_2a8_1;
                pUVar21 = this.IDBNGPNOMIO;
                pUVar22 = pUVar21[0];
                var uStack_310 = auStack_180;
                iVar4 = EANLOPNHBIE.mSkill_leader_level;
                var GStack_3a0 = uStack_310;
                pUVar22.SetData(GStack_3a0, iVar4, this.ShowSkillInfo, true, new(), false);
                pUVar21 = this.IDBNGPNOMIO;
                pGVar8 = pUVar21[0].gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
            }
            iVar5 = (iVar5) + (1);
        } while (true);
    }

    public IEnumerator CoroutinePlayPTTween(UIGrid grid, UIPlayTween pt)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        GameObject pGVar2;
        WaitForSeconds pWVar3;
        UIPlayTween pUVar4;
        UIGrid pUVar5;
        UI_Combination_Result pUVar6;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar4 = pt;
                bVar1 = pUVar4 != null;
                if (bVar1)
                {
                    pGVar2 = pt.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, true);
                    pt.resetOnPlay = true;
                    pt.Play(true);
                }
                pUVar5 = grid;
                bVar1 = pUVar5 != null;
                if (bVar1)
                {
                    pUVar5 = grid;
                    pUVar5.Reposition();
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar4 = pt;
                pUVar6 = this;
                bVar1 = pUVar4 != null;
                if (bVar1)
                {
                    pGVar2 = pt.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, false);
                }
                if ((pUVar6) != (null))
                {
                    pWVar3 = pUVar6.ABCMJKIIJCN;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator EndAni(ViewPawn pawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool uVar1;
        ViewPawn pVVar2;

        while (true)
        {
            if ((DKPPOLODFOJ) < (2))
            {
                pVVar2 = pawn;
                DKPPOLODFOJ = -(1);
                uVar1 = pVVar2.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.IDLE_LOBBY);
                if (!uVar1)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                pawn.StartAnimation_Stand();
            }
            yield break;
        }
    }

    public IEnumerator PlayAni(ViewPawn pawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        IEnumerator routine;
        WaitForSeconds pWVar1;
        UI_Combination_Result this_00;
        ViewPawn this_01;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                this_01 = pawn;
                DKPPOLODFOJ = -(1);
                this_01.StartAnimation_Idle();
                routine = this.EndAni(pawn);
                this_00.StartCoroutine(routine);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                pawn.StartAnimation_Idle();
            }
            if ((this_00) != (null))
            {
                pWVar1 = this_00.FMIIAJDMFPK;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar1;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }

    public void ShowSkillInfo()
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartShowSKillInfo();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public IEnumerator StartShowSKillInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        byte bVar1;
        short sVar2;
        bool bVar3;
        int ABHFMFJJJKM;
        UIManager this_00;
        UI_Popup_Skill_Tooltip pUVar4;
        TableManager this_01;
        UI_Char_InfoSkill this_03;
        Transform pTVar6;
        Transform pTVar7;
        UI_Char_InfoSkill y;
        UI_Combination_Result pUVar9;
        Vector3 value;
        Vector3 VVar10;
        SkillTableStr GStack_2c0;
        CharacterTableStr GStack_258;
        SkillTableStr GStack_1a0;
        CharacterTableStr GStack_138;

        CharacterTableStr BJEBGCJOICA = new();
        UI_Char_InfoSkill PBOMDDGEJFK = null;

        while (true)
        {
            pUVar9 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                pUVar4 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                pUVar9.MBBMIOKPGNM = pUVar4;
                pUVar4.Init();
                PBOMDDGEJFK = null;
                this_01 = TableManager.Instance;
                GStack_138 = this_01.GetCharacterTable(pUVar9.FNFGNLGLPEC.mID);
                BJEBGCJOICA = GStack_138;
                //Vector3.zero;
            }
            var this_02 = Inlined.FUN_0161ee04(UICamera.lastHit);
            this_03 = this_02.GetComponent<UI_Char_InfoSkill>();
            bVar3 = this_03 != null;
            if (bVar3)
            {
                y = PBOMDDGEJFK;
                bVar3 = this_03 != y;
                if (bVar3)
                {
                    pUVar4 = pUVar9.MBBMIOKPGNM;
                    GStack_138 = BJEBGCJOICA;
                    sVar2 = BJEBGCJOICA.mAttackRangeTableID;
                    GStack_1a0 = this_03.mTableSkill;
                    ABHFMFJJJKM = this_03.mSkillLevel;
                    GStack_258 = GStack_138;
                    GStack_2c0 = GStack_1a0;
                    pUVar4.SetData_1(GStack_258, sVar2, GStack_2c0, ABHFMFJJJKM);
                    pTVar6 = this_03.transform;
                    value = pTVar6.localScale;
                    pTVar6 = this_03.transform;
                    VVar10 = Vector3.one;
                    pTVar6.localScale = VVar10;
                    pTVar6 = pUVar9.MBBMIOKPGNM.transform;
                    pTVar7 = this_03.transform;
                    pTVar7 = pTVar7.Find("Tooltip_Position");
                    VVar10 = pTVar7.position;
                    pTVar6.position = VVar10;
                    pTVar6 = pUVar9.MBBMIOKPGNM.transform;
                    pTVar7 = this_03.transform;
                    pTVar7 = pTVar7.Find("Tooltip_Position");
                    VVar10 = pTVar7.localScale;
                    pTVar6.localScale = VVar10;
                    pTVar6 = this_03.transform;
                    pTVar6.localScale = value;
                    PBOMDDGEJFK = this_03;
                }
            }
            bVar3 = this_03 == null;
            if (!(bVar3))
            {
                bVar3 = UtilityClass.GetMouseButtonUp();
                if (!(bVar3))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((pUVar9.MBBMIOKPGNM) != (null))
            {
                pUVar9.MBBMIOKPGNM.FadeOut();
                yield break;
            }
        }
    }
}