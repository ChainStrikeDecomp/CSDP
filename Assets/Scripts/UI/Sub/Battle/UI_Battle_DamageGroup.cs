using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Battle_DamageGroup : BaseSubUI
{
    private List<UI_Battle_Damage> ECFIIOHDFNL;
    private Dictionary<BattlePawn, List<Action>> JCBCMEKMNKL;
    private WaitForSeconds HHICBLDKILG;

    public UI_Battle_DamageGroup()
    {
        ECFIIOHDFNL = new();
        JCBCMEKMNKL = new();
        HHICBLDKILG = new(0.3f);
    }

    public void Init(Camera EDFMKGIEDHA)
    {
        Transform pTVar1;
        GameObject this_00;
        UI_Battle_Damage this_01;
        UI_Battle_Damage this_02;
        Transform value;
        int iVar3;
        Vector3 value_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Battle_Normal_Damage/Value_Critical/Critical");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Battle_Normal_Damage");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_Battle_Damage>();
        this_01.Init(EDFMKGIEDHA);
        this.ECFIIOHDFNL.Add(this_01);
        iVar3 = 0x13;
        while (true)
        {
            this_02 = Instantiate<UI_Battle_Damage>(this_01);
            pTVar1 = this_02.transform;
            value = this.transform;
            pTVar1.parent = value;
            pTVar1 = this_02.transform;
            value_00 = Vector3.one;
            pTVar1.localScale = value_00;
            this_02.Init(EDFMKGIEDHA);
            if ((this.ECFIIOHDFNL) == (null))
            {
                break;
            }
            this.ECFIIOHDFNL.Add(this_02);
            iVar3 = (iVar3) + (-(1));
            if ((iVar3) == (0))
            {
                return;
            }
        }
    }

}