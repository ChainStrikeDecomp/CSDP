using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_PortraitSlot : MonoBehaviour
{
    public int _BMEKKHBMEKE_k__BackingField;
    private UISprite ADPGKHJFOIO;
    private UISprite GBACGFILNNI;
    private UILabel JNOCGLGJCKH;
    private GameObject MBOMCINCIJF;
    private GameObject LJNJAPJKGCK;
    private GameObject GDGCIAMCNNI;
    private GameObject KBDGFCNEBBG;
    private GameObject BANJAFOAADE;
    private GameObject JKPPBENJEEN;
    private GameObject LKELEBALAOA;
    private UISprite CANHAKNPMLF;
    private BoxCollider CCLLAOJHONO;
    private GameObject LPMAADBCPKP;
    private UIPlayTween KBAIKKALGIM;
    private Vector3 MMBBEKOKEMB;
    private UI_Battle_Portraits AMLMHPDMPME;
    private UI_Battle_Portrait_SkillGroup INHKMFFAPFH;
    private int DDDDPOEMPHD;

    public UI_Battle_PortraitSlot()
    {
        MMBBEKOKEMB = new(1.1f, 1.1f, 1.1f);
    }

    public void Init(UI_Battle_Portraits LKDOEENNPNL)
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        GameObject pGVar4;
        BoxCollider pUVar5;
        UITweener[] pUVar6;
        UI_Battle_Portrait_SkillGroup this_00;
        uint uVar8;
        UITweener pUVar9;

        this.AMLMHPDMPME = LKDOEENNPNL;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Image");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Area");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.GBACGFILNNI = pUVar2;
        this.InitBt();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lv");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Spell/Die");
        pGVar4 = pTVar1.gameObject;
        this.GDGCIAMCNNI = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Spell/stun");
        pGVar4 = pTVar1.gameObject;
        this.MBOMCINCIJF = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Spell/Ice");
        pGVar4 = pTVar1.gameObject;
        this.LJNJAPJKGCK = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Spell/Sleep");
        pGVar4 = pTVar1.gameObject;
        this.KBDGFCNEBBG = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Spell/Stone");
        pGVar4 = pTVar1.gameObject;
        this.BANJAFOAADE = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Spell/Seduce");
        pGVar4 = pTVar1.gameObject;
        this.JKPPBENJEEN = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Spell/Die_Cantrevive");
        pGVar4 = pTVar1.gameObject;
        this.LKELEBALAOA = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Hp");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.CANHAKNPMLF = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Spell/Dimmed");
        pGVar4 = pTVar1.gameObject;
        this.LPMAADBCPKP = pGVar4;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pUVar5 = this.GetComponent<BoxCollider>();
        this.CCLLAOJHONO = pUVar5;
        var pUVar5_tw = this.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar5_tw;
        pUVar5_tw.enabled = false;
        pUVar6 = this.GetComponentsInChildren<UITweener>();
        uVar8 = 0;
        while (true)
        {
            if ((pUVar6.Length) <= (uVar8))
            {
                break;
            }
            pUVar9 = pUVar6[uVar8];
            if ((pUVar9.tweenGroup) == (this.KBAIKKALGIM.tweenGroup))
            {
                pUVar9 = pUVar6[uVar8];
                pUVar9.enabled = false;
            }
            uVar8 = (uVar8) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_SkillCooltime");
        pGVar4 = pTVar1.gameObject;
        this_00 = pGVar4.AddComponent<UI_Battle_Portrait_SkillGroup>();
        this.INHKMFFAPFH = this_00;
        pGVar4 = this_00.gameObject;
        pGVar4.SetActive(true);
        return;
    }

    public void SetData(BattlePawn IGBLBAECHJP)
    {
        bool bVar3;
        int iVar4;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        EPARTY_TYPE NPOJGFKGIFE;
        int iVar5;
        string pSVar6;
        BattlePawnStatus pBVar7;
        BattlePartyManager this_00;
        BattleParty this_01;
        UILabel this_02;
        GameObject pGVar8;
        Collider this_03;
        UISprite pUVar9;
        CharRscTableStr GStack_d0;
        int local_44;

        local_44 = 0;
        iVar4 = IGBLBAECHJP.GetUID();
        this._BMEKKHBMEKE_k__BackingField = iVar4;
        iVar4 = IGBLBAECHJP.GetCharacterTableID();
        this.DDDDPOEMPHD = iVar4;
        GStack_d0 = IGBLBAECHJP.GetCharRscTable();
        pUVar9 = this.ADPGKHJFOIO;
        UIUtilityClass.SetSprite(GStack_d0.mPortraitSprite, pUVar9);
        pUVar9 = this.GBACGFILNNI;
        OMFLOJFMKNO = IGBLBAECHJP.GetAttackRangeTypeEnum();
        NPOJGFKGIFE = IGBLBAECHJP.GetPartyType();
        pSVar6 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, NPOJGFKGIFE, false);
        pUVar9.spriteName = pSVar6;
        this_02 = this.JNOCGLGJCKH;
        local_44 = IGBLBAECHJP.GetCurrentLevel();
        pSVar6 = local_44.ToString();
        this_02.text = pSVar6;
        pGVar8 = this.LJNJAPJKGCK;
        if ((IGBLBAECHJP) != (null))
        {
            bVar3 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.FREEZE, false);
            UtilityClass.SetActiveSafe(pGVar8, bVar3);
            pGVar8 = this.KBDGFCNEBBG;
            bVar3 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.SLEEP, false);
            UtilityClass.SetActiveSafe(pGVar8, bVar3);
            pGVar8 = this.MBOMCINCIJF;
            bVar3 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.SWOON, false);
            UtilityClass.SetActiveSafe(pGVar8, bVar3);
            pGVar8 = this.BANJAFOAADE;
            bVar3 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.STONE, false);
            UtilityClass.SetActiveSafe(pGVar8, bVar3);
            pGVar8 = this.JKPPBENJEEN;
            bVar3 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.CHARM, false);
            UtilityClass.SetActiveSafe(pGVar8, bVar3);
            bVar3 = IGBLBAECHJP.IsDead();
            if (bVar3)
            {
                bVar3 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
                if (bVar3)
                {
                    pGVar8 = this.LKELEBALAOA;
                }
                else
                {
                    pGVar8 = this.GDGCIAMCNNI;
                }
                bVar3 = true;
            }
            else
            {
                pGVar8 = this.GDGCIAMCNNI;
                UtilityClass.SetActiveSafe(pGVar8, false);
                pGVar8 = this.LKELEBALAOA;
                bVar3 = false;
            }
            UtilityClass.SetActiveSafe(pGVar8, bVar3);
            this_03 = this.CCLLAOJHONO;
            bVar3 = IGBLBAECHJP.IsDead();
            this_03.enabled = !bVar3;
            pUVar9 = this.CANHAKNPMLF;
            if ((IGBLBAECHJP) != (null))
            {
                pBVar7 = IGBLBAECHJP.GetStatus();
                iVar4 = pBVar7.GetHPValue_Current();
                pBVar7 = IGBLBAECHJP.GetStatus();
                iVar5 = pBVar7.GetHPValue_Origin();
                if ((pUVar9) != (null))
                {
                    pUVar9.fillAmount = (iVar4) / (float) (iVar5);
                    this_00 = BattlePartyManager.Instance;
                    this_01 = this_00.GetUserParty();
                    bVar3 = this_01.IsContains_DidActionPawnUIDList(this._BMEKKHBMEKE_k__BackingField);
                    pGVar8 = this.LPMAADBCPKP;
                    if (bVar3)
                    {
                        bVar3 = true;
                    }
                    else
                    {
                        bVar3 = false;
                    }
                    UtilityClass.SetActiveSafe(pGVar8, bVar3);
                    this.UpdateSkillGroup(IGBLBAECHJP);
                    return;
                }
            }
        }
    }

    public void InitBt()
    {
        UIEventTrigger pUVar1;

        pUVar1 = this.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar1.onClick, ClickSlot);
        EventDelegate.Set(pUVar1.onPress, () =>
        {
            Transform this_00;

            this.AMLMHPDMPME.TurnOnTooltip(this._BMEKKHBMEKE_k__BackingField);
            this_00 = this.transform;
            this_00.localScale = this.MMBBEKOKEMB;
            return;
        });
        EventDelegate.Set(pUVar1.onDragOver, () =>
        {
            Transform this_00;

            this.AMLMHPDMPME.TurnOnTooltip(this._BMEKKHBMEKE_k__BackingField);
            this_00 = this.transform;
            this_00.localScale = this.MMBBEKOKEMB;
            return;
        });
        EventDelegate.Set(pUVar1.onRelease, () =>
        {
            Transform this_00;
            Vector3 value;

            this.AMLMHPDMPME.TurnOffTooltip();
            this_00 = this.transform;
            value = Vector3.one;
            this_00.localScale = value;
            return;
        });
        EventDelegate.Set(pUVar1.onDragOut, () =>
        {
            Transform this_00;
            Vector3 value;

            this.AMLMHPDMPME.TurnOffTooltip();
            this_00 = this.transform;
            value = Vector3.one;
            this_00.localScale = value;
            return;
        });
        return;
    }

    public void UpdateSkillGroup(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        int iVar2;
        UISprite AFGHGGHIJIN;
        UI_Battle_Portrait_SkillGroup x;
        CharRscTableStr GStack_b8;

        x = this.INHKMFFAPFH;
        bVar1 = x != null;
        if (bVar1)
        {
            this.INHKMFFAPFH.Refresh(IGBLBAECHJP);
        }
        iVar2 = IGBLBAECHJP.GetCharacterTableID();
        if ((iVar2) != (this.DDDDPOEMPHD))
        {
            iVar2 = IGBLBAECHJP.GetCharacterTableID();
            this.DDDDPOEMPHD = iVar2;
            GStack_b8 = IGBLBAECHJP.GetCharRscTable();
            AFGHGGHIJIN = this.ADPGKHJFOIO;
            UIUtilityClass.SetSprite(GStack_b8.mPortraitSprite, AFGHGGHIJIN);
        }
        return;
    }

    public void ClickSlot()
    {
        bool bVar1;
        GameInfo this_00;
        BattlePartyManager pBVar2;
        BattleParty pBVar3;

        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsAutoBattle;
        if (!(bVar1))
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetUserParty();
            if ((pBVar3) != (null))
            {
                pBVar2 = BattlePartyManager.Instance;
                pBVar3 = pBVar2.GetUserParty();
                pBVar3.SelectPawnToController(this._BMEKKHBMEKE_k__BackingField, false);
                return;
            }
        }
        return;
    }

    public void ShowEffect()
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.CCLLAOJHONO.enabled = false;
        this.KBAIKKALGIM.Play(true);
        return;
    }
}