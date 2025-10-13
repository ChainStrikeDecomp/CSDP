using System;
using UnityEngine;

namespace Tutorial
{
    public class GUIPopupImage
    {
        private Transform LOGKECEGFMB;
        private GameObject HPOIKPDHGLI;
        private GameObject KHNIDDEHHDE;
        private GameObject HJJDAEFNBOM;

        public bool Visible
        {
            get
            {
                bool bVar1;
                GameObject this_00;
                Transform x;

                x = this.LOGKECEGFMB;
                bVar1 = x != null;
                if (!(bVar1))
                {
                    return false;
                }
                this_00 = this.LOGKECEGFMB.gameObject;
                bVar1 = this_00.activeSelf;
                return bVar1;
            }

            set
            {
                bool bVar1;
                GameObject BGPFPBHEKJL;
                Transform x;

                x = this.LOGKECEGFMB;
                bVar1 = x != null;
                if (bVar1)
                {
                    BGPFPBHEKJL = this.LOGKECEGFMB.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, value);
                    return;
                }
                return;
            }
        }

        public GUIPopupImage(Transform EEEDHJHDAME)
        {
            Transform pTVar1;
            GameObject pGVar2;

            this.LOGKECEGFMB = EEEDHJHDAME;
            pTVar1 = EEEDHJHDAME.Find("hand_flick");
            pGVar2 = pTVar1.gameObject;
            this.HPOIKPDHGLI = pGVar2;
            pTVar1 = this.LOGKECEGFMB.Find("Group_Info-Area");
            pGVar2 = pTVar1.gameObject;
            this.KHNIDDEHHDE = pGVar2;
            pTVar1 = this.LOGKECEGFMB.Find("hand_flick_reverse");
            pGVar2 = pTVar1.gameObject;
            this.HJJDAEFNBOM = pGVar2;
            return;
        }

        public void ShowPopup(string NHJIJMKCMLJ)
        {
            this.Visible = false;
            this.SetPopupItem(this.HPOIKPDHGLI, NHJIJMKCMLJ);
            this.SetPopupItem(this.KHNIDDEHHDE, NHJIJMKCMLJ);
            this.SetPopupItem(this.HJJDAEFNBOM, NHJIJMKCMLJ);
            return;
        }

        public void SetPopupItem(GameObject BGPFPBHEKJL, string CMIAOECMBIL)
        {
            bool bVar1;
            int iVar2;
            string this_00;
            TutorialExplainObject this_01;

            this_00 = BGPFPBHEKJL.name;
            iVar2 = this_00.CompareTo(CMIAOECMBIL);
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar2) == (0));
            if ((iVar2) != (0))
            {
                return;
            }
            this_01 = BGPFPBHEKJL.GetComponent<TutorialExplainObject>();
            bVar1 = this_01 != null;
            if (bVar1)
            {
                this_01.Localization();
            }
            this.Visible = true;
            return;
        }

    }
}