using System.Collections;
using UnityEngine;
using static GameDefine;

public class UI_Battle_Notification : MonoBehaviour
{
    private UILabel DDNLDGNMECP;
    private TweenAlpha CJFHKOCHLFA;
    private WaitForSeconds GDOFDFHKIGE;

    public enum eDESCRIPTION
    {
        NONE = 0,
        REVIVAL = 1,
        NON_REVIVAL = 2,
        ATTACK = 3,
        NON_MOVE = 4
    }

    public UI_Battle_Notification()
    {
        GDOFDFHKIGE = new(2.0f);
    }

    public void Init()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TweenAlpha pTVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Sprite/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.DDNLDGNMECP = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Sprite");
        pTVar3 = pTVar1.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar3;
        return;
    }

    public void SetData_CanNotRevival()
    {
        GameObject BGPFPBHEKJL;
        TableManager this_00;
        string LNENGBAHBKI;
        IEnumerator routine;
        UILabel this_01;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_01 = this.DDNLDGNMECP;
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("battle0067");
        this_01.text = LNENGBAHBKI;
        this.StopAllCoroutines();
        routine = this.OffNotification();
        this.StartCoroutine(routine);
        this.CJFHKOCHLFA.PlayForward();
        return;
    }

    public IEnumerator OffNotification()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar1;
        UI_Battle_Notification pUVar2;

        while (true)
        {
            pUVar2 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar2.CJFHKOCHLFA.PlayReverse();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((pUVar2) != (null))
                {
                    pWVar1 = pUVar2.GDOFDFHKIGE;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void SetData_NonMove(EPARTY_TYPE KEKGGPKAPND)
    {
        GameObject BGPFPBHEKJL;
        TableManager this_00;
        string LNENGBAHBKI;
        IEnumerator routine;
        string ppSVar1;
        UILabel this_01;

        if (KEKGGPKAPND > EPARTY_TYPE.ENEMY)
        {
            return;
        }
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        if (KEKGGPKAPND == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            this_01 = this.DDNLDGNMECP;
            this_00 = TableManager.Instance;
            ppSVar1 = "battle0002";
        }
        else
        {
            if (KEKGGPKAPND != (GameDefine.EPARTY_TYPE.USER))
            {
                this.StopAllCoroutines();
                routine = this.OffNotification();
                this.StartCoroutine(routine);
                this.CJFHKOCHLFA.PlayForward();
                return;
            }
            this_01 = this.DDNLDGNMECP;
            this_00 = TableManager.Instance;
            ppSVar1 = "battle0001";
        }
        LNENGBAHBKI = this_00.GetDescription(ppSVar1);
        this_01.text = LNENGBAHBKI;
        this.StopAllCoroutines();
        routine = this.OffNotification();
        this.StartCoroutine(routine);
        this.CJFHKOCHLFA.PlayForward();
        return;
    }

    public void SetData_NonRevival()
    {
        GameObject BGPFPBHEKJL;
        TableManager this_00;
        string LNENGBAHBKI;
        IEnumerator routine;
        UILabel this_01;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_01 = this.DDNLDGNMECP;
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("battle0007");
        this_01.text = LNENGBAHBKI;
        this.StopAllCoroutines();
        routine = this.OffNotification();
        this.StartCoroutine(routine);
        this.CJFHKOCHLFA.PlayForward();
        return;
    }

    public void SetData_Revival()
    {
        GameObject BGPFPBHEKJL;
        TableManager this_00;
        string LNENGBAHBKI;
        IEnumerator routine;
        UILabel this_01;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_01 = this.DDNLDGNMECP;
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("battle0006");
        this_01.text = LNENGBAHBKI;
        this.StopAllCoroutines();
        routine = this.OffNotification();
        this.StartCoroutine(routine);
        this.CJFHKOCHLFA.PlayForward();
        return;
    }

    public void SetData_RevivalAll()
    {
        GameObject BGPFPBHEKJL;
        TableManager this_00;
        string LNENGBAHBKI;
        IEnumerator routine;
        UILabel this_01;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_01 = this.DDNLDGNMECP;
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("battle0068");
        this_01.text = LNENGBAHBKI;
        this.StopAllCoroutines();
        routine = this.OffNotification();
        this.StartCoroutine(routine);
        this.CJFHKOCHLFA.PlayForward();
        return;
    }

    public void SetData_Attack(BattlePawn AJJEPFPPHON)
    {
        GameObject BGPFPBHEKJL;
        TableManager this_00;
        string pSVar1;
        string IBCMBJBAJOD;
        IEnumerator routine;
        UILabel this_01;
        int local_34;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription("battle0005");
        this_01 = this.DDNLDGNMECP;
        local_34 = AJJEPFPPHON.GetWaitingCoolTime();
        IBCMBJBAJOD = AJJEPFPPHON.GetName();
        pSVar1 = UtilityClass.StrFormat(pSVar1, local_34, IBCMBJBAJOD);
        this_01.text = pSVar1;
        this.StopAllCoroutines();
        routine = this.OffNotification();
        this.StartCoroutine(routine);
        this.CJFHKOCHLFA.PlayForward();
        return;
    }

}