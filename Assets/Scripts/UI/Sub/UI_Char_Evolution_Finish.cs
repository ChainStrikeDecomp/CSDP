using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Evolution_Finish : BaseSubUI
{
    public void Init(CharacterObj EANLOPNHBIE, Action ACNMKHLKKMF)
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar3;
        Transform pTVar4;
        UILabel pUVar5;
        GameObject pGVar6;
        UIGrid pUVar7;
        List<EventDelegate> GKMEFHBPPKM;
        int iVar8;
        CharacterTableStr GStack_118;

        var onFinish = ACNMKHLKKMF;
        base.Awake();
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("equip_upgrade_04");
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pUVar5.text = pSVar3;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Label 2");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pUVar5.text = pSVar3;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Fx/Fx_Sunburst 1");
        pGVar6 = pTVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        pTVar2 = TableManager.Instance;
        GStack_118 = pTVar2.GetCharacterTable(EANLOPNHBIE.mID);
        pTVar4 = this.transform;
        iVar8 = 0;
        do
        {
            iVar1 = (iVar8) + (1);
            pSVar3 = UtilityClass.StrFormat("Group_Star/{0}", iVar1);
            pTVar4 = pTVar4.Find(pSVar3);
            pGVar6 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, (iVar8) < (GStack_118.mGrade));
            pTVar4 = this.transform;
            iVar8 = iVar1;
        } while ((iVar1) != (6));
        pTVar4 = pTVar4.Find("Group_Star");
        pUVar7 = pTVar4.GetComponent<UIGrid>();
        pUVar7.Reposition();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Bt");
        var pUVar7_00 = pTVar4.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar7_00.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Finish);
            onFinish.Invoke();
            return;
        });
        var pUVar7_01 = this.GetComponent<UIPlayTween>();
        pUVar7_01.Play(true);
        SoundHelper.Play("se_ui_evolve_popup", 0.0f);
        return;
    }
}