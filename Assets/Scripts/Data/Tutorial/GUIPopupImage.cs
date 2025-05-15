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

    }
}