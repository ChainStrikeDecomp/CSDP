using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class UPSoundManager : MonoSingletonT<UPSoundManager>
{
    private const int NAGOLFMFEJO = 20;
    private const float HPHEAFBEJMJ = 0.7f;
    private const float LPLMMEBOIHJ = 0.15f;
    private const float GEHNGDNJDCH = 1f;
    private const float MLFDOOGAEIC = 1f;
    private float[] ICNNBCPHDPC;
    private float[] BBIINCMALOD;
    private Transform[] JEKONGIHMLB;
    private Dictionary<Type, List<AudioSource>> FLLIHNPKMPI;
    private string CLBEJIGFENF;
    private Dictionary<string, float> HCKKBEOGAJF;

    private bool _EEAKCFEMJNG_k__BackingField;

    public enum Type
    {
        None = 0,
        Bg = 1,
        Ambient = 2,
        Fx = 3,
        Voice = 4,
        Max = 5
    }

    public UPSoundManager()
    {
        float[] pSVar1;
        Dictionary<string, float> this_00;
        pSVar1 = new float[5];
        this.ICNNBCPHDPC = pSVar1;
        pSVar1 = new float[5] { 1, 1, 1, 1, 1 };
        // TODO: this needs to come from a PrivateImplementationDetails field.
        // which one? your guess is as good as mine. choose one of the `__StaticArrayInitTypeSize_20` fields.
        //RuntimeHelpers_InitializeArray_1((Array)pSVar1, DAT_04380060);
        this.BBIINCMALOD = pSVar1;
        this.CLBEJIGFENF = String.Empty;
        this_00 = new();
        this.HCKKBEOGAJF = this_00;
        return;
    }

    public void Stop(Type OMFLOJFMKNO)
    {
        bool bVar1;
        int iVar2;
        List<AudioSource> this_00;
        AudioSource pDVar3;
        int index;

        bVar1 = this.FLLIHNPKMPI.ContainsKey(OMFLOJFMKNO);
        if (bVar1)
        {
            if ((OMFLOJFMKNO) == (UPSoundManager.Type.Bg))
            {
                this.CLBEJIGFENF = String.Empty;
            }
            this_00 = this.FLLIHNPKMPI[OMFLOJFMKNO];
            index = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pDVar3 = this_00[index];
                bVar1 = pDVar3 != null;
                if (bVar1)
                {
                    pDVar3 = this_00[index];
                    pDVar3.Stop();
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public float GetVolume(Type OMFLOJFMKNO)
    {
        float[] pSVar2;
        pSVar2 = this.ICNNBCPHDPC;
        return pSVar2[(int) OMFLOJFMKNO];
    }

    public void SetVolume(Type OMFLOJFMKNO, float LNENGBAHBKI)
    {
        bool bVar1;
        int iVar2;
        List<AudioSource> this_00;
        AudioSource pDVar4;
        float[] pSVar5;
        int index;
        float[] pSVar6;
        float fVar7;

        pSVar5 = this.ICNNBCPHDPC;
        fVar7 = Mathf.Clamp01(LNENGBAHBKI);
        pSVar5[(int) OMFLOJFMKNO] = fVar7;
        bVar1 = this.FLLIHNPKMPI.ContainsKey(OMFLOJFMKNO);
        if (bVar1)
        {
            this_00 = this.FLLIHNPKMPI[OMFLOJFMKNO];
            index = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pDVar4 = this_00[index];
                bVar1 = pDVar4 != null;
                if (bVar1)
                {
                    pDVar4 = this_00[index];
                    pSVar5 = this.ICNNBCPHDPC;
                    pSVar6 = this.BBIINCMALOD;
                    pDVar4.volume = (pSVar5[(int) OMFLOJFMKNO]) * (pSVar6[(int) OMFLOJFMKNO]);
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void SetMute(Type OMFLOJFMKNO, bool MOOPFDLFCBI)
    {
        bool bVar1;
        int iVar2;
        List<AudioSource> this_00;
        AudioSource pDVar3;
        int index;
        bVar1 = this.FLLIHNPKMPI.ContainsKey(OMFLOJFMKNO);
        if (bVar1)
        {
            this_00 = this.FLLIHNPKMPI[OMFLOJFMKNO];
            index = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pDVar3 = this_00[index];
                bVar1 = pDVar3 != null;
                if (bVar1)
                {
                    pDVar3 = this_00[index];
                    pDVar3.mute = MOOPFDLFCBI;
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void StopAll()
    {
        Type OMFLOJFMKNO;
        OMFLOJFMKNO = UPSoundManager.Type.Bg;
        do
        {
            this.Stop(OMFLOJFMKNO);
            OMFLOJFMKNO = (OMFLOJFMKNO) + (1);
        } while ((OMFLOJFMKNO) != (UPSoundManager.Type.Max));
        this.CLBEJIGFENF = String.Empty;
        return;
    }


    public void Init()
    {
        UPSoundManager.Type IVar1;
        Dictionary<Type, List<AudioSource>> pDVar2;
        Transform[] pTVar3;
        GameObject pGVar4;
        string name;
        Transform pTVar7;
        Transform value;
        List<AudioSource> pLVar8;
        AudioSource item;
        int iVar11;
        int iVar13;
        float fVar14;
        UPSoundManager.Type local_64;

        local_64 = UPSoundManager.Type.None;
        if ((this._EEAKCFEMJNG_k__BackingField) == (false))
        {
            pDVar2 = new();
            this.FLLIHNPKMPI = pDVar2;
            pTVar3 = new Transform[5];
            this.JEKONGIHMLB = pTVar3;
            pGVar4 = this.gameObject;
            pGVar4.AddComponent<AudioListener>();
            local_64 = UPSoundManager.Type.Bg;
            do
            {
                name = local_64.ToString();
                pGVar4 = new(name);
                pTVar7 = pGVar4.transform;
                value = this.transform;
                pTVar7.parent = value;
                IVar1 = local_64;
                pDVar2 = this.FLLIHNPKMPI;
                pLVar8 = new();
                pDVar2[IVar1] = pLVar8;
                iVar13 = 0;
                iVar11 = 0x14;
                if ((local_64) != UPSoundManager.Type.Fx)
                {
                    iVar11 = 1;
                }
                do
                {
                    item = pGVar4.AddComponent<AudioSource>();
                    item.playOnAwake = false;
                    pLVar8 = this.FLLIHNPKMPI[local_64];
                    pLVar8.Add(item);
                    IVar1 = local_64;
                    iVar13 = (iVar13) + (1);
                } while ((iVar13) < (iVar11));
                pTVar3 = this.JEKONGIHMLB;
                pTVar7 = pGVar4.transform;
                pTVar3[(int)local_64] = pTVar7;
                local_64 = (local_64) + (1);
            } while ((local_64) < UPSoundManager.Type.Max);
            this._EEAKCFEMJNG_k__BackingField = true;
        }
        fVar14 = LocalPlayerData.GetFloat(LocalPlayerData.Type.VOLUME_FX);
        SoundHelper.SetVolumeFx(fVar14);
        fVar14 = LocalPlayerData.GetFloat(LocalPlayerData.Type.VOLUME_BG);
        SoundHelper.SetVolumeBg(fVar14);
        return;
    }

    public void Awake()
    {
        UnityEngine.Object target;
        target = gameObject;
        DontDestroyOnLoad(target);

        SceneManager.sceneLoaded += SceneLoaded;
        return;
    }

    public new void OnDestroy()
    {
        bool bVar1;
        int iVar2;
        bool uVar3;
        List<AudioSource> this_00;
        AudioSource this_01;
        UnityEngine.Object pOVar4;
        uint uVar6;
        Transform[] pTVar7;
        int index;
        KeyValuePair<Type, List<UnityEngine.AudioSource>> auVar9;
        Dictionary<Type, List<UnityEngine.AudioSource>>.Enumerator auStack_c8;
        KeyValuePair<Type, List<UnityEngine.AudioSource>> auStack_a0;
        Dictionary<Type, List<UnityEngine.AudioSource>>.Enumerator pDStack_90;

        if ((this.FLLIHNPKMPI) != (null))
        {
            auStack_c8 = this.FLLIHNPKMPI.GetEnumerator();
            pDStack_90 = auStack_c8;
            uVar3 = pDStack_90.MoveNext();
            while (uVar3)
            {
                auVar9 = pDStack_90.Current;
                auStack_a0 = auVar9;
                this_00 = auStack_a0.Value;
                iVar2 = this_00.Count;
                if ((0) < (iVar2))
                {
                    index = 0;
                    do
                    {
                        this_01 = this_00[index];
                        bVar1 = this_01 != null;
                        if (bVar1)
                        {
                            this_01.Stop();
                            bVar1 = this_01 != null;
                            if (bVar1)
                            {
                                pOVar4 = this_01.gameObject;
                                bVar1 = pOVar4 != null;
                                if (bVar1)
                                {
                                    pOVar4 = this_01.gameObject;
                                    Destroy(pOVar4);
                                }
                            }
                        }
                        index = (index) + (1);
                    } while ((index) < (iVar2));
                }
                this_00.Clear();
            }
            this.FLLIHNPKMPI.Clear();
            pTVar7 = this.JEKONGIHMLB;
            if ((pTVar7) != (null))
            {
                uVar6 = 0;
                while (true)
                {
                    if (((int)pTVar7.Length) <= ((int)uVar6))
                    {
                        break;
                    }
                    pTVar7 = this.JEKONGIHMLB;
                    pTVar7[(int)uVar6] = null;
                    pTVar7 = this.JEKONGIHMLB;
                    uVar6 = (uVar6) + (1);
                }
            }
            this.HCKKBEOGAJF.Clear();
        }
        return;
    }

    private void SceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        throw new NotImplementedException();
    }

    public AudioSource Play(GameDefine.SoundStr HFPOOEEPABJ)
    {
        Type OODOEANJMEG;
        bool bVar1;
        int iVar2;
        int uVar3;
        string PKGGIONMIEO;
        UPSceneManager pAVar4;
        string this_00;
        TableManager this_01;
        Stage this_02;
        RandomClass this_03;
        string this_04;
        AudioClip value;
        AudioSource this_05;
        float[] pSVar7;
        Dictionary<string, float> this_06;
        string pSVar8;
        int index;
        float fVar9;
        float fVar10;
        float fVar11;
        float fVar12;
        GameDefine.MapTableStr GStack_c8;

        bVar1 = string.IsNullOrEmpty(this.CLBEJIGFENF);
        if (!(bVar1))
        {
            iVar2 = this.CLBEJIGFENF.CompareTo(HFPOOEEPABJ.mTextID);
            if ((iVar2) == (0))
            {
                return null;
            }
        }
        fVar12 = HFPOOEEPABJ.mLimitOverlap;
        if ((0.0) < (fVar12))
        {
            bVar1 = this.HCKKBEOGAJF.ContainsKey(HFPOOEEPABJ.mTextID);
            if (bVar1)
            {
                fVar9 = Time.realtimeSinceStartup;
                fVar10 = this.HCKKBEOGAJF[HFPOOEEPABJ.mTextID];
                fVar11 = Time.timeScale;
                if ((((fVar9) - (fVar10)) * (fVar11)) <= ((fVar12) * (0.01)))
                {
                    return null;
                }
            }
            this_06 = this.HCKKBEOGAJF;
            pSVar8 = HFPOOEEPABJ.mTextID;
            fVar12 = Time.realtimeSinceStartup;
            this_06[pSVar8] = fVar12;
        }
        OODOEANJMEG = HFPOOEEPABJ.mType;
        PKGGIONMIEO = HFPOOEEPABJ.mListFileName[0];
        pAVar4 = UPSceneManager.Instance;
        if (((pAVar4._HHHPCDLDNOP_k__BackingField == UPSceneManager.SceneType.Battle) && ((HFPOOEEPABJ.mMapProperty) != (false))))
        {
            index = 0;
            while (true)
            {
                uVar3 = HFPOOEEPABJ.mListFileName.Count;
                if ((uVar3) <= (index))
                {
                    goto LAB_016b0120;
                }
                this_00 = HFPOOEEPABJ.mListFileName[index];
                this_01 = TableManager.Instance;
                this_02 = Stage.Instance;
                iVar2 = this_02.CurrentRoundIndex;
                GStack_c8 = this_01.GetMapTableByRound(iVar2);
                bVar1 = this_00.Contains(GStack_c8.mSoundSuffix);
                if (bVar1)
                {
                    break;
                }
                index = (index) + (1);
            }
            this_04 = HFPOOEEPABJ.mListFileName[index];
            PKGGIONMIEO = this_04;
        }
        else
        {
            pAVar4 = UPSceneManager.Instance;
            if (((pAVar4._HHHPCDLDNOP_k__BackingField == UPSceneManager.SceneType.Battle) && ((0) < (HFPOOEEPABJ.mUseRandom))))
            {
                this_03 = RandomClass.Instance;
                iVar2 = HFPOOEEPABJ.mListFileName.Count;
                iVar2 = this_03.Random_BaseInt(0, iVar2, false);
                this_04 = HFPOOEEPABJ.mListFileName[iVar2];
                PKGGIONMIEO = this_04;
            }
        }
    LAB_016b0120:
        value = LoadResource(PKGGIONMIEO, OODOEANJMEG);
        bVar1 = value == null;
        if (bVar1)
        {
            pSVar8 = string.Concat("UPSoundManager failed to load sound resource : ", PKGGIONMIEO);
            LogClass.DebugLogWarning(pSVar8, null);
            return null;
        }
        this_05 = this.GetSourceToUsage(OODOEANJMEG);
        bVar1 = this_05 != null;
        if (!(bVar1))
        {
            return this_05;
        }
        this_05.clip = value;
        this_05.loop = (HFPOOEEPABJ.mLoop) != (false);
        fVar12 = this.GetVolume(OODOEANJMEG);
        pSVar7 = this.BBIINCMALOD;
        this_05.volume = (fVar12) * (pSVar7[(int) OODOEANJMEG]);
        if ((HFPOOEEPABJ.mDelay) <= (0.0))
        {
            this_05.Play();
        }
        else
        {
            this_05.PlayDelayed((HFPOOEEPABJ.mDelay) * (0.01f));
        }
        if ((OODOEANJMEG) == (UPSoundManager.Type.Bg))
        {
            this.CLBEJIGFENF = HFPOOEEPABJ.mTextID;
            return this_05;
        }
        return this_05;
    }

    public AudioSource GetSourceToUsage(Type OMFLOJFMKNO)
    {
        bool bVar1;
        int iVar2;
        List<AudioSource> this_00;
        AudioSource pDVar3;
        object IPJKHGDPJFJ;
        GameObject this_01;
        string plVar5;
        string pSVar6;
        Type pUVar7;
        Transform[] pTVar8;
        Transform x;
        int index;
        Type local_48;
        Type local_44;

        local_44 = OMFLOJFMKNO;
        if (((this.FLLIHNPKMPI) != (null)) && FLLIHNPKMPI.Count != 0)
        {
            bVar1 = this.FLLIHNPKMPI.ContainsKey(OMFLOJFMKNO);
            if (bVar1)
            {
                this_00 = this.FLLIHNPKMPI[OMFLOJFMKNO];
                if (((this_00) != (null)) && this_00.Count != 0)
                {
                    if ((OMFLOJFMKNO) != (UPSoundManager.Type.Fx))
                    {
                        pDVar3 = this_00[0];
                        return pDVar3;
                    }
                    iVar2 = this_00.Count;
                    if ((0) < (iVar2))
                    {
                        index = 0;
                        do
                        {
                            pDVar3 = this_00[index];
                            bVar1 = pDVar3 != null;
                            if (bVar1)
                            {
                                pDVar3 = this_00[index];
                                bVar1 = pDVar3.isPlaying;
                                if (!(bVar1))
                                {
                                    pDVar3 = this_00[index];
                                    goto LAB_016b0680;
                                }
                            }
                            index = (index) + (1);
                            iVar2 = this_00.Count;
                        } while ((index) < (iVar2));
                    }
                    pDVar3 = null;
                LAB_016b0680:
                    bVar1 = pDVar3 == null;
                    if (!(bVar1))
                    {
                        return pDVar3;
                    }
                    pTVar8 = this.JEKONGIHMLB;
                    x = pTVar8[3];
                    bVar1 = x != null;
                    if (!(bVar1))
                    {
                        plVar5 = local_44.ToString();
                        if ((plVar5) != (null))
                        {
                            pSVar6 = string.Concat("UPSoundManager GetSourceToUsage source type issue : ", plVar5);
                            LogClass.DebugLogWarning(pSVar6, null);
                            return pDVar3;
                        }
                    }
                    this_01 = x.gameObject;
                    if ((this_01) != (null))
                    {
                        pDVar3 = this_01.AddComponent<AudioSource>();
                        this_00.Add(pDVar3);
                        return pDVar3;
                    }
                }
                LogClass.DebugLogWarning("UPSoundManager GetSourceToUsage error.", null);
            }
            else
            {
                local_48 = OMFLOJFMKNO;
                IPJKHGDPJFJ = local_48.ToString();
                pSVar6 = UtilityClass.StrFormat("UPSoundManager GetSourceToUsage error! use type[{0}]", IPJKHGDPJFJ);
                LogClass.DebugLogError(pSVar6, null);
            }
        }
        return null;
    }

    public void PlayFade(GameDefine.SoundStr HFPOOEEPABJ)
    {
        StartCoroutine(MusicFadeInOutAndPlay(HFPOOEEPABJ));
    }

    private IEnumerator MusicFadeInOutAndPlay(GameDefine.SoundStr HFPOOEEPABJ)
    {
        throw new NotImplementedException();
    }

    public AudioClip LoadResource(string PKGGIONMIEO, UPSoundManager.Type OODOEANJMEG)
    {
        return UPResourceManager.Instance.LoadResourceSound<AudioClip>(PKGGIONMIEO, OODOEANJMEG);
    }
}
