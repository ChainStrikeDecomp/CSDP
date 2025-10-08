using System.Collections;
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

        public IEnumerator ShowTextDelay(string text, string voice_sound_id, string portraitSpriteName, int posY, int delay)
        {
            int DKPPOLODFOJ = 0;
            object HNDLHAEMIJF = null;

            WaitForSeconds this_00;
            GUIDialogue this_01;
            int iVar1;

            while (true)
            {
                this_01 = this;
                if ((DKPPOLODFOJ) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    GUIDialogue._EMLDEKIOPGG_k__BackingField = false;
                    this_01.Visible = false;
                }
                else if (DKPPOLODFOJ == 0)
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_01) != (null))
                    {
                        this_01.ShowText(text, portraitSpriteName, posY);
                        SoundHelper.Play(voice_sound_id, 0.0f);
                        GUIDialogue._EMLDEKIOPGG_k__BackingField = true;
                        iVar1 = delay;
                        this_00 = new((iVar1) * (0.001f));
                        HNDLHAEMIJF = this_00;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
                yield break;
            }

        }

        public void ShowText(string NNAHIDHNOAG, string LNCNEFAAFHN, int IIJDCGFGDCF)
        {
            Vector3 value;
            bool bVar2;
            UIManager this_00;
            UI_Collection_Info_Popup x;
            string message;
            Transform this_01;
            float fVar3;
            Vector3 VVar4;
            Vector3 VStack_50;

            this.Visible = true;
            this.DAFLLPCLDKB.text = NNAHIDHNOAG;
            this.ADPGKHJFOIO.spriteName = LNCNEFAAFHN;
            this_00 = UIManager.Instance;
            x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
            bVar2 = x != null;
            this_01 = this.LOGKECEGFMB;
            fVar3 = this.DMJJIOPIPFA;
            VVar4 = this_01.localPosition;
            if (bVar2)
            {
                fVar3 = (fVar3) - 1500;
            }
            VVar4.y = IIJDCGFGDCF;
            VVar4.x = fVar3;
            VStack_50 = VVar4;
            value = VStack_50;
            this_01.localPosition = value;
            message = string.Concat("comment : ", NNAHIDHNOAG);
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
            return;
        }

    }
}