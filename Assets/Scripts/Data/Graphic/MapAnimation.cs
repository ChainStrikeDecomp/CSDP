using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapAnimation : MonoBehaviour
{
    private List<Animator> AGFBKBCOHON;
    private EMAP_ANIM_STATE AGIGKBCNFEH;
    private List<EffectData> KGMOLOHHAEF;
    private List<EffectData> GAHFPBNBBHN;
    private List<EffectData> HFGPPCLLPIB;
    private List<EffectData> PFCNNPOBOHE;

    public enum EMAP_ANIM_STATE
    {
        None = 0,
        Stand = 1,
        Begin = 2,
        Loop = 3,
        End = 4
    }

    public enum EMAP_ANIM_TYPE
    {
        NONE = 0,
        STAND = 1,
        START = 2,
        LOOP = 3,
        END = 4
    }

    public void Init(List<Animator> BGBLDIJEEIA, List<EffectData> FPPFEBCGKKC, List<EffectData> DNEAPLDNMEM, List<EffectData> CEAHOOOPGDC, List<EffectData> COFINJJJLAO)
    {
        int iVar1;
        IEnumerator routine;

        this.AGFBKBCOHON = BGBLDIJEEIA;
        iVar1 = BGBLDIJEEIA.Count;
        if ((0) < (iVar1))
        {
            this.KGMOLOHHAEF = FPPFEBCGKKC;
            this.GAHFPBNBBHN = DNEAPLDNMEM;
            this.AGIGKBCNFEH = EMAP_ANIM_STATE.Stand;
            this.HFGPPCLLPIB = CEAHOOOPGDC;
            this.PFCNNPOBOHE = COFINJJJLAO;
            routine = this.FSM();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public IEnumerator FSM()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        EMAP_ANIM_STATE piVar1;
        int iVar2;
        bool uVar5;
        string methodName;
        Coroutine pCVar7;
        int iVar8;
        MapAnimation this_00;

        while (true)
        {
            iVar2 = DKPPOLODFOJ;
            this_00 = this;
            if ((iVar2) == (2))
            {
                DKPPOLODFOJ = -(1);
                piVar1 = this_00.AGIGKBCNFEH;
                uVar5 = piVar1.Equals(EMAP_ANIM_STATE.None);
                if (!uVar5)
                {
                    methodName = piVar1.ToString();
                    pCVar7 = this_00.StartCoroutine(methodName);
                    iVar8 = 1;
                    HNDLHAEMIJF = pCVar7;
                    DKPPOLODFOJ = iVar8;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar2) != (1))
                {
                    if ((iVar2) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    piVar1 = this_00.AGIGKBCNFEH;
                    uVar5 = piVar1.Equals(EMAP_ANIM_STATE.None);
                    if (!uVar5)
                    {
                        methodName = piVar1.ToString();
                        pCVar7 = this_00.StartCoroutine(methodName);
                        iVar8 = 1;
                        HNDLHAEMIJF = pCVar7;
                        DKPPOLODFOJ = iVar8;
                        yield return HNDLHAEMIJF; continue;
                    }
                    pCVar7 = null;
                    iVar8 = 2;
                    HNDLHAEMIJF = pCVar7;
                    DKPPOLODFOJ = iVar8;
                    yield return HNDLHAEMIJF; continue;
                }
                DKPPOLODFOJ = -(1);
            }
            pCVar7 = null;
            iVar8 = 2;
            HNDLHAEMIJF = pCVar7;
            DKPPOLODFOJ = iVar8;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void GotoState_End()
    {
        int iVar1;

        iVar1 = this.AGFBKBCOHON.Count;
        if ((0) < (iVar1))
        {
            this.AGIGKBCNFEH = EMAP_ANIM_STATE.End;
        }
        return;
    }

    public void GotoState_Start()
    {
        int iVar1;

        iVar1 = this.AGFBKBCOHON.Count;
        if ((0) < (iVar1))
        {
            this.AGIGKBCNFEH = EMAP_ANIM_STATE.Begin;
        }
        return;
    }

    public void Awake()
    {
        List<Animator> this_00;

        this_00 = new();
        this.AGFBKBCOHON = this_00;
        this.AGIGKBCNFEH = 0;
        return;
    }

    public void OnDestroy()
    {
        this.AGFBKBCOHON.Clear();
        this.KGMOLOHHAEF.Clear();
        this.GAHFPBNBBHN.Clear();
        this.HFGPPCLLPIB.Clear();
        this.PFCNNPOBOHE.Clear();
        return;
    }
}