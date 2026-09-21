using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;

public class UI_Char_3DChar : MonoBehaviour
{
    private UI_CommonRolling HJNNPIKBPHB;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private ViewPawn NIJLCLJGDBC;
    private CharInfo FMIGHDHKNDB;
    private UI_Common_PlayIdle PKDJNOMFNPB;
    private EffectData MIGEGPEIKBJ;
    private UIPlayTween NCCLCNOFBMK;
    private UIPlayTween JEANHNMPALP;
    private UIPlayTween EFCNLEMMGJC;
    private Animator JCHLLNBKMEL;
    private int OFOBKPOIHHO;
    private int HBCDIGMEHNI;
    private ViewPawn FCGKGBBJFHD;
    private WaitForSeconds JPKKJFKKJKF;
    private Action JAHGLNCDPHA;
    private UIGrid HEFGBIACHNB;
    private GameObject[] NKKGLKLBDMI;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private bool MEGNHAAFECE;

    public class ReceiveAnimEvent : MonoBehaviour
    {
        public UI_Char_3DChar mParentObj;

        public void Init(UI_Char_3DChar OKLHMFEOJBN)
        {
            this.mParentObj = OKLHMFEOJBN;
            return;
        }

        public void ChangeAwakenChar()
        {
            this.mParentObj.ChangeAwakenChar();
            return;
        }

        public void PlayIdle()
        {
            IEnumerator routine;
            UI_Char_3DChar this_00;

            this_00 = this.mParentObj;
            routine = this_00.PlayIdleAni(this_00.NIJLCLJGDBC, true);
            this_00.StartCoroutine(routine);
            return;
        }

        public void ShowFinish()
        {
            this.mParentObj.ShowFinish();
            return;
        }
    }

    public struct CharInfo
    {
        public UISprite[] mSpGrades;
        public UISprite mSpRange;
        public UILabel mLbName;
        public UILabel mLbEnchant;
        public UIGrid mGrid;
    }

    public UI_Char_3DChar()
    {
        WaitForSeconds this_00;
        GameObject[] pGVar1;

        this_00 = new(10.0f);
        this.JPKKJFKKJKF = this_00;
        pGVar1 = new GameObject[6];
        this.NKKGLKLBDMI = pGVar1;
        return;
    }

    public void Update()
    {
        bool bVar1;

        if ((this.MEGNHAAFECE) != (false))
        {
            bVar1 = UtilityClass.GetMouseButtonDown();
            if (bVar1)
            {
                Time.timeScale = 100.0f;
                this.MEGNHAAFECE = false;
            }
        }
        return;
    }

    public void Init()
    {
        Rect value;
        bool bVar1;
        int iVar2;
        Transform pTVar3;
        GameObject pGVar4;
        UI_CommonRolling pUVar5;
        UI_Common_PlayIdle pUVar6;
        UPResourceManager pUVar7;
        EffectData pEVar8;
        UIPlayTween[] pTVar9;
        UITweener[] pUVar10;
        StringBuilder this_00;
        UserInfo pUVar11;
        string pSVar12;
        GameObject this_01;
        Transform pTVar13;
        ReceiveAnimEvent pHVar14;
        Animator x;
        UIPlayTween pUVar15;
        FollowCharacterBoneCamera this_02;
        UIManager pUVar17;
        int uVar18;
        UITweener ppUVar19;
        UIPlayTween ppTVar20;
        long lVar21;
        UIPlayTween pTVar22;
        GameObject[] pGVar23;
        
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Position");
        pGVar4 = pTVar3.gameObject;
        pUVar5 = pGVar4.AddComponent<UI_CommonRolling>();
        this.HJNNPIKBPHB = pUVar5;
        var UStack_b8 = this.InitCharInfo();
        this.FMIGHDHKNDB = UStack_b8;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_PlayIdle");
        pGVar4 = pTVar3.gameObject;
        pUVar6 = pGVar4.AddComponent<UI_Common_PlayIdle>();
        this.PKDJNOMFNPB = pUVar6;
        pUVar7 = UPResourceManager.Instance;
        pEVar8 = pUVar7.LoadComponent<EffectData>("Fx/Prefab/Common/e_common_choise", 1, null);
        this.MIGEGPEIKBJ = pEVar8;
        pTVar9 = this.GetComponents<UIPlayTween>();
        uVar18 = 0;
        while (true)
        {
            if ((pTVar9.Length) <= (uVar18))
            {
                break;
            }
            ppTVar20 = pTVar9[uVar18];
            pTVar22 = ppTVar20;
            if ((ppTVar20.tweenGroup) == (1))
            {
                this.NCCLCNOFBMK = pTVar22;
            }
            else
            {
                if ((pTVar22.tweenGroup) == (2))
                {
                    this.JEANHNMPALP = ppTVar20;
                }
            }
            uVar18 = (uVar18) + (1);
        }
        pUVar10 = this.GetComponentsInChildren<UITweener>();
        uVar18 = 0;
        do
        {
            if ((pUVar10.Length) <= (uVar18))
            {
                this_00 = new();
                pUVar11 = UserInfo.Instance;
                pSVar12 = pUVar11.mBG_SkinPatternStr;
                bVar1 = string.IsNullOrEmpty(pSVar12);
                if (!(bVar1))
                {
                    pUVar11 = UserInfo.Instance;
                    pSVar12 = pUVar11.mBG_SkinPatternStr;
                    iVar2 = pSVar12.Length;
                    if ((1) < (iVar2))
                    {
                        pUVar11 = UserInfo.Instance;
                        pSVar12 = pUVar11.mBG_SkinPatternStr;
                        this_00.AppendFormat("{0}_{1}", "BG/Prefab/bg_lobby/bg_char", pSVar12);
                    }
                    else
                    {
                        this_00.Append("BG/Prefab/bg_lobby/bg_char");
                    }
                }
                else
                {
                    this_00.Append("BG/Prefab/bg_lobby/bg_char");
                }
                pUVar7 = UPResourceManager.Instance;
                pSVar12 = this_00.ToString();
                this_01 = pUVar7.LoadResource<GameObject>(pSVar12, null, -(1), null, UPSoundManager.Type.None);
                pTVar3 = this_01.transform;
                pGVar4 = this.gameObject;
                pTVar13 = pGVar4.transform;
                pTVar3.parent = pTVar13;
                pTVar3 = this_01.transform;
                var VVar30 = Vector3.one;
                pTVar3.localScale = VVar30;
                pTVar3 = this_01.transform;
                VVar30 = Vector3.zero;
                pTVar3.localPosition = VVar30;
                pHVar14 = this_01.AddComponent<ReceiveAnimEvent>();
                pHVar14.mParentObj = this;
                x = this_01.GetComponent<Animator>();
                this.JCHLLNBKMEL = x;
                bVar1 = x != null;
                if (bVar1)
                {
                    iVar2 = Animator.StringToHash("Base Layer.Play");
                    this.OFOBKPOIHHO = iVar2;
                    iVar2 = Animator.StringToHash("Base Layer.Reverse");
                    this.HBCDIGMEHNI = iVar2;
                }
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Group_Info/Group_Grade_Awaken");
                bVar1 = pTVar3 != null;
                if (bVar1)
                {
                    pUVar15 = pTVar3.GetComponent<UIPlayTween>();
                    this.EFCNLEMMGJC = pUVar15;
                    var pUVar15_1 = pTVar3.GetComponent<UIGrid>();
                    this.HEFGBIACHNB = pUVar15_1;
                    uVar18 = 0;
                    while (true)
                    {
                        if ((this.NKKGLKLBDMI.Length) <= (uVar18))
                        {
                            break;
                        }
                        pGVar23 = this.NKKGLKLBDMI;
                        pSVar12 = UtilityClass.StrFormat("{0}", (uVar18) + (1));
                        pTVar13 = pTVar3.Find(pSVar12);
                        pGVar4 = pTVar13.gameObject;
                        lVar21 = uVar18;
                        uVar18 = (uVar18) + (1);
                        pGVar23[lVar21] = pGVar4;
                    }
                }
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Camera");
                var pUVar15_2 = pTVar3.GetComponent<Camera>();
                this_02 = FollowCharacterBoneCamera.Instance;
                pTVar3 = pUVar15_2.transform;
                this_02.Init(pTVar3, 300.0f);
                pUVar17 = UIManager.Instance;
                if ((pUVar17) != (null))
                {
                    var GStack_d8 = pUVar17.mDeviceScreenTableData;
                    if ((GStack_d8.mNotch) == (false))
                    {
                        pUVar17 = UIManager.Instance;
                        var fStack_90 = pUVar17.mViewportRect;
                        var fVar25 = Inlined.FUN_0266773c(fStack_90);
                        Inlined.FUN_02667744((fVar25) + (fVar25), ref fStack_90);
                        value = fStack_90;
                        pUVar15_2.rect = value;
                    }
                    else
                    {
                        pUVar15_2.fieldOfView = 32.0f;
                    }
                    return;
                }
            }
            ppUVar19 = pUVar10[uVar18];
            if ((ppUVar19.tweenGroup) == (1))
            {
                ppUVar19.enabled = false;
            }
            else
            {
                if ((ppUVar19.tweenGroup) == (2))
                {
                    ppUVar19.enabled = false;
                }
            }
            uVar18 = (uVar18) + (1);
        } while (true);
    }

    public void SetCharInfo(CharacterObj EANLOPNHBIE, bool HPGGBLNDMAN)
    {
        byte bVar1;
        ushort uVar2;
        Vector3 ELKGHHPHIHC;
        bool bVar3;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        TableManager pTVar4;
        IEnumerator pIVar5;
        Transform this_00;
        FollowCharacterBoneCamera this_01;
        GameObject pGVar7;
        UIGrid pUVar9;
        UIPlayTween x;
        EffectData this_02;
        UILabel pUVar10;
        UISprite pUVar11;
        UISprite[] pUVar12;
        uint uVar13;
        UI_Common_PlayIdle this_03;
        UI_CommonRolling KIKPINKHBOO;
        string pSVar14;
        ViewPawn pVVar15;
        Vector3 VVar16;
        Vector3 VStack_230;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        pTVar4 = TableManager.Instance;
        var GStack_118 = pTVar4.GetCharacterTable(EANLOPNHBIE.mID);
        this.NGGAIBLPEGG = GStack_118;
        if (HPGGBLNDMAN)
        {
            pVVar15 = this.NIJLCLJGDBC;
            bVar3 = pVVar15 != null;
            if (bVar3)
            {
                var obj = this.NIJLCLJGDBC.gameObject;
                DestroyImmediate(obj);
                this.StopAllCoroutines();
            }
            GStack_118 = this.NGGAIBLPEGG;
            var auStack_140 = Inlined.FUN_01a25344(this.FHKHNNOKAMK);
            var GStack_1f8 = GStack_118;
            var auStack_220 = auStack_140;
            pVVar15 = this.CreateChar(GStack_1f8, auStack_220);
            this_03 = this.PKDJNOMFNPB;
            this.NIJLCLJGDBC = pVVar15;
            this_03.SetViewPawn(pVVar15);
            pIVar5 = this.SetDissolve(this.NIJLCLJGDBC);
            this.StartCoroutine(pIVar5);
            pIVar5 = this.PlayIdleAni(this.NIJLCLJGDBC, false);
            this.StartCoroutine(pIVar5);
            pVVar15 = this.NIJLCLJGDBC;
            KIKPINKHBOO = this.HJNNPIKBPHB;
            pIVar5 = UIUtilityClass.SetCharPosition(pVVar15, KIKPINKHBOO, false, true);
            this.StartCoroutine(pIVar5);
            this_02 = this.MIGEGPEIKBJ;
            pSVar14 = String.Empty;
            this_00 = this.HJNNPIKBPHB.transform;
            VVar16 = this_00.position;
            VStack_230 = new(VVar16.x, 0, 0);
            ELKGHHPHIHC.z = VStack_230.z;
            ELKGHHPHIHC.x = VStack_230.x;
            ELKGHHPHIHC.y = VStack_230.y;
            this_02.Play_1(null, pSVar14, ELKGHHPHIHC, 1.0f, new(), false);
            this_01 = FollowCharacterBoneCamera.Instance;
            this_01.SetCharacterBone(this.NIJLCLJGDBC, true);
        }
        pTVar4 = TableManager.Instance;
        pSVar14 = pTVar4.GetDescription("battleready0021");
        pSVar14 = UtilityClass.StrFormat(pSVar14, EANLOPNHBIE.mLevel);
        pUVar10 = this.FMIGHDHKNDB.mLbName;
        pSVar14 = UtilityClass.StrFormat_1("{0} {1}", pSVar14, this.NGGAIBLPEGG.mCharNameStr);
        pUVar10.text = pSVar14;
        pTVar4 = TableManager.Instance;
        OMFLOJFMKNO = pTVar4.GetAttackRangeType(this.NGGAIBLPEGG.mAttackRangeTableID);
        pUVar11 = this.FMIGHDHKNDB.mSpRange;
        pSVar14 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
        pUVar11.spriteName = pSVar14;
        pUVar11 = this.FMIGHDHKNDB.mSpRange;
        pSVar14 = pUVar11.spriteName;
        bVar3 = string.IsNullOrEmpty(pSVar14);
        pUVar11.enabled = !bVar3;
        pUVar10 = this.FMIGHDHKNDB.mLbEnchant;
        pSVar14 = UtilityClass.StrFormat("+{0}", EANLOPNHBIE.mEnchant_level);
        pUVar10.text = pSVar14;
        pUVar10 = this.FMIGHDHKNDB.mLbEnchant;
        pGVar7 = pUVar10.gameObject;
        UtilityClass.SetActiveSafe(pGVar7, (EANLOPNHBIE.mEnchant_level) != (0));
        bVar3 = this.NGGAIBLPEGG.mIsAwaken;
        if ((this.NGGAIBLPEGG.mLegendType) == (0))
        {
            pSVar14 = UIUtilityClass.GetSpriteName_Grade((bVar3) != (false));
        }
        else
        {
            pSVar14 = UIUtilityClass.GetSpriteName_GradeLegend((bVar3) != (false));
        }
        uVar13 = 0;
        while (true)
        {
            pUVar12 = this.FMIGHDHKNDB.mSpGrades;
            if ((pUVar12.Length) <= (uVar13))
            {
                x = this.EFCNLEMMGJC;
                bVar3 = x != null;
                if (bVar3)
                {
                    pGVar7 = this.EFCNLEMMGJC.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, false);
                }
                pUVar9 = this.FMIGHDHKNDB.mGrid;
                pUVar9.Reposition();
                return;
            }
            pUVar12 = this.FMIGHDHKNDB.mSpGrades;
            pUVar12[uVar13].spriteName = pSVar14;
            pUVar12 = this.FMIGHDHKNDB.mSpGrades;
            if ((pUVar12) == (null))
            {
                break;
            }
            pGVar7 = pUVar12[uVar13].gameObject;
            bVar1 = this.NGGAIBLPEGG.mGrade;
            UtilityClass.SetActiveSafe(pGVar7, (uVar13) < (bVar1));
            uVar13 = (uVar13) + (1);
        }
    }

    public ViewPawn CreateChar(CharacterTableStr HPFPEOIINDC, EquipmentCostumeStr CDFDNGMFLDD)
    {
        UPResourceManager this_00;
        GameObject this_01;
        ViewPawn this_02;
        GameObject this_03;
        Animator this_04;
        Transform pTVar1;
        Transform pTVar2;

        var local_110 = CDFDNGMFLDD;
        var auStack_e8 = new CharRscTableStr();
        Inlined.FUN_01a25648(ref auStack_e8, HPFPEOIINDC, local_110);
        this_00 = UPResourceManager.Instance;
        this_01 = this_00.LoadResource<GameObject>(auStack_e8.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
        this_02 = this_01.AddComponent<ViewPawn>();
        this_02.DisableCanUseCloth();
        var local_170 = CDFDNGMFLDD;
        this_02.SetCostume(local_170);
        this_02.SetCharacterTable(HPFPEOIINDC.mID, false);
        this_03 = this_02.gameObject;
        this_04 = this_03.GetComponentInChildren<Animator>();
        this_04.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        pTVar1 = this_02.transform;
        pTVar2 = this.HJNNPIKBPHB.transform;
        pTVar1.parent = pTVar2;
        pTVar1 = this_02.transform;
        pTVar2 = this_02.transform;
        var QVar9 = pTVar2.rotation;
        QVar9 = Quaternion.Euler(0.0f, (QVar9.y) + (-(5.0f)), 0.0f);
        pTVar1.rotation = QVar9;
        return this_02;
    }

    public CharInfo InitCharInfo()
    {
        int iVar1;
        UISprite[] pUVar2;
        string n;
        long lVar3;
        Transform pTVar5;
        UIGrid pUVar6;
        UILabel pUVar7;
        UILabel pUVar8;
        UISprite pUVar9;
        int uVar10;
        int local_64;

        pUVar2 = new UISprite[6];
        uVar10 = 0;
        while (true)
        {
            iVar1 = pUVar2.Length;
            pTVar5 = this.transform;
            if ((iVar1) <= (uVar10))
            {
                break;
            }
            local_64 = (uVar10) + (1);
            n = UtilityClass.StrFormat("Group_Info/Group_Grade/{0}", local_64);
            pTVar5 = pTVar5.Find(n);
            pUVar9 = pTVar5.GetComponent<UISprite>();
            lVar3 = uVar10;
            uVar10 = (uVar10) + (1);
            pUVar2[lVar3] = pUVar9;
        }
        pTVar5 = pTVar5.Find("Group_Info/Group_Grade");
        pUVar6 = pTVar5.GetComponent<UIGrid>();
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Info/Label_Name/Label_Enchant");
        pUVar7 = pTVar5.GetComponent<UILabel>();
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Info/Label_Name");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Info/Label_Name/Sprite");
        pUVar9 = pTVar5.GetComponent<UISprite>();
        CharInfo __return_storage_ptr__ = new()
        {
            mSpGrades = pUVar2,
            mSpRange = pUVar9,
            mLbName = pUVar8,
            mLbEnchant = pUVar7,
            mGrid = pUVar6
        };
        return __return_storage_ptr__;
    }

    public IEnumerator PlayIdleAni(ViewPawn pawn, bool bOnce)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        IEnumerator pIVar2;
        WaitForSeconds pWVar3;
        UI_Char_3DChar this_00;
        ViewPawn pUVar4;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar4 = pawn;
                DKPPOLODFOJ = -(1);
                pUVar4.StartAnimation_Idle();
                pIVar2 = this.EndAni(pawn);
                this_00.StartCoroutine(pIVar2);
                pWVar3 = this_00.JPKKJFKKJKF;
                bVar1 = true;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar3;
            }
            else
            {
                if ((DKPPOLODFOJ) == (0))
                {
                    pUVar4 = pawn;
                    DKPPOLODFOJ = -(1);
                    if ((bOnce) == (false))
                    {
                        pUVar4.StartAnimation_Stand();
                        pWVar3 = this_00.JPKKJFKKJKF;
                        bVar1 = true;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar3;
                    }
                    else
                    {
                        pUVar4.StartAnimation_Idle();
                        pIVar2 = this.EndAni(pawn);
                        this_00.StartCoroutine(pIVar2);
                    }
                }
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator SetDissolve(ViewPawn viewPawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        ViewPawn pVVar2;
        float fVar3;
        float fVar4;

        bool KAMIKOOKHKG = false;
        float BCLFKKDDFOJ = 0;
        bool GMEBAMPBJEA = false;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
                if ((KAMIKOOKHKG) == (false))
                {
                    HNDLHAEMIJF = null;
                    KAMIKOOKHKG = true;
                    BCLFKKDDFOJ = 1.0f;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) != (1))
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    BCLFKKDDFOJ = 1.0f;
                    KAMIKOOKHKG = false;
                    GMEBAMPBJEA = false;
                    HNDLHAEMIJF = null;
                    KAMIKOOKHKG = true;
                    BCLFKKDDFOJ = 1.0f;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                DKPPOLODFOJ = -(1);
            }
            if ((GMEBAMPBJEA) == (false))
            {
                viewPawn.PlayShader_Appear();
                GMEBAMPBJEA = true;
            }
            fVar4 = BCLFKKDDFOJ;
            if ((fVar4) <= (0.0f))
            {
                pVVar2 = viewPawn;
                if ((pVVar2) != (null))
                {
                    pVVar2.PlayShader_Base();
                    yield break;
                }
            }
            fVar3 = Time.deltaTime;
            fVar4 = (fVar4) + ((fVar3) * (-(1.5f)));
            BCLFKKDDFOJ = fVar4;
            viewPawn.SetShaderValue_Dissolve(fVar4);
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 2;
            yield return HNDLHAEMIJF; continue;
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

    public void StartAwakenEffect(CharacterObj GJCKIJCDNCB, Action ACNMKHLKKMF)
    {
        UIManager pUVar1;
        Transform pTVar2;
        TableManager this_00;
        ViewPawn pVVar3;
        GameObject pGVar4;
        IEnumerator routine;
        FollowCharacterBoneCamera this_01;
        UI_CommonRolling KIKPINKHBOO;
        Vector3 VVar5;
        Quaternion QVar6;
        CharacterTableStr GStack_128;

        this.MEGNHAAFECE = true;
        Time.timeScale = 1.0f;
        pUVar1 = UIManager.Instance;
        pUVar1.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        pUVar1 = UIManager.Instance;
        pUVar1.DontBack = true;
        pTVar2 = this.HJNNPIKBPHB.transform;
        VVar5 = Vector3.zero;
        QVar6 = Quaternion.Euler(VVar5);
        pTVar2.localRotation = QVar6;
        pTVar2 = this.NIJLCLJGDBC.transform;
        VVar5 = Vector3.zero;
        QVar6 = Quaternion.Euler(VVar5);
        pTVar2.localRotation = QVar6;
        this.FHKHNNOKAMK = GJCKIJCDNCB;
        this_00 = TableManager.Instance;
        GStack_128 = this_00.GetCharacterTable(GJCKIJCDNCB.mID);
        var auStack_1e0 = GStack_128;
        var local_208 = Inlined.FUN_01a25344(this.FHKHNNOKAMK);
        var GStack_2c0 = auStack_1e0;
        var local_2f0 = local_208;
        pVVar3 = this.CreateChar(GStack_2c0, local_2f0);
        this.FCGKGBBJFHD = pVVar3;
        pGVar4 = pVVar3.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pVVar3 = this.FCGKGBBJFHD;
        KIKPINKHBOO = this.HJNNPIKBPHB;
        routine = UIUtilityClass.SetCharPosition(pVVar3, KIKPINKHBOO, true, true);
        this.StartCoroutine(routine);
        pGVar4 = this.PKDJNOMFNPB.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        this.HJNNPIKBPHB.enabled = false;
        this.JCHLLNBKMEL.Play(this.OFOBKPOIHHO);
        this.NCCLCNOFBMK.Play(true);
        this.StopAllCoroutines();
        this.NIJLCLJGDBC.StartAnimation_Stand();
        this_01 = FollowCharacterBoneCamera.Instance;
        this_01.SetCharacterBone(null, false);
        this.JAHGLNCDPHA = ACNMKHLKKMF;
        return;
    }

    public void ChangeAwakenChar()
    {
        GameObject pGVar3;
        Transform this_00;
        Transform this_01;
        string LNENGBAHBKI;
        UISprite this_02;
        ViewPawn pVVar5;
        UIGrid pUVar6;
        GameObject[] pGVar7;
        uint uVar8;
        Vector3 value;

        this.MEGNHAAFECE = false;
        Time.timeScale = 1.0f;
        pGVar3 = this.NIJLCLJGDBC.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pGVar3 = this.FCGKGBBJFHD.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        this_00 = this.FCGKGBBJFHD.transform;
        this_01 = this.NIJLCLJGDBC.transform;
        value = this_01.position;
        this_00.position = value;
        pVVar5 = this.FCGKGBBJFHD;
        this.FCGKGBBJFHD = null;
        this.NIJLCLJGDBC = pVVar5;
        pGVar3 = this.EFCNLEMMGJC.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        if ((this.NGGAIBLPEGG.mLegendType) == (0))
        {
            LNENGBAHBKI = UIUtilityClass.GetSpriteName_Grade(true);
        }
        else
        {
            LNENGBAHBKI = UIUtilityClass.GetSpriteName_GradeLegend(true);
        }
        uVar8 = 0;
        while (true)
        {
            if ((this.NKKGLKLBDMI.Length) <= (uVar8))
            {
                pUVar6 = this.HEFGBIACHNB;
                pUVar6.Reposition();
                this.EFCNLEMMGJC.Play(true);
                return;
            }
            pGVar7 = this.NKKGLKLBDMI;
            this_02 = pGVar7[uVar8].GetComponent<UISprite>();
            if ((this_02) == (null))
            {
                break;
            }
            this_02.spriteName = LNENGBAHBKI;
            pGVar7 = this.NKKGLKLBDMI;
            pGVar3 = pGVar7[uVar8];
            var bVar1 = this.NGGAIBLPEGG.mGrade;
            UtilityClass.SetActiveSafe(pGVar3, (uVar8) < (bVar1));
            uVar8 = (uVar8) + (1);
        }
    }

    public void ShowFinish()
    {
        UIManager pUVar2;
        UI_Char this_00;
        UI_Char_Awaken_Finish this_01;
        CharacterObj EANLOPNHBIE;
        CharacterObj GStack_100;

        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.GetCurrentMainUI() as UI_Char;
        var auStack_1c0 = this.FHKHNNOKAMK;
        GStack_100 = auStack_1c0;
        EANLOPNHBIE = GStack_100;
        this_00.SetSelectedChar(EANLOPNHBIE, false);
        this_00.Refresh_1();
        pUVar2 = UIManager.Instance;
        this_01 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Finish) as UI_Char_Awaken_Finish;
        this_01.Init(() =>
        {
            UIManager this_00;
            List<EventDelegate> GKMEFHBPPKM;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this.JEANHNMPALP.Play(true);
            this.JCHLLNBKMEL.Play(this.HBCDIGMEHNI);
            GKMEFHBPPKM = this.JEANHNMPALP.onFinished;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                UIManager this_00;

                if ((this.JAHGLNCDPHA) != (null))
                {
                    this.JAHGLNCDPHA.Invoke();
                }
                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                this.EndAwaken();
                return;
            });
            return;
        });
        return;
    }

    public void EndAwaken()
    {
        GameObject BGPFPBHEKJL;
        FollowCharacterBoneCamera this_00;
        UIManager pUVar1;
        IEnumerator routine;

        BGPFPBHEKJL = this.PKDJNOMFNPB.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.PKDJNOMFNPB.SetViewPawn(this.NIJLCLJGDBC);
        this.HJNNPIKBPHB.enabled = true;
        this_00 = FollowCharacterBoneCamera.Instance;
        this_00.SetCharacterBone(this.NIJLCLJGDBC, true);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        pUVar1 = UIManager.Instance;
        pUVar1.DontBack = false;
        routine = this.PlayIdleAni(this.NIJLCLJGDBC, false);
        this.StartCoroutine(routine);
        return;
    }
}