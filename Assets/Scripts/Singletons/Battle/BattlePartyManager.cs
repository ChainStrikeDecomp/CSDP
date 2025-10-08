using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TerrainUtils;
using static GameDefine;

public class BattlePartyManager : MonoSingletonT<BattlePartyManager>
{
    private Dictionary<int, List<int>> JOLJKDCDGGA;
    public BattleParty HJLFDPCPHNE;
    private BattleParty PEHHOGGPEND;
    private Dictionary<int, BattleParty> APIHALDILAG;
    private Dictionary<int, BattleParty> DIHDFGPMGMG;
    private Dictionary<int, BattleParty> MMBMMGCMMEA;
    private Dictionary<int, BattleParty> LAIMNCMCEOJ;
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
    private int MGCMPNNPOAP;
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
        Vector3 value_00;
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
            VVar14 = Vector3.one;
            value_00.x = uVar11;
            value_00.y = uVar12;
            value_00.z = uVar13;
            pTVar3.localScale = (value_00);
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
            uVar6 = pDStack_d0.MoveNext();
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
            uVar6 = pDStack_1b0.MoveNext();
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
        throw new NotImplementedException();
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
                iVar2 = this.HJLFDPCPHNE.GetMemberCount(unaff_w19, true);
                if (iVar2 <= IDMNGAEOCBB) break;
                var pBVar3 = this.HJLFDPCPHNE.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                var bVar1 = pBVar3 != null;
                if (bVar1)
                {
                    bVar1 = pBVar3.IsSummonPawn();
                    if (bVar1)
                    {
                        bVar1 = pBVar3.IsSummoned();
                        if (bVar1)
                        {
                            pBVar3 = this.HJLFDPCPHNE.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                            bVar1 = unaff_x20.Contains(pBVar3);
                            if (!bVar1)
                            {
                                pBVar3 = this.HJLFDPCPHNE.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                                unaff_x20.Add(pBVar3);
                            }
                        }
                    } else
                    {
                        pBVar3 = this.HJLFDPCPHNE.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
                        bVar1 = unaff_x20.Contains(pBVar3);
                        if (!bVar1)
                        {
                            pBVar3 = this.HJLFDPCPHNE.GetMemberByIndex(IDMNGAEOCBB, unaff_w19, true);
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

    private bool IsEnoughActionPoint(BattleParty NPOJGFKGIFE, int GAOMHIDIAED, bool KGEPJNKJMFC, int OPDMOBPPOEK, bool HNNIELBALEA = false)
    {
        throw new NotImplementedException();
    }

    private void Inner_NotifyBattleDecideEnd(BattleParty NPOJGFKGIFE, int GAOMHIDIAED, int JAGFKANNONE, int OPDMOBPPOEK, Vector2 ODLFELLHJPK, bool HNNIELBALEA, bool PFAHNFGLOCO = false, bool DEABGGFHENJ = false)
    {
        throw new NotImplementedException();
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

    internal bool SelectPawn(BattleParty NPOJGFKGIFE, int LAGADCPBHJG)
    {
        throw new NotImplementedException();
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

}
