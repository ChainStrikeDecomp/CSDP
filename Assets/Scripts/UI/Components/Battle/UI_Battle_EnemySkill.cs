using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Battle_EnemySkill : MonoBehaviour
{
    private GameDefine.BattlePawnSkillStr _LCJPBEHGKIL_k__BackingField;
    private BattlePawn _NHMMPPAGECM_k__BackingField;
    private UILabel IDGPIDGNFGG;
    private UISprite PHLKOKIHKLC;
    private UISprite IIFEAHBFKPK;
    private UILabel FOFNOFCGMGF;
    private UISprite HAHPGOBCBDA;
    private Action EOEAMHCBKNC;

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

}