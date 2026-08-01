using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_Damage : MonoBehaviour
{
    private Camera NPOOICPFOPE;
    private UIPlayTween KBAIKKALGIM;
    private UILabel GOPLGLDLDDO;
    private UILabel JEDPACACOPO;
    private UILabel FDGFFPGECGF;
    private Spell_WithValue ACIDIJJMNLF;
    private DamageCritical PCKAJMJCKCC;
    private Notify HDMBABNAMBK;
    private Vector3 BDBIMBDFEOI;
    private bool GHFBFNBOAMI;
    private BattlePawn FILHEECGAEO;
    private int LAKCHBIFDOA;
    public bool _EHMACIIIMED_k__BackingField;

    public struct Spell_WithValue
    {
        public GameObject mGoThis;
        public UILabel mLbValue;
        public UILabel mLbName;
    }

    public struct DamageCritical
    {
        public GameObject mGoThis;
        public UILabel mLbValue;
        public UILabel mLbValueAdded;
    }

    public struct Notify
    {
        public GameObject mGoThis;
        public UISprite mSpIcon;
        public UILabel mLbSkillName;
    }

    public void MoveToTarget()
    {
        bool bVar1;
        Camera pCVar2;
        BattlePartyManager this_00;
        Transform this_01;
        BattlePawn x;
        Camera this_02;
        int iVar3;
        Vector3 VVar10;
        Vector3 b;
        Vector3 VVar11;

        x = this.FILHEECGAEO;
        bVar1 = x != null;
        if (bVar1)
        {
            pCVar2 = Camera.main;
            bVar1 = pCVar2 != null;
            if (bVar1)
            {
                if ((this._EHMACIIIMED_k__BackingField) == (false))
                {
                    pCVar2 = null;
                }
                else
                {
                    this_00 = BattlePartyManager.Instance;
                    pCVar2 = this_00.GetCurSkillCamera();
                }
                bVar1 = pCVar2 == null;
                if (bVar1)
                {
                    pCVar2 = Camera.main;
                }
                this_02 = this.NPOOICPFOPE;
                VVar10 = this.BDBIMBDFEOI;
                VVar11 = this.FILHEECGAEO.GetOffsetForUISpell();
                b = VVar11;
                VVar10 += b;
                VVar10 = pCVar2.WorldToViewportPoint(VVar10);
                VVar10 = this_02.ViewportToWorldPoint(VVar10);
                VVar11.x = VVar10.x;
                iVar3 = this.LAKCHBIFDOA;
                this_01 = this.transform;
                VVar11.y = (VVar10.y) + ((iVar3) * (0.05f));
                VVar11.z = 0.0f;
                this_01.position = VVar11;
                return;
            }
        }
        return;
    }

    public void Update()
    {
        MoveToTarget();
    }

    public void Init(Camera ABNFLBGGMOM)
    {
        GameObject pGVar1;
        UIPlayTween pUVar2;
        Transform pTVar3;
        UILabel pUVar4;
        UISprite pUVar5;
        TableManager this_01;
        string LNENGBAHBKI;

        pGVar1 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.NPOOICPFOPE = ABNFLBGGMOM;
        pUVar2 = this.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        EventDelegate.Set(pUVar2.onFinished, _Init_b__20_0);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("SpellName");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.GOPLGLDLDDO = pUVar4;
        pGVar1 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("SpellName_WithValue");
        pGVar1 = pTVar3.gameObject;
        this.ACIDIJJMNLF.mGoThis = pGVar1;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("SpellName_WithValue/Name");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.ACIDIJJMNLF.mLbName = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("SpellName_WithValue/Value");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.ACIDIJJMNLF.mLbValue = pUVar4;
        UtilityClass.SetActiveSafe(this.ACIDIJJMNLF.mGoThis, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Value_Critical");
        pGVar1 = pTVar3.gameObject;
        this.PCKAJMJCKCC.mGoThis = pGVar1;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Value_Critical");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.PCKAJMJCKCC.mLbValue = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Value_Critical/Additive");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.PCKAJMJCKCC.mLbValueAdded = pUVar4;
        UtilityClass.SetActiveSafe(this.PCKAJMJCKCC.mGoThis, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Value_Damage");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.JEDPACACOPO = pUVar4;
        pGVar1 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("NotifySkill");
        pGVar1 = pTVar3.gameObject;
        this.HDMBABNAMBK.mGoThis = pGVar1;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("NotifySkill/Frame/SkillIcon");
        pUVar5 = pTVar3.GetComponent<UISprite>();
        this.HDMBABNAMBK.mSpIcon = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("NotifySkill/SkillName");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.HDMBABNAMBK.mLbSkillName = pUVar4;
        UtilityClass.SetActiveSafe(this.HDMBABNAMBK.mGoThis, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Miss");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.FDGFFPGECGF = pUVar4;
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("battle0037");
        pUVar4.text = LNENGBAHBKI;
        pGVar1 = this.FDGFFPGECGF.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        return;
    }

    public void _Init_b__20_0()
    {
        GameObject pGVar1;

        pGVar1 = this.KBAIKKALGIM.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.GOPLGLDLDDO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.JEDPACACOPO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        UtilityClass.SetActiveSafe(this.ACIDIJJMNLF.mGoThis, false);
        UtilityClass.SetActiveSafe(this.PCKAJMJCKCC.mGoThis, false);
        UtilityClass.SetActiveSafe(this.HDMBABNAMBK.mGoThis, false);
        pGVar1 = this.FDGFFPGECGF.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.GHFBFNBOAMI = false;
        this.LAKCHBIFDOA = 0;
        return;
    }

    public void ShowDamage(BattlePawn AJJEPFPPHON, DamageStr JLEKDMHMOMJ)
    {
        string pSVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        Vector3 VVar4;
        int local_34;

        local_34 = (JLEKDMHMOMJ.mBossShieldDamageValue) + (JLEKDMHMOMJ.mDamageValue);
        if ((0) < (local_34))
        {
            this.FILHEECGAEO = AJJEPFPPHON;
            VVar4 = AJJEPFPPHON.GetCurrentPosition();
            this.BDBIMBDFEOI = VVar4;
            this.MoveToTarget();
            if ((JLEKDMHMOMJ.mIsCritical) == (false))
            {
                pGVar2 = this.JEDPACACOPO.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pUVar3 = this.JEDPACACOPO;
            }
            else
            {
                pGVar2 = this.PCKAJMJCKCC.mGoThis;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pUVar3 = this.PCKAJMJCKCC.mLbValue;
                pSVar1 = Inlined.FUN_024e6208(local_34, "N0");
                pUVar3.text = pSVar1;
                pUVar3 = this.PCKAJMJCKCC.mLbValueAdded;
            }
            pSVar1 = Inlined.FUN_024e6208(local_34, "N0");
            pUVar3.text = pSVar1;
            pGVar2 = this.KBAIKKALGIM.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            this.KBAIKKALGIM.Play(true);
            this.GHFBFNBOAMI = true;
        }
        return;
    }

    public void ShowText(BattlePawn AJJEPFPPHON, ref SpellTableStr PDJEHDKOFFI, int FGNBLEPEEJI)
    {
        int iVar1;
        GameObject pGVar2;
        string this_01;
        UILabel this_02;
        Color CVar7;
        Vector3 VVar8;
        SpellTableStr GStack_a8;

        this_01 = PDJEHDKOFFI.mSpellExplanationInDescriptionTableStr;
        iVar1 = this_01.Length;
        if ((0) < (iVar1))
        {
            this.LAKCHBIFDOA = FGNBLEPEEJI;
            this.FILHEECGAEO = AJJEPFPPHON;
            VVar8 = AJJEPFPPHON.GetCurrentPosition();
            this.BDBIMBDFEOI = VVar8;
            this.MoveToTarget();
            pGVar2 = this.GOPLGLDLDDO.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            this.GOPLGLDLDDO.text = this_01;
            this_02 = this.GOPLGLDLDDO;
            GStack_a8 = PDJEHDKOFFI;
            CVar7 = GetSpellColor(GStack_a8);
            this_02.color = CVar7;
            pGVar2 = this.KBAIKKALGIM.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            this.KBAIKKALGIM.Play(true);
            this.GHFBFNBOAMI = true;
        }
        return;
    }

    public bool IsPlaying(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        BattlePawn x;
        x = this.FILHEECGAEO;
        bVar1 = x == IGBLBAECHJP;
        if ((bVar1) && ((this.GHFBFNBOAMI) != (false)))
        {
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void Refresh()
    {
        GameObject pGVar1;

        pGVar1 = this.KBAIKKALGIM.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.GOPLGLDLDDO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.JEDPACACOPO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        UtilityClass.SetActiveSafe(this.ACIDIJJMNLF.mGoThis, false);
        UtilityClass.SetActiveSafe(this.PCKAJMJCKCC.mGoThis, false);
        UtilityClass.SetActiveSafe(this.HDMBABNAMBK.mGoThis, false);
        pGVar1 = this.FDGFFPGECGF.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.GHFBFNBOAMI = false;
        this.LAKCHBIFDOA = 0;
        return;
    }

    public void ShowAppliedSpell(BattlePawn AJJEPFPPHON, SpellTableStr JKAPBKMDFHI, int GJFGDJHLAGM, int FGNBLEPEEJI)
    {
        bool bVar1;
        string LNENGBAHBKI;
        GameObject pGVar3;
        UILabel pUVar4;
        float fVar6;
        float fVar7;
        Color CVar8;
        Vector3 VVar9;
        SpellTableStr GStack_b0;
        int iStack_64;

        iStack_64 = GJFGDJHLAGM;
        bVar1 = AJJEPFPPHON.IsDieState();
        if (!(bVar1))
        {
            this.LAKCHBIFDOA = FGNBLEPEEJI;
            this.FILHEECGAEO = AJJEPFPPHON;
            VVar9 = AJJEPFPPHON.GetCurrentPosition();
            fVar7 = VVar9.z;
            fVar6 = VVar9.y;
            this.BDBIMBDFEOI = VVar9;
            this.MoveToTarget();
            GStack_b0 = JKAPBKMDFHI;
            CVar8 = GetSpellColor(GStack_b0);
            if ((GJFGDJHLAGM) < (1))
            {
                pGVar3 = this.GOPLGLDLDDO.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                this.GOPLGLDLDDO.text = JKAPBKMDFHI.mSpellExplanationInDescriptionTableStr;
                pUVar4 = this.GOPLGLDLDDO;
            }
            else
            {
                pGVar3 = this.ACIDIJJMNLF.mGoThis;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pUVar4 = this.ACIDIJJMNLF.mLbName;
                pUVar4.text = JKAPBKMDFHI.mSpellExplanationInDescriptionTableStr;
                pUVar4 = this.ACIDIJJMNLF.mLbName;
                pUVar4.color = CVar8;
                pUVar4 = this.ACIDIJJMNLF.mLbValue;
                LNENGBAHBKI = Inlined.FUN_024e6208(iStack_64, "N0");
                pUVar4.text = LNENGBAHBKI;
                pUVar4 = this.ACIDIJJMNLF.mLbValue;
            }
            pUVar4.color = CVar8;
            pGVar3 = this.KBAIKKALGIM.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            this.KBAIKKALGIM.Play(true);
            this.GHFBFNBOAMI = true;
        }
        return;
    }

    public Color GetSpellColor(SpellTableStr JKAPBKMDFHI)
    {
        Color CVar1;
        float fVar2;
        float fVar3;
        float fVar4;
        Color local_20;

        if ((JKAPBKMDFHI.mCategoryTypeEnum01) == ESPELL_CATEGORY_TYPE_01.BUFF)
        {
            if ((JKAPBKMDFHI.mCategoryTypeEnum02) != ESPELL_CATEGORY_TYPE_02.HEAL)
            {
                fVar3 = 0.77f;
                fVar4 = 1.0f;
                fVar2 = 0.0f;
                local_20 = new(fVar2, fVar3, fVar4);
                CVar1 = local_20;
                return CVar1;
            }
        LAB_01ab935c:
            fVar2 = 0.15f;
            fVar3 = 0.98f;
        }
        else
        {
            if ((JKAPBKMDFHI.mCategoryTypeEnum01) != ESPELL_CATEGORY_TYPE_01.DEBUFF)
            {
                if ((JKAPBKMDFHI.mCategoryTypeEnum02) != ESPELL_CATEGORY_TYPE_02.HEAL)
                {
                    fVar2 = 0.88f;
                    fVar3 = fVar2;
                    fVar4 = fVar2;
                    local_20 = new(fVar2, fVar3, fVar4);
                    CVar1 = local_20;
                    return CVar1;
                }
                fVar2 = 0.15f;
                fVar3 = 0.98f;
                fVar4 = 0.01f;
                local_20 = new(fVar2, fVar3, fVar4);
                CVar1 = local_20;
                return CVar1;
            }
            fVar2 = 0.98f;
            fVar3 = 0.1f;
        }
        fVar4 = 0.01f;
        local_20 = new(fVar2, fVar3, fVar4);
        CVar1 = local_20;
        return CVar1;
    }

    public void ShowMiss(BattlePawn AJJEPFPPHON)
    {
        GameObject pGVar1;
        Vector3 VVar2;

        this.FILHEECGAEO = AJJEPFPPHON;
        VVar2 = AJJEPFPPHON.GetCurrentPosition();
        this.BDBIMBDFEOI.x = VVar2.x;
        this.BDBIMBDFEOI.y = VVar2.y;
        this.BDBIMBDFEOI.z = VVar2.z;
        this.MoveToTarget();
        pGVar1 = this.FDGFFPGECGF.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.KBAIKKALGIM.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.KBAIKKALGIM.Play(true);
        this.GHFBFNBOAMI = true;
        return;
    }

    public void ShowSpellStr(BattlePawn AJJEPFPPHON, string AGGGAEMKNJN, int FGNBLEPEEJI)
    {
        GameObject pGVar1;
        UILabel this_00;
        Vector3 VVar2;
        Color LNENGBAHBKI;

        this.LAKCHBIFDOA = FGNBLEPEEJI;
        this.FILHEECGAEO = AJJEPFPPHON;
        VVar2 = AJJEPFPPHON.GetCurrentPosition();
        this.BDBIMBDFEOI.x = VVar2.x;
        this.BDBIMBDFEOI.y = VVar2.y;
        this.BDBIMBDFEOI.z = VVar2.z;
        this.MoveToTarget();
        pGVar1 = this.GOPLGLDLDDO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.GOPLGLDLDDO.text = AGGGAEMKNJN;
        this_00 = this.GOPLGLDLDDO;
        LNENGBAHBKI = Color.white;
        this_00.color = LNENGBAHBKI;
        pGVar1 = this.KBAIKKALGIM.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.KBAIKKALGIM.Play(true);
        this.GHFBFNBOAMI = true;
        return;
    }

    public void ShowSkillName(BattlePawn AJJEPFPPHON, BattlePawnSkillStr JLAEHBJFNMH)
    {
        GameObject pGVar1;
        string BGJPPJGAGKJ;
        UILabel this_00;
        UISprite AFGHGGHIJIN;
        Vector3 VVar2;

        this.FILHEECGAEO = AJJEPFPPHON;
        VVar2 = AJJEPFPPHON.GetCurrentPosition();
        this.BDBIMBDFEOI = VVar2;
        this.MoveToTarget();
        BGJPPJGAGKJ = JLAEHBJFNMH.mIconNameStr;
        AFGHGGHIJIN = this.HDMBABNAMBK.mSpIcon;
        UIUtilityClass.SetSprite(BGJPPJGAGKJ, AFGHGGHIJIN);
        this_00 = this.HDMBABNAMBK.mLbSkillName;
        this_00.text = JLAEHBJFNMH.mNameStr;
        pGVar1 = this.HDMBABNAMBK.mGoThis;
        pGVar1 = pGVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.KBAIKKALGIM.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.KBAIKKALGIM.Play(true);
        this.GHFBFNBOAMI = true;
        return;
    }
}