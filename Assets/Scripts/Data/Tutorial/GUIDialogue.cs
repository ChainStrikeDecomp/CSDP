using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tutorial
{
    public class GUIDialogue
    {
        private Transform LOGKECEGFMB;
        private UISprite ADPGKHJFOIO;
        private UILabel DAFLLPCLDKB;
        private float DMJJIOPIPFA;
        private static bool _EMLDEKIOPGG_k__BackingField;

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
                    if ((GUIDialogue._EMLDEKIOPGG_k__BackingField) == (false))
                    {
                        BGPFPBHEKJL = this.LOGKECEGFMB.gameObject;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, value);
                        return;
                    }
                }
                return;
            }
        }

        public GUIDialogue(Transform EEEDHJHDAME)
        {
            Transform pTVar1;
            UISprite pUVar2;
            UILabel pUVar3;
            UPResourceManager this_00;
            Vector3 VVar4;

            this.LOGKECEGFMB = EEEDHJHDAME;
            pTVar1 = EEEDHJHDAME.Find("Portrait/Image");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.ADPGKHJFOIO = pUVar2;
            pTVar1 = this.LOGKECEGFMB.Find("Box/Contents");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.DAFLLPCLDKB = pUVar3;
            GUIDialogue._EMLDEKIOPGG_k__BackingField = false;
            VVar4 = this.LOGKECEGFMB.localPosition;
            this.DMJJIOPIPFA = VVar4.x;
            this_00 = UPResourceManager.Instance;
            this_00.AddRebuildFont(this.DAFLLPCLDKB);
            return;
        }

        public void Reset()
        {
            GUIDialogue._EMLDEKIOPGG_k__BackingField = false;
            this.Visible = (false);
            return;
        }
    }
}