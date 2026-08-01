using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Battle_DamageGroup : BaseSubUI
{
    private List<UI_Battle_Damage> ECFIIOHDFNL;
    private Dictionary<BattlePawn, List<Action>> JCBCMEKMNKL;
    private WaitForSeconds HHICBLDKILG;

    public UI_Battle_DamageGroup()
    {
        ECFIIOHDFNL = new();
        JCBCMEKMNKL = new();
        HHICBLDKILG = new(0.3f);
    }

    public void Init(Camera EDFMKGIEDHA)
    {
        Transform pTVar1;
        GameObject this_00;
        UI_Battle_Damage this_01;
        UI_Battle_Damage this_02;
        Transform value;
        int iVar3;
        Vector3 value_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Battle_Normal_Damage/Value_Critical/Critical");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Battle_Normal_Damage");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_Battle_Damage>();
        this_01.Init(EDFMKGIEDHA);
        this.ECFIIOHDFNL.Add(this_01);
        iVar3 = 0x13;
        while (true)
        {
            this_02 = Instantiate<UI_Battle_Damage>(this_01);
            pTVar1 = this_02.transform;
            value = this.transform;
            pTVar1.parent = value;
            pTVar1 = this_02.transform;
            value_00 = Vector3.one;
            pTVar1.localScale = value_00;
            this_02.Init(EDFMKGIEDHA);
            if ((this.ECFIIOHDFNL) == (null))
            {
                break;
            }
            this.ECFIIOHDFNL.Add(this_02);
            iVar3 = (iVar3) + (-(1));
            if ((iVar3) == (0))
            {
                return;
            }
        }
    }

    public void SetStrikeMode(bool KEFOPNLKPKH, int NLMDKEGPCAH)
    {
        int iVar1;
        UI_Battle_Damage pDVar2;
        Transform AFLMBLNFPKE;
        string IBNNNEKJJJF;
        int index;
        index = 0;
        while (true)
        {
            iVar1 = this.ECFIIOHDFNL.Count;
            if ((iVar1) <= (index))
            {
                AFLMBLNFPKE = this.transform;
                IBNNNEKJJJF = LayerMask.LayerToName(NLMDKEGPCAH);
                UtilityClass.ChangeLayersRecursively(AFLMBLNFPKE, IBNNNEKJJJF);
                return;
            }
            pDVar2 = this.ECFIIOHDFNL[index];
            if ((pDVar2) == (null))
            {
                break;
            }
            index = (index) + (1);
            pDVar2._EHMACIIIMED_k__BackingField = KEFOPNLKPKH;
        }
    }

    public void ShowDamage(BattlePawn AJJEPFPPHON, DamageStr JLEKDMHMOMJ)
    {
        UI_Battle_Damage this_00;
        DamageStr GStack_c0;
        DamageStr auStack_78;

        this_00 = this.GetFirstUI();
        auStack_78 = JLEKDMHMOMJ;
        GStack_c0 = auStack_78;
        this_00.ShowDamage(AJJEPFPPHON, GStack_c0);
        return;
    }

    public void ShowSpell(BattlePawn AJJEPFPPHON, SpellTableStr JKAPBKMDFHI, int GJFGDJHLAGM)
    {
        bool bVar1;
        List<Action> pLVar3;
        IEnumerator routine;
        BattlePawn key;
        Dictionary<BattlePawn, List<Action>> this_01;
        Dictionary<BattlePawn, List<Action>> ppDVar5;
        SpellTableStr auStack_88;
        UI_Battle_Damage pOVar2;

        auStack_88 = JKAPBKMDFHI;
        pOVar2 = this.GetFirstUI();
        ppDVar5 = this.JCBCMEKMNKL;
        bVar1 = ppDVar5.ContainsKey(AJJEPFPPHON);
        this_01 = ppDVar5;
        key = AJJEPFPPHON;
        if (!(bVar1))
        {
            pLVar3 = new();
            this_01.Add(key, pLVar3);
            pLVar3 = ppDVar5[AJJEPFPPHON];
            // binds: AJJEPFPPHON, GJFGDJHLAGM, auStack_88, pOVar2
            pLVar3.Add(() =>
            {
                int GJFGDJHLAGM_00;
                int FGNBLEPEEJI;
                UI_Battle_Damage this_00;
                BattlePawn IGBLBAECHJP;
                SpellTableStr GStack_c0;
                SpellTableStr auStack_78;

                BattlePawn pawn = AJJEPFPPHON;
                SpellTableStr spell = auStack_88;
                UI_Battle_Damage damage = pOVar2;

                this_00 = damage;
                IGBLBAECHJP = pawn;
                auStack_78 = spell;
                GJFGDJHLAGM_00 = GJFGDJHLAGM;
                FGNBLEPEEJI = GetIndex(IGBLBAECHJP);
                GStack_c0 = auStack_78;
                this_00.ShowAppliedSpell(IGBLBAECHJP, GStack_c0, GJFGDJHLAGM, FGNBLEPEEJI);
                return;
            });
            routine = this.CheckAppliedSpells(AJJEPFPPHON);
            this.StartCoroutine(routine);
            return;
        }
        pLVar3 = this_01[key];
        // binds: AJJEPFPPHON, GJFGDJHLAGM, auStack_88, pOVar2
        pLVar3.Add(() =>
        {
            int GJFGDJHLAGM_00;
            int FGNBLEPEEJI;
            UI_Battle_Damage this_00;
            BattlePawn IGBLBAECHJP;
            SpellTableStr GStack_c0;
            SpellTableStr auStack_78;

            BattlePawn pawn = AJJEPFPPHON;
            SpellTableStr spell = auStack_88;
            UI_Battle_Damage damage = pOVar2;

            this_00 = damage;
            IGBLBAECHJP = pawn;
            auStack_78 = spell;
            GJFGDJHLAGM_00 = GJFGDJHLAGM;
            FGNBLEPEEJI = GetIndex(IGBLBAECHJP);
            GStack_c0 = auStack_78;
            this_00.ShowAppliedSpell(IGBLBAECHJP, GStack_c0, GJFGDJHLAGM, FGNBLEPEEJI);
            return;
        });
        return;
    }

    public void ShowText(BattlePawn AJJEPFPPHON, ref SpellTableStr PDJEHDKOFFI)
    {
        int FGNBLEPEEJI;
        UI_Battle_Damage this_00;

        this_00 = this.GetFirstUI();
        FGNBLEPEEJI = this.GetIndex(AJJEPFPPHON);
        this_00.ShowText(AJJEPFPPHON, ref PDJEHDKOFFI, FGNBLEPEEJI);
        return;
    }

    public IEnumerator CheckAppliedSpells(BattlePawn pawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        List<Action> pLVar3;
        Action this_00;
        WaitForSeconds pWVar4;
        UI_Battle_DamageGroup pUVar5;

        while (true)
        {
            pUVar5 = this;
            if ((DKPPOLODFOJ) == (0))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (1))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                pLVar3 = pUVar5.JCBCMEKMNKL[pawn];
                iVar2 = pLVar3.Count;
                if ((iVar2) == (0))
                {
                    pUVar5.JCBCMEKMNKL.Remove(pawn);
                }
            }
            bVar1 = pUVar5.JCBCMEKMNKL.ContainsKey(pawn);
            if (!(bVar1))
            {
                yield break;
            }
            pLVar3 = pUVar5.JCBCMEKMNKL[pawn];
            if ((pLVar3) != (null))
            {
                this_00 = pLVar3[0];
                this_00.Invoke();
                pLVar3 = pUVar5.JCBCMEKMNKL[pawn];
                pLVar3.RemoveAt(0);
                pWVar4 = pUVar5.HHICBLDKILG;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar4;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }

    public UI_Battle_Damage GetFirstUI()
    {
        UI_Battle_Damage this_00;

        this_00 = this.ECFIIOHDFNL[0];
        this.ECFIIOHDFNL.RemoveAt(0);
        this.ECFIIOHDFNL.Add(this_00);
        this_00.Refresh();
        return this_00;
    }

    public int GetIndex(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        int iVar2;
        UI_Battle_Damage this_00;
        int iVar3;
        int index;

        index = 0;
        iVar3 = 0;
        while (true)
        {
            iVar2 = this.ECFIIOHDFNL.Count;
            if ((iVar2) <= (index))
            {
                return iVar3;
            }
            this_00 = this.ECFIIOHDFNL[index];
            if ((this_00) == (null))
            {
                break;
            }
            bVar1 = this_00.IsPlaying(IGBLBAECHJP);
            iVar3 = (iVar3) + (bVar1 ? 1 : 0);
            index = (index) + (1);
        }
        return 0;
    }

    public void ShowMiss(BattlePawn AJJEPFPPHON)
    {
        UI_Battle_Damage this_00;

        this_00 = this.GetFirstUI();
        this_00.ShowMiss(AJJEPFPPHON);
        return;
    }

    public void ShowSpellStr(BattlePawn AJJEPFPPHON, string AGGGAEMKNJN)
    {
        int FGNBLEPEEJI;
        UI_Battle_Damage this_00;

        this_00 = this.GetFirstUI();
        FGNBLEPEEJI = this.GetIndex(AJJEPFPPHON);
        this_00.ShowSpellStr(AJJEPFPPHON, AGGGAEMKNJN, FGNBLEPEEJI);
        return;
    }

    public void ShowSkillName(BattlePawn AJJEPFPPHON, BattlePawnSkillStr JLAEHBJFNMH)
    {
        bool bVar1;
        bool uVar4;
        UI_Battle_Damage this_00;
        BattlePawnSkillStr GStack_2e0;
        BattlePawnSkillStr GStack_190;

        bVar1 = string.IsNullOrEmpty(JLAEHBJFNMH.mNameStr);
        if (!(bVar1))
        {
            GStack_190 = AJJEPFPPHON.GetNormalSkill(0, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            var auStack_e8 = GStack_190;
            var auStack_238 = JLAEHBJFNMH;
            uVar4 = auStack_e8.Equals(auStack_238);
            if (!uVar4)
            {
                this_00 = this.GetFirstUI();
                GStack_190 = JLAEHBJFNMH;
                GStack_2e0 = GStack_190;
                this_00.ShowSkillName(AJJEPFPPHON, GStack_2e0);
            }
        }
        return;
    }
}