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
        pSVar1 = new float[5];
        // TODO: this should be initializing using data from DAT_04380060(?)
        //RuntimeHelpers_InitializeArray_1((Array)pSVar1, DAT_04380060);
        this.BBIINCMALOD = pSVar1;
        this.CLBEJIGFENF = String.Empty;
        this_00 = new();
        this.HCKKBEOGAJF = this_00;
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
}
