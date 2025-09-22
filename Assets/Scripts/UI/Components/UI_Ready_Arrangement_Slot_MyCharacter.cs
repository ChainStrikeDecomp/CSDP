using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;
using static EventDelegate;
using static GameDefine;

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

    public void Init(Base_UI_Ready GOGJNHKEJCM, Vector2 POPOPJDMDDO, Action<eSTATE, CharacterObj, Vector2> NNKJNLIBJIB, Action<int, Vector2, EDIRECTION> OLILNLMFBCB, Action LMOAIJNKMDM, string PKJKDCOPGEO)
    {
        bool bVar1;
        GameObject pGVar2;
        Transform pTVar3;
        UIEventTrigger pUVar4;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UI_PortraitInfo this_02;
        TweenAlpha pTVar5;
        TweenRotation this_03;
        TweenColor pTVar7;
        TweenAlpha[] pTVar8;

        pGVar2 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        this.BNJCHBHPJIJ = GOGJNHKEJCM;
        this.KGECGOAFJJP = NNKJNLIBJIB;
        this.GGDKKKEJLNG = OLILNLMFBCB;
        this.ADNDGLILJEE = LMOAIJNKMDM;
        this._LDFJLLMAGKE_k__BackingField.x = POPOPJDMDDO.x;
        this._LDFJLLMAGKE_k__BackingField.y = POPOPJDMDDO.y;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Member/Effect_slotlight");
        var pUVar4_ups = pTVar3.GetComponent<UPSpriteAnimation>();
        this.ALGIGNHGBNP = pUVar4_ups;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Member/Selecting");
        pGVar2 = pTVar3.gameObject;
        this.FGONILJPICI = pGVar2;
        bVar1 = string.IsNullOrEmpty(PKJKDCOPGEO);
        pTVar3 = this.transform;
        if (bVar1)
        {
            PKJKDCOPGEO = "Member/Selecting/Btn_Clear";
        }
        pTVar3 = pTVar3.Find(PKJKDCOPGEO);
        pGVar2 = pTVar3.gameObject;
        this.LMHBIBGAHEG = pGVar2;
        pTVar3 = pGVar2.transform;
        pTVar3 = pTVar3.Find("Label");
        this_00 = pTVar3.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("common0020");
        this_00.text = LNENGBAHBKI;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("InAttackRange");
        pGVar2 = pTVar3.gameObject;
        this.PCOGMOHJNCL = pGVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Member/Common_CharacterInfo");
        pGVar2 = pTVar3.gameObject;
        this_02 = pGVar2.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_02;
        this_02.Init();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Member/Effect_touch_pixed");
        pTVar5 = pTVar3.GetComponent<TweenAlpha>();
        this.GECOLIOMDJB = pTVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Icon_Change");
        this_03 = pTVar3.GetComponent<TweenRotation>();
        this.JGOGEBFFKEL = this_03;
        pGVar2 = this_03.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Icon_Touch");
        pTVar5 = pTVar3.GetComponent<TweenAlpha>();
        this.JAMFDIBFMHH = pTVar5;
        pGVar2 = pTVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Leader_Select");
        var pUVar4_upt = pTVar3.GetComponent<UIPlayTween>();
        this.AIFIGKEINLH = pUVar4_upt;
        pGVar2 = pUVar4_upt.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Member");
        pGVar2 = pTVar3.gameObject;
        this.DNCBDDENBMJ = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pUVar4 = this.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar4.onPress, UI_Ready_Arrangement_Slot_MyCharacter_DoPress);
        EventDelegate.Set(pUVar4.onRelease, UI_Ready_Arrangement_Slot_MyCharacter_DoRelease);
        EventDelegate.Set(pUVar4.onDragOut, UI_Ready_Arrangement_Slot_MyCharacter_DoDragOut);
        // TODO: longTouch?
        //EventDelegate.Set(pUVar4.onLongTouch, UI_Ready_Arrangement_Slot_MyCharacter_DoLongTouch);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("EmptySlot");
        pGVar2 = pTVar3.gameObject;
        this.LFEOMOLLPPE = pGVar2;
        pTVar3 = this.transform;
        if ((pTVar3) != (null))
        {
            pTVar3 = pTVar3.Find("Leader");
            pGVar2 = pTVar3.gameObject;
            this.FGCHDIEHLPN = pGVar2;
            pTVar3 = pGVar2.transform;
            UIUtilityClass.SetTextImageSprite(pTVar3);
            UtilityClass.SetActiveSafe(this.FGCHDIEHLPN, false);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Group_StageEffect/Label_Buff");
            this.OCIHMHEPNIP = pTVar3;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Group_StageEffect/Label_Debuff");
            this.FNLPIACCBKL = pTVar3;
            this.SetSlotImage(POPOPJDMDDO);
            pTVar3 = this.transform;
            if ((pTVar3) != (null))
            {
                pTVar3 = pTVar3.Find("Group_ChainSkill");
                bVar1 = pTVar3 != null;
                if (bVar1)
                {
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("Group_ChainSkill");
                    pGVar2 = pTVar3.gameObject;
                    pGVar2.SetActive(true);
                }
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Group_ChainSkill/Group_Enable");
                bVar1 = pTVar3 != null;
                if (bVar1)
                {
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("Group_ChainSkill/Group_Enable");
                    pGVar2 = pTVar3.gameObject;
                    this.DACMHDIKLMA = pGVar2;
                }
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Group_ChainSkill/Group_Disable");
                bVar1 = pTVar3 != null;
                if (bVar1)
                {
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("Group_ChainSkill/Group_Disable");
                    pGVar2 = pTVar3.gameObject;
                    this.NBCHCEKHCNA = pGVar2;
                }
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Group_ChainSkill/Group_Enable/Icon_Chain");
                bVar1 = pTVar3 != null;
                if (bVar1)
                {
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("Group_ChainSkill/Group_Enable/Icon_Chain");
                    pTVar7 = pTVar3.GetComponent<TweenColor>();
                    this.JJMIGCDLDIC = pTVar7;
                }
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Group_ChainSkill/Group_Enable");
                bVar1 = pTVar3 != null;
                if (bVar1)
                {
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("Group_ChainSkill/Group_Enable");
                    pTVar8 = pTVar3.GetComponentsInChildren<TweenAlpha>();
                    this.JDNFNKALGKL = pTVar8;
                }
                this.SetChainEnable(false);
                this.SetChainDisable(false);
                return;
            }
        }
    }

    public void SetCharacter(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        bool uVar5;
        Transform pTVar7;
        GameObject pGVar8;
        UI_PortraitInfo this_00;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;
        CharacterObj aEStack_110;

        aEStack_110 = new();
        uVar5 = EANLOPNHBIE.Equals(aEStack_110);
        pGVar8 = this.DNCBDDENBMJ;
        if (!uVar5)
        {
            UtilityClass.SetActiveSafe(pGVar8, true);
            pGVar8 = this.GECOLIOMDJB.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            this.GECOLIOMDJB.ResetToBeginning();
            this.GECOLIOMDJB.PlayForward();
            UtilityClass.SetActiveSafe(this.FGONILJPICI, false);
            this_00 = this.LHALJGKIHAE;
            aEStack_110 = this._HJFDJPOFPHH_k__BackingField;
            GStack_1d0 = aEStack_110;
            this_00.SetData(GStack_1d0, GameDefine.EPARTY_TYPE.USER, null);
            UtilityClass.SetActiveSafe(this.LMHBIBGAHEG, (EANLOPNHBIE.mChar_type) == EPvPCharacterType.NONE);
            GStack_290 = EANLOPNHBIE;
            this.SetBuff(GStack_290);
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar8, false);
            pTVar7 = this.OCIHMHEPNIP;
            bVar2 = pTVar7 != null;
            if (bVar2)
            {
                pGVar8 = this.OCIHMHEPNIP.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
            pTVar7 = this.FNLPIACCBKL;
            bVar2 = pTVar7 != null;
            if (bVar2)
            {
                pGVar8 = this.FNLPIACCBKL.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
        }
        this.SetChainEnable(false);
        this.SetChainDisable(false);
        return;
    }

    public void SetLeader(bool PFABIGAOLPM)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.FGCHDIEHLPN;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, PFABIGAOLPM);
        return;
    }

}