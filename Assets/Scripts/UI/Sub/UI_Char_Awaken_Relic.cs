using System.Collections;
using Tutorial;
using UnityEngine;

public class UI_Char_Awaken_Relic : BaseSubUI
{
    private WaitForSeconds BCJDKKOPEIG;

    public override void Awake()
    {
        UIPlayTween this_00;
        IEnumerator routine;
        Transform pTVar1;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;

        base.Awake();
        this_00 = this.GetComponent<UIPlayTween>();
        this_00.Play(true);
        routine = this.DeleteThis();
        this.StartCoroutine(routine);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root_SkillLvUP/Label_Main");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("guardianmanage_0200");
        this_01.text = LNENGBAHBKI;
        SoundHelper.Play("se_ui_guardian02", 0.0f);
        return;
    }

    public UI_Char_Awaken_Relic()
    {
        WaitForSeconds this_00;

        this_00 = new(3.0f);
        this.BCJDKKOPEIG = this_00;
        return;
    }

    public IEnumerator DeleteThis()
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
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Relic);
                Flag.IsEndRelicsOpenEvent = true;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this) != (null))
                {
                    pWVar1 = this.BCJDKKOPEIG;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }
}