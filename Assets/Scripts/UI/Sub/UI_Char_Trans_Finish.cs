using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Trans_Finish : BaseSubUI
{
    private WaitForSeconds DOGIHNPKCLE;

    public enum eTYPE
    {
        TRANS = 0,
        TRANS_LEGEND = 1,
        ULTIMATE = 2
    }

    public void Init(CharacterObj EANLOPNHBIE, UI_Char_Trans_Finish.eTYPE EODEHPPLFGM)
    {
        string pSVar2;
        Transform pTVar3;
        UILabel pUVar4;
        UIPlayTween pUVar5;
        TableManager this_01;
        UIManager this_03;
        IEnumerator routine;
        List<EventDelegate> GKMEFHBPPKM;
        CharacterObj GStack_290;
        CharacterTableStr GStack_1d0;
        int iStack_54;

        iStack_54 = 0;
        var eType = EODEHPPLFGM;
        var auStack_118 = EANLOPNHBIE;
        var charObj = EANLOPNHBIE;
        pSVar2 = this.GetText(EODEHPPLFGM);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar4.text = pSVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Label 2");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar4.text = pSVar2;
        pUVar5 = this.GetComponent<UIPlayTween>();
        pUVar5.Play(true);
        this_01 = TableManager.Instance;
        GStack_1d0 = this_01.GetCharacterTable(charObj.mID);
        var charTable = GStack_1d0;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Dimd");
        var pUVar5_00 = pTVar3.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5_00.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager pUVar2;
            UI_Char_Skill_Chain_Complete this_00;
            CharacterObj GStack_1b0;

            if ((eType) < eTYPE.ULTIMATE)
            {
                if ((charTable.mTranscendence) < (2))
                {
                    pUVar2 = UIManager.Instance;
                    pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Relic);
                }
            }
            else if (eType == eTYPE.ULTIMATE)
            {
                pUVar2 = UIManager.Instance;
                this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Char_Skill_Chain_Complete) as UI_Char_Skill_Chain_Complete;
                var auStack_f0 = charObj;
                GStack_1b0 = auStack_f0;
                this_00.Init(GStack_1b0);
            }
            pUVar2 = UIManager.Instance;
            if ((pUVar2) != (null))
            {
                pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Finish);
                return;
            }
        });
        this_03 = UIManager.Instance;
        this_03.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        routine = this.EndAni();
        this.StartCoroutine(routine);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Label_Level");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        GStack_290 = charObj;
        iStack_54 = this.GetMaxLv(GStack_290, eType);
        pSVar2 = Inlined.FUN_024e61d4(iStack_54);
        pUVar4.text = pSVar2;
        SoundHelper.Play("se_ui_evolve_popup", 0.0f);
        return;
    }

    public UI_Char_Trans_Finish()
    {
        WaitForSeconds this_00;

        this_00 = new(2.0f);
        this.DOGIHNPKCLE = this_00;
        return;
    }

    public IEnumerator EndAni()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        WaitForSeconds pWVar1;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this) != (null))
                {
                    pWVar1 = this.DOGIHNPKCLE;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public int GetMaxLv(CharacterObj EANLOPNHBIE, UI_Char_Trans_Finish.eTYPE EODEHPPLFGM)
    {
        TableManager pTVar1;
        CharacterTableStr GStack_e8;
        int lvl;

        if ((EODEHPPLFGM) < (eTYPE.ULTIMATE))
        {
            pTVar1 = TableManager.Instance;
            GStack_e8 = pTVar1.GetCharacterTable(EANLOPNHBIE.mID);
            lvl = GStack_e8.mMaxLevel;
        }
        else if (EODEHPPLFGM == eTYPE.ULTIMATE)
        {
            pTVar1 = TableManager.Instance;
            lvl = pTVar1.GetUltimateTable(EANLOPNHBIE.mUltimate_transcendence_level).mMax_level;
        }
        else
        {
            lvl = 0;
        }
        return lvl;
    }

    public String GetText(UI_Char_Trans_Finish.eTYPE EODEHPPLFGM)
    {
        TableManager pAVar1;
        string pSVar2;
        string ppSVar3;

        if ((EODEHPPLFGM) < (eTYPE.ULTIMATE))
        {
            pAVar1 = TableManager.Instance;
            ppSVar3 = "guardianmanage_0258";
        }
        else
        {
            if ((EODEHPPLFGM) != (eTYPE.ULTIMATE))
            {
                return string.Empty;
            }
            pAVar1 = TableManager.Instance;
            ppSVar3 = "guardianmanage_0258_1";
        }
        pSVar2 = Inlined.FUN_01c9eddc(pAVar1, ppSVar3);
        return pSVar2;
    }
}