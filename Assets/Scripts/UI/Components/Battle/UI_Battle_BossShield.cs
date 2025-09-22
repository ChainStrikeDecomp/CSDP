using UnityEngine;

public class UI_Battle_BossShield : MonoBehaviour
{
    private Camera NPOOICPFOPE;
    private UIProgressBar KCKDADJIIEE;
    private UIProgressBar ECELCMOANHK;
    private UILabel FOICLDPGFLO;
    private Coroutine GAPINCHDFGM;
    private Coroutine CMBPEPCNGFK;
    private int FLFPCGJMABD;
    private int MDAIDABPPII;
    private int ENIFEDLFLPK;

    public void OnDisable()
    {
        this.StopAllCoroutines();
        return;
    }

    public void Update()
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        GameObject BGPFPBHEKJL;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(this.ENIFEDLFLPK, false);
        bVar1 = this_01 != null;
        if (bVar1)
        {
            bVar1 = this_01.IsDead();
            if (!(bVar1))
            {
                return;
            }
        }
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }
}