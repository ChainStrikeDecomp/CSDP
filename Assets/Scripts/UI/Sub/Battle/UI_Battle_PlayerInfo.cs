using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_PlayerInfo : BaseSubUI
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
        UILabel pUVar4;
        UISprite pUVar5;
        UI_Battle_EnemySkill[] pUVar6;
        UI_Battle_EnemySkill pUVar7;
        UI_Battle_AppliedSpell[] pUVar8;
        string pSVar10;
        UI_Battle_AppliedSpell pUVar11;
        GameObject pGVar14;
        UI_Battle_SpellInfo this_02;
        uint uVar15;
        uint uStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Btn_X");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2.onClick, ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Group_Grade");
        pUVar3 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar3;
        uVar15 = 0;
        while (true)
        {
            if ((pUVar3.Length) <= (uVar15))
            {
                break;
            }
            pUVar3 = this.MCAHEPGLOOO;
            uStack_64 = uVar15;
            pSVar10 = UtilityClass.StrFormat("Grade{0}", uStack_64.ToString());
            this_01 = pTVar1.Find(pSVar10);
            pUVar5 = this_01.GetComponent<UISprite>();
            pUVar3[uVar15] = pUVar5;
            pUVar3 = this.MCAHEPGLOOO;
            uVar15 = (uVar15) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Label-Lv");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Label-Name");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Image");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Area");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.GBACGFILNNI = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Portrait/Label_Value");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.GNJINHONFGN = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/UI_ToolTipPosition");
        this.FDOOPLENHOH = pTVar1;
        pTVar1 = this.transform;
        if ((pTVar1) != (null))
        {
            pTVar1 = pTVar1.Find("Anchor/Skills_4");
            var pUVar2_grid = pTVar1.GetComponent<UIGrid>();
            this.JPAOFCFFKEK = pUVar2_grid;
            pUVar6 = new UI_Battle_EnemySkill[4];
            this.EEMGNALMCNC = pUVar6;
            uVar15 = 0;
            while (true)
            {
                if ((pUVar6.Length) <= (uVar15))
                {
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Anchor/Skills_5");
                    pUVar2_grid = pTVar1.GetComponent<UIGrid>();
                    this.PHGHBJPOCFD = pUVar2_grid;
                    pUVar6 = new UI_Battle_EnemySkill[5];
                    uVar15 = 0;
                    this.NEMIFGKJNCP = pUVar6;
                    while (true)
                    {
                        if ((pUVar6.Length) <= (uVar15))
                        {
                            pUVar8 = new UI_Battle_AppliedSpell[12];
                            this.OHPJPEEGCLP = pUVar8;
                            uVar15 = 0;
                            while (true)
                            {
                                if ((pUVar8.Length) <= (uVar15))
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
                                pUVar8 = this.OHPJPEEGCLP;
                                pTVar1 = this.transform;
                                uStack_64 = uVar15;
                                pSVar10 = UtilityClass.StrFormat("Anchor/Spells/{0}", uStack_64.ToString());
                                pTVar1 = pTVar1.Find(pSVar10);
                                pGVar14 = pTVar1.gameObject;
                                pUVar11 = pGVar14.AddComponent<UI_Battle_AppliedSpell>();
                                pUVar8[uVar15] = pUVar11;
                                pUVar8 = this.OHPJPEEGCLP;
                                if ((pUVar8) == (null))
                                {
                                    break;
                                }
                                pUVar8[uVar15].Init();
                                pUVar8 = this.OHPJPEEGCLP;
                                uVar15 = (uVar15) + (1);
                            }
                        }
                        pUVar6 = this.NEMIFGKJNCP;
                        pTVar1 = this.PHGHBJPOCFD.transform;
                        uStack_64 = uVar15;
                        pSVar10 = UtilityClass.StrFormat("Skill{0}", uStack_64.ToString());
                        pTVar1 = pTVar1.Find(pSVar10);
                        pGVar14 = pTVar1.gameObject;
                        if ((pGVar14) == (null))
                        {
                            break;
                        }
                        pUVar7 = pGVar14.AddComponent<UI_Battle_EnemySkill>();
                        pUVar6[uVar15] = pUVar7;
                        pUVar6 = this.NEMIFGKJNCP;
                        pUVar6[uVar15].Init();
                        pUVar6 = this.NEMIFGKJNCP;
                        uVar15 = (uVar15) + (1);
                    }
                }
                pUVar6 = this.EEMGNALMCNC;
                pTVar1 = this.JPAOFCFFKEK.transform;
                uStack_64 = uVar15;
                pSVar10 = UtilityClass.StrFormat("Skill{0}", uStack_64.ToString());
                pTVar1 = pTVar1.Find(pSVar10);
                pGVar14 = pTVar1.gameObject;
                if ((pGVar14) == (null))
                {
                    break;
                }
                pUVar7 = pGVar14.AddComponent<UI_Battle_EnemySkill>();
                pUVar6[uVar15] = pUVar7;
                pUVar6 = this.EEMGNALMCNC;
                pUVar6[uVar15].Init();
                pUVar6 = this.EEMGNALMCNC;
                uVar15 = (uVar15) + (1);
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
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void SetData(int MKNMIOGMMGI)
    {
        bool bVar1;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        EPARTY_TYPE NPOJGFKGIFE;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        TableManager pTVar3;
        string pSVar4;
        GameObject pGVar6;
        int IDMNGAEOCBB;
        UILabel pUVar8;
        UISprite[] pUVar9;
        int uVar10;
        UISprite pUVar11;
        UI_Battle_AppliedSpell[] pUVar12;
        UI_Battle_AppliedSpell pUVar13;
        AppliedSpellStr GStack_ab0;
        AppliedSpellStr GStack_8f8;
        AppliedSpellStr local_740;
        AppliedSpellStr auStack_588;
        AppliedSpellStr auStack_3d0;
        AppliedSpellStr auStack_218;

        auStack_218 = new();
        auStack_3d0 = new();
        this.DJPJLKDGCHM = MKNMIOGMMGI;
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(MKNMIOGMMGI, false);
        var auStack_588_rsc = this_01.GetCharRscTable();
        pUVar11 = this.ADPGKHJFOIO;
        UIUtilityClass.SetSprite(auStack_588_rsc.mPortraitSprite, pUVar11);
        pUVar8 = this.JNOCGLGJCKH;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleready0021");
        pSVar4 = UtilityClass.StrFormat(pSVar4, this_01.GetCurrentLevel());
        pUVar8.text = pSVar4;
        pUVar8 = this.LJGPIBIDCMC;
        pSVar4 = this_01.GetName();
        if ((pUVar8) != (null))
        {
            pUVar8.text = pSVar4;
            pUVar11 = this.GBACGFILNNI;
            OMFLOJFMKNO = this_01.GetAttackRangeTypeEnum();
            NPOJGFKGIFE = this_01.GetPartyType();
            pSVar4 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, NPOJGFKGIFE, false);
            pUVar11.spriteName = pSVar4;
            uVar10 = 0;
            while (true)
            {
                if ((this.MCAHEPGLOOO.Length) <= (uVar10))
                {
                    break;
                }
                pUVar9 = this.MCAHEPGLOOO;
                pGVar6 = pUVar9[uVar10].gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
                uVar10 = (uVar10) + (1);
            }
            uVar10 = 0;
            while (true)
            {
                iVar2 = this_01.GetGrade();
                if ((iVar2) <= (uVar10))
                {
                    this.SetSkill(this_01);
                    uVar10 = 0;
                    while (true)
                    {
                        if ((this.OHPJPEEGCLP.Length) <= (uVar10))
                        {
                            break;
                        }
                        pUVar12 = this.OHPJPEEGCLP;
                        pGVar6 = pUVar12[uVar10].gameObject;
                        UtilityClass.SetActiveSafe(pGVar6, false);
                        uVar10 = (uVar10) + (1);
                    }
                    pTVar3 = TableManager.Instance;
                    bVar1 = pTVar3.IsBlockedFunctionControl("103003");
                    if (bVar1)
                    {
                        uVar10 = 0;
                        while (true)
                        {
                            iVar2 = this_01.GetAppliedSpellCount();
                            if ((iVar2) <= (uVar10))
                            {
                                break;
                            }
                            auStack_588 = this_01.GetAppliedSpell(uVar10);
                            auStack_3d0 = auStack_588;
                            pUVar12 = this.OHPJPEEGCLP;
                            pGVar6 = pUVar12[uVar10].gameObject;
                            UtilityClass.SetActiveSafe(pGVar6, true);
                            pUVar12 = this.OHPJPEEGCLP;
                            pUVar13 = pUVar12[uVar10];
                            local_740 = auStack_3d0;
                            GStack_ab0 = local_740;
                            pUVar13.SetData(GStack_ab0, ShowSpellInfo);
                            uVar10 = (uVar10) + (1);
                        }
                    }
                    else
                    {
                        IDMNGAEOCBB = 0;
                        uVar10 = 0;
                        while (true)
                        {
                            iVar2 = this_01.GetAppliedSpellCount();
                            if ((iVar2) <= (IDMNGAEOCBB))
                            {
                                break;
                            }
                            auStack_588 = this_01.GetAppliedSpell(IDMNGAEOCBB);
                            auStack_218 = auStack_588;
                            pUVar12 = this.OHPJPEEGCLP;
                            pUVar13 = pUVar12[uVar10];
                            local_740 = auStack_218;
                            GStack_8f8 = local_740;
                            bVar1 = pUVar13.SetData(GStack_8f8, ShowSpellInfo);
                            if (bVar1)
                            {
                                pUVar12 = this.OHPJPEEGCLP;
                                pGVar6 = pUVar12[uVar10].gameObject;
                                UtilityClass.SetActiveSafe(pGVar6, true);
                                uVar10 = (uVar10) + (1);
                            }
                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                        }
                    }
                    pUVar8 = this.GNJINHONFGN;
                    pTVar3 = TableManager.Instance;
                    iVar2 = this_01.GetCharacterTableID();
                    var auStack_588_ch = pTVar3.GetCharacterTable(iVar2);
                    pSVar4 = UIUtilityClass.GetCharStatType(auStack_588_ch.mCharacterStatType);
                    if ((pUVar8) != (null))
                    {
                        pUVar8.text = pSVar4;
                        return;
                    }
                }
                pUVar9 = this.MCAHEPGLOOO;
                pGVar6 = pUVar9[uVar10].gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar9 = this.MCAHEPGLOOO;
                if ((pUVar9) == (null))
                {
                    break;
                }
                pUVar11 = pUVar9[uVar10];
                bVar1 = this_01.IsAwaken();
                pSVar4 = UIUtilityClass.GetSpriteName_Grade(bVar1);
                pUVar11.spriteName = pSVar4;
                uVar10 = (uVar10) + (1);
            }
        }
    }

    public void SetSkill(BattlePawn AJJEPFPPHON)
    {
        int uVar1;
        int iVar2;
        GameObject pGVar3;
        UIGrid pUVar6;
        int uVar7;
        int IDMNGAEOCBB;
        UI_Battle_EnemySkill pUVar8;
        UI_Battle_EnemySkill[] pUVar9;
        BattlePawnSkillStr GStack_450;
        BattlePawnSkillStr GStack_3a8;
        BattlePawnSkillStr auStack_300;
        BattlePawnSkillStr GStack_258;
        BattlePawnSkillStr auStack_1b0;
        BattlePawnSkillStr auStack_108;

        auStack_108 = new();
        auStack_1b0 = new();
        pGVar3 = this.JPAOFCFFKEK.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        if ((this.PHGHBJPOCFD) != (null))
        {
            pGVar3 = this.PHGHBJPOCFD.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            iVar2 = AJJEPFPPHON.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if ((iVar2) < (5))
            {
                pUVar6 = this.JPAOFCFFKEK;
                pUVar9 = this.EEMGNALMCNC;
            }
            else
            {
                pUVar6 = this.PHGHBJPOCFD;
                pUVar9 = this.NEMIFGKJNCP;
            }
            pGVar3 = pUVar6.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            uVar7 = 0;
            while (true)
            {
                if ((pUVar9.Length) <= (uVar7))
                {
                    uVar7 = 0;
                    while (true)
                    {
                        iVar2 = AJJEPFPPHON.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        if (((iVar2) <= (uVar7)) || ((pUVar9.Length) <= (uVar7)))
                        {
                            IDMNGAEOCBB = 0;
                            while (true)
                            {
                                iVar2 = AJJEPFPPHON.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.PASSIVE);
                                uVar1 = uVar7 + IDMNGAEOCBB;
                                if (((iVar2) <= (IDMNGAEOCBB)) || (pUVar9.Length <= uVar1))
                                {
                                    pUVar6 = this.JPAOFCFFKEK;
                                    pUVar6.Reposition();
                                    pUVar6 = this.PHGHBJPOCFD;
                                    pUVar6.Reposition();
                                    return;
                                }
                                GStack_258 = AJJEPFPPHON.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.PASSIVE);
                                auStack_1b0 = GStack_258;
                                if ((pUVar9.Length) <= (uVar1))
                                {
                                    break;
                                }
                                pUVar8 = pUVar9[uVar1];
                                auStack_300 = auStack_1b0;
                                GStack_450 = auStack_300;
                                pUVar8.SetData(AJJEPFPPHON, GStack_450, ShowSkillInfo);
                                pUVar8 = pUVar9[uVar1];
                                pGVar3 = pUVar8.gameObject;
                                UtilityClass.SetActiveSafe(pGVar3, true);
                                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                            }
                        }
                        GStack_258 = AJJEPFPPHON.GetNormalSkill(uVar7, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        auStack_108 = GStack_258;
                        if ((pUVar9.Length) <= (uVar7))
                        {
                            break;
                        }
                        pUVar8 = pUVar9[uVar7];
                        auStack_300 = auStack_108;
                        GStack_3a8 = auStack_300;
                        pUVar8.SetData(AJJEPFPPHON, GStack_3a8, ShowSkillInfo);
                        pUVar8 = pUVar9[uVar7];
                        pGVar3 = pUVar8.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, true);
                        uVar7 = (uVar7) + (1);
                    }
                }
                if ((pUVar9[uVar7]) == (null))
                {
                    break;
                }
                pGVar3 = pUVar9[uVar7].gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                uVar7 = (uVar7) + (1);
            }
        }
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

        bool bVar2;
        UIManager this_00;
        UI_Popup_Skill_Tooltip pUVar3;
        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;
        Collider this_01;
        UI_Battle_EnemySkill this_02;
        UI_Battle_EnemySkill OGABLPCPKMI = null;
        GameObject BGPFPBHEKJL;
        BattlePawn IGBLBAECHJP;
        Transform this_03;
        UI_Battle_EnemySkill y;
        Transform this_04;
        UI_Battle_PlayerInfo pUVar6;
        Vector3 value;
        BattlePawnSkillStr GStack_1b0;
        BattlePawnSkillStr GStack_108;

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
            this_02 = this_01.GetComponent<UI_Battle_EnemySkill>();
            bVar2 = this_02 != null;
            if (bVar2)
            {
                y = OGABLPCPKMI;
                bVar2 = this_02 != y;
                if (bVar2)
                {
                    BGPFPBHEKJL = IOMKFNNJCEB.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    pUVar3 = IOMKFNNJCEB;
                    IGBLBAECHJP = this_02.mBattlePawn;
                    GStack_108 = this_02.mSkill;
                    GStack_1b0 = GStack_108;
                    pUVar3.SetData(IGBLBAECHJP, GStack_1b0);
                    OGABLPCPKMI = this_02;
                    this_03 = IOMKFNNJCEB.transform;
                    this_04 = pUVar6.FDOOPLENHOH;
                    value = this_04.position;
                    this_03.position = value;
                }
            }
            bVar2 = this_02 == null;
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

    public IEnumerator StartShowSpellInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        Collider this_00;
        UI_Battle_AppliedSpell this_01;
        UI_Battle_AppliedSpell y;
        UI_Battle_AppliedSpell DDKNGJMBFDF = null;
        UI_Battle_SpellInfo this_02;
        UI_Battle_PlayerInfo pUVar3;
        AppliedSpellStr GStack_3b0;
        AppliedSpellStr GStack_1f8;

        while (true)
        {
            pUVar3 = this;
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
            this_01 = this_00.GetComponent<UI_Battle_AppliedSpell>();
            bVar1 = this_01 != null;
            if (bVar1)
            {
                y = DDKNGJMBFDF;
                bVar1 = this_01 != y;
                if (bVar1)
                {
                    this_02 = pUVar3.LIFKBOKJIDF;
                    GStack_1f8 = this_01.mSpell;
                    GStack_3b0 = GStack_1f8;
                    this_02.SetData(GStack_3b0);
                    DDKNGJMBFDF = this_01;
                }
            }
            bVar1 = this_01 == null;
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
            if ((pUVar3.LIFKBOKJIDF) != (null))
            {
                pUVar3.LIFKBOKJIDF.FadeOut();
                yield break;
            }
        }
    }
}