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
        LNENGBAHBKI_00 = (EJMHNPHBIGB) / (CGMAMCAKCKG);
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
}