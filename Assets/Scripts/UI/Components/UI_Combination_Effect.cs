using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using static AnimationEvent;
using static GameDefine;

public class UI_Combination_Effect : MonoBehaviour
{
    public UI_Combination AIAFDKEOLHE;
    private ECAMERA_STATE FCKJPOKDPIN;
    private ECHARACTER_STATE PFOBMCHBEFJ;
    private Animator KEHELJDFEPA;
    private Animator DONJPBKDKDO;
    private Dictionary<ECAMERA_STATE, int> DKLFPOMGJGH;
    private Dictionary<ECHARACTER_STATE, int> EHLGFBJBDBC;
    private const float NKKJEJPOPLK = 0.02f;
    public GameObject _GKHDJBCBNFH_k__BackingField;
    private Transform LMACHGBNMMO;
    private bool HCFKOPLCNIH;
    private bool AHNGAGENLME;
    private GameObject OMLMADJNFBE;
    private GameObject AIADEJCFMEG;
    private RuntimeAnimatorController HHFKAAIMHEL;
    private RuntimeAnimatorController EPLNPHHHLJE;
    private GameObject NCJFGBECPMI;
    private EffectData AMLFKDCKNBJ;
    private EffectData BMHPJFOBKDF;
    private Vector3 FAJKIBKMCIB;
    public bool mIsTest;

    public enum ECAMERA_STATE
    {
        READY = 0,
        END = 1,
        APPEAR = 2,
        PLAY = 3,
        RESULT_END = 4
    }

    public enum ECHARACTER_STATE
    {
        READY = 0,
        APPEAR = 1,
        RESULT_APPEAR = 2,
        IDLE = 3,
        STAND = 4
    }

    public void Awake()
    {
        int iVar1;
        Transform pTVar2;
        EffectData pEVar3;
        GameObject pGVar4;
        Dictionary<ECAMERA_STATE, int> pDVar5;
        Dictionary<ECHARACTER_STATE, int> pDVar6;
        Animator this_00;
        RuntimeAnimatorController pRVar7;
        Vector3 VVar8;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("model_root");
        this.LMACHGBNMMO = pTVar2;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("effect_root/end/bg_root");
        pEVar3 = pTVar2.GetComponent<EffectData>();
        this.AMLFKDCKNBJ = pEVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("effect_root/end/fx_root");
        pEVar3 = pTVar2.GetComponent<EffectData>();
        this.BMHPJFOBKDF = pEVar3;
        pEVar3 = this.AMLFKDCKNBJ;
        VVar8 = Vector3.zero;
        pEVar3.Play(1.0f, VVar8, false, null);
        this.AMLFKDCKNBJ.ShowHide();
        pEVar3 = this.BMHPJFOBKDF;
        VVar8 = Vector3.zero;
        pEVar3.Play(1.0f, VVar8, false, null);
        this.BMHPJFOBKDF.ShowHide();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("model_root/combination_gem");
        pGVar4 = pTVar2.gameObject;
        this.OMLMADJNFBE = pGVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("model_root/root");
        pGVar4 = pTVar2.gameObject;
        this.AIADEJCFMEG = pGVar4;
        pGVar4.SetActive(false);
        this.AIADEJCFMEG.SetActive(true);
        pDVar5 = new();
        this.DKLFPOMGJGH = pDVar5;
        iVar1 = Animator.StringToHash("Base Layer.ready");
        pDVar5.Add(ECAMERA_STATE.READY, iVar1);
        pDVar5 = this.DKLFPOMGJGH;
        iVar1 = Animator.StringToHash("Base Layer.end");
        pDVar5.Add(ECAMERA_STATE.END, iVar1);
        pDVar5 = this.DKLFPOMGJGH;
        iVar1 = Animator.StringToHash("Base Layer.appear");
        pDVar5.Add(ECAMERA_STATE.APPEAR, iVar1);
        pDVar5 = this.DKLFPOMGJGH;
        iVar1 = Animator.StringToHash("Base Layer.play");
        pDVar5.Add(ECAMERA_STATE.PLAY, iVar1);
        pDVar5 = this.DKLFPOMGJGH;
        iVar1 = Animator.StringToHash("Base Layer.end");
        pDVar5.Add(ECAMERA_STATE.RESULT_END, iVar1);
        pDVar6 = new();
        this.EHLGFBJBDBC = pDVar6;
        iVar1 = Animator.StringToHash("Base Layer.ready");
        pDVar6.Add(ECHARACTER_STATE.READY, iVar1);
        pDVar6 = this.EHLGFBJBDBC;
        iVar1 = Animator.StringToHash("Base Layer.appear");
        pDVar6.Add(ECHARACTER_STATE.APPEAR, iVar1);
        pDVar6 = this.EHLGFBJBDBC;
        iVar1 = Animator.StringToHash("Base Layer.result_appear");
        pDVar6.Add(ECHARACTER_STATE.RESULT_APPEAR, iVar1);
        pDVar6 = this.EHLGFBJBDBC;
        iVar1 = Animator.StringToHash("Base Layer.idle");
        pDVar6.Add(ECHARACTER_STATE.IDLE, iVar1);
        pDVar6 = this.EHLGFBJBDBC;
        iVar1 = Animator.StringToHash("Base Layer.stand");
        pDVar6.Add(ECHARACTER_STATE.STAND, iVar1);
        this.FCKJPOKDPIN = 0;
        this.PFOBMCHBEFJ = 0;
        pTVar2 = this.transform;
        this_00 = pTVar2.GetComponent<Animator>();
        this.KEHELJDFEPA = this_00;
        pRVar7 = this_00.runtimeAnimatorController;
        this.HHFKAAIMHEL = pRVar7;
        return;
    }

    public void Update()
    {
        this.UpdateCameraAnimation();
        this.UpdateCharacterAnimation();
        return;
    }

    public UI_Combination_Effect()
    {
        Vector3 VVar1;

        VVar1 = Vector3.one;
        this.FAJKIBKMCIB.x = VVar1.x;
        this.FAJKIBKMCIB.y = VVar1.y;
        this.FAJKIBKMCIB.z = VVar1.z;
        return;
    }

    public void ShowAppearance(int DJEALHEMHFO)
    {
        Vector3 value;
        bool bVar1;
        int iVar2;
        TableManager this_00;
        UPResourceManager pUVar3;
        GameObject pMVar4;
        Animator this_01;
        char[] pCVar5;
        string[] pSVar7;
        string[] pSVar8;
        StringBuilder this_02;
        object pOVar9;
        object[] pOVar10;
        Transform pTVar12;
        Transform pTVar13;
        AnimationEvent x;
        uint uVar15;
        string pSVar16;
        GameObject this_04;
        GameObject pOVar17;
        Animator this_05;
        Vector3 VVar23;
        Vector3 VVar24;
        Vector3 VStack_108;

        this.ShowGem(false);
        this.AIADEJCFMEG.SetActive(false);
        pOVar17 = this._GKHDJBCBNFH_k__BackingField;
        bVar1 = pOVar17 != null;
        if (bVar1)
        {
            pOVar17 = this._GKHDJBCBNFH_k__BackingField;
            DestroyImmediate(pOVar17);
            this.StopAllCoroutines();
            this._GKHDJBCBNFH_k__BackingField = null;
        }
        this_00 = TableManager.Instance;
        var auStack_f8 = this_00.GetCharResourceTable(DJEALHEMHFO);
        pUVar3 = UPResourceManager.Instance;
        pMVar4 = pUVar3.LoadResource<GameObject>(auStack_f8.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
        this._GKHDJBCBNFH_k__BackingField = pMVar4;
        this_01 = pMVar4.GetComponentInChildren<Animator>();
        this.DONJPBKDKDO = this_01;
        this_01.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        pCVar5 = new char[1];
        pCVar5[0] = '\\';
        pSVar7 = auStack_f8.mAnimatorControllerNameStr.Split(pCVar5);
        pSVar16 = pSVar7[pSVar7.Length - 1];
        pCVar5 = new char[1];
        pCVar5[0] = '_';
        pSVar8 = pSVar16.Split(pCVar5);
        this_02 = new();
        var iVar14 = pSVar7.Length;
        if ((0) < ((iVar14) + (-(1))))
        {
            uVar15 = 0;
            do
            {
                this_02.Append(pSVar7[uVar15]);
                this_02.Append("\\");
                iVar14 = pSVar7.Length;
                uVar15 = (uVar15) + (1);
            } while ((uVar15) < ((iVar14) + (-(1))));
        }
        pOVar9 = this_02.ToString();
        iVar2 = this_02.Length;
        this_02.Remove(0, iVar2);
        pOVar10 = new object[4];
        pOVar10[0] = pOVar9;
        pSVar16 = pSVar8[0];
        pOVar10[1] = pSVar16;
        pOVar10[2] = "combination";
        pSVar16 = pSVar8[1];
        pOVar10[3] = pSVar16;
        this_02.AppendFormat("{0}{1}_{2}_{3}", pOVar10);
        this_05 = this.DONJPBKDKDO;
        pUVar3 = UPResourceManager.Instance;
        pSVar16 = this_02.ToString();
        var pMVar4_1 = pUVar3.LoadResource<RuntimeAnimatorController>(pSVar16, null, -(1), null, UPSoundManager.Type.None);
        this_05.runtimeAnimatorController = pMVar4_1;
        iVar2 = this_02.Length;
        this_02.Remove(0, iVar2);
        pOVar10 = new object[4];
        pOVar10[0] = pOVar9;
        if ((pSVar8.Length) != (0))
        {
            pSVar16 = pSVar8[0];
            pOVar10[1] = pSVar16;
            pOVar10[2] = "com_camera";
            pSVar16 = pSVar8[1];
            pOVar10[3] = pSVar16;
            this_02.AppendFormat("{0}{1}_{2}_{3}", pOVar10);
            pUVar3 = UPResourceManager.Instance;
            pSVar16 = this_02.ToString();
            pMVar4_1 = pUVar3.LoadResource<RuntimeAnimatorController>(pSVar16, null, -(1), null, UPSoundManager.Type.None);
            this.EPLNPHHHLJE = pMVar4_1;
            iVar2 = this_02.Length;
            this_02.Remove(0, iVar2);
            this_02.AppendFormat("{0}_{1}", "Fx/Prefab/Combination/e_combination", pSVar8[0]);
            pOVar17 = this.NCJFGBECPMI;
            bVar1 = pOVar17 != null;
            if (bVar1)
            {
                pOVar17 = this.NCJFGBECPMI;
                DestroyImmediate(pOVar17);
            }
            pUVar3 = UPResourceManager.Instance;
            pSVar16 = this_02.ToString();
            pMVar4 = pUVar3.LoadResource<GameObject>(pSVar16, null, -(1), null, UPSoundManager.Type.None);
            this.NCJFGBECPMI = pMVar4;
            iVar2 = this_02.Length;
            this_02.Remove(0, iVar2);
            this_02.AppendFormat("{0}_{1}", "e_combination", pSVar8[0]);
            pOVar17 = this.NCJFGBECPMI;
            pSVar16 = this_02.ToString();
            pOVar17.name = pSVar16;
            pTVar12 = this.NCJFGBECPMI.transform;
            pTVar13 = this.AMLFKDCKNBJ.transform;
            pTVar13 = pTVar13.parent;
            if ((pTVar13) != (null))
            {
                pTVar13 = pTVar13.parent;
                pTVar12.parent = pTVar13;
                pTVar12 = this._GKHDJBCBNFH_k__BackingField.transform;
                pTVar12.parent = this.LMACHGBNMMO;
                pTVar12 = this._GKHDJBCBNFH_k__BackingField.transform;
                VVar23 = pTVar12.localScale;
                pTVar12 = this._GKHDJBCBNFH_k__BackingField.transform;
                VVar24 = pTVar12.localScale;
                VVar23.y = VVar24.y;
                if ((this._GKHDJBCBNFH_k__BackingField) != (null))
                {
                    pTVar12 = this._GKHDJBCBNFH_k__BackingField.transform;
                    VVar24 = pTVar12.localScale;
                    VVar23.z = VVar24.z;
                    Vector3 auStack_f8_2 = new(VVar23.x, VVar23.y, VVar23.z);
                    this_04 = this._GKHDJBCBNFH_k__BackingField;
                    this.FAJKIBKMCIB = auStack_f8_2;
                    pTVar12 = this_04.transform;
                    VStack_108 = new(0.903f, 0.903f, 0.903f);
                    value.z = VStack_108.z;
                    value.x = VStack_108.x;
                    value.y = VStack_108.y;
                    pTVar12.localScale = value;
                    if ((this._GKHDJBCBNFH_k__BackingField) != (null))
                    {
                        pTVar12 = this._GKHDJBCBNFH_k__BackingField.transform;
                        x = pTVar12.GetComponentInChildren<AnimationEvent>();
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            x.mEventFunc = this.AniEvent;
                        }
                        this.PlayAnimationCamera(ECAMERA_STATE.APPEAR);
                        this.PlayAnimationCharacter(ECHARACTER_STATE.APPEAR);
                        return;
                    }
                }
            }
        }
    }

    public void UpdateCameraAnimation()
    {
        int iVar1;
        int iVar2;
        float fVar3;
        AnimatorStateInfo AStack_88;
        AnimatorStateInfo AStack_60;

        if ((this.HCFKOPLCNIH) != (false))
        {
            AStack_88 = this.KEHELJDFEPA.GetCurrentAnimatorStateInfo(0);
            AStack_60 = AStack_88;
            iVar1 = Inlined.FUN_0160dca8(AStack_60);
            iVar2 = this.DKLFPOMGJGH[this.FCKJPOKDPIN];
            if ((iVar1) == (iVar2))
            {
                AStack_88 = this.KEHELJDFEPA.GetCurrentAnimatorStateInfo(0);
                AStack_60 = AStack_88;
                fVar3 = Inlined.FUN_0160dcb0(AStack_60);
                if ((1.0) <= (fVar3))
                {
                    if ((this.FCKJPOKDPIN) == ECAMERA_STATE.END)
                    {
                        this.AIAFDKEOLHE.AppearResultStart();
                    }
                    this.HCFKOPLCNIH = false;
                }
            }
        }
        return;
    }

    public void UpdateCharacterAnimation()
    {
        Vector3 value;
        int iVar1;
        int iVar2;
        Transform this_00;
        float fVar3;
        AnimatorStateInfo AStack_88;
        AnimatorStateInfo AStack_60;

        if ((this.AHNGAGENLME) != (false))
        {
            AStack_88 = this.DONJPBKDKDO.GetCurrentAnimatorStateInfo(0);
            AStack_60 = AStack_88;
            iVar1 = Inlined.FUN_0160dca8(AStack_60);
            iVar2 = this.EHLGFBJBDBC[this.PFOBMCHBEFJ];
            if ((iVar1) == (iVar2))
            {
                AStack_88 = this.DONJPBKDKDO.GetCurrentAnimatorStateInfo(0);
                AStack_60 = AStack_88;
                fVar3 = Inlined.FUN_0160dcb0(AStack_60);
                if ((1.0) <= (fVar3))
                {
                    var iVar1_1 = this.PFOBMCHBEFJ;
                    if ((iVar1_1) == ECHARACTER_STATE.IDLE)
                    {
                        this.PlayAnimationCharacter(ECHARACTER_STATE.STAND);
                    }
                    else if (iVar1_1 == ECHARACTER_STATE.RESULT_APPEAR)
                    {
                        this.AIAFDKEOLHE.AppearResultEnd();
                        this.PlayAnimationCamera(ECAMERA_STATE.RESULT_END);
                    }
                    else if (iVar1_1 == ECHARACTER_STATE.APPEAR)
                    {
                        this_00 = this._GKHDJBCBNFH_k__BackingField.transform;
                        var AStack_88_1 = new Vector3(FAJKIBKMCIB.x, FAJKIBKMCIB.y, FAJKIBKMCIB.z);
                        value = AStack_88_1;
                        this_00.localScale = value;
                        this._GKHDJBCBNFH_k__BackingField.SetActive(false);
                    }
                    this.AHNGAGENLME = false;
                }
            }
        }
        return;
    }

    public void AniEvent(string BJEFENJMLAH)
    {
        bool bVar1;

        bVar1 = BJEFENJMLAH.Equals("combination2d");
        if (!(bVar1))
        {
            return;
        }
        this.AIAFDKEOLHE.EndAppear();
        return;
    }

    public void PlayAnimationCamera(UI_Combination_Effect.ECAMERA_STATE DJGCFHHJPLL)
    {
        bool bVar1;
        int iVar2;
        Animator pAVar4;

        this.HCFKOPLCNIH = true;
        this.FCKJPOKDPIN = DJGCFHHJPLL;
        bVar1 = this.DKLFPOMGJGH.ContainsKey(DJGCFHHJPLL);
        if (!(bVar1))
        {
            return;
        }
        if ((DJGCFHHJPLL) < (ECAMERA_STATE.APPEAR))
        {
            this.KEHELJDFEPA.runtimeAnimatorController = this.HHFKAAIMHEL;
            if ((DJGCFHHJPLL) == (ECAMERA_STATE.END))
            {
                this.ShowGem(true);
            }
        }
        else if (DJGCFHHJPLL == ECAMERA_STATE.APPEAR || DJGCFHHJPLL == ECAMERA_STATE.PLAY || DJGCFHHJPLL == ECAMERA_STATE.RESULT_END)
        {
            this.KEHELJDFEPA.runtimeAnimatorController = this.EPLNPHHHLJE;
            if ((DJGCFHHJPLL) != (ECAMERA_STATE.APPEAR))
            {
                if ((DJGCFHHJPLL) != (ECAMERA_STATE.RESULT_END))
                {
                    pAVar4 = this.KEHELJDFEPA;
                    iVar2 = this.DKLFPOMGJGH[DJGCFHHJPLL];
                    pAVar4.CrossFade(iVar2, 0.02f);
                    return;
                }
                this.ShowGem(false);
            }
        }
        else if (DJGCFHHJPLL != ECAMERA_STATE.APPEAR)
        {
            pAVar4 = this.KEHELJDFEPA;
            iVar2 = this.DKLFPOMGJGH[DJGCFHHJPLL];
            pAVar4.CrossFade(iVar2, 0.02f);
            return;
        }
        pAVar4 = this.KEHELJDFEPA;
        iVar2 = this.DKLFPOMGJGH[DJGCFHHJPLL];
        pAVar4.Play(iVar2);
        return;
    }

    public void PlayAnimationCharacter(UI_Combination_Effect.ECHARACTER_STATE DJGCFHHJPLL)
    {
        bool bVar1;
        int iVar2;
        Animator this_00;
        Dictionary<ECHARACTER_STATE, int> this_01;

        this._GKHDJBCBNFH_k__BackingField.SetActive(true);
        this.AHNGAGENLME = true;
        this.PFOBMCHBEFJ = DJGCFHHJPLL;
        bVar1 = this.EHLGFBJBDBC.ContainsKey(DJGCFHHJPLL);
        if (!(bVar1))
        {
            return;
        }
        this_00 = this.DONJPBKDKDO;
        this_01 = this.EHLGFBJBDBC;
        if (DJGCFHHJPLL == ECHARACTER_STATE.READY || DJGCFHHJPLL == ECHARACTER_STATE.IDLE || DJGCFHHJPLL == ECHARACTER_STATE.STAND)
        {
            iVar2 = this_01[DJGCFHHJPLL];
            this_00.CrossFade(iVar2, 0.02f);
            return;
        }
        iVar2 = this_01[DJGCFHHJPLL];
        this_00.Play(iVar2);
        return;
    }

    public void ShowGem(bool POCNBNHDDBG)
    {
        this.OMLMADJNFBE.SetActive(POCNBNHDDBG);
        return;
    }

    public void CharacterSetting(int DJEALHEMHFO)
    {
        int iVar1;
        TableManager this_00;
        UPResourceManager pUVar2;
        GameObject pMVar3;
        Animator pMVar4;
        char[] pCVar5;
        string[] pSVar7;
        string[] pSVar8;
        StringBuilder this_01;
        object pOVar9;
        object[] pOVar10;
        int uVar13;
        string pSVar14;
        Animator this_02;
        CharRscTableStr GStack_e8;

        this_00 = TableManager.Instance;
        GStack_e8 = this_00.GetCharResourceTable(DJEALHEMHFO);
        pUVar2 = UPResourceManager.Instance;
        pMVar3 = pUVar2.LoadResource<GameObject>(GStack_e8.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
        this._GKHDJBCBNFH_k__BackingField = pMVar3;
        pMVar4 = pMVar3.GetComponentInChildren<Animator>();
        this.DONJPBKDKDO = pMVar4;
        pCVar5 = new char[1];
        pCVar5[0] = '\\';
        pSVar7 = GStack_e8.mAnimatorControllerNameStr.Split(pCVar5);
        pSVar14 = pSVar7[pSVar7.Length - 1];
        pCVar5 = new char[1];
        pCVar5[0] = '_';
        pSVar8 = pSVar14.Split(pCVar5);
        this_01 = new();
        var iVar12 = pSVar7.Length;
        if ((0) < ((iVar12) + (-(1))))
        {
            uVar13 = 0;
            do
            {
                this_01.Append(pSVar7[uVar13]);
                this_01.Append("\\");
                iVar12 = pSVar7.Length;
                uVar13 = (uVar13) + (1);
            } while ((uVar13) < ((iVar12) + (-(1))));
        }
        pOVar9 = this_01.ToString();
        iVar1 = this_01.Length;
        this_01.Remove(0, iVar1);
        pOVar10 = new object[4];
        pOVar10[0] = pOVar9;
        pSVar14 = pSVar8[0];
        pOVar10[1] = pSVar14;
        pOVar10[2] = "combination";
        pSVar14 = pSVar8[1];
        pOVar10[3] = pSVar14;
        this_01.AppendFormat("{0}{1}_{2}_{3}", pOVar10);
        this_02 = this.DONJPBKDKDO;
        pUVar2 = UPResourceManager.Instance;
        pSVar14 = this_01.ToString();
        var pMVar3_1 = pUVar2.LoadResource<RuntimeAnimatorController>(pSVar14, null, -(1), null, UPSoundManager.Type.None);
        this_02.runtimeAnimatorController = pMVar3_1;
        iVar1 = this_01.Length;
        this_01.Remove(0, iVar1);
        pOVar10 = new object[4];
        pOVar10[0] = pOVar9;
        if ((pSVar8.Length) != (0))
        {
            pSVar14 = pSVar8[0];
            pOVar10[1] = pSVar14;
            pOVar10[2] = "com_camera";
            pSVar14 = pSVar8[1];
            pOVar10[3] = pSVar14;
            this_01.AppendFormat("{0}{1}_{2}_{3}", pOVar10);
            pUVar2 = UPResourceManager.Instance;
            pSVar14 = this_01.ToString();
            if ((pUVar2) != (null))
            {
                pMVar3_1 = pUVar2.LoadResource<RuntimeAnimatorController>(pSVar14, null, -(1), null, UPSoundManager.Type.None);
                this.EPLNPHHHLJE = pMVar3_1;
                return;
            }
        }
    }

    public void EffectInit()
    {
        bool bVar1;
        GameObject pOVar2;

        this.AHNGAGENLME = false;
        pOVar2 = this._GKHDJBCBNFH_k__BackingField;
        bVar1 = pOVar2 != null;
        if (bVar1)
        {
            pOVar2 = this._GKHDJBCBNFH_k__BackingField;
            DestroyImmediate(pOVar2);
            this._GKHDJBCBNFH_k__BackingField = null;
        }
        pOVar2 = this.NCJFGBECPMI;
        bVar1 = pOVar2 != null;
        if (bVar1)
        {
            pOVar2 = this.NCJFGBECPMI;
            DestroyImmediate(pOVar2);
            this.StopAllCoroutines();
            this.NCJFGBECPMI = null;
        }
        this.PlayAnimationCamera(ECAMERA_STATE.READY);
        this.AMLFKDCKNBJ.ShowHide();
        this.BMHPJFOBKDF.ShowHide();
        return;
    }

    public void ResultEffectFx()
    {
        GameObject this_00;
        EffectData this_01;
        Vector3 GHAOEPKGFLJ;

        this_00 = this.BMHPJFOBKDF.gameObject;
        this_00.SetActive(true);
        this.BMHPJFOBKDF.Show();
        this.BMHPJFOBKDF.ResetShowHide();
        this_01 = this.BMHPJFOBKDF;
        GHAOEPKGFLJ = Vector3.zero;
        this_01.Play(1.0f, GHAOEPKGFLJ, false, null);
        return;
    }

    public void ResultEffectBG()
    {
        EffectData this_00;
        Vector3 GHAOEPKGFLJ;

        this.AMLFKDCKNBJ.ResetShowHide();
        this_00 = this.AMLFKDCKNBJ;
        GHAOEPKGFLJ = Vector3.zero;
        this_00.Play(1.0f, GHAOEPKGFLJ, false, null);
        return;
    }

    public void ShowGemEffect()
    {
        this.AIADEJCFMEG.SetActive(true);
        return;
    }
}