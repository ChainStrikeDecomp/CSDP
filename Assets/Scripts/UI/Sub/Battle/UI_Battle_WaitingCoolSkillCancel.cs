using System.Collections;
using UnityEngine;

public class UI_Battle_WaitingCoolSkillCancel : BaseSubUI
{
    private UILabel HMDIHKJEJFA;
    private UIProgressBar KPJAIPOHMBC;
    private UIPlayTween JMIAMFFECDP;
    private GameObject NMCBPNDGEGI;
    private UITweener[] BPPFKIMPFIB;
    private UISprite GLLOEOAIOPH;
    private Coroutine KFIGENJOEEC;
    private int MEFJKLNINHI;
    private int HJDLIFGABHI;

    public void Hide(bool FPONBGBKPFM)
    {
        GameObject this_00;

        if (!(FPONBGBKPFM))
        {
            this_00 = this.gameObject;
            this_00.SetActive(false);
            return;
        }
        this.SetHP(0, this.HJDLIFGABHI, true, null);
        this.NMCBPNDGEGI.SetActive(true);
        this.JMIAMFFECDP.Play(true);
        return;
    }

    public void SetHP(int EJMHNPHBIGB, int CGMAMCAKCKG, bool ALCIFLKIKBP, string PNINFDBMGCF)
    {
        bool bVar1;
        GameObject pGVar2;
        IEnumerator routine;
        Coroutine pCVar3;
        string LNENGBAHBKI;
        UISprite AFGHGGHIJIN;
        UILabel this_00;
        float MMIECIEEAOJ;
        float LNENGBAHBKI_00;
        int local_54;

        local_54 = EJMHNPHBIGB;
        pGVar2 = this.gameObject;
        bVar1 = pGVar2.activeSelf;
        if (!(bVar1))
        {
            this.Show();
        }
        if ((((this.MEFJKLNINHI) == (EJMHNPHBIGB)) && ((this.HJDLIFGABHI) == (CGMAMCAKCKG))) && (ALCIFLKIKBP))
        {
            bVar1 = string.IsNullOrEmpty(PNINFDBMGCF);
            if (!(bVar1))
            {
                AFGHGGHIJIN = this.GLLOEOAIOPH;
                UIUtilityClass.SetSprite(PNINFDBMGCF, AFGHGGHIJIN);
            }
            return;
        }
        MMIECIEEAOJ = this.KPJAIPOHMBC.value;
        if ((this.KFIGENJOEEC) != (null))
        {
            this.StopCoroutine(this.KFIGENJOEEC);
            this.KFIGENJOEEC = null;
        }
        LNENGBAHBKI_00 = (EJMHNPHBIGB) / ((float)CGMAMCAKCKG);
        if (ALCIFLKIKBP)
        {
            pGVar2 = this.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (((MMIECIEEAOJ) <= (LNENGBAHBKI_00)) || (!(bVar1)))
            {
                this.KPJAIPOHMBC.value = LNENGBAHBKI_00;
            } else
            {
                routine = DoDamagedAni(this.KPJAIPOHMBC, MMIECIEEAOJ, LNENGBAHBKI_00, 2.0f);
                pCVar3 = this.StartCoroutine(routine);
                this.KFIGENJOEEC = pCVar3;
            }
        }
        else
        {
            this.KPJAIPOHMBC.value = LNENGBAHBKI_00;
        }
        this_00 = this.HMDIHKJEJFA;
        this.MEFJKLNINHI = EJMHNPHBIGB;
        this.HJDLIFGABHI = CGMAMCAKCKG;
        LNENGBAHBKI = Inlined.FUN_024e61d4(local_54);
        this_00.text = LNENGBAHBKI;
        bVar1 = string.IsNullOrEmpty(PNINFDBMGCF);
        if (!(bVar1))
        {
            AFGHGGHIJIN = this.GLLOEOAIOPH;
            UIUtilityClass.SetSprite(PNINFDBMGCF, AFGHGGHIJIN);
        }
        return;
    }

    public void Show()
    {
        GameObject this_00;
        UISprite this_01;
        UITweener[] pUVar2;
        int uVar3;
        Color LNENGBAHBKI;

        this.NMCBPNDGEGI.SetActive(false);
        this_00 = this.gameObject;
        this_00.SetActive(true);
        this_01 = this.GLLOEOAIOPH;
        LNENGBAHBKI = Color.white;
        this_01.color = LNENGBAHBKI;
        pUVar2 = this.BPPFKIMPFIB;
        if ((pUVar2) != (null))
        {
            uVar3 = 0;
            while (true)
            {
                if ((pUVar2.Length) <= (uVar3))
                {
                    break;
                }
                pUVar2 = this.BPPFKIMPFIB;
                pUVar2[uVar3].ResetToBeginning();
                pUVar2 = this.BPPFKIMPFIB;
                uVar3 = (uVar3) + (1);
            }
        }
        return;
    }

    public IEnumerator DoDamagedAni(UIProgressBar pb, float fCurPer, float fNextPer, float fSpeed)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        float BCLFKKDDFOJ = 0;

        UIProgressBar this_00;
        float fVar1;
        float fVar2;
        float fVar3;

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

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        UILabel pUVar3;
        GameObject pGVar4;
        UISprite pUVar5;
        UITweener[] pUVar6;

        pTVar1 = this.transform;
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.JMIAMFFECDP = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("WaitingCoolSkillCancel_Gauge/Gauge_base/Label_HP");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HMDIHKJEJFA = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("WaitingCoolSkillCancel_Gauge/Gauge_base/Gauge1");
        var pUVar2_pb = pTVar1.GetComponent<UIProgressBar>();
        this.KPJAIPOHMBC = pUVar2_pb;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("WaitingCoolSkillCancel_Gauge/Gauge_base/Group_Break");
        pGVar4 = pTVar1.gameObject;
        this.NMCBPNDGEGI = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("WaitingCoolSkillCancel_Gauge/Gauge_base/SkillIcon");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.GLLOEOAIOPH = pUVar5;
        pGVar4 = this.gameObject;
        pUVar6 = pGVar4.GetComponentsInChildren<UITweener>();
        this.BPPFKIMPFIB = pUVar6;
        this.NMCBPNDGEGI.SetActive(false);
        return;
    }

}