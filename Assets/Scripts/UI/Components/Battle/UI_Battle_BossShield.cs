using System.Collections;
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

    public void Hide()
    {
        GameObject BGPFPBHEKJL;

        this.StopAllCoroutines();
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void Init(BattlePawn IGBLBAECHJP, Camera ABNFLBGGMOM)
    {
        int iVar1;
        Transform pTVar2;
        UIProgressBar pUVar3;
        UILabel pUVar4;

        iVar1 = IGBLBAECHJP.GetUID();
        this.ENIFEDLFLPK = iVar1;
        this.NPOOICPFOPE = ABNFLBGGMOM;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("GaugeFrame/Gauge");
        pUVar3 = pTVar2.GetComponent<UIProgressBar>();
        this.KCKDADJIIEE = pUVar3;
        pUVar3.value = 1.0f;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("GaugeFrame/Gauge_Damaged");
        pUVar3 = pTVar2.GetComponent<UIProgressBar>();
        this.ECELCMOANHK = pUVar3;
        pUVar3.value = 1.0f;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("GaugeFrame/Label_HP");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.FOICLDPGFLO = pUVar4;
        return;
    }

    public void SetShield(int ICNECDJINOA, int EFFGJKGHEBI, bool ALCIFLKIKBP)
    {
        int iVar1;
        bool bVar2;
        GameObject pGVar3;
        IEnumerator pIVar4;
        Coroutine this_00;
        Coroutine pCVar5;
        string LNENGBAHBKI;
        UILabel this_01;
        float LNENGBAHBKI_00;
        float MMIECIEEAOJ;

        pGVar3 = this.gameObject;
        bVar2 = pGVar3.activeSelf;
        if (!(bVar2))
        {
            pGVar3 = this.gameObject;
            pGVar3.SetActive(true);
        }
        iVar1 = this.FLFPCGJMABD;
        if ((((iVar1) == (ICNECDJINOA)) && ((this.MDAIDABPPII) == (EFFGJKGHEBI))) && (ALCIFLKIKBP))
        {
            return;
        }
        if ((this.GAPINCHDFGM) != (null))
        {
            this.StopCoroutine(this.GAPINCHDFGM);
            this.GAPINCHDFGM = null;
        }
        if ((this.CMBPEPCNGFK) != (null))
        {
            this.StopCoroutine(this.CMBPEPCNGFK);
            this.CMBPEPCNGFK = null;
        }
        LNENGBAHBKI_00 = (ICNECDJINOA) / ((float)EFFGJKGHEBI);
        if (ALCIFLKIKBP)
        {
            MMIECIEEAOJ = (iVar1) / ((float)EFFGJKGHEBI);
            pGVar3 = this.gameObject;
            bVar2 = pGVar3.activeSelf;
            if (((LNENGBAHBKI_00) < (MMIECIEEAOJ)) && (bVar2))
            {
                pIVar4 = DoDamagedAni(this.KCKDADJIIEE, MMIECIEEAOJ, LNENGBAHBKI_00, 2.0f);
                this_00 = this.StartCoroutine(pIVar4);
                this.GAPINCHDFGM = this_00;
                pIVar4 = DoDamagedAni(this.ECELCMOANHK, MMIECIEEAOJ, LNENGBAHBKI_00, 1.0f);
                pCVar5 = this.StartCoroutine(pIVar4);
                this.CMBPEPCNGFK = pCVar5;
                this_01 = this.FOICLDPGFLO;
                this.FLFPCGJMABD = ICNECDJINOA;
                this.MDAIDABPPII = EFFGJKGHEBI;
                LNENGBAHBKI = Inlined.FUN_024e61d4(this.FLFPCGJMABD);
                this_01.text = LNENGBAHBKI;
                return;
            }
        }
        this.KCKDADJIIEE.value = LNENGBAHBKI_00;
        this.ECELCMOANHK.value = LNENGBAHBKI_00;
        this_01 = this.FOICLDPGFLO;
        this.FLFPCGJMABD = ICNECDJINOA;
        this.MDAIDABPPII = EFFGJKGHEBI;
        LNENGBAHBKI = Inlined.FUN_024e61d4(this.FLFPCGJMABD);
        this_01.text = LNENGBAHBKI;
        return;
    }

    public IEnumerator DoDamagedAni(UIProgressBar pb, float fCurPer, float fNextPer, float fSpeed)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIProgressBar this_00;
        float fVar1;
        float fVar2;
        float fVar3;

        float BCLFKKDDFOJ = 0;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                BCLFKKDDFOJ = (fSpeed) * (((fCurPer) - (fNextPer)) * (1.428571f));
            }
            fVar1 = pb.value;
            this_00 = pb;
            if ((fVar1) <= (fNextPer))
            {
                if ((this_00) != (null))
                {
                    this_00.value = fNextPer;
                    yield break;
                }
            }
            fVar1 = this_00.value;
            fVar3 = BCLFKKDDFOJ;
            fVar2 = Time.deltaTime;
            this_00.value = (fVar1) - ((fVar3) * (fVar2));
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }
}