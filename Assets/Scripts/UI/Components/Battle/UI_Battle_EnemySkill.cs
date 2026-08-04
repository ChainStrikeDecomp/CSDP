using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_EnemySkill : MonoBehaviour
{
    public BattlePawnSkillStr _LCJPBEHGKIL_k__BackingField;
    public BattlePawn _NHMMPPAGECM_k__BackingField;
    private UILabel IDGPIDGNFGG;
    private UISprite PHLKOKIHKLC;
    private UISprite IIFEAHBFKPK;
    private UILabel FOFNOFCGMGF;
    private UISprite HAHPGOBCBDA;
    private Action EOEAMHCBKNC;

    public BattlePawn mBattlePawn { get => _NHMMPPAGECM_k__BackingField; }
    public BattlePawnSkillStr mSkill { get => _LCJPBEHGKIL_k__BackingField; }

    public void Init()
    {
        Transform pTVar1;
        UILabel pUVar2;
        UISprite pUVar3;
        UIEventTrigger pUVar4;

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
        pTVar1 = pTVar1.Find("Effect_passive");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.HAHPGOBCBDA = pUVar3;
        pUVar4 = this.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar4.onPress, DoPress);
        return;
    }

    public void DoPress()
    {
        if ((this.EOEAMHCBKNC) != (null))
        {
            this.EOEAMHCBKNC.Invoke();
            return;
        }
        return;
    }

    public void SetData(BattlePawn IGBLBAECHJP, BattlePawnSkillStr JLAEHBJFNMH, Action MCHAIMBOCLG)
    {
        int iVar1;
        ushort uVar2;
        bool bVar3;
        int iVar4;
        GameObject pGVar5;
        UILabel pUVar6;
        string pSVar7;
        BattlePawn x;
        int piVar8;
        UISprite pUVar9;
        AppliedSpellStr GStack_210;
        int local_54;

        local_54 = 0;
        this._NHMMPPAGECM_k__BackingField = IGBLBAECHJP;
        this._LCJPBEHGKIL_k__BackingField = JLAEHBJFNMH;
        this.EOEAMHCBKNC = MCHAIMBOCLG;
        pSVar7 = JLAEHBJFNMH.mIconNameStr;
        pUVar9 = this.PHLKOKIHKLC;
        UIUtilityClass.SetSprite(pSVar7, pUVar9);
        bVar3 = JLAEHBJFNMH.mIsPassive;
        pGVar5 = this.IDGPIDGNFGG.gameObject;
        if ((bVar3) == (false))
        {
            pGVar5.SetActive(true);
            iVar1 = JLAEHBJFNMH.mUseAP;
            x = this._NHMMPPAGECM_k__BackingField;
            local_54 = iVar1;
            bVar3 = x != null;
            if (bVar3)
            {
                bVar3 = this._NHMMPPAGECM_k__BackingField.IsAppliedSpell(GameDefine.ESPELL_TYPE.AP_CONSUME_DECREASE, false);
                if (bVar3)
                {
                    GStack_210 = this._NHMMPPAGECM_k__BackingField.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.AP_CONSUME_DECREASE);
                    iVar1 = (iVar1) - (GStack_210.mSpellInfo.mChangeValue01);
                    local_54 = iVar1;
                    local_54 = Mathf.Max(0, iVar1);
                }
            }
            pUVar6 = this.IDGPIDGNFGG;
            pSVar7 = local_54.ToString();
            pUVar6.text = pSVar7;
        }
        else
        {
            pGVar5.SetActive(false);
        }
        piVar8 = JLAEHBJFNMH.mCoolTime_Current;
        iVar1 = piVar8;
        pGVar5 = this.FOFNOFCGMGF.gameObject;
        if ((iVar1) == (0))
        {
            UtilityClass.SetActiveSafe(pGVar5, false);
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar5, true);
            pUVar9 = this.IIFEAHBFKPK;
            iVar1 = piVar8;
            IGBLBAECHJP.GetPartyType();
            iVar4 = JLAEHBJFNMH.mCoolTime_Origin;
            iVar4 = Mathf.Max(1, iVar4);
            pUVar9.fillAmount = (iVar1) / (iVar4);
            pUVar6 = this.FOFNOFCGMGF;
            pSVar7 = piVar8.ToString();
            pUVar6.text = pSVar7;
        }
        pGVar5 = this.HAHPGOBCBDA.gameObject;
        bVar3 = JLAEHBJFNMH.mIsPassive;
        UtilityClass.SetActiveSafe(pGVar5, (bVar3) != (false));
        return;
    }

}