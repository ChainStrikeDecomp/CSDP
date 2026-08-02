using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static UPResourceManager;

public class BaseStoryUI : MonoBehaviour
{
    private Queue<GameDefine.StoryTableStr> NOLECACLPFK;
    private Dictionary<string, UnityEngine.Object> KHJEIGOKPEN;
    private Transform _LIKDLNEJFCK_k__BackingField;
    private GameObject _FKAMOBGOFLJ_k__BackingField;

    public Transform TrRoot
    {
        get => _LIKDLNEJFCK_k__BackingField;
        set => _LIKDLNEJFCK_k__BackingField = value;
    }

    public GameObject GoBase
    {
        get => _FKAMOBGOFLJ_k__BackingField;
        set => _FKAMOBGOFLJ_k__BackingField = value;
    }

    public bool IsLastStep
    {
        get => NOLECACLPFK.Count == 0;
    }

    public BaseStoryUI()
    {
        Queue<StoryTableStr> this_00;
        Dictionary<string, UnityEngine.Object> this_01;

        this_00 = new();
        this.NOLECACLPFK = this_00;
        this_01 = new();
        this.KHJEIGOKPEN = this_01;
    }

    public void Skip()
    {
        this.NOLECACLPFK.Clear();
        this.Next();
        return;
    }


    public void Next()
    {
        int iVar1;
        StoryTableStr auStack_120;
        StoryTableStr GStack_d0;
        StoryTableStr auStack_80;

        SoundHelper.Stop(UPSoundManager.Type.Voice);
        iVar1 = this.NOLECACLPFK.Count;
        if ((iVar1) < (1))
        {
            this.Release();
            return;
        }
        GStack_d0 = this.NOLECACLPFK.Dequeue();
        auStack_120 = GStack_d0;
        auStack_80 = auStack_120;
        Show(auStack_80);
        return;
    }


    public void Init(Transform EEEDHJHDAME, List<StoryTableStr> NPCGMCIPLPE)
    {
        bool bVar1;
        int iVar2;
        GameObject BGPFPBHEKJL;
        GameObject x;
        int index;
        Queue<StoryTableStr> this_00;
        StoryTableStr GStack_f0;
        StoryTableStr GStack_a0;

        this._LIKDLNEJFCK_k__BackingField = EEEDHJHDAME;
        this.NOLECACLPFK.Clear();
        index = 0;
        while (true)
        {
            iVar2 = NPCGMCIPLPE.Count;
            if ((iVar2) <= (index))
            {
                this.Prepare();
                x = this._FKAMOBGOFLJ_k__BackingField;
                bVar1 = x != null;
                if (bVar1)
                {
                    BGPFPBHEKJL = this._FKAMOBGOFLJ_k__BackingField;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                }
                return;
            }
            this_00 = this.NOLECACLPFK;
            GStack_f0 = NPCGMCIPLPE[index];
            if ((this_00) == (null))
            {
                break;
            }
            GStack_a0 = GStack_f0;
            this_00.Enqueue(GStack_a0);
            index = (index) + (1);
        }
    }

    public void Run()
    {
        int iVar1;
        StoryTableStr auStack_120;
        StoryTableStr GStack_d0;
        StoryTableStr auStack_80;

        SoundHelper.Stop(UPSoundManager.Type.Voice);
        iVar1 = this.NOLECACLPFK.Count;
        if ((iVar1) < (1))
        {
            this.Release();
            return;
        }
        GStack_d0 = this.NOLECACLPFK.Dequeue();
        auStack_120 = GStack_d0;
        auStack_80 = auStack_120;
        this.Show(auStack_80);
        return;
    }

    public virtual void Prepare()
    {
        return;
    }

    public void Release()
    {
        bool bVar1;
        UIManager this_00;
        GameObject x;
        GameObject BGPFPBHEKJL;

        x = this._FKAMOBGOFLJ_k__BackingField;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this._FKAMOBGOFLJ_k__BackingField;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            this._FKAMOBGOFLJ_k__BackingField = null;
        }
        this.NOLECACLPFK.Clear();
        this.KHJEIGOKPEN.Clear();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Story);
        return;
    }

    public virtual void Show(StoryTableStr HHHAAPFAKPI)
    {
        return;
    }

    protected T Load<T>(string BDNEBCDDBPH, string IBNNNEKJJJF)
        where T : UnityEngine.Object
    {
        bool bVar1;
        string pSVar2;
        T pGVar3;

        bVar1 = BDNEBCDDBPH.Contains("{0}");
        if ((!(bVar1)) || string.IsNullOrEmpty(IBNNNEKJJJF))
        {
            return null;
        }
        pSVar2 = UtilityClass.StrFormat(BDNEBCDDBPH, IBNNNEKJJJF);
        pGVar3 = Load<T>(pSVar2);
        return pGVar3;
    }

    protected T Load<T>(string LINDDAOIJNK)
        where T : UnityEngine.Object
    {
        bool bVar1;
        UPResourceManager pAVar2;
        T value;
        T pUVar3;

        bVar1 = this.KHJEIGOKPEN.ContainsKey(LINDDAOIJNK);
        if (!(bVar1))
        {
            pAVar2 = UPResourceManager.Instance;
            value = pAVar2.LoadResource<T>(LINDDAOIJNK, null, -1, null, UPSoundManager.Type.None);
            bVar1 = value != null;
            if (!(bVar1))
            {
                return null;
            }
            this.KHJEIGOKPEN[LINDDAOIJNK] = value;
        }
        pUVar3 = this.KHJEIGOKPEN[LINDDAOIJNK] as T;
        return pUVar3;
    }
}