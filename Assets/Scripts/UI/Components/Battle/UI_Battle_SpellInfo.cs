using UnityEngine;
using static GameDefine;

public class UI_Battle_SpellInfo : MonoBehaviour
{
    private UILabel IJNGANLJIPE;
    private TweenAlpha CJFHKOCHLFA;
    private readonly int OGEHMFJEOAK;

    public void OnDisable()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.CJFHKOCHLFA.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public UI_Battle_SpellInfo()
    {
        OGEHMFJEOAK = 60653;
    }

    public void Init()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TweenAlpha this_00;
        GameObject BGPFPBHEKJL;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Spells info/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.IJNGANLJIPE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Spells info");
        this_00 = pTVar1.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = this_00;
        this_00.enabled = false;
        BGPFPBHEKJL = this.CJFHKOCHLFA.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void FadeOut()
    {
        this.CJFHKOCHLFA.PlayForward();
        return;
    }

    public void SetData(AppliedSpellStr JKAPBKMDFHI)
    {
        int iVar1;
        int b;
        ESPELL_FUNCTION_TYPE uVar2;
        ESPELL_TYPE sVar3;
        bool bVar4;
        int iVar5;
        GameObject BGPFPBHEKJL;
        string BCLIJBDDECA;
        TableManager pTVar6;
        string ppSVar7;
        UILabel this_00;
        string pSVar8;
        int iStack_44;
        string IBCMBJBAJOD;

        BGPFPBHEKJL = this.CJFHKOCHLFA.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.CJFHKOCHLFA.ResetToBeginning();
        this.CJFHKOCHLFA.enabled = false;
        iVar1 = JKAPBKMDFHI.mSpellInfo.mChangeValue01;
        uVar2 = JKAPBKMDFHI.mSpellInfo.mFunctionTypeEnum;
        if ((iVar1 - 2) >= 0 && (iVar1 - 2) < 98 && ((JKAPBKMDFHI.mSpellInfo.mCategoryTypeEnum02) != ESPELL_CATEGORY_TYPE_02.SKIP_DAMAGE_CALCULATE_SOME) && uVar2 != ESPELL_FUNCTION_TYPE.FUNCTION_7 && uVar2 != ESPELL_FUNCTION_TYPE.FUNCTION_9)
        {
            if ((uVar2) != ESPELL_FUNCTION_TYPE.FUNCTION_15)
            {
                sVar3 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                if ((sVar3) == ESPELL_TYPE.OVERLAP_STAMP)
                {
                    this_00 = this.IJNGANLJIPE;
                    pSVar8 = JKAPBKMDFHI.mSpellInfo.mSpellExplanationInDescriptionTableStr;
                    iStack_44 = iVar1;
                    IBCMBJBAJOD = iStack_44.ToString();
                    ppSVar7 = "{0} x {1}";
                }
                else
                {
                    if ((sVar3) != ESPELL_TYPE.OVERLAP_STAT_BY_SPELL_OVERLAP)
                    {
                        pTVar6 = TableManager.Instance;
                        bVar4 = pTVar6.IsBlockedFunctionControl("201_7_10");
                        if (bVar4)
                        {
                            this_00 = this.IJNGANLJIPE;
                            pSVar8 = JKAPBKMDFHI.mSpellInfo.mSpellExplanationInDescriptionTableStr;
                        }
                        else
                        {
                            this_00 = this.IJNGANLJIPE;
                            pSVar8 = JKAPBKMDFHI.mSpellInfo.mSpellExplanationInDescriptionTableStr;
                            if ((JKAPBKMDFHI.mActiveSkillID) == (this.OGEHMFJEOAK))
                            {
                                this_00.text = pSVar8;
                                return;
                            }
                        }
                        iStack_44 = JKAPBKMDFHI.mSpellInfo.mChangeValue01;
                        IBCMBJBAJOD = iStack_44.ToString();
                        BCLIJBDDECA = "{0} {1}%";
                        pSVar8 = UtilityClass.StrFormat(BCLIJBDDECA, pSVar8, IBCMBJBAJOD);
                        if ((this_00) != (null))
                        {
                            this_00.text = pSVar8;
                            return;
                        }
                    }
                    iVar5 = JKAPBKMDFHI.mOverlapValue01;
                    b = JKAPBKMDFHI.mSpellInfo.mChangeValue02;
                    iVar5 = Mathf.Min(iVar5, b);
                    this_00 = this.IJNGANLJIPE;
                    pSVar8 = JKAPBKMDFHI.mSpellInfo.mSpellExplanationInDescriptionTableStr;
                    iStack_44 = (iVar5) * (iVar1);
                    IBCMBJBAJOD = iStack_44.ToString();
                    ppSVar7 = "{0} {1}%";
                }
                BCLIJBDDECA = ppSVar7;
                pSVar8 = UtilityClass.StrFormat(BCLIJBDDECA, pSVar8, IBCMBJBAJOD);
                if ((this_00) != (null))
                {
                    this_00.text = pSVar8;
                    return;
                }
                return;
            }
            this_00 = this.IJNGANLJIPE;
            pSVar8 = JKAPBKMDFHI.mSpellInfo.mSpellExplanationInDescriptionTableStr;
            iStack_44 = (JKAPBKMDFHI.mBaseValue02) * (iVar1);
        }
        else
        {
            pTVar6 = TableManager.Instance;
            bVar4 = pTVar6.IsBlockedFunctionControl("201_7_11");
            if (bVar4)
            {
                this_00 = this.IJNGANLJIPE;
                pSVar8 = JKAPBKMDFHI.mSpellInfo.mSpellExplanationInDescriptionTableStr;
                this_00.text = pSVar8;
                return;
            }
            this_00 = this.IJNGANLJIPE;
            pSVar8 = JKAPBKMDFHI.mSpellInfo.mSpellExplanationInDescriptionTableStr;
            if ((JKAPBKMDFHI.mSpellInfo.mTypeEnum) != ESPELL_TYPE.CRITICAL_DAMAGE_RATE_UP)
            {
                this_00.text = pSVar8;
                return;
            }
            iStack_44 = JKAPBKMDFHI.mSpellInfo.mChangeValue01;
        }
        IBCMBJBAJOD = iStack_44.ToString();
        BCLIJBDDECA = "{0} {1}%";
        pSVar8 = UtilityClass.StrFormat(BCLIJBDDECA, pSVar8, IBCMBJBAJOD);
        if ((this_00) != (null))
        {
            this_00.text = pSVar8;
            return;
        }
    }

}