using FFmpeg.AutoGen;
using Google.Protobuf.WellKnownTypes;
using Kino;
using Newtonsoft.Json.Linq;
using Quest.Enum;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TerrainUtils;
using static GameDefine;

public class BattlePartyManager : MonoSingletonT<BattlePartyManager>
{
    private Dictionary<int, List<int>> JOLJKDCDGGA;
    public BattleParty HJLFDPCPHNE;
    public BattleParty PEHHOGGPEND;
    private Dictionary<int, BattleParty> APIHALDILAG;
    private Dictionary<int, BattleParty> DIHDFGPMGMG;
    private Dictionary<int, BattleParty> MMBMMGCMMEA;
    public Dictionary<int, BattleParty> LAIMNCMCEOJ;
    private Dictionary<int, BattlePawn> NMLKKAGPBGP;
    private Dictionary<int, Dictionary<int, BattlePawn>> PHBAHNDBBNJ;
    private Dictionary<int, BattlePawn> CEEDLJABCOK;
    private Dictionary<int, BattlePawn> ODJKLGIGLEK;
    private int HOEBIAOEJDA;
    private int LMAFFNKCHEI;
    private int MJIOLGAAKOJ;
    private int EENHKNBIABD;
    private int GEAIHIFBFFK;
    private List<Vector2> OKNOEBAJFOH;
    private Transform[] GJNHPNODNAN;
    private SkinnedMeshRenderer[] AOHAPNMEEDF;
    private GameObject[] AJCLNMOAAIC;
    private int JHKLKHGHPKE;
    private readonly Color[] EFHCHNDHINL;
    private int PBDNAGIAENM;
    private int KFCKIPINCKF;
    public int MGCMPNNPOAP;
    private int PKGNIGMOKFK;
    private List<int> DNGLLKILLDO;
    private bool OCMHGMJKNJK;
    private Projectile EFFEBKHGIAE;
    private Projectile NCFNGGLHKAD;
    private EffectData ENCODMADMHK;
    private bool LFOOHHLPLNH;
    private GameDefine.DamageScreenFlashStr PPACKEFFNNK;
    private GameObject EHHBDMFKIIJ;
    private Camera[] BDJPHIEDMBN;
    private ActionCameraData[] HPGPOJDLBGG;
    private Dictionary<sbyte, int> BGFIHJKKGGH;
    private Animator FKKBIEBNFME;
    private bool KEFHOFMDMMP;

    public int GetCurrentTurnActionPawnUID() => PKGNIGMOKFK;

    public void SetForcePlayerInputOffForTutorial(bool KBLDNBODPJO)
    {
        object IPJKHGDPJFJ;
        string message;
        bool local_24;
        local_24 = KBLDNBODPJO;
        this.KEFHOFMDMMP = KBLDNBODPJO;
        IPJKHGDPJFJ = local_24.ToString();
        message = UtilityClass.StrFormat("SetForcePlayerInputOffForTutorial : {0}", IPJKHGDPJFJ);
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
        return;
    }


    public List<BattlePawn> GetAllRoundAllPawnList(bool ABIOPGBEPPF)
    {
        int iVar1;
        List<BattlePawn> KKKFKFCOAOM;
        bool uVar2;
        BattlePawn pDVar3;
        BattlePawn pBVar3;
        BattlePawnStatus pBVar4;
        BattlePawn item;
        KeyValuePair<int, BattlePawn> auVar6;
        KeyValuePair<int, BattlePawn> KVar5;
        KeyValuePair<int, BattlePawn> local_78;
        Dictionary<int, BattlePawn>.Enumerator local_68;

        local_68 = this.NMLKKAGPBGP.GetEnumerator();
        KKKFKFCOAOM = new();
        uVar2 = local_68.MoveNext();
        if (ABIOPGBEPPF)
        {
            while (uVar2)
            {
                auVar6 = local_68.Current;
                local_78 = auVar6;
                pDVar3 = local_78.Value;
                KKKFKFCOAOM.Add(pDVar3);
                uVar2 = local_68.MoveNext();
            }
        }
        else
        {
            while (uVar2)
            {
                KVar5 = local_68.Current;
                local_78 = KVar5;
                pBVar3 = local_78.Value;
                pBVar4 = pBVar3.GetStatus();
                if ((pBVar4) != (null))
                {
                    KVar5 = local_68.Current;
                    local_78 = KVar5;
                    pBVar3 = local_78.Value;
                    pBVar4 = pBVar3.GetStatus();
                    iVar1 = pBVar4.GetHPValue_Current();
                    if ((0) < (iVar1))
                    {
                        KVar5 = local_68.Current;
                        local_78 = KVar5;
                        item = local_78.Value;
                        KKKFKFCOAOM.Add(item);
                    }
                }
                uVar2 = local_68.MoveNext();
            }
        }
        BattleUtility.SortPawnList_RealTimePvp(KKKFKFCOAOM);
        return KKKFKFCOAOM;
    }


    public BattlePawn GetPawnByUID(int LAGADCPBHJG, bool AHAPFCNOCKE)
    {
        KeyValuePair<int, Dictionary<int, BattlePawn>> KVar1;
        bool bVar2;
        Dictionary<int, BattlePawn> this_00;
        BattlePawn pBVar3;
        Dictionary<int, BattlePawn> this_01;
        KeyValuePair<int, Dictionary<int, BattlePawn>> auVar3;
        KeyValuePair<int, Dictionary<int, BattlePawn>> local_78;
        Dictionary<int, Dictionary<int, BattlePawn>>.Enumerator local_68;

        bVar2 = this.CEEDLJABCOK.ContainsKey(LAGADCPBHJG);
        if (bVar2)
        {
            if (AHAPFCNOCKE)
            {
                this_01 = this.CEEDLJABCOK;
                if (this_01 != null)
                {
                    pBVar3 = this_01[LAGADCPBHJG];
                    return pBVar3;
                }
            }
            local_68 = this.PHBAHNDBBNJ.GetEnumerator();
            local_68.MoveNext();
            local_78 = local_68.Current;
            this_00 = local_78.Value;
            bVar2 = this_00.ContainsKey(LAGADCPBHJG);
            KVar1 = local_78;
            if (bVar2)
            {
                auVar3 = local_68.Current;
                local_78 = auVar3;
                this_01 = local_78.Value;
                if (this_01 != null)
                {
                    pBVar3 = this_01[LAGADCPBHJG];
                    return pBVar3;
                }
            }
        }
        bVar2 = this.NMLKKAGPBGP.ContainsKey(LAGADCPBHJG);
        if (!(bVar2))
        {
            return null;
        }
        this_01 = this.NMLKKAGPBGP;
        if (this_01 != null)
        {
            pBVar3 = this_01[LAGADCPBHJG];
            return pBVar3;
        }
        return null;
    }


    public void Awake()
    {
        Dictionary<int, BattleParty> pDVar1;
        Dictionary<int, List<int>> this_00;
        Dictionary<int, BattlePawn> pDVar2;
        Dictionary<int, Dictionary<int, BattlePawn>> this_01;
        List<Vector2> this_02;
        List<int> this_03;

        this.HJLFDPCPHNE = null;
        this.PEHHOGGPEND = null;
        pDVar1 = new();
        this.APIHALDILAG = pDVar1;
        pDVar1 = new();
        this.DIHDFGPMGMG = pDVar1;
        pDVar1 = new();
        this.MMBMMGCMMEA = pDVar1;
        pDVar1 = new();
        this.LAIMNCMCEOJ = pDVar1;
        this_00 = new();
        this.JOLJKDCDGGA = this_00;
        pDVar2 = new();
        this.NMLKKAGPBGP = pDVar2;
        this_01 = new();
        this.PHBAHNDBBNJ = this_01;
        pDVar2 = new();
        this.CEEDLJABCOK = pDVar2;
        pDVar2 = new();
        this.ODJKLGIGLEK = pDVar2;
        this_02 = new();
        this.OKNOEBAJFOH = this_02;
        this.JHKLKHGHPKE = 0;
        this.GEAIHIFBFFK = 0;
        this.FKKBIEBNFME = null;
        this.OCMHGMJKNJK = false;
        this.PBDNAGIAENM = 0;
        this.KFCKIPINCKF = 0;
        this.MGCMPNNPOAP = 0;
        this.PKGNIGMOKFK = 0;
        this_03 = new();
        this.DNGLLKILLDO = this_03;
        this.EHHBDMFKIIJ = null;
        this.KEFHOFMDMMP = false;
        this.NCFNGGLHKAD = null;
        this.ENCODMADMHK = null;
        this.LFOOHHLPLNH = false;
        this.EFFEBKHGIAE = null;
        return;
    }

    public void Update()
    {
        bool uVar1;
        BattleParty auVar3;
        KeyValuePair<int, BattleParty> KVar2;
        KeyValuePair<int, BattleParty> auStack_68;
        Dictionary<int, BattleParty>.Enumerator auStack_58;

        if ((this.LAIMNCMCEOJ) != (null))
        {
            auStack_58 = this.LAIMNCMCEOJ.GetEnumerator();
            uVar1 = auStack_58.MoveNext();
            while (uVar1)
            {
                KVar2 = auStack_58.Current;
                auStack_68 = KVar2;
                auVar3 = auStack_68.Value;
                auVar3.OnUpdate();
                uVar1 = auStack_58.MoveNext();
            }
        }
        return;
    }

    public void LateUpdate()
    {
        Vector3 value;
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        Transform pTVar3;
        GameObject this_00;
        Transform pTVar5;
        GameInfo this_01;
        UIManager this_02;
        UnityEngine.Object pOVar7;
        Camera[] pCVar8;
        ActionCameraData[] pAVar9;
        uint uVar10;
        float uVar11;
        float uVar12;
        float uVar13;
        Vector3 VVar14;
        Quaternion value_01;
        Vector3 VStack_a0;
        Vector3 VStack_90;

        pOVar7 = this.EHHBDMFKIIJ;
        bVar1 = pOVar7 != null;
        if (bVar1)
        {
            pTVar3 = this.EHHBDMFKIIJ.transform;
            VStack_90 = new();
            VVar14.z = VStack_90.z;
            VVar14.x = VStack_90.x;
            VVar14.y = VStack_90.y;
            pTVar3.localPosition = (VVar14);
            pTVar3 = this.EHHBDMFKIIJ.transform;
            VStack_a0 = new();
            value.y = VStack_a0.y;
            value.x = VStack_a0.x;
            value.z = VStack_a0.z;
            uVar13 = VStack_a0.z;
            uVar12 = VStack_a0.y;
            uVar11 = VStack_a0.x;
            pTVar3.localEulerAngles = (value);
            pTVar3 = this.EHHBDMFKIIJ.transform;
            pTVar3.localScale = (Vector3.one);
        }
        pOVar7 = this.FKKBIEBNFME;
        bVar1 = pOVar7 != null;
        if (bVar1)
        {
            pOVar7 = this.FKKBIEBNFME.runtimeAnimatorController;
            bVar1 = pOVar7 != null;
            if ((bVar1) && BDJPHIEDMBN != null)
            {
                uVar10 = 0;
                while (true)
                {
                    if ((BDJPHIEDMBN.Length) <= (uVar10))
                    {
                        break;
                    }
                    pCVar8 = this.BDJPHIEDMBN;
                    this_00 = pCVar8[uVar10].gameObject;
                    bVar1 = this_00.activeSelf;
                    if (bVar1)
                    {
                        pAVar9 = this.HPGPOJDLBGG;
                        if ((pAVar9[uVar10].UseWorldCoordinate) != (false))
                        {
                            pCVar8 = this.BDJPHIEDMBN;
                            pTVar3 = pCVar8[uVar10].transform;
                            pCVar8 = this.BDJPHIEDMBN;
                            pTVar5 = pCVar8[uVar10].transform;
                            VVar14 = pTVar5.localPosition;
                            pTVar3.position = (VVar14);
                            pCVar8 = this.BDJPHIEDMBN;
                            pTVar3 = pCVar8[uVar10].transform;
                            pCVar8 = this.BDJPHIEDMBN;
                            pTVar5 = pCVar8[uVar10].transform;
                            value_01 = pTVar5.localRotation;
                            pTVar3.rotation = (value_01);
                        }
                        this_01 = GameInfo.Instance;
                        GVar2 = this_01.GetStageType();
                        if (GVar2 != GameDefine.ESTAGE_TYPE.GUILD_WAR_BOSS)
                        {
                            this_02 = UIManager.Instance;
                            pCVar8 = this.BDJPHIEDMBN;
                            this_02.SetFovForMoreRatio(pCVar8[uVar10]);
                        }
                    }
                    pCVar8 = this.BDJPHIEDMBN;
                    uVar10 = (uVar10) + (1);
                }
            }
        }
        return;
    }

    public new void OnDestroy()
    {
        bool bVar3;
        int iVar4;
        bool uVar6;
        BattlePawn pOVar5;
        Dictionary<int, BattlePawn> this_00;
        UnityEngine.Object pOVar7;
        BattleParty lVar7;
        int uVar5;
        BattleParty this_01;
        BattleParty lVar8;
        BattleParty lVar9;
        BattleParty lVar10;
        List<int> this_02;
        Transform this_03;
        GameObject this_04;
        Dictionary<int, BattlePawn> pDVar9;
        Dictionary<int, BattleParty> pDVar10;
        Transform[] pTVar12;
        SkinnedMeshRenderer[] pSVar13;
        long lVar14;
        KeyValuePair<int, BattlePawn> auVar13;
        KeyValuePair<int, BattlePawn> KVar15;
        KeyValuePair<int, Dictionary<int, BattlePawn>> auVar15;
        KeyValuePair<int, BattleParty> auVar16;
        KeyValuePair<int, BattleParty> KVar16;
        KeyValuePair<int, List<int>> auVar17;
        Dictionary<int, BattlePawn>.Enumerator auStack_278;
        KeyValuePair<int, List<int>> auStack_250;
        Dictionary<int, BattlePawn>.Enumerator pDStack_1b0;
        KeyValuePair<int, BattleParty> auStack_180;
        Dictionary<int, BattlePawn>.Enumerator pDStack_140;
        KeyValuePair<int, Dictionary<int, BattlePawn>> auStack_110;
        Dictionary<int, BattlePawn>.Enumerator pDStack_100;
        Dictionary<int, BattlePawn>.Enumerator pDStack_d0;
        KeyValuePair<int, BattlePawn> auStack_a0;
        Dictionary<int, BattlePawn>.Enumerator pDStack_90;
        Dictionary<int, Dictionary<int, BattlePawn>>.Enumerator auStack_278_1;
        Dictionary<int, Dictionary<int, BattlePawn>>.Enumerator pDStack_d0_1;
        Dictionary<int, BattleParty>.Enumerator auStack_278_2;
        Dictionary<int, BattleParty>.Enumerator pDStack_170_2;
        Dictionary<int, BattleParty>.Enumerator pDStack_1b0_2;
        Dictionary<int, BattleParty>.Enumerator pDStack_1e0_2;
        Dictionary<int, BattleParty>.Enumerator pDStack_210_2;
        Dictionary<int, List<int>>.Enumerator auStack_278_3;
        Dictionary<int, List<int>>.Enumerator pDStack_240_3;

        if ((this.NMLKKAGPBGP) != (null))
        {
            auStack_278 = this.NMLKKAGPBGP.GetEnumerator();
            pDStack_90 = auStack_278;
            uVar6 = pDStack_90.MoveNext();
            while (uVar6)
            {
                auVar13 = pDStack_90.Current;
                auStack_a0 = auVar13;
                pOVar5 = auStack_a0.Value;
                bVar3 = pOVar5 != null;
                if (bVar3)
                {
                    pDVar9 = this.NMLKKAGPBGP;
                    KVar15 = pDStack_90.Current;
                    auStack_a0 = KVar15;
                    iVar4 = auStack_a0.Key;
                    pDVar9[iVar4] = null;
                    auStack_278 = this.NMLKKAGPBGP.GetEnumerator();
                    pDStack_90 = auStack_278;
                }
                uVar6 = pDStack_90.MoveNext();
            }
            this.NMLKKAGPBGP.Clear();
        }
        if ((this.PHBAHNDBBNJ) != (null))
        {
            auStack_278_1 = this.PHBAHNDBBNJ.GetEnumerator();
            pDStack_d0_1 = auStack_278_1;
            uVar6 = pDStack_d0_1.MoveNext();
            while (uVar6)
            {
                auVar15 = pDStack_d0_1.Current;
                auStack_110 = auVar15;
                this_00 = auStack_110.Value;
                auStack_278 = this_00.GetEnumerator();
                pDStack_100 = auStack_278;
                while (true)
                {
                    uVar6 = pDStack_100.MoveNext();
                    if (!uVar6)
                    {
                        break;
                    }
                    KVar15 = pDStack_100.Current;
                    auStack_a0 = KVar15;
                    pOVar7 = auStack_a0.Value;
                    bVar3 = pOVar7 != null;
                    if (bVar3)
                    {
                        KVar15 = pDStack_100.Current;
                        auStack_a0 = KVar15;
                        iVar4 = auStack_a0.Key;
                        this_00[iVar4] = null;
                        auStack_278 = this_00.GetEnumerator();
                        pDStack_100 = auStack_278;
                    }
                }
                this_00.Clear();
                uVar6 = pDStack_d0_1.MoveNext();
            }
            this.PHBAHNDBBNJ.Clear();
        }
        if ((this.CEEDLJABCOK) != (null))
        {
            auStack_278 = this.CEEDLJABCOK.GetEnumerator();
            pDStack_140 = auStack_278;
            uVar6 = pDStack_140.MoveNext();
            while (uVar6)
            {
                KVar15 = pDStack_140.Current;
                auStack_a0 = KVar15;
                pOVar7 = auStack_a0.Value;
                bVar3 = pOVar7 != null;
                if (bVar3)
                {
                    pDVar9 = this.CEEDLJABCOK;
                    KVar15 = pDStack_140.Current;
                    auStack_a0 = KVar15;
                    iVar4 = auStack_a0.Key;
                    pDVar9[iVar4] = null;
                    auStack_278 = this.CEEDLJABCOK.GetEnumerator();
                    pDStack_140 = auStack_278;
                }
                uVar6 = pDStack_140.MoveNext();
            }
            this.CEEDLJABCOK.Clear();
        }
        if ((this.LAIMNCMCEOJ) != (null))
        {
            auStack_278_2 = this.LAIMNCMCEOJ.GetEnumerator();
            pDStack_170_2 = auStack_278_2;
            uVar6 = pDStack_170_2.MoveNext();
            while (uVar6)
            {
                auVar16 = pDStack_170_2.Current;
                auStack_180 = auVar16;
                lVar7 = auStack_180.Value;
                if ((lVar7) != (null))
                {
                    pDVar10 = this.LAIMNCMCEOJ;
                    KVar16 = pDStack_170_2.Current;
                    auStack_180 = KVar16;
                    uVar5 = auStack_180.Key;
                    this_01 = pDVar10[uVar5];
                    this_01.OnDestroy();
                    pDVar10 = this.LAIMNCMCEOJ;
                    KVar16 = pDStack_170_2.Current;
                    auStack_180 = KVar16;
                    iVar4 = auStack_180.Key;
                    pDVar10[iVar4] = null;
                    auStack_278_2 = this.LAIMNCMCEOJ.GetEnumerator();
                    pDStack_170_2 = auStack_278_2;
                }
                uVar6 = pDStack_170_2.MoveNext();
            }
            this.LAIMNCMCEOJ.Clear();
        }
        if ((this.ODJKLGIGLEK) != (null))
        {
            this.ODJKLGIGLEK.Clear();
        }
        this.HJLFDPCPHNE = null;
        this.PEHHOGGPEND = null;
        if ((this.APIHALDILAG) != (null))
        {
            auStack_278_2 = this.APIHALDILAG.GetEnumerator();
            pDStack_1b0_2 = auStack_278_2;
            uVar6 = pDStack_1b0_2.MoveNext();
            while (uVar6)
            {
                KVar16 = pDStack_1b0_2.Current;
                auStack_180 = KVar16;
                lVar8 = auStack_180.Value;
                if ((lVar8) != (null))
                {
                    pDVar10 = this.APIHALDILAG;
                    KVar16 = pDStack_1b0_2.Current;
                    auStack_180 = KVar16;
                    iVar4 = auStack_180.Key;
                    pDVar10[iVar4] = null;
                    auStack_278_2 = this.APIHALDILAG.GetEnumerator();
                    pDStack_1b0_2 = auStack_278_2;
                }
                uVar6 = pDStack_1b0_2.MoveNext();
            }
            this.APIHALDILAG.Clear();
        }
        if ((this.DIHDFGPMGMG) != (null))
        {
            auStack_278_2 = this.DIHDFGPMGMG.GetEnumerator();
            pDStack_1e0_2 = auStack_278_2;
            uVar6 = pDStack_1e0_2.MoveNext();
            while (uVar6)
            {
                KVar16 = pDStack_1e0_2.Current;
                auStack_180 = KVar16;
                lVar9 = auStack_180.Value;
                if ((lVar9) != (null))
                {
                    pDVar10 = this.DIHDFGPMGMG;
                    KVar16 = pDStack_1e0_2.Current;
                    auStack_180 = KVar16;
                    iVar4 = auStack_180.Key;
                    pDVar10[iVar4] = null;
                    auStack_278_2 = this.DIHDFGPMGMG.GetEnumerator();
                    pDStack_1e0_2 = auStack_278_2;
                }
                uVar6 = pDStack_1e0_2.MoveNext();
            }
            this.DIHDFGPMGMG.Clear();
        }
        if ((this.MMBMMGCMMEA) != (null))
        {
            auStack_278_2 = this.MMBMMGCMMEA.GetEnumerator();
            pDStack_210_2 = auStack_278_2;
            uVar6 = pDStack_210_2.MoveNext();
            while (uVar6)
            {
                KVar16 = pDStack_210_2.Current;
                auStack_180 = KVar16;
                lVar10 = auStack_180.Value;
                if ((lVar10) != (null))
                {
                    pDVar10 = this.MMBMMGCMMEA;
                    KVar16 = pDStack_210_2.Current;
                    auStack_180 = KVar16;
                    iVar4 = auStack_180.Key;
                    pDVar10[iVar4] = null;
                    auStack_278_2 = this.MMBMMGCMMEA.GetEnumerator();
                    pDStack_210_2 = auStack_278_2;
                }
                uVar6 = pDStack_210_2.MoveNext();
            }
            this.MMBMMGCMMEA.Clear();
        }
        if ((this.JOLJKDCDGGA) != (null))
        {
            auStack_278_3 = this.JOLJKDCDGGA.GetEnumerator();
            pDStack_240_3 = auStack_278_3;
            uVar6 = pDStack_240_3.MoveNext();
            while (uVar6)
            {
                auVar17 = pDStack_240_3.Current;
                auStack_250 = auVar17;
                this_02 = auStack_250.Value;
                this_02.Clear();
                uVar6 = pDStack_240_3.MoveNext();
            }
            this.JOLJKDCDGGA.Clear();
        }
        uVar5 = 0;
        while (true)
        {
            if ((this.GJNHPNODNAN.Length) <= (uVar5))
            {
                uVar5 = 0;
                while (true)
                {
                    if ((this.AOHAPNMEEDF.Length) <= (uVar5))
                    {
                        this.OKNOEBAJFOH.Clear();
                        this.DNGLLKILLDO.Clear();
                        this.NCFNGGLHKAD = null;
                        this.ENCODMADMHK = null;
                        this.EFFEBKHGIAE = null;
                        this.BGFIHJKKGGH.Clear();
                        this.ResetSpecialCameraParent();
                        this.FKKBIEBNFME = null;
                        pOVar7 = this.EHHBDMFKIIJ;
                        bVar3 = pOVar7 != null;
                        if (bVar3)
                        {
                            this_04 = this.EHHBDMFKIIJ;
                            this_03 = this_04.transform;
                            this_03.parent = (null);
                            this.BDJPHIEDMBN = null;
                            this.HPGPOJDLBGG = null;
                            this.EHHBDMFKIIJ = null;
                        }
                        return;
                    }
                    pSVar13 = this.AOHAPNMEEDF;
                    lVar14 = uVar5;
                    if ((pSVar13.Length) <= (uVar5))
                    {
                        break;
                    }
                    uVar5 = (uVar5) + (1);
                    pSVar13[lVar14] = null;
                }
            }
            pTVar12 = this.GJNHPNODNAN;
            lVar14 = uVar5;
            if ((pTVar12.Length) <= (uVar5))
            {
                break;
            }
            uVar5 = (uVar5) + (1);
            pTVar12[lVar14] = null;
        }
    }

    public void ResetSpecialCameraParent()
    {
        bool bVar1;
        UPResourceManager this_00;
        Transform LFHPDGDKLJK;
        GameObject BGPFPBHEKJL;
        GameObject pOVar3;
        int uVar4;
        ActionCameraData[] pAVar5;
        Camera[] pCVar6;

        pOVar3 = this.EHHBDMFKIIJ;
        bVar1 = pOVar3 == null;
        if (!(bVar1))
        {
            this_00 = UPResourceManager.Instance;
            LFHPDGDKLJK = this.EHHBDMFKIIJ.transform;
            this_00.RequestManaged(LFHPDGDKLJK);
            var pOVar3_anim = this.FKKBIEBNFME;
            bVar1 = pOVar3_anim != null;
            if (bVar1)
            {
                this.FKKBIEBNFME.runtimeAnimatorController = null;
            }
            uVar4 = 0;
            while (true)
            {
                if ((this.BDJPHIEDMBN.Length) <= (uVar4))
                {
                    break;
                }
                pAVar5 = this.HPGPOJDLBGG;
                pAVar5[uVar4].UseWorldCoordinate = false;
                pCVar6 = this.BDJPHIEDMBN;
                BGPFPBHEKJL = pCVar6[uVar4].gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                uVar4 = (uVar4) + (1);
            }
        }
        return;
    }

    public BattlePartyManager()
    {
        Transform[] pTVar1;
        SkinnedMeshRenderer[] pSVar2;
        GameObject[] pGVar3;
        Color[] pCVar4;
        Dictionary<sbyte, int> this_00;
        Color CStack_90;
        Color CStack_80;
        Color CStack_70;
        Color CStack_60;
        Color CStack_50;

        pTVar1 = new Transform[25];
        this.GJNHPNODNAN = pTVar1;
        pSVar2 = new SkinnedMeshRenderer[25];
        this.AOHAPNMEEDF = pSVar2;
        pGVar3 = new GameObject[25];
        this.AJCLNMOAAIC = pGVar3;
        pCVar4 = new Color[5];
        CStack_50 = new Color(0.0f, 1.0f, 1.0f);
        pCVar4[0].r = CStack_50.r;
        pCVar4[0].g = CStack_50.g;
        pCVar4[0].b = CStack_50.b;
        pCVar4[0].a = CStack_50.a;
        CStack_60 = new Color(0.9f, 0.0f, 1.0f);
        pCVar4[1].r = CStack_60.r;
        pCVar4[1].g = CStack_60.g;
        pCVar4[1].b = CStack_60.b;
        pCVar4[1].a = CStack_60.a;
        CStack_70 = new Color(1.0f, 0.0f, 0.0f);
        pCVar4[2].r = CStack_70.r;
        pCVar4[2].g = CStack_70.g;
        pCVar4[2].b = CStack_70.b;
        pCVar4[2].a = CStack_70.a;
        CStack_80 = new Color(1.0f, 1.0f, 0.0f);
        pCVar4[3].r = CStack_80.r;
        pCVar4[3].g = CStack_80.g;
        pCVar4[3].b = CStack_80.b;
        pCVar4[3].a = CStack_80.a;
        CStack_90 = new Color(0.0f, 1.0f, 0.0f);
        pCVar4[4].r = CStack_90.r;
        pCVar4[4].g = CStack_90.g;
        pCVar4[4].b = CStack_90.b;
        pCVar4[4].a = CStack_90.a;
        this.EFHCHNDHINL = pCVar4;
        this_00 = new();
        this.BGFIHJKKGGH = this_00;
        return;
    }

    public BattleParty GetUserParty()
    {
        return HJLFDPCPHNE;
    }

    public Camera GetCurSkillCamera()
    {
        bool bVar1;
        GameObject this_00;
        Camera[] pCVar3;
        uint uVar4;

        uVar4 = 0;
        while (true)
        {
            if ((this.BDJPHIEDMBN.Length) <= (uVar4))
            {
                return null;
            }
            pCVar3 = this.BDJPHIEDMBN;
            this_00 = pCVar3[uVar4].gameObject;
            bVar1 = this_00.activeSelf;
            if (bVar1)
            {
                break;
            }
            uVar4 = (uVar4) + (1);
        }
        pCVar3 = this.BDJPHIEDMBN;
        if ((uVar4) < (pCVar3.Length))
        {
            return pCVar3[uVar4];
        }
        return null;
    }

    public List<BattlePawn> GetCurrentRoundAllPawnList(bool ABIOPGBEPPF)
    {
        int iVar1;
        List<BattlePawn> pLVar2;
        BattlePawn item;
        Stage this_00;
        List<int> this_01;
        int IDMNGAEOCBB;
        BattleParty this_02;

        pLVar2 = new();
        this_02 = this.HJLFDPCPHNE;
        if ((this_02) != (null))
        {
            IDMNGAEOCBB = 0;
            while (true)
            {
                iVar1 = this_02.GetMemberCount(ABIOPGBEPPF, true);
                if ((iVar1) <= (IDMNGAEOCBB))
                {
                    break;
                }
                item = this.HJLFDPCPHNE.GetMemberByIndex(IDMNGAEOCBB, ABIOPGBEPPF, true);
                pLVar2.Add(item);
                this_02 = this.HJLFDPCPHNE;
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
        }
        this_00 = Stage.Instance;
        iVar1 = this_00.CurrentRoundIndex;
        this_01 = this.GetPartyUIDListByRound(iVar1);
        if ((this_01) != (null))
        {
            iVar1 = this_01.Count;
            if ((0) < (iVar1))
            {
                pLVar2 = GetCurrentRoundAllPawnList_InnerFunction(this_01, pLVar2, ABIOPGBEPPF);
                return pLVar2;
            }
        }
        BattleUtility.SortPawnList_RealTimePvp(pLVar2);
        return pLVar2;
    }

    public List<BattlePawn> GetCurrentRoundAllPawnList_InnerFunction(List<int> unaff_x24, List<BattlePawn> unaff_x20, bool unaff_w19)
    {
        var index = 0;
        do
        {
            var iVar2 = unaff_x24[index];
            var this_00 = GetPartyByUID(iVar2);
            var IDMNGAEOCBB = 0;
            while (true)
            {
                iVar2 = this_00.GetMemberCount(unaff_w19, true);
                if (iVar2 <= IDMNGAEOCBB) break;
                var pBVar3 = this_00.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                var bVar1 = pBVar3 != null;
                if (bVar1)
                {
                    bVar1 = pBVar3.IsSummonPawn();
                    if (bVar1)
                    {
                        bVar1 = pBVar3.IsSummoned();
                        if (bVar1)
                        {
                            pBVar3 = this_00.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                            bVar1 = unaff_x20.Contains(pBVar3);
                            if (!bVar1)
                            {
                                pBVar3 = this_00.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                                unaff_x20.Add(pBVar3);
                            }
                        }
                    } else
                    {
                        pBVar3 = this_00.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                        bVar1 = unaff_x20.Contains(pBVar3);
                        if (!bVar1)
                        {
                            pBVar3 = this_00.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                            unaff_x20.Add(pBVar3);
                        }
                    }
                }
                IDMNGAEOCBB = IDMNGAEOCBB + 1;
            }
            index = index + 1;
            iVar2 = unaff_x24.Count;
            if (iVar2 <= index)
            {
                BattleUtility.SortPawnList_RealTimePvp(unaff_x20);
                return unaff_x20;
            }
        } while (true);
    }

    public List<int> GetPartyUIDListByRound(int NIAOLDPKEHA)
    {
        List<int> pLVar1;
        pLVar1 = this.JOLJKDCDGGA[NIAOLDPKEHA];
        return pLVar1;
    }

    public GameDefine.EPARTY_TYPE GetPartyType(int AGPPIFAPBJM)
    {
        BattleParty pTVar1;
        pTVar1 = this.LAIMNCMCEOJ[AGPPIFAPBJM];
        return pTVar1.LOHAAKJEKDK;
    }

    public BattleParty GetPartyByUID(int AGPPIFAPBJM)
    {
        bool bVar1;
        BattleParty pBVar2;
        string message;
        int local_24;

        bVar1 = this.LAIMNCMCEOJ.ContainsKey(AGPPIFAPBJM);
        if (bVar1)
        {
            pBVar2 = this.LAIMNCMCEOJ[AGPPIFAPBJM];
        }
        else
        {
            local_24 = AGPPIFAPBJM;
            message = string.Concat("GetPartyByUID error : ", local_24.ToString());
            LogClass.DebugLogError(message, null);
            pBVar2 = null;
        }
        return pBVar2;
    }

    public int GetGuildBossAccrueDamage()
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        int iVar3;
        BattlePawn this_00;
        BattleChartManager pBVar4;
        int IDMNGAEOCBB;
        BattleParty this_01;
        GameDefine.BattleChartStr GStack_90;
        GameDefine.BattleChartStr GStack_60;

        this_01 = this.PEHHOGGPEND;
        IDMNGAEOCBB = 0;
        do
        {
            iVar3 = this_01.GetMemberCount(true, false);
            if ((iVar3) <= (IDMNGAEOCBB))
            {
                return 0;
            }
            this_00 = this_01.GetMemberByIndex(IDMNGAEOCBB, true, false);
            bVar1 = this_00 != null;
            if (bVar1)
            {
                GVar2 = this_00.GetCharacterTypeEnum();
                if (GVar2 == GameDefine.ECHARACTER_TYPE.BOSS)
                {
                    pBVar4 = BattleChartManager.Instance;
                    iVar3 = this_00.GetUID();
                    GStack_60 = pBVar4.GetBattleChartEnemyStr(iVar3);
                    pBVar4 = BattleChartManager.Instance;
                    if ((this_00) != (null))
                    {
                        iVar3 = this_00.GetUID();
                        if ((pBVar4) != (null))
                        {
                            GStack_90 = pBVar4.GetBattleChartEnemyStr(iVar3);
                            return GStack_90.mTotalBossShieldDamageValue + GStack_60.mTotalDamageValue;
                        }
                    }
                }
            }
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        } while (true);
    }

    public void NotifyCnageValueForShowAttackRangeFromUI(bool EHBAEIFKANF)
    {
        Stage pSVar1;
        List<Vector2> LEFFDGDJLMK;
        BattlePawnSkillStr GStack_180;

        if (EHBAEIFKANF)
        {
            pSVar1 = Stage.Instance;
            pSVar1.HideAttackRange(false);
            this.OCMHGMJKNJK = true;
            pSVar1 = Stage.Instance;
            LEFFDGDJLMK = this.OKNOEBAJFOH;
            GStack_180 = new();
            pSVar1.ShowAttackRange(false, LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE.FOE_SIDE, null, GStack_180);
            return;
        }
        this.OCMHGMJKNJK = false;
        pSVar1 = Stage.Instance;
        pSVar1.HideAttackRange(false);
        return;
    }

    public void SetPriorityTargetAuto_ByTargetAIOption(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE IHNKCJCFOPN)
    {
        if (IHNKCJCFOPN == EAI_CUSTOMIZE_TARGET_OPTION_TYPE.NONE) return;
        this.HJLFDPCPHNE.SetPriorityTargetAuto_ByTargetAIOption();
        return;
    }

    public bool IsEnableTurnParty(int AGPPIFAPBJM)
    {
        return (this.MGCMPNNPOAP) == (AGPPIFAPBJM);
    }

    public void ResetSelectPawn(int AGPPIFAPBJM)
    {
        BattleParty this_00;

        this_00 = this.GetPartyByUID(AGPPIFAPBJM);
        this_00.ResetSelectPawn();
        this.ResetTargetMark();
        this.HideAllAttackGuide(AGPPIFAPBJM);
        this.HideAllShareDamageLine();
        return;
    }

    public void HideAllAttackGuide(int AGPPIFAPBJM)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        int LAGADCPBHJG;
        BattleParty this_00;
        BattleRule this_01;
        BattlePawn this_02;
        BattlePawn x;
        GameObject[] pGVar7;
        GameObject BGPFPBHEKJL;
        int lVar8;
        int IDMNGAEOCBB;

        lVar8 = 0;
        do
        {
            pGVar7 = this.AJCLNMOAAIC;
            BGPFPBHEKJL = pGVar7[lVar8];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            lVar8 = (lVar8) + (1);
        } while ((lVar8) != 25);
        if ((0) < (AGPPIFAPBJM))
        {
            this_00 = GetPartyByUID(AGPPIFAPBJM);
            if (this_00 != null)
            {
                this_01 = BattleRule.Instance;
                iVar3 = this_01.GetCurrentTurnPartyUID();
                iVar1 = this_00.FAAMEPPGLAJ;
                iVar4 = this_00.GetMemberCount(false, false);
                if ((0) < (iVar4))
                {
                    IDMNGAEOCBB = 0;
                    do
                    {
                        this_02 = this_00.GetMemberByIndex(IDMNGAEOCBB, false, false);
                        LAGADCPBHJG = this_02.GetUID();
                        bVar2 = this_00.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                        if (bVar2)
                        {
                            bVar2 = false;
                            this_02.SetVisibleEffect_Selectable(bVar2);
                        }
                        else if (iVar3 == iVar1)
                        {
                            x = this_00.GetSelectPawn();
                            bVar2 = x != this_02;
                            if (bVar2)
                            {
                                bVar2 = true;
                                this_02.SetVisibleEffect_Selectable(bVar2);
                            }
                        }
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                    } while ((iVar4) != (IDMNGAEOCBB));
                }
            }
        }
        this.JHKLKHGHPKE = 0;
        this.PBDNAGIAENM = 0;
        return;
    }

    public void HideAllSelectMark()
    {
        int iVar1;
        List<BattlePawn> this_00;
        BattlePawn pBVar2;
        int index;

        this_00 = this.GetCurrentRoundAllPawnList(true);
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            pBVar2 = this_00[index];
            if ((pBVar2) == (null))
            {
                break;
            }
            pBVar2.SetVisibleEffect_Selectable(false);
            pBVar2 = this_00[index];
            pBVar2.ShowSelectMark(false);
            index = (index) + (1);
        }
    }

    public void HideAllShareDamageLine()
    {
        this.HJLFDPCPHNE.HideAllShareDamageLine();
        this.PEHHOGGPEND.HideAllShareDamageLine();
        return;
    }

    public void NotifyBattleDecideEnd(BattleParty NPOJGFKGIFE, int GAOMHIDIAED, int JAGFKANNONE, int OPDMOBPPOEK, Vector2 ODLFELLHJPK, bool HNNIELBALEA, bool PFAHNFGLOCO, bool DEABGGFHENJ)
    {
        int iVar1;
        bool bVar3;
        GameDefine.ESTAGE_TYPE GVar4;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar5;
        BattlePawn this_00;
        GameInfo this_01;
        RealTimePvPManager pRVar6;
        TCPRealTimePVPData this_02;
        RealTimePvPManager.ETCP_SERVER_TYPE EODEHPPLFGM;

        this_00 = this.GetPawnByUID(GAOMHIDIAED, false);
        bVar3 = this_00 == null;
        if ((bVar3) || ((!(PFAHNFGLOCO)) && !IsEnoughActionPoint(NPOJGFKGIFE, GAOMHIDIAED, true, OPDMOBPPOEK, HNNIELBALEA)))
        {
            return;
        }
        this_01 = GameInfo.Instance;
        GVar4 = this_01.GetStageType();
        if (GVar4 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            bVar3 = this_00.IsDoingPassiveActiveSkill();
            if ((!(bVar3)) && (!(DEABGGFHENJ)))
            {
                pRVar6 = RealTimePvPManager.Instance;
                RVar5 = pRVar6.GetRealTimePvpState();
                if ((RVar5) != (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
                {
                    return;
                }
                bVar3 = EditorGameOption.ProtoBufRealTimePvp;
                if (bVar3)
                {
                    pRVar6 = RealTimePvPManager.Instance;
                    iVar1 = NPOJGFKGIFE.FAAMEPPGLAJ;
                    this_02 = new TCPRealTimePVPData_ProtoNotifyBattleDecideEnd(iVar1, GAOMHIDIAED, JAGFKANNONE, OPDMOBPPOEK, ODLFELLHJPK, HNNIELBALEA, PFAHNFGLOCO, false);
                    EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.MATCHING;
                }
                else
                {
                    pRVar6 = RealTimePvPManager.Instance;
                    iVar1 = NPOJGFKGIFE.FAAMEPPGLAJ;
                    this_02 = new TCPRealTimePVPData_NotifyBattleDecideEnd(iVar1, GAOMHIDIAED, JAGFKANNONE, OPDMOBPPOEK, ODLFELLHJPK, HNNIELBALEA, PFAHNFGLOCO, false);
                    EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.BATTLE;
                }
                pRVar6.Send(EODEHPPLFGM, this_02);
                pRVar6 = RealTimePvPManager.Instance;
                if ((pRVar6) != (null))
                {
                    pRVar6.ShowArenaBlock();
                    return;
                }
            }
        }
        this.Inner_NotifyBattleDecideEnd(NPOJGFKGIFE, GAOMHIDIAED, JAGFKANNONE, OPDMOBPPOEK, ODLFELLHJPK, HNNIELBALEA, PFAHNFGLOCO, DEABGGFHENJ);
        return;
    }

    public bool IsEnoughActionPoint(BattleParty NPOJGFKGIFE, int GAOMHIDIAED, bool KGEPJNKJMFC, int OPDMOBPPOEK, bool HNNIELBALEA = false)
    {
        int iVar1;
        bool bVar2;
        BattlePawn this_00;
        BattlePawnSkillStr GStack_f8;

        if ((NPOJGFKGIFE) != (null))
        {
            if (NPOJGFKGIFE.LOHAAKJEKDK == EPARTY_TYPE.NEUTRAL || NPOJGFKGIFE.LOHAAKJEKDK == EPARTY_TYPE.ENEMY_FRIEND || NPOJGFKGIFE.LOHAAKJEKDK == EPARTY_TYPE.USER_FRIEND)
            {
                return true;
            }
            iVar1 = NPOJGFKGIFE.DEFDPFEDBGL;
            this_00 = this.GetPawnByUID(GAOMHIDIAED, false);
            bVar2 = this_00 == null;
            if (!(bVar2))
            {
                if (KGEPJNKJMFC)
                {
                    GStack_f8 = this_00.GetNormalSkill(OPDMOBPPOEK, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    if (!(HNNIELBALEA))
                    {
                        return (GStack_f8.mUseAP) <= (iVar1);
                    }
                }
                return (0) < (iVar1);
            }
        }
        return false;
    }

    public void Inner_NotifyBattleDecideEnd(BattleParty NPOJGFKGIFE, int GAOMHIDIAED, int JAGFKANNONE, int OPDMOBPPOEK, Vector2 ODLFELLHJPK, bool HNNIELBALEA, bool PFAHNFGLOCO, bool DEABGGFHENJ)
    {
        bool bVar1;
        int iVar2;
        ECHARACTER_TYPE GVar3;
        Stage pSVar4;
        GameInfo this_00;
        UI_Battle pUVar5;
        BattlePawn this_01;
        BattlePawn IGBLBAECHJP;
        ReplayManager this_02;
        TCPRealTimePVPData_NotifyBattleDecideEnd this_03;
        BattleRule this_04;
        int method_00;
        BattlePawnSkillStr GStack_118;

        Flag.IsReturnMyTurnInBattle = false;
        Flag.IsReturnEnemyTurnInBattle = false;
        pSVar4 = Stage.Instance;
        pSVar4.HideAttackRange(false);
        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsAutoBattle;
        if (!(bVar1))
        {
            pUVar5 = UI_Battle.Instance;
            pUVar5.OffEnemyInfo();
            pUVar5 = UI_Battle.Instance;
            pUVar5.OffPlayerInfo();
        }
        this_01 = this.GetPawnByUID(GAOMHIDIAED, false);
        IGBLBAECHJP = this.GetPawnByUID(JAGFKANNONE, false);
        bVar1 = this_01.IsDoingPassiveActiveSkill();
        if ((!(bVar1)) && (!(DEABGGFHENJ)))
        {
            this_02 = ReplayManager.Instance;
            iVar2 = NPOJGFKGIFE.FAAMEPPGLAJ;
            this_03 = new TCPRealTimePVPData_NotifyBattleDecideEnd(iVar2, GAOMHIDIAED, JAGFKANNONE, OPDMOBPPOEK, ODLFELLHJPK, HNNIELBALEA, PFAHNFGLOCO, false);
            this_02.AddReplayBuffer(this_03);
        }
        this.PKGNIGMOKFK = GAOMHIDIAED;
        this.HideAllAttackGuide(0);
        this.HideAllShareDamageLine();
        pSVar4 = Stage.Instance;
        pSVar4.HideAttackRange(true);
        this_01.SetDoingReActSkill(DEABGGFHENJ);
        GStack_118 = this_01.GetNormalSkill(OPDMOBPPOEK, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((GStack_118.mIsCharacterUseAgain) == (false))
        {
            NPOJGFKGIFE.SetDidActionPawn(GAOMHIDIAED, (0) < (GStack_118.mWaitingCoolTime_Origin));
        }
        NPOJGFKGIFE.HMJJCCNAMAO = true;
        if (!(PFAHNFGLOCO))
        {
            bVar1 = IGBLBAECHJP != null;
            if (bVar1)
            {
                iVar2 = this_01.GetCurrentActiveSkillIndex();
                NPOJGFKGIFE.SetCoopInfo(GAOMHIDIAED, iVar2, JAGFKANNONE);
            }
        }
        this_04 = BattleRule.Instance;
        this_04.NotifyBattleDecideEnd(GAOMHIDIAED, JAGFKANNONE, OPDMOBPPOEK, ODLFELLHJPK);
        pUVar5 = UI_Battle.Instance;
        pUVar5.ShowCharInfo(0);
        bVar1 = IGBLBAECHJP != null;
        if (((GStack_118.mTypeEnum) == (ESKILL_TYPE.DAMAGE)) && (bVar1))
        {
            pUVar5 = UI_Battle.Instance;
            pUVar5.ShowTargetMark(IGBLBAECHJP, UI_Battle_Target_Boss.eCOLOR.RED);
            //method_00 = IGBLBAECHJP;
        }
        if ((GStack_118.mWaitingCoolTime_Origin) < (1))
        {
            if (DEABGGFHENJ)
            {
                NPOJGFKGIFE.HideAllSelectMark();
                NPOJGFKGIFE.HideSelectableMark();
                pSVar4 = Stage.Instance;
                if ((pSVar4) != (null))
                {
                    pSVar4.HideAttackRange(false);
                    return;
                }
                return;
            }
            method_00 = GStack_118.mUseAP;
        }
        else
        {
            GVar3 = this_01.GetCharacterTypeEnum();
            if (GVar3 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
            {
                if (DEABGGFHENJ)
                {
                    NPOJGFKGIFE.HideAllSelectMark();
                    NPOJGFKGIFE.HideSelectableMark();
                    pSVar4 = Stage.Instance;
                    if ((pSVar4) != (null))
                    {
                        pSVar4.HideAttackRange(false);
                        return;
                    }
                    return;
                }
                method_00 = GStack_118.mUseAP;
            }
            else 
            {
                method_00 = 1;
            }
        }
        NPOJGFKGIFE.MinusActionPoint(method_00, this_01);
        NPOJGFKGIFE.HideAllSelectMark();
        NPOJGFKGIFE.HideSelectableMark();
        pSVar4 = Stage.Instance;
        if ((pSVar4) != (null))
        {
            pSVar4.HideAttackRange(false);
            return;
        }
        return;
    }

    public void ResetTargetMark()
    {
        int iVar1;
        List<BattlePawn> this_00;
        BattlePawn this_01;
        Stage this_02;
        int index;

        this_00 = this.GetCurrentRoundAllPawnList(true);
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                this_02 = Stage.Instance;
                this_02.HideTileTargetMarkAll();
                return;
            }
            this_01 = this_00[index];
            if ((this_01) == (null))
            {
                break;
            }
            this_01.HideTargetMarkAll();
            index = (index) + (1);
        }
    }

    public bool SelectPawn(BattleParty NPOJGFKGIFE, int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;
        BattlePawn pBVar3;
        BattlePartyManager this_00;

        pBVar3 = NPOJGFKGIFE.GetSelectPawn();
        bVar1 = pBVar3 == null;
        if (((0) < (LAGADCPBHJG)) && (!(bVar1)))
        {
            this_00 = BattlePartyManager.Instance;
            pBVar3 = this_00.GetPawnByUID(LAGADCPBHJG, false);
            iVar2 = pBVar3.GetPartyUID();
            if ((iVar2) == (NPOJGFKGIFE.FAAMEPPGLAJ))
            {
                pBVar3 = NPOJGFKGIFE.GetSelectPawn();
                iVar2 = pBVar3.GetUID();
                if ((iVar2) == (LAGADCPBHJG))
                {
                    this.HideAllAttackGuide(0);
                    this.HideAllShareDamageLine();
                    if ((NPOJGFKGIFE) != (null))
                    {
                        bVar1 = NPOJGFKGIFE.SelectPawn(LAGADCPBHJG);
                        NPOJGFKGIFE.CheckAllCoopInfo(LAGADCPBHJG, 0);
                        return bVar1;
                    }
                    return false;
                }
            }
        }
        this.ResetTargetMark();
        this.HideAllAttackGuide(0);
        this.HideAllShareDamageLine();
        if ((NPOJGFKGIFE) != (null))
        {
            bVar1 = NPOJGFKGIFE.SelectPawn(LAGADCPBHJG);
            NPOJGFKGIFE.CheckAllCoopInfo(LAGADCPBHJG, 0);
            return bVar1;
        }
        return false;
    }

    public void HideAllPriorityMarkForTutorial(EPARTY_TYPE KJOBEDEELDL)
    {
        bool bVar1;
        int iVar2;
        BattlePawn pBVar3;
        int iVar4;

        if (KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER))
        {
            iVar2 = this.HJLFDPCPHNE.GetMemberCount(false, false);
            if ((0) < (iVar2))
            {
                iVar4 = 0;
                do
                {
                    pBVar3 = this.HJLFDPCPHNE.GetMemberByIndex(iVar4, false, false);
                    bVar1 = pBVar3 != null;
                    if (bVar1)
                    {
                        pBVar3.ResetTargetRimColorValue();
                        pBVar3.HideTargetMarkAll();
                    }
                    iVar4 = (iVar4) + (1);
                } while ((iVar2) != (iVar4));
            }
        }
        else
        {
            iVar2 = this.PEHHOGGPEND.GetMemberCount(false, false);
            if ((0) < (iVar2))
            {
                iVar4 = 0;
                do
                {
                    pBVar3 = this.PEHHOGGPEND.GetMemberByIndex(iVar4, false, false);
                    bVar1 = pBVar3 != null;
                    if (bVar1)
                    {
                        pBVar3.ResetTargetRimColorValue();
                        pBVar3.HideTargetMarkAll();
                    }
                    iVar4 = (iVar4) + (1);
                } while ((iVar2) != (iVar4));
            }
        }
        return;
    }

    public BattleParty GetEnemyParty()
    {
        return this.PEHHOGGPEND;
    }

    public void SetForceClickTilePosForTutorial(Vector2 ILFONPCPNGD)
    {
        this.HJLFDPCPHNE.SetForceClickTilePosForTutorial(ILFONPCPNGD);
        return;
    }

    public void ShowAllPriorityMarkForTutorial(EPARTY_TYPE KJOBEDEELDL, bool ACLGINEJHLO, bool JCJBCADKMFE)
    {
        bool bVar1;
        int iVar2;
        BattlePawn pBVar3;
        int iVar4;

        if (KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER))
        {
            iVar2 = this.HJLFDPCPHNE.GetMemberCount(false, false);
            if ((0) < (iVar2))
            {
                iVar4 = 0;
                do
                {
                    pBVar3 = this.HJLFDPCPHNE.GetMemberByIndex(iVar4, false, false);
                    bVar1 = pBVar3 != null;
                    if (bVar1)
                    {
                        pBVar3.SetTargetRimColorValue();
                        pBVar3.SetTargetMark(true, ACLGINEJHLO, JCJBCADKMFE);
                    }
                    iVar4 = (iVar4) + (1);
                } while ((iVar2) != (iVar4));
            }
        }
        else
        {
            iVar2 = this.PEHHOGGPEND.GetMemberCount(false, false);
            if ((0) < (iVar2))
            {
                iVar4 = 0;
                do
                {
                    pBVar3 = this.PEHHOGGPEND.GetMemberByIndex(iVar4, false, false);
                    bVar1 = pBVar3 != null;
                    if (bVar1)
                    {
                        pBVar3.SetTargetRimColorValue();
                        pBVar3.SetTargetMark(true, ACLGINEJHLO, JCJBCADKMFE);
                    }
                    iVar4 = (iVar4) + (1);
                } while ((iVar2) != (iVar4));
            }
        }
        return;
    }

    public void EnableController(int AGPPIFAPBJM)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattleParty pBVar3;
        GameInfo this_00;
        UI_Battle this_01;

        bVar1 = this.LAIMNCMCEOJ.ContainsKey(AGPPIFAPBJM);
        if (!(bVar1))
        {
            LogClass.DebugLog("UID does not exist in EnableController.", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        GVar2 = this.GetPartyType(AGPPIFAPBJM);
        if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
        {
            pBVar3 = this.GetPartyByUID(AGPPIFAPBJM);
            if ((pBVar3.HMJJCCNAMAO) != (false))
            {
                this_00 = GameInfo.Instance;
                bVar1 = this_00.IsAutoBattle;
                if (!(bVar1))
                {
                    if ((pBVar3.OLLHKJLKODJ.HFHOBOHMKPC) != BattleController.EControlType.NETWORK)
                    {
                        this_01 = UI_Battle.Instance;
                        this_01.ShowTurnEndButton(true);
                    }
                }
            }
        }
        pBVar3 = this.LAIMNCMCEOJ[AGPPIFAPBJM];
        pBVar3.EnableController();
        return;
    }

    public void CreateParty(int IABDOMPPNDG, bool DHLGJNGHKDK)
    {
        int iVar7;
        int KDOKMHPKKFB;
        byte bVar8;
        ESPELL_TYPE sVar9;
        Dictionary<int, NexusBuffObj> this_00;
        EPARTY_TYPE uVar10;
        List<List<BattlePawnSpellStr>> pLVar11;
        bool bVar13;
        bool bVar14;
        GameDefine.ESTAGE_TYPE GVar15;
        int iVar16;
        int uVar17;
        int uVar18;
        int iVar19;
        int uVar20;
        int iVar21;
        int iVar22;
        int iVar23;
        EPARTY_TYPE GVar24;
        GameDefine.EFRIEND_FOE_TYPE GVar25;
        int iVar26;
        int iVar27;
        List<ArrangedChar> this_01;
        UPTutorialManager this_02;
        List<EquipmentObj> pLVar31;
        UserCharacterSkillStr GVar32;
        RealTimePvPManager pRVar33;
        UserInfo pUVar34;
        BattleToolManager pBVar35;
        GameInfo pGVar36;
        ReplayManager pRVar38;
        TCPRealTimePVPData pTVar39;
        bool uVar40;
        Dictionary<int, int> this_03;
        Dictionary<int, int> this_04;
        Dictionary<int, int> this_05;
        Dictionary<int, int> this_06;
        BattlePawn pBVar41;
        List<BattlePawnSpellStr> pLVar42;
        List<int> pLVar43;
        BattlePawn pBVar44;
        TableManager pTVar45;
        List<JoinBattleCharacterStr> pLVar46;
        BattleParty pBVar47;
        UPResourceManager pUVar48;
        Projectile pPVar49;
        EffectData pEVar50;
        ScreenFlashEffectScriptableObjectData pMVar51;
        IEnumerator routine;
        List<CharacterPlacementTableStr> this_07;
        int iVar52;
        Dictionary<int, BattleParty> pDVar55;
        int iVar57;
        int uVar58;
        int iVar59;
        int piVar60;
        int index;
        CommonRscEnumData.Data pCVar61;
        int index_00;
        PlacementTableStr GBOKKMKAPFM;
        StageStr GStack_2660;
        ArrangedChar GStack_2238;
        BattlePawnStatStr GStack_2108;
        ArrangedChar GStack_2068;
        ArrangedChar GStack_1f30;
        ArrangedChar GStack_1e28;
        BattlePawnStatStr GStack_1d20;
        ArrangedChar GStack_1c80;
        ArrangedChar GStack_1b78;
        ArrangedChar GStack_1a70;
        BattlePawnStatStr GStack_1968;
        ArrangedChar GStack_18c8;
        ArrangedChar GStack_17c0;
        BattlePawnStatStr GStack_15b0;
        ArrangedChar GStack_14e8;
        ArrangedChar GStack_13e0;
        ArrangedChar GStack_12d8;
        CharacterTableStr GStack_fa8;
        Dictionary<int, NexusBuffObj>.Enumerator local_740;

        ArrangedChar local_390;
        ArrangedChar auStack_2568;
        ArrangedChar local_10c0;
        ArrangedChar local_11d0;
        ArrangedChar local_16b8;
        EquipmentCostumeStr local_1510;
        EquipmentCostumeStr local_2130;
        KeyValuePair<int, NexusBuffObj> local_858;
        Dictionary<int, List<JoinBattleCharacterStr>> local_2668;
        JoinBattleCharacterStr local_710;

        Dictionary<int, List<int>> pBVar28;
        int fVar2;
        KeyValuePair<int, NexusBuffObj> auVar62;
        KeyValuePair<int, List<JoinBattleCharacterStr>> auVar62_kp;
        List<JoinBattleCharacterStr> pBVar29;
        BattleParty pBVar29_bp;
        BattlePawnSpellStr local_390_sp;

        uVar17 = 1;
        if (DHLGJNGHKDK)
        {
            uVar17 = ((IABDOMPPNDG) * (10)) | (1);
            iVar52 = ((IABDOMPPNDG) * (10)) + (0x3e9);
        }
        else
        {
            iVar52 = 0x3e9;
        }
        this.MJIOLGAAKOJ = uVar17;
        this.EENHKNBIABD = iVar52;
        this.HOEBIAOEJDA = uVar17;
        this.LMAFFNKCHEI = iVar52;
        bVar13 = IsUserTypeUID(GameDefine.EPARTY_TYPE.USER);
        if (bVar13)
        {
            iVar52 = this.MJIOLGAAKOJ;
            this.MJIOLGAAKOJ = (iVar52) + (1);
        }
        else
        {
            iVar52 = this.EENHKNBIABD;
            this.EENHKNBIABD = (iVar52) + (1);
        }
        if (DHLGJNGHKDK)
        {
            bVar13 = this.JOLJKDCDGGA.ContainsKey(IABDOMPPNDG);
            if (!(bVar13))
            {
                pBVar28 = this.JOLJKDCDGGA;
                pBVar28.Add(IABDOMPPNDG, new());
            }
            if (((IABDOMPPNDG) != (0)) && (DHLGJNGHKDK))
            {
                bVar13 = false;
                goto LAB_01a09cbc;
            }
            bVar13 = true;
        }
        else
        {
            if ((0) < (IABDOMPPNDG))
            {
                iVar57 = 0;
                do
                {
                    bVar13 = this.JOLJKDCDGGA.ContainsKey(iVar57);
                    if (!(bVar13))
                    {
                        pBVar28 = this.JOLJKDCDGGA;
                        pBVar28.Add(iVar57, new());
                    }
                    iVar57 = (iVar57) + (1);
                } while ((IABDOMPPNDG) != (iVar57));
                if (((IABDOMPPNDG) != (0)) && (DHLGJNGHKDK))
                {
                    bVar13 = false;
                    goto LAB_01a09cbc;
                }
                bVar13 = true;
            } else
            {
                bVar13 = ((IABDOMPPNDG) == (0)) || (!(DHLGJNGHKDK));
            }
        }
        local_2668 = new();
        bVar14 = EditorGameOption.IsReplayMode;
        if (bVar14)
        {
            pRVar38 = ReplayManager.Instance;
            local_2668 = pRVar38.GetBattleJoinCharacterInfo(true, 0);
        }
        else
        {
            iVar57 = (iVar52) + (100);
            bVar14 = EditorGameOption.IsBattleToolMode;
            if (bVar14)
            {
                pBVar35 = BattleToolManager.Instance;
                this_01 = pBVar35.GetArrangedCharPlayerList();
            }
            else
            {
                pGVar36 = GameInfo.Instance;
                GVar15 = pGVar36.GetStageType();
                if (GVar15 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    pRVar33 = RealTimePvPManager.Instance;
                    this_01 = pRVar33.GetUserArrangedCharList();
                }
                else
                {
                    bVar14 = Flag.IsOpenning;
                    if (bVar14)
                    {
                        this_02 = UPTutorialManager.Instance;
                        this_01 = this_02.LoadArrangedChars();
                    }
                    else
                    {
                        pUVar34 = UserInfo.Instance;
                        this_01 = pUVar34.LoadArrangedChars(false);
                    }
                }
            }
            iVar26 = 0;
            while (true)
            {
                iVar16 = this_01.Count;
                if ((iVar16) <= (iVar26))
                {
                    break;
                }
                bVar14 = EditorGameOption.IsBattleToolMode;
                if (!bVar14 || this_01[iVar26].mPartyTypeForBattleTool == EPARTY_TYPE.USER)
                {
                    local_710 = new();
                    Inlined.FUN_01b270e0(ref local_710);
                    local_390 = this_01[iVar26];
                    if (local_390.mNexusObj.mUid < (1))
                    {
                        local_390 = this_01[iVar26];
                        local_710.mCharacterTableID = local_390.mCharObj.mID;
                        auStack_2568 = this_01[iVar26];
                        local_710.mCharacterLevel = auStack_2568.mCharObj.mLevel;
                        local_710.mIsNexus = false;
                        local_710.mPartyTypeEnum = EPARTY_TYPE.USER;
                        local_10c0 = this_01[iVar26];
                        if ((local_10c0.mIsLeader) == (false))
                        {
                            local_710.mIsLeader = false;
                            local_710.mLeaderSkillLevel = 0;
                            local_710.mLeaderSkillTableID = 0;
                        }
                        else
                        {
                            local_710.mIsLeader = true;
                            local_390 = this_01[iVar26];
                            local_710.mLeaderSkillTableID = local_390.mCharObj.mSkill_leader;
                            auStack_2568 = this_01[iVar26];
                            local_710.mLeaderSkillLevel = auStack_2568.mCharObj.mSkill_leader_level;
                        }
                        local_390 = this_01[iVar26];
                        iVar27 = 0;
                        local_710.mServerUID = local_390.mCharObj.mUID;
                        while (true)
                        {
                            local_390 = this_01[iVar26];
                            iVar16 = local_390.mCharObj.mSkillInfoList.Count;
                            if ((iVar16) <= (iVar27))
                            {
                                break;
                            }
                            local_390 = this_01[iVar26];
                            GVar32 = local_390.mCharObj.mSkillInfoList[iVar27];
                            var uVar17_1 = GVar32.mNaturalTypeEnum;
                            if ((uVar17_1) == ESKILL_NATURAL_TYPE.LEADER_SKILL)
                            {
                                local_710.mLeaderSkillLevel = GVar32.mLevel;
                            }
                            else if (uVar17_1 == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
                            {
                                local_710.mNormalSkillLevelList.Add(GVar32.mLevel);
                            }
                            iVar27 = (iVar27) + (1);
                        }
                        local_390 = this_01[iVar26];
                        if ((local_390.mCharObj.mChain_skill_level_list) != (null))
                        {
                            iVar27 = 0;
                            while (true)
                            {
                                local_390 = this_01[iVar26];
                                iVar16 = local_390.mCharObj.mChain_skill_level_list.Count;
                                if ((iVar16) <= (iVar27))
                                {
                                    break;
                                }
                                local_390 = this_01[iVar26];
                                iVar16 = local_390.mCharObj.mChain_skill_level_list[iVar27];
                                pLVar43 = local_710.mChainSkillLevelList;
                                if ((0) < (iVar16))
                                {
                                    local_390 = this_01[iVar26];
                                    iVar16 = local_390.mCharObj.mChain_skill_level_list[iVar27];
                                    pLVar43.Add(iVar16);
                                }
                                iVar27 = (iVar27) + (1);
                            }
                        }
                        pGVar36 = GameInfo.Instance;
                        GVar15 = pGVar36.GetStageType();
                        if (GVar15 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                        {
                            pRVar33 = RealTimePvPManager.Instance;
                            local_390 = this_01[iVar26];
                            local_710.mEquipmentList = pRVar33.GetUserInstalledEquipList(local_390.mCharObj.mUID);
                        }
                        else
                        {
                            local_390 = this_01[iVar26];
                            if ((local_390.mIsFriend) == (false))
                            {
                                pUVar34 = UserInfo.Instance;
                                local_390 = this_01[iVar26];
                                local_710.mEquipmentList = pUVar34.GetInstalledEquips(local_390.mCharObj.mUID);
                            }
                            else
                            {
                                pUVar34 = UserInfo.Instance;
                                var local_390_fr = pUVar34.mFriendRepObj;
                                local_710.mEquipmentList = local_390_fr.mEquipObjs;
                            }
                        }
                        auStack_2568 = this_01[iVar26];
                        var auStack_848 = auStack_2568;
                        local_1510 = Inlined.FUN_01a25344(auStack_848.mCharObj);
                        local_710.mCostumeInfo = local_1510;
                        local_10c0 = this_01[iVar26];
                        local_710.mUltimate_Transcendence_Level = local_10c0.mCharObj.mUltimate_transcendence_level;
                        local_11d0 = this_01[iVar26];
                        fVar2 = local_710.mCharacterTableID;
                        local_710.mIsFriend = local_11d0.mIsFriend;
                        GStack_12d8 = this_01[iVar26];
                        iVar16 = GStack_12d8.mCharObj.mLevel;
                        GStack_13e0 = this_01[iVar26];
                        iVar7 = GStack_13e0.mCharObj.mEnchant_level;
                        GStack_14e8 = this_01[iVar26];
                        KDOKMHPKKFB = GStack_14e8.mCharObj.mUltimate_transcendence_level;
                        GStack_15b0 = UtilityClass.GetStat_Normal(fVar2, iVar16, iVar7, KDOKMHPKKFB);
                        local_710.mNormalStat = GStack_15b0;
                        fVar2 = local_710.mCharacterTableID;
                        local_16b8 = this_01[iVar26];
                        iVar16 = local_16b8.mCharObj.mLevel;
                        GStack_17c0 = this_01[iVar26];
                        pLVar31 = local_710.mEquipmentList;
                        iVar7 = GStack_17c0.mCharObj.mEnchant_level;
                        GStack_18c8 = this_01[iVar26];
                        GStack_1968 = UtilityClass.GetStat_Equip(fVar2, iVar16, iVar7, pLVar31, GStack_18c8.mCharObj.mUltimate_transcendence_level);
                        local_710.mEquipStat = GStack_1968;
                        fVar2 = local_710.mCharacterTableID;
                        GStack_1a70 = this_01[iVar26];
                        iVar16 = GStack_1a70.mCharObj.mLevel;
                        GStack_1b78 = this_01[iVar26];
                        pLVar31 = local_710.mEquipmentList;
                        iVar7 = GStack_1b78.mCharObj.mEnchant_level;
                        GStack_1c80 = this_01[iVar26];
                        GStack_1d20 = UtilityClass.GetStat_Set(fVar2, iVar16, iVar7, pLVar31, GStack_1c80.mCharObj.mUltimate_transcendence_level);
                        local_710.mSetStat = GStack_1d20;
                        fVar2 = local_710.mCharacterTableID;
                        GStack_1e28 = this_01[iVar26];
                        iVar16 = GStack_1e28.mCharObj.mLevel;
                        GStack_1f30 = this_01[iVar26];
                        iVar7 = GStack_1f30.mCharObj.mEnchant_level;
                        var local_390_jbc = local_710;
                        var local_1f60 = local_390_jbc.mCostumeInfo;
                        GStack_2068 = this_01[iVar26];
                        local_2130 = local_1f60;
                        GStack_2108 = UtilityClass.GetStat_Costume(fVar2, iVar16, iVar7, local_2130, GStack_2068.mCharObj.mUltimate_transcendence_level);
                        local_710.mCostumeStat = GStack_2108;
                        GStack_2238 = this_01[iVar26];
                        local_710.mCollectionEffectApplyStatTypeEnum = GStack_2238.mCharObj.mCharacterStatType;
                        if ((GStack_2238.mCharObj.mCharacterStatType) == ECHARACTER_STAT_TYPE.NONE)
                        {
                            pTVar45 = TableManager.Instance;
                            var local_390_chara = pTVar45.GetCharacterTable(local_710.mCharacterTableID);
                            local_710.mCollectionEffectApplyStatTypeEnum = local_390_chara.mCharacterStatType;
                        }
                        local_390 = this_01[iVar26];
                        local_710.mCollectionEffectApplyCount = local_390.mCharObj.mDirectionList.Count;
                    }
                    else
                    {
                        local_390 = this_01[iVar26];
                        local_710.mCharacterTableID = local_390.mNexusObj.mId;
                        auStack_2568 = this_01[iVar26];
                        var auStack_848 = auStack_2568;
                        local_710.mCharacterLevel = Inlined.FUN_01b27328(auStack_848.mNexusObj);
                        local_710.mIsLeader = false;
                        local_710.mIsNexus = true;
                        local_710.mLeaderSkillLevel = 0;
                        local_710.mLeaderSkillTableID = 0;
                        local_710.mPartyTypeEnum = EPARTY_TYPE.USER_FRIEND;
                        local_10c0 = this_01[iVar26];
                        local_710.mServerUID = local_10c0.mNexusObj.mUid;
                        pTVar45 = TableManager.Instance;
                        var local_11d0_cha = pTVar45.GetCharacterTable(local_710.mCharacterTableID);
                        bVar8 = local_11d0_cha.mGrade;
                        uVar17 = 0;
                        while (true)
                        {
                            local_390 = this_01[iVar26];
                            pLVar43 = local_710.mNormalSkillLevelList;
                            if ((local_390.mNexusObj.mSkillLevels.Length) <= (uVar17))
                            {
                                break;
                            }
                            local_390 = this_01[iVar26];
                            pLVar43.Add(local_390.mNexusObj.mSkillLevels[uVar17]);
                            uVar17 = (uVar17) + (1);
                        }
                        pLVar31 = new();
                        local_710.mCostumeInfo = new();
                        local_710.mEquipmentList = pLVar31;
                        local_710.mNormalStat = BattlePawnStatStr.New();
                        pTVar45 = TableManager.Instance;
                        local_390 = this_01[iVar26];
                        iVar16 = pTVar45.GetNexusAttack(bVar8, local_390.mNexusObj.mAttack_level);
                        local_710.mNormalStat.mAttackValue = iVar16;
                        pTVar45 = TableManager.Instance;
                        auStack_2568 = this_01[iVar26];
                        iVar16 = pTVar45.GetNexusDefense(bVar8, auStack_2568.mNexusObj.mDefense_level);
                        local_710.mNormalStat.mDefenseValue = iVar16;
                        pTVar45 = TableManager.Instance;
                        local_10c0 = this_01[iVar26];
                        iVar16 = pTVar45.GetNexusHP(bVar8, local_10c0.mNexusObj.mHp_level);
                        local_710.mNormalStat.mHPValue = iVar16;
                        pTVar45 = TableManager.Instance;
                        local_11d0 = this_01[iVar26];
                        iVar16 = pTVar45.GetNexusCriticalRate(bVar8, local_11d0.mNexusObj.mCritical_rate_level);
                        local_710.mNormalStat.mCriticalRate = iVar16;
                        pTVar45 = TableManager.Instance;
                        GStack_12d8 = this_01[iVar26];
                        iVar16 = pTVar45.GetNexusCriticalDamageRate(bVar8, GStack_12d8.mNexusObj.mCritical_damage_rate_level);
                        local_710.mNormalStat.mCriticalDamageRate = iVar16;
                        pTVar45 = TableManager.Instance;
                        GStack_13e0 = this_01[iVar26];
                        iVar16 = pTVar45.GetNexusSpellResistanceRate(bVar8, GStack_13e0.mNexusObj.mSpell_resistance_rate_level);
                        local_710.mNormalStat.mSpellResistanceRate = iVar16;
                        local_710.mEquipStat = BattlePawnStatStr.New();
                        GStack_14e8 = this_01[iVar26];
                        var local_16b8_en = GStack_14e8.mNexusObj.mBuff_list.GetEnumerator();
                        local_740 = local_16b8_en;
                        while (true)
                        {
                            uVar40 = local_740.MoveNext();
                            this_00 = local_710.mNexusBuffSkillDictionary;
                            if (!uVar40)
                            {
                                break;
                            }
                            auVar62 = local_740.Current;
                            local_858 = auVar62;
                            iVar16 = local_858.Key;
                            auVar62 = local_740.Current;
                            local_858 = auVar62;
                            var auVar62_v = local_858.Value;
                            this_00.Add(iVar16, auVar62_v);
                        }
                    }
                    local_710.mPlacementTableID = 0;
                    local_710.mSlotNumber = iVar26;
                    local_390 = this_01[iVar26];
                    local_710.mStartPositionX = local_390.mX;
                    auStack_2568 = this_01[iVar26];
                    local_710.mMultiHPCount = 0;
                    local_710.mStartPositionY = auStack_2568.mY;
                    pTVar45 = TableManager.Instance;
                    pGVar36 = GameInfo.Instance;
                    var local_10c0_stg = pGVar36.CurrentStage;
                    iVar16 = local_10c0_stg.mUserPlacementTableID;
                    var local_11d0_vec = new Vector2(local_710.mStartPositionX, local_710.mStartPositionY);
                    local_710.mStartRotationEnum = pTVar45.GetStageUserInitRotation(iVar16, local_11d0_vec);
                    iVar27 = iVar57;
                    iVar16 = iVar52;
                    if ((local_710.mPartyTypeEnum) != EPARTY_TYPE.USER)
                    {
                        iVar27 = (iVar57) + (1);
                        iVar16 = iVar57;
                    }
                    bVar14 = local_2668.ContainsKey(iVar16);
                    iVar57 = iVar27;
                    if (bVar14)
                    {
                        pBVar29 = local_2668[iVar16];
                        var auStack_2568_jbc = local_710;
                        var local_390_jbc = auStack_2568_jbc;
                        pBVar29.Add(local_390_jbc);
                        local_2668[iVar16] = pBVar29;
                    }
                    else
                    {
                        pBVar29 = new List<JoinBattleCharacterStr>();
                        var auStack_2568_jbc = local_710;
                        var local_390_jbc = auStack_2568_jbc;
                        pBVar29.Add(local_390_jbc);
                        local_2668.Add(iVar16, pBVar29);
                    }
                }
                iVar26 = (iVar26) + (1);
            }
        }
        bVar14 = EditorGameOption.IsReplayMode;
        if (!(bVar14))
        {
            pRVar38 = ReplayManager.Instance;
            pTVar39 = new TCPRealTimePVPData_BattlePartyInfo(local_2668, true, 0);
            pRVar38.AddReplayBuffer(pTVar39);
        }
        bVar14 = EditorGameOption.IsBattleToolMode;
        if (bVar14)
        {
            pBVar35 = BattleToolManager.Instance;
            pBVar35.AddBattleCharcterDictionary_1(local_2668);
        }
        var local_390_en = local_2668.GetEnumerator();
        var local_3e0 = local_390_en;
        var pBVar28_b = local_3e0.MoveNext();
        while (pBVar28_b)
        {
            auVar62_kp = local_3e0.Current;
            var local_868 = auVar62_kp;
            pLVar46 = local_868.Value;
            iVar19 = pLVar46.Count;
            if ((iVar19) < (1))
            {
                LogClass.DebugLogWarning("BattlePartyManager.CreateParty() no characters in party", null);
            }
            else
            {
                auVar62_kp = local_3e0.Current;
                local_868 = auVar62_kp;
                pLVar46 = local_868.Value;
                var local_390_jbc = pLVar46[0];
                uVar10 = local_390_jbc.mPartyTypeEnum;
                pBVar47 = new();
                if ((uVar10) == EPARTY_TYPE.USER)
                {
                    this.HJLFDPCPHNE = pBVar47;
                    auVar62_kp = local_3e0.Current;
                    local_868 = auVar62_kp;
                    pLVar46 = local_868.Value;
                    local_390_jbc = pLVar46[0];
                    GVar24 = local_390_jbc.mPartyTypeEnum;
                    auVar62_kp = local_3e0.Current;
                    local_868 = auVar62_kp;
                    iVar19 = local_868.Key;
                    auVar62_kp = local_3e0.Current;
                    local_868 = auVar62_kp;
                    pLVar46 = local_868.Value;
                    pBVar47.Create(GVar24, iVar19, pLVar46, local_2668);
                    pBVar29_bp = this.HJLFDPCPHNE;
                    pDVar55 = this.LAIMNCMCEOJ;
                    iVar19 = pBVar29_bp.FAAMEPPGLAJ;
                    pBVar29_bp = pBVar29_bp.GetReference();
                    pDVar55.Add(iVar19, pBVar29_bp);
                }
                else
                {
                    auVar62_kp = local_3e0.Current;
                    local_868 = auVar62_kp;
                    pLVar46 = local_868.Value;
                    local_390_jbc = pLVar46[0];
                    GVar24 = local_390_jbc.mPartyTypeEnum;
                    auVar62_kp = local_3e0.Current;
                    local_868 = auVar62_kp;
                    iVar19 = local_868.Key;
                    auVar62_kp = local_3e0.Current;
                    local_868 = auVar62_kp;
                    pLVar46 = local_868.Value;
                    pBVar47.Create(GVar24, iVar19, pLVar46, local_2668);
                    pDVar55 = this.LAIMNCMCEOJ;
                    piVar60 = pBVar47.FAAMEPPGLAJ;
                    iVar19 = piVar60;
                    pBVar29_bp = pBVar47.GetReference();
                    pDVar55.Add(iVar19, pBVar29_bp);
                    if (DHLGJNGHKDK)
                    {
                        pLVar43 = this.JOLJKDCDGGA[IABDOMPPNDG];
                        pLVar43.Add(piVar60);
                    }
                    else if (0 < IABDOMPPNDG)
                    {
                        iVar52 = 0;
                        do
                        {
                            pLVar43 = this.JOLJKDCDGGA[iVar52];
                            pLVar43.Add(piVar60);
                            iVar52 = (iVar52) + (1);
                        } while ((IABDOMPPNDG) != (iVar52));
                    }
                }
            }
            pBVar28_b = local_3e0.MoveNext();
        }
    LAB_01a09cbc:
        bVar14 = IsUserTypeUID(GameDefine.EPARTY_TYPE.ENEMY);
        int local_2680;
        if (bVar14)
        {
            local_2680 = this.MJIOLGAAKOJ;
            this.MJIOLGAAKOJ = (local_2680) + (1);
        }
        else
        {
            local_2680 = this.EENHKNBIABD;
            this.EENHKNBIABD = (local_2680) + (1);
        }
        iVar52 = IABDOMPPNDG;
        if (DHLGJNGHKDK)
        {
            iVar52 = 1;
        }
        if ((0) < (iVar52))
        {
            uVar17 = 0;
            iVar57 = (local_2680) + (100);
            do
            {
                uVar58 = IABDOMPPNDG;
                if (!(DHLGJNGHKDK))
                {
                    uVar58 = uVar17;
                }
                bVar14 = EditorGameOption.IsBattleToolMode;
                if (bVar14)
                {
                    pBVar35 = BattleToolManager.Instance;
                    GBOKKMKAPFM = pBVar35.GetPlacementTableEnemy();
                }
                else
                {
                    pTVar45 = TableManager.Instance;
                    pGVar36 = GameInfo.Instance;
                    GStack_2660 = pGVar36.CurrentStage;
                    GBOKKMKAPFM = pTVar45.GetPlacementTable(GStack_2660, uVar58);
                }
                this_07 = GBOKKMKAPFM.mCharacterPlacementList;
                var pMVar37 = new Dictionary<int, List<JoinBattleCharacterStr>>();
                bVar14 = EditorGameOption.IsReplayMode;
                if (bVar14)
                {
                    pRVar38 = ReplayManager.Instance;
                    pMVar37 = pRVar38.GetBattleJoinCharacterInfo(false, uVar58);
                }
                else
                {
                    iVar26 = 0;
                    while (true)
                    {
                        iVar19 = this_07.Count;
                        if ((iVar19) <= (iVar26))
                        {
                            break;
                        }
                        var local_390_jbc = this.CreateJoinBattleCahracterInfo(GBOKKMKAPFM, iVar26);
                        uVar10 = local_390_jbc.mPartyTypeEnum;
                        var auStack_2568_pl = this_07[iVar26];
                        iVar21 = auStack_2568_pl.mMultiHPCount;
                        iVar27 = iVar57;
                        iVar19 = local_2680;
                        if ((uVar10) != EPARTY_TYPE.ENEMY)
                        {
                            iVar27 = (iVar57) + (1);
                            iVar19 = iVar57;
                        }
                        bVar14 = pMVar37.ContainsKey(iVar19);
                        if (bVar14)
                        {
                            pLVar46 = pMVar37[iVar19];
                            pLVar46.Add(local_390_jbc);
                            pMVar37[iVar19] = pLVar46;
                        }
                        else
                        {
                            pLVar46 = new();
                            pLVar46.Add(local_390_jbc);
                            pMVar37.Add(iVar19, pLVar46);
                        }
                        iVar26 = (iVar26) + (1);
                        iVar57 = iVar27;
                    }
                }
                bVar14 = EditorGameOption.IsReplayMode;
                if (!(bVar14))
                {
                    pRVar38 = ReplayManager.Instance;
                    pTVar39 = new TCPRealTimePVPData_BattlePartyInfo(pMVar37, false, uVar58);
                    pRVar38.AddReplayBuffer(pTVar39);
                }
                bVar14 = EditorGameOption.IsBattleToolMode;
                if (bVar14)
                {
                    pBVar35 = BattleToolManager.Instance;
                    pBVar35.AddBattleCharcterDictionary_1(pMVar37);
                }
                local_390_en = pMVar37.GetEnumerator();
                var local_890 = local_390_en;
                while (true)
                {
                    uVar40 = local_890.MoveNext();
                    if (!uVar40)
                    {
                        break;
                    }
                    pBVar29_bp = new BattleParty();
                    auVar62_kp = local_890.Current;
                    var local_868 = auVar62_kp;
                    pLVar46 = local_868.Value;
                    var local_390_jbc = pLVar46[0];
                    GVar24 = local_390_jbc.mPartyTypeEnum;
                    auVar62_kp = local_890.Current;
                    local_868 = auVar62_kp;
                    iVar19 = local_868.Key;
                    auVar62_kp = local_890.Current;
                    local_868 = auVar62_kp;
                    pLVar46 = local_868.Value;
                    pBVar29_bp.Create(GVar24, iVar19, pLVar46, pMVar37);
                    pDVar55 = this.LAIMNCMCEOJ;
                    auVar62_kp = local_890.Current;
                    local_868 = auVar62_kp;
                    iVar19 = local_868.Key;
                    pBVar47 = pBVar29_bp.GetReference();
                    pDVar55.Add(iVar19, pBVar47);
                    pLVar43 = this.JOLJKDCDGGA[uVar58];
                    pLVar43.Add(pBVar29_bp.FAAMEPPGLAJ);
                }
                uVar17 = (uVar58) + (1);
                local_2680 = (local_2680) + (1);
            } while ((uVar17) < (iVar52));
        }
        this_03 = new();
        this_04 = new();
        this_05 = new();
        this_06 = new();
        pBVar29_bp = this.HJLFDPCPHNE;
        uVar17 = pBVar29_bp.GetMemberCount(true, true);
        if ((0) < (uVar17))
        {
            uVar58 = 0;
            do
            {
                pBVar41 = pBVar29_bp.GetMemberByIndex(uVar58, true, true);
                uVar18 = pBVar41.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((0) < (uVar18))
                {
                    iVar57 = 0;
                    do
                    {
                        pBVar44 = pBVar41;
                        var local_390_sk = pBVar41.GetNormalSkill(iVar57, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        pLVar11 = local_390_sk.mSpellList;
                        iVar26 = local_390_sk.mTotalHitValue;
                        if ((0) < (local_390_sk.mTotalHitValue))
                        {
                            iVar27 = 0;
                            do
                            {
                                iVar19 = pLVar11.Count;
                                
                                if ((iVar27) < (iVar19))
                                {
                                    iVar59 = 0;
                                    while (true)
                                    {
                                        pLVar42 = pLVar11[iVar27];
                                        uVar20 = pLVar42.Count;
                                        if ((uVar20) <= (iVar59))
                                        {
                                            break;
                                        }
                                        pLVar42 = pLVar11[iVar27];
                                        local_390_sp = pLVar42[iVar59];
                                        if (local_390_sp.mTypeEnum == ESPELL_TYPE.SUMMON_GIMMICK_TOWER)
                                        {
                                            pLVar42 = pLVar11[iVar27];
                                            local_390_sp = pLVar42[iVar59];
                                            if ((0) < (local_390_sp.mChangeValue01))
                                            {
                                                iVar19 = pBVar41.GetUID();
                                                pLVar42 = pLVar11[iVar27];
                                                local_390_sp = pLVar42[iVar59];
                                                this_03.Add(iVar19, local_390_sp.mChangeValue01);
                                                iVar19 = pBVar41.GetUID();
                                                pLVar42 = pLVar11[iVar27];
                                                var auStack_2568_sp = pLVar42[iVar59];
                                                this_04.Add(iVar19, auStack_2568_sp.mChangeValue02);
                                                iVar19 = pBVar41.GetUID();
                                                this_05.Add(iVar19, 0);
                                                pLVar42 = pLVar11[iVar27];
                                                var local_10c0_sp = pLVar42[iVar59];
                                                sVar9 = local_10c0_sp.mTypeEnum;
                                                iVar19 = pBVar41.GetUID();
                                                int pMVar37;
                                                if ((sVar9) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER)
                                                {
                                                    pMVar37 = 1;
                                                }
                                                else
                                                {
                                                    pMVar37 = 5;
                                                }
                                                this_06.Add(iVar19, pMVar37);
                                                goto LAB_01a0aa6c;
                                            }
                                        }
                                        else
                                        {
                                            pLVar42 = pLVar11[iVar27];
                                            local_390_sp = pLVar42[iVar59];
                                            if ((local_390_sp.mTypeEnum) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER_MAX_5)
                                            {
                                                pLVar42 = pLVar11[iVar27];
                                                local_390_sp = pLVar42[iVar59];
                                                if ((0) < (local_390_sp.mChangeValue01))
                                                {
                                                    iVar19 = pBVar41.GetUID();
                                                    pLVar42 = pLVar11[iVar27];
                                                    local_390_sp = pLVar42[iVar59];
                                                    this_03.Add(iVar19, local_390_sp.mChangeValue01);
                                                    iVar19 = pBVar41.GetUID();
                                                    pLVar42 = pLVar11[iVar27];
                                                    var auStack_2568_sp = pLVar42[iVar59];
                                                    this_04.Add(iVar19, auStack_2568_sp.mChangeValue02);
                                                    iVar19 = pBVar41.GetUID();
                                                    this_05.Add(iVar19, 0);
                                                    pLVar42 = pLVar11[iVar27];
                                                    var local_10c0_sp = pLVar42[iVar59];
                                                    sVar9 = local_10c0_sp.mTypeEnum;
                                                    iVar19 = pBVar41.GetUID();
                                                    int pMVar37;
                                                    if ((sVar9) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER)
                                                    {
                                                        pMVar37 = 1;
                                                    }
                                                    else
                                                    {
                                                        pMVar37 = 5;
                                                    }
                                                    this_06.Add(iVar19, pMVar37);
                                                    goto LAB_01a0aa6c;
                                                }
                                            }
                                        }
                                        iVar59 = (iVar59) + (1);
                                    }
                                }
                                else
                                {
                                    LogClass.DebugLogWarning("No skills defined for battle character", null);
                                }
                                iVar27 = (iVar27) + (1);
                            } while ((iVar27) < (iVar26));
                        }
                        iVar57 = (iVar57) + (1);
                    } while ((iVar57) < (uVar18));
                }
            LAB_01a0aa6c:
                uVar58 = (uVar58) + (1);
            } while ((uVar58) != (uVar17));
        }
        if ((0) < (iVar52))
        {
            iVar57 = 0;
            do
            {
                iVar19 = IABDOMPPNDG;
                if (!(DHLGJNGHKDK))
                {
                    iVar19 = iVar57;
                }
                pLVar43 = this.GetPartyUIDListByRound(iVar19);
                iVar57 = 0;
                while (true)
                {
                    uVar17 = pLVar43.Count;
                    if ((uVar17) <= (iVar57))
                    {
                        break;
                    }
                    iVar21 = pLVar43[iVar57];
                    pBVar29_bp = this.GetPartyByUID(iVar21);
                    iVar21 = pBVar29_bp.GetMemberCount(true, true);
                    if ((0) < (iVar21))
                    {
                        iVar26 = 0;
                        do
                        {
                            pBVar44 = pBVar29_bp.GetMemberByIndex(iVar26, true, true);
                            iVar22 = pBVar44.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                            if ((0) < (iVar22))
                            {
                                iVar27 = 0;
                                do
                                {
                                    var local_390_sk = pBVar44.GetNormalSkill(iVar27, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                    pLVar11 = local_390_sk.mSpellList;
                                    iVar59 = local_390_sk.mTotalHitValue;
                                    if ((0) < (local_390_sk.mTotalHitValue))
                                    {
                                        index_00 = 0;
                                        do
                                        {
                                            iVar23 = pLVar11.Count;
                                            if ((iVar23) <= (index_00))
                                            {
                                                // TODO: this needs to be confirmed more thoroughly but
                                                // i believe this is just a masked log + break.
                                                // it's really hard to interpret because FUN_01a0b004
                                                // points back into THIS function as well.
                                                LogClass.DebugLogWarning("No spells in input skill", null);
                                                break;
                                            }
                                            index = 0;
                                            bVar14 = false;
                                            while (true)
                                            {
                                                pLVar42 = pLVar11[index_00];
                                                iVar23 = pLVar42.Count;
                                                if ((iVar23) <= (index))
                                                {
                                                    break;
                                                }
                                                pLVar42 = pLVar11[index_00];
                                                local_390_sp = pLVar42[index];
                                                if ((local_390_sp.mTypeEnum) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER)
                                                {
                                                    pLVar42 = pLVar11[index_00];
                                                    local_390_sp = pLVar42[index];
                                                    if ((0) < (local_390_sp.mChangeValue01))
                                                    {
                                                        iVar23 = pBVar44.GetUID();
                                                        pLVar42 = pLVar11[index_00];
                                                        local_390_sp = pLVar42[index];
                                                        this_03.Add(iVar23, local_390_sp.mChangeValue01);
                                                        iVar23 = pBVar44.GetUID();
                                                        pLVar42 = pLVar11[index_00];
                                                        var auStack_2568_sp = pLVar42[index];
                                                        this_04.Add(iVar23, auStack_2568_sp.mChangeValue02);
                                                        iVar23 = pBVar44.GetUID();
                                                        this_05.Add(iVar23, iVar19);
                                                        pLVar42 = pLVar11[index_00];
                                                        var local_10c0_sp = pLVar42[index];
                                                        sVar9 = local_10c0_sp.mTypeEnum;
                                                        iVar23 = pBVar44.GetUID();
                                                        if ((sVar9) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER)
                                                        {
                                                            this_06.Add(iVar23, 1);
                                                        }
                                                        else
                                                        {
                                                            this_06.Add(iVar23, 5);
                                                        }
                                                        bVar14 = true;
                                                    }
                                                }
                                                else
                                                {
                                                    pLVar42 = pLVar11[index_00];
                                                    local_390_sp = pLVar42[index];
                                                    if ((local_390_sp.mTypeEnum) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER_MAX_5)
                                                    {
                                                        pLVar42 = pLVar11[index_00];
                                                        local_390_sp = pLVar42[index];
                                                        if ((0) < (local_390_sp.mChangeValue01))
                                                        {
                                                            iVar23 = pBVar44.GetUID();
                                                            pLVar42 = pLVar11[index_00];
                                                            local_390_sp = pLVar42[index];
                                                            this_03.Add(iVar23, local_390_sp.mChangeValue01);
                                                            iVar23 = pBVar44.GetUID();
                                                            pLVar42 = pLVar11[index_00];
                                                            var auStack_2568_sp = pLVar42[index];
                                                            this_04.Add(iVar23, auStack_2568_sp.mChangeValue02);
                                                            iVar23 = pBVar44.GetUID();
                                                            this_05.Add(iVar23, iVar19);
                                                            pLVar42 = pLVar11[index_00];
                                                            var local_10c0_sp = pLVar42[index];
                                                            sVar9 = local_10c0_sp.mTypeEnum;
                                                            iVar23 = pBVar44.GetUID();
                                                            if ((sVar9) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER)
                                                            {
                                                                this_06.Add(iVar23, 1);
                                                            }
                                                            else
                                                            {
                                                                this_06.Add(iVar23, 5);
                                                            }
                                                            bVar14 = true;
                                                        }
                                                    }
                                                }
                                                pLVar42 = pLVar11[index_00];
                                                local_390_sp = pLVar42[index];
                                                if ((local_390_sp.mTypeEnum) == ESPELL_TYPE.BOSS_PHASE_CHANGE)
                                                {
                                                    iVar23 = pBVar44.GetUID();
                                                    pLVar42 = pLVar11[index_00];
                                                    local_390_sp = pLVar42[index];
                                                    this.CreateBossPhaseChangePawn(iVar23, local_390_sp.mChangeValue01);
                                                }
                                                index = (index) + (1);
                                            }
                                            if (bVar14)
                                            {
                                                goto LAB_01a0b058;
                                            }
                                            index_00 = (index_00) + (1);
                                        } while ((index_00) < (iVar59));
                                    }
                                    iVar27 = (iVar27) + (1);
                                } while ((iVar27) < (iVar22));
                            }
                        LAB_01a0b058:
                            iVar26 = (iVar26) + (1);
                        } while ((iVar26) != (iVar21));
                    }
                    iVar57 = (iVar57) + (1);
                }
                iVar57 = (iVar19) + (1);
            } while (((iVar57) < (iVar52)) && (!(DHLGJNGHKDK)));
        }
        bVar14 = IsUserTypeUID(GameDefine.EPARTY_TYPE.USER);
        iVar52 = 201;
        iVar57 = 1201;
        if (!(bVar14))
        {
            iVar52 = 1201;
            iVar57 = 201;
        }
        var local_390_en2 = this_03.GetEnumerator();
        var local_3b0 = local_390_en2;
        var auVar62_b = local_3b0.MoveNext();
        while (auVar62_b)
        {
            var local_fb0 = local_3b0.Current;
            iVar19 = local_fb0.Key;
            pBVar44 = this.GetPawnByUID(iVar19, false);
            var iStack_ef0 = new JoinBattleCharacterStr();
            Inlined.FUN_01b270e0(ref iStack_ef0);
            local_fb0 = local_3b0.Current;
            iVar19 = local_fb0.Key;
            iStack_ef0.mCharacterTableID = this_03[iVar19];
            iStack_ef0.mCharacterLevel = pBVar44.GetCurrentLevel();
            iStack_ef0.mPlacementTableID = 0;
            iStack_ef0.mSlotNumber = 0;
            GVar24 = pBVar44.GetPartyType();
            GVar25 = BattleUtility.IsFriendOrFoe(GVar24, GameDefine.EPARTY_TYPE.USER);
            if (GVar25 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                iStack_ef0.mPartyTypeEnum = EPARTY_TYPE.ENEMY_FRIEND;
            }
            else
            {
                GVar24 = pBVar44.GetPartyType();
                GVar25 = BattleUtility.IsFriendOrFoe(GVar24, GameDefine.EPARTY_TYPE.USER);
                if (GVar25 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    iStack_ef0.mPartyTypeEnum = EPARTY_TYPE.USER_FRIEND;
                }
            }
            iStack_ef0.mStartPositionX = -1;
            iStack_ef0.mStartPositionY = -1;
            pTVar45 = TableManager.Instance;
            var local_390_cha = pTVar45.GetCharacterTable(iStack_ef0.mCharacterTableID);
            GStack_fa8 = local_390_cha;
            if ((GStack_fa8.mCharacterTypeEnum) == ECHARACTER_TYPE.GIMMICK_TOWER)
            {
                iStack_ef0.mStartRotationEnum = GameDefine.EDIRECTION.DIRECTION_DOWN;
            }
            else
            {
                iStack_ef0.mStartRotationEnum = pBVar44.GetCurrentDirection();
            }
            iStack_ef0.mIsLeader = false;
            iStack_ef0.mLeaderSkillLevel = 0;
            iStack_ef0.mLeaderSkillTableID = 0;
            iVar26 = Inlined.FUN_01a258dc(GStack_fa8);
            if ((0) < (iVar26))
            {
                iVar26 = 0;
                do
                {
                    iStack_ef0.mNormalSkillLevelList.Add(1);
                    iVar26 = (iVar26) + (1);
                    iVar27 = Inlined.FUN_01a258dc(GStack_fa8);
                } while ((iVar26) < (iVar27));
            }
            iVar26 = 0;
            while (true)
            {
                iVar19 = pBVar44.GetUID();
                iVar19 = this_06[iVar19];
                if ((iVar19) <= (iVar26))
                {
                    break;
                }
                pLVar46 = new();
                var auStack_2568_jbc = iStack_ef0;
                var local_390_jbc = auStack_2568_jbc;
                pLVar46.Add(local_390_jbc);
                pBVar29_bp = new();
                if ((iStack_ef0.mPartyTypeEnum) == (GameDefine.EPARTY_TYPE.USER_FRIEND))
                {
                    pBVar29_bp.Create(GameDefine.EPARTY_TYPE.USER_FRIEND, iVar52, pLVar46, null);
                    iVar52 = (iVar52) + (1);
                }
                else
                {
                    pBVar29_bp.Create(iStack_ef0.mPartyTypeEnum, iVar57, pLVar46, null);
                    iVar57 = (iVar57) + (1);
                }
                pBVar29_bp.AEIJALINIAJ = true;
                local_fb0 = local_3b0.Current;
                uVar17 = local_fb0.Key;
                bVar14 = this_05.ContainsKey(uVar17);
                if (bVar14)
                {
                    pDVar55 = this.LAIMNCMCEOJ;
                    iVar19 = pBVar29_bp.FAAMEPPGLAJ;
                    pBVar47 = pBVar29_bp.GetReference();
                    pDVar55.Add(iVar19, pBVar47);
                    if ((pBVar29_bp.LOHAAKJEKDK) == EPARTY_TYPE.USER_FRIEND)
                    {
                        if ((0) < (IABDOMPPNDG))
                        {
                            iVar27 = 0;
                            do
                            {
                                pLVar43 = this.JOLJKDCDGGA[iVar27];
                                pLVar43.Add(pBVar29_bp.FAAMEPPGLAJ);
                                iVar27 = (iVar27) + (1);
                            } while ((IABDOMPPNDG) != (iVar27));
                        }
                    }
                    else
                    {
                        local_fb0 = local_3b0.Current;
                        iVar19 = local_fb0.Key;
                        iVar19 = this_05[iVar19];
                        pLVar43 = this.JOLJKDCDGGA[iVar19];
                        pLVar43.Add(pBVar29_bp.FAAMEPPGLAJ);
                    }
                }
                pBVar41 = pBVar29_bp.GetMemberByIndex(0, true, true);
                local_fb0 = local_3b0.Current;
                iVar19 = local_fb0.Key;
                iVar19 = this_04[iVar19];
                pBVar41.CopyStatusByRate(pBVar44, iVar19, true);
                iVar19 = pBVar44.GetGrade();
                pBVar41.SetGrade(iVar19);
                pBVar41.SetSummonPawn(true);
                pBVar41.SetActive(false);
                iVar19 = pBVar41.GetUID();
                pBVar44.AddSummonGimmickUID(iVar19);
                iVar26 = (iVar26) + (1);
            }
            auVar62_b = local_3b0.MoveNext();
        }
        if (bVar13)
        {
            this.CreateAllMutationPawn();
            this.SetAttackGuideID();
            pUVar48 = UPResourceManager.Instance;
            pPVar49 = pUVar48.LoadComponent<Projectile>(GameDefine.RESOURCE_NAME_CAHNGE_AP_PROJECTILE_PLAYER, 1, "mProjectile_ChangeApEffect_Player");
            this.EFFEBKHGIAE = pPVar49;
            pUVar48 = UPResourceManager.Instance;
            pPVar49 = pUVar48.LoadComponent<Projectile>(GameDefine.RESOURCE_NAME_CAHNGE_AP_PROJECTILE_ENEMY, 1, "mProjectile_ChangeApEffect_Enemy");
            this.NCFNGGLHKAD = pPVar49;
            pUVar48 = UPResourceManager.Instance;
            pTVar45 = TableManager.Instance;
            pCVar61 = CommonRscEnumData.mResourceName_LastEnemyDie;
            var local_390_rsc = pTVar45.GetCommonRscInfo(pCVar61.mId);
            pEVar50 = pUVar48.LoadComponent<EffectData>(local_390_rsc.mRsc1, 1, null);
            this.ENCODMADMHK = pEVar50;
            pUVar48 = UPResourceManager.Instance;
            pMVar51 = pUVar48.LoadResource<ScreenFlashEffectScriptableObjectData>(GameDefine.EFFECT_CRITICAL_SCREEN_EFFECT, null, -(1), null, UPSoundManager.Type.None);
            bVar13 = pMVar51.mSkillDamageScreenFlash.IsActive();
            if (bVar13)
            {
                this.PPACKEFFNNK.mInTime = pMVar51.mSkillDamageScreenFlash.mInTime;
                this.PPACKEFFNNK.mKeepTime = pMVar51.mSkillDamageScreenFlash.mKeepTime;
                this.PPACKEFFNNK.mOutTime = pMVar51.mSkillDamageScreenFlash.mOutTime;
                this.PPACKEFFNNK.mColor = pMVar51.mSkillDamageScreenFlash.mColor;
                this.PPACKEFFNNK.mSpriteName = pMVar51.mSkillDamageScreenFlash.mSpriteName;
            }
            routine = this.SetSkillCamera();
            this.StartCoroutine(routine);
        }
        return;
    }

    public IEnumerator SetSkillCamera()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UPResourceManager this_00;
        TableManager this_01;
        GameObject pMVar2;
        Animator pMVar3;
        Camera[] pUVar4;
        BattlePartyManager this_02;
        GameObject x;
        CommonRscEnumData.Data pCVar5;
        CommonRscStr GStack_60;

        this_02 = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                x = this_02.EHHBDMFKIIJ;
                bVar1 = x != null;
                if (bVar1)
                {
                    pMVar3 = this_02.EHHBDMFKIIJ.GetComponentInChildren<Animator>();
                    this_02.FKKBIEBNFME = pMVar3;
                    this_02.SetSpecialCameraAnimationHash();
                    if ((this_02.EHHBDMFKIIJ) != (null))
                    {
                        pUVar4 = this_02.EHHBDMFKIIJ.GetComponentsInChildren<Camera>(true);
                        this_02.BDJPHIEDMBN = pUVar4;
                        if ((this_02.EHHBDMFKIIJ) != (null))
                        {
                            var pUVar4_d = this_02.EHHBDMFKIIJ.GetComponentsInChildren<ActionCameraData>(true);
                            this_02.HPGPOJDLBGG = pUVar4_d;
                            yield break;
                        }
                    }
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = UPResourceManager.Instance;
                this_01 = TableManager.Instance;
                pCVar5 = CommonRscEnumData.mResourceName_SpecialSkillCamera;
                GStack_60 = this_01.GetCommonRscInfo(pCVar5.mId);
                if ((this_00) != (null))
                {
                    pMVar2 = this_00.LoadResource<GameObject>(GStack_60.mRsc1, null, -(1), null, UPSoundManager.Type.None);
                    if ((this_02) != (null))
                    {
                        this_02.EHHBDMFKIIJ = pMVar2;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public void SetSpecialCameraAnimationHash()
    {
        bool bVar1;
        int iVar2;
        Animator x;

        x = this.FKKBIEBNFME;
        bVar1 = x == null;
        if (bVar1)
        {
            return;
        }
        iVar2 = Animator.StringToHash("ready");
        this.BGFIHJKKGGH.Add(5, iVar2);
        iVar2 = Animator.StringToHash("ready01");
        this.BGFIHJKKGGH.Add(6, iVar2);
        iVar2 = Animator.StringToHash("skill01");
        this.BGFIHJKKGGH.Add(7, iVar2);
        iVar2 = Animator.StringToHash("skill02");
        this.BGFIHJKKGGH.Add(0xb, iVar2);
        iVar2 = Animator.StringToHash("skill03");
        this.BGFIHJKKGGH.Add(0xf, iVar2);
        iVar2 = Animator.StringToHash("skill04");
        this.BGFIHJKKGGH.Add(0x13, iVar2);
        iVar2 = Animator.StringToHash("skill05");
        this.BGFIHJKKGGH.Add(0x17, iVar2);
        iVar2 = Animator.StringToHash("skill01_end");
        this.BGFIHJKKGGH.Add(10, iVar2);
        iVar2 = Animator.StringToHash("skill02_end");
        this.BGFIHJKKGGH.Add(0xe, iVar2);
        iVar2 = Animator.StringToHash("skill03_end");
        this.BGFIHJKKGGH.Add(0x12, iVar2);
        iVar2 = Animator.StringToHash("skill04_end");
        this.BGFIHJKKGGH.Add(0x16, iVar2);
        iVar2 = Animator.StringToHash("skill05_end");
        this.BGFIHJKKGGH.Add(0x1a, iVar2);
        iVar2 = Animator.StringToHash("appear_h");
        this.BGFIHJKKGGH.Add(0, iVar2);
        iVar2 = Animator.StringToHash("appear");
        this.BGFIHJKKGGH.Add(-(2), iVar2);
        return;
    }

    public void CreateAllMutationPawn()
    {
        ECHARACTER_TYPE GVar1;
        int LICNBJEPMHB;
        int LAGADCPBHJG;
        bool uVar2;
        BattlePawn this_00;

        var local_88 = this.PHBAHNDBBNJ.GetEnumerator();
        var local_b0 = this.NMLKKAGPBGP.GetEnumerator();
        uVar2 = local_88.MoveNext();
        do
        {
            if (!uVar2)
            {
                return;
            }
        LAB_01a0d810:
            uVar2 = local_b0.MoveNext();
            if (uVar2)
            {
                var auVar3 = local_b0.Current;
                var local_c0 = auVar3;
                this_00 = local_c0.Value;
                GVar1 = this_00.GetCharacterTypeEnum();

                if (GVar1 == ECHARACTER_TYPE.CHARACTER || GVar1 == ECHARACTER_TYPE.BOSS)
                {
                    var auVar3_2 = local_88.Current;
                    var local_d0 = auVar3_2;
                    LICNBJEPMHB = local_d0.Key;
                    var auVar3_1 = local_b0.Current;
                    var local_c0_2 = auVar3_1;
                    LAGADCPBHJG = local_c0_2.Key;
                    this.CreateMutationPawn(LICNBJEPMHB, LAGADCPBHJG);
                }
                goto LAB_01a0d810;
            }
            uVar2 = local_88.MoveNext();
        } while (true);
    }

    public void CreateBossPhaseChangePawn(int LAGADCPBHJG, int LICNBJEPMHB)
    {
        int AGPPIFAPBJM;
        BattlePawn this_00;

        this_00 = this.GetPawnByUID(LAGADCPBHJG, true);
        AGPPIFAPBJM = this_00.GetPartyUID();
        var this_01 = this.GetPartyByUID(AGPPIFAPBJM);

        // FUN_01a0d008
        var pTVar3 = TableManager.Instance;
        var stack20 = pTVar3.GetCharacterTable(LICNBJEPMHB);
        var stack6b8 = stack20;
        var BNIBFABJFMI = Inlined.FUN_01a25718(stack6b8);
        var pLVar4 = LoadingTimeProfiler.Instance;
        pLVar4.ProfilingLoad(UtilityClass.StrFormat("Pawn Total({0})", stack6b8.mID));

        PlacementTableStr GBOKKMKAPFM;
        if (EditorGameOption.IsBattleToolMode)
        {
            GBOKKMKAPFM = BattleToolManager.Instance.GetPlacementTableEnemy();
        } else
        {
            var stack21 = JOLJKDCDGGA.GetEnumerator();
            var bVar1 = true;
            int iVar2 = 0;
            var uVar6 = true;
            do
            {
                uVar6 = stack21.MoveNext();
                if (!uVar6)
                {
                    break;
                }

                var stack290 = stack21.Current;
                var this_02 = stack290.Value;
                bVar1 = this_02.Contains(this_01.FAAMEPPGLAJ);
            } while (!bVar1);
            if (uVar6)
            {
                var stack290_1 = stack21.Current;
                iVar2 = stack290_1.Key;
            }

            var this_03 = GameInfo.Instance;
            var stack22 = this_03.CurrentStage;
            GBOKKMKAPFM = pTVar3.GetPlacementTable(stack22, iVar2);
        }

        var this_07 = GBOKKMKAPFM.mCharacterPlacementList;
        var index = 0;

        while (true)
        {
            if (this_07.Count <= index)
            {
                index = 0;
                break;
            }
            var iVar3 = this_00.GetCharacterTableID();
            var plc = this_07[index];
            if (iVar3 == plc.mCharacterTableID) break;
            index = index + 1;
        }

        var param_22 = CreateJoinBattleCahracterInfo(GBOKKMKAPFM, index);
        param_22.mServerUID = this_00.GetServerUID();
        param_22.mCharacterTableID = LICNBJEPMHB;

        pLVar4.ProfilingLoad(UtilityClass.StrFormat("Pawn Prefab({0})", stack6b8.mID));

        var stack23 = pTVar3.GetCharResourceTable(BNIBFABJFMI);
        var this_05 = UPResourceManager.Instance.LoadResource<GameObject>(stack23.mPrefabNameStr, null, -1, null, UPSoundManager.Type.None);
        pLVar4.ProfilingLoad(UtilityClass.StrFormat("Pawn Prefab({0})", stack6b8.mID));

        var this_06 = this_05.AddComponent<BattlePawn>();
        ODJKLGIGLEK.Add(LAGADCPBHJG, this_06);

        var param_4 = this_01.FLHEBFNEFHG;
        var param_3 = this_01.GDIBNNELOEC;

        var stats = BattlePawnStatStr.New();
        this_06.Create(LAGADCPBHJG, ref param_22, this_01, ref stats, param_22.mServerUID, ref param_4, ref param_3);
        this_06.SetActive(false);
        this_06.SetGuildBossPhaseChanged(true);
        pLVar4.ProfilingLoad(UtilityClass.StrFormat("Pawn Total({0})", stack6b8.mID));

        return;
    }

    public JoinBattleCharacterStr CreateJoinBattleCahracterInfo(PlacementTableStr GBOKKMKAPFM, int CACHONLFJEH)
    {
        Dictionary<int, NexusBuffObj> this_00;
        byte bVar1;
        int iVar2;
        List<int> pLVar3;
        int iVar4;
        bool bVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        TableManager pTVar9;
        bool uVar10;
        List<CharacterPlacementTableStr> this_01;
        KeyValuePair<int, NexusBuffObj> KVar11;
        EquipmentCostumeStr local_1810;
        CharacterPlacementTableStr auStack_17e0;
        CharacterPlacementTableStr GStack_14b0;
        CharacterPlacementTableStr auStack_1338;
        CharacterPlacementTableStr GStack_11c0;
        CharacterPlacementTableStr GStack_1048;
        CharacterPlacementTableStr auStack_ed0;
        CharacterPlacementTableStr auStack_d58;
        CharacterPlacementTableStr auStack_be0;
        CharacterPlacementTableStr auStack_a68;
        CharacterPlacementTableStr local_8f0;
        CharacterPlacementTableStr local_770;
        CharacterPlacementTableStr local_5f8;
        KeyValuePair<int, NexusBuffObj> local_480;
        Dictionary<int, NexusBuffObj>.Enumerator local_470;
        CharacterTableStr GStack_448;
        JoinBattleCharacterStr local_390 = new();

        Inlined.FUN_01b270e0(ref local_390);
        this_01 = GBOKKMKAPFM.mCharacterPlacementList;
        auStack_17e0 = this_01[CACHONLFJEH];
        local_390.mCharacterTableID = auStack_17e0.mCharacterTableID;
        local_5f8 = this_01[CACHONLFJEH];
        local_390.mCharacterLevel = local_5f8.mLevel;
        local_770 = this_01[CACHONLFJEH];
        local_390.mPlacementTableID = local_770.mTableID;
        local_8f0 = this_01[CACHONLFJEH];
        local_390.mSlotNumber = local_8f0.mSlotNumber;
        auStack_a68 = this_01[CACHONLFJEH];
        local_390.mPartyTypeEnum = auStack_a68.mPartyTypeEnum;
        auStack_be0 = this_01[CACHONLFJEH];
        local_390.mStartPositionX = auStack_be0.mStartPositionX;
        auStack_d58 = this_01[CACHONLFJEH];
        local_390.mStartPositionY = auStack_d58.mStartPositionY;
        auStack_ed0 = this_01[CACHONLFJEH];
        local_390.mStartRotationEnum = auStack_ed0.mStartRotationEnum;
        GStack_1048 = this_01[CACHONLFJEH];
        local_390.mEnchantLevel = GStack_1048.mEnchantLevel;
        GStack_11c0 = this_01[CACHONLFJEH];
        local_390.mIsNexus = GStack_11c0.mIsNexus;
        auStack_1338 = this_01[CACHONLFJEH];
        local_390.mCostumeInfo = auStack_1338.mEquipmentCostume;
        local_390.mMultiHPCount = this_01[CACHONLFJEH].mMultiHPCount;
        GStack_14b0 = this_01[CACHONLFJEH];
        bVar5 = EditorGameOption.IsBattleToolMode;
        if (bVar5)
        {
            local_390.mServerUID = (this.HOEBIAOEJDA) - 90000001;
            this.HOEBIAOEJDA = (this.HOEBIAOEJDA) + (1);
        }
        else
        {
            local_390.mServerUID = 0;
        }
        pTVar9 = TableManager.Instance;
        var local_5f8_table = pTVar9.GetCharacterTable(local_390.mCharacterTableID);
        GStack_448 = local_5f8_table;
        auStack_17e0 = this_01[CACHONLFJEH];
        if ((auStack_17e0.mIsActiveLeaderSkill) == (false))
        {
            local_390.mIsLeader = false;
            local_390.mLeaderSkillLevel = 0;
            local_390.mLeaderSkillTableID = 0;
        }
        else
        {
            local_390.mIsLeader = true;
            local_390.mLeaderSkillTableID = Inlined.FUN_01a257f8(GStack_448);
            auStack_17e0 = this_01[CACHONLFJEH];
            local_390.mLeaderSkillLevel = auStack_17e0.mLeaderSkillLevel;
        }
        iVar6 = Inlined.FUN_01a258dc(GStack_448);
        if ((0) < (iVar6))
        {
            iVar6 = 0;
            do
            {
                auStack_17e0 = this_01[CACHONLFJEH];
                iVar7 = auStack_17e0.mNormalSkillLevelList.Count;
                if ((iVar6) < (iVar7))
                {
                    auStack_17e0 = this_01[CACHONLFJEH];
                    iVar7 = auStack_17e0.mNormalSkillLevelList[iVar6];
                    local_390.mNormalSkillLevelList.Add(iVar7);
                }
                iVar6 = (iVar6) + (1);
                iVar8 = Inlined.FUN_01a258dc(GStack_448);
            } while ((iVar6) < (iVar8));
        }
        auStack_17e0 = this_01[CACHONLFJEH];
        if ((auStack_17e0.mChainSkillLevelList) != (null))
        {
            iVar6 = 0;
            while (true)
            {
                auStack_17e0 = this_01[CACHONLFJEH];
                iVar7 = auStack_17e0.mChainSkillLevelList.Count;
                if ((iVar7) <= (iVar6))
                {
                    break;
                }
                auStack_17e0 = this_01[CACHONLFJEH];
                iVar7 = auStack_17e0.mChainSkillLevelList[iVar6];
                pLVar3 = local_390.mChainSkillLevelList;
                if ((0) < (iVar7))
                {
                    auStack_17e0 = this_01[CACHONLFJEH];
                    iVar7 = auStack_17e0.mChainSkillLevelList[iVar6];
                    pLVar3.Add(iVar7);
                }
                iVar6 = (iVar6) + (1);
            }
        }
        auStack_17e0 = this_01[CACHONLFJEH];
        if ((auStack_17e0.mNexusBuffDictionary) != (null))
        {
            auStack_17e0 = this_01[CACHONLFJEH];
            var local_5f8_en = auStack_17e0.mNexusBuffDictionary.GetEnumerator();
            local_470 = local_5f8_en;
            uVar10 = local_470.MoveNext();
            this_00 = local_390.mNexusBuffSkillDictionary;
            while (uVar10)
            {
                local_390.mNexusBuffSkillDictionary = this_00;
                KVar11 = local_470.Current;
                local_480 = KVar11;
                iVar7 = local_480.Key;
                KVar11 = local_470.Current;
                local_480 = KVar11;
                var auVar12 = local_480.Value;
                this_00.Add(iVar7, auVar12);
                uVar10 = local_470.MoveNext();
                this_00 = local_390.mNexusBuffSkillDictionary;
                KVar11 = local_480;
            }
        }
        iVar4 = local_390.mEnchantLevel;
        iVar2 = local_390.mCharacterLevel;
        iVar7 = local_390.mCharacterTableID;
        if (local_390.mIsNexus == false)
        {
            var auStack_17e0_stat = UtilityClass.GetStat_Normal(iVar7, iVar2, iVar4, GStack_14b0.mUltimate_Transcendence_Level);
            local_390.mNormalStat = auStack_17e0_stat;
        }
        else
        {
            pTVar9 = TableManager.Instance;
            bVar1 = GStack_448.mGrade;
            auStack_17e0 = this_01[CACHONLFJEH];
            iVar7 = auStack_17e0.mNexusStatLevel_Attack;
            iVar7 = pTVar9.GetNexusAttack(bVar1, iVar7);
            local_390.mNormalStat.mAttackValue = iVar7;
            pTVar9 = TableManager.Instance;
            bVar1 = GStack_448.mGrade;
            local_5f8 = this_01[CACHONLFJEH];
            iVar7 = local_5f8.mNexusStatLevel_Defense;
            iVar7 = pTVar9.GetNexusDefense(bVar1, iVar7);
            local_390.mNormalStat.mDefenseValue = iVar7;
            pTVar9 = TableManager.Instance;
            bVar1 = GStack_448.mGrade;
            local_770 = this_01[CACHONLFJEH];
            iVar7 = local_770.mNexusStatLevel_HP;
            iVar7 = pTVar9.GetNexusHP(bVar1, iVar7);
            local_390.mNormalStat.mHPValue = iVar7;
            pTVar9 = TableManager.Instance;
            bVar1 = GStack_448.mGrade;
            local_8f0 = this_01[CACHONLFJEH];
            iVar7 = local_8f0.mNexusStatLevel_CriticalRate;
            iVar7 = pTVar9.GetNexusCriticalRate(bVar1, iVar7);
            local_390.mNormalStat.mCriticalRate = iVar7;
            pTVar9 = TableManager.Instance;
            bVar1 = GStack_448.mGrade;
            auStack_a68 = this_01[CACHONLFJEH];
            iVar7 = auStack_a68.mNexusStatLevel_CriticalDamageRate;
            iVar7 = pTVar9.GetNexusCriticalDamageRate(bVar1, iVar7);
            local_390.mNormalStat.mCriticalDamageRate = iVar7;
            pTVar9 = TableManager.Instance;
            auStack_be0 = this_01[CACHONLFJEH];
            iVar7 = auStack_be0.mNexusStatLevel_SpellResistanceRate;
            iVar7 = pTVar9.GetNexusSpellResistanceRate(GStack_448.mGrade, iVar7);
            local_390.mNormalStat.mSpellResistanceRate = iVar7;
        }
        auStack_17e0 = this_01[CACHONLFJEH];
        if ((auStack_17e0.mEquipmentList) != (null))
        {
            auStack_17e0 = this_01[CACHONLFJEH];
            iVar7 = auStack_17e0.mEquipmentList.Count;
            if ((0) < (iVar7))
            {
                auStack_17e0 = this_01[CACHONLFJEH];
                local_390.mEquipmentList = auStack_17e0.mEquipmentList;
                local_5f8 = this_01[CACHONLFJEH];
                iVar2 = local_390.mCharacterLevel;
                iVar7 = local_390.mCharacterTableID;
                local_390.mEnchantLevel = local_5f8.mEnchantLevel;
                local_770 = this_01[CACHONLFJEH];
                var auStack_a68_stat = UtilityClass.GetStat_Equip(iVar7, iVar2, local_5f8.mEnchantLevel, local_770.mEquipmentList, GStack_14b0.mUltimate_Transcendence_Level);
                local_390.mEquipStat = auStack_a68_stat;
                iVar4 = local_390.mEnchantLevel;
                iVar2 = local_390.mCharacterLevel;
                iVar7 = local_390.mCharacterTableID;
                local_8f0 = this_01[CACHONLFJEH];
                var auStack_be0_stat = UtilityClass.GetStat_Set(iVar7, iVar2, iVar4, local_8f0.mEquipmentList, GStack_14b0.mUltimate_Transcendence_Level);
                local_390.mSetStat = auStack_be0_stat;
                goto LAB_01a0cc90;
            }
        }
        local_390.mSetStat = BattlePawnStatStr.New();
        local_390.mEquipStat = BattlePawnStatStr.New();
        auStack_17e0 = this_01[CACHONLFJEH];
        local_390.mEquipStat.mAttackValue = auStack_17e0.mAddEquipmentStat_Attack;
        local_5f8 = this_01[CACHONLFJEH];
        local_390.mEquipStat.mDefenseValue = local_5f8.mAddEquipmentStat_Defense;
        local_770 = this_01[CACHONLFJEH];
        local_390.mEquipStat.mHPValue = local_770.mAddEquipmentStat_HP;
        local_8f0 = this_01[CACHONLFJEH];
        local_390.mEquipStat.mCoopAttackValue = local_8f0.mAddEquipmentStat_CoopAttack;
        auStack_a68 = this_01[CACHONLFJEH];
        local_390.mEquipStat.mCriticalRate = auStack_a68.mAddEquipmentStat_CriticalRate;
        auStack_be0 = this_01[CACHONLFJEH];
        local_390.mEquipStat.mCriticalDamageRate = auStack_be0.mAddEquipmentStat_CriticalDamageRate;
        auStack_d58 = this_01[CACHONLFJEH];
        local_390.mEquipStat.mSpellHitRate = auStack_d58.mAddEquipmentStat_SpellHitRate;
        auStack_ed0 = this_01[CACHONLFJEH];
        local_390.mEquipStat.mSpellResistanceRate = auStack_ed0.mAddEquipmentStat_SpellResistanceRate;
        iVar6 = 0;
        while (true)
        {
            auStack_17e0 = this_01[CACHONLFJEH];
            iVar7 = auStack_17e0.mAddEquipmentSkillTableIDList.Count;
            pLVar3 = local_390.mAddSkillTableIDList;
            if ((iVar7) <= (iVar6))
            {
                break;
            }
            auStack_17e0 = this_01[CACHONLFJEH];
            iVar7 = auStack_17e0.mAddEquipmentSkillTableIDList[iVar6];
            pLVar3.Add(iVar7);
            iVar6 = (iVar6) + (1);
        }
    LAB_01a0cc90:
        iVar4 = local_390.mEnchantLevel;
        iVar2 = local_390.mCharacterLevel;
        iVar7 = local_390.mCharacterTableID;
        var auStack_17e0_jbc = local_390;
        var local_8f0_costume = auStack_17e0_jbc.mCostumeInfo;
        local_1810 = local_8f0_costume;
        var local_770_stat = UtilityClass.GetStat_Costume(iVar7, iVar2, iVar4, local_1810, GStack_14b0.mUltimate_Transcendence_Level);
        local_390.mCostumeStat = local_770_stat;
        if ((this_01) != (null))
        {
            local_5f8 = this_01[CACHONLFJEH];
            local_390.mCollectionEffectApplyStatTypeEnum = local_5f8.mCollectionEffectApplyStatTypeEnum;
            if ((local_5f8.mCollectionEffectApplyStatTypeEnum) == (0))
            {
                pTVar9 = TableManager.Instance;
                var auStack_17e0_cha = pTVar9.GetCharacterTable(local_390.mCharacterTableID);
                local_390.mCollectionEffectApplyStatTypeEnum = auStack_17e0_cha.mCharacterStatType;
            }
            if ((this_01) != (null))
            {
                auStack_17e0 = this_01[CACHONLFJEH];
                local_390.mCollectionEffectApplyCount = auStack_17e0.mCollectionEffectApplyCount;
                return local_390;
            }
        }
        return local_390;
    }

    public void CreateMutationPawn(int LICNBJEPMHB, int LAGADCPBHJG)
    {
        int iVar1;
        EPARTY_TYPE GVar2;
        BattlePawn pBVar3;
        BattleParty this_00;
        TableManager pTVar4;
        LoadingTimeProfiler pLVar5;
        string pSVar6;
        BattlePawn pBVar7;
        List<int> this_01;
        UPResourceManager this_02;
        GameObject this_03;
        Dictionary<int, BattlePawn> this_04;
        ObjectBuffInfoStr local_508;
        ObjectBuffInfoStr local_4f8;
        BattlePawnStatStr GStack_4e8;
        CharacterTableStr GStack_118;
        CharacterTableStr auStack_5c0;
        JoinBattleCharacterStr local_448;

        pBVar3 = this.GetPawnByUID(LAGADCPBHJG, true);
        iVar1 = pBVar3.GetPartyUID();
        this_00 = this.GetPartyByUID(iVar1);
        pTVar4 = TableManager.Instance;
        auStack_5c0 = pTVar4.GetCharacterTable(LICNBJEPMHB);
        GStack_118 = auStack_5c0;
        iVar1 = Inlined.FUN_01a25718(GStack_118);
        pLVar5 = LoadingTimeProfiler.Instance;
        pSVar6 = GStack_118.mCharNameStr;
        pSVar6 = UtilityClass.StrFormat("Pawn Total({0})", pSVar6);
        pLVar5.ProfilingLoad(pSVar6);
        local_448 = new();
        local_448.mCharacterTableID = LICNBJEPMHB;
        local_448.mCharacterLevel = pBVar3.GetCurrentLevel();
        local_448.mPlacementTableID = pBVar3.GetPlacementTableID();
        local_448.mSlotNumber = pBVar3.GetPlacementSlotID();
        GVar2 = pBVar3.GetPartyType();
        local_448.mPartyTypeEnum = GVar2;
        var standTile = pBVar3.GetStandTile();
        local_448.mStartPositionX = standTile.x;
        local_448.mStartPositionY = standTile.y;
        local_448.mStartRotationEnum = pBVar3.GetCurrentDirection();
        pBVar7 = this_00.GetLeader();
        local_448.mIsLeader = pBVar7 == pBVar3;
        this_01 = new();
        local_448.mNormalSkillLevelList = this_01;
        this_01.Add(1);
        local_448.mServerUID = pBVar3.GetServerUID();
        local_448.mNormalStat = BattlePawnStatStr.New();
        local_448.mEquipStat = BattlePawnStatStr.New();
        local_448.mSetStat = BattlePawnStatStr.New();
        local_448.mCostumeStat = BattlePawnStatStr.New();
        GStack_4e8 = BattlePawnStatStr.New();
        pLVar5 = LoadingTimeProfiler.Instance;
        pSVar6 = GStack_118.mCharNameStr;
        pSVar6 = UtilityClass.StrFormat("Pawn Prefab({0})", pSVar6);
        pLVar5.ProfilingLoad(pSVar6);
        this_02 = UPResourceManager.Instance;
        pTVar4 = TableManager.Instance;
        var auStack_5c0_rsc = pTVar4.GetCharResourceTable(iVar1);
        this_03 = this_02.LoadResource<GameObject>(auStack_5c0_rsc.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
        pLVar5 = LoadingTimeProfiler.Instance;
        pSVar6 = UtilityClass.StrFormat("Pawn Prefab({0})", GStack_118.mCharNameStr);
        pLVar5.ProfilingLoad(pSVar6);
        pBVar3 = this_03.AddComponent<BattlePawn>();
        this_04 = this.PHBAHNDBBNJ[LICNBJEPMHB];
        pBVar7 = pBVar3.GetBattlePawnReference();
        if ((this_04) != (null))
        {
            this_04.Add(LAGADCPBHJG, pBVar7);
            local_4f8 = this_00.FLHEBFNEFHG;
            local_508 = this_00.GDIBNNELOEC;
            if ((pBVar3) != (null))
            {
                pBVar3.Create(LAGADCPBHJG, ref local_448, this_00, ref GStack_4e8, local_448.mServerUID, ref local_4f8, ref local_508);
                pBVar3.SetActive(false);
                pLVar5 = LoadingTimeProfiler.Instance;
                pSVar6 = UtilityClass.StrFormat("Pawn Total({0})", GStack_118.mCharNameStr);
                if ((pLVar5) != (null))
                {
                    pLVar5.ProfilingLoad(pSVar6);
                    return;
                }
            }
        }
    }

    public BattlePawn CreatePawn(BattleParty NPOJGFKGIFE, ref JoinBattleCharacterStr PHCIOFDAIAM, ref BattlePawnStatStr MEENPNKFCJG, ref ObjectBuffInfoStr EMIPIOCDLDA, ref ObjectBuffInfoStr FDPMMOGAEEH)
    {
        bool bVar1;
        TableManager this_00;
        LoadingTimeProfiler this_01;
        string pSVar2;
        LoadingTimeProfiler pLVar3;
        UPResourceManager this_02;
        GameObject x;
        BattlePawn pBVar4;
        int CNAIDFPLCIP;
        CharacterTableStr auStack_118;

        this_00 = TableManager.Instance;
        auStack_118 = this_00.GetCharacterTable(PHCIOFDAIAM.mCharacterTableID);
        this_01 = LoadingTimeProfiler.Instance;
        pSVar2 = UtilityClass.StrFormat("Pawn Total({0})", auStack_118.mCharNameStr);
        this_01.ProfilingLoad(pSVar2);
        bVar1 = IsUserTypeUID(NPOJGFKGIFE.LOHAAKJEKDK);
        if (bVar1)
        {
            CNAIDFPLCIP = this.HOEBIAOEJDA;
            this.HOEBIAOEJDA = (CNAIDFPLCIP) + (1);
        }
        else
        {
            CNAIDFPLCIP = this.LMAFFNKCHEI;
            this.LMAFFNKCHEI = (CNAIDFPLCIP) + (1);
        }
        pLVar3 = LoadingTimeProfiler.Instance;
        pSVar2 = UtilityClass.StrFormat("Pawn Prefab({0})", auStack_118.mCharNameStr);
        pLVar3.ProfilingLoad(pSVar2);
        CharRscTableStr auStack_118_1 = new();
        Inlined.FUN_01b271f0(ref auStack_118_1, PHCIOFDAIAM);
        this_02 = UPResourceManager.Instance;
        x = this_02.LoadResource<GameObject>(auStack_118_1.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
        bVar1 = x == null;
        if (bVar1)
        {
            pSVar2 = string.Concat("Failed to load prefab for character: ", auStack_118_1.mPrefabNameStr);
            LogClass.DebugLogError(pSVar2, null);
        }
        pLVar3 = LoadingTimeProfiler.Instance;
        pSVar2 = UtilityClass.StrFormat("Pawn Prefab({0})", auStack_118.mCharNameStr);
        pLVar3.ProfilingLoad(pSVar2);
        pBVar4 = x.AddComponent<BattlePawn>();
        pBVar4.Create(CNAIDFPLCIP, ref PHCIOFDAIAM, NPOJGFKGIFE, ref MEENPNKFCJG, PHCIOFDAIAM.mServerUID, ref EMIPIOCDLDA, ref FDPMMOGAEEH);
        pBVar4.SetActive(false);
        this.AddAllBattlePawnDictionary(pBVar4);
        pLVar3 = LoadingTimeProfiler.Instance;
        pSVar2 = UtilityClass.StrFormat("Pawn Total({0})", auStack_118.mCharNameStr);
        pLVar3.ProfilingLoad(pSVar2);
        pBVar4 = pBVar4.GetBattlePawnReference();
        return pBVar4;
    }

    public void AddAllBattlePawnDictionary(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        int iVar2;
        BattlePawn value;
        Dictionary<int, BattlePawn> pDVar3;

        pDVar3 = this.NMLKKAGPBGP;
        iVar2 = IGBLBAECHJP.GetUID();
        bVar1 = pDVar3.ContainsKey(iVar2);
        if (bVar1)
        {
            return;
        }
        pDVar3 = this.NMLKKAGPBGP;
        iVar2 = IGBLBAECHJP.GetUID();
        value = IGBLBAECHJP.GetBattlePawnReference();
        pDVar3.Add(iVar2, value);
        return;
    }

    public void SetAttackGuideID()
    {
        string HCHAAJELBLG;
        TableManager this_00;
        UPResourceManager this_01;
        GameObject pAVar1;
        Transform pTVar3;
        SkinnedMeshRenderer pMVar4;
        GameObject BGPFPBHEKJL;
        CommonRscEnumData.Data pCVar6;
        Transform[] pTVar7;
        SkinnedMeshRenderer[] pSVar8;
        ulong uVar9;
        GameObject[] pGVar10;
        CommonRscStr GStack_80;

        uVar9 = 0;
        while (true)
        {
            this_00 = TableManager.Instance;
            pCVar6 = CommonRscEnumData.mResourceName_AttackGuide;
            GStack_80 = this_00.GetCommonRscInfo(pCVar6.mId);
            HCHAAJELBLG = GStack_80.mRsc1;
            pGVar10 = this.AJCLNMOAAIC;
            this_01 = UPResourceManager.Instance;
            pAVar1 = this_01.LoadResourceLimit<GameObject>(HCHAAJELBLG, null, 0x19, null);
            pGVar10[uVar9] = pAVar1;
            pGVar10 = this.AJCLNMOAAIC;
            BGPFPBHEKJL = pGVar10[uVar9];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            pGVar10 = this.AJCLNMOAAIC;
            pTVar7 = this.GJNHPNODNAN;
            pTVar3 = pGVar10[uVar9].transform;
            pTVar3 = pTVar3.Find("attackGuide_range00/root_bone/bone_point");
            pTVar7[uVar9] = pTVar3;
            pGVar10 = this.AJCLNMOAAIC;
            if ((pGVar10) == (null))
            {
                break;
            }
            pMVar4 = pGVar10[uVar9].GetComponentInChildren<SkinnedMeshRenderer>();
            pSVar8 = this.AOHAPNMEEDF;
            pSVar8[uVar9] = pMVar4;
            pGVar10 = this.AJCLNMOAAIC;
            UtilityClass.SetActiveSafe(pGVar10[uVar9], false);
            uVar9 = (uVar9) + (1);
            if ((uVar9) == (0x19))
            {
                return;
            }
        }
    }

    public void AddMutationTableID(int LICNBJEPMHB)
    {
        bool bVar1;
        Dictionary<int, BattlePawn> this_00;
        Dictionary<int, Dictionary<int, BattlePawn>> this_01;

        bVar1 = this.PHBAHNDBBNJ.ContainsKey(LICNBJEPMHB);
        if (bVar1)
        {
            return;
        }
        this_01 = this.PHBAHNDBBNJ;
        this_00 = new();
        this_01.Add(LICNBJEPMHB, this_00);
        return;
    }

    public void NotifyClearRound(int IJHFBPFBDBP)
    {
        int uVar1;
        int iVar2;
        GameInfo pGVar3;
        BattleParty pTVar4;
        BattleParty pBVar5;
        List<int> pLVar6;
        bool uVar7;
        BattleParty lVar8;
        Dictionary<int, BattleParty> pDVar9;
        int iVar10;
        KeyValuePair<int, BattleParty> KVar12;
        StageStr GStack_190;
        KeyValuePair<int, BattleParty> auStack_98;
        Dictionary<int, BattleParty>.Enumerator auStack_88;

        this.HJLFDPCPHNE.NotifyClearRound();
        pGVar3 = GameInfo.Instance;
        GStack_190 = pGVar3.CurrentStage;
        if ((GStack_190.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            iVar10 = 0;
            while (true)
            {
                pLVar6 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                iVar2 = pLVar6.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                pLVar6 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                uVar1 = pLVar6[iVar10];
                pTVar4 = this.LAIMNCMCEOJ[uVar1];
                if (pTVar4.LOHAAKJEKDK == EPARTY_TYPE.USER_FRIEND)
                {
                    pTVar4 = this.LAIMNCMCEOJ[uVar1];
                    if (!pTVar4.AEIJALINIAJ)
                    {
                        pBVar5 = this.LAIMNCMCEOJ[uVar1];
                        pBVar5.NotifyClearRound();
                    }
                }
                else
                {
                    pBVar5 = this.LAIMNCMCEOJ[uVar1];
                    pBVar5.NotifyClearRound();
                }
                iVar10 = (iVar10) + (1);
            }
        }
        else
        {
            iVar10 = 0;
            while (true)
            {
                pLVar6 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                iVar2 = pLVar6.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                pLVar6 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                uVar1 = pLVar6[iVar10];
                pBVar5 = this.LAIMNCMCEOJ[uVar1];
                pBVar5.NotifyClearRound();
                iVar10 = (iVar10) + (1);
            }
        }
        this.HideAllAttackGuide(0);
        this.HideAllShareDamageLine();
        pGVar3 = GameInfo.Instance;
        GStack_190 = pGVar3.CurrentStage;
        pDVar9 = this.APIHALDILAG;
        if ((GStack_190.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            auStack_88 = pDVar9.GetEnumerator();
            pLVar6 = new();
            uVar7 = auStack_88.MoveNext();
            while (uVar7)
            {
                KVar12 = auStack_88.Current;
                auStack_98 = KVar12;
                lVar8 = auStack_98.Value;
                if (!lVar8.JPJEGFMPCKA)
                {
                    KVar12 = auStack_88.Current;
                    auStack_98 = KVar12;
                    iVar2 = auStack_98.Key;
                    pLVar6.Add(iVar2);
                }
                uVar7 = auStack_88.MoveNext();
            }
            iVar10 = 0;
            while (true)
            {
                iVar2 = pLVar6.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                pDVar9 = this.APIHALDILAG;
                iVar2 = pLVar6[iVar10];
                pDVar9.Remove(iVar2);
                iVar10 = (iVar10) + (1);
            }
        }
        else
        {
            pDVar9.Clear();
        }
        this.PEHHOGGPEND = null;
        this.DIHDFGPMGMG.Clear();
        this.MMBMMGCMMEA.Clear();
        return;
    }

    public void NotifyPrepareRound(int IJHFBPFBDBP)
    {
        bool bVar1;
        EDevicePerformanceType GVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        GameInfo pGVar7;
        BattlePartyManager this_00;
        Dictionary<int, BattlePawn>.KeyCollection pDVar8;
        int[] array;
        BattlePawn pTVar10;
        BattleParty pTVar10_party;
        UI_Battle pUVar11;
        List<int> pLVar12;
        List<int> pLVar13;
        WaveManager this_01;
        BattleParty pBVar14;
        Stage pSVar15;
        TableManager this_02;
        BattlePawn this_03;
        BattlePawnStatus pBVar16;
        List<Vector2> this_04;
        BattleParty lVar17;
        List<Vector2> this_05;
        RandomClass pRVar18;
        int uVar20;
        int uVar21;
        int iVar22;
        Dictionary<int, BattleParty> this_06;
        Dictionary<int, BattleParty> pDVar23;
        StageStr local_1a8;
        GameTableDataStr GVar26;
        Vector2 VVar25;

        this.SetSkillCameraBloom();
        this.KFCKIPINCKF = 0;
        this.MGCMPNNPOAP = 0;
        this.PKGNIGMOKFK = 0;
        this.DNGLLKILLDO.Clear();
        this.OKNOEBAJFOH.Clear();
        GVar2 = DeviceInfo.GetDeviceMemoryType();
        if ((GVar2) < (GameDefine.EDevicePerformanceType.Normal))
        {
            pGVar7 = GameInfo.Instance;
            local_1a8 = pGVar7.CurrentStage;
            if (((IJHFBPFBDBP) != (0)) && ((local_1a8.mID) == (100)))
            {
                this_00 = BattlePartyManager.Instance;
                this_00.CreateParty(IJHFBPFBDBP, true);
                pDVar8 = this.NMLKKAGPBGP.Keys;
                iVar3 = pDVar8.Count;
                array = new int[iVar3];
                pDVar8 = this.NMLKKAGPBGP.Keys;
                pDVar8.CopyTo(array, 0);
                iVar6 = array.Length;
                iVar22 = (iVar6) + (-(1));
                if ((-(1)) < (iVar22))
                {
                    uVar20 = array.Length;
                    uVar21 = iVar22;
                    iVar6 = (iVar6) + (-(2));
                    while (true)
                    {
                        pTVar10 = this.NMLKKAGPBGP[array[uVar21]];
                        bVar1 = pTVar10 == null;
                        if (bVar1)
                        {
                            this.NMLKKAGPBGP.Remove(array[uVar21]);
                        }
                        if ((iVar6) < (0))
                        {
                            break;
                        }
                        uVar20 = array.Length;
                        uVar21 = (uVar21) - (1);
                        iVar6 = (iVar6) + (-(1));
                    }
                }
                pUVar11 = UI_Battle.Instance;
                pUVar11.RefreshHpBar();
                pUVar11 = UI_Battle.Instance;
                pUVar11.InitBossAppear();
            }
        }
        this.HJLFDPCPHNE.NotifyPrepareRound(null);
        pLVar12 = new();
        pGVar7 = GameInfo.Instance;
        local_1a8 = pGVar7.CurrentStage;
        if ((local_1a8.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            iVar22 = 0;
            do
            {
                pLVar13 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                iVar3 = pLVar13.Count;
                if ((iVar3) <= (iVar22))
                {
                    goto LAB_01a11fd0;
                }
                pLVar13 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                iVar3 = pLVar13[iVar22];
                pTVar10_party = this.LAIMNCMCEOJ[iVar3];
                iVar22 = (iVar22) + (1);
            } while (pTVar10_party.LOHAAKJEKDK != EPARTY_TYPE.ENEMY);
            this_01 = WaveManager.Instance;
            pBVar14 = this.LAIMNCMCEOJ[iVar3];
            this_01.NotifyPrepareRound(pBVar14);
        }
    LAB_01a11fd0:
        pSVar15 = Stage.Instance;
        iVar3 = pSVar15.CurrentRoundIndex;
        if ((0) < (iVar3))
        {
            pGVar7 = GameInfo.Instance;
            local_1a8 = pGVar7.CurrentStage;
            if ((local_1a8.mBattle_mode) != ESTAGE_BATTLE_TYPE.WAVE)
            {
                this_02 = TableManager.Instance;
                GVar26 = this_02.GetGameInfo(0x927c3, 0);
                pBVar14 = this.HJLFDPCPHNE;
                if ((pBVar14) != (null))
                {
                    iVar3 = pBVar14.GetMemberCount(false, true);
                    if ((0) < (iVar3))
                    {
                        iVar22 = 0;
                        do
                        {
                            this_03 = pBVar14.GetMemberByIndex(iVar22, false, true);
                            bVar1 = this_03 != null;
                            if (bVar1)
                            {
                                pBVar16 = this_03.GetStatus();
                                iVar3 = pBVar16.GetHPValue_Current();
                                iVar4 = Mathf.FloorToInt(10.0f);
                                pBVar16 = this_03.GetStatus();
                                iVar5 = pBVar16.GetHPValue_Origin();
                                iVar4 = Mathf.FloorToInt(((iVar4) * ((GVar26.mValue01) * (iVar5))) * (0.001f));
                                pBVar16 = this_03.GetStatus();
                                pBVar16.SetHPValue_Current((iVar4) + (iVar3));
                                pUVar11 = UI_Battle.Instance;
                                pUVar11.SetHP(this_03, false, new(), false);
                            }
                            iVar22 = (iVar22) + (1);
                            iVar3 = pBVar14.GetMemberCount(false, true);
                        } while ((iVar22) < (iVar3));
                    }
                }
            }
        }
        pSVar15 = Stage.Instance;
        iVar3 = pSVar15.CurrentWaveIndex;
        if ((iVar3) < (1))
        {
            iVar22 = 0;
            do
            {
                pLVar12 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                iVar3 = pLVar12.Count;
                if ((iVar3) <= (iVar22))
                {
                    return;
                }
                pLVar12 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                iVar3 = pLVar12[iVar22];
                pTVar10_party = this.LAIMNCMCEOJ[iVar3];
                switch (pTVar10_party.LOHAAKJEKDK)
                {
                    case EPARTY_TYPE.NEUTRAL:
                        this_06 = this.MMBMMGCMMEA;
                        pDVar23 = this.LAIMNCMCEOJ;
                        break;
                    default:
                        iVar22 = (iVar22) + (1);
                        continue;
                    case EPARTY_TYPE.ENEMY:
                        pBVar14 = this.LAIMNCMCEOJ[iVar3];
                        pDVar23 = this.LAIMNCMCEOJ;
                        this.PEHHOGGPEND = pBVar14;
                        pBVar14 = pDVar23[iVar3];
                        pBVar14.NotifyPrepareRound(null);
                        iVar22 = (iVar22) + (1);
                        continue;
                    case EPARTY_TYPE.USER_FRIEND:
                        pBVar14 = this.GetPartyByUID(iVar3);
                        if ((pBVar14.AEIJALINIAJ) == (false))
                        {
                            pDVar23 = this.LAIMNCMCEOJ;
                            this_06 = this.APIHALDILAG;
                            break;
                        }
                        pDVar23 = this.LAIMNCMCEOJ;
                        pBVar14 = pDVar23[iVar3];
                        pBVar14.NotifyPrepareRound(null);
                        iVar22 = (iVar22) + (1);
                        continue;
                    case EPARTY_TYPE.ENEMY_FRIEND:
                        pBVar14 = this.GetPartyByUID(iVar3);
                        if ((pBVar14.AEIJALINIAJ) != (false))
                        {
                            pDVar23 = this.LAIMNCMCEOJ;
                            pBVar14 = pDVar23[iVar3];
                            pBVar14.NotifyPrepareRound(null);
                            iVar22 = (iVar22) + (1);
                            continue;
                        }
                        pDVar23 = this.LAIMNCMCEOJ;
                        this_06 = this.DIHDFGPMGMG;
                        break;
                }
                pTVar10_party = pDVar23[iVar3];
                this_06.Add(iVar3, pTVar10_party);
                pDVar23 = this.LAIMNCMCEOJ;
                pBVar14 = pDVar23[iVar3];
                pBVar14.NotifyPrepareRound(null);
                iVar22 = (iVar22) + (1);
            } while (true);
        }
        this_04 = this.GetEmptyTileList();
        var local_1a8_en = this.APIHALDILAG.GetEnumerator();
        var local_a0 = local_1a8_en;
        var uVar20_b = local_a0.MoveNext();
        while (uVar20_b)
        {
            var auVar24 = local_a0.Current;
            var local_b0 = auVar24;
            lVar17 = local_b0.Value;
            if (lVar17.JPJEGFMPCKA)
            {
                auVar24 = local_a0.Current;
                local_b0 = auVar24;
                pBVar14 = local_b0.Value;
                pBVar14.NotifyPrepareRound(null);
                auVar24 = local_a0.Current;
                local_b0 = auVar24;
                iVar3 = local_b0.Key;
                pLVar12.Add(iVar3);
            }
            uVar20_b = local_a0.MoveNext();
        }
        iVar22 = 0;
        do
        {
            pLVar13 = this.JOLJKDCDGGA[IJHFBPFBDBP];
            iVar3 = pLVar13.Count;
            if ((iVar3) <= (iVar22))
            {
                iVar22 = 0;
                while (true)
                {
                    iVar3 = pLVar12.Count;
                    if ((iVar3) <= (iVar22))
                    {
                        return;
                    }
                    pLVar13 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                    iVar3 = pLVar12[iVar22];
                    pLVar13.Remove(iVar3);
                    this.JOLJKDCDGGA[IJHFBPFBDBP] = pLVar13;
                    pLVar13 = this.JOLJKDCDGGA[IJHFBPFBDBP];
                    if ((pLVar12) == (null))
                    {
                        break;
                    }
                    iVar3 = pLVar12[iVar22];
                    pLVar13.Add(iVar3);
                    this.JOLJKDCDGGA[IJHFBPFBDBP] = pLVar13;
                    iVar22 = (iVar22) + (1);
                }
            }
            pLVar13 = this.JOLJKDCDGGA[IJHFBPFBDBP];
            iVar3 = pLVar13[iVar22];
            this_05 = new();
            pTVar10_party = this.LAIMNCMCEOJ[iVar3];
            switch (pTVar10_party.LOHAAKJEKDK)
            {
                case EPARTY_TYPE.NEUTRAL:
                    pDVar23 = this.MMBMMGCMMEA;
                    pTVar10_party = this.LAIMNCMCEOJ[iVar3];
                    pDVar23.Add(iVar3, pTVar10_party);
                    pBVar14 = this.LAIMNCMCEOJ[iVar3];
                    iVar6 = pBVar14.GetMemberCount(true, false);
                    if ((0) < (iVar6))
                    {
                        do
                        {
                            pRVar18 = RandomClass.Instance;
                            iVar4 = this_04.Count;
                            iVar4 = pRVar18.Random_BaseInt(0, iVar4, true);
                            VVar25 = this_04[iVar4];
                            this_05.Add(VVar25);
                            this_04.RemoveAt(iVar4);
                            iVar6 = (iVar6) + (-(1));
                        } while ((iVar6) != (0));
                    }
                    break;
                default:
                    iVar22 = (iVar22) + (1);
                    continue;
                case EPARTY_TYPE.ENEMY:
                    pBVar14 = this.LAIMNCMCEOJ[iVar3];
                    this.PEHHOGGPEND = pBVar14;
                    pBVar14 = this.LAIMNCMCEOJ[iVar3];
                    iVar6 = pBVar14.GetMemberCount(true, false);
                    if ((0) < (iVar6))
                    {
                        do
                        {
                            pRVar18 = RandomClass.Instance;
                            iVar4 = this_04.Count;
                            iVar4 = pRVar18.Random_BaseInt(0, iVar4, true);
                            VVar25 = this_04[iVar4];
                            this_05.Add(VVar25);
                            this_04.RemoveAt(iVar4);
                            iVar6 = (iVar6) + (-(1));
                        } while ((iVar6) != (0));
                    }
                    break;
                case EPARTY_TYPE.USER_FRIEND:
                    pBVar14 = this.GetPartyByUID(iVar3);
                    if ((pBVar14.AEIJALINIAJ) == (false))
                    {
                        pDVar23 = this.APIHALDILAG;
                        pTVar10_party = this.LAIMNCMCEOJ[iVar3];
                        pDVar23.Add(iVar3, pTVar10_party);
                        pBVar14 = this.LAIMNCMCEOJ[iVar3];
                        iVar6 = pBVar14.GetMemberCount(true, false);
                        if ((0) < (iVar6))
                        {
                            do
                            {
                                pRVar18 = RandomClass.Instance;
                                iVar4 = this_04.Count;
                                iVar4 = pRVar18.Random_BaseInt(0, iVar4, true);
                                VVar25 = this_04[iVar4];
                                this_05.Add(VVar25);
                                this_04.RemoveAt(iVar4);
                                iVar6 = (iVar6) + (-(1));
                            } while ((iVar6) != (0));
                        }
                        break;
                    }
                    pBVar14 = this.LAIMNCMCEOJ[iVar3];
                    this_05 = null;
                    pBVar14.NotifyPrepareRound(this_05);
                    iVar22 = (iVar22) + (1);
                    continue;
                case EPARTY_TYPE.ENEMY_FRIEND:
                    pBVar14 = this.GetPartyByUID(iVar3);
                    if ((pBVar14.AEIJALINIAJ) != (false))
                    {
                        pBVar14 = this.LAIMNCMCEOJ[iVar3];
                        this_05 = null;
                        pBVar14.NotifyPrepareRound(this_05);
                        iVar22 = (iVar22) + (1);
                        continue;
                    }
                    pDVar23 = this.DIHDFGPMGMG;
                    pTVar10_party = this.LAIMNCMCEOJ[iVar3];
                    pDVar23.Add(iVar3, pTVar10_party);
                    pBVar14 = this.LAIMNCMCEOJ[iVar3];
                    iVar6 = pBVar14.GetMemberCount(true, false);
                    if ((0) < (iVar6))
                    {
                        do
                        {
                            pRVar18 = RandomClass.Instance;
                            iVar4 = this_04.Count;
                            iVar4 = pRVar18.Random_BaseInt(0, iVar4, true);
                            VVar25 = this_04[iVar4];
                            this_05.Add(VVar25);
                            this_04.RemoveAt(iVar4);
                            iVar6 = (iVar6) + (-(1));
                        } while ((iVar6) != (0));
                    }
                    break;
            }
            pBVar14 = this.LAIMNCMCEOJ[iVar3];
            pBVar14.NotifyPrepareRound(this_05);
            iVar22 = (iVar22) + (1);
        } while (true);
    }

    public List<Vector2> GetEmptyTileList()
    {
        bool bVar1;
        int iVar2;
        List<Vector2> this_00;
        BattlePawn pBVar3;
        bool uVar4;
        BattleParty lVar5;
        BattleParty pBVar6;
        List<Vector2> this_01;
        Stage pSVar7;
        int iVar8;
        int iVar9;
        KeyValuePair<int, BattleParty> KVar10;
        Vector2 VVar11;
        Dictionary<int, BattleParty>.Enumerator local_f0;
        Vector2 local_c8;
        KeyValuePair<int, BattleParty> local_c0;
        Dictionary<int, BattleParty>.Enumerator local_b0;
        Vector2 local_78;
        Vector2 local_f0_vec;

        this_00 = new();
        iVar2 = this.HJLFDPCPHNE.GetMemberCount(false, false);
        if ((0) < (iVar2))
        {
            iVar8 = 0;
            do
            {
                pBVar3 = this.HJLFDPCPHNE.GetMemberByIndex(iVar8, false, false);
                VVar11 = pBVar3.GetStandTile();
                this_00.Add(VVar11);
                VVar11 = pBVar3.GetDestTile();
                bVar1 = this_00.Contains(VVar11, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar11 = pBVar3.GetDestTile();
                    this_00.Add(VVar11);
                }
                VVar11 = pBVar3.GetSelectTile();
                bVar1 = this_00.Contains(VVar11, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar11 = pBVar3.GetSelectTile();
                    this_00.Add(VVar11);
                }
                iVar8 = (iVar8) + (1);
            } while ((iVar2) != (iVar8));
        }
        local_f0 = this.APIHALDILAG.GetEnumerator();
        local_b0 = local_f0;
        uVar4 = local_b0.MoveNext();
        do
        {
            if (!uVar4)
            {
                local_78 = new(-1, -1);
                VVar11 = local_78;
                bVar1 = this_00.Contains(VVar11, BaseUtil.comparerVector2);
                if (bVar1)
                {
                    this_00.Remove(local_78);
                }
                this_01 = new();
                iVar8 = 0;
                while (true)
                {
                    pSVar7 = Stage.Instance;
                    if ((pSVar7) == (null))
                    {
                        break;
                    }
                    iVar2 = pSVar7.GetCurrentMapWidth();
                    if ((iVar2) <= (iVar8))
                    {
                        return this_01;
                    }
                    iVar9 = 0;
                    while (true)
                    {
                        pSVar7 = Stage.Instance;
                        iVar2 = pSVar7.GetCurrentMapHeight();
                        if ((iVar2) <= (iVar9))
                        {
                            break;
                        }
                        local_c8 = new(iVar8, iVar9);
                        pSVar7 = Stage.Instance;
                        local_f0_vec = new(iVar8, iVar9);
                        iVar2 = pSVar7.GetCurrentMapTile(local_f0_vec);
                        VVar11 = local_c8;
                        if ((iVar2) < (1))
                        {
                            bVar1 = this_00.Contains(VVar11, BaseUtil.comparerVector2);
                            VVar11 = local_c8;
                            if (!(bVar1))
                            {
                                bVar1 = this_01.Contains(VVar11, BaseUtil.comparerVector2);
                                if (!(bVar1))
                                {
                                    this_01.Add(local_c8);
                                }
                            }
                        }
                        iVar9 = (iVar9) + (1);
                    }
                    iVar8 = (iVar8) + (1);
                }
            }
            KVar10 = local_b0.Current;
            local_c0 = KVar10;
            lVar5 = local_c0.Value;
            if (lVar5.JPJEGFMPCKA)
            {
                KVar10 = local_b0.Current;
                local_c0 = KVar10;
                pBVar6 = local_c0.Value;
                iVar2 = pBVar6.GetMemberCount(false, false);
                if ((0) < (iVar2))
                {
                    iVar8 = 0;
                    do
                    {
                        KVar10 = local_b0.Current;
                        local_c0 = KVar10;
                        pBVar6 = local_c0.Value;
                        pBVar3 = pBVar6.GetMemberByIndex(iVar8, false, false);
                        VVar11 = pBVar3.GetStandTile();
                        bVar1 = this_00.Contains(VVar11, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            VVar11 = pBVar3.GetStandTile();
                            this_00.Add(VVar11);
                        }
                        iVar8 = (iVar8) + (1);
                    } while ((iVar2) != (iVar8));
                }
            }
            uVar4 = local_b0.MoveNext();
        } while (true);
    }

    public void SetSkillCameraBloom()
    {
        bool bVar1;
        Bloom this_00;
        Stage pSVar3;
        Camera[] pCVar4;
        uint uVar5;
        float fVar6;

        pCVar4 = this.BDJPHIEDMBN;
        if ((pCVar4) != (null))
        {
            uVar5 = 0;
            while (true)
            {
                if ((pCVar4.Length) <= (uVar5))
                {
                    break;
                }
                pCVar4 = this.BDJPHIEDMBN;
                this_00 = pCVar4[uVar5].GetComponent<Bloom>();
                bVar1 = this_00 != null;
                if (bVar1)
                {
                    pSVar3 = Stage.Instance;
                    fVar6 = pSVar3.GetMapBloom_ThresholdGamma();
                    this_00.thresholdGamma = fVar6;
                    pSVar3 = Stage.Instance;
                    fVar6 = pSVar3.GetMapBloom_SoftKnee();
                    this_00.softKnee = fVar6;
                    pSVar3 = Stage.Instance;
                    fVar6 = pSVar3.GetMapBloom_Intensity();
                    this_00.intensity = fVar6;
                    pSVar3 = Stage.Instance;
                    fVar6 = pSVar3.GetMapBloom_Radius();
                    this_00.radius = fVar6;
                    pSVar3 = Stage.Instance;
                    bVar1 = pSVar3.IsMapBloom_AntiFlicker();
                    this_00.antiFlicker = bVar1;
                }
                pCVar4 = this.BDJPHIEDMBN;
                uVar5 = (uVar5) + (1);
            }
        }
        return;
    }

    public void ResetChangeParty(int LAGADCPBHJG)
    {
        int iVar1;
        BattlePawn this_00;
        BattlePawnStatus this_01;
        BattleParty pBVar2;
        BattleParty pBVar3;
        UI_Battle pUVar4;
        DamageStr GStack_118;
        DamageStr GStack_d0;
        DamageStr auStack_88;

        this_00 = this.GetPawnByUID(LAGADCPBHJG, false);
        this_01 = this_00.GetStatus();
        iVar1 = this_01.GetHPValue_Current();
        if ((iVar1) < (1))
        {
            if ((this_00.mIsCharming) == (false))
            {
                return;
            }
            iVar1 = this_00.GetPartyUID();
            pBVar2 = this.GetPartyByUID(iVar1);
            iVar1 = this_00.GetPartyUID_Origin();
            pBVar3 = this.GetPartyByUID(iVar1);
            pBVar2.RemoveMember(LAGADCPBHJG, false);
            pBVar3.AddMember(LAGADCPBHJG, false);
            this_00.ResetChangeParty();
            pUVar4 = UI_Battle.Instance;
            auStack_88 = new();
            GStack_118 = auStack_88;
            pUVar4.SetHP(this_00, false, GStack_118, false);
        }
        else
        {
            iVar1 = this_00.GetPartyUID();
            pBVar2 = this.GetPartyByUID(iVar1);
            iVar1 = this_00.GetPartyUID_Origin();
            pBVar3 = this.GetPartyByUID(iVar1);
            pBVar2.RemoveMember(LAGADCPBHJG, false);
            pBVar3.AddMember(LAGADCPBHJG, false);
            this_00.ResetChangeParty();
            pUVar4 = UI_Battle.Instance;
            auStack_88 = new();
            GStack_d0 = auStack_88;
            pUVar4.SetHP(this_00, false, GStack_d0, false);
        }
        this_00.mIsCharming = false;
        return;
    }

    public BattleParty GetEnemyFriendPartyByIndex(int IDMNGAEOCBB)
    {
        int iVar1;
        Dictionary<int, BattleParty>.KeyCollection pDVar2;
        bool uVar3;
        object[] args;
        string message;
        BattleParty pBVar7;
        int iVar8;
        Dictionary<int, BattleParty>.Enumerator local_58;

        if ((-(1)) < (IDMNGAEOCBB))
        {
            pDVar2 = this.DIHDFGPMGMG.Keys;
            iVar1 = pDVar2.Count;
            if ((IDMNGAEOCBB) < (iVar1))
            {
                local_58 = this.DIHDFGPMGMG.GetEnumerator();
                uVar3 = local_58.MoveNext();
                if (!uVar3)
                {
                    return null;
                }
                iVar8 = (IDMNGAEOCBB) + (1);
                do
                {
                    iVar8 = (iVar8) + (-(1));
                    if ((iVar8) == (0))
                    {
                        var local_68 = local_58.Current;
                        pBVar7 = local_68.Value;
                        return pBVar7;
                    }
                    uVar3 = local_58.MoveNext();
                } while (uVar3);
                return null;
            }
        }
        args = new object[4];
        args[0] = "GetEnemyFriendPartyByIndex error : ";
        args[1] = IDMNGAEOCBB;
        args[2] = ", ";
        if ((this.DIHDFGPMGMG) != (null))
        {
            pDVar2 = this.DIHDFGPMGMG.Keys;
            var local_70 = pDVar2.Count;
            if ((3) < (args.Length))
            {
                args[3] = local_70;
                message = string.Concat(args);
                LogClass.DebugLogError(message, null);
                return null;
            }
        }
        return null;
    }

    public int GetEnemyFriendPartyCount()
    {
        int iVar1;
        Dictionary<int, BattleParty>.KeyCollection this_00;

        this_00 = this.DIHDFGPMGMG.Keys;
        iVar1 = this_00.Count;
        return iVar1;
    }

    public BattleParty GetUserFriendPartyByIndex(int IDMNGAEOCBB)
    {
        int iVar1;
        Dictionary<int, BattleParty>.KeyCollection pDVar2;
        bool uVar3;
        object[] args;
        string message;
        BattleParty pBVar7;
        int iVar8;
        int local_70;
        int local_6c;

        if ((-(1)) < (IDMNGAEOCBB))
        {
            pDVar2 = this.APIHALDILAG.Keys;
            iVar1 = pDVar2.Count;
            if ((IDMNGAEOCBB) < (iVar1))
            {
                var local_58 = this.APIHALDILAG.GetEnumerator();
                uVar3 = local_58.MoveNext();
                if (!uVar3)
                {
                    return null;
                }
                iVar8 = (IDMNGAEOCBB) + (1);
                do
                {
                    iVar8 = (iVar8) + (-(1));
                    if ((iVar8) == (0))
                    {
                        var local_68 = local_58.Current;
                        pBVar7 = local_68.Value;
                        return pBVar7;
                    }
                    uVar3 = local_58.MoveNext();
                } while (uVar3);
                return null;
            }
        }
        args = new object[4];
        args[0] = "GetUserFriendPartyByIndex error : ";
        local_6c = IDMNGAEOCBB;
        args[1] = local_6c;
        args[2] = ", ";
        if ((this.APIHALDILAG) != (null))
        {
            pDVar2 = this.APIHALDILAG.Keys;
            local_70 = pDVar2.Count;
            if ((3) < (args.Length))
            {
                args[3] = local_70;
                message = string.Concat(args);
                LogClass.DebugLogError(message, null);
                return null;
            }
        }
        return null;
    }

    public int GetUserFriendPartyCount()
    {
        int iVar1;

        var this_00 = this.APIHALDILAG.Keys;
        iVar1 = this_00.Count;
        return iVar1;
    }

    public bool IsRealFinalHit()
    {
        int iVar1;

        iVar1 = this.DNGLLKILLDO.Count;
        return (iVar1) < (1);
    }

    public void NotifyDiePawn(int MMPIPPCHNLP)
    {
        bool bVar2;
        int iVar3;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        ECHARACTER_TYPE GVar5;
        HighCond JFJENMNBEAN;
        TableManager this_00;
        List<BattlePawn> this_01;
        Pawn this_02;
        BattlePawn pBVar6;
        int index;

        this_00 = TableManager.Instance;
        bVar2 = this_00.IsBlockedFunctionControl("135_3_2");
        this_01 = this.GetCurrentRoundAllPawnList(!bVar2);
        index = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            this_02 = this_01[index];
            iVar3 = this_02.GetUID();
            if ((iVar3) != (MMPIPPCHNLP))
            {
                pBVar6 = this_01[index];
                pBVar6.NotifyDieOtherPawn(MMPIPPCHNLP);
            }
            index = (index) + (1);
        }
        pBVar6 = this.GetPawnByUID(MMPIPPCHNLP, true);
        OICJEJNOPHB = pBVar6.GetPartyType();
        GVar4 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, OICJEJNOPHB);
        if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
        {
            GVar5 = pBVar6.GetCharacterTypeEnum();
            iVar3 = pBVar6.GetCharacterTableID();
            if (GVar5 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
            {
                JFJENMNBEAN = HighCond._142;
            }
            else
            {
                JFJENMNBEAN = HighCond._103;
            }
            Quest.Manager.Counting(JFJENMNBEAN, iVar3);
        }
        if ((pBVar6) != (null))
        {
            pBVar6.Reset_DamageInfo();
            pBVar6.Reset_AttackInfo();
            pBVar6.SetShouldResetMutation(true);
            pBVar6.ResetMutation();
            return;
        }
    }

    public void PlaySpecialCameraAnimation(BattlePawn AJJEPFPPHON, EPAWN_ANIMATION_TYPE DENMFNIADPJ, bool EMBEIFNNBHI)
    {
        bool bVar1;
        int stateNameHash;
        GameInfo this_00;
        BattleCamera this_01;
        GameObject this_02;
        Transform this_03;
        sbyte iVar2;
        Dictionary<sbyte, int> pDVar3;
        GameObject pOVar4;
        Animator pOVar4_an;
        RuntimeAnimatorController pOVar4_rac;
        Vector3 value;

        pOVar4 = this.EHHBDMFKIIJ;
        bVar1 = pOVar4 == null;
        if (bVar1)
        {
            return;
        }
        if ((DENMFNIADPJ > EPAWN_ANIMATION_TYPE.JUMP && DENMFNIADPJ < EPAWN_ANIMATION_TYPE.COOP) && (!(EMBEIFNNBHI)))
        {
            bVar1 = AJJEPFPPHON.IsActivePowerHit_EachTurn();
            if (!(bVar1))
            {
                return;
            }
            this_00 = GameInfo.Instance;
            bVar1 = this_00.IsSkillDirection;
            if (!(bVar1))
            {
                return;
            }
        }
        pOVar4_an = this.FKKBIEBNFME;
        bVar1 = pOVar4_an != null;
        if (bVar1)
        {
            if (DENMFNIADPJ == EPAWN_ANIMATION_TYPE.APPEAR)
            {
                this_01 = BattleCamera.Instance;
                bVar1 = this_01.IsTopView;
                pDVar3 = this.BGFIHJKKGGH;
                if (bVar1)
                {
                    bVar1 = pDVar3.ContainsKey(0);
                    if (!(bVar1))
                    {
                        return;
                    }
                    pDVar3 = this.BGFIHJKKGGH;
                    iVar2 = 0;
                }
                else
                {
                    bVar1 = pDVar3.ContainsKey(-2);
                    if (!(bVar1))
                    {
                        return;
                    }
                    pDVar3 = this.BGFIHJKKGGH;
                    iVar2 = -2;
                }
                stateNameHash = pDVar3[iVar2];
            }
            else
            {
                bVar1 = false;
                if (DENMFNIADPJ < EPAWN_ANIMATION_TYPE.COOP)
                {
                    stateNameHash = 0;
                    if (DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL_READY
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL_READY01
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL01
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL01_END
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL02
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL02_END
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL03
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL03_END
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL04
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL04_END
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL05
                     || DENMFNIADPJ == EPAWN_ANIMATION_TYPE.SKILL05_END)
                    {
                        iVar2 = (sbyte)DENMFNIADPJ;
                        bVar1 = this.BGFIHJKKGGH.ContainsKey(iVar2);
                        if (bVar1)
                        {
                            stateNameHash = this.BGFIHJKKGGH[iVar2];
                            bVar1 = true;
                        }
                        else
                        {
                            bVar1 = false;
                            stateNameHash = 0;
                        }
                    }
                }
                else
                {
                    stateNameHash = 0;
                }
                this_02 = this.FKKBIEBNFME.gameObject;
                this_03 = this_02.transform;
                value = AJJEPFPPHON.GetCurrentPosition();
                this_03.position = value;
                if (!(bVar1))
                {
                    return;
                }
            }
            pOVar4_rac = this.FKKBIEBNFME.runtimeAnimatorController;
            bVar1 = pOVar4_rac != null;
            if (bVar1)
            {
#if UNITY_EDITOR
                LogClass.DebugLog($"Start playing animation {DENMFNIADPJ} for {AJJEPFPPHON.name}", LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, null);
#endif
                this.FKKBIEBNFME.Play(stateNameHash, 0, 0.0f);
                return;
            }
        }
        return;
    }

    public void SetSpeicalCamera(Transform GAKPIMLGPOI, RuntimeAnimatorController OMDFKCNBFPL)
    {
        bool bVar1;
        Transform this_00;
        GameObject pOVar2;
        Animator pOVar2_a;

        pOVar2 = this.EHHBDMFKIIJ;
        bVar1 = pOVar2 != null;
        if (bVar1)
        {
            this_00 = this.EHHBDMFKIIJ.transform;
            this_00.parent = GAKPIMLGPOI;
        }
        pOVar2_a = this.FKKBIEBNFME;
        bVar1 = pOVar2_a != null;
        if (bVar1)
        {
            this.FKKBIEBNFME.runtimeAnimatorController = OMDFKCNBFPL;
            return;
        }
        return;
    }

    public void SetScreenEffect(GameDefine.ESCREEN_DIRECTION_TYPE GFDCMHJJHFD, List<int> DINOBALBAHA)
    {
        int iVar1;
        Stage this_00;
        List<int> this_01;
        BattleParty this_02;
        Dictionary<int, List<int>> this_03;
        int index;
        Dictionary<int, BattleParty> this_04;

        this_03 = this.JOLJKDCDGGA;
        this_00 = Stage.Instance;
        iVar1 = this_00.CurrentRoundIndex;
        this_01 = this_03[iVar1];
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                this.HJLFDPCPHNE.SetScreenEffect(GFDCMHJJHFD, DINOBALBAHA);
                return;
            }
            this_04 = this.LAIMNCMCEOJ;
            iVar1 = this_01[index];
            if ((this_04) == (null))
            {
                break;
            }
            this_02 = this_04[iVar1];
            this_02.SetScreenEffect(GFDCMHJJHFD, DINOBALBAHA);
            index = (index) + (1);
        }
    }

    public void IncreaseTotalEnemyKillCount(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;

        GVar2 = IGBLBAECHJP.GetPartyType();
        if (GVar2 == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            bVar1 = IGBLBAECHJP.IsSummoned();
            if (!(bVar1))
            {
                this.GEAIHIFBFFK = (this.GEAIHIFBFFK) + (1);
            }
        }
        return;
    }

    public void ResetMutation(int LAGADCPBHJG)
    {
        bool bVar1;
        bool bVar2;
        int iVar3;
        BattlePawn this_00;
        BattlePawn this_01;
        BattlePawnStatus pBVar4;
        UI_Battle this_02;
        int IDMNGAEOCBB;
        int iVar6;
        Vector3 VVar10;
        Vector2 FHMIJAOPFBK;
        AppliedSpellStr GStack_218;

        bVar2 = this.CEEDLJABCOK.ContainsKey(LAGADCPBHJG);
        if (!(bVar2))
        {
            return;
        }
        this_00 = this.NMLKKAGPBGP[LAGADCPBHJG];
        this_01 = this.CEEDLJABCOK[LAGADCPBHJG];
        this.CEEDLJABCOK.Remove(LAGADCPBHJG);
        this.NMLKKAGPBGP[LAGADCPBHJG] = this_01;
        this_00.SetActive(false);
        this_00.StopSpellEffectsForMutation();
        pBVar4 = this_00.GetStatus();
        iVar3 = pBVar4.GetHPValue_Current();
        if ((0) < (iVar3))
        {
            this_01.SetActive(true);
        }
        this_01.ResetChangeParty();
        VVar10 = this_00.GetStandPosition();
        this_01.SetStandPosition(VVar10);
        VVar10 = this_00.GetCurrentPosition();
        this_01.SetCurrentPosition(VVar10);
        VVar10 = this_00.GetCurrentRotation();
        if ((this_01) != (null))
        {
            this_01.SetCurrentRotation(VVar10);
            iVar3 = this_00.GetSelectTargetUID();
            this_01.SetSelectTargetUID(iVar3);
            pBVar4 = this_00.GetStatus();
            iVar3 = pBVar4.GetHPValue_Current();
            if ((0) < (iVar3))
            {
                FHMIJAOPFBK = this_00.GetStandTile();
                this_01.ChangeMyStandTile(FHMIJAOPFBK);
            }
            this_01.CopyPawnStatForMutation(this_00, false);
            if ((this_00) != (null))
            {
                pBVar4 = this_00.GetStatus();
                iVar3 = pBVar4.GetHPValue_Current();
                if ((0) < (iVar3))
                {
                    this_01.PlaySpellEffectsForMutation();
                }
                this_02 = UI_Battle.Instance;
                this_02.SetHpBarSpellIcon(this_01, true);
                iVar3 = this_01.GetAppliedSpellCount();
                if ((0) < (iVar3))
                {
                    iVar6 = 0;
                    bVar2 = false;
                    bVar1 = false;
                    IDMNGAEOCBB = 0;
                    do
                    {
                        GStack_218 = this_01.GetAppliedSpell(IDMNGAEOCBB);
                        if ((GStack_218.mSpellInfo.mFunctionTypeEnum) == ESPELL_FUNCTION_TYPE.FUNCTION_11)
                        {
                            GStack_218 = this_01.GetAppliedSpell(IDMNGAEOCBB);
                            if ((GStack_218.mSpellInfo.mResistancePriority) == (10))
                            {
                                GStack_218 = this_01.GetAppliedSpell(IDMNGAEOCBB);
                                if ((GStack_218.mSpellInfo.mTypeEnum) == ESPELL_TYPE.FREEZE)
                                {
                                    bVar2 = true;
                                }
                                else
                                {
                                    GStack_218 = this_01.GetAppliedSpell(IDMNGAEOCBB);
                                    bVar1 = (bVar1) || ((GStack_218.mSpellInfo.mTypeEnum) == ESPELL_TYPE.STONE);
                                }
                                iVar6 = 1;
                            }
                            else
                            {
                                iVar6 = 2;
                            }
                        }
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                    } while ((iVar3) != (IDMNGAEOCBB));
                    if ((iVar6) == (2))
                    {
                        if ((this_01) != (null))
                        {
                            this_01.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STUN, true, 0, 0.0f);
                            return;
                        }
                    }
                    if ((iVar6) == (1))
                    {
                        this_01.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.FREEZE, true, 0, 0.0f);
                        if (bVar2)
                        {
                            if ((this_01) != (null))
                            {
                                this_01.PlayShader_Freeze();
                                return;
                            }
                        }
                        if (!(bVar1))
                        {
                            return;
                        }
                        if ((this_01) != (null))
                        {
                            this_01.PlayShader_Stone();
                            return;
                        }
                    }
                }
                if ((this_01) != (null))
                {
                    this_01.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, true, 0, 0.0f);
                    this_01.PlayShader_Base();
                    return;
                }
            }
        }
    }

    public void ResetTargedShaderValue()
    {
        int iVar1;
        List<BattlePawn> this_00;
        List<BattlePawn> this_01;
        BattlePawn this_02;
        int index;

        this_00 = new();
        this_01 = this.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_02 = this_01[index];
            if ((this_02) == (null))
            {
                break;
            }
            this_02.ResetRimColorValue_Targeted();
            index = (index) + (1);
        }
    }

    public void NotifyFinalHitAttack(int LAGADCPBHJG)
    {
        bool bVar1;
        bVar1 = this.DNGLLKILLDO.Contains(LAGADCPBHJG);
        if (!(bVar1))
        {
            return;
        }
        this.DNGLLKILLDO.Remove(LAGADCPBHJG);
        return;
    }

    public void ResetEachHitAllPawnsInCurrentRound()
    {
        int iVar1;
        List<BattlePawn> this_00;
        BattlePawn this_01;
        int index;

        this_00 = this.GetCurrentRoundAllPawnList(true);
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_01 = this_00[index];
            if ((this_01) == (null))
            {
                break;
            }
            this_01.Reset_EachHit();
            index = (index) + (1);
        }
    }

    public bool IsUserTypeUID(EPARTY_TYPE KEKGGPKAPND)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        RealTimePvPManager.ETURN_ORDER RVar2;
        GameInfo this_00;
        RealTimePvPManager pRVar3;
        this_00 = GameInfo.Instance;
        GVar1 = this_00.GetStageType();
        if (GVar1 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            pRVar3 = RealTimePvPManager.Instance;
            RVar2 = pRVar3.GetTurnOrder();
            if (((RVar2) != (RealTimePvPManager.ETURN_ORDER.FIRST)) || (KEKGGPKAPND != (GameDefine.EPARTY_TYPE.USER) && KEKGGPKAPND != (GameDefine.EPARTY_TYPE.USER_FRIEND)))
            {
                pRVar3 = RealTimePvPManager.Instance;
                RVar2 = pRVar3.GetTurnOrder();
                if ((RVar2) == (RealTimePvPManager.ETURN_ORDER.SECOND))
                {
                    if (KEKGGPKAPND == (GameDefine.EPARTY_TYPE.ENEMY))
                    {
                        return true;
                    }
                    if (KEKGGPKAPND == (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                    {
                        return true;
                    }
                }
                return false;
            }
        }
        return true;
    }

    public void AddAttackerUIDList_ThisTurn(int LAGADCPBHJG)
    {
        bool bVar1;
        bVar1 = this.DNGLLKILLDO.Contains(LAGADCPBHJG);
        if (bVar1)
        {
            return;
        }
        this.DNGLLKILLDO.Add(LAGADCPBHJG);
        return;
    }

    public List<int> GetCurrentRoundFriendAllPawnUIDList(EPARTY_TYPE ALPCFOBOJJK, bool ABIOPGBEPPF)
    {
        EPARTY_TYPE bVar1;
        bool bVar2;
        GameDefine.EFRIEND_FOE_TYPE GVar3;
        int iVar4;
        int iVar5;
        GameDefine.ESTAGE_TYPE GVar6;
        List<int> this_00;
        Stage this_01;
        List<int> this_02;
        BattleParty this_03;
        BattlePawn pBVar7;
        GameInfo this_04;
        int iVar9;
        int IDMNGAEOCBB;

        this_00 = new();
        bVar1 = this.HJLFDPCPHNE.LOHAAKJEKDK;
        GVar3 = BattleUtility.IsFriendOrFoe(ALPCFOBOJJK, bVar1);
        if (GVar3 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
        {
            iVar9 = 0;
            while (true)
            {
                iVar4 = this.HJLFDPCPHNE.GetMemberCount(ABIOPGBEPPF, false);
                if ((iVar4) <= (iVar9))
                {
                    break;
                }
                pBVar7 = this.HJLFDPCPHNE.GetMemberByIndex(iVar9, ABIOPGBEPPF, false);
                iVar4 = pBVar7.GetUID();
                this_00.Add(iVar4);
                iVar9 = (iVar9) + (1);
            }
        }
        this_01 = Stage.Instance;
        iVar4 = this_01.CurrentRoundIndex;
        this_02 = this.GetPartyUIDListByRound(iVar4);
        iVar9 = 0;
        do
        {
            iVar4 = this_02.Count;
            if ((iVar4) <= (iVar9))
            {
                this_04 = GameInfo.Instance;
                GVar6 = this_04.GetStageType();
                if (GVar6 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    this_00.Sort();
                }
                return this_00;
            }
            iVar4 = this_02[iVar9];
            this_03 = this.GetPartyByUID(iVar4);
            bVar1 = this_03.LOHAAKJEKDK;
            GVar3 = BattleUtility.IsFriendOrFoe(ALPCFOBOJJK, bVar1);
            if ((GVar3 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND)) && 0 < this_03.GetMemberCount(ABIOPGBEPPF, false))
            {
                iVar4 = this_03.GetMemberCount(ABIOPGBEPPF, false);
                IDMNGAEOCBB = 0;
                do
                {
                    pBVar7 = this_03.GetMemberByIndex(IDMNGAEOCBB, ABIOPGBEPPF, false);
                    bVar2 = pBVar7.IsSummonPawn();
                    if (bVar2)
                    {
                        bVar2 = pBVar7.IsSummonPawn();
                        if (bVar2)
                        {
                            bVar2 = pBVar7.IsSummoned();
                            if (bVar2)
                            {
                                iVar5 = pBVar7.GetUID();
                                bVar2 = this_00.Contains(iVar5);
                                if (!(bVar2))
                                {
                                    iVar5 = pBVar7.GetUID();
                                    this_00.Add(iVar5);
                                }
                            }
                        }
                    }
                    else
                    {
                        iVar5 = pBVar7.GetUID();
                        bVar2 = this_00.Contains(iVar5);
                        if (!(bVar2))
                        {
                            iVar5 = pBVar7.GetUID();
                            this_00.Add(iVar5);
                        }
                    }
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                } while ((iVar4) != (IDMNGAEOCBB));
            }
            iVar9 = (iVar9) + (1);
        } while (true);
    }

    public void SetCurrentTurnActionPawnUID(int LAGADCPBHJG)
    {
        this.PKGNIGMOKFK = LAGADCPBHJG;
        return;
    }

    public void SetTargetMarkOffNotTarget(int JDOBFFHPFGG, List<int> BONIGDDLPGB)
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        List<BattlePawn> this_01;
        Pawn this_02;
        BattlePawn this_03;
        int iVar3;

        this_00 = new();
        if ((0) < (JDOBFFHPFGG))
        {
            this_00.Add(JDOBFFHPFGG);
        }
        if ((BONIGDDLPGB) != (null))
        {
            iVar2 = BONIGDDLPGB.Count;
            if ((0) < (iVar2))
            {
                iVar3 = 0;
                do
                {
                    iVar2 = BONIGDDLPGB[iVar3];
                    bVar1 = this_00.Contains(iVar2);
                    if (!(bVar1))
                    {
                        iVar2 = BONIGDDLPGB[iVar3];
                        this_00.Add(iVar2);
                    }
                    iVar3 = (iVar3) + (1);
                    iVar2 = BONIGDDLPGB.Count;
                } while ((iVar3) < (iVar2));
            }
        }
        this_01 = this.GetCurrentRoundAllPawnList(false);
        iVar3 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar3))
            {
                return;
            }
            this_02 = this_01[iVar3];
            if ((this_02) == (null))
            {
                break;
            }
            iVar2 = this_02.GetUID();
            bVar1 = this_00.Contains(iVar2);
            if (!(bVar1))
            {
                this_03 = this_01[iVar3];
                this_03.ResetRimColorValue_Targeted();
            }
            iVar3 = (iVar3) + (1);
        }
    }

    public void ApplyDamageDivideDamageBattleLine(EPARTY_TYPE COKNDBHNBGG, ref AppliedSpellStr JKAPBKMDFHI, int JAHGBLADNIJ, int IGAGNHKLIIK, int MCMPKOODPEA, int MGAIOOEAMNK)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        List<int> this_00;
        List<int> this_01;
        List<BattlePawn> this_02;
        List<BattlePawn> this_03;
        BattlePawn pBVar6;
        List<BattlePawn> this_04;
        int[] lVar7;
        int uVar9;
        int iVar10;
        float fVar11;
        float fVar13;
        ObscuredInt OVar14;
        Vector2 VVar15;

        this_00 = this.GetCurrentRoundFriendAllPawnUIDList(COKNDBHNBGG, true);
        this_01 = new();
        iVar10 = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (iVar10))
            {
                break;
            }
            iVar3 = this_00[iVar10];
            pBVar6 = this.GetPawnByUID(iVar3, false);
            bVar2 = pBVar6.IsRealDead();
            if (!(bVar2))
            {
                iVar3 = this_00[iVar10];
                bVar2 = this_01.Contains(iVar3);
                if (!(bVar2))
                {
                    iVar3 = this_00[iVar10];
                    this_01.Add(iVar3);
                }
            }
            iVar10 = (iVar10) + (1);
        }
        if (((this_01) != (null)) && 0 < this_01.Count)
        {
            iVar3 = this_01.Count;
            this_02 = new();
            this_03 = new();
            iVar3 = this_01.Count;
            if ((0) < (iVar3))
            {
                iVar10 = 0;
                do
                {
                    iVar3 = this_01[iVar10];
                    pBVar6 = this.GetPawnByUID(iVar3, false);
                    VVar15 = pBVar6.GetStandTile();
                    if ((VVar15.y) == (1.0f))
                    {
                        this_04 = this_02;
                        this_04.Add(pBVar6);
                    }
                    else if (VVar15.y == 0.0f)
                    {
                        this_04 = this_03;
                        this_04.Add(pBVar6);
                    }
                    iVar10 = (iVar10) + (1);
                    iVar3 = this_01.Count;
                } while ((iVar10) < (iVar3));
            }
            lVar7 = new int[5];
            uVar9 = lVar7.Length;
            lVar7[0] = 120;
            lVar7[1] = 60;
            lVar7[2] = 40;
            lVar7[3] = 30;
            lVar7[4] = 24;
            iVar3 = this_02.Count;
            if ((0) < (iVar3))
            {
                iVar3 = this_03.Count;
                if ((iVar3) < (1))
                {
                    iVar3 = Mathf.FloorToInt(10.0f);
                    iVar3 = Mathf.FloorToInt(((iVar3) * (IGAGNHKLIIK)) * (0.001f));
                    iVar3 = Mathf.FloorToInt((iVar3) * (JAHGBLADNIJ));
                    iVar4 = this_02.Count;
                    fVar11 = (iVar3) * (0.01f);
                    fVar13 = lVar7[iVar4 - 1];
                }
                else
                {
                    iVar3 = Mathf.FloorToInt(10.0f);
                    fVar13 = 0.001f;
                    iVar3 = Mathf.FloorToInt(((iVar3) * (IGAGNHKLIIK)) * (0.001f));
                    iVar3 = Mathf.FloorToInt((iVar3) * (JAHGBLADNIJ));
                    iVar4 = Mathf.FloorToInt(10.0f);
                    iVar5 = this_02.Count;
                    iVar3 = Mathf.FloorToInt((iVar3) * ((0.01f) * (((iVar4) * (MCMPKOODPEA)) * (lVar7[iVar5 - 1]))));
                    fVar11 = iVar3;
                }
                iVar3 = Mathf.FloorToInt((fVar13) * (fVar11));
                iVar10 = 0;
                while (true)
                {
                    iVar4 = this_02.Count;
                    if ((iVar4) <= (iVar10))
                    {
                        break;
                    }
                    pBVar6 = this_02[iVar10];
                    OVar14 = iVar3;
                    pBVar6.ApplyDamage(ref JKAPBKMDFHI, OVar14, false, false, MGAIOOEAMNK);
                    iVar10 = (iVar10) + (1);
                }
            }
            iVar3 = this_03.Count;
            if ((0) < (iVar3))
            {
                iVar3 = this_02.Count;
                if ((iVar3) < (1))
                {
                    iVar3 = Mathf.FloorToInt(10.0f);
                    iVar3 = Mathf.FloorToInt(((iVar3) * (IGAGNHKLIIK)) * (0.001f));
                    iVar3 = Mathf.FloorToInt((iVar3) * (JAHGBLADNIJ));
                    iVar4 = this_03.Count;
                    fVar11 = (iVar3) * ((0.01f) * lVar7[iVar4 - 1]);
                }
                else
                {
                    iVar3 = Mathf.FloorToInt(10.0f);
                    iVar3 = Mathf.FloorToInt(((iVar3) * (IGAGNHKLIIK)) * (0.001f));
                    iVar3 = Mathf.FloorToInt((iVar3) * (JAHGBLADNIJ));
                    iVar4 = this_03.Count;
                    fVar11 = (iVar3) * ((0.01f) * (((100) - (MCMPKOODPEA)) * lVar7[iVar4 - 1] * (0.01f)));
                }
                iVar3 = Mathf.FloorToInt(fVar11);
                iVar3 = Mathf.Abs(iVar3);
                iVar10 = 0;
                while (true)
                {
                    iVar4 = this_03.Count;
                    if ((iVar4) <= (iVar10))
                    {
                        break;
                    }
                    pBVar6 = this_03[iVar10];
                    OVar14 = iVar3;
                    pBVar6.ApplyDamage(ref JKAPBKMDFHI, OVar14, false, false, MGAIOOEAMNK);
                    iVar10 = (iVar10) + (1);
                }
            }
        }
        return;
    }

    public void BossPhaseChangePawn(int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;
        BattlePawn this_00;
        BattlePawn this_01;
        string pSVar3;
        BattlePawnStatus this_02;
        BattlePawnStatus this_03;
        BattlePartyManager this_04;
        BattleParty this_05;
        GameInfo this_06;
        BattleCamera this_07;
        BattleRule this_08;
        Stage this_09;
        UI_Battle this_10;
        Vector2 FHMIJAOPFBK;
        Vector3 VVar8;
        StageStr GStack_158;
        int local_54;

        local_54 = LAGADCPBHJG;
        bVar1 = this.ODJKLGIGLEK.ContainsKey(LAGADCPBHJG);
        if (bVar1)
        {
            this_00 = this.ODJKLGIGLEK[LAGADCPBHJG];
            this_01 = this.NMLKKAGPBGP[LAGADCPBHJG];
            this.NMLKKAGPBGP[LAGADCPBHJG] = this_00;
            this_00.SetIsDoingBossPhaseChange(true);
            this_00.SetActive(true);
            this_00.SetShaderValueForMutation();
            this_01.SetActive(false);
            this_01.StopSpellEffectsForMutation();
            VVar8 = this_01.GetStandPosition();
            this_00.SetStandPosition(VVar8);
            VVar8 = this_01.GetCurrentPosition();
            this_00.SetCurrentPosition(VVar8);
            VVar8 = this_01.GetCurrentRotation();
            this_00.SetCurrentRotation(VVar8);
            FHMIJAOPFBK = this_01.GetStandTile();
            this_00.ChangeMyStandTile(FHMIJAOPFBK);
            this_02 = this_00.GetStatus();
            this_03 = this_01.GetStatus();
            iVar2 = this_03.GetHPValue_Current();
            this_02.SetHPValue_Current(iVar2);
            this_00.CopyMultiHPInfo(this_01);
            this_00.CopyAppliedSpell(this_01);
            this_00.OnBossPhaseChangePawn(this_01);
            this_00.GotoState_Default(GameDefine.EBATTLE_PAWN_STATE.APPEAR);
            this_00.PlayShader_Base();
            this_04 = BattlePartyManager.Instance;
            iVar2 = this_00.GetPartyUID();
            this_05 = this_04.GetPartyByUID(iVar2);
            iVar2 = this_00.GetUID();
            this_05.SetDidActionPawn(iVar2, false);
            this_06 = GameInfo.Instance;
            GStack_158 = this_06.CurrentStage;
            if ((GStack_158.mStage_type) == ESTAGE_TYPE.GUILD_WAR_BOSS)
            {
                this_07 = BattleCamera.Instance;
                this_07.TransformViewGuildBossPhaseChange();
            }
            this_08 = BattleRule.Instance;
            this_08.ResetByBossPhaseChange();
            this_09 = Stage.Instance;
            this_09.GuildbossPhasechangeShader();
            this_10 = UI_Battle.Instance;
            this_10.ShowGuildbossPhasechange();
            SoundHelper.Play("se_battle_warning02", 0.0f);
        }
        else
        {
            pSVar3 = Inlined.FUN_024e61d4(local_54);
            pSVar3 = string.Concat("Boss Phase Change Error: ", pSVar3);
            LogClass.DebugLogError(pSVar3, null);
        }
        return;
    }

    public void ChangeParty(int LAGADCPBHJG)
    {
        BattleParty ppBVar1;
        bool bVar2;
        int iVar3;
        EPARTY_TYPE FBKBDMKMEHE;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        BattlePawn this_00;
        BattleParty this_01;
        BattlePawn this_02;
        GameInfo this_03;
        UI_Battle pUVar5;
        BattleParty this_04;
        int IDMNGAEOCBB;
        DamageStr GStack_d0;

        this_00 = this.GetPawnByUID(LAGADCPBHJG, false);
        iVar3 = this_00.GetPartyUID();
        this_01 = this.GetPartyByUID(iVar3);
        FBKBDMKMEHE = this_00.GetPartyType();
        GVar4 = BattleUtility.IsFriendOrFoe(FBKBDMKMEHE, GameDefine.EPARTY_TYPE.USER);
        ppBVar1 = this.HJLFDPCPHNE;
        if (GVar4 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
        {
            ppBVar1 = this.PEHHOGGPEND;
        }
        this_04 = ppBVar1;
        this_01.RemoveMember(LAGADCPBHJG, false);
        bVar2 = this_00.IsAppliedSpell(GameDefine.ESPELL_TYPE.SHARE_DAMAGE, false);
        if (bVar2)
        {
            iVar3 = this_04.GetMemberCount(false, false);
            if ((0) < (iVar3))
            {
                IDMNGAEOCBB = 0;
                do
                {
                    this_02 = this_04.GetMemberByIndex(IDMNGAEOCBB, false, false);
                    bVar2 = this_02.IsAppliedSpell(GameDefine.ESPELL_TYPE.SHARE_DAMAGE, false);
                    if (bVar2)
                    {
                        this_00.RemoveAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.SHARE_DAMAGE, 1, false);
                        break;
                    }
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                } while ((IDMNGAEOCBB) < (iVar3));
            }
        }
        this_04.AddMember(LAGADCPBHJG, false);
        this_00.ChangeParty(this_04);
        this_03 = GameInfo.Instance;
        bVar2 = this_03.IsAutoBattle;
        if (bVar2)
        {
            pUVar5 = UI_Battle.Instance;
            pUVar5.ShowPortraits(true);
        }
        pUVar5 = UI_Battle.Instance;
        DamageStr auStack_88 = new();
        if ((pUVar5) != (null))
        {
            GStack_d0 = auStack_88;
            pUVar5.SetHP(this_00, false, GStack_d0, false);
            return;
        }
    }

    public List<int> GetCurrentRoundFoeAllPawnUIDList(EPARTY_TYPE ALPCFOBOJJK, bool ABIOPGBEPPF)
    {
        EPARTY_TYPE bVar1;
        bool bVar2;
        GameDefine.EFRIEND_FOE_TYPE GVar3;
        int iVar4;
        GameDefine.ESTAGE_TYPE GVar5;
        List<int> this_00;
        Stage this_01;
        List<int> this_02;
        BattleParty this_03;
        BattlePawn pBVar6;
        GameInfo this_04;
        int iVar8;
        int IDMNGAEOCBB;

        this_00 = new();
        bVar1 = this.HJLFDPCPHNE.LOHAAKJEKDK;
        GVar3 = BattleUtility.IsFriendOrFoe(ALPCFOBOJJK, bVar1);
        if (GVar3 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
        {
            iVar8 = 0;
            while (true)
            {
                iVar4 = this.HJLFDPCPHNE.GetMemberCount(ABIOPGBEPPF, false);
                if ((iVar4) <= (iVar8))
                {
                    break;
                }
                pBVar6 = this.HJLFDPCPHNE.GetMemberByIndex(iVar8, ABIOPGBEPPF, false);
                iVar4 = pBVar6.GetUID();
                this_00.Add(iVar4);
                iVar8 = (iVar8) + (1);
            }
        }
        this_01 = Stage.Instance;
        iVar4 = this_01.CurrentRoundIndex;
        this_02 = this.GetPartyUIDListByRound(iVar4);
        iVar8 = 0;
        do
        {
            iVar4 = this_02.Count;
            if ((iVar4) <= (iVar8))
            {
                this_04 = GameInfo.Instance;
                GVar5 = this_04.GetStageType();
                if (GVar5 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    this_00.Sort();
                }
                return this_00;
            }
            iVar4 = this_02[iVar8];
            this_03 = this.GetPartyByUID(iVar4);
            bVar1 = this_03.LOHAAKJEKDK;
            GVar3 = BattleUtility.IsFriendOrFoe(ALPCFOBOJJK, bVar1);
            if (GVar3 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                IDMNGAEOCBB = 0;
                while (true)
                {
                    iVar4 = this_03.GetMemberCount(ABIOPGBEPPF, false);
                    if ((iVar4) <= (IDMNGAEOCBB))
                    {
                        break;
                    }
                    pBVar6 = this_03.GetMemberByIndex(IDMNGAEOCBB, ABIOPGBEPPF, false);
                    bVar2 = pBVar6.IsSummonPawn();
                    if (bVar2)
                    {
                        bVar2 = pBVar6.IsSummonPawn();
                        if (bVar2)
                        {
                            bVar2 = pBVar6.IsSummoned();
                            if (bVar2)
                            {
                                iVar4 = pBVar6.GetUID();
                                bVar2 = this_00.Contains(iVar4);
                                if (!(bVar2))
                                {
                                    iVar4 = pBVar6.GetUID();
                                    this_00.Add(iVar4);
                                }
                            }
                        }
                    }
                    else
                    {
                        iVar4 = pBVar6.GetUID();
                        bVar2 = this_00.Contains(iVar4);
                        if (!(bVar2))
                        {
                            iVar4 = pBVar6.GetUID();
                            this_00.Add(iVar4);
                        }
                    }
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                }
            }
            iVar8 = (iVar8) + (1);
        } while (true);
    }

    public void Mutation(int LAGADCPBHJG, bool KDODIOJICAM)
    {
        bool bVar1;
        int FGGGBHAEMIN;
        int HBKHBJLHJLE;
        ECHAR_ATTACK_RANGE_TYPE LNAPBGEPDBP;
        ECHAR_ATTACK_RANGE_TYPE GOIMJOHMBKC;
        TableManager this_00;
        Dictionary<int, BattlePawn> this_01;
        BattlePawn this_02;
        BattlePawn this_03;
        BattleRule this_04;
        Vector2 FHMIJAOPFBK;
        Vector3 VVar6;
        GameTableDataStr GVar7;

        bVar1 = this.CEEDLJABCOK.ContainsKey(LAGADCPBHJG);
        if (!(bVar1))
        {
            this_00 = TableManager.Instance;
            GVar7 = this_00.GetGameInfo(0x927c8, 0);
            this_01 = this.PHBAHNDBBNJ[GVar7.mValue01];
            this_02 = this_01[LAGADCPBHJG];
            this_03 = this.NMLKKAGPBGP[LAGADCPBHJG];
            this.CEEDLJABCOK.Add(LAGADCPBHJG, this_03);
            this_02.ResetChangeParty();
            this.NMLKKAGPBGP[LAGADCPBHJG] = this_02;
            this_02.SetActive(true);
            this_02.SetShaderValueForMutation();
            this_03.SetActive(false);
            this_03.StopSpellEffectsForMutation();
            VVar6 = this_03.GetStandPosition();
            this_02.SetStandPosition(VVar6);
            VVar6 = this_03.GetCurrentPosition();
            this_02.SetCurrentPosition(VVar6);
            VVar6 = this_03.GetCurrentRotation();
            this_02.SetCurrentRotation(VVar6);
            FHMIJAOPFBK = this_03.GetStandTile();
            this_02.ChangeMyStandTile(FHMIJAOPFBK);
            FGGGBHAEMIN = this_03.GetAttackRangeTableID();
            HBKHBJLHJLE = this_03.GetAttackRangeTableID_Origin();
            this_02.SetAttackRangeTableID(FGGGBHAEMIN, HBKHBJLHJLE);
            LNAPBGEPDBP = this_03.GetAttackRangeTypeEnum();
            GOIMJOHMBKC = this_03.GetAttackRangeTypeEnum_Origin();
            this_02.SetAttackRangeTypeEnum(LNAPBGEPDBP, GOIMJOHMBKC);
            this_02.CopyPawnStatForMutation(this_03, true);
            this_02.PlaySpellEffectsForMutation();
            this_02.ReleaseNotActionState();
        }
        this_04 = BattleRule.Instance;
        this_04.NotifyActiveSkillDamageTargetActionEnd(LAGADCPBHJG);
        return;
    }

    public void SummonGimmickTower(int GAOMHIDIAED, Vector2 ODLFELLHJPK)
    {
        int iVar1;
        List<List<BattlePawnSpellStr>> this_00;
        bool bVar2;
        int iVar3;
        int iVar4;
        EPARTY_TYPE GVar5;
        GameDefine.EFRIEND_FOE_TYPE GVar6;
        int iVar7;
        BattlePawn this_01;
        BattlePawn this_02;
        object[] args;
        string pSVar10;
        BattleParty pBVar12;
        BattlePawnStatus pBVar13;
        List<BattlePawnSpellStr> pLVar14;
        BattlePawnStatus pBVar15;
        BattleRule pBVar16;
        UI_Battle pUVar17;
        Dictionary<int, BattleParty> this_03;
        int IDMNGAEOCBB;
        int JAJNOPCBFDC;
        int index;
        int index_00;
        Vector2 VVar20;
        DamageStr GStack_1a8;
        DamageStr GStack_160;
        BattlePawnSkillStr local_118;
        BattlePawnSpellStr local_118_spell;

        this_01 = this.GetPawnByUID(GAOMHIDIAED, false);
        iVar3 = this_01.GetSummonGimmickUID();
        if ((iVar3) < (1))
        {
            args = new object[4];
            args[0] = "Summoned gimmick UID was 0 in SummonGimmickTower : ";
            if ((this_01) != (null))
            {
                pSVar10 = this_01.name;
                args[1] = pSVar10;
                args[2] = ",";
                if ((this_01) != (null))
                {
                    VVar20 = this_01.GetStandTile();
                    if ((3) < (args.Length))
                    {
                        args[3] = VVar20.ToString();
                        pSVar10 = string.Concat(args);
                        LogClass.DebugLogWarning(pSVar10, null);
                        return;
                    }
                }
            }
        }
        this_02 = this.GetPawnByUID(iVar3, false);
        this_02.SetSummonGimmickTowerInfo();
        this_02.ResetAnimationState();
        iVar4 = this_02.GetPartyUID();
        pBVar12 = this.GetPartyByUID(iVar4);
        GVar5 = this_01.GetPartyType();
        GVar6 = BattleUtility.IsFriendOrFoe(GVar5, GameDefine.EPARTY_TYPE.USER);
        var uVar19 = EPARTY_TYPE.USER_FRIEND;
        if (GVar6 != (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
        {
            uVar19 = EPARTY_TYPE.ENEMY_FRIEND;
        }
        pBVar12.LOHAAKJEKDK = uVar19;
        bVar2 = this_02.IsSummoned();
        if (bVar2)
        {
            this_02.RemoveSpellAll(false, GameDefine.ESPELL_TYPE.NONE);
            pBVar13 = this_02.GetStatus();
            pBVar15 = this_02.GetStatus();
            iVar3 = pBVar15.GetHPValue_Origin();
            pBVar13.SetHPValue_Current(iVar3);
            pBVar16 = BattleRule.Instance;
            iVar3 = this_02.GetPartyUID();
            pBVar16.RemoveTurnParty(iVar3);
            pBVar16 = BattleRule.Instance;
            if ((this_02) != (null))
            {
                iVar3 = this_02.GetPartyUID();
                pBVar16.AddTurnParty(iVar3);
                pUVar17 = UI_Battle.Instance;
                if ((pUVar17) != (null))
                {
                    GStack_1a8 = new();
                    pUVar17.SetHP(this_02, false, GStack_1a8, false);
                    if ((this_02) != (null))
                    {
                        this_02.GotoState_StartBeSummoned(ODLFELLHJPK);
                        return;
                    }
                }
            }
            return;
        }
        iVar4 = this_01.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((iVar4) < (1))
        {
            JAJNOPCBFDC = 0x28;
        }
        else
        {
            IDMNGAEOCBB = 0;
            JAJNOPCBFDC = 0x28;
            do
            {
                local_118 = this_01.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                this_00 = local_118.mSpellList;
                iVar1 = local_118.mTotalHitValue;
                if ((0) < (local_118.mTotalHitValue))
                {
                    index = 0;
                    do
                    {
                        index_00 = 0;
                        while (true)
                        {
                            pLVar14 = this_00[index];
                            iVar7 = pLVar14.Count;
                            if ((iVar7) <= (index_00))
                            {
                                break;
                            }
                            pLVar14 = this_00[index];
                            local_118_spell = pLVar14[index_00];
                            if ((local_118_spell.mTypeEnum) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER)
                            {
                                pLVar14 = this_00[index];
                                local_118_spell = pLVar14[index_00];
                                JAJNOPCBFDC = local_118_spell.mChangeValue02;
                            }
                            else
                            {
                                pLVar14 = this_00[index];
                                local_118_spell = pLVar14[index_00];
                                if ((local_118_spell.mTypeEnum) == ESPELL_TYPE.SUMMON_GIMMICK_TOWER_MAX_5)
                                {
                                    pLVar14 = this_00[index];
                                    local_118_spell = pLVar14[index_00];
                                    JAJNOPCBFDC = local_118_spell.mChangeValue02;
                                }
                            }
                            index_00 = (index_00) + (1);
                        }
                        index = (index) + (1);
                    } while ((index) != (iVar1));
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) != (iVar4));
        }
        this_02.CopyStatusByRate(this_01, JAJNOPCBFDC, true);
        pBVar13 = this_02.GetStatus();
        pBVar15 = this_02.GetStatus();
        iVar4 = pBVar15.GetHPValue_Origin();
        pBVar13.SetHPValue_Current(iVar4);
        iVar4 = this_02.GetPartyUID();
        pBVar12 = this.GetPartyByUID(iVar4);
        GVar5 = this_01.GetPartyType();
        GVar6 = BattleUtility.IsFriendOrFoe(GVar5, GameDefine.EPARTY_TYPE.USER);
        if (GVar6 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
        {
            bVar2 = this.APIHALDILAG.ContainsKey(pBVar12.FAAMEPPGLAJ);
            if (!(bVar2))
            {
                this_03 = this.APIHALDILAG;
                this_03.Add(pBVar12.FAAMEPPGLAJ, pBVar12);
                pBVar16 = BattleRule.Instance;
                pBVar16.AddTurnParty(pBVar12.FAAMEPPGLAJ);
            }
        }
        else if (GVar6 == GameDefine.EFRIEND_FOE_TYPE.FOE)
        {
            bVar2 = this.DIHDFGPMGMG.ContainsKey(pBVar12.FAAMEPPGLAJ);
            if (!(bVar2))
            {
                this_03 = this.DIHDFGPMGMG;
                this_03.Add(pBVar12.FAAMEPPGLAJ, pBVar12);
                pBVar16 = BattleRule.Instance;
                pBVar16.AddTurnParty(pBVar12.FAAMEPPGLAJ);
            }
        }
        pBVar16 = BattleRule.Instance;
        pBVar16.AddSummonGimmickTower(iVar3);
        iVar3 = this_02.GetPartyUID();
        pBVar12 = this.GetPartyByUID(iVar3);
        pBVar12.JPJEGFMPCKA = true;
        this_02.SetActive(true);
        pUVar17 = UI_Battle.Instance;
        GStack_160 = new();
        pUVar17.SetHP(this_02, true, GStack_160, false);
        pBVar16 = BattleRule.Instance;
        iVar3 = this_02.GetPartyUID();
        pBVar16.RemoveTurnParty(iVar3);
        pBVar16 = BattleRule.Instance;
        if ((this_02) != (null))
        {
            iVar3 = this_02.GetPartyUID();
            pBVar16.AddTurnParty(iVar3);
            pUVar17 = UI_Battle.Instance;
            if ((pUVar17) != (null))
            {
                GStack_1a8 = new();
                pUVar17.SetHP(this_02, false, GStack_1a8, false);
                if ((this_02) != (null))
                {
                    this_02.GotoState_StartBeSummoned(ODLFELLHJPK);
                    return;
                }
            }
        }
    }

    public void ShowCriticalScreenEffect()
    {
        ScreenFlashManager this_00;

        this_00 = ScreenFlashManager.Instance;
        this_00.PlayScreenFlash(ref this.PPACKEFFNNK);
        return;
    }

    public void TryLastEnemyDieEffect(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        int iVar3;
        ECHARACTER_TYPE GVar4;
        TableManager this_00;
        GameInfo this_01;
        Stage this_02;
        IEnumerator routine;
        StageStr GStack_258;
        RoundTableStr GStack_160;
        StageStr GStack_138;

        GVar2 = IGBLBAECHJP.GetPartyType();
        if (GVar2 == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            this_00 = TableManager.Instance;
            this_01 = GameInfo.Instance;
            GStack_138 = this_01.CurrentStage;
            this_02 = Stage.Instance;
            iVar3 = this_02.CurrentRoundIndex;
            GStack_258 = GStack_138;
            GStack_160 = this_00.GetRoundTable(GStack_258, iVar3);
            if (((GStack_160.mEndEffect) != (false)) && ((this.LFOOHHLPLNH) == (false)))
            {
                iVar3 = this.PEHHOGGPEND.GetMemberCount(false, true);
                if ((iVar3) != (0))
                {
                    bVar1 = IGBLBAECHJP.IsDead();
                    if (!(bVar1))
                    {
                        return;
                    }
                    GVar4 = IGBLBAECHJP.GetCharacterTypeEnum();
                    if (GVar4 != (GameDefine.ECHARACTER_TYPE.BOSS))
                    {
                        return;
                    }
                }
                routine = this.CoroutineLastEnemyDieEffect(IGBLBAECHJP);
                this.StartCoroutine(routine);
            }
        }
        return;
    }

    public IEnumerator CoroutineLastEnemyDieEffect(BattlePawn battlePawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar2;
        int OHGHCLFLPMO;
        BattlePartyManager this_00;
        BattlePawn pBVar3;
        ScreenFlashManager pSVar4;
        WaitForSeconds this_01;
        ScreenDirectionManager pSVar5;
        TimeController pTVar6;
        BattlePawn LBGLNKLKCMK;
        BattleCamera pAVar7;
        List<int> BONIGDDLPGB;
        EffectData pEVar8;
        string ENJMEJBJNEL;
        BattlePartyManager pBVar9;
        float fVar10 = 0;
        float fVar11;
        float fVar12;
        Vector3 KPJMPKCIFPB;

        float JFHCELCHEJE = 0;
        float FMCDCCBAHAN = 0;
        float ANEHPCHFEMF = 0;

        while (true)
        {
            if ((3) < (DKPPOLODFOJ))
            {
                yield break;
            }
            pBVar9 = this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    pBVar9.LFOOHHLPLNH = true;
                    this_00 = BattlePartyManager.Instance;
                    pBVar3 = this_00.GetPawnByUID(battlePawn.HGFMODNPJIB.mDamageSkillAttackerUID, false);
                    bVar2 = pBVar3 == null;
                    if (bVar2)
                    {
                        pSVar5 = ScreenDirectionManager.Instance;
                        OHGHCLFLPMO = battlePawn.GetUID();
                        BONIGDDLPGB = null;
                    }
                    else
                    {
                        pSVar5 = ScreenDirectionManager.Instance;
                        OHGHCLFLPMO = pBVar3.GetUID();
                        BONIGDDLPGB = pBVar3.NNAHCJADDMG.mDamagedTargetUIDList;
                    }
                    pSVar5.StartScreenDirection(OHGHCLFLPMO, BONIGDDLPGB, BONIGDDLPGB, GameDefine.ESCREEN_DIRECTION_TYPE.HIDE);
                    pEVar8 = pBVar9.ENCODMADMHK;
                    bVar2 = pEVar8 != null;
                    if (bVar2)
                    {
                        pEVar8 = pBVar9.ENCODMADMHK;
                        ENJMEJBJNEL = String.Empty;
                        KPJMPKCIFPB = Vector3.zero;
                        pBVar3 = battlePawn.GetBattlePawnReference();
                        LBGLNKLKCMK = battlePawn.GetBattlePawnReference();
                        pEVar8.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, pBVar3, LBGLNKLKCMK, 1.0f, Vector3.zero, false, null);
                    }
                    JFHCELCHEJE = 0.03f;
                    pAVar7 = BattleCamera.Instance;
                    FMCDCCBAHAN = pAVar7.mLastKillInterpolationTime;
                    pTVar6 = TimeController.Instance;
                    pTVar6.NotifyGameStop(true, JFHCELCHEJE);
                    pSVar4 = ScreenFlashManager.Instance;
                    if ((pSVar4) != (null))
                    {
                        pSVar4.StopScreenFlash();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    break;
                case 1:
                    DKPPOLODFOJ = -(1);
                    pSVar4 = ScreenFlashManager.Instance;
                    if ((pSVar4) != (null))
                    {
                        pSVar4.StopScreenFlash();
                        fVar10 = Time.timeScale;
                        this_01 = new((fVar10) * (1.5f));
                        HNDLHAEMIJF = this_01;
                        DKPPOLODFOJ = 2;
                        yield return HNDLHAEMIJF; continue;
                    }
                    break;
                case 2:
                    DKPPOLODFOJ = -(1);
                    pSVar5 = ScreenDirectionManager.Instance;
                    pSVar5.EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE.HIDE);
                    ANEHPCHFEMF = 0.0f;
                    fVar10 = 0.0f;
                    break;
                case 3:
                    fVar10 = ANEHPCHFEMF;
                    DKPPOLODFOJ = -(1);
                    break;
            }
            if ((fVar10) < (FMCDCCBAHAN))
            {
                fVar10 = Time.timeScale;
                fVar10 = Mathf.Max(0.000001f, fVar10);
                fVar12 = ANEHPCHFEMF;
                fVar11 = Time.deltaTime;
                fVar12 = (fVar12) + ((fVar11) / (fVar10));
                ANEHPCHFEMF = fVar12;
                fVar10 = Mathf.Lerp(JFHCELCHEJE, 1.0f, (fVar12) / (FMCDCCBAHAN));
                pTVar6 = TimeController.Instance;
                bVar2 = true;
                pTVar6.NotifyGameStop(true, fVar10);
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 3;
            }
            else
            {
                pTVar6 = TimeController.Instance;
                pTVar6.NotifyGameStop(false, 0.0f);
                bVar2 = false;
                pBVar9.LFOOHHLPLNH = false;
            }
            if (bVar2)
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

    public void PlayChangeApProjectile(bool EDKAPBPKMJD, Vector3 PLPLNBMLGPF, Action DJGAFAIEFOB)
    {
        bool EDKAPBPKMJD_00;
        Projectile this_00;

        if (EDKAPBPKMJD)
        {
            this_00 = this.EFFEBKHGIAE;
            EDKAPBPKMJD_00 = true;
        }
        else
        {
            this_00 = this.NCFNGGLHKAD;
            EDKAPBPKMJD_00 = false;
        }
        this_00.PlayChangeApEffect(EDKAPBPKMJD_00, PLPLNBMLGPF, DJGAFAIEFOB);
        return;
    }

    public void NotifyStartBigBossPhaseUI()
    {
        UI_Battle this_00;

        this_00 = UI_Battle.Instance;
        this_00.ShowBigBossPhase(this.NotifyEndBigBossPhaseFromUI);
        return;
    }

    public void NotifyEndBigBossPhaseFromUI()
    {
        return;
    }

    public void NotifyMoveDecideEnd(BattleParty NPOJGFKGIFE, int GAOMHIDIAED, Vector2 ADHOAFACOOF)
    {
        int iVar1;
        bool bVar3;
        GameDefine.ESTAGE_TYPE GVar4;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar5;
        BattlePawn this_00;
        GameInfo this_01;
        RealTimePvPManager pRVar6;
        TCPRealTimePVPData_ProtoNotifyMoveDecideEnd this_02;
        TCPRealTimePVPData_NotifyMoveDecideEnd this_02_1;
        RealTimePvPManager.ETCP_SERVER_TYPE EODEHPPLFGM;

        this_00 = this.GetPawnByUID(GAOMHIDIAED, false);
        bVar3 = this_00 == null;
        if (!(bVar3))
        {
            bVar3 = this_00.IsFixedMoveType();
            if (!(bVar3))
            {
                bVar3 = this.IsEnoughActionPoint(NPOJGFKGIFE, GAOMHIDIAED, false, -(1), false);
                if (bVar3)
                {
                    this_01 = GameInfo.Instance;
                    GVar4 = this_01.GetStageType();
                    if ((GVar4 != ESTAGE_TYPE.REALTIME_PVP_STAGE))
                    {
                        this.Inner_NotifyMoveDecideEnd(NPOJGFKGIFE, GAOMHIDIAED, ADHOAFACOOF);
                        return;
                    }
                    pRVar6 = RealTimePvPManager.Instance;
                    RVar5 = pRVar6.GetRealTimePvpState();
                    if ((RVar5) == (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
                    {
                        bVar3 = EditorGameOption.ProtoBufRealTimePvp;
                        if (bVar3)
                        {
                            pRVar6 = RealTimePvPManager.Instance;
                            iVar1 = NPOJGFKGIFE.FAAMEPPGLAJ;
                            this_02 = new(iVar1, GAOMHIDIAED, ADHOAFACOOF);
                            EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.MATCHING;
                            pRVar6.Send(EODEHPPLFGM, this_02);
                        }
                        else
                        {
                            pRVar6 = RealTimePvPManager.Instance;
                            iVar1 = NPOJGFKGIFE.FAAMEPPGLAJ;
                            this_02_1 = new(iVar1, GAOMHIDIAED, ADHOAFACOOF);
                            EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.BATTLE;
                            pRVar6.Send(EODEHPPLFGM, this_02_1);
                        }
                        pRVar6 = RealTimePvPManager.Instance;
                        pRVar6.ShowArenaBlock();
                        return;
                    }
                }
            }
        }
        return;
    }

    public bool SelectSkill(BattleParty NPOJGFKGIFE, int LAGADCPBHJG, int CGJMPPHBDIJ, bool HNNIELBALEA, bool PFAHNFGLOCO, bool LKAKPABGANC)
    {
        bool bVar1;

        if (!(PFAHNFGLOCO))
        {
            bVar1 = this.IsEnoughActionPoint(NPOJGFKGIFE, LAGADCPBHJG, true, CGJMPPHBDIJ, HNNIELBALEA);
            if (!(bVar1))
            {
                return false;
            }
        }
        this.ResetTargetMark();
        this.HideAllAttackGuide(0);
        if ((NPOJGFKGIFE) != (null))
        {
            NPOJGFKGIFE.SetSelectButtonControlType(GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.SKILL);
            NPOJGFKGIFE.CheckAllCoopInfo(LAGADCPBHJG, CGJMPPHBDIJ);
            NPOJGFKGIFE.SelectSkill(LAGADCPBHJG, CGJMPPHBDIJ, LKAKPABGANC);
            return true;
        }
        return false;
    }

    public void Inner_NotifyMoveDecideEnd(BattleParty NPOJGFKGIFE, int GAOMHIDIAED, Vector2 ADHOAFACOOF)
    {
        int BFPEBJEGJGM;
        bool bVar1;
        ReplayManager this_00;
        TCPRealTimePVPData_NotifyMoveDecideEnd this_01;
        Stage pSVar2;
        GameInfo this_02;
        UI_Battle pUVar3;
        BattleRule this_03;
        BattlePawn IGBLBAECHJP;
        BattleChartManager this_04;

        this_00 = ReplayManager.Instance;
        BFPEBJEGJGM = NPOJGFKGIFE.FAAMEPPGLAJ;
        this_01 = new(BFPEBJEGJGM, GAOMHIDIAED, ADHOAFACOOF);
        this_00.AddReplayBuffer(this_01);
        Flag.IsReturnMyTurnInBattle = false;
        pSVar2 = Stage.Instance;
        pSVar2.HideAttackRange(false);
        this_02 = GameInfo.Instance;
        bVar1 = this_02.IsAutoBattle;
        if (!(bVar1))
        {
            pUVar3 = UI_Battle.Instance;
            pUVar3.OffEnemyInfo();
            pUVar3 = UI_Battle.Instance;
            pUVar3.OffPlayerInfo();
        }
        this.PKGNIGMOKFK = GAOMHIDIAED;
        this.HideAllAttackGuide(0);
        this.HideAllShareDamageLine();
        this.ResetTargetMark();
        pSVar2 = Stage.Instance;
        pSVar2.HideAttackRange(true);
        NPOJGFKGIFE.SetDidActionPawn(GAOMHIDIAED, false);
        NPOJGFKGIFE.HMJJCCNAMAO = true;
        this_03 = BattleRule.Instance;
        this_03.NotifyMoveDecideEnd(GAOMHIDIAED, ADHOAFACOOF);
        pUVar3 = UI_Battle.Instance;
        pUVar3.ShowCharInfo(0);
        IGBLBAECHJP = this.GetPawnByUID(GAOMHIDIAED, false);
        NPOJGFKGIFE.MinusActionPoint(1, IGBLBAECHJP);
        NPOJGFKGIFE.HideAllSelectMark();
        NPOJGFKGIFE.HideSelectableMark();
        NPOJGFKGIFE.PlayDestinationEffect(ADHOAFACOOF);
        pSVar2 = Stage.Instance;
        pSVar2.HideAttackRange(false);
        this_04 = BattleChartManager.Instance;
        this_04.NotifyUseMove(GAOMHIDIAED);
        IGBLBAECHJP.SetDidMoveForMultiActionModeInCurrentTurn(true, false);
        return;
    }

    public void ShowAttackGuide(BattlePawn FMDACMJKPGK, List<BattlePawn> LFKJKPMBOLJ, BattlePawn LADICFBOOEI)
    {
        int uVar1;
        int uVar2;
        Color LALMJJDDKLF;
        bool bVar3;
        int iVar4;
        BattlePawn pBVar6;
        BattleParty this_00;
        Pawn this_01;
        int iVar8;
        Color[] pCVar9;

        pCVar9 = this.EFHCHNDHINL;
        uVar1 = pCVar9.Length;
        iVar8 = 0;
        if ((uVar1) != (0))
        {
            iVar8 = (this.PBDNAGIAENM) / (uVar1);
        }
        uVar2 = (this.PBDNAGIAENM) - ((iVar8) * (uVar1));
        LALMJJDDKLF = pCVar9[uVar2];
        this.InnerShowAttackGuide(FMDACMJKPGK, LADICFBOOEI, pCVar9[uVar2]);
        pBVar6 = LFKJKPMBOLJ[0];
        iVar4 = pBVar6.GetPartyUID();
        this_00 = this.GetPartyByUID(iVar4);
        iVar8 = 0;
        do
        {
            iVar4 = LFKJKPMBOLJ.Count;
            if ((iVar4) <= (iVar8))
            {
                this.PBDNAGIAENM = (this.PBDNAGIAENM) + (1);
                return;
            }
            pBVar6 = LFKJKPMBOLJ[iVar8];
            this.InnerShowAttackGuide(pBVar6, LADICFBOOEI, LALMJJDDKLF);
            this_01 = LFKJKPMBOLJ[iVar8];
            iVar4 = this_01.GetUID();
            bVar3 = this_00.IsContains_DidActionPawnUIDList(iVar4);
            pBVar6 = LFKJKPMBOLJ[iVar8];
            if (bVar3)
            {
                pBVar6.SetVisibleEffect_Selectable(true);
            }
            else
            {
                bVar3 = pBVar6.GetPlayingEffect_Selectable();
                if (!(bVar3))
                {
                    pBVar6 = LFKJKPMBOLJ[iVar8];
                    pBVar6.SetVisibleEffect_Selectable(true);
                    iVar8 = (iVar8) + (1);
                    continue;
                }
            }
            iVar8 = (iVar8) + (1);
        } while (true);
    }

    public void InnerShowAttackGuide(BattlePawn FMDACMJKPGK, BattlePawn LADICFBOOEI, Color LALMJJDDKLF)
    {
        Transform pTVar2;
        Material this_00;
        GameObject[] pGVar3;
        GameObject this_01;
        SkinnedMeshRenderer[] pSVar4;
        Transform[] pTVar5;
        Transform this_02;
        Vector3 VVar9;
        Vector3 VVar10;
        Vector3 other;
        Vector3 b;
        Vector3 local_80;

        VVar9 = FMDACMJKPGK.GetCurrentPosition();
        VVar10 = FMDACMJKPGK.GetAttackGuideOffset();
        VVar9 = VVar9 + VVar10;
        other.y = VVar9.y;
        VVar10 = LADICFBOOEI.GetCurrentPosition();
        other.z = VVar10.z;
        other.x = VVar10.x;
        b = LADICFBOOEI.GetAttackGuideOffset();
        VVar10 = VVar10 + b;
        pGVar3 = this.AJCLNMOAAIC;
        pTVar5 = this.GJNHPNODNAN;
        this_01 = pGVar3[this.JHKLKHGHPKE];
        this_02 = pTVar5[this.JHKLKHGHPKE];
        pTVar2 = this_01.transform;
        pTVar2.position = VVar9;
        pTVar2 = this_01.transform;
        local_80 = new(other.x, other.y, other.z);
        VVar9 = local_80;
        pTVar2.LookAt(VVar9);
        this_02.position = VVar10;
        UtilityClass.SetActiveSafe(this_01, true);
        pSVar4 = this.AOHAPNMEEDF;
        this_00 = pSVar4[this.JHKLKHGHPKE].material;
        this_00.SetColor("_TintColor", LALMJJDDKLF);
        this.JHKLKHGHPKE = (this.JHKLKHGHPKE) + (1);
        return;
    }

    public bool GetIsInputOffForTutorial()
    {
        return this.KEFHOFMDMMP;
    }

    public BattlePawn GetTouchPawn(Vector2 NINMANPMGGK)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        BattlePawn pBVar6;
        List<Vector2> pLVar7;
        List<Vector2> pLVar8;
        Stage this_00;
        BattleParty pBVar9;
        List<int> pLVar10;
        int iVar11;
        int iVar12;
        Vector2 VVar13;
        Vector2 VVar14;
        int local_9c;

        iVar2 = this.HJLFDPCPHNE.GetMemberCount(false, true);
        if ((0) < (iVar2))
        {
            iVar11 = 0;
            do
            {
                pBVar6 = this.HJLFDPCPHNE.GetMemberByIndex(iVar11, false, true);
                VVar13 = pBVar6.GetStandTile();
                pLVar7 = new();
                pLVar7.Add(VVar13);
                pLVar8 = new();
                pLVar8 = pBVar6.GetShape();
                iVar12 = 0;
                while (true)
                {
                    iVar3 = pLVar8.Count;
                    if ((iVar3) <= (iVar12))
                    {
                        break;
                    }
                    VVar14 = pLVar8[iVar12];
                    VVar14 = VVar13 + VVar14;
                    bVar1 = pLVar7.Contains(VVar14, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        pLVar7.Add(VVar14);
                    }
                    iVar12 = (iVar12) + (1);
                }
                iVar12 = 0;
                while (true)
                {
                    iVar3 = pLVar7.Count;
                    if ((iVar3) <= (iVar12))
                    {
                        break;
                    }
                    VVar13 = pLVar7[iVar12];
                    bVar1 = BattleUtility.GetIsEqualTile(VVar13, NINMANPMGGK);
                    iVar12 = (iVar12) + (1);
                    if (bVar1)
                    {
                        return pBVar6;
                    }
                }
                iVar11 = (iVar11) + (1);
            } while ((iVar11) < (iVar2));
        }
        this_00 = Stage.Instance;
        iVar2 = this_00.CurrentRoundIndex;
        iVar11 = 0;
        do
        {
            pLVar10 = this.JOLJKDCDGGA[iVar2];
            iVar3 = pLVar10.Count;
            if ((iVar3) <= (iVar11))
            {
                return null;
            }
            pLVar10 = this.JOLJKDCDGGA[iVar2];
            iVar3 = pLVar10[iVar11];
            pBVar9 = this.LAIMNCMCEOJ[iVar3];
            iVar4 = pBVar9.GetMemberCount(false, true);
            if ((0) < (iVar4))
            {
                local_9c = 0;
                do
                {
                    pBVar9 = this.LAIMNCMCEOJ[iVar3];
                    pBVar6 = pBVar9.GetMemberByIndex(local_9c, false, true);
                    VVar13 = pBVar6.GetStandTile();
                    pLVar7 = new();
                    pLVar7.Add(VVar13);
                    pLVar8 = new();
                    pLVar8 = pBVar6.GetShape();
                    iVar12 = 0;
                    while (true)
                    {
                        iVar5 = pLVar8.Count;
                        if ((iVar5) <= (iVar12))
                        {
                            break;
                        }
                        VVar14 = pLVar8[iVar12];
                        VVar14 = VVar13 + VVar14;
                        bVar1 = pLVar7.Contains(VVar14, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            pLVar7.Add(VVar14);
                        }
                        iVar12 = (iVar12) + (1);
                    }
                    iVar12 = 0;
                    while (true)
                    {
                        iVar5 = pLVar7.Count;
                        if ((iVar5) <= (iVar12))
                        {
                            break;
                        }
                        VVar13 = pLVar7[iVar12];
                        bVar1 = BattleUtility.GetIsEqualTile(VVar13, NINMANPMGGK);
                        iVar12 = (iVar12) + (1);
                        if (bVar1)
                        {
                            return pBVar6;
                        }
                    }
                    local_9c = (local_9c) + (1);
                } while ((local_9c) < (iVar4));
            }
            iVar11 = (iVar11) + (1);
        } while (true);
    }

    public void SetEnemyTotalAttackRangeTile()
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        EPARTY_TYPE GVar3;
        GameDefine.EDIRECTION KDKICOPMFKN;
        int iVar4;
        List<BattlePawn> this_00;
        BattlePawn this_01;
        List<Vector2> this_02;
        int index;
        int index_00;
        List<Vector2> pLVar5;
        Vector2 VVar6;
        BattlePawnSkillStr GStack_118;

        this_00 = this.GetCurrentRoundAllPawnList(false);
        index = 0;
        do
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (index))
            {
                return;
            }
            this_01 = this_00[index];
            iVar4 = this_01.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            if ((0) < (iVar4))
            {
                GVar2 = this_01.GetCharacterTypeEnum();
                if (GVar2 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                {
                    iVar4 = this_01.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                    if ((iVar4) < (1))
                    {
                        goto LAB_01a0fba8;
                    }
                }
                GVar3 = this_01.GetPartyType();
                if (GVar3 != (GameDefine.EPARTY_TYPE.USER))
                {
                    GVar3 = this_01.GetPartyType();
                    if (GVar3 != (GameDefine.EPARTY_TYPE.USER_FRIEND))
                    {
                        GVar3 = this_01.GetPartyType();
                        if (GVar3 != (GameDefine.EPARTY_TYPE.NEUTRAL))
                        {
                            bVar1 = this_01.IsFixedMoveType();
                            if (bVar1)
                            {
                                GStack_118 = this_01.GetNormalSkill(0, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                if ((GStack_118.mRangeTypeEnum) == ESKILL_RANGE_TYPE.ALL)
                                {
                                    goto LAB_01a0fba8;
                                }
                            }
                            bVar1 = this_01.GetBigBossShape();
                            if (!(bVar1))
                            {
                                VVar6 = this_01.GetStandTile();
                                KDKICOPMFKN = this_01.GetCurrentDirection();
                                GVar3 = this_01.GetPartyType();
                                iVar4 = this_01.GetAttackRangeTableID();
                                this_02 = BattleUtility.GetAttackRangeTileList(VVar6, KDKICOPMFKN, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, false);
                                index_00 = 0;
                                while (true)
                                {
                                    iVar4 = this_02.Count;
                                    if ((iVar4) <= (index_00))
                                    {
                                        break;
                                    }
                                    pLVar5 = this.OKNOEBAJFOH;
                                    VVar6 = this_02[index_00];
                                    bVar1 = pLVar5.Contains(VVar6);
                                    if (!(bVar1))
                                    {
                                        pLVar5 = this.OKNOEBAJFOH;
                                        VVar6 = this_02[index_00];
                                        pLVar5.Add(VVar6);
                                    }
                                    index_00 = (index_00) + (1);
                                }
                            }
                        }
                    }
                }
            }
        LAB_01a0fba8:
            index = (index) + (1);
        } while (true);
    }

    public void ShowEnemyAllAttackRange()
    {
        Stage this_00;
        List<Vector2> LEFFDGDJLMK;
        BattlePawnSkillStr GStack_180;

        this_00 = Stage.Instance;
        LEFFDGDJLMK = this.OKNOEBAJFOH;
        GStack_180 = new();
        this_00.ShowAttackRange(false, LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE.FOE_SIDE, null, GStack_180);
        return;
    }

    public bool IsApplyActionPointParty(BattleParty NPOJGFKGIFE)
    {
        // note: this MIGHT include EPARTY_TYPE.NEUTRAL as well.
        return NPOJGFKGIFE.LOHAAKJEKDK == EPARTY_TYPE.USER || NPOJGFKGIFE.LOHAAKJEKDK == EPARTY_TYPE.ENEMY;
    }

    public void DisableController(int AGPPIFAPBJM)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        UI_Battle this_00;
        BattleParty this_01;

        bVar1 = this.LAIMNCMCEOJ.ContainsKey(AGPPIFAPBJM);
        if (!(bVar1))
        {
            LogClass.DebugLog("UIDê°? ì??ë?? í??í?°ì?? DisableControllerì?? ì??ì¼?ë ¤ê³  í??ì??.", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        GVar2 = this.GetPartyType(AGPPIFAPBJM);
        if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
        {
            this_00 = UI_Battle.Instance;
            this_00.ShowTurnEndButton(false);
        }
        this_01 = this.LAIMNCMCEOJ[AGPPIFAPBJM];
        this_01.DisableController();
        return;
    }

    public void EnableTurn(int AGPPIFAPBJM, bool MDAPMFNJFEE)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        Stage this_00;
        BattleParty this_01;
        GameInfo this_02;
        UI_Battle this_03;
        StageStr GStack_128;

        this.ResetTargetMarkAllPawns();
        this_00 = Stage.Instance;
        this_00.HideTileTargetMarkAll();
        this.DNGLLKILLDO.Clear();
        bVar1 = this.LAIMNCMCEOJ.ContainsKey(AGPPIFAPBJM);
        if (!(bVar1))
        {
            LogClass.DebugLog("UIDê°? ì??ë?? í??í?°ì?? EnableTurnì?? ì??ì¼?ë ¤ê³  í??ì??.", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        if ((0) < (this.KFCKIPINCKF))
        {
            this.DisableTurn(this.KFCKIPINCKF);
        }
        GVar2 = this.GetPartyType(AGPPIFAPBJM);
        bVar1 = false;
        if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
        {
            Flag.IsReturnMyTurnInBattle = true;
        }
        else
        {
            Flag.IsReturnMyTurnInBattle = false;
            if (GVar2 == (GameDefine.EPARTY_TYPE.ENEMY))
            {
                bVar1 = true;
            }
        }
        Flag.IsReturnEnemyTurnInBattle = bVar1;
        this_01 = this.LAIMNCMCEOJ[AGPPIFAPBJM];
        this_01.EnableTurn(false);
        this.KFCKIPINCKF = AGPPIFAPBJM;
        this.MGCMPNNPOAP = AGPPIFAPBJM;
        this_02 = GameInfo.Instance;
        GStack_128 = this_02.CurrentStage;
        if ((GStack_128.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE)
        {
            this_03 = UI_Battle.Instance;
            this_03.SetTrun();
        }
        GVar2 = this.GetPartyType(AGPPIFAPBJM);
        if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
        {
            this.SetEnemyTotalAttackRangeTile();
        }
        return;
    }

    public void ResetActionPoint()
    {
        int iVar1;
        int AGPPIFAPBJM;
        Stage this_00;
        List<int> this_01;
        BattleParty this_02;
        int index;

        this_00 = Stage.Instance;
        iVar1 = this_00.CurrentRoundIndex;
        this_01 = this.GetPartyUIDListByRound(iVar1);
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            AGPPIFAPBJM = this_01[index];
            this_02 = this.GetPartyByUID(AGPPIFAPBJM);
            if ((this_02) == (null))
            {
                break;
            }
            if (this_02.LOHAAKJEKDK == EPARTY_TYPE.USER || this_02.LOHAAKJEKDK == EPARTY_TYPE.ENEMY)
            {
                this_02.ResetActionPoint();
            }
            index = (index) + (1);
        }
    }

    public void ResetAttackerUIDList_ThisTurn()
    {
        this.DNGLLKILLDO.Clear();
        return;
    }

    public void SetEnableTurnForward(int AGPPIFAPBJM)
    {
        this.MGCMPNNPOAP = AGPPIFAPBJM;
        return;
    }

    public void NotifyStartIdle()
    {
        int key;
        Stage this_00;
        Dictionary<int, List<int>> this_01;

        this_01 = this.JOLJKDCDGGA;
        this_00 = Stage.Instance;
        key = this_00.CurrentRoundIndex;
        Inlined.FUN_01a1a148(this, this_01[key]);
        return;
    }

    public void ResetPawnInfoForAttack()
    {
        int iVar1;
        List<BattlePawn> this_00;
        BattlePawn this_01;
        int index;

        this_00 = this.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_01 = this_00[index];
            if ((this_01) == (null))
            {
                break;
            }
            this_01.Reset_Attack_EachTurn();
            index = (index) + (1);
        }
    }

    public void ResetValue_ByCoopAttackBonus()
    {
        BattleParty pBVar1;
        pBVar1 = this.HJLFDPCPHNE;
        pBVar1.DGCAJDFNEIH = 0;
        pBVar1.CFBHHFIMKAF = 0;
        pBVar1 = this.PEHHOGGPEND;
        pBVar1.DGCAJDFNEIH = 0;
        pBVar1.CFBHHFIMKAF = 0;
        return;
    }

    public void DisableTurn(int AGPPIFAPBJM)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        Stage this_00;
        BattleParty this_01;

        this.ResetTargetMarkAllPawns();
        this_00 = Stage.Instance;
        this_00.HideTileTargetMarkAll();
        bVar1 = this.LAIMNCMCEOJ.ContainsKey(AGPPIFAPBJM);
        if (!(bVar1))
        {
            LogClass.DebugLog("UID�? �??�?? �??�?��?? DisableTurn�?? �??�?려고 �??�??.", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        this_01 = this.LAIMNCMCEOJ[AGPPIFAPBJM];
        this_01.DisableTurn();
        GVar2 = this.GetPartyType(AGPPIFAPBJM);
        if (GVar2 != (GameDefine.EPARTY_TYPE.USER))
        {
            return;
        }
        this.OKNOEBAJFOH.Clear();
        return;
    }

    public bool IsMemberAllDead(int AGPPIFAPBJM)
    {
        bool bVar1;
        BattleParty this_00;

        this_00 = this.LAIMNCMCEOJ[AGPPIFAPBJM];
        bVar1 = this_00.IsMemberAllDead(false);
        return bVar1;
    }

    public void NotifyEndTurn(int PHNKEIKDGBI)
    {
        BattleParty pBVar1;
        pBVar1 = this.GetPartyByUID(PHNKEIKDGBI);
        pBVar1.GKPGLEMPEIG = false;
        return;
    }

    public void PlayStoryGimmickIdle()
    {
        int iVar1;
        int iVar2;
        BattleParty pBVar3;
        BattlePawn pBVar4;
        int iVar5;
        int iVar6;

        iVar1 = this.GetUserFriendPartyCount();
        if ((0) < (iVar1))
        {
            iVar5 = 0;
            do
            {
                pBVar3 = this.GetUserFriendPartyByIndex(iVar5);
                iVar2 = pBVar3.GetMemberCount(false, true);
                if ((0) < (iVar2))
                {
                    iVar6 = 0;
                    do
                    {
                        pBVar4 = pBVar3.GetMemberByIndex(iVar6, false, true);
                        pBVar4.NotifyStartIdle();
                        iVar6 = (iVar6) + (1);
                    } while ((iVar2) != (iVar6));
                }
                iVar5 = (iVar5) + (1);
            } while ((iVar5) != (iVar1));
        }
        iVar1 = this.GetEnemyFriendPartyCount();
        if ((0) < (iVar1))
        {
            iVar5 = 0;
            do
            {
                pBVar3 = this.GetEnemyFriendPartyByIndex(iVar5);
                if ((pBVar3.JPJEGFMPCKA) == (false))
                {
                    iVar2 = pBVar3.GetMemberCount(false, true);
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        do
                        {
                            pBVar4 = pBVar3.GetMemberByIndex(iVar6, false, true);
                            pBVar4.NotifyStartIdle();
                            iVar6 = (iVar6) + (1);
                        } while ((iVar2) != (iVar6));
                    }
                }
                iVar5 = (iVar5) + (1);
            } while ((iVar5) != (iVar1));
        }
        return;
    }

    public void ResetTargetMarkAllPawns()
    {
        int iVar1;
        List<BattlePawn> this_00;
        BattlePawn this_01;
        int index;
        this_00 = this.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_01 = this_00[index];
            if ((this_01) == (null))
            {
                break;
            }
            this_01.HideTargetMarkAll();
            index = (index) + (1);
        }
    }

    public void ChangeUserPartyControl(BattleController.EControlType EODEHPPLFGM)
    {
        bool bVar1;
        int iVar2;
        int LAGADCPBHJG;
        Stage pSVar3;
        UI_Battle pUVar4;
        BattlePawn this_00;
        BattleParty this_01;
        int IDMNGAEOCBB;
        if ((EODEHPPLFGM) == (BattleController.EControlType.PLAYER))
        {
            if ((this.MGCMPNNPOAP) == (this.HJLFDPCPHNE.FAAMEPPGLAJ))
            {
                this_01 = this.HJLFDPCPHNE;
                iVar2 = this_01.GetMemberCount(false, false);
                if ((0) < (iVar2))
                {
                    IDMNGAEOCBB = 0;
                    do
                    {
                        this_00 = this.HJLFDPCPHNE.GetMemberByIndex(IDMNGAEOCBB, false, false);
                        LAGADCPBHJG = this_00.GetUID();
                        bVar1 = this_01.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                        if (!(bVar1))
                        {
                            this_00.SetVisibleEffect_Selectable(true);
                        }
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                    } while ((iVar2) != (IDMNGAEOCBB));
                }
            }
            else
            {
                pUVar4 = UI_Battle.Instance;
                pUVar4.ShowPortraits(false);
            }
            pUVar4 = UI_Battle.Instance;
            bVar1 = true;
        }
        else
        {
            if ((EODEHPPLFGM) != (BattleController.EControlType.AI))
            {
                if ((this.HJLFDPCPHNE) != (null))
                {
                    this.HJLFDPCPHNE.ChangeControlType(EODEHPPLFGM);
                    return;
                }
            }
            pSVar3 = Stage.Instance;
            iVar2 = pSVar3.CurrentRoundIndex;
            if ((-(1)) < (iVar2))
            {
                pSVar3 = Stage.Instance;
                pSVar3.HideAttackRange(true);
            }
            pUVar4 = UI_Battle.Instance;
            pUVar4.ShowPortraits(true);
            pUVar4 = UI_Battle.Instance;
            bVar1 = false;
        }
        pUVar4.ShowAp(bVar1);
        if ((this.HJLFDPCPHNE) != (null))
        {
            this.HJLFDPCPHNE.ChangeControlType(EODEHPPLFGM);
            return;
        }
    }

    public int GetTotalEnemyKillCount()
    {
        return this.GEAIHIFBFFK;
    }
}
