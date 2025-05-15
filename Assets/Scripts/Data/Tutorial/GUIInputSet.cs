using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

namespace Tutorial
{
    public class GUIInputSet
    {
        private const float ABGFCGGKABJ = 0.5f;
        private Transform LOGKECEGFMB;
        private UISprite MHMJLCNADHL;
        private UISprite PMDPMMHJONI;
        private GameObject JBEDOICKNOO;
        private UISprite[] DHPMNFFCOKB;
        private UISprite BILMMCNDGNM;
        private UISprite AAHLEPIBBHE;
        private GameObject LDODMBLOCFI;
        private GameObject EICHDIHMNDL;
        private GameObject ENMFPJKHMKH;
        private UISprite[] NAMODPHLFGE;
        private Vector2 HLGCNLHEPPH;
        private TweenScale IIJAKABDNFC;
        private TweenScale[] IFEIIDPDPBI;
        private Vector3 KEIAEFOPMNP;
        private float GPPDCAOMAPI;

        public bool Visible
        {
            set
            {
                if (value)
                {
                    return;
                }
                this.Show_InputLayer_Click = false;
                this.Show_InputLayer_Motion = false;
                this.Show_Arrow = false;
                this.Show_Brim = false;
                this.Show_Dimmers = false;
                this.Show_Touch = false;
                this.Show_LongTouch = false;
                this.Show_MultiBrim = false;
                return;
            }
        }

        public bool Show_InputLayer_Click
        {
            set
            {
                bool bVar1;
                GameObject BGPFPBHEKJL;
                UISprite x;
                x = this.BILMMCNDGNM;
                bVar1 = x != null;
                if (bVar1)
                {
                    BGPFPBHEKJL = this.BILMMCNDGNM.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, value);
                    return;
                }
                UtilityClass.DeviceTestLogger("set Show_InputLayer_Click", "");
                return;
            }
        }

        public bool Show_InputLayer_Motion
        {
            set
            {
                GameObject BGPFPBHEKJL;
                BGPFPBHEKJL = this.AAHLEPIBBHE.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, value);
                return;
            }
        }

        public bool Show_Arrow
        {
            set
            {
                UtilityClass.SetActiveSafe(this.MHMJLCNADHL.gameObject, value);
                return;
            }
        }

        public bool Show_Brim
        {
            set
            {
                UtilityClass.SetActiveSafe(this.PMDPMMHJONI.gameObject, value);
                return;
            }
        }

        public bool Show_Dimmers
        {
            set
            {
                UtilityClass.SetActiveSafe(this.ENMFPJKHMKH.gameObject, value);
                return;
            }
        }

        public bool Show_Touch
        {
            set
            {
                UtilityClass.SetActiveSafe(this.LDODMBLOCFI.gameObject, value);
                return;
            }
        }

        public bool Show_LongTouch
        {
            set
            {
                UtilityClass.SetActiveSafe(this.EICHDIHMNDL.gameObject, value);
                return;
            }
        }

        public bool Show_MultiBrim
        {
            set
            {
                UtilityClass.SetActiveSafe(this.JBEDOICKNOO.gameObject, value);
                return;
            }
        }
        public void Init(float FKHHKNCMDPK, float FGGFCJMLKGM)
        {
            this.HLGCNLHEPPH.x = FKHHKNCMDPK;
            this.HLGCNLHEPPH.y = FGGFCJMLKGM;
            return;
        }

        public GUIInputSet(Transform EEEDHJHDAME, Callback JIKKEOKEKCA)
        {
            Transform pTVar1;
            UISprite pUVar2;
            GameObject pGVar3;
            UISprite[] pUVar4;
            TweenScale pTVar7;
            UIButton pUVar8;
            UIEventTrigger pUVar9;
            Callback pEVar9;
            List<EventDelegate> GKMEFHBPPKM;
            List<EventDelegate> pLVar10;
            Vector3 VVar11;
            Vector2 VVar12;

            VVar11 = Vector3.zero;
            this.KEIAEFOPMNP.x = VVar11.x;
            this.KEIAEFOPMNP.y = VVar11.y;
            this.KEIAEFOPMNP.z = VVar11.z;
            this.GPPDCAOMAPI = 0.0f;
            this.LOGKECEGFMB = EEEDHJHDAME;
            pTVar1 = EEEDHJHDAME.Find("Arrow");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.MHMJLCNADHL = pUVar2;
            pTVar1 = this.LOGKECEGFMB.Find("Brim");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.PMDPMMHJONI = pUVar2;
            pTVar1 = this.LOGKECEGFMB.Find("InputLayer_Click");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.BILMMCNDGNM = pUVar2;
            pTVar1 = this.LOGKECEGFMB.Find("InputLayer_Motion");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.AAHLEPIBBHE = pUVar2;
            pTVar1 = this.LOGKECEGFMB.Find("Touch");
            pGVar3 = pTVar1.gameObject;
            this.LDODMBLOCFI = pGVar3;
            pTVar1 = this.LOGKECEGFMB.Find("LongTouch");
            pGVar3 = pTVar1.gameObject;
            this.EICHDIHMNDL = pGVar3;
            pTVar1 = this.LOGKECEGFMB.Find("IndicatorDimmers");
            pGVar3 = pTVar1.gameObject;
            this.ENMFPJKHMKH = pGVar3;
            pTVar1 = this.LOGKECEGFMB.Find("MultiBrimRoot");
            pGVar3 = pTVar1.gameObject;
            this.JBEDOICKNOO = pGVar3;
            pUVar4 = new UISprite[4];
            this.NAMODPHLFGE = pUVar4;
            pTVar1 = this.LOGKECEGFMB.Find("IndicatorDimmers/Left");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            pUVar4[0] = pUVar2;
            pUVar4 = this.NAMODPHLFGE;
            pTVar1 = this.LOGKECEGFMB.Find("IndicatorDimmers/Top");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            pUVar4[1] = pUVar2;
            pUVar4 = this.NAMODPHLFGE;
            pTVar1 = this.LOGKECEGFMB.Find("IndicatorDimmers/Right");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            pUVar4[2] = pUVar2;
            pUVar4 = this.NAMODPHLFGE;
            pTVar1 = this.LOGKECEGFMB.Find("IndicatorDimmers/Bottom");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            pUVar4[3] = pUVar2;
            VVar12 = Vector2.zero;
            this.HLGCNLHEPPH = VVar12;
            if ((this.LOGKECEGFMB) != (null))
            {
                pTVar1 = this.LOGKECEGFMB.Find("Brim");
                pTVar7 = pTVar1.GetComponent<TweenScale>();
                this.IIJAKABDNFC = pTVar7;
                pTVar1 = this.LOGKECEGFMB.Find("InputLayer_Click");
                pUVar8 = pTVar1.GetComponent<UIButton>();
                if ((pUVar8) != (null))
                {
                    pLVar10 = pUVar8.onClick;
                    EventDelegate.Set(pLVar10, JIKKEOKEKCA);
                    pTVar1 = this.LOGKECEGFMB.Find("InputLayer_Motion");
                    pUVar9 = pTVar1.GetComponent<UIEventTrigger>();
                    pLVar10 = pUVar9.onPress;
                    pEVar9 = MotionPress;
                    EventDelegate.Set(pLVar10, pEVar9);
                    pLVar10 = pUVar9.onRelease;
                    pEVar9 = MotionRelease;
                    EventDelegate.Set(pLVar10, pEVar9);
                    if ((pUVar9) != (null))
                    {
                        GKMEFHBPPKM = pUVar9.onDrag;
                        pEVar9 = MotionDrag;
                        EventDelegate.Set(GKMEFHBPPKM, pEVar9);
                        return;
                    }
                }
            }
        }

        private void MotionDrag()
        {
            throw new NotImplementedException();
        }

        private void MotionRelease()
        {
            throw new NotImplementedException();
        }

        private void MotionPress()
        {
            throw new NotImplementedException();
        }
    }
}