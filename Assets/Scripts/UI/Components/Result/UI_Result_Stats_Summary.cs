using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_Result_Stats_Summary : MonoBehaviour
{
    private List<UI_Result_Stats_Summary_Slot> IGBLIAPOKPH;
    private List<Transform> ENHBNCOJOCA;
    private bool KBMPEEPIHBP; 

    public enum eTAB
    {
        TAB1 = 0,
        TAB2 = 1,
        TAB3 = 2
    }

    public void Init()
    {
        List<Transform> pLVar1;
        List<UI_Result_Stats_Summary_Slot> pLVar2;

        pLVar1 = this.InitPoss();
        this.ENHBNCOJOCA = pLVar1;
        pLVar2 = this.InitSlots();
        this.IGBLIAPOKPH = pLVar2;
        this.InitTabs();
        return;
    }


    public UI_Result_Stats_Summary()
    {
        List<UI_Result_Stats_Summary_Slot> this_00;
        List<Transform> this_01;

        this_00 = new();
        this.IGBLIAPOKPH = this_00;
        this_01 = new();
        this.ENHBNCOJOCA = this_01;
        this.KBMPEEPIHBP = true;
        return;
    }

}