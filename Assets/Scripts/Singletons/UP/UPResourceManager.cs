using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using static GameDefine;

public class UPResourceManager : MonoSingletonT<UPResourceManager>
{
    private int JPJLONJGFEA;
    private int IHJNAFGJOEK;
    private int BAKMDCDIAHP;
    private Dictionary<string, MemoryInfo> LOGKGNAINPC;
    private List<string> PEDNPJFIKAI;
    private Dictionary<string, PrefabInfo> FCNLIDICKOI;
    private const int AFNENMIFPPI = 5;
    private Transform EOKFAOPJIBH;
    private List<int> IKGNCODFAMO;
    private UnityEngine.Object KDFAFKECJDA;
    private List<Font> DJPGCBIPLGK;

    public class MemoryInfo
    {
        public int mSceneChangeLifeTime;
        public UnityEngine.Object mObject;
        public UPSoundManager.Type mEnumSoundType;
    }

    public class PrefabInfo
    {
        public int mPrefabIndex;
        public List<GameObject> mListGameObject;

        public PrefabInfo()
        {
            mListGameObject = new();
        }
    }

    public UPResourceManager()
    {
        Dictionary<String, MemoryInfo> this_02;
        List<System.String> this_01;
        Dictionary<String, PrefabInfo> this_03;
        List<UnityEngine.Font> pLVar1;
        JPJLONJGFEA = 6;
        IHJNAFGJOEK = 3;
        BAKMDCDIAHP = 300;
        this_02 = new Dictionary<String, MemoryInfo>();
        LOGKGNAINPC = this_02;
        this_01 = new List<System.String>();
        PEDNPJFIKAI = this_01;
        this_03 = new Dictionary<String, PrefabInfo>();
        FCNLIDICKOI = this_03;
        pLVar1 = new List<UnityEngine.Font>();
        DJPGCBIPLGK = pLVar1;
        return;
    }

    public bool CheckResetRebuildFont(Font CJJNMJHGPGH)
    {
        bool bVar1;
        int iVar2;
        Material pMVar3;
        Texture pTVar4;

        pMVar3 = CJJNMJHGPGH.material;
        pTVar4 = pMVar3.mainTexture;
        iVar2 = pTVar4.width;
        if ((iVar2) < (0x400))
        {
            pMVar3 = CJJNMJHGPGH.material;
            pTVar4 = pMVar3.mainTexture;
            iVar2 = pTVar4.width;
            if ((iVar2) == (0x200))
            {
                pMVar3 = CJJNMJHGPGH.material;
                pTVar4 = pMVar3.mainTexture;
                iVar2 = pTVar4.height;
                if ((iVar2) == (0x200))
                {
                    bVar1 = false;
                    return bVar1;
                }
            }
            bVar1 = true;
        }
        else
        {
            pMVar3 = CJJNMJHGPGH.material;
            pTVar4 = pMVar3.mainTexture;
            iVar2 = pTVar4.height;
            if ((iVar2) < (0x400))
            {
                pMVar3 = CJJNMJHGPGH.material;
                pTVar4 = pMVar3.mainTexture;
                iVar2 = pTVar4.width;
                if ((iVar2) == (0x200))
                {
                    pMVar3 = CJJNMJHGPGH.material;
                    pTVar4 = pMVar3.mainTexture;
                    iVar2 = pTVar4.height;
                    if ((iVar2) == (0x200))
                    {
                        bVar1 = false;
                        return bVar1;
                    }
                }
                bVar1 = true;
                return bVar1;
            }
            bVar1 = false;
        }
        return bVar1;
    }


    public void AddRebuildFont(UILabel CAEALONCJBN)
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        Font pDVar3;
        Font y;
        Action<Transform> this_01;
        int index;
        List<Font> this_02;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("FontTest1");
        if (!(bVar1))
        {
            index = 0;
            do
            {
                iVar2 = this.DJPGCBIPLGK.Count;
                this_02 = this.DJPGCBIPLGK;
                if ((iVar2) <= (index))
                {
                    pDVar3 = CAEALONCJBN.trueTypeFont;
                    this_02.Add(pDVar3);
                    Font.textureRebuilt += OnFontChanged;
                    return;
                }
                pDVar3 = this_02[index];
                y = CAEALONCJBN.trueTypeFont;
                bVar1 = pDVar3 == y;
                index = (index) + (1);
            } while (!(bVar1));
        }
        return;
    }

    private void OnFontChanged(Font CJJNMJHGPGH)
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        Font x;
        IEnumerator routine;
        int index;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("FontTest1");
        if (!(bVar1))
        {
            index = 0;
            while (true)
            {
                iVar2 = this.DJPGCBIPLGK.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                x = this.DJPGCBIPLGK[index];
                bVar1 = x == CJJNMJHGPGH;
                index = (index) + (1);
                if (bVar1)
                {
                    routine = this.CoroutineResetRebuildFont(CJJNMJHGPGH, 0.1f);
                    this.StartCoroutine(routine);
                    return;
                }
            }
        }
        return;
    }

    public IEnumerator CoroutineResetRebuildFont(Font CJJNMJHGPGH, float APFMADDGKDO = 0.1f)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        UPResourceManager __4__this = this;
        Font font = CJJNMJHGPGH;
        float fDeleyTime = APFMADDGKDO;

        int iVar1;
        ushort uVar2;
        bool bVar3;
        int iVar4;
        Material pMVar5;
        Texture pTVar6;
        WaitForSecondsRealtime this_00;
        UPResourceManager this_01;
        string characters;
        int iVar7;
        Font this_02;
        int iVar8;
        UPResourceManager pUVar9;
        int iVar10;
        float time;
        char auStack_64;

        ushort OOGGGHPCPNJ;
        int FCCKBONDCBH;
        int CNABMHNCBAJ;
        int AMABIIFDOLD;
        int HAKKBGGDGEG;

        DKPPOLODFOJ = -(1);
        OOGGGHPCPNJ = 0xac00;
        AMABIIFDOLD = 0;
        HAKKBGGDGEG = 0;
        FCCKBONDCBH = 0;
        CNABMHNCBAJ = 0;

        while (true)
        {
            this_01 = this;
            auStack_64 = '\0';
            iVar4 = DKPPOLODFOJ;
            pUVar9 = __4__this;
            if ((iVar4) == (2))
            {
                DKPPOLODFOJ = -(1);
                bVar3 = this_01.CheckResetRebuildFont(font);
                iVar4 = HAKKBGGDGEG + 1;
                HAKKBGGDGEG = iVar4;
                if ((!(bVar3)) || 99 < iVar4)
                {
                    yield break;
                }
            }
            else
            {
                if ((iVar4) != (1))
                {
                    if ((iVar4) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    pMVar5 = font.material;
                    pTVar6 = pMVar5.mainTexture;
                    iVar4 = pTVar6.width;
                    if ((0x3ff) < (iVar4))
                    {
                        pMVar5 = font.material;
                        pTVar6 = pMVar5.mainTexture;
                        iVar4 = pTVar6.height;
                        if ((0x3ff) < (iVar4))
                        {
                            yield break;
                        }
                    }
                    time = fDeleyTime;
                    this_00 = new(time);
                    HNDLHAEMIJF = this_00;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF;
                    continue;
                }
                DKPPOLODFOJ = -(1);
                OOGGGHPCPNJ = 0xac00;
                AMABIIFDOLD = 0;
                HAKKBGGDGEG = 0;
                FCCKBONDCBH = 0;
                CNABMHNCBAJ = 0;
            }

            bVar3 = this_01.CheckResetRebuildFont(font);
            if (bVar3)
            {
                iVar7 = FCCKBONDCBH;
                iVar8 = CNABMHNCBAJ;
                iVar4 = 0;
                iVar10 = 0;
                do
                {
                    uVar2 = OOGGGHPCPNJ;
                    iVar1 = AMABIIFDOLD;
                    auStack_64 = Convert.ToChar((iVar1) + ((uVar2) + (((iVar8) + ((iVar7) * (0x15))) * (0x1c))));
                    bVar3 = font.GetCharacterInfo(auStack_64, out CharacterInfo auStack_a8);
                    if (!(bVar3))
                    {
                        this_02 = font;
                        characters = auStack_64.ToString();
                        this_02.RequestCharactersInTexture(characters, 300);
                        iVar4 = (iVar4) + (1);
                    }
                    iVar7 = (FCCKBONDCBH) + (1);
                    FCCKBONDCBH = iVar7;
                    if ((iVar7) < (0x14))
                    {
                        iVar8 = CNABMHNCBAJ;
                    }
                    else
                    {
                        iVar7 = 0;
                        iVar8 = (CNABMHNCBAJ) + (1);
                        FCCKBONDCBH = 0;
                        CNABMHNCBAJ = iVar8;
                    }
                    if ((0x13) < (iVar8))
                    {
                        iVar8 = 0;
                        CNABMHNCBAJ = 0;
                        AMABIIFDOLD = (AMABIIFDOLD) + (1);
                    }
                    bVar3 = iVar10 < 99;
                    iVar10 = iVar10 + 1;
                } while (((iVar4) != (3)) && bVar3);
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 2;
            yield return HNDLHAEMIJF;
        }
    }

    public void CreateReportObject()
    {
        bool bVar1;
        UnityEngine.Object pOVar2;
        pOVar2 = Resources.Load("GameData/Prefab/Reporter");
        this.KDFAFKECJDA = pOVar2;
        bVar1 = pOVar2 != null;
        if (bVar1)
        {
            pOVar2 = this.KDFAFKECJDA;
            UnityEngine.Object.Instantiate(pOVar2);
            return;
        }
        return;
    }

    public T LoadResource<T>(string HCHAAJELBLG, UnityEngine.Object MOAJPKNKHGK = null, int MCEKLEHKBAF = -1, string JJJKABBKKNJ = null, UPSoundManager.Type OODOEANJMEG = UPSoundManager.Type.None)
        where T : UnityEngine.Object
    {
        bool bVar1;
        T pOVar2;
        string message;

        bVar1 = string.IsNullOrEmpty(HCHAAJELBLG);
        if (!(bVar1))
        {
            pOVar2 = this.GetAssetOnMemory(HCHAAJELBLG, MOAJPKNKHGK, OODOEANJMEG) as T;
            if ((pOVar2) == (null))
            {
                message = UtilityClass.StrFormat("object can't not casting to [{0}]", HCHAAJELBLG);
                LogClass.DebugLogWarning(message, null);
            }
            else
            {
                if (pOVar2 is GameObject)
                {
                    return GetInstantiateObject(HCHAAJELBLG, pOVar2, MCEKLEHKBAF, JJJKABBKKNJ);
                }
                return pOVar2;
            }
        }
        return null;
    }

    public UnityEngine.Object GetAssetOnMemory(string HCHAAJELBLG, UnityEngine.Object MOAJPKNKHGK, UPSoundManager.Type OODOEANJMEG)
    {
        bool bVar1;
        int b;
        int iVar2;
        MemoryInfo pUVar3;
        MemoryInfo pUVar4;
        string message;

        bVar1 = this.LOGKGNAINPC.ContainsKey(HCHAAJELBLG);
        if (bVar1)
        {
            pUVar3 = this.LOGKGNAINPC[HCHAAJELBLG];
            pUVar4 = this.LOGKGNAINPC[HCHAAJELBLG];
            iVar2 = pUVar4.mSceneChangeLifeTime;
            b = this.GetMemoryLifeTimeMax();
            iVar2 = Mathf.Max(iVar2, b);
            pUVar3.mSceneChangeLifeTime = iVar2;
            pUVar3 = this.LOGKGNAINPC[HCHAAJELBLG];
            MOAJPKNKHGK = pUVar3.mObject;
        }
        else
        {
            bVar1 = MOAJPKNKHGK == null;
            if (bVar1)
            {
                MOAJPKNKHGK = PHelper.LoadAsset(HCHAAJELBLG);
                bVar1 = MOAJPKNKHGK == null;
                if (bVar1)
                {
                    MOAJPKNKHGK = Resources.Load(HCHAAJELBLG);
                }
            }
            bVar1 = MOAJPKNKHGK == null;
            if (bVar1)
            {
                message = UtilityClass.StrFormat("Don't Exist Asset [{0}]", HCHAAJELBLG);
                LogClass.DebugLogWarning(message, null);
                MOAJPKNKHGK = null;
            }
            else
            {
                pUVar3 = new();
                pUVar3.mObject = MOAJPKNKHGK;
                iVar2 = this.GetMemoryLifeTimeMax();
                pUVar3.mSceneChangeLifeTime = iVar2;
                pUVar3.mEnumSoundType = OODOEANJMEG;
                this.LOGKGNAINPC.Add(HCHAAJELBLG, pUVar3);
            }
        }
        return MOAJPKNKHGK;
    }

    private T GetInstantiateObject<T>(string HCHAAJELBLG, T BGPFPBHEKJL, int MCEKLEHKBAF, string JJJKABBKKNJ)
        where T : UnityEngine.Object
    {
        bool bVar1;
        int iVar2;
        PrefabInfo pUVar3;
        GameObject pGVar6;
        Transform pTVar7;
        GameObject pDVar8;
        List<GameObject> pLVar12;

        T pOVar4 = null;

        if ((MCEKLEHKBAF) < (1))
        {
            pOVar4 = Instantiate(BGPFPBHEKJL);
            if (isChild(pOVar4))
            {
                pGVar6 = pOVar4 as GameObject;
                pTVar7 = pGVar6.transform;
                pTVar7.parent = this.EOKFAOPJIBH;
            }
        }
        else
        {
            bVar1 = string.IsNullOrEmpty(JJJKABBKKNJ);
            if (!(bVar1))
            {
                HCHAAJELBLG = UtilityClass.StrFormat("{0}{1}", HCHAAJELBLG, JJJKABBKKNJ);
            }
            bVar1 = this.FCNLIDICKOI.ContainsKey(HCHAAJELBLG);
            if (!(bVar1))
            {
                pOVar4 = Instantiate(BGPFPBHEKJL);
                pGVar6 = pOVar4 as GameObject;
                pTVar7 = pGVar6.transform;
                pTVar7.parent = this.EOKFAOPJIBH;
                pUVar3 = new();
                pLVar12 = pUVar3.mListGameObject;
                pDVar8 = pOVar4 as GameObject;
                pLVar12.Add(pDVar8);
                this.FCNLIDICKOI.Add(HCHAAJELBLG, pUVar3);
                pGVar6 = pOVar4 as GameObject;
                UtilityClass.ResetShader(pGVar6);
                return pOVar4;
            }
            pUVar3 = this.FCNLIDICKOI[HCHAAJELBLG];
            iVar2 = pUVar3.mListGameObject.Count;
            if ((iVar2) < (MCEKLEHKBAF))
            {
                pOVar4 = Instantiate(BGPFPBHEKJL);
                pGVar6 = pOVar4 as GameObject;
                pTVar7 = pGVar6.transform;
                pTVar7.parent = this.EOKFAOPJIBH;
                pLVar12 = pUVar3.mListGameObject;
                pDVar8 = pOVar4 as GameObject;
                pLVar12.Add(pDVar8);
                iVar2 = pUVar3.mListGameObject.Count;
                pUVar3.mPrefabIndex = (iVar2) + (-(1));
                pGVar6 = pOVar4 as GameObject;
                UtilityClass.ResetShader(pGVar6);
                return pOVar4;
            }
            iVar2 = 0;
            if (((pUVar3.mPrefabIndex) + (1)) < (MCEKLEHKBAF))
            {
                iVar2 = (pUVar3.mPrefabIndex) + (1);
            }
            pUVar3.mPrefabIndex = iVar2;
            pDVar8 = pUVar3.mListGameObject[iVar2];
            pOVar4 = pDVar8 as T;
        }
        UtilityClass.ResetShader(pOVar4 as GameObject);
        return pOVar4;
    }

    public bool isChild<T>(T BGPFPBHEKJL)
    {
        int iVar1;
        ScriptableObject lVar2;
        GameObject uVar3;
        bool uVar4;
        GameObject pGVar4;

        if ((BGPFPBHEKJL) == (null))
        {
            LogClass.DebugLogError("obj is null", null);
        }
        else
        {
            lVar2 = BGPFPBHEKJL as ScriptableObject;
            if (lVar2 == null)
            {
                uVar3 = BGPFPBHEKJL as GameObject;
                if ((uVar3) == null)
                {
                    return false;
                }
                pGVar4 = BGPFPBHEKJL as GameObject;
                iVar1 = pGVar4.layer;
                if ((iVar1) != (5))
                {
                    pGVar4 = BGPFPBHEKJL as GameObject;
                    iVar1 = pGVar4.layer;
                    uVar4 = (iVar1) != (14);
                    return uVar4;
                }
            }
        }
        uVar4 = false;
        return uVar4;
    }


    public T LoadResourceLimit<T>(string HCHAAJELBLG, UnityEngine.Object MOAJPKNKHGK = null, int MCEKLEHKBAF = 5, string JJJKABBKKNJ = null)
        where T : UnityEngine.Object
    {
        return LoadResource<T>(HCHAAJELBLG, MOAJPKNKHGK, MCEKLEHKBAF, JJJKABBKKNJ, UPSoundManager.Type.None);
    }

    public int GetMemoryLifeTimeMax()
    {
        UPSceneManager pAVar1;
        UPSceneManager pAVar2;
        int piVar1;

        pAVar1 = UPSceneManager.Instance;
        if ((pAVar1._HHHPCDLDNOP_k__BackingField) != UPSceneManager.SceneType.Battle)
        {
            pAVar2 = UPSceneManager.Instance;
            if ((pAVar2._HHHPCDLDNOP_k__BackingField) != UPSceneManager.SceneType.BattleLoading)
            {
                piVar1 = this.IHJNAFGJOEK;
                return piVar1;
            }
        }
        piVar1 = this.JPJLONJGFEA;
        return piVar1;
    }

    public void Release()
    {
        bool bVar1;
        int iVar2;
        EffectDataManager this_00;
        PrefabInfo lVar4;
        PrefabInfo lVar5;
        int index;
        UnityEngine.Object x;
        List<GameObject> this_01;
        KeyValuePair<System.String, UPResourceManager.PrefabInfo> auVar5;
        KeyValuePair<System.String, UPResourceManager.PrefabInfo> KVar6;
        KeyValuePair<System.String, UPResourceManager.MemoryInfo> auVar7;
        KeyValuePair<System.String, UPResourceManager.MemoryInfo> local_d0;
        Dictionary<string, MemoryInfo>.Enumerator local_c0;
        KeyValuePair<System.String, UPResourceManager.PrefabInfo> local_98;
        Dictionary<string, PrefabInfo>.Enumerator local_88;
        x = this.KDFAFKECJDA;
        bVar1 = x != null;
        if (bVar1)
        {
            this.KDFAFKECJDA = null;
        }
        this_00 = EffectDataManager.Instance;
        this_00.OnApplicationQuit();
        local_88 = this.FCNLIDICKOI.GetEnumerator();
        while (local_88.MoveNext())
        {
            index = 0;
            while (true)
            {
                auVar5 = local_88.Current;
                local_98 = auVar5;
                lVar4 = local_98.Value;
                iVar2 = lVar4.mListGameObject.Count;
                KVar6 = local_88.Current;
                local_98 = KVar6;
                lVar5 = local_98.Value;
                this_01 = lVar5.mListGameObject;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_01[index] = null;
                index = (index) + (1);
            }
            this_01.Clear();
        }
        this.FCNLIDICKOI.Clear();
        local_c0 = this.LOGKGNAINPC.GetEnumerator();
        while (local_c0.MoveNext())
        {
            auVar7 = local_c0.Current;
            local_d0 = auVar7;
            local_d0.Value.mObject = null;
        }
        this.LOGKGNAINPC.Clear();
        PHelper.UnloadLoadedBundles();
        return;
    }

    public void ResetResource(bool BPBIJCNBOKF)
    {
        KeyValuePair<string, UPResourceManager.MemoryInfo> auVar3;
        KeyValuePair<string, UPResourceManager.MemoryInfo> local_78;
        Dictionary<string, UPResourceManager.MemoryInfo>.Enumerator local_68;
        LogClass.DebugLog("Resource Memory Reset!!", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        this.ResetResourceChildObject();
        if (BPBIJCNBOKF)
        {
            local_68 = this.LOGKGNAINPC.GetEnumerator();
            while (local_68.MoveNext())
            {
                auVar3 = local_68.Current;
                local_78 = auVar3;
                local_78.Value.mObject = null;
            }
            this.LOGKGNAINPC.Clear();
            PHelper.UnloadLoadedBundles();
        }
        else
        {
            this.ReduceAssetsOnMemoryLifeTime();
            this.CheckOverAssetsOnMemory();
        }
        GC.Collect();
        Resources.UnloadUnusedAssets();
        return;
    }

    public void CheckOverAssetsOnMemory()
    {
        bool bVar1;
        int iVar2;
        int iVar3;

        if ((this.JPJLONJGFEA) < (1))
        {
            return;
        }
        bVar1 = false;
        iVar3 = 0;
        while (true)
        {
            iVar2 = this.LOGKGNAINPC.Count;
            if ((iVar2) < (this.BAKMDCDIAHP))
            {
                break;
            }
            this.ReduceAssetsOnMemoryLifeTime();
            iVar3 = (iVar3) + (1);
            bVar1 = true;
            if ((this.JPJLONJGFEA) <= (iVar3))
            {
                GC.Collect();
                Resources.UnloadUnusedAssets();
                return;
            }
        }
        if (!(bVar1))
        {
            return;
        }
        GC.Collect();
        Resources.UnloadUnusedAssets();
        return;
    }

    public void ReduceAssetsOnMemoryLifeTime()
    {
        int iVar1;
        bool uVar2;
        MemoryInfo lVar3;
        MemoryInfo lVar4;
        MemoryInfo lVar5;
        MemoryInfo lVar6;
        string pDVar4;
        string key;
        int index;
        List<string> this_00;
        Dictionary<string, MemoryInfo> this_01;
        KeyValuePair<string, MemoryInfo> auVar4;
        KeyValuePair<string, MemoryInfo> KVar3;
        KeyValuePair<string, MemoryInfo> local_98;
        Dictionary<string, MemoryInfo>.Enumerator local_88;

        this.PEDNPJFIKAI.Clear();
        local_88 = this.LOGKGNAINPC.GetEnumerator();
        uVar2 = local_88.MoveNext();
        while (uVar2)
        {
            auVar4 = local_88.Current;
            local_98 = auVar4;
            lVar3 = local_98.Value;
            if ((lVar3) != (null))
            {
                KVar3 = local_88.Current;
                local_98 = KVar3;
                lVar4 = local_98.Value;
                lVar4.mSceneChangeLifeTime = (lVar4.mSceneChangeLifeTime) + (-(1));
                KVar3 = local_88.Current;
                local_98 = KVar3;
                lVar5 = local_98.Value;
                if ((lVar5.mSceneChangeLifeTime) < (1))
                {
                    KVar3 = local_88.Current;
                    local_98 = KVar3;
                    lVar6 = local_98.Value;
                    lVar6.mObject = null;
                    this_00 = this.PEDNPJFIKAI;
                    KVar3 = local_88.Current;
                    local_98 = KVar3;
                    pDVar4 = local_98.Key;
                    this_00.Add(pDVar4);
                }
            }
            uVar2 = local_88.MoveNext();
        }
        index = 0;
        while (true)
        {
            iVar1 = this.PEDNPJFIKAI.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_01 = this.LOGKGNAINPC;
            key = this.PEDNPJFIKAI[index];
            if ((this_01) == (null))
            {
                break;
            }
            this_01.Remove(key);
            index = (index) + (1);
        }
    }

    public void ResetResourceChildObject()
    {
        int iVar1;
        Transform this_02;
        UnityEngine.Object obj;
        PrefabInfo lVar3;
        int iVar4;
        List<GameObject> this_01;
        KeyValuePair<string, PrefabInfo> auVar5;
        KeyValuePair<string, PrefabInfo> KVar5;
        KeyValuePair<string, PrefabInfo> local_98;
        Dictionary<string, PrefabInfo>.Enumerator local_88;

        iVar4 = 0;
        while (true)
        {
            iVar1 = this.EOKFAOPJIBH.childCount;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            this_02 = this.EOKFAOPJIBH.GetChild(iVar4);
            obj = this_02.gameObject;
            Destroy(obj);
            iVar4 = (iVar4) + (1);
        }
        local_88 = this.FCNLIDICKOI.GetEnumerator();
        do
        {
            if (!local_88.MoveNext())
            {
                this.FCNLIDICKOI.Clear();
                return;
            }
            iVar4 = 0;
            while (true)
            {
                auVar5 = local_88.Current;
                local_98 = auVar5;
                lVar3 = local_98.Value;
                iVar1 = lVar3.mListGameObject.Count;
                KVar5 = local_88.Current;
                local_98 = KVar5;
                this_01 = lVar3.mListGameObject;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                this_01[iVar4] = null;
                iVar4 = (iVar4) + (1);
            }
            this_01.Clear();
        } while (true);
    }

    public void ClearMemoryAndResource()
    {
        this.LOGKGNAINPC.Clear();
        GC.Collect();
        Resources.UnloadUnusedAssets();
        return;
    }

    public T LoadComponentLimit<T>(string HCHAAJELBLG, int MCEKLEHKBAF = 5, string JJJKABBKKNJ = null)
        where T : Component
    {
        return LoadComponent<T>(HCHAAJELBLG, MCEKLEHKBAF, JJJKABBKKNJ);
    }

    public T LoadComponentLimit<T>(string HCHAAJELBLG, UnityEngine.Object MOAJPKNKHGK, int MCEKLEHKBAF = 5, string JJJKABBKKNJ = null)
        where T : Component
    {
        return LoadComponent<T>(HCHAAJELBLG, MOAJPKNKHGK, MCEKLEHKBAF, JJJKABBKKNJ);
    }

    public T LoadComponent<T>(string HCHAAJELBLG, int MCEKLEHKBAF = -1, string JJJKABBKKNJ = null)
        where T : Component
    {
        return LoadComponent<T>(HCHAAJELBLG, null, MCEKLEHKBAF, JJJKABBKKNJ);
    }

    public T LoadComponent<T>(string HCHAAJELBLG, UnityEngine.Object MOAJPKNKHGK, int MCEKLEHKBAF = -1, string JJJKABBKKNJ = null)
        where T : Component
    {
        bool bVar1;
        GameObject x;
        T pOVar2;

        x = this.LoadResource<GameObject>(HCHAAJELBLG, MOAJPKNKHGK, MCEKLEHKBAF, JJJKABBKKNJ, UPSoundManager.Type.None);
        bVar1 = x == null;
        if (bVar1)
        {
            return null;
        }
        pOVar2 = x.GetComponent<T>();
        return pOVar2;
    }

    public T LoadResourceSound<T>(string HCHAAJELBLG, UPSoundManager.Type OODOEANJMEG)
        where T : UnityEngine.Object
    {
        return LoadResource<T>(HCHAAJELBLG, null, 0, null, OODOEANJMEG);
    }

    public void PreLoadBattlePawnResource_SaveData()
    {
        EDevicePerformanceType GVar1;
        int iVar2;
        int LGHLBLDKGKP;
        List<int> pLVar3;
        UserInfo this_00;

        GVar1 = DeviceInfo.GetDeviceMemoryType();
        if ((GameDefine.EDevicePerformanceType.Low) < (GVar1))
        {
            pLVar3 = this.IKGNCODFAMO;
            if ((pLVar3) == (null))
            {
                this_00 = UserInfo.Instance;
                pLVar3 = this_00.LoadPreLoadChar();
                this.IKGNCODFAMO = pLVar3;
            }
            iVar2 = pLVar3.Count;
            if ((iVar2) != (0))
            {
                pLVar3 = this.IKGNCODFAMO;
                iVar2 = pLVar3.Count;
                LGHLBLDKGKP = pLVar3[(iVar2) + (-(1))];
                if ((0) < (LGHLBLDKGKP))
                {
                    PreLoadBattlePawnResource(LGHLBLDKGKP);
                }
                pLVar3 = this.IKGNCODFAMO;
                if ((pLVar3) != (null))
                {
                    iVar2 = pLVar3.Count;
                    pLVar3.RemoveAt((iVar2) + (-(1)));
                    return;
                }
            }
        }
        return;
    }

    private void PreLoadBattlePawnResource(int LGHLBLDKGKP)
    {
        bool bVar1;
        int BNIBFABJFMI;
        UPSceneManager pAVar2;
        UPSceneManager pAVar3;
        TableManager pTVar2;
        string BGJPPJGAGKJ;
        LoadingTimeProfiler pLVar6;
        UPResourceManager this_03;
        GameObject pOVar7;
        BattlePawn this_04;
        Stage this_02;
        CharRscTableStr GStack_2d0;
        CharacterTableStr GStack_248;
        CharRscTableStr auStack_190;
        CharacterTableStr auStack_108;

        auStack_108 = new();
        auStack_190 = new();
        if ((0) < (LGHLBLDKGKP))
        {
            pAVar2 = UPSceneManager.Instance;
            if ((pAVar2._HHHPCDLDNOP_k__BackingField) != UPSceneManager.SceneType.Battle)
            {
                pAVar3 = UPSceneManager.Instance;
                if ((pAVar3._HHHPCDLDNOP_k__BackingField) != UPSceneManager.SceneType.BattleLoading)
                {
                    pTVar2 = TableManager.Instance;
                    GStack_248 = pTVar2.GetCharacterTable(LGHLBLDKGKP);
                    auStack_108 = GStack_248;
                    BNIBFABJFMI = GStack_248.mResourceTableID;
                    pTVar2 = TableManager.Instance;
                    GStack_2d0 = pTVar2.GetCharResourceTable(BNIBFABJFMI);
                    auStack_190 = GStack_2d0;
                    BGJPPJGAGKJ = UtilityClass.StrFormat("PreLoadBattlePawnResource: {0}", auStack_108.mCharNameStr);
                    pLVar6 = LoadingTimeProfiler.Instance;
                    pLVar6.ProfilingLoad(BGJPPJGAGKJ);
                    this_03 = UPResourceManager.Instance;
                    pOVar7 = this_03.LoadResource<GameObject>(auStack_190.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
                    bVar1 = pOVar7 == null;
                    if (!(bVar1))
                    {
                        this_04 = pOVar7.AddComponent<BattlePawn>();
                        bVar1 = this_04 == null;
                        if (!(bVar1))
                        {
                            this_04.PreLoadResource(LGHLBLDKGKP);
                            Destroy(pOVar7);
                            this_02 = Stage.Instance;
                            pOVar7 = this_02.gameObject;
                            Destroy(pOVar7);
                        }
                    }
                    pLVar6 = LoadingTimeProfiler.Instance;
                    pLVar6.ProfilingLoad(BGJPPJGAGKJ);
                }
            }
        }
    }

    private new void OnDestroy()
    {
        Release();
    }

    private void Awake()
    {
        GameDefine.EDevicePerformanceType GVar1;
        Transform pUVar2;
        int iVar2;
        DontDestroyOnLoad(this);
        pUVar2 = GetComponent<Transform>();
        EOKFAOPJIBH = pUVar2;
        GVar1 = DeviceInfo.GetDeviceMemoryType();
        if (GVar1 < GameDefine.EDevicePerformanceType.Normal)
        {
            iVar2 = 0;
            JPJLONJGFEA = 0;
            IHJNAFGJOEK = 0;
        }
        else if (GVar1 == GameDefine.EDevicePerformanceType.Normal)
        {
            JPJLONJGFEA = 6;
            IHJNAFGJOEK = 3;
            iVar2 = 300;
        }
        else
        {
            JPJLONJGFEA = 6;
            IHJNAFGJOEK = 6;
            iVar2 = 700;
            if (GVar1 < GameDefine.EDevicePerformanceType.Highest)
            {
                iVar2 = 500;
            }
        }
        BAKMDCDIAHP = iVar2;
        ResetResource(true);
        return;
    }

    public void ResetRebuildFont(UILabel CAEALONCJBN)
    {
        bool bVar1;
        TableManager this_00;
        Font CJJNMJHGPGH;
        IEnumerator routine;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("FontTest2");
        if (bVar1)
        {
            return;
        }
        CJJNMJHGPGH = CAEALONCJBN.trueTypeFont;
        routine = this.CoroutineResetRebuildFont(CJJNMJHGPGH, 0.5f);
        this.StartCoroutine(routine);
        return;
    }


    public bool PreloadResource(string HCHAAJELBLG)
    {
        bool bVar2;
        UnityEngine.Object x;

        bVar2 = string.IsNullOrEmpty(HCHAAJELBLG);
        if (bVar2)
        {
            return false;
        }
        x = this.GetAssetOnMemory(HCHAAJELBLG, null, UPSoundManager.Type.None);
        bVar2 = x != null;
        return bVar2;
    }

    public void RequestManaged(Transform LFHPDGDKLJK)
    {
        Transform value;
        value = this.transform;
        LFHPDGDKLJK.parent = value;
        return;
    }
}
