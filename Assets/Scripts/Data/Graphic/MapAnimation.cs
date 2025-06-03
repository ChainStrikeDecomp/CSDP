using System;
using System.Collections.Generic;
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

    public MapAnimation()
    {
        throw new NotImplementedException();
    }
}