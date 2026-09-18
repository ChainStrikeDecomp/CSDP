using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;

public class BaseDropList : MonoBehaviour
{
    private List<DropListSlot> ADDKAAINAKP;
    private GameObject IIHBMPIKFPK;
    private int NLPKPPEEICM;
    private string FECCICGINII;
    private UILabel DPEEGBLMLPJ;
    private Action<int> ALENGOLELHN;
    private int LAKCHBIFDOA;

    private class DropListSlot : MonoBehaviour
    {
        private UIButton GEEBCHFPLPA;
        private GameObject AJFHKKHAJKB;
        private UILabel[] DDNLDGNMECP;
        private int LAKCHBIFDOA;

        public void Set(string LDGGBJPELPO, string PHMCFMODOIP, string BEACILJJCAF, int FGNBLEPEEJI, int FNENBDNAKDK, string ODDKPIKDIFF, Action<int> HPKAGJKGDMC, int GJFGDJHLAGM)
        {
            Transform pTVar1;
            UIButton pUVar2;
            GameObject pGVar3;
            UILabel[] pUVar4;
            UILabel pUVar5;

            var action = HPKAGJKGDMC;
            var nIndex = FGNBLEPEEJI;
            pTVar1 = this.transform;
            pUVar2 = pTVar1.GetComponent<UIButton>();
            this.GEEBCHFPLPA = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find(BEACILJJCAF);
            pGVar3 = pTVar1.gameObject;
            this.AJFHKKHAJKB = pGVar3;
            pUVar4 = new UILabel[2];
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find(PHMCFMODOIP);
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar4[0] = pUVar5;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find(LDGGBJPELPO);
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar4[1] = pUVar5;
            this.DDNLDGNMECP = pUVar4;
            this.LAKCHBIFDOA = nIndex;
            if ((pUVar4.Length) != (0))
            {
                var unaff_x22 = pUVar5;
                var unaff_x23 = DDNLDGNMECP;
                var this_00 = TableManager.Instance;
                var stack0c = nIndex + GJFGDJHLAGM;
                var pSVar1 = UtilityClass.StrFormat("{0}{1}", ODDKPIKDIFF, stack0c);
                pSVar1 = this_00.GetDescription(pSVar1);
                unaff_x22.text = pSVar1;
                var pUVar3 = DDNLDGNMECP;
                var pUVar4_00 = DDNLDGNMECP;
                var this_01 = pUVar3[0];
                pSVar1 = pUVar4_00[1].text;
                this_01.text = pSVar1;
                var this_02 = GEEBCHFPLPA.onClick;
                EventDelegate.Set(this_02, () => action.Invoke(nIndex));
                this.SetBlock(nIndex);
                return;
            }
        }

        public void SetBlock(int FGNBLEPEEJI)
        {
            int iVar1;
            GameObject BGPFPBHEKJL;
            BGPFPBHEKJL = this.AJFHKKHAJKB;
            iVar1 = this.LAKCHBIFDOA;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (FGNBLEPEEJI));
            return;
        }
    }

    public BaseDropList()
    {
        List<DropListSlot> this_00;

        this_00 = new();
        this.ADDKAAINAKP = this_00;
        return;
    }

    public void SelectSetting(int FGNBLEPEEJI)
    {
        TableManager this_00;
        UILabel this_01;
        string pSVar1;
        int iStack_34;

        this.LAKCHBIFDOA = FGNBLEPEEJI;
        this.IIHBMPIKFPK.SetActive(false);
        this_01 = this.DPEEGBLMLPJ;
        this_00 = TableManager.Instance;
        pSVar1 = this.FECCICGINII;
        iStack_34 = (this.NLPKPPEEICM) + (FGNBLEPEEJI);
        pSVar1 = UtilityClass.StrFormat_1("{0}{1}", pSVar1, iStack_34);
        pSVar1 = this_00.GetDescription(pSVar1);
        this_01.text = pSVar1;
        return;
    }

    public void InitDropListSlot(int NPKGEJBHFOE, string IJMGJMDEHOI, string KFJMIJABJPL, string LDGGBJPELPO, string PHMCFMODOIP, string BEACILJJCAF, string ODDKPIKDIFF, Action<int> HPKAGJKGDMC, int GJFGDJHLAGM, int OLCFIAMLDKP)
    {
        Transform pTVar1;
        string pSVar2;
        GameObject pGVar3;
        DropListSlot this_00;
        UILabel pUVar4;
        UIButton pUVar5;
        List<EventDelegate> pLVar7;
        int FGNBLEPEEJI;
        int iStack_64;

        pTVar1 = this.transform;
        if ((0) < (NPKGEJBHFOE))
        {
            FGNBLEPEEJI = 0;
            do
            {
                iStack_64 = (GJFGDJHLAGM) + (FGNBLEPEEJI);
                pSVar2 = UtilityClass.StrFormat_2("{0}/{1}{2}", IJMGJMDEHOI, KFJMIJABJPL, iStack_64);
                pTVar1 = pTVar1.Find(pSVar2);
                pGVar3 = pTVar1.gameObject;
                this_00 = pGVar3.AddComponent<DropListSlot>();
                this_00.Set(LDGGBJPELPO, PHMCFMODOIP, BEACILJJCAF, FGNBLEPEEJI, 0, ODDKPIKDIFF, this.SlotClick, OLCFIAMLDKP);
                this.ADDKAAINAKP.Add(this_00);
                FGNBLEPEEJI = (FGNBLEPEEJI) + (1);
                pTVar1 = this.transform;
            } while ((NPKGEJBHFOE) != (FGNBLEPEEJI));
        }
        pTVar1 = pTVar1.Find(IJMGJMDEHOI);
        pGVar3 = pTVar1.gameObject;
        this.IIHBMPIKFPK = pGVar3;
        this.NLPKPPEEICM = OLCFIAMLDKP;
        this.FECCICGINII = ODDKPIKDIFF;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.DPEEGBLMLPJ = pUVar4;
        this.ALENGOLELHN = HPKAGJKGDMC;
        pTVar1 = this.transform;
        pSVar2 = UtilityClass.StrFormat("{0}/BackgroundBlack", IJMGJMDEHOI);
        pTVar1 = pTVar1.Find(pSVar2);
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar5.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.IIHBMPIKFPK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        });
        pTVar1 = this.transform;
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar5.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            int iVar1;
            DropListSlot this_00;
            int index;
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.IIHBMPIKFPK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            index = 0;
            while (true)
            {
                iVar1 = this.ADDKAAINAKP.Count;
                if ((iVar1) <= (index))
                {
                    return;
                }
                this_00 = this.ADDKAAINAKP[index];
                if ((this_00) == (null))
                {
                    break;
                }
                this_00.SetBlock(this.LAKCHBIFDOA);
                index = (index) + (1);
            }
        });
        return;
    }

    public void SlotClick(int FGNBLEPEEJI)
    {
        this.SelectSetting(FGNBLEPEEJI);
        if ((this.ALENGOLELHN) != (null))
        {
            this.ALENGOLELHN.Invoke(FGNBLEPEEJI);
            return;
        }
        return;
    }

}