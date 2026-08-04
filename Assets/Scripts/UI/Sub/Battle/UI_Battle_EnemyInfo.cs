using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_EnemyInfo : BaseSubUI
{
    private UISprite[] MCAHEPGLOOO;
    private UILabel JNOCGLGJCKH;
    private UILabel LJGPIBIDCMC;
    private UISprite ADPGKHJFOIO;
    private UILabel GNJINHONFGN;
    private UISprite GBACGFILNNI;
    private UIGrid JPAOFCFFKEK;
    private UI_Battle_EnemySkill[] EEMGNALMCNC;
    private UIGrid PHGHBJPOCFD;
    private UI_Battle_EnemySkill[] NEMIFGKJNCP;
    private UI_Battle_AppliedSpell[] OHPJPEEGCLP;
    private UI_Battle_SpellInfo LIFKBOKJIDF;
    private Transform FDOOPLENHOH;
    private int DJPJLKDGCHM;

    public void OnDisable()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }

    public void Init()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UISprite[] pUVar3;
        Transform this_01;
        UILabel pUVar5;
        UISprite pUVar6;
        UI_Battle_EnemySkill[] pUVar7;
        UI_Battle_EnemySkill pUVar8;
        UI_Battle_AppliedSpell[] pUVar9;
        string pSVar11;
        UI_Battle_AppliedSpell pUVar12;
        GameObject pGVar14;
        UI_Battle_SpellInfo this_02;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Btn_X");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2.onClick, ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Group_Grade");
        pUVar3 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar3;
        var uVar16 = 0;
        while (true)
        {
            if ((pUVar3.Length) <= (uVar16))
            {
                break;
            }
            pUVar3 = this.MCAHEPGLOOO;
            pSVar11 = UtilityClass.StrFormat("Grade{0}", uVar16.ToString());
            this_01 = pTVar1.Find(pSVar11);
            pUVar6 = this_01.GetComponent<UISprite>();
            pUVar3[uVar16] = pUVar6;
            pUVar3 = this.MCAHEPGLOOO;
            uVar16 = (uVar16) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Label-Lv");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Label-Name");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Image");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Area");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.GBACGFILNNI = pUVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Label_Value");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.GNJINHONFGN = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/UI_ToolTipPosition");
        this.FDOOPLENHOH = pTVar1;
        pTVar1 = this.transform;
        if ((pTVar1) != (null))
        {
            pTVar1 = pTVar1.Find("Anchor/Skills_4");
            var pUVar2_Grid = pTVar1.GetComponent<UIGrid>();
            this.JPAOFCFFKEK = pUVar2_Grid;
            pUVar7 = new UI_Battle_EnemySkill[4];
            this.EEMGNALMCNC = pUVar7;
            uVar16 = 0;
            while (true)
            {
                if ((pUVar7.Length) <= (uVar16))
                {
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Anchor/Skills_5");
                    var pUVar2_Grid2 = pTVar1.GetComponent<UIGrid>();
                    this.PHGHBJPOCFD = pUVar2_Grid2;
                    pUVar7 = new UI_Battle_EnemySkill[5];
                    uVar16 = 0;
                    this.NEMIFGKJNCP = pUVar7;
                    while (true)
                    {
                        if ((pUVar7.Length) <= (uVar16))
                        {
                            pUVar9 = new UI_Battle_AppliedSpell[12];
                            this.OHPJPEEGCLP = pUVar9;
                            uVar16 = 0;
                            while (true)
                            {
                                if ((pUVar9.Length) <= (uVar16))
                                {
                                    pTVar1 = this.transform;
                                    pTVar1 = pTVar1.Find("Anchor/SpellInfo");
                                    pGVar14 = pTVar1.gameObject;
                                    this_02 = pGVar14.AddComponent<UI_Battle_SpellInfo>();
                                    this.LIFKBOKJIDF = this_02;
                                    if ((this_02) != (null))
                                    {
                                        this_02.Init();
                                        return;
                                    }
                                }
                                pUVar9 = this.OHPJPEEGCLP;
                                pTVar1 = this.transform;
                                pSVar11 = UtilityClass.StrFormat("Anchor/Spells/{0}", uVar16.ToString());
                                pTVar1 = pTVar1.Find(pSVar11);
                                pGVar14 = pTVar1.gameObject;
                                pUVar12 = pGVar14.AddComponent<UI_Battle_AppliedSpell>();
                                pUVar9[uVar16] = pUVar12;
                                pUVar9 = this.OHPJPEEGCLP;
                                if ((pUVar9.Length) <= (uVar16))
                                {
                                    break;
                                }
                                pUVar9[uVar16].Init();
                                pUVar9 = this.OHPJPEEGCLP;
                                uVar16 = (uVar16) + (1);
                            }
                        }
                        pUVar7 = this.NEMIFGKJNCP;
                        pTVar1 = this.PHGHBJPOCFD.transform;
                        pSVar11 = UtilityClass.StrFormat("Skill{0}", uVar16.ToString());
                        pTVar1 = pTVar1.Find(pSVar11);
                        pGVar14 = pTVar1.gameObject;
                        if ((pGVar14) == (null))
                        {
                            break;
                        }
                        pUVar8 = pGVar14.AddComponent<UI_Battle_EnemySkill>();
                        pUVar7[uVar16] = pUVar8;
                        pUVar7 = this.NEMIFGKJNCP;
                        pUVar7[uVar16].Init();
                        pUVar7 = this.NEMIFGKJNCP;
                        uVar16 = (uVar16) + (1);
                    }
                }
                pUVar7 = this.EEMGNALMCNC;
                pTVar1 = this.JPAOFCFFKEK.transform;
                pSVar11 = UtilityClass.StrFormat("Skill{0}", uVar16.ToString());
                pTVar1 = pTVar1.Find(pSVar11);
                pGVar14 = pTVar1.gameObject;
                if ((pGVar14) == (null))
                {
                    break;
                }
                pUVar8 = pGVar14.AddComponent<UI_Battle_EnemySkill>();
                pUVar7[uVar16] = pUVar8;
                pUVar7 = this.EEMGNALMCNC;
                pUVar7[uVar16].Init();
                pUVar7 = this.EEMGNALMCNC;
                uVar16 = (uVar16) + (1);
            }
        }
    }

    public void Refresh()
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        GameObject this_02;

        if ((this.DJPJLKDGCHM) == (0))
        {
            return;
        }
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(this.DJPJLKDGCHM, false);
        bVar1 = this_01.IsDead();
        if (bVar1)
        {
            this_02 = this.gameObject;
            this_02.SetActive(false);
            return;
        }
        this.SetData(this.DJPJLKDGCHM);
        return;
    }

    public void ClickClose()
    {
        GameObject BGPFPBHEKJL;
        UPTutorialManager this_00;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = UPTutorialManager.Instance;
        this_00.ShowSkipButtonPrequel(true);
        return;
    }

    public void SetData(int MKNMIOGMMGI)
    {
        bool bVar2;
        int iVar3;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        EPARTY_TYPE NPOJGFKGIFE;
        BattlePartyManager this_00;
        BattlePawn this_01;
        string pSVar4;
        TableManager pTVar5;
        GameObject pGVar7;
        int IDMNGAEOCBB;
        UILabel pUVar10;
        UISprite[] pUVar11;
        int uVar12;
        UISprite pUVar13;
        UI_Battle_AppliedSpell[] pUVar14;
        UI_Battle_AppliedSpell pUVar15;
        AppliedSpellStr GStack_ab0;
        AppliedSpellStr GStack_8f8;
        AppliedSpellStr auStack_740;
        CharacterTableStr auStack_588;
        AppliedSpellStr auStack_3d0;
        AppliedSpellStr auStack_218;

        auStack_218 = new();
        auStack_3d0 = new();
        this.DJPJLKDGCHM = MKNMIOGMMGI;
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(MKNMIOGMMGI, false);
        var auStack_588_rsc = this_01.GetCharRscTable();
        pUVar13 = this.ADPGKHJFOIO;
        UIUtilityClass.SetSprite(auStack_588_rsc.mPortraitSprite, pUVar13);
        iVar3 = this_01.GetCurrentLevel();
        this.SetLevel(iVar3);
        pUVar10 = this.LJGPIBIDCMC;
        pSVar4 = this_01.GetName();
        pUVar10.text = pSVar4;
        pUVar13 = this.GBACGFILNNI;
        OMFLOJFMKNO = this_01.GetAttackRangeTypeEnum();
        NPOJGFKGIFE = this_01.GetPartyType();
        pSVar4 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, NPOJGFKGIFE, false);
        pUVar13.spriteName = pSVar4;
        uVar12 = 0;
        while (true)
        {
            if ((this.MCAHEPGLOOO.Length) <= (uVar12))
            {
                break;
            }
            pUVar11 = this.MCAHEPGLOOO;
            pGVar7 = pUVar11[uVar12].gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            uVar12 = (uVar12) + (1);
        }
        uVar12 = 0;
        while (true)
        {
            iVar3 = this_01.GetGrade();
            if ((iVar3) <= (uVar12))
            {
                break;
            }
            pUVar11 = this.MCAHEPGLOOO;
            pGVar7 = pUVar11[uVar12].gameObject;
            UtilityClass.SetActiveSafe(pGVar7, true);
            pTVar5 = TableManager.Instance;
            iVar3 = this_01.GetCharacterTableID();
            auStack_588 = pTVar5.GetCharacterTable(iVar3);
            var iVar3_legType = auStack_588.mLegendType;
            pUVar11 = this.MCAHEPGLOOO;
            pUVar13 = pUVar11[uVar12];
            bVar2 = this_01.IsAwaken();
            if ((iVar3_legType) == ELEGEND_CHAR_TYPE.NONE)
            {
                pSVar4 = UIUtilityClass.GetSpriteName_Grade(bVar2);
            }
            else
            {
                pSVar4 = UIUtilityClass.GetSpriteName_GradeLegend(bVar2);
            }
            pUVar13.spriteName = pSVar4;
            uVar12 = (uVar12) + (1);
        }
        this.SetSkill(this_01);
        uVar12 = 0;
        while (true)
        {
            if ((this.OHPJPEEGCLP.Length) <= (uVar12))
            {
                break;
            }
            pUVar14 = this.OHPJPEEGCLP;
            pGVar7 = pUVar14[uVar12].gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            uVar12 = (uVar12) + (1);
        }
        pTVar5 = TableManager.Instance;
        bVar2 = pTVar5.IsBlockedFunctionControl("103003");
        if (bVar2)
        {
            uVar12 = 0;
            while (true)
            {
                iVar3 = this_01.GetAppliedSpellCount();
                if ((iVar3) <= (uVar12))
                {
                    break;
                }
                if ((this.OHPJPEEGCLP.Length) <= (uVar12))
                {
                    break;
                }
                auStack_3d0 = this_01.GetAppliedSpell(uVar12);
                pUVar14 = this.OHPJPEEGCLP;
                pGVar7 = pUVar14[uVar12].gameObject;
                UtilityClass.SetActiveSafe(pGVar7, true);
                pUVar14 = this.OHPJPEEGCLP;
                pUVar15 = pUVar14[uVar12];
                auStack_740 = auStack_3d0;
                GStack_ab0 = auStack_740;
                pUVar15.SetData(GStack_ab0, ShowSpellInfo);
                uVar12 = (uVar12) + (1);
            }
        }
        else
        {
            IDMNGAEOCBB = 0;
            uVar12 = 0;
            while (true)
            {
                iVar3 = this_01.GetAppliedSpellCount();
                if ((iVar3) <= (IDMNGAEOCBB))
                {
                    break;
                }
                if ((this.OHPJPEEGCLP.Length) <= (uVar12))
                {
                    break;
                }
                auStack_218 = this_01.GetAppliedSpell(IDMNGAEOCBB);
                pUVar14 = this.OHPJPEEGCLP;
                pUVar15 = pUVar14[uVar12];
                auStack_740 = auStack_218;
                GStack_8f8 = auStack_740;
                bVar2 = pUVar15.SetData(GStack_8f8, ShowSpellInfo);
                if (bVar2)
                {
                    pUVar14 = this.OHPJPEEGCLP;
                    pGVar7 = pUVar14[uVar12].gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, true);
                    uVar12 = (uVar12) + (1);
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
        }
        pUVar10 = this.GNJINHONFGN;
        pTVar5 = TableManager.Instance;
        iVar3 = this_01.GetCharacterTableID();
        auStack_588 = pTVar5.GetCharacterTable(iVar3);
        pSVar4 = UIUtilityClass.GetCharStatType(auStack_588.mCharacterStatType);
        if ((pUVar10) != (null))
        {
            pUVar10.text = pSVar4;
            return;
        }
    }

    public void SetLevel(int MHPIIGJPEPA)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        GameInfo this_00;
        TableManager pTVar2;
        string pSVar3;
        UILabel pUVar4;
        int local_24;

        this_00 = GameInfo.Instance;
        GVar1 = this_00.GetStageType();
        if (!Enum.IsDefined(typeof(ESTAGE_TYPE), (byte) GVar1))
        {
            pUVar4 = this.JNOCGLGJCKH;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("battleready0021");
            local_24 = MHPIIGJPEPA;
            pSVar3 = UtilityClass.StrFormat(pSVar3, local_24.ToString());
            pUVar4.text = pSVar3;
            return;
        }
        pUVar4 = this.JNOCGLGJCKH;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("battleready0021");
        pSVar3 = UtilityClass.StrFormat(pSVar3, "????");
        pUVar4.text = pSVar3;
        return;
    }

    public void SetSkill(BattlePawn AJJEPFPPHON)
    {
        List<List<BattlePawnSpellStr>> pLVar5;
        int iVar8;
        GameObject pGVar9;
        uint uVar12;
        int iVar13;
        UIGrid pUVar14;
        UI_Battle_EnemySkill pUVar15;
        UI_Battle_EnemySkill[] pUVar16;
        BattlePawnSkillStr auStack_428;
        BattlePawnSkillStr auStack_358;
        BattlePawnSkillStr auStack_268;
        BattlePawnSkillStr auStack_178;
        BattlePawnSkillStr auStack_c8;

        auStack_c8 = new();
        auStack_178 = new();
        pGVar9 = this.JPAOFCFFKEK.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        pGVar9 = this.PHGHBJPOCFD.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        iVar8 = AJJEPFPPHON.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
        if ((iVar8) < (5))
        {
            pUVar14 = this.JPAOFCFFKEK;
            pUVar16 = this.EEMGNALMCNC;
        }
        else
        {
            pUVar14 = this.PHGHBJPOCFD;
            pUVar16 = this.NEMIFGKJNCP;
        }
        pGVar9 = pUVar14.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, true);
        uVar12 = 0;
        while (true)
        {
            if ((pUVar16.Length) <= (uVar12))
            {
                break;
            }
            pGVar9 = pUVar16[uVar12].gameObject;
            UtilityClass.SetActiveSafe(pGVar9, false);
            uVar12 = (uVar12) + (1);
        }
        iVar13 = 0;
        uVar12 = 0;
        do
        {
            iVar8 = AJJEPFPPHON.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            if (((iVar8) <= (iVar13)) || ((pUVar16.Length) <= (uVar12)))
            {
                iVar13 = 0;
                do
                {
                    iVar8 = AJJEPFPPHON.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.PASSIVE);
                    if (((iVar8) <= (iVar13)) || ((pUVar16.Length) <= (uVar12)))
                    {
                        pUVar14 = this.JPAOFCFFKEK;
                        pUVar14.Reposition();
                        pUVar14 = this.PHGHBJPOCFD;
                        pUVar14.Reposition();
                        return;
                    }
                    auStack_268 = AJJEPFPPHON.GetNormalSkill(iVar13, GameDefine.ESKILL_DIVIDE_TYPE.PASSIVE);
                    auStack_178 = auStack_268;
                    if (((auStack_268.mIsHideSkill) == (false)) && ((auStack_268.mChainSkillType) == (0)))
                    {
                        pUVar15 = pUVar16[uVar12];
                        auStack_268 = auStack_178;
                        auStack_428 = auStack_268;
                        auStack_428.mIsHideSkill = false;
                        pUVar15.SetData(AJJEPFPPHON, auStack_428, ShowSkillInfo);
                        pUVar15 = pUVar16[uVar12];
                        pGVar9 = pUVar15.gameObject;
                        UtilityClass.SetActiveSafe(pGVar9, true);
                        uVar12 = (uVar12) + (1);
                    }
                    iVar13 = (iVar13) + (1);
                } while (true);
            }
            auStack_268 = AJJEPFPPHON.GetNormalSkill(iVar13, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            auStack_c8 = auStack_268;
            auStack_178 = auStack_268;
            if ((auStack_268.mIsHideSkill) == (false))
            {
                pUVar15 = pUVar16[uVar12];
                auStack_268 = auStack_c8;
                pLVar5 = auStack_178.mSpellList;
                auStack_358 = auStack_268;
                auStack_358.mIsHideSkill = false;
                pUVar15.SetData(AJJEPFPPHON, auStack_358, ShowSkillInfo);
                pUVar15 = pUVar16[uVar12];
                pGVar9 = pUVar15.gameObject;
                UtilityClass.SetActiveSafe(pGVar9, true);
                uVar12 = (uVar12) + (1);
            }
            iVar13 = (iVar13) + (1);
        } while (true);
    }

    public void ShowSpellInfo()
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartShowSpellInfo();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public IEnumerator StartShowSpellInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        UI_Battle_AppliedSpell DDKNGJMBFDF = null;

        bool bVar1;
        Collider this_00;
        UI_Battle_AppliedSpell x;
        UI_Battle_AppliedSpell y;
        UI_Battle_SpellInfo this_01;
        UI_Battle_EnemyInfo pUVar2;
        AppliedSpellStr GStack_3b0;
        AppliedSpellStr auStack_1f8;

        while (true)
        {
            pUVar2 = this;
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
                DDKNGJMBFDF = null;
            }
            this_00 = UICamera.lastHit.collider;
            x = this_00.GetComponent<UI_Battle_AppliedSpell>();
            bVar1 = x != null;
            if (bVar1)
            {
                y = DDKNGJMBFDF;
                bVar1 = x != y;
                if (bVar1)
                {
                    this_01 = pUVar2.LIFKBOKJIDF;
                    auStack_1f8 = x._BDENEAPNLOF_k__BackingField;
                    GStack_3b0 = auStack_1f8;
                    this_01.SetData(GStack_3b0);
                    DDKNGJMBFDF = x;
                }
            }
            bVar1 = x == null;
            if (!(bVar1))
            {
                bVar1 = UtilityClass.GetMouseButtonUp();
                if (!(bVar1))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((pUVar2.LIFKBOKJIDF) != (null))
            {
                pUVar2.LIFKBOKJIDF.FadeOut();
                yield break;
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
        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;
        UI_Battle_EnemySkill OGABLPCPKMI = null;

        bool bVar2;
        UIManager this_00;
        UI_Popup_Skill_Tooltip pUVar3;
        Collider this_01;
        UI_Battle_EnemySkill x;
        GameObject BGPFPBHEKJL;
        Transform this_02;
        UI_Battle_EnemySkill y;
        BattlePawn IGBLBAECHJP;
        Transform this_03;
        UI_Battle_EnemyInfo pUVar6;
        Vector3 value;
        BattlePawnSkillStr GStack_1b0;
        BattlePawnSkillStr auStack_108;

        while (true)
        {
            pUVar6 = this;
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
                pUVar3 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                IOMKFNNJCEB = pUVar3;
                pUVar3.Init();
                OGABLPCPKMI = null;
            }
            this_01 = UICamera.lastHit.collider;
            x = this_01.GetComponent<UI_Battle_EnemySkill>();
            bVar2 = x != null;
            if (bVar2)
            {
                y = OGABLPCPKMI;
                bVar2 = x != y;
                if (bVar2)
                {
                    BGPFPBHEKJL = IOMKFNNJCEB.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    pUVar3 = IOMKFNNJCEB;
                    IGBLBAECHJP = x._NHMMPPAGECM_k__BackingField;
                    auStack_108 = x._LCJPBEHGKIL_k__BackingField;
                    GStack_1b0 = auStack_108;
                    pUVar3.SetData(IGBLBAECHJP, GStack_1b0);
                    OGABLPCPKMI = x;
                    this_02 = IOMKFNNJCEB.transform;
                    this_03 = pUVar6.FDOOPLENHOH;
                    value = this_03.position;
                    this_02.position = value;
                }
            }
            bVar2 = x == null;
            if (!(bVar2))
            {
                bVar2 = UtilityClass.GetMouseButtonUp();
                if (!(bVar2))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((IOMKFNNJCEB) != (null))
            {
                IOMKFNNJCEB.FadeOut();
                yield break;
            }
        }
    }
}