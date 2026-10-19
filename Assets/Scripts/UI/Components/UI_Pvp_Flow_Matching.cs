using System;
using System.Collections;
using UnityEngine;

public class UI_Pvp_Flow_Matching : MonoBehaviour
{
    private GameObject CDGNLNPENGI;
    private GameObject FLLDGFAJBPP;
    private UILabel EKMMLKCPCAP;
    private UILabel FMPFOCIBLPI;
    private UILabel FODNBHBJJFG;

    public enum eSTATE
    {
        NONE = 0,
        FINDING = 1,
        FINDED = 2
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Ing");
        pGVar2 = pTVar1.gameObject;
        this.CDGNLNPENGI = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Match");
        pGVar2 = pTVar1.gameObject;
        this.FLLDGFAJBPP = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Ing/Label_Ing");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.EKMMLKCPCAP = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("arena_0086");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Ing/Label_Text");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.FMPFOCIBLPI = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("arena_0032");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Match/Label_Match");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.FODNBHBJJFG = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("arena_0087");
        pUVar3.text = pSVar5;
        return;
    }

    public void SetState(UI_Pvp_Flow_Matching.eSTATE DJGCFHHJPLL, Action ACNMKHLKKMF, float NELNOEAKPOH)
    {
        UILabel pUVar1;
        TableManager pTVar2;
        string pSVar3;
        IEnumerator routine;
        string ppSVar4;
        GameObject pGVar5;

        if ((DJGCFHHJPLL) == (eSTATE.FINDED))
        {
            pGVar5 = this.CDGNLNPENGI;
            UtilityClass.SetActiveSafe(pGVar5, false);
            UtilityClass.SetActiveSafe(this.FLLDGFAJBPP, true);
            pUVar1 = this.FODNBHBJJFG;
            pTVar2 = TableManager.Instance;
            ppSVar4 = "arena_0087";
        }
        else
        {
            if ((DJGCFHHJPLL) != (eSTATE.FINDING))
            {
                routine = this.StartFinish(ACNMKHLKKMF, NELNOEAKPOH);
                this.StartCoroutine(routine);
                return;
            }
            pGVar5 = this.CDGNLNPENGI;
            UtilityClass.SetActiveSafe(pGVar5, true);
            UtilityClass.SetActiveSafe(this.FLLDGFAJBPP, false);
            pUVar1 = this.EKMMLKCPCAP;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("arena_0086");
            pUVar1.text = pSVar3;
            pUVar1 = this.FMPFOCIBLPI;
            pTVar2 = TableManager.Instance;
            ppSVar4 = "arena_0032";
        }
        pSVar3 = pTVar2.GetDescription(ppSVar4);
        pUVar1.text = pSVar3;
        routine = this.StartFinish(ACNMKHLKKMF, NELNOEAKPOH);
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator StartFinish(Action onFinish, float delay)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        Action this_01;
        float seconds;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_01 = onFinish;
                DKPPOLODFOJ = -(1);
                if ((this_01) == (null))
                {
                    yield break;
                }
                this_01.Invoke();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                seconds = delay;
                this_00 = new(seconds);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}