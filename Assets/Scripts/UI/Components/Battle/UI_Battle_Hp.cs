using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_Hp : MonoBehaviour
{
    private int _BMEKKHBMEKE_k__BackingField;
    private Camera NPOOICPFOPE;
    private UIProgressBar MMPCGBINFHM;
    private UIProgressBar JNLPDNHPKHJ;
    private UIProgressBar OGLFBDOFAGG;
    private Coroutine DCJJHKOJOOC;
    private Coroutine KNGEFCBLFFK;
    private Coroutine GOKANINJKAI;
    private int IOEECAEDGCN;
    private UILabel JNOCGLGJCKH;
    private eSTATE LLADDCOAGMM;
    private UIGrid PIFHMENBJFO;
    private UIProgressBar KCKDADJIIEE;
    private UIProgressBar HEKCNONGMIP;
    private int MDAIDABPPII;
    private UI_Battle_AppliedSpell[] PIOLBHIEADE;
    private UISprite JBJIJDCLABK;
    private UISprite MDBBBFEGPKI;
    private UIPanel DIPAEFNKOJG;
    private GameDefine.EPARTY_TYPE ENOPNKFCNGD;
    private GameObject NJKNBGPHDNC;
    private UISprite CFDPECDBBDP;
    private UISprite CBMKGGDGOED;
    private UILabel NDCOKMFJDHP;
    private UILabel IPJDENIPENB;
    private GameObject JAANCOBJGKH;
    private UILabel NANLNGMJAPP;
    private GameObject[] PJMNDMOGJFP;
    private SpellEffect IHMODADJDMK;
    private UIPlayTween PIIGDBGAGHG;
    private Queue<Action> NKFEPELACOL;
    private WaitForSeconds PCAIJDCGBAI;
    private WaitForSeconds MJKDDLKKNDP;
    private Transform HBGAMOKOHOE;
    private GameObject PICOLKHDPEI;
    private GameObject CFJGOMFPPOP;
    private GameObject LGIHHKGHMEA;
    private UILabel GNGNHJCEIIG;
    private UILabel OALIDDKJODG;
    private UILabel LBJOFAHHBBK;
    private UILabel BJMHGFOIIJI;
    private UILabel CMKNOLDNGBB;
    private UILabel AMHAENFLHPD;
    private UILabel FOPHIPBCEGE;
    private UILabel EOOKGMPLPLG;
    private UILabel BAOCLBPCOKF;
    private UILabel ICNJIEFMHCB;
    private GameObject PADDKGCHLAF;
    private UILabel NCABGAFLHPJ;
    private GameObject NCFLDDDPIDE;
    private UILabel FPHOFBGECDE;
    private UILabel LHGBFDFLIFC;
    private bool _EHMACIIIMED_k__BackingField;

    public int mBattlePawnUID
    {
        get => _BMEKKHBMEKE_k__BackingField;
    }

    public bool mIsStrike
    {
        get => _EHMACIIIMED_k__BackingField;
        set => _EHMACIIIMED_k__BackingField = value;
    }

    public struct SpellEffect
    {
        public UIPlayTween mPt;
        public UISprite mSpIcon;
    }

    public enum eSTATE
    {
        _1 = 0,
        _2 = 1,
        _3 = 2,
        _4 = 3
    }

    public void OnDisable()
    {
        bool bVar1;
        UnityEngine.Object pOVar2;
        GameObject pGVar3;
        UIPlayTween pUVar4;

        this.StopAllCoroutines();
        pUVar4 = this.IHMODADJDMK.mPt;
        bVar1 = pUVar4 != null;
        if (bVar1)
        {
            pUVar4 = this.IHMODADJDMK.mPt;
            pOVar2 = pUVar4.gameObject;
            bVar1 = pOVar2 != null;
            if (bVar1)
            {
                pUVar4 = this.IHMODADJDMK.mPt;
                pGVar3 = pUVar4.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                this.NKFEPELACOL.Clear();
            }
        }
        pUVar4 = this.PIIGDBGAGHG;
        bVar1 = pUVar4 != null;
        if (bVar1)
        {
            pOVar2 = this.PIIGDBGAGHG.gameObject;
            bVar1 = pOVar2 != null;
            if (bVar1)
            {
                pGVar3 = this.PIIGDBGAGHG.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                return;
            }
        }
        return;
    }

    public void Update()
    {
        bool bVar1;
        int iVar2;
        GameObject this_00;
        Action this_01;
        UIPlayTween this_02;

        iVar2 = this.NKFEPELACOL.Count;
        if ((0) < (iVar2))
        {
            this_02 = this.IHMODADJDMK.mPt;
            this_00 = this_02.gameObject;
            bVar1 = this_00.activeSelf;
            if (!(bVar1))
            {
                this_01 = this.NKFEPELACOL.Dequeue();
                this_01.Invoke();
                return;
            }
        }
        return;
    }

    public void OnDestroy()
    {
        bool bVar1;
        UnityEngine.Object obj;
        int uVar3;
        UI_Battle_AppliedSpell[] pUVar4;
        GameObject[] pGVar5;
        UIPlayTween pUVar6;
        int uVar7;

        this.StopAllCoroutines();
        pUVar4 = this.PIOLBHIEADE;
        this.JNOCGLGJCKH = null;
        this.MMPCGBINFHM = null;
        this.NPOOICPFOPE = null;
        this.OGLFBDOFAGG = null;
        this.JNLPDNHPKHJ = null;
        this.KCKDADJIIEE = null;
        this.HEKCNONGMIP = null;
        this.PIFHMENBJFO = null;
        if (((pUVar4) != (null)))
        {
            uVar3 = pUVar4.Length;
            if (uVar3 > 0)
            {
                uVar7 = 0;
                while (true)
                {
                    pUVar4[uVar7] = null;
                    if ((uVar3 - 1) == (uVar7))
                    {
                        break;
                    }
                    pUVar4 = this.PIOLBHIEADE;
                    uVar7 = (uVar7) + (1);
                }
            }
        }
        pGVar5 = this.PJMNDMOGJFP;
        this.DIPAEFNKOJG = null;
        this.MDBBBFEGPKI = null;
        this.JBJIJDCLABK = null;
        this.NANLNGMJAPP = null;
        this.JAANCOBJGKH = null;
        this.IPJDENIPENB = null;
        this.NDCOKMFJDHP = null;
        this.CBMKGGDGOED = null;
        this.CFDPECDBBDP = null;
        this.NJKNBGPHDNC = null;
        if (((pGVar5) != (null)))
        {
            uVar3 = pGVar5.Length;
            if (uVar3 > 0)
            {
                uVar7 = 0;
                while (true)
                {
                    pGVar5[uVar7] = null;
                    if ((uVar3 - 1) == (uVar7))
                    {
                        break;
                    }
                    pGVar5 = this.PJMNDMOGJFP;
                    uVar7 = (uVar7) + (1);
                }
            }            
        }
        this.IHMODADJDMK.mSpIcon = null;
        pUVar6 = this.IHMODADJDMK.mPt;
        bVar1 = pUVar6 != null;
        if (bVar1)
        {
            pUVar6 = this.IHMODADJDMK.mPt;
            obj = pUVar6.gameObject;
            Destroy(obj);
            this.IHMODADJDMK.mPt = null;
        }
        this.PIIGDBGAGHG = null;
        this.NKFEPELACOL.Clear();
        this.NKFEPELACOL = null;
        this.LGIHHKGHMEA = new();
        return;
    }

    public UI_Battle_Hp()
    {
        NKFEPELACOL = new();
        PCAIJDCGBAI = new(0.0f);
        MJKDDLKKNDP = new(0.0f);
    }

    public void Init(BattlePawn IGBLBAECHJP, Camera ABNFLBGGMOM)
    {
        bool bVar1;
        int iVar2;
        EPARTY_TYPE GVar3;
        UI_Battle_Hp.eSTATE UVar4;
        Transform pTVar5;
        UIProgressBar pUVar6;
        UIProgressBar pUVar7;
        GameObject pGVar8;
        BattlePawnStatus this_00;
        UILabel pUVar9;
        UISprite pUVar10;
        UI_Battle_AppliedSpell[] pUVar11;
        UI_Battle_AppliedSpell pUVar12;
        UIPanel pUVar13;
        GameObject[] pGVar14;
        Transform pTVar15;
        string pSVar19;
        UIPlayTween pUVar23;
        uint uVar24;
        int local_6c;
        int local_68;
        uint local_64;

        iVar2 = IGBLBAECHJP.GetUID();
        this._BMEKKHBMEKE_k__BackingField = iVar2;
        this.NPOOICPFOPE = ABNFLBGGMOM;
        GVar3 = IGBLBAECHJP.GetPartyType();
        this.ENOPNKFCNGD = GVar3;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("GaugeFrame/Gauge");
        pUVar6 = pTVar5.GetComponent<UIProgressBar>();
        this.MMPCGBINFHM = pUVar6;
        SetHpColor(pUVar6, IGBLBAECHJP);
        this.MMPCGBINFHM.value = 1.0f;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("GaugeFrame/Gauge_Damaged");
        pUVar7 = pTVar5.GetComponent<UIProgressBar>();
        this.JNLPDNHPKHJ = pUVar7;
        pUVar7.value = 1.0f;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("GaugeFrame/Gauge_Curse");
        pUVar7 = pTVar5.GetComponent<UIProgressBar>();
        this.OGLFBDOFAGG = pUVar7;
        pUVar7.value = 1.0f;
        pGVar8 = this.OGLFBDOFAGG.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        this_00 = IGBLBAECHJP.GetStatus();
        iVar2 = this_00.GetHPValue_Origin();
        this.IOEECAEDGCN = iVar2;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Level_lavel");
        pUVar9 = pTVar5.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar9;
        iVar2 = IGBLBAECHJP.GetCurrentLevel();
        SetLevel(iVar2);
        UVar4 = GetState(IGBLBAECHJP);
        this.LLADDCOAGMM = UVar4;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Range/Normal");
        pUVar10 = pTVar5.GetComponent<UISprite>();
        this.JBJIJDCLABK = pUVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Range/Boss");
        pUVar10 = pTVar5.GetComponent<UISprite>();
        this.MDBBBFEGPKI = pUVar10;
        this.SetRange(IGBLBAECHJP, this.LLADDCOAGMM);
        this.SetEtcGauges(IGBLBAECHJP);
        pUVar11 = new UI_Battle_AppliedSpell[3];
        this.PIOLBHIEADE = pUVar11;
        uVar24 = 0;
        while (true)
        {
            if ((pUVar11.Length) <= (uVar24))
            {
                break;
            }
            pUVar11 = this.PIOLBHIEADE;
            pTVar5 = this.transform;
            local_64 = uVar24;
            pSVar19 = UtilityClass.StrFormat("Spells/Spell{0}", local_64.ToString());
            pTVar5 = pTVar5.Find(pSVar19);
            pGVar8 = pTVar5.gameObject;
            pUVar12 = pGVar8.AddComponent<UI_Battle_AppliedSpell>();
            pUVar11[uVar24] = pUVar12;
            pUVar11 = this.PIOLBHIEADE;
            pUVar11[uVar24].Init();
            pUVar11 = this.PIOLBHIEADE;
            pGVar8 = pUVar11[uVar24].gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pUVar11 = this.PIOLBHIEADE;
            uVar24 = (uVar24) + (1);
        }
        pUVar13 = this.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = pUVar13;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Spells/Etc");
        pGVar8 = pTVar5.gameObject;
        this.NJKNBGPHDNC = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Debuff");
        pUVar10 = pTVar5.GetComponent<UISprite>();
        this.CFDPECDBBDP = pUVar10;
        pGVar8 = pUVar10.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Debuff-boss");
        pUVar10 = pTVar5.GetComponent<UISprite>();
        this.CBMKGGDGOED = pUVar10;
        pGVar8 = pUVar10.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pGVar14 = new GameObject[5];
        this.PJMNDMOGJFP = pGVar14;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Invincible");
        pGVar14 = this.PJMNDMOGJFP;
        pTVar15 = pTVar5.Find("A-1");
        pGVar8 = pTVar15.gameObject;
        pGVar14[0] = pGVar8;
        pGVar14 = this.PJMNDMOGJFP;
        pTVar15 = pTVar5.Find("A-2");
        pGVar8 = pTVar15.gameObject;
        pGVar14[1] = pGVar8;
        pGVar14 = this.PJMNDMOGJFP;
        pTVar15 = pTVar5.Find("A-3");
        pGVar8 = pTVar15.gameObject;
        pGVar14[2] = pGVar8;
        pGVar14 = this.PJMNDMOGJFP;
        pTVar15 = pTVar5.Find("B-1");
        pGVar8 = pTVar15.gameObject;
        pGVar14[3] = pGVar8;
        pGVar14 = this.PJMNDMOGJFP;
        pTVar5 = pTVar5.Find("B-2");
        pGVar8 = pTVar5.gameObject;
        uVar24 = 0;
        pGVar14[4] = pGVar8;
        while (true)
        {
            if ((this.PJMNDMOGJFP.Length) <= (uVar24))
            {
                break;
            }
            pGVar14 = this.PJMNDMOGJFP;
            pGVar8 = pGVar14[uVar24];
            UtilityClass.SetActiveSafe(pGVar8, false);
            uVar24 = (uVar24) + (1);
        }
        pGVar8 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Uid_test");
        pUVar9 = pTVar5.GetComponent<UILabel>();
        this.NDCOKMFJDHP = pUVar9;
        pGVar8 = pUVar9.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Hp_test");
        pUVar9 = pTVar5.GetComponent<UILabel>();
        this.IPJDENIPENB = pUVar9;
        pGVar8 = pUVar9.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        bVar1 = EditorGameOption.ShowIngameCharUid;
        if (bVar1)
        {
            pGVar8 = this.NDCOKMFJDHP.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pUVar9 = this.NDCOKMFJDHP;
            local_68 = IGBLBAECHJP.GetUID();
            local_6c = IGBLBAECHJP.GetPartyUID();
            pSVar19 = UtilityClass.StrFormat("{0}({1})", local_68.ToString(), local_6c.ToString());
            pUVar9.text = pSVar19;
            pGVar8 = this.IPJDENIPENB.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
        }
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Attack");
        pGVar8 = pTVar5.gameObject;
        this.JAANCOBJGKH = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Buff_Debuff/Item");
        var pUVar7_Tween = pTVar5.GetComponent<UIPlayTween>();
        this.IHMODADJDMK.mPt = pUVar7_Tween;
        EventDelegate.Set(pUVar7_Tween.onFinished, _Init_b__64_0);
        pUVar23 = this.IHMODADJDMK.mPt;
        pTVar5 = pUVar23.transform;
        pTVar5 = pTVar5.Find("Icon");
        pUVar10 = pTVar5.GetComponent<UISprite>();
        pUVar23 = this.IHMODADJDMK.mPt;
        this.IHMODADJDMK.mSpIcon = pUVar10;
        pGVar8 = pUVar23.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Buff_Coop/Item");
        pUVar7_Tween = pTVar5.GetComponent<UIPlayTween>();
        this.PIIGDBGAGHG = pUVar7_Tween;
        pGVar8 = pUVar7_Tween.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        EventDelegate.Set(this.PIIGDBGAGHG.onFinished, _Init_b__64_1);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Label_HP");
        pUVar9 = pTVar5.GetComponent<UILabel>();
        this.NANLNGMJAPP = pUVar9;
        pSVar19 = IOEECAEDGCN.ToString();
        pUVar9.text = pSVar19;
        pGVar8 = this.NANLNGMJAPP.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_QA_Test_Ability");
        pGVar8 = pTVar5.gameObject;
        this.LGIHHKGHMEA = pGVar8;
        if ((pGVar8) != (null))
        {
            pTVar5 = pGVar8.transform;
            pTVar5 = pTVar5.Find("Label_HP/Label_Num01");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.GNGNHJCEIIG = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_HP/Label_Num02");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.OALIDDKJODG = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_Attact/Label_Num");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.LBJOFAHHBBK = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_Defense/Label_Num");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.BJMHGFOIIJI = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_PincerAttact/Label_Num");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.CMKNOLDNGBB = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_FatalityRate/Label_Num");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.AMHAENFLHPD = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_CriticalityDamage/Label_Num");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.FOPHIPBCEGE = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_Accuracy/Label_Num");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.EOOKGMPLPLG = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_Resistance/Label_Num");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.BAOCLBPCOKF = pUVar9;
            pTVar5 = this.LGIHHKGHMEA.transform;
            pTVar5 = pTVar5.Find("Label_CriticalResistance/Label_Num");
            pUVar9 = pTVar5.GetComponent<UILabel>();
            this.ICNJIEFMHCB = pUVar9;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("UI_QA_Test_Power");
            pGVar8 = pTVar5.gameObject;
            this.PADDKGCHLAF = pGVar8;
            if ((pGVar8) != (null))
            {
                pTVar5 = pGVar8.transform;
                pTVar5 = pTVar5.Find("Label_Power/Label_Num");
                pUVar9 = pTVar5.GetComponent<UILabel>();
                this.NCABGAFLHPJ = pUVar9;
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("UI_QA_Test_Shield");
                pGVar8 = pTVar5.gameObject;
                this.NCFLDDDPIDE = pGVar8;
                pTVar5 = pGVar8.transform;
                pTVar5 = pTVar5.Find("Label_HP");
                pUVar9 = pTVar5.GetComponent<UILabel>();
                this.FPHOFBGECDE = pUVar9;
                pTVar5 = this.NCFLDDDPIDE.transform;
                pTVar5 = pTVar5.Find("Label_Shield");
                pUVar9 = pTVar5.GetComponent<UILabel>();
                this.LHGBFDFLIFC = pUVar9;
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("Group_Autotarget");
                this.HBGAMOKOHOE = pTVar5;
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("Group_Autotarget/Player");
                pGVar8 = pTVar5.gameObject;
                this.PICOLKHDPEI = pGVar8;
                pGVar8.SetActive(false);
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("Group_Autotarget/Enemy");
                if ((pTVar5) != (null))
                {
                    pGVar8 = pTVar5.gameObject;
                    this.CFJGOMFPPOP = pGVar8;
                    pGVar8.SetActive(false);
                    if ((this.LGIHHKGHMEA) != (null))
                    {
                        this.LGIHHKGHMEA.SetActive(false);
                        return;
                    }
                }
            }
        }
    }

    public void SetLevel(int ABHFMFJJJKM)
    {
        TableManager this_00;
        string pSVar1;
        UILabel this_01;
        int local_24;

        this_01 = this.JNOCGLGJCKH;
        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription("battleready0021");
        local_24 = ABHFMFJJJKM;
        pSVar1 = UtilityClass.StrFormat(pSVar1, local_24);
        this_01.text = pSVar1;
        return;
    }


    public void SetHpColor(UIProgressBar ACLNDPOEAJK, BattlePawn IGBLBAECHJP)
    {
        EPARTY_TYPE GVar1;
        UIWidget pUVar2;
        UISprite this_00;
        string ppSVar3;
        GVar1 = IGBLBAECHJP.GetPartyType();
        if (GVar1 != (GameDefine.EPARTY_TYPE.USER))
        {
            GVar1 = IGBLBAECHJP.GetPartyType();
            if (GVar1 != (GameDefine.EPARTY_TYPE.USER_FRIEND))
            {
                GVar1 = IGBLBAECHJP.GetPartyType();
                if (GVar1 != (GameDefine.EPARTY_TYPE.ENEMY))
                {
                    GVar1 = IGBLBAECHJP.GetPartyType();
                    if (GVar1 != (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                    {
                        return;
                    }
                }
                pUVar2 = ACLNDPOEAJK.foregroundWidget;
                this_00 = pUVar2.GetComponent<UISprite>();
                ppSVar3 = "ui_in_battery_gauge_e";
                this_00.spriteName = ppSVar3;
                return;
            }
        }
        pUVar2 = ACLNDPOEAJK.foregroundWidget;
        this_00 = pUVar2.GetComponent<UISprite>();
        ppSVar3 = "ui_in_battery_gauge_p";
        this_00.spriteName = ppSVar3;
        return;
    }


    public UI_Battle_Hp.eSTATE GetState(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        int iVar3;
        UI_Battle_Hp.eSTATE UVar4;

        GVar2 = IGBLBAECHJP.GetCharacterTypeEnum();
        iVar3 = IGBLBAECHJP.GetAttackRangeTableID();
        if ((GVar2) == (GameDefine.ECHARACTER_TYPE.CHARACTER))
        {
            UVar4 = UI_Battle_Hp.eSTATE._1;
        }
        else
        {
            if ((GVar2) == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                bVar1 = IGBLBAECHJP.IsFixedMoveType();
                if (!(bVar1))
                {
                    return UI_Battle_Hp.eSTATE._2;
                }
            }
            else if (GVar2 == GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER)
            {
                if (((iVar3) - (100)) >= 0 && ((iVar3) - (100)) < (100))
                {
                    UVar4 = UI_Battle_Hp.eSTATE._1;
                    return UVar4;
                }
                iVar3 = IGBLBAECHJP.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((iVar3) == (1))
                {
                    return UI_Battle_Hp.eSTATE._3;
                }
            }
            UVar4 = UI_Battle_Hp.eSTATE._4;
        }
        return UVar4;
    }


    public void SetHp(BattlePawn IGBLBAECHJP, bool ALCIFLKIKBP)
    {
        EPARTY_TYPE bVar1;
        bool bVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        int iVar5;
        GameObject pGVar6;
        BattlePawnStatus pBVar7;
        IEnumerator pIVar8;
        Coroutine this_00;
        Coroutine pCVar9;
        string pSVar10;
        UILabel pUVar12;
        float fVar13;
        int iVar14;
        float MMIECIEEAOJ;
        int local_68;
        int local_64;

        pGVar6 = this.OGLFBDOFAGG.gameObject;
        bVar1 = this.ENOPNKFCNGD;
        GVar3 = IGBLBAECHJP.GetPartyType();
        UtilityClass.SetActiveSafe(pGVar6, (bVar1) != GVar3);
        pBVar7 = IGBLBAECHJP.GetStatus();
        iVar4 = pBVar7.GetHPValue_Current();
        iVar14 = this.IOEECAEDGCN;
        pBVar7 = IGBLBAECHJP.GetStatus();
        iVar5 = pBVar7.GetHPValue_Origin();
        if ((iVar14) == (iVar4))
        {
            fVar13 = (iVar4) / (float)(iVar5);
            this.MMPCGBINFHM.value = fVar13;
            this.JNLPDNHPKHJ.value = fVar13;
            this.OGLFBDOFAGG.value = fVar13;

            bVar2 = EditorGameOption.ShowIngameCharUid;
            if (bVar2)
            {
                pUVar12 = this.IPJDENIPENB;
                local_64 = iVar4;
                pBVar7 = IGBLBAECHJP.GetStatus();
                local_68 = pBVar7.GetHPValue_Origin();
                pSVar10 = UtilityClass.StrFormat("{0}/{1}", local_64.ToString(), local_68.ToString());
                pUVar12.text = pSVar10;
            }
            return;
        }
        iVar14 = this.IOEECAEDGCN;
        if ((this.DCJJHKOJOOC) != (null))
        {
            this.StopCoroutine(this.DCJJHKOJOOC);
            this.DCJJHKOJOOC = null;
        }
        if ((this.KNGEFCBLFFK) != (null))
        {
            this.StopCoroutine(this.KNGEFCBLFFK);
            this.KNGEFCBLFFK = null;
        }
        if ((this.GOKANINJKAI) != (null))
        {
            this.StopCoroutine(this.GOKANINJKAI);
            this.GOKANINJKAI = null;
        }
        fVar13 = (iVar4) / (float)(iVar5);
        if (ALCIFLKIKBP)
        {
            MMIECIEEAOJ = (iVar14) / (float)(iVar5);
            pGVar6 = this.gameObject;
            bVar2 = pGVar6.activeSelf;
            if (((MMIECIEEAOJ) <= (fVar13)) || (!(bVar2)))
            {
                this.MMPCGBINFHM.value = fVar13;
                this.JNLPDNHPKHJ.value = fVar13;
                this.OGLFBDOFAGG.value = fVar13;
            } else
            {
                pIVar8 = DoDamagedAni(this.MMPCGBINFHM, MMIECIEEAOJ, fVar13, 1.0f);
                this_00 = this.StartCoroutine(pIVar8);
                this.DCJJHKOJOOC = this_00;
                pIVar8 = DoDamagedAni(this.JNLPDNHPKHJ, MMIECIEEAOJ, fVar13, 0.5f);
                pCVar9 = this.StartCoroutine(pIVar8);
                this.KNGEFCBLFFK = pCVar9;
                pGVar6 = this.OGLFBDOFAGG.gameObject;
                bVar2 = pGVar6.activeSelf;
                if (bVar2)
                {
                    pIVar8 = DoDamagedAni(this.OGLFBDOFAGG, MMIECIEEAOJ, fVar13, 1.0f);
                    pCVar9 = this.StartCoroutine(pIVar8);
                    this.GOKANINJKAI = pCVar9;
                }
            }
        }
        else
        {
            this.MMPCGBINFHM.value = fVar13;
            this.JNLPDNHPKHJ.value = fVar13;
            this.OGLFBDOFAGG.value = fVar13;
        }
        this.IOEECAEDGCN = iVar4;
        pUVar12 = this.NANLNGMJAPP;
        pSVar10 = IOEECAEDGCN.ToString();
        pUVar12.text = pSVar10;
        bVar2 = EditorGameOption.ShowIngameCharUid;
        if (bVar2)
        {
            pUVar12 = this.IPJDENIPENB;
            local_64 = iVar4;
            pBVar7 = IGBLBAECHJP.GetStatus();
            local_68 = pBVar7.GetHPValue_Origin();
            pSVar10 = UtilityClass.StrFormat("{0}/{1}", local_64.ToString(), local_68.ToString());
            pUVar12.text = pSVar10;
        }
        return;
    }

    public IEnumerator DoDamagedAni(UIProgressBar pb, float fCurPer, float fNextPer, float fSpeed)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIProgressBar this_00;
        float fVar1;
        float fVar2;
        float fVar3;
        float BCLFKKDDFOJ = 0.0f;

        while (true)
        {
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
                BCLFKKDDFOJ = (fSpeed) * (((fCurPer) - (fNextPer)) * (1.428571f));
            }
            fVar1 = pb.value;
            this_00 = pb;
            if ((fVar1) <= (fNextPer))
            {
                if ((this_00) != (null))
                {
                    this_00.value = fNextPer;
                    yield break;
                }
            }
            fVar1 = this_00.value;
            fVar3 = BCLFKKDDFOJ;
            fVar2 = Time.deltaTime;
            this_00.value = (fVar1) - ((fVar3) * (fVar2));
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
        
    }

    public void ShowTargetMark(bool ONABENKMFJP)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.JAANCOBJGKH;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, ONABENKMFJP);
        return;
    }

    public void UpdateState()
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        GameObject BGPFPBHEKJL;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(this._BMEKKHBMEKE_k__BackingField, false);
        bVar1 = this_01 != null;
        if (bVar1)
        {
            bVar1 = this_01.IsDead();
            if (!(bVar1))
            {
                this.CheckPosition(this_01);
                return;
            }
        }
        this.IOEECAEDGCN = 0;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void _Init_b__64_0()
    {
        int iVar1;
        GameObject this_00;
        IEnumerator routine;
        WaitForSeconds BKCAGJDCLGP;
        UIPlayTween this_01;

        iVar1 = this.NKFEPELACOL.Count;
        this_01 = this.IHMODADJDMK.mPt;
        this_00 = this_01.gameObject;
        if ((iVar1) == (0))
        {
            BKCAGJDCLGP = this.MJKDDLKKNDP;
        }
        else
        {
            BKCAGJDCLGP = this.PCAIJDCGBAI;
        }
        routine = OffEffect(this_00, BKCAGJDCLGP);
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator OffEffect(GameObject KPABBBGBLAP, WaitForSeconds BKCAGJDCLGP)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject BGPFPBHEKJL;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                BGPFPBHEKJL = KPABBBGBLAP;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = BKCAGJDCLGP;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }

    }

    public void _Init_b__64_1()
    {
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.PIIGDBGAGHG.gameObject;
        routine = OffEffect(this_00, this.MJKDDLKKNDP);
        this.StartCoroutine(routine);
        return;
    }

    public void CheckPosition(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        int LNENGBAHBKI;
        int iVar2;
        Camera pCVar3;
        BattlePartyManager this_00;
        Transform this_01;
        Camera this_02;
        Vector3 VVar11;
        Vector3 VVar12;
        Vector3 value;

        pCVar3 = Camera.main;
        bVar1 = pCVar3 != null;
        if (bVar1)
        {
            if ((this._EHMACIIIMED_k__BackingField) == (false))
            {
                pCVar3 = null;
            }
            else
            {
                this_00 = BattlePartyManager.Instance;
                pCVar3 = this_00.GetCurSkillCamera();
            }
            bVar1 = pCVar3 == null;
            if (bVar1)
            {
                pCVar3 = Camera.main;
            }
            this_02 = this.NPOOICPFOPE;
            VVar12 = IGBLBAECHJP.GetCurrentPosition();
            VVar11 = IGBLBAECHJP.GetOffsetForUIDamage();
            VVar12 += VVar11;
            VVar12 = pCVar3.WorldToViewportPoint(VVar12);
            VVar12 = this_02.ViewportToWorldPoint(VVar12);
            this_01 = this.transform;
            value = VVar12;
            value.z = 0;
            this_01.position = value;
            LNENGBAHBKI = GetDepth(IGBLBAECHJP);
            iVar2 = this.DIPAEFNKOJG.depth;
            if ((LNENGBAHBKI) != (iVar2))
            {
                this.DIPAEFNKOJG.depth = LNENGBAHBKI;
                this.DIPAEFNKOJG.sortingOrder = LNENGBAHBKI;
                return;
            }
        }
        return;
    }

    public int GetDepth(BattlePawn IGBLBAECHJP)
    {
        Vector2 VVar1;
        VVar1 = IGBLBAECHJP.GetStandTile();
        return Mathf.FloorToInt((VVar1.x) + (((6.0f) - (VVar1.y)) * (5.0f)));
    }


    public void SetEtcGauges(BattlePawn IGBLBAECHJP)
    {
        Transform pTVar1;
        GameObject pGVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("EtcGauges");
        var pUVar2 = pTVar1.GetComponent<UIGrid>();
        this.PIFHMENBJFO = pUVar2;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("GaugeShield");
        var pUVar2_1 = pTVar1.GetComponent<UIProgressBar>();
        this.KCKDADJIIEE = pUVar2_1;
        pUVar2_1.value = 0.0f;
        pGVar3 = this.KCKDADJIIEE.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar1 = this.PIFHMENBJFO.transform;
        pTVar1 = pTVar1.Find("Gimic_turn");
        var pUVar2_2 = pTVar1.GetComponent<UIProgressBar>();
        this.HEKCNONGMIP = pUVar2_2;
        pGVar3 = pUVar2_2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        if ((this.LLADDCOAGMM) == eSTATE._3)
        {
            pGVar3 = this.HEKCNONGMIP.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            this.SetCoolTime(IGBLBAECHJP);
            return;
        }
        return;
    }

    public void SetRange(BattlePawn IGBLBAECHJP, UI_Battle_Hp.eSTATE DJGCFHHJPLL)
    {
        EPARTY_TYPE bVar1;
        ECHAR_ATTACK_RANGE_TYPE GVar2;
        EPARTY_TYPE KEKGGPKAPND;
        GameObject pGVar3;
        string pSVar4;
        UISprite pUVar5;
        pGVar3 = this.JBJIJDCLABK.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pGVar3 = this.MDBBBFEGPKI.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        if (DJGCFHHJPLL != eSTATE._2)
        {
            pUVar5 = this.JBJIJDCLABK;
            KEKGGPKAPND = IGBLBAECHJP.GetPartyType();
            pSVar4 = UIUtilityClass.GetSpriteName_PatternGimmik(KEKGGPKAPND);
        }
        else
        {
            if ((DJGCFHHJPLL) == (UI_Battle_Hp.eSTATE._2))
            {
                pUVar5 = this.MDBBBFEGPKI;
                GVar2 = IGBLBAECHJP.GetAttackRangeTypeEnum();
                pSVar4 = UIUtilityClass.GetSpriteName_Pattern(GVar2);
                pUVar5.spriteName = pSVar4;
                pUVar5 = this.MDBBBFEGPKI;
                pGVar3 = pUVar5.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                return;
            }
            if ((DJGCFHHJPLL) != (UI_Battle_Hp.eSTATE._1))
            {
                return;
            }
            pUVar5 = this.JBJIJDCLABK;
            GVar2 = IGBLBAECHJP.GetAttackRangeTypeEnum();
            bVar1 = this.ENOPNKFCNGD;
            pSVar4 = UIUtilityClass.GetSpriteName_Pattern_2(GVar2, bVar1, false);
        }
        pUVar5.spriteName = pSVar4;
        pUVar5 = this.JBJIJDCLABK;
        pGVar3 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        return;
    }

    public void SetCoolTime(BattlePawn IGBLBAECHJP)
    {
        EPARTY_TYPE GVar1;
        int iVar2;
        int iVar3;
        UIGrid pUVar4;
        UIProgressBar this_00;
        BattlePawnSkillStr GStack_190;
        BattlePawnSkillStr auStack_e8;

        auStack_e8 = new();
        if ((this.LLADDCOAGMM) == eSTATE._3)
        {
            GStack_190 = IGBLBAECHJP.GetNormalSkill(0, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            auStack_e8 = GStack_190;
            this_00 = this.HEKCNONGMIP;
            GVar1 = IGBLBAECHJP.GetPartyType();
            iVar2 = auStack_e8.mCoolTime_Origin;
            GVar1 = IGBLBAECHJP.GetPartyType();
            iVar3 = auStack_e8.mCoolTime_Origin;
            iVar3 = Mathf.Max(1, iVar3);
            this_00.value = ((iVar2) - auStack_e8.mCoolTime_Current) / (float)(iVar3);
            pUVar4 = this.PIFHMENBJFO;
            pUVar4.Reposition();
        }
        return;
    }

    public void SetShield(int KKFEJJCHOKI, bool OHEFFFCCAHP)
    {
        GameObject BGPFPBHEKJL;
        int iVar1;

        BGPFPBHEKJL = this.KCKDADJIIEE.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (KKFEJJCHOKI) != (0));
        if (OHEFFFCCAHP)
        {
            this.MDAIDABPPII = KKFEJJCHOKI;
            iVar1 = KKFEJJCHOKI;
        }
        else
        {
            iVar1 = this.MDAIDABPPII;
        }
        // this was originally just `KKFEJJCHOKI / iVar1`, which is obviously division by 0 in DestroyShield case.
        // however in ARM, division by zero returns 0 and just sets a flag for the error (not trapped by default).
        // this means this would work fine in the il2cpp-compiled ARM output, but not in x86 Windows Unity editor play.
        this.KCKDADJIIEE.value = iVar1 == 0 ? 0 : (KKFEJJCHOKI) / ((float)iVar1);
        return;
    }

    public void SetSpell(BattlePawn IGBLBAECHJP, bool ABGFFMBNPMC)
    {
        bool bVar1;
        int uVar2;
        TableManager this_00;
        bool uVar4;
        string value;
        int index;
        GameObject pGVar6;
        GameObject this_01;
        UISprite pUVar7;
        int uVar8;
        UI_Battle_AppliedSpell[] pUVar9;
        UI_Battle_AppliedSpell pUVar10;
        AppliedSpellStr GStack_5f8;
        AppliedSpellStr GStack_440;
        List<AppliedSpellStr> method_00;
        AppliedSpellStr auStack_288;
        SpellResourceTableStr auStack_288_rsc;
        SpellResourceTableStr? NStack_d0;

        NStack_d0 = new();
        this.SetHp(IGBLBAECHJP, true);
        method_00 = UIUtilityClass.GetSortedAppliedSpells(IGBLBAECHJP);
        this.SetRange(IGBLBAECHJP, this.LLADDCOAGMM);
        uVar8 = 0;
        while (true)
        {
            if ((this.PIOLBHIEADE.Length) <= (uVar8))
            {
                break;
            }
            pUVar9 = this.PIOLBHIEADE;
            pGVar6 = pUVar9[uVar8].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar8 = (uVar8) + (1);
        }
        pGVar6 = this.NJKNBGPHDNC;
        UtilityClass.SetActiveSafe(pGVar6, false);
        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("103003");
        index = 0;
        uVar8 = 0;
        if (bVar1)
        {
            while (true)
            {
                uVar2 = method_00.Count;
                if ((uVar2) <= (index))
                {
                    break;
                }
                if ((2) < (uVar8))
                {
                    this_01 = this.NJKNBGPHDNC;
                    UtilityClass.SetActiveSafe(this_01, true);
                    NStack_d0 = GetSpellTableByPriority(method_00);
                    pGVar6 = this.CFDPECDBBDP.gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, false);
                    pGVar6 = this.CBMKGGDGOED.gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, false);
                    uVar4 = NStack_d0.HasValue;
                    if (uVar4)
                    {
                        if ((this.LLADDCOAGMM) == eSTATE._2)
                        {
                            pGVar6 = this.CBMKGGDGOED.gameObject;
                            UtilityClass.SetActiveSafe(pGVar6, true);
                            pUVar7 = this.CBMKGGDGOED;
                            auStack_288_rsc = NStack_d0.Value;
                            pUVar7.spriteName = auStack_288_rsc.mSubIconRsc;
                            pUVar7 = this.CBMKGGDGOED;
                        }
                        else
                        {
                            pGVar6 = this.CFDPECDBBDP.gameObject;
                            UtilityClass.SetActiveSafe(pGVar6, true);
                            pUVar7 = this.CFDPECDBBDP;
                            auStack_288_rsc = NStack_d0.Value;
                            pUVar7.spriteName = auStack_288_rsc.mSubIconRsc;
                            pUVar7 = this.CFDPECDBBDP;
                        }
                        value = pUVar7.spriteName;
                        bVar1 = string.IsNullOrEmpty(value);
                        pUVar7.enabled = !bVar1;
                    }
                    this.SetInvincible(method_00);
                    this.SetPriorityPos();
                    return;
                }
                auStack_288 = method_00[index];
                if ((0) < (auStack_288.mKeepTurn_Current))
                {
                    auStack_288 = method_00[index];
                    if ((auStack_288.mKeepTurn_Origin) < (100))
                    {
                        pUVar9 = this.PIOLBHIEADE;
                        pUVar10 = pUVar9[uVar8];
                        auStack_288 = method_00[index];
                        GStack_5f8 = auStack_288;
                        bVar1 = pUVar10.SetData(GStack_5f8, null);
                        pUVar9 = this.PIOLBHIEADE;
                        pGVar6 = pUVar9[uVar8].gameObject;
                        UtilityClass.SetActiveSafe(pGVar6, true);
                        uVar8 = (uVar8) + (1);
                    }
                }
                index = (index) + (1);
            }
        }
        else
        {
            while (true)
            {
                uVar2 = method_00.Count;
                if ((uVar2) <= (index))
                {
                    break;
                }
                if ((2) < (uVar8))
                {
                    this_01 = this.NJKNBGPHDNC;
                    UtilityClass.SetActiveSafe(this_01, true);
                    NStack_d0 = GetSpellTableByPriority(method_00);
                    pGVar6 = this.CFDPECDBBDP.gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, false);
                    pGVar6 = this.CBMKGGDGOED.gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, false);
                    uVar4 = NStack_d0.HasValue;
                    if (uVar4)
                    {
                        if ((this.LLADDCOAGMM) == eSTATE._2)
                        {
                            pGVar6 = this.CBMKGGDGOED.gameObject;
                            UtilityClass.SetActiveSafe(pGVar6, true);
                            pUVar7 = this.CBMKGGDGOED;
                            auStack_288_rsc = NStack_d0.Value;
                            pUVar7.spriteName = auStack_288_rsc.mSubIconRsc;
                            pUVar7 = this.CBMKGGDGOED;
                        }
                        else
                        {
                            pGVar6 = this.CFDPECDBBDP.gameObject;
                            UtilityClass.SetActiveSafe(pGVar6, true);
                            pUVar7 = this.CFDPECDBBDP;
                            auStack_288_rsc = NStack_d0.Value;
                            pUVar7.spriteName = auStack_288_rsc.mSubIconRsc;
                            pUVar7 = this.CFDPECDBBDP;
                        }
                        value = pUVar7.spriteName;
                        bVar1 = string.IsNullOrEmpty(value);
                        pUVar7.enabled = !bVar1;
                    }
                    this.SetInvincible(method_00);
                    this.SetPriorityPos();
                    return;
                }
                auStack_288 = method_00[index];
                if ((0) < (auStack_288.mKeepTurn_Current))
                {
                    auStack_288 = method_00[index];
                    if ((auStack_288.mKeepTurn_Origin) < (100))
                    {
                        pUVar9 = this.PIOLBHIEADE;
                        pUVar10 = pUVar9[uVar8];
                        auStack_288 = method_00[index];
                        GStack_440 = auStack_288;
                        bVar1 = pUVar10.SetData(GStack_440, null);
                        if (bVar1)
                        {
                            pUVar9 = this.PIOLBHIEADE;
                            pGVar6 = pUVar9[uVar8].gameObject;
                            UtilityClass.SetActiveSafe(pGVar6, true);
                            uVar8 = (uVar8) + (1);
                        }
                    }
                }
                index = (index) + (1);
            }
        }
        NStack_d0 = GetSpellTableByPriority(method_00);
        pGVar6 = this.CFDPECDBBDP.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, false);
        pGVar6 = this.CBMKGGDGOED.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, false);
        uVar4 = NStack_d0.HasValue;
        if (uVar4)
        {
            if ((this.LLADDCOAGMM) == eSTATE._2)
            {
                pGVar6 = this.CBMKGGDGOED.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar7 = this.CBMKGGDGOED;
                auStack_288_rsc = NStack_d0.Value;
                pUVar7.spriteName = auStack_288_rsc.mSubIconRsc;
                pUVar7 = this.CBMKGGDGOED;
            }
            else
            {
                pGVar6 = this.CFDPECDBBDP.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar7 = this.CFDPECDBBDP;
                auStack_288_rsc = NStack_d0.Value;
                pUVar7.spriteName = auStack_288_rsc.mSubIconRsc;
                pUVar7 = this.CFDPECDBBDP;
            }
            value = pUVar7.spriteName;
            bVar1 = string.IsNullOrEmpty(value);
            pUVar7.enabled = !bVar1;
        }
        this.SetInvincible(method_00);
        this.SetPriorityPos();
        return;
    }

    public void ShowSpellEffect(SpellTableStr PDJEHDKOFFI)
    {
        bool bVar1;
        TableManager this_01;
        Queue<Action> this_03;
        SpellResourceTableStr GStack_98;

        this_01 = TableManager.Instance;
        GStack_98 = this_01.GetSpellResourceTableBySpellTableID(PDJEHDKOFFI.mTableID);
        bVar1 = string.IsNullOrEmpty(GStack_98.mSpecial_effect);
        if (!(bVar1))
        {
            this_03 = this.NKFEPELACOL;
            // binds: GStack_98
            this_03.Enqueue(() =>
            {
                GameObject BGPFPBHEKJL;
                string BGJPPJGAGKJ;
                UIPlayTween pUVar1;
                UISprite AFGHGGHIJIN;
                SpellResourceTableStr spellRscTable = GStack_98;

                pUVar1 = this.IHMODADJDMK.mPt;
                BGPFPBHEKJL = pUVar1.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                pUVar1 = this.IHMODADJDMK.mPt;
                pUVar1.Play(true);
                BGJPPJGAGKJ = spellRscTable.mSpecial_effect;
                AFGHGGHIJIN = this.IHMODADJDMK.mSpIcon;
                UIUtilityClass.SetSprite(BGJPPJGAGKJ, AFGHGGHIJIN);
                return;
            });
        }
        return;
    }

    public void SetInvincible(List<AppliedSpellStr> JINIIEMNGFK)
    {
        bool bVar2;
        bool bVar3;
        int iVar4;
        GameObject pGVar5;
        int cVar7;
        GameObject[] pGVar8;
        int index;
        uint uVar9;
        AppliedSpellStr GStack_208;

        index = 0;
        do
        {
            iVar4 = JINIIEMNGFK.Count;
            if ((iVar4) <= (index))
            {
                bVar2 = false;
                goto LAB_01b6d8fc;
            }
            GStack_208 = JINIIEMNGFK[index];
            index = (index) + (1);
        } while ((GStack_208.mSpellInfo.mTypeEnum) != ESPELL_TYPE.INVINCIBLE);
        bVar2 = true;
    LAB_01b6d8fc:
        uVar9 = 0;
        while (true)
        {
            if ((this.PJMNDMOGJFP.Length) <= (uVar9))
            {
                break;
            }
            pGVar8 = this.PJMNDMOGJFP;
            pGVar5 = pGVar8[uVar9];
            UtilityClass.SetActiveSafe(pGVar5, false);
            uVar9 = (uVar9) + (1);
        }
        if (bVar2)
        {
            pGVar5 = this.KCKDADJIIEE.gameObject;
            bVar2 = pGVar5.activeSelf;
            pGVar5 = this.HEKCNONGMIP.gameObject;
            bVar3 = pGVar5.activeSelf;
            cVar7 = 1;
            if (bVar2)
            {
                cVar7 = 2;
            }
            if (!(bVar3))
            {
                cVar7 = bVar2 ? 1 : 0;
            }
            if ((this.LLADDCOAGMM) == eSTATE._2)
            {
                pGVar8 = this.PJMNDMOGJFP;
                if ((cVar7) == 0)
                {
                    pGVar5 = pGVar8[3];
                }
                else
                {
                    pGVar5 = pGVar8[4];
                }
            }
            else if (cVar7 == 0)
            {
                pGVar8 = this.PJMNDMOGJFP;
                pGVar5 = pGVar8[0];
            }
            else
            {
                pGVar8 = this.PJMNDMOGJFP;
                if ((cVar7) == 1)
                {
                    pGVar5 = pGVar8[1];
                }
                else
                {
                    pGVar5 = pGVar8[2];
                }
            }
            UtilityClass.SetActiveSafe(pGVar5, true);
        }
        return;
    }

    public void SetPriorityPos()
    {
        bool bVar1;
        GameObject this_00;
        UI_Battle_AppliedSpell[] pUVar3;
        uint uVar4;
        Vector3 VVar6;
        float uVar5;

        VVar6 = this.HBGAMOKOHOE.localPosition;
        uVar4 = 0;
        do
        {
            uVar5 = 30;
            if ((this.PIOLBHIEADE.Length) <= (uVar4))
            {
                break;
            }
            pUVar3 = this.PIOLBHIEADE;
            this_00 = pUVar3[uVar4].gameObject;
            bVar1 = this_00.activeSelf;
            uVar4 = (uVar4) + (1);
            uVar5 = 58;
        } while (!(bVar1));
        if ((this.HBGAMOKOHOE) != (null))
        {
            VVar6.y = uVar5;
            this.HBGAMOKOHOE.localPosition = VVar6;
            return;
        }
    }

    public void ResetPriority()
    {
        this.PICOLKHDPEI.SetActive(false);
        this.CFJGOMFPPOP.SetActive(false);
        return;
    }

    public SpellResourceTableStr? GetSpellTableByPriority(List<AppliedSpellStr> JINIIEMNGFK)
    {
        int iVar1;
        int iVar2;
        bool uVar3;
        int index;
        SpellResourceTableStr? auStack_138 = null;
        SpellResourceTableStr pGVar4;
        SpellResourceTableStr local_360_rsc;

        index = 0;
        do
        {
            iVar2 = JINIIEMNGFK.Count;
            if ((iVar2) <= (index))
            {
                return auStack_138;
            }
            var local_360 = JINIIEMNGFK[index];
            iVar1 = local_360.mResourceTable.mSubIconPriority;
            uVar3 = auStack_138.HasValue;
            if (((iVar1) < (1)) || uVar3)
            {
                uVar3 = auStack_138.HasValue;
                if (uVar3)
                {
                    local_360_rsc = auStack_138.Value;
                    if (local_360_rsc.mSubIconPriority < iVar1)
                    {
                        local_360 = JINIIEMNGFK[index];
                        pGVar4 = local_360.mResourceTable;
                        Inlined.FUN_024103b8(ref auStack_138, pGVar4);
                        index = index + 1;
                        continue;
                    }
                }
            }
            else
            {
                local_360_rsc = new();
                pGVar4 = local_360_rsc;
                Inlined.FUN_024103b8(ref auStack_138, pGVar4);
            }
            index = (index) + (1);
        } while (true);
    }

    public void ShowHpText(bool ONABENKMFJP)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.NANLNGMJAPP.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, ONABENKMFJP);
        return;
    }

    public void SetPriority(BattlePawn IGBLBAECHJP)
    {
        EPARTY_TYPE GVar1;
        GameObject this_00;

        GVar1 = IGBLBAECHJP.GetPartyType();
        if (GVar1 == (GameDefine.EPARTY_TYPE.USER))
        {
            this.PICOLKHDPEI.SetActive(true);
            this_00 = this.CFJGOMFPPOP;
        }
        else
        {
            GVar1 = IGBLBAECHJP.GetPartyType();
            if (GVar1 == (GameDefine.EPARTY_TYPE.USER_FRIEND))
            {
                this.PICOLKHDPEI.SetActive(true);
                this_00 = this.CFJGOMFPPOP;
                this_00.SetActive(false);
                this.SetPriorityPos();
                return;
            }
            GVar1 = IGBLBAECHJP.GetPartyType();
            if (GVar1 != (GameDefine.EPARTY_TYPE.ENEMY))
            {
                GVar1 = IGBLBAECHJP.GetPartyType();
                if (GVar1 != (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                {
                    this.SetPriorityPos();
                    return;
                }
            }
            this.CFJGOMFPPOP.SetActive(true);
            this_00 = this.PICOLKHDPEI;
        }
        this_00.SetActive(false);
        this.SetPriorityPos();
        return;
    }

    public void ShowCoopAtt()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.PIIGDBGAGHG.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.PIIGDBGAGHG.Play(true);
        return;
    }
}