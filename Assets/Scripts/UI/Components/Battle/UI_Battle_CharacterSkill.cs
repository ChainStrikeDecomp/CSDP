using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_CharacterSkill : MonoBehaviour
{
    public GameDefine.BattlePawnSkillStr _LCJPBEHGKIL_k__BackingField;
    public BattlePawn _NHMMPPAGECM_k__BackingField;
    private UILabel IDGPIDGNFGG;
    private UISprite PHLKOKIHKLC;
    private UISprite IIFEAHBFKPK;
    private UILabel FOFNOFCGMGF;
    private UISprite HAHPGOBCBDA;
    private TweenScale MJMEGMPBOOP;
    private TweenScale KKFHNFLEJAL;
    private Action AKMGIPFFEIG;
    private GameObject LPMAADBCPKP;

    public void Init()
    {
        Transform pTVar1;
        UILabel pUVar2;
        UISprite pUVar3;
        GameObject pGVar4;
        TweenScale pTVar5;
        UIEventTrigger pUVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lb_Ap");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.IDGPIDGNFGG = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Image");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Cooltime");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.FOFNOFCGMGF = pUVar2;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Sprite");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.IIFEAHBFKPK = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Dimd");
        pGVar4 = pTVar1.gameObject;
        this.LPMAADBCPKP = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Effect_passive");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.HAHPGOBCBDA = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Effect_select");
        pTVar5 = pTVar1.GetComponent<TweenScale>();
        this.KKFHNFLEJAL = pTVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Effect_select_start");
        pTVar5 = pTVar1.GetComponent<TweenScale>();
        this.MJMEGMPBOOP = pTVar5;
        EventDelegate.Set(pTVar5.onFinished, DoSelectEffect);
        pUVar7 = this.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar7.onPress, DoPress);
        return;
    }

    public void DoPress()
    {
        if ((this.AKMGIPFFEIG) != (null))
        {
            this.AKMGIPFFEIG.Invoke();
            return;
        }
        return;
    }

    public void DoSelectEffect()
    {
        GameObject pGVar1;

        pGVar1 = this.MJMEGMPBOOP.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.KKFHNFLEJAL.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.KKFHNFLEJAL.ResetToBeginning();
        this.KKFHNFLEJAL.PlayForward();
        return;
    }

    public void SetData(BattlePawn IGBLBAECHJP, BattlePawnSkillStr JLAEHBJFNMH, Action DNKPIGPBBGP, bool EDDBIHDIAFC)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        GameObject pGVar4;
        BattleRule this_00;
        bool uVar7;
        BattlePartyManager this_01;
        BattleParty this_02;
        string pSVar9;
        BattlePawn x;
        UILabel pUVar10;
        int piVar11;
        UISprite pUVar12;
        AppliedSpellStr aEStack_638;
        BattlePawnSkillStr GStack_480;
        AppliedSpellStr GStack_3d8;
        AppliedSpellStr aEStack_220;
        int local_64;

        local_64 = 0;
        aEStack_220 = new();
        this._NHMMPPAGECM_k__BackingField = IGBLBAECHJP;
        this._LCJPBEHGKIL_k__BackingField = JLAEHBJFNMH;
        this.AKMGIPFFEIG = DNKPIGPBBGP;
        pSVar9 = JLAEHBJFNMH.mIconNameStr;
        pUVar12 = this.PHLKOKIHKLC;
        UIUtilityClass.SetSprite(pSVar9, pUVar12);
        iVar1 = JLAEHBJFNMH.mUseAP;
        x = this._NHMMPPAGECM_k__BackingField;
        local_64 = iVar1;
        bVar2 = x != null;
        if (bVar2)
        {
            bVar2 = this._NHMMPPAGECM_k__BackingField.IsAppliedSpell(GameDefine.ESPELL_TYPE.AP_CONSUME_DECREASE, false);
            if (bVar2)
            {
                GStack_3d8 = this._NHMMPPAGECM_k__BackingField.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.AP_CONSUME_DECREASE);
                iVar1 = (iVar1) - (GStack_3d8.mSpellInfo.mChangeValue01);
                local_64 = iVar1;
                local_64 = Mathf.Max(0, iVar1);
            }
        }
        pUVar10 = this.IDGPIDGNFGG;
        pSVar9 = local_64.ToString();
        pUVar10.text = pSVar9;
        pGVar4 = this.IDGPIDGNFGG.gameObject;
        bVar2 = JLAEHBJFNMH.mIsPassive;
        UtilityClass.SetActiveSafe(pGVar4, (bVar2) == (false));
        pGVar4 = this.FOFNOFCGMGF.gameObject;
        piVar11 = JLAEHBJFNMH.mCoolTime_Current;
        UtilityClass.SetActiveSafe(pGVar4, (piVar11) != (0));
        pUVar12 = this.IIFEAHBFKPK;
        iVar1 = piVar11;
        IGBLBAECHJP.GetPartyType();
        iVar3 = JLAEHBJFNMH.mCoolTime_Origin;
        iVar3 = Mathf.Max(1, iVar3);
        pUVar12.fillAmount = (iVar1) / (iVar3);
        this_00 = BattleRule.Instance;
        var GStack_3d8_str = JLAEHBJFNMH;
        GStack_480 = GStack_3d8_str;
        bVar2 = this_00.CheckUsedActiveSkill(IGBLBAECHJP, GStack_480);
        pUVar10 = this.FOFNOFCGMGF;
        if (bVar2)
        {
            pSVar9 = string.Empty;
        }
        else
        {
            pSVar9 = piVar11.ToString();
        }
        pUVar10.text = pSVar9;
        pGVar4 = this.HAHPGOBCBDA.gameObject;
        bVar2 = JLAEHBJFNMH.mIsPassive;
        UtilityClass.SetActiveSafe(pGVar4, (bVar2) != (false));
        pGVar4 = this.KKFHNFLEJAL.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pGVar4 = this.MJMEGMPBOOP.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        if (EDDBIHDIAFC)
        {
            bVar2 = IGBLBAECHJP.IsCanAction();
            if (bVar2)
            {
                GStack_3d8 = IGBLBAECHJP.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.CHARM);
                aEStack_220 = GStack_3d8;
                aEStack_638 = new();
                uVar7 = aEStack_220.Equals(aEStack_638);
                if (uVar7)
                {
                    bVar2 = IGBLBAECHJP.IsCanUseSkill(false, false);
                    pGVar4 = this.LPMAADBCPKP;
                    if (bVar2)
                    {
                        this_01 = BattlePartyManager.Instance;
                        this_02 = this_01.GetUserParty();
                        iVar3 = this_02.GetActionPoint();
                        iVar1 = JLAEHBJFNMH.mUseAP;
                        bVar2 = (iVar3) < (iVar1);
                    }
                    else
                    {
                        bVar2 = true;
                    }
                    UtilityClass.SetActiveSafe(pGVar4, bVar2);
                    return;
                }
            }
        }
        pGVar4 = this.LPMAADBCPKP;
        bVar2 = true;
        UtilityClass.SetActiveSafe(pGVar4, bVar2);
        return;
    }

    public void SetCheck(bool AEPNDFAFOOH)
    {
        GameObject pGVar2;

        pGVar2 = this.KKFHNFLEJAL.gameObject;
        if (!(AEPNDFAFOOH))
        {
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.MJMEGMPBOOP.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            return;
        }
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.MJMEGMPBOOP.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        this.MJMEGMPBOOP.ResetToBeginning();
        this.MJMEGMPBOOP.PlayForward();
        return;
    }

}