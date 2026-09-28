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

    public int mAttackableValue { get => _AMOOPFEDGGE_k__BackingField; set => _AMOOPFEDGGE_k__BackingField = value; }
    public int mAttackedValue { get => _BAOMKGILABH_k__BackingField; set => _BAOMKGILABH_k__BackingField = value; }
    public CharacterObj mCharObj { get => _HJFDJPOFPHH_k__BackingField; }
    public Vector2 V2Position { get => _LDFJLLMAGKE_k__BackingField; }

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
        EventDelegate.Set(pUVar4.onPress, DoPress);
        EventDelegate.Set(pUVar4.onRelease, DoRelease);
        EventDelegate.Set(pUVar4.onDragOut, DoDragOut);
        EventDelegate.Set(pUVar4.onLongTouch, this.DoLongTouch);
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

        _HJFDJPOFPHH_k__BackingField = EANLOPNHBIE;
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

    public void DoDragOut()
    {
        this.BBNHMPDKGLJ = true;
        return;
    }

    public void DoPress()
    {
        bool bVar1;
        UPTutorialManager pUVar2;

        this.CJOODFKECHI = false;
        this.BBNHMPDKGLJ = false;
        pUVar2 = UPTutorialManager.Instance;
        bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
        if (!(bVar1))
        {
            return;
        }
        pUVar2 = UPTutorialManager.Instance;
        pUVar2.PressStart();
        return;
    }

    public void DoRelease()
    {
        eSTATE arg1;
        Vector2 arg3;
        bool bVar2;
        UPTutorialManager pUVar3;
        UIManager this_00;
        UI_Ready_Mouse this_01;
        CharacterObj GStack_110;

        if ((this.CJOODFKECHI) == (false))
        {
            if ((this.BBNHMPDKGLJ) == (false))
            {
                pUVar3 = UPTutorialManager.Instance;
                bVar2 = pUVar3.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
                if (bVar2)
                {
                    pUVar3 = UPTutorialManager.Instance;
                    pUVar3.PressCancel();
                }
                pUVar3 = UPTutorialManager.Instance;
                bVar2 = pUVar3.IsInputType(Tutorial.Enum.InputType.Click, string.Empty);
                var this_02 = KGECGOAFJJP;
                if ((bVar2) && this_02 != null)
                {
                    arg1 = this.MCBJDKFFOAN;
                    arg3 = this._LDFJLLMAGKE_k__BackingField;
                    GStack_110 = this._HJFDJPOFPHH_k__BackingField;
                    this_02.Invoke(arg1, GStack_110, arg3);
                }
            }
        }
        else
        {
            pUVar3 = UPTutorialManager.Instance;
            bVar2 = pUVar3.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
            if (bVar2)
            {
                this_00 = UIManager.Instance;
                this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Ready_Mouse) as UI_Ready_Mouse;
                bVar2 = this_01 != null;
                if (bVar2)
                {
                    this_01.ReleaseChar();
                }
            }
        }
        return;
    }

    public void OffRange()
    {
        if ((this.ADNDGLILJEE) != (null))
        {
            this.ADNDGLILJEE.Invoke();
            return;
        }
        return;
    }

    public void SetBuff(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        ECHAR_ATTACK_RANGE_TYPE GVar2;
        int iVar3;
        GameObject BGPFPBHEKJL;
        GameObject this_00;
        GameObject x;
        GameInfo pGVar4;
        TableManager pTVar5;
        Transform pTVar6;
        CharacterTableStr GStack_268;
        SkillTableStr GStack_1b0;
        StageStr auStack_148;

        pTVar6 = this.OCIHMHEPNIP;
        bVar1 = pTVar6 != null;
        if (!(bVar1))
        {
            return;
        }
        pTVar6 = this.FNLPIACCBKL;
        bVar1 = pTVar6 != null;
        if (!(bVar1))
        {
            return;
        }
        BGPFPBHEKJL = this.OCIHMHEPNIP.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = this.FNLPIACCBKL.gameObject;
        UtilityClass.SetActiveSafe(this_00, false);
        bVar1 = IsValidChapter(this.LJOGAMDNDGB);
        if (bVar1)
        {
            pTVar6 = this.OCIHMHEPNIP;
            x = pTVar6.gameObject;
        }
        else
        {
            bVar1 = IsValidChapter(this.AHMENNHKNGP);
            if (bVar1)
            {
                pTVar6 = this.FNLPIACCBKL;
                x = pTVar6.gameObject;
            } else
            {
                x = null;
            }
        }
        bVar1 = x != null;
        if (bVar1)
        {
            pGVar4 = GameInfo.Instance;
            auStack_148 = pGVar4.CurrentStage;
            if ((auStack_148.mStageSkillTableID) != (0))
            {
                pTVar5 = TableManager.Instance;
                pGVar4 = GameInfo.Instance;
                auStack_148 = pGVar4.CurrentStage;
                GStack_1b0 = pTVar5.GetSkillTable(auStack_148.mStageSkillTableID);
                pTVar5 = TableManager.Instance;
                GStack_268 = pTVar5.GetCharacterTable(EANLOPNHBIE.mID);
                pTVar5 = TableManager.Instance;
                GVar2 = pTVar5.GetAttackRangeType(GStack_268.mAttackRangeTableID);
                iVar3 = GStack_1b0.mLevelDataList.Count;
                if ((0) < (iVar3))
                {
                    var auStack_148_sk = GStack_1b0.mLevelDataList[0];
                    switch (auStack_148_sk.mTargetTypeEnum)
                    {
                        case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_ROOK:
                            if (GVar2 != ECHAR_ATTACK_RANGE_TYPE.ROOK)
                            {
                                return;
                            }
                            break;
                        case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_BISHIP:
                            if (GVar2 != ECHAR_ATTACK_RANGE_TYPE.BISHOP)
                            {
                                return;
                            }
                            break;
                        case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_KING:
                            if (GVar2 != ECHAR_ATTACK_RANGE_TYPE.KING)
                            {
                                return;
                            }
                            break;
                        case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_KNIGHT:
                            if (GVar2 != ECHAR_ATTACK_RANGE_TYPE.KNIGHT)
                            {
                                return;
                            }
                            break;
                        case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_QUEEN:
                            if (GVar2 != ECHAR_ATTACK_RANGE_TYPE.QUEEN)
                            {
                                return;
                            }
                            break;
                        default:
                            return;
                    }
                    UtilityClass.SetActiveSafe(x, true);
                }
            }
        }
        return;
    }

    public bool IsValidChapter(List<int> CBNALDNADCI)
    {
        int iVar1;
        int iVar2;
        GameInfo this_00;
        int index;
        ChapterStr local_d8;

        index = 0;
        do
        {
            iVar2 = CBNALDNADCI.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            this_00 = GameInfo.Instance;
            local_d8 = this_00.CurrentChapter;
            iVar1 = local_d8.mID;
            iVar2 = CBNALDNADCI[index];
            index = (index) + (1);
        } while ((iVar1) != (iVar2));
        return true;
    }

    public void SetChainDisable(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject pOVar2;

        if (HMJKFJGNEOP)
        {
            pOVar2 = this.DACMHDIKLMA;
            bVar1 = pOVar2 != null;
            if (bVar1)
            {
                this.DACMHDIKLMA.SetActive(false);
            }
        }
        pOVar2 = this.NBCHCEKHCNA;
        bVar1 = pOVar2 != null;
        if (bVar1)
        {
            this.NBCHCEKHCNA.SetActive(HMJKFJGNEOP);
            return;
        }
        return;
    }

    public void SetChainEnable(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject pOVar3;
        TweenAlpha[] pTVar4;
        TweenColor x;
        uint uVar5;

        if (HMJKFJGNEOP)
        {
            pOVar3 = this.NBCHCEKHCNA;
            bVar1 = pOVar3 != null;
            if (bVar1)
            {
                this.NBCHCEKHCNA.SetActive(false);
            }
        }
        pOVar3 = this.DACMHDIKLMA;
        bVar1 = pOVar3 != null;
        if (!(bVar1))
        {
            return;
        }
        bVar1 = this.DACMHDIKLMA.activeSelf;
        pTVar4 = JDNFNKALGKL;
        if ((!(bVar1)) && pTVar4 != null)
        {
            uVar5 = 0;
            while (true)
            {
                if ((pTVar4.Length) <= (uVar5))
                {
                    break;
                }
                pTVar4 = this.JDNFNKALGKL;
                pTVar4[uVar5].ResetToBeginning();
                pTVar4 = this.JDNFNKALGKL;
                pTVar4[uVar5].PlayForward();
                pTVar4 = this.JDNFNKALGKL;
                uVar5 = (uVar5) + (1);
            }
        }
        x = this.JJMIGCDLDIC;
        bVar1 = x != null;
        if (bVar1)
        {
            this.JJMIGCDLDIC.ResetToBeginning();
        }
        this.DACMHDIKLMA.SetActive(HMJKFJGNEOP);
        return;
    }

    public void SetInAttackRange(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.PCOGMOHJNCL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

    public void SetSlotImage(Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        WorldBossManager pWVar2;
        Transform pTVar3;
        UISprite DPFHDENNANA;
        UISprite LANCPEDDNNO;
        UISprite LHJCGIFPEEC;

        pWVar2 = WorldBossManager.Instance;
        bVar1 = pWVar2.IsWorldBossChapter();
        if (!(bVar1))
        {
            return;
        }
        pWVar2 = WorldBossManager.Instance;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("EmptySlot");
        DPFHDENNANA = pTVar3.GetComponent<UISprite>();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("EmptySlot_Dimmed");
        LANCPEDDNNO = pTVar3.GetComponent<UISprite>();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Icon_Touch");
        LHJCGIFPEEC = pTVar3.GetComponent<UISprite>();
        pWVar2.SetSlotImage(POPOPJDMDDO, DPFHDENNANA, LANCPEDDNNO, LHJCGIFPEEC);
        return;
    }

    public void ShowRange(CharacterObj EANLOPNHBIE)
    {
        if ((this.GGDKKKEJLNG) != (null))
        {
            this.GGDKKKEJLNG.Invoke(EANLOPNHBIE.mID, this._LDFJLLMAGKE_k__BackingField, 0);
            return;
        }
        return;
    }

    public void SetState(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL)
    {
        bool uVar3;
        GameObject pGVar5;


        this.MCBJDKFFOAN = DJGCFHHJPLL;
        pGVar5 = this.FGONILJPICI;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pGVar5 = this.JAMFDIBFMHH.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pGVar5 = this.JGOGEBFFKEL.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        UtilityClass.SetActiveSafe(this.LFEOMOLLPPE, false);
        pGVar5 = this.AIFIGKEINLH.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        switch (DJGCFHHJPLL)
        {
            case eSTATE.NORMAL:
                pGVar5 = this.LFEOMOLLPPE;
                UtilityClass.SetActiveSafe(pGVar5, true);
                this.ALGIGNHGBNP.Play();
                break;
            case eSTATE.NORMAL_MAX:
                this.ALGIGNHGBNP.Play();
                break;
            case eSTATE.PLACE:
                pGVar5 = this.JAMFDIBFMHH.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, true);
                this.JAMFDIBFMHH.tweenFactor = 0.0f;
                pGVar5 = this.LFEOMOLLPPE;
                UtilityClass.SetActiveSafe(pGVar5, true);
                break;
            case eSTATE.CHANGE:
                pGVar5 = this.JGOGEBFFKEL.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, true);
                this.JGOGEBFFKEL.ResetToBeginning();
                this.JGOGEBFFKEL.PlayForward();
                break;
            case eSTATE.SELECTED:
                pGVar5 = this.FGONILJPICI;
                UtilityClass.SetActiveSafe(pGVar5, true);
                break;
            case eSTATE.WAIT_LEADER:
                var auStack_100 = this._HJFDJPOFPHH_k__BackingField;
                uVar3 = auStack_100.Equals(new CharacterObj());
                if (!uVar3)
                {
                    pGVar5 = this.AIFIGKEINLH.gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, true);
                    this.AIFIGKEINLH.Play(true);
                }
                break;
        }
        return;
    }

    public void DoLongTouch()
    {
        CharacterObj pGVar1;
        Vector2 arg3;
        bool bVar3;
        GameDefine.ESTAGE_TYPE GVar4;
        GameInfo this_00;
        UPTutorialManager this_01;
        bool uVar7;
        UIManager this_02;
        UI_Ready_Mouse this_03;
        Base_UI_Ready pBVar11;
        CharacterObj GStack_290;
        CharacterObj GStack_110;

        this_00 = GameInfo.Instance;
        GVar4 = this_00.GetStageType();
        if ((GVar4 != ESTAGE_TYPE.REALTIME_PVP_STAGE) && ((this.BBNHMPDKGLJ) == (false)))
        {
            this.CJOODFKECHI = true;
            this_01 = UPTutorialManager.Instance;
            bVar3 = this_01.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
            if (bVar3)
            {
                pGVar1 = this._HJFDJPOFPHH_k__BackingField;
                var auStack_1d0 = pGVar1;
                uVar7 = auStack_1d0.Equals(new CharacterObj());
                if (!uVar7)
                {
                    pBVar11 = this.BNJCHBHPJIJ;
                    bVar3 = pBVar11 != null;
                    if (bVar3)
                    {
                        pBVar11 = this.BNJCHBHPJIJ;
                        pBVar11.ClearSeletedChar();
                    }
                    var this_04 = this.KGECGOAFJJP;
                    if ((this_04) != (null))
                    {
                        var arg1 = this.MCBJDKFFOAN;
                        arg3 = this._LDFJLLMAGKE_k__BackingField;
                        GStack_110 = pGVar1;
                        this_04.Invoke(arg1, GStack_110, arg3);
                    }
                    this_02 = UIManager.Instance;
                    this_03 = this_02.GetSubUI(UIManager.eSUB_UI.UI_Ready_Mouse) as UI_Ready_Mouse;
                    bVar3 = this_03 != null;
                    if (bVar3)
                    {
                        GStack_110 = pGVar1;
                        GStack_290 = GStack_110;
                        this_03.PickCharObj(GStack_290);
                    }
                }
            }
        }
        return;
    }

    public void ReleaseMouse(CharacterObj EANLOPNHBIE)
    {
        Vector2 arg3;
        bool uVar3;
        CharacterObj GStack_110;

        var auStack_1d0 = this._HJFDJPOFPHH_k__BackingField;
        GStack_110 = EANLOPNHBIE;
        uVar3 = auStack_1d0.Equals(GStack_110);
        if (uVar3)
        {
            if (this.BNJCHBHPJIJ != null)
            {
                BNJCHBHPJIJ.ClearSeletedChar();
            }
            return;
        }
        var this_00 = this.KGECGOAFJJP;
        if ((this_00) != (null))
        {
            var arg1 = this.MCBJDKFFOAN;
            arg3 = this._LDFJLLMAGKE_k__BackingField;
            GStack_110 = this._HJFDJPOFPHH_k__BackingField;
            this_00.Invoke(arg1, GStack_110, arg3);
        }
        return;
    }
}