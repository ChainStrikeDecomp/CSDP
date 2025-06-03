using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;

public class UI_Ready_Arrangement_Slot_MyCharacter : MonoBehaviour
{
    private Base_UI_Ready BNJCHBHPJIJ;
    private TweenRotation JGOGEBFFKEL;
    private TweenAlpha JAMFDIBFMHH;
    private UPSpriteAnimation ALGIGNHGBNP;
    private GameObject FGONILJPICI;
    private GameObject LMHBIBGAHEG;
    private TweenAlpha GECOLIOMDJB;
    private GameObject DNCBDDENBMJ;
    private UI_PortraitInfo LHALJGKIHAE;
    private UIPlayTween AIFIGKEINLH;
    private eSTATE MCBJDKFFOAN;
    private bool CJOODFKECHI;
    private GameObject LFEOMOLLPPE;
    private GameObject PCOGMOHJNCL;
    private GameObject FGCHDIEHLPN;
    private Transform OCIHMHEPNIP;
    private Transform FNLPIACCBKL;
    private GameObject DACMHDIKLMA;
    private GameObject NBCHCEKHCNA;
    private TweenColor JJMIGCDLDIC;
    private TweenAlpha[] JDNFNKALGKL;
    private Action<eSTATE, GameDefine.CharacterObj, Vector2> KGECGOAFJJP;
    private Action<int, Vector2, GameDefine.EDIRECTION> GGDKKKEJLNG;
    private Action ADNDGLILJEE;
    private readonly List<int> LJOGAMDNDGB;
    private readonly List<int> AHMENNHKNGP;
    private bool BBNHMPDKGLJ;
    private GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;
    private Vector2 _LDFJLLMAGKE_k__BackingField;
    private int _AMOOPFEDGGE_k__BackingField;
    private int _BAOMKGILABH_k__BackingField;

    public enum eSTATE
    {
        NORMAL = 0,
        NORMAL_MAX = 1,
        PLACE = 2,
        CHANGE = 3,
        SELECTED = 4,
        WAIT_LEADER = 5
    }

    public UI_Ready_Arrangement_Slot_MyCharacter()
    {
        List<int> pLVar1;

        pLVar1 = new();
        if ((pLVar1) != (null))
        {
            pLVar1.Add(0xab);
            pLVar1.Add(0xac);
            pLVar1.Add(0xad);
            pLVar1.Add(0xae);
            pLVar1.Add(0xaf);
            this.LJOGAMDNDGB = pLVar1;
            pLVar1 = new();
            pLVar1.Add(0xb4);
            this.AHMENNHKNGP = pLVar1;
            return;
        }
    }
}