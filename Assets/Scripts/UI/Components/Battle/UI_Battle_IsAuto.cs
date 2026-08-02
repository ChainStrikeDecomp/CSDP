using UnityEngine;

public class UI_Battle_IsAuto : MonoBehaviour
{
    private GameObject JNBBENINIGL;

    public void Init()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        GameObject BGPFPBHEKJL;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_AutoPlay/Label_Stage (1)");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("arena_0078");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_AutoPlay");
        BGPFPBHEKJL = pTVar1.gameObject;
        this.JNBBENINIGL = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void Show(bool ONABENKMFJP)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.JNBBENINIGL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, ONABENKMFJP);
        return;
    }
}