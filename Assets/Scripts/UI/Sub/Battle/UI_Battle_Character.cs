using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Tutorial;
using UnityEngine;
using static GameDefine;

public class UI_Battle_Character : MonoBehaviour
{
    private UIPlayTween DBOKDIJIDIE;
    private BattlePawn MIOAPOCFEDA;
    private UISprite ADPGKHJFOIO;
    private UISprite CBNOEPFCEAE;
    private Vector3 ELHPIIEJEPC;
    private UI_Battle_CharacterMove JPEGCFOABBP;
    private UI_Battle_CharacterSkill[] IMIGDKPGBNJ;
    private UIGrid MCAPKFLCOGM;
    private UI_Battle_AppliedSpell[] OHPJPEEGCLP;
    private UI_Battle_SpellInfo LIFKBOKJIDF;
    private Transform FDOOPLENHOH;
    private bool ANDDBJPNGLJ;

    public enum eINPUT_TYPE
    {
        PRESS = 0,
        HOVER = 1
    }

    public void OnDisable()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }

    public UI_Battle_Character()
    {
        ELHPIIEJEPC = Vector3.one;
    }

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        UISprite pUVar3;
        GameObject pGVar4;
        UI_Battle_CharacterMove this_00;
        UI_Battle_CharacterSkill[] pUVar5;
        UI_Battle_CharacterSkill pUVar6;
        UI_Battle_AppliedSpell[] pUVar7;
        string pSVar9;
        UI_Battle_AppliedSpell pUVar10;
        UI_Battle_SpellInfo this_01;
        uint uVar14;
        Vector3 VVar16;
        uint uStack_68;
        uint uStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.DBOKDIJIDIE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Portrait/Portrait");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Portrait/Portrait_Legend");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.CBNOEPFCEAE = pUVar3;
        pTVar1 = pUVar3.transform;
        VVar16 = pTVar1.localScale;
        pUVar3 = this.ADPGKHJFOIO;
        this.ELHPIIEJEPC.x = VVar16.x;
        this.ELHPIIEJEPC.y = VVar16.y;
        this.ELHPIIEJEPC.z = VVar16.z;
        pGVar4 = pUVar3.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pGVar4 = this.CBNOEPFCEAE.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Skills");
        var pUVar2_Grid = pTVar1.GetComponent<UIGrid>();
        this.MCAPKFLCOGM = pUVar2_Grid;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/UI_ToolTipPosition");
        this.FDOOPLENHOH = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Skills/Move");
        pGVar4 = pTVar1.gameObject;
        this_00 = pGVar4.AddComponent<UI_Battle_CharacterMove>();
        this.JPEGCFOABBP = this_00;
        this_00.Init();
        pUVar5 = new UI_Battle_CharacterSkill[5];
        this.IMIGDKPGBNJ = pUVar5;
        uVar14 = 0;
        while (true)
        {
            if ((pUVar5.Length) <= (uVar14))
            {
                break;
            }
            pUVar5 = this.IMIGDKPGBNJ;
            pTVar1 = this.transform;
            uStack_64 = uVar14;
            pSVar9 = UtilityClass.StrFormat("Base/Skills/Skill{0}", uStack_64.ToString());
            pTVar1 = pTVar1.Find(pSVar9);
            pGVar4 = pTVar1.gameObject;
            pUVar6 = pGVar4.AddComponent<UI_Battle_CharacterSkill>();
            pUVar5[uVar14] = pUVar6;
            pUVar5 = this.IMIGDKPGBNJ;
            pUVar5[uVar14].Init();
            pUVar5 = this.IMIGDKPGBNJ;
            uVar14 = (uVar14) + (1);
        }
        pUVar7 = new UI_Battle_AppliedSpell[12];
        this.OHPJPEEGCLP = pUVar7;
        uVar14 = 0;
        while (true)
        {
            if ((pUVar7.Length) <= (uVar14))
            {
                break;
            }
            pUVar7 = this.OHPJPEEGCLP;
            pTVar1 = this.transform;
            uStack_68 = uVar14;
            pSVar9 = UtilityClass.StrFormat("Base/Spells/{0}", uStack_68.ToString());
            pTVar1 = pTVar1.Find(pSVar9);
            pGVar4 = pTVar1.gameObject;
            pUVar10 = pGVar4.AddComponent<UI_Battle_AppliedSpell>();
            pUVar7[uVar14] = pUVar10;
            pUVar7 = this.OHPJPEEGCLP;
            pUVar7[uVar14].Init();
            pUVar7 = this.OHPJPEEGCLP;
            uVar14 = (uVar14) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/SpellInfo");
        pGVar4 = pTVar1.gameObject;
        this_01 = pGVar4.AddComponent<UI_Battle_SpellInfo>();
        this.LIFKBOKJIDF = this_01;
        this_01.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        var pUVar2_Sprite = pTVar1.GetComponent<UISprite>();
        if (pUVar2_Sprite.bottomAnchor != null)
        {
            pUVar2_Sprite.bottomAnchor.target = null;
            if (pUVar2_Sprite.topAnchor != null)
            {
                pUVar2_Sprite.topAnchor.target = null;
            }
        }
    }

    public void SetData(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        BattlePawn x;

        bVar1 = IGBLBAECHJP != null;
        if (bVar1)
        {
            x = this.MIOAPOCFEDA;
            bVar1 = x != IGBLBAECHJP;
            if (bVar1)
            {
                this.DBOKDIJIDIE.Play(true);
                this.SetCharInfo(IGBLBAECHJP);
            }
        }
        this.MIOAPOCFEDA = IGBLBAECHJP;
        return;
    }

    public void SetCharInfo(BattlePawn IGBLBAECHJP)
    {
        int iVar3;
        bool bVar5;
        int iVar6;
        int uVar7;
        BattlePartyManager pBVar8;
        BattleParty pBVar9;
        List<int> this_00;
        GameObject pGVar10;
        TableManager pTVar11;
        Transform this_01;
        bool uVar14;
        IEnumerator routine;
        int iVar18;
        UI_Battle_CharacterMove this_02;
        UIGrid pUVar19;
        UISprite pUVar20;
        UI_Battle_CharacterSkill[] pUVar21;
        UI_Battle_CharacterSkill pUVar22;
        UI_Battle_AppliedSpell[] pUVar24;
        UI_Battle_AppliedSpell pUVar25;
        List<List<BattlePawnSpellStr>> pLVar26;
        List<List<BattlePawnSpellStr>> pLVar28;
        CharRscTableStr local_a20;
        BattlePawnSkillStr auStack_868;
        BattlePawnSkillStr auStack_798;
        AppliedSpellStr aEStack_398;
        BattlePawnSkillStr auStack_198;
        BattlePawnSkillStr auStack_e8;

        auStack_e8 = new();
        auStack_198 = new();
        aEStack_398 = new();
        bVar5 = IGBLBAECHJP == null;
        if (bVar5)
        {
            return;
        }
        pBVar8 = BattlePartyManager.Instance;
        pBVar9 = pBVar8.GetUserParty();
        this_00 = pBVar9.GetDidActionPawnUIDList();
        iVar6 = IGBLBAECHJP.GetUID();
        bVar5 = this_00.Contains(iVar6);
        this.ANDDBJPNGLJ = !bVar5;
        pGVar10 = this.ADPGKHJFOIO.gameObject;
        UtilityClass.SetActiveSafe(pGVar10, false);
        pGVar10 = this.CBNOEPFCEAE.gameObject;
        UtilityClass.SetActiveSafe(pGVar10, false);
        iVar6 = IGBLBAECHJP.GetVisibleNormalSkillCount();
        if ((iVar6) < (4))
        {
            pGVar10 = this.ADPGKHJFOIO.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, true);
            pTVar11 = TableManager.Instance;
            iVar6 = IGBLBAECHJP.GetCharRscId();
            local_a20 = pTVar11.GetCharResourceTable(iVar6);
            pUVar20 = this.ADPGKHJFOIO;
            UIUtilityClass.SetSprite(local_a20.mPortraitIngame, pUVar20);
            pUVar20 = this.ADPGKHJFOIO;
            pUVar20.MakePixelPerfect();
        }
        else
        {
            pGVar10 = this.CBNOEPFCEAE.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, true);
            pTVar11 = TableManager.Instance;
            iVar6 = IGBLBAECHJP.GetCharRscId();
            local_a20 = pTVar11.GetCharResourceTable(iVar6);
            pUVar20 = this.CBNOEPFCEAE;
            UIUtilityClass.SetSprite(local_a20.mPortraitIngame, pUVar20);
            pUVar20 = this.CBNOEPFCEAE;
            pUVar20.MakePixelPerfect();
            this_01 = this.CBNOEPFCEAE.transform;
            this_01.localScale = this.ELHPIIEJEPC;
        }
        bVar5 = IGBLBAECHJP.IsMoveLock();
        pGVar10 = this.JPEGCFOABBP.gameObject;
        if (bVar5)
        {
            UtilityClass.SetActiveSafe(pGVar10, false);
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar10, true);
            this_02 = this.JPEGCFOABBP;
            this_02.SetData(IGBLBAECHJP, SelectSkill, (this.ANDDBJPNGLJ) != (false));
        }
        uVar7 = 0;
        while (true)
        {
            if ((this.IMIGDKPGBNJ.Length) <= (uVar7))
            {
                break;
            }
            pUVar21 = this.IMIGDKPGBNJ;
            pGVar10 = pUVar21[uVar7].gameObject;
            UtilityClass.SetActiveSafe(pGVar10, false);
            uVar7 = (uVar7) + (1);
        }
        iVar18 = 0;
        uVar7 = 0;
        while (true)
        {
            iVar6 = IGBLBAECHJP.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            if ((iVar6) <= (iVar18))
            {
                break;
            }
            if ((this.IMIGDKPGBNJ.Length) <= (uVar7))
            {
                break;
            }
            var local_a20_skill = IGBLBAECHJP.GetNormalSkill(iVar18, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            auStack_e8 = local_a20_skill;
            auStack_198 = local_a20_skill;
            if ((local_a20_skill.mIsHideSkill) == false)
            {
                pUVar21 = this.IMIGDKPGBNJ;
                pUVar22 = pUVar21[uVar7];
                local_a20_skill = auStack_e8;
                bVar5 = this.ANDDBJPNGLJ;
                auStack_798 = local_a20_skill;
                pLVar28 = auStack_e8.mSpellList;
                pUVar22.SetData(IGBLBAECHJP, auStack_798, SelectSkill, (bVar5) != (false));
                pUVar21 = this.IMIGDKPGBNJ;
                pGVar10 = pUVar21[uVar7].gameObject;
                UtilityClass.SetActiveSafe(pGVar10, true);
                uVar7 = (uVar7) + (1);
            }
            iVar18 = (iVar18) + (1);
        }
        pLVar26 = auStack_e8.mSpellList;
        iVar18 = 0;
        while (true)
        {
            iVar6 = IGBLBAECHJP.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.PASSIVE);
            if ((iVar6) <= (iVar18))
            {
                break;
            }
            if ((this.IMIGDKPGBNJ.Length) <= (uVar7))
            {
                break;
            }
            var local_a20_skill = IGBLBAECHJP.GetNormalSkill(iVar18, GameDefine.ESKILL_DIVIDE_TYPE.PASSIVE);
            auStack_198 = local_a20_skill;
            if (local_a20_skill.mIsHideSkill == false && local_a20_skill.mChainSkillType == ECHAIN_SKILL_TYPE.NONE)
            {
                pUVar21 = this.IMIGDKPGBNJ;
                pUVar22 = pUVar21[uVar7];
                local_a20_skill = auStack_198;
                bVar5 = this.ANDDBJPNGLJ;
                auStack_868 = local_a20_skill;
                pUVar22.SetData(IGBLBAECHJP, auStack_868, SelectSkill, (bVar5) != (false));
                pLVar26 = auStack_e8.mSpellList;
                pUVar21 = this.IMIGDKPGBNJ;
                pGVar10 = pUVar21[uVar7].gameObject;
                UtilityClass.SetActiveSafe(pGVar10, true);
                uVar7 = (uVar7) + (1);
            }
            iVar18 = (iVar18) + (1);
        }
        pUVar19 = this.MCAPKFLCOGM;
        pUVar19.Reposition();
        var local_a20_spell = IGBLBAECHJP.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.CHARM);
        aEStack_398 = local_a20_spell;
        var local_be0 = new AppliedSpellStr();
        uVar14 = local_be0.Equals(aEStack_398);
        if (uVar14)
        {
            pBVar8 = BattlePartyManager.Instance;
            iVar6 = IGBLBAECHJP.GetPartyUID();
            pBVar9 = pBVar8.GetPartyByUID(iVar6);
            uVar7 = IGBLBAECHJP.GetUID();
            bVar5 = pBVar9.IsContains_DidActionPawnUIDList(uVar7);
            if (!(bVar5))
            {
                routine = this.StartSelectMove();
                this.StartCoroutine(routine);
            } else
            {
                this.OffAllButton();
            }
        } else
        {
            this.OffAllButton();
        }
        uVar7 = 0;
        while (true)
        {
            if ((this.OHPJPEEGCLP.Length) <= (uVar7))
            {
                break;
            }
            pUVar24 = this.OHPJPEEGCLP;
            pGVar10 = pUVar24[uVar7].gameObject;
            UtilityClass.SetActiveSafe(pGVar10, false);
            uVar7 = (uVar7) + (1);
        }
        pTVar11 = TableManager.Instance;
        bVar5 = pTVar11.IsBlockedFunctionControl("103003");
        iVar18 = 0;
        uVar7 = 0;
        if (bVar5)
        {
            while (true)
            {
                iVar6 = IGBLBAECHJP.GetAppliedSpellCount();
                if ((iVar6) <= (iVar18))
                {
                    break;
                }
                if ((this.OHPJPEEGCLP.Length) <= (iVar18))
                {
                    return;
                }
                local_a20_spell = IGBLBAECHJP.GetAppliedSpell(iVar18);
                iVar3 = local_a20_spell.mKeepTurn_Origin;
                if ((0) < (iVar3))
                {
                    pUVar24 = this.OHPJPEEGCLP;
                    pGVar10 = pUVar24[uVar7].gameObject;
                    UtilityClass.SetActiveSafe(pGVar10, true);
                    pUVar24 = this.OHPJPEEGCLP;
                    pUVar25 = pUVar24[uVar7];
                    pUVar25.SetData(local_a20_spell, ShowSpellInfo);
                    uVar7 = (uVar7) + (1);
                }
                iVar18 = (iVar18) + (1);
            }
        }
        else
        {
            while (true)
            {
                iVar6 = IGBLBAECHJP.GetAppliedSpellCount();
                if ((iVar6) <= (iVar18))
                {
                    break;
                }
                if ((this.OHPJPEEGCLP.Length) <= (iVar18))
                {
                    return;
                }
                local_a20_spell = IGBLBAECHJP.GetAppliedSpell(iVar18);
                iVar3 = local_a20_spell.mKeepTurn_Origin;
                if ((0) < (iVar3))
                {
                    pUVar24 = this.OHPJPEEGCLP;
                    pUVar25 = pUVar24[uVar7];
                    bVar5 = pUVar25.SetData(local_a20_spell, ShowSpellInfo);
                    if (bVar5)
                    {
                        pUVar24 = this.OHPJPEEGCLP;
                        pGVar10 = pUVar24[uVar7].gameObject;
                        UtilityClass.SetActiveSafe(pGVar10, true);
                        uVar7 = (uVar7) + (1);
                    }
                }
                iVar18 = (iVar18) + (1);
            }
        }
        return;
    }

    public void OffAllButton()
    {
        UI_Battle_CharacterSkill[] pUVar2;
        uint uVar3;

        this.JPEGCFOABBP.SetCheck(false);
        uVar3 = 0;
        while (true)
        {
            if ((this.IMIGDKPGBNJ.Length) <= (uVar3))
            {
                return;
            }
            pUVar2 = this.IMIGDKPGBNJ;
            if ((pUVar2.Length) <= (uVar3))
            {
                break;
            }
            pUVar2[uVar3].SetCheck(false);
            uVar3 = (uVar3) + (1);
        }
    }

    public void SelectSkill()
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartSelectSKill();
            this.StartCoroutine(routine);
            return;
        }
        return;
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

    public IEnumerator StartSelectMove()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int AGPPIFAPBJM;
        UI_Battle this_00;
        BattlePartyManager this_01;
        BattleParty this_02;
        bool retval;
        UI_Battle_Character this_03;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_03 = this;
                DKPPOLODFOJ = -(1);
                this_03.OffAllButton();
                this_00 = UI_Battle.Instance;
                this_00.OffTargetMark();
                this_03.JPEGCFOABBP.SetCheck(true);
                if ((this_03.ANDDBJPNGLJ) != (false))
                {
                    this_01 = BattlePartyManager.Instance;
                    AGPPIFAPBJM = this_03.MIOAPOCFEDA.GetPartyUID();
                    this_02 = this_01.GetPartyByUID(AGPPIFAPBJM);
                    if ((this_02) == (null))
                    {
                        yield break;
                    }
                    this_02.SetSelectButtonControlType(GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.MOVE);
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                retval = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                if (retval)
                {
                    yield return HNDLHAEMIJF; continue;
                }
                else
                {
                    yield break;
                }
            }
            retval = false;
            if (retval)
            {
                yield return HNDLHAEMIJF; continue;
            } else
            {
                yield break;
            }
        }
    }

    public IEnumerator StartSelectSKill()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;
        UI_Battle_CharacterSkill OGABLPCPKMI = null;
        UI_Battle_CharacterMove PKIDKFNHCIP = null;

        bool bVar2;
        UIManager pUVar3;
        UI_Popup_Skill_Tooltip pUVar4;
        Collider pCVar6;
        UI_Battle_CharacterSkill pUVar7;
        UI_Battle_CharacterMove x;
        GameObject pGVar8;
        Transform this_00;
        IEnumerator routine;
        UI_Battle_Character this_01;
        UI_Battle_CharacterMove pUVar11;
        UI_Battle_CharacterSkill y;
        BattlePawn IGBLBAECHJP;
        Vector3 value;
        BattlePawnSkillStr GStack_1b0;
        BattlePawnSkillStr auStack_108;

        while (true)
        {
            this_01 = this;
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
                pUVar3 = UIManager.Instance;
                pUVar4 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                IOMKFNNJCEB = pUVar4;
                bVar2 = pUVar4 == null;
                if (bVar2)
                {
                    pUVar3 = UIManager.Instance;
                    pUVar4 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                    IOMKFNNJCEB = pUVar4;
                    pUVar4.Init();
                }
                OGABLPCPKMI = null;
                PKIDKFNHCIP = null;
            }
            pCVar6 = UICamera.lastHit.collider;
            pUVar7 = pCVar6.GetComponent<UI_Battle_CharacterSkill>();
            pCVar6 = UICamera.lastHit.collider;
            x = pCVar6.GetComponent<UI_Battle_CharacterMove>();
            bVar2 = pUVar7 != null;
            if (bVar2)
            {
                y = OGABLPCPKMI;
                bVar2 = pUVar7 != y;
                if (bVar2)
                {
                    PKIDKFNHCIP = null;
                    pGVar8 = IOMKFNNJCEB.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    pUVar4 = IOMKFNNJCEB;
                    IGBLBAECHJP = pUVar7._NHMMPPAGECM_k__BackingField;
                    auStack_108 = pUVar7._LCJPBEHGKIL_k__BackingField;
                    GStack_1b0 = auStack_108;
                    pUVar4.SetData(IGBLBAECHJP, GStack_1b0);
                    this_00 = IOMKFNNJCEB.transform;
                    value = this_01.FDOOPLENHOH.position;
                    this_00.position = value;
                    this_01.OffAllButton();
                    pUVar7.SetCheck(true);
                    if ((this_01.ANDDBJPNGLJ) != (false))
                    {
                        this_01.SetSkill(pUVar7);
                    }
                    OGABLPCPKMI = pUVar7;
                    bVar2 = UtilityClass.GetMouseButtonUp();
                    if (bVar2)
                    {
                        IOMKFNNJCEB.FadeOut();
                        pUVar7 = OGABLPCPKMI;
                        bVar2 = pUVar7 != null;
                        if (bVar2)
                        {
                            this_01.ReleaseOnSkill(OGABLPCPKMI);
                        }
                        else
                        {
                            pUVar11 = PKIDKFNHCIP;
                            bVar2 = pUVar11 != null;
                            if (bVar2)
                            {
                                this_01.ReleaseOnMove();
                            }
                        }
                        yield break;
                    }
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            bVar2 = x != null;
            if (bVar2)
            {
                pUVar11 = PKIDKFNHCIP;
                bVar2 = x != pUVar11;
                if (bVar2)
                {
                    OGABLPCPKMI = null;
                    pGVar8 = IOMKFNNJCEB.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, false);
                    this_01.OffAllButton();
                    routine = this_01.StartSelectMove();
                    this_01.StartCoroutine(routine);
                    PKIDKFNHCIP = x;
                }
            }
            bVar2 = UtilityClass.GetMouseButtonUp();
            if (bVar2)
            {
                IOMKFNNJCEB.FadeOut();
                pUVar7 = OGABLPCPKMI;
                bVar2 = pUVar7 != null;
                if (bVar2)
                {
                    this_01.ReleaseOnSkill(OGABLPCPKMI);
                }
                else
                {
                    pUVar11 = PKIDKFNHCIP;
                    bVar2 = pUVar11 != null;
                    if (bVar2)
                    {
                        this_01.ReleaseOnMove();
                    }
                }
                yield break;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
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
        UI_Battle_Character pUVar2;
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

    public void ReleaseOnMove()
    {
        int iVar1;
        bool uVar4;
        BattlePartyManager this_00;
        BattleParty this_01;
        AppliedSpellStr aEStack_558;
        AppliedSpellStr GStack_3a0;
        AppliedSpellStr aEStack_1e8;

        GStack_3a0 = this.MIOAPOCFEDA.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.CHARM);
        aEStack_1e8 = GStack_3a0;
        aEStack_558 = new();
        uVar4 = aEStack_1e8.Equals(aEStack_558);
        if (!uVar4 || ((this.ANDDBJPNGLJ) == (false)))
        {
            this.OffAllButton();
        }
        else
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetUserParty();
            iVar1 = this_01.GetActionPoint();
            if ((iVar1) < (1))
            {
                this.JPEGCFOABBP.SetCheck(false);
            }
        }
        return;
    }

    public void ReleaseOnSkill(UI_Battle_CharacterSkill APALLNNHGLM)
    {
        int iVar1;
        ESKILL_TYPE sVar2;
        bool bVar4;
        int iVar5;
        bool uVar8;
        BattlePartyManager pBVar10;
        BattleParty pBVar11;
        UI_Battle pUVar12;
        IEnumerator routine;
        AppliedSpellStr aEStack_578;
        AppliedSpellStr GStack_3c0;
        AppliedSpellStr aEStack_208;

        GStack_3c0 = this.MIOAPOCFEDA.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.CHARM);
        aEStack_208 = GStack_3c0;
        aEStack_578 = new();
        uVar8 = aEStack_208.Equals(aEStack_578);
        if (!uVar8 || ((this.ANDDBJPNGLJ) == (false)))
        {
            this.OffAllButton();
            return;
        }
        bVar4 = APALLNNHGLM != null;
        if (bVar4)
        {
            iVar1 = APALLNNHGLM._LCJPBEHGKIL_k__BackingField.mUseAP;
            pBVar10 = BattlePartyManager.Instance;
            pBVar11 = pBVar10.GetUserParty();
            iVar5 = pBVar11.GetActionPoint();
            if ((((iVar1) <= (iVar5)) && ((APALLNNHGLM._LCJPBEHGKIL_k__BackingField.mIsPassive) == (false))) && ((APALLNNHGLM._LCJPBEHGKIL_k__BackingField.mCoolTime_Current) < (1)))
            {
                bVar4 = this.MIOAPOCFEDA.IsCanAction();
                if (bVar4)
                {
                    bVar4 = this.MIOAPOCFEDA.IsCanUseSkill(false, false);
                    if (bVar4)
                    {
                        sVar2 = APALLNNHGLM._LCJPBEHGKIL_k__BackingField.mTypeEnum;
                        if ((sVar2) == ESKILL_TYPE.REVIVAL_ALL)
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetUserParty();
                            iVar5 = pBVar11.GetDeadMemberCount(false);
                            if ((iVar5) != (0))
                            {
                                pUVar12 = UI_Battle.Instance;
                                pUVar12.ShowNotification_RevivalAll();
                                pUVar12 = UI_Battle.Instance;
                                pUVar12.ShowRevivalAll(this.MIOAPOCFEDA);
                                pUVar12 = UI_Battle.Instance;
                                if ((pUVar12) != (null))
                                {
                                    pUVar12.ShowCharInfo(0);
                                    return;
                                }
                            }
                        }
                        else
                        {
                            if ((sVar2) != ESKILL_TYPE.REVIVAL)
                            {
                                return;
                            }
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetUserParty();
                            iVar5 = pBVar11.GetDeadMemberCount(false);
                            if ((iVar5) != (0))
                            {
                                pUVar12 = UI_Battle.Instance;
                                pUVar12.ShowNotification_Revival();
                                pUVar12 = UI_Battle.Instance;
                                pUVar12.ShowRevival(this.MIOAPOCFEDA);
                                pUVar12 = UI_Battle.Instance;
                                if ((pUVar12) != (null))
                                {
                                    pUVar12.ShowCharInfo(0);
                                    return;
                                }
                            }
                        }
                        pUVar12 = UI_Battle.Instance;
                        pUVar12.ShowNotification_NonRevival();
                    }
                }
            }
        }
        routine = this.StartSelectMove();
        this.StartCoroutine(routine);
        return;
    }

    public void SetSkill(UI_Battle_CharacterSkill APALLNNHGLM)
    {
        bool bVar1;
        int iVar2;
        bool uVar5;
        BattleRule pBVar7;
        BattlePartyManager this_00;
        BattleParty this_01;
        int IDMNGAEOCBB;
        AppliedSpellStr aEStack_6c8;
        AppliedSpellStr GStack_510;
        BattlePawnSkillStr aEStack_358;
        BattlePawnSkillStr auStack_2b0;
        AppliedSpellStr aEStack_208;

        GStack_510 = this.MIOAPOCFEDA.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.CHARM);
        aEStack_208 = GStack_510;
        aEStack_6c8 = new();
        uVar5 = aEStack_208.Equals(aEStack_6c8);
        if (uVar5)
        {
            IDMNGAEOCBB = 0;
            while (true)
            {
                iVar2 = this.MIOAPOCFEDA.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((iVar2) <= (IDMNGAEOCBB))
                {
                    return;
                }
                var GStack_510_sk = this.MIOAPOCFEDA.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                auStack_2b0 = GStack_510_sk;
                aEStack_358 = APALLNNHGLM._LCJPBEHGKIL_k__BackingField;
                var aEStack_6c8_sk = auStack_2b0;
                uVar5 = aEStack_358.Equals(aEStack_6c8_sk);
                if (uVar5)
                {
                    break;
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
            pBVar7 = BattleRule.Instance;
            bVar1 = pBVar7.IsTutorialPrequelBattleMode();
            if (bVar1)
            {
                pBVar7 = BattleRule.Instance;
                iVar2 = this.MIOAPOCFEDA.GetUID();
                bVar1 = pBVar7.IsUserPartyCanCoopAttackForTutorial(iVar2, IDMNGAEOCBB);
                if (bVar1)
                {
                    Flag.IsUserPartyCanCoopAttack = true;
                }
            }
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetUserParty();
            this_01.SelectSkillToController(IDMNGAEOCBB);
        }
        return;
    }

    public void SelectFirstSkill()
    {
        bool bVar1;
        IEnumerator routine;

        bVar1 = this.MIOAPOCFEDA.IsCanUseSkill(false, false);
        if (bVar1)
        {
            routine = this.StartSelectFirstSkill();
        }
        else
        {
            routine = this.StartSelectMove();
        }
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator StartSelectFirstSkill()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        BattlePartyManager this_00;
        BattleParty this_01;
        UI_Battle_Character this_02;
        UI_Battle_CharacterSkill[] pUVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_02 = this;
                DKPPOLODFOJ = -(1);
                this_02.OffAllButton();
                this_00 = BattlePartyManager.Instance;
                this_01 = this_00.GetUserParty();
                iVar1 = this_01.GetActionPoint();
                if ((1) < (iVar1))
                {
                    pUVar3 = this_02.IMIGDKPGBNJ;
                    pUVar3[0].SetCheck(true);
                    pUVar3 = this_02.IMIGDKPGBNJ;
                    this_02.SetSkill(pUVar3[0]);
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}