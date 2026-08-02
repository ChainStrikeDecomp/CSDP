using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPSceneManager;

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
                        EventDelegate.Set(GKMEFHBPPKM, MotionDrag);
                        return;
                    }
                }
            }
        }

        public void MotionDrag()
        {
            bool bVar1;
            float fVar2;
            float fVar4;
            float fVar5;
            Vector3 VVar6;
            float fStack_44;

            VVar6 = KEIAEFOPMNP;
            fStack_44 = VVar6.magnitude;
            bVar1 = Inlined.CompareFloat(fStack_44, 0.0f);
            if (!(bVar1))
            {
                VVar6 = UtilityClass.GetMousePosition();
                fVar4 = (VVar6.y) - (this.KEIAEFOPMNP.y);
                fVar2 = Time.realtimeSinceStartup;
                fVar5 = this.GPPDCAOMAPI;
                // binds fVar4
                UIUtilityClass.CheckFlickMotion((fVar2) - (fVar5), Mathf.Abs(fVar4), () => GUIInputSet_c_DisplayClass40_0(fVar4));
            }
            return;
        }

        private void GUIInputSet_c_DisplayClass40_0(float fVar4)
        {
            bool bVar2;
            int iVar3;
            SceneType UVar4;
            UPTutorialManager pUVar5;
            UPSceneManager pUVar6;
            UIManager pUVar7;
            UI_Lobby pUVar8;
            BattleCamera this_00;
            Tutorial.Enum.InputType IINBFAGPPKF;

            pUVar5 = UPTutorialManager.Instance;
            iVar3 = pUVar5.CurrentID;
            if ((iVar3) != (0x514))
            {
                pUVar5 = UPTutorialManager.Instance;
                iVar3 = pUVar5.CurrentID;
                if ((iVar3) != (0x6a6))
                {
                    float fVar9 = fVar4;
                    if ((fVar9) < (0.0f))
                    {
                        pUVar5 = UPTutorialManager.Instance;
                        bVar2 = pUVar5.CheckToInputForBattle(Enum.InputType.FlickDown);
                        if (bVar2)
                        {
                            pUVar6 = UPSceneManager.Instance;
                            UVar4 = pUVar6.CurrentSceneType;
                            if ((UVar4) == (UPSceneManager.SceneType.Battle))
                            {
                                this_00 = BattleCamera.Instance;
                                bVar2 = true;
                                this_00.TransformView(bVar2);
                                return;
                            }
                            pUVar7 = UIManager.Instance;
                            pUVar8 = pUVar7.GetCurrentMainUI() as UI_Lobby;
                            bVar2 = pUVar8 != null;
                            if (!(bVar2))
                            {
                                return;
                            }
                            bVar2 = true;
                            pUVar8.TransformView(bVar2);
                            return;
                        }
                        fVar9 = fVar4;
                    }
                    if ((fVar9) <= (0.0f))
                    {
                        return;
                    }
                    pUVar5 = UPTutorialManager.Instance;
                    bVar2 = pUVar5.CheckToInputForBattle(Enum.InputType.FlickUp);
                    if (!(bVar2))
                    {
                        return;
                    }
                    pUVar6 = UPSceneManager.Instance;
                    UVar4 = pUVar6.CurrentSceneType;
                    if ((UVar4) == (UPSceneManager.SceneType.Battle))
                    {
                        this_00 = BattleCamera.Instance;
                        bVar2 = false;
                        this_00.TransformView(bVar2);
                        return;
                    }
                    pUVar7 = UIManager.Instance;
                    pUVar8 = pUVar7.GetCurrentMainUI() as UI_Lobby;
                    bVar2 = pUVar8 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    bVar2 = false;
                    pUVar8.TransformView(bVar2);
                    return;
                }
            }
            pUVar6 = UPSceneManager.Instance;
            UVar4 = pUVar6.CurrentSceneType;
            if ((UVar4) != (UPSceneManager.SceneType.Lobby))
            {
                return;
            }
            pUVar7 = UIManager.Instance;
            pUVar8 = pUVar7.GetCurrentMainUI() as UI_Lobby;
            bVar2 = pUVar8 != null;
            if (bVar2)
            {
                iVar3 = pUVar8.PageIndex;
                if ((iVar3) == (2))
                {
                    float fVar9 = pUVar8.CurrentViewPositionRateToContentsPage;
                    if ((fVar9) != (-(1.0f)))
                    {
                        pUVar5 = UPTutorialManager.Instance;
                        bVar2 = pUVar5.IsInputType(Enum.InputType.FlickDown, string.Empty);
                        if ((!(bVar2)) || ((0.0f) <= fVar4))
                        {
                            pUVar5 = UPTutorialManager.Instance;
                            bVar2 = pUVar5.IsInputType(Enum.InputType.FlickUp, string.Empty);
                            if (!(bVar2))
                            {
                                return;
                            }
                            if ((fVar4) <= (0.0))
                            {
                                return;
                            }
                            fVar9 = pUVar8.CurrentViewPositionRateToContentsPage;
                            if ((0.0) < (fVar9))
                            {
                                pUVar8.UpdateContentsPageScroll((fVar4) * (0.1f));
                                return;
                            }
                            pUVar5 = UPTutorialManager.Instance;
                            IINBFAGPPKF = Enum.InputType.FlickUp;
                        }
                        else
                        {
                            fVar9 = pUVar8.CurrentViewPositionRateToContentsPage;
                            if ((fVar9) < (1.0f))
                            {
                                pUVar8.UpdateContentsPageScroll((fVar4) * (0.1f));
                                return;
                            }
                            pUVar5 = UPTutorialManager.Instance;
                            IINBFAGPPKF = Enum.InputType.FlickDown;
                        }
                        pUVar5.CheckToInputForBattle(IINBFAGPPKF);
                        return;
                    }
                }
            }
            return;
        }

        public void MotionRelease()
        {
            Vector3 VVar1;

            VVar1 = Vector3.zero;
            this.KEIAEFOPMNP.x = VVar1.x;
            this.KEIAEFOPMNP.y = VVar1.y;
            this.KEIAEFOPMNP.z = VVar1.z;
            this.GPPDCAOMAPI = 0.0f;
            return;
        }

        public void MotionPress()
        {
            float fVar1;
            Vector3 VVar2;

            VVar2 = UtilityClass.GetMousePosition();
            this.KEIAEFOPMNP.x = VVar2.x;
            this.KEIAEFOPMNP.y = VVar2.y;
            this.KEIAEFOPMNP.z = 0.0f;
            fVar1 = Time.realtimeSinceStartup;
            this.GPPDCAOMAPI = fVar1;
            return;
        }

        public void InitMultiBrim(int MHNPPIJJMCF)
        {
            int index;
            Transform pTVar1;
            GameObject obj;
            UISprite[] pUVar2;
            TweenScale[] pTVar3;
            GameObject pUVar4;
            UISprite pUVar5;
            GameObject pGVar8;
            Transform value;
            TweenScale pTVar9;
            int uVar10;
            UISprite[] ppUVar11;
            long lVar12;
            Vector3 value_00;

            uVar10 = MHNPPIJJMCF;
            pTVar1 = this.JBEDOICKNOO.transform;
            index = pTVar1.childCount;
            if ((0) < (index))
            {
                while (-1 < --index)
                {
                    pTVar1 = this.JBEDOICKNOO.transform;
                    pTVar1 = pTVar1.GetChild(index);
                    obj = pTVar1.gameObject;
                    GameObject.DestroyImmediate(obj);
                }
                this.DHPMNFFCOKB = null;
                this.IFEIIDPDPBI = null;
            }
            pUVar2 = new UISprite[uVar10];
            this.DHPMNFFCOKB = pUVar2;
            ppUVar11 = this.DHPMNFFCOKB;
            pTVar3 = new TweenScale[uVar10];
            this.IFEIIDPDPBI = pTVar3;
            if ((0) < (MHNPPIJJMCF))
            {
                lVar12 = 4;
                do
                {
                    pUVar2 = this.DHPMNFFCOKB;
                    pUVar4 = this.PMDPMMHJONI.gameObject;
                    pUVar4 = GameObject.Instantiate<GameObject>(pUVar4);
                    pUVar5 = pUVar4.GetComponent<UISprite>();
                    pUVar2[(lVar12) + (-(4))] = pUVar5;
                    pUVar2 = ppUVar11;
                    pGVar8 = pUVar2[(lVar12) + (-(4))].gameObject;
                    pTVar1 = pGVar8.transform;
                    value = this.JBEDOICKNOO.transform;
                    pTVar1.parent = value;
                    pUVar2 = ppUVar11;
                    pGVar8 = pUVar2[(lVar12) + (-(4))].gameObject;
                    pTVar1 = pGVar8.transform;
                    value_00 = Vector3.zero;
                    pTVar1.localPosition = value_00;
                    pUVar2 = ppUVar11;
                    pTVar3 = this.IFEIIDPDPBI;
                    pGVar8 = pUVar2[(lVar12) + (-(4))].gameObject;
                    pTVar9 = pGVar8.GetComponent<TweenScale>();
                    pTVar3[(lVar12) + (-(4))] = pTVar9;
                    lVar12 = (lVar12) + (1);
                } while (((lVar12) - (uVar10)) != (4));
            }
            pGVar8 = this.JBEDOICKNOO;
            UtilityClass.SetActiveSafe(pGVar8, false);
            return;
        }

        public void ShowBrim(Vector2 FLHHFGNJAJF, Vector2 IBEJCJOEGFO)
        {
            Vector3 value;
            bool bVar1;
            Transform pTVar2;
            TweenScale pTVar3;
            Vector3 other;
            Vector3 VStack_60;

            this.PMDPMMHJONI.width = (int)IBEJCJOEGFO.x;
            this.PMDPMMHJONI.height = (int)IBEJCJOEGFO.y;
            pTVar2 = this.PMDPMMHJONI.transform;
            other = new(FLHHFGNJAJF.x, FLHHFGNJAJF.y);
            VStack_60 = other;
            value = VStack_60;
            pTVar2.localPosition = value;
            this.Show_Brim = true;
            pTVar3 = this.IIJAKABDNFC;
            bVar1 = pTVar3 == null;
            if (bVar1)
            {
                pTVar2 = this.PMDPMMHJONI.transform;
                pTVar3 = pTVar2.GetComponent<TweenScale>();
                this.IIJAKABDNFC = pTVar3;
            }
            else
            {
                pTVar3 = this.IIJAKABDNFC;
            }
            bVar1 = pTVar3 != null;
            if (bVar1)
            {
                this.IIJAKABDNFC.enabled = true;
                this.IIJAKABDNFC.ResetToBeginning();
                this.IIJAKABDNFC.PlayForward();
            }
            return;
        }

        public void ShowDimmers(Vector2 FLHHFGNJAJF, Vector2 IBEJCJOEGFO)
        {
            Vector3 value;
            Vector3 value_00;
            Vector3 value_01;
            Vector3 value_02;
            int iVar1;
            int uVar2;
            GameObject pGVar4;
            Transform pTVar5;
            UISprite[] pUVar7;
            UISprite pUVar8;
            float fVar9;
            float fVar10;
            float fVar11;
            float fVar12;
            Vector3 VVar13;
            Vector3 other_00;
            Vector3 VStack_b0;
            Vector3 VStack_a0;
            Vector3 VStack_90;
            Vector3 VStack_80;

            other_00.x = FLHHFGNJAJF.x;
            if ((this.NAMODPHLFGE) != (null))
            {
                this.Show_InputLayer_Click = false;
                this.Show_InputLayer_Motion = false;
                pUVar7 = this.NAMODPHLFGE;
                fVar11 = this.HLGCNLHEPPH.x;
                fVar9 = this.HLGCNLHEPPH.y;
                pUVar8 = pUVar7[0];
                pGVar4 = pUVar8.gameObject;
                pTVar5 = pGVar4.transform;
                VVar13 = Vector3.zero;
                pTVar5.localPosition = VVar13;
                fVar11 = (fVar11) * (0.5f);
                pUVar8.height = (int)this.HLGCNLHEPPH.y;
                fVar12 = (IBEJCJOEGFO.x) * (0.5f);
                pUVar8.width = (int)Mathf.Abs(((fVar12) - (fVar11)) - (other_00.x));
                iVar1 = pUVar8.width;
                fVar10 = this.HLGCNLHEPPH.x;
                pGVar4 = pUVar8.gameObject;
                pTVar5 = pGVar4.transform;
                VVar13 = new(((iVar1) * (0.5f)) - ((fVar10) * (0.5f)), 0, 0);
                VStack_80 = VVar13;
                value_02 = VStack_80;
                pTVar5.localPosition = value_02;
                pGVar4 = pUVar8.gameObject;
                NGUITools.UpdateWidgetCollider(pGVar4);
                pUVar7 = this.NAMODPHLFGE;
                pUVar8 = pUVar7[2];
                pGVar4 = pUVar8.gameObject;
                pTVar5 = pGVar4.transform;
                VVar13 = Vector3.zero;
                pTVar5.localPosition = VVar13;
                pUVar8.height = (int)this.HLGCNLHEPPH.y;
                pUVar8.width = (int)Mathf.Abs(((fVar11) - (other_00.x)) - (fVar12));
                fVar11 = this.HLGCNLHEPPH.x;
                uVar2 = pUVar8.width;
                iVar1 = MyRound(((fVar11) * (0.5f)) - ((uVar2) * (0.5f)));
                pGVar4 = pUVar8.gameObject;
                pTVar5 = pGVar4.transform;
                VStack_90 = new(iVar1, 0, 0);
                value_01 = VStack_90;
                pTVar5.localPosition = value_01;
                pGVar4 = pUVar8.gameObject;
                NGUITools.UpdateWidgetCollider(pGVar4);
                pUVar7 = this.NAMODPHLFGE;
                pUVar8 = pUVar7[1];
                pGVar4 = pUVar8.gameObject;
                fVar9 = (fVar9) * (0.5f);
                pTVar5 = pGVar4.transform;
                VVar13 = Vector3.zero;
                pTVar5.localPosition = VVar13;
                fVar11 = (IBEJCJOEGFO.y) * (0.5f);
                pUVar8.height = (int)Mathf.Abs(((fVar9) - (FLHHFGNJAJF.y)) - (fVar11));
                pUVar8.width = (int)this.HLGCNLHEPPH.x;
                fVar12 = this.HLGCNLHEPPH.y;
                iVar1 = pUVar8.height;
                pGVar4 = pUVar8.gameObject;
                pTVar5 = pGVar4.transform;
                VStack_a0 = new(other_00.x, ((fVar12) * (0.5f)) - ((iVar1) * (0.5f)), 0);
                value_00 = VStack_a0;
                pTVar5.localPosition = value_00;
                pGVar4 = pUVar8.gameObject;
                NGUITools.UpdateWidgetCollider(pGVar4);
                pUVar7 = this.NAMODPHLFGE;
                pUVar8 = pUVar7[3];
                pGVar4 = pUVar8.gameObject;
                pTVar5 = pGVar4.transform;
                VVar13 = Vector3.zero;
                pTVar5.localPosition = VVar13;
                pUVar8.height = (int)Mathf.Abs(((fVar11) - (fVar9)) - (FLHHFGNJAJF.y));
                pUVar8.width = (int)this.HLGCNLHEPPH.x;
                iVar1 = pUVar8.height;
                fVar9 = this.HLGCNLHEPPH.y;
                pGVar4 = pUVar8.gameObject;
                pTVar5 = pGVar4.transform;
                VStack_b0 = new(other_00.x, ((iVar1) * (0.5f)) - ((fVar9) * (0.5f)), 0);
                value = VStack_b0;
                pTVar5.localPosition = value;
                pGVar4 = pUVar8.gameObject;
                NGUITools.UpdateWidgetCollider(pGVar4);
                this.Show_Dimmers = true;
            }
            return;
        }

        public int MyRound(float LNENGBAHBKI)
        {
            int iVar1;

            iVar1 = Mathf.FloorToInt((LNENGBAHBKI) + (0.5f));
            return iVar1;
        }

        public void ShowLongTouch(Vector2 FLHHFGNJAJF)
        {
            Vector3 value;
            Transform pTVar1;
            UITweener[] pUVar2;
            int uVar5;
            UITweener pUVar6;
            Vector3 other;
            Vector3 VStack_50;
            int iVar4;

            this.Show_LongTouch = true;
            pTVar1 = this.EICHDIHMNDL.transform;
            other.x = (FLHHFGNJAJF.x) + (25.0f);
            other.y = (FLHHFGNJAJF.y) + (-(63.0f));
            other.z = 0.0f;
            VStack_50 = other;
            value = VStack_50;
            pTVar1.localPosition = value;
            pTVar1 = this.EICHDIHMNDL.transform;
            pUVar2 = pTVar1.GetComponentsInChildren<UITweener>();
            if (((pUVar2) != (null)) && 0 < pUVar2.Length)
            {
                uVar5 = 0;
                do
                {
                    pUVar6 = pUVar2[uVar5];
                    pUVar6.ResetToBeginning();
                    pUVar6 = pUVar2[uVar5];
                    pUVar6.PlayForward();
                    iVar4 = pUVar2.Length;
                    uVar5 = (uVar5) + (1);
                } while ((uVar5) < (iVar4));
            }
            return;
        }

        public void ShowMultiBrim(Vector2[] FLHHFGNJAJF, Vector2[] IBEJCJOEGFO)
        {
            Vector3 value;
            bool bVar1;
            Transform pTVar3;
            int uVar5;
            GameObject pGVar6;
            UISprite[] pUVar7;
            TweenScale[] pTVar8;
            TweenScale pTVar9;
            int uVar10;
            Vector3 VStack_80;

            pGVar6 = this.JBEDOICKNOO;
            UtilityClass.SetActiveSafe(pGVar6, true);
            uVar10 = 0;
            while (true)
            {
                if ((this.DHPMNFFCOKB.Length) <= (uVar10))
                {
                    return;
                }
                pUVar7 = this.DHPMNFFCOKB;
                pUVar7[uVar10].width = (int)((IBEJCJOEGFO[uVar10].x) + (25.0f));
                pUVar7 = this.DHPMNFFCOKB;
                pUVar7[uVar10].height = (int)((IBEJCJOEGFO[uVar10].y) + (25.0f));
                pUVar7 = this.DHPMNFFCOKB;
                pTVar3 = pUVar7[uVar10].transform;
                uVar5 = FLHHFGNJAJF.Length;
                if ((uVar5) <= (uVar10))
                {
                    break;
                }
                VStack_80 = new(FLHHFGNJAJF[uVar10].x, FLHHFGNJAJF[uVar10].y);
                value = VStack_80;
                pTVar3.localPosition = value;
                pUVar7 = this.DHPMNFFCOKB;
                pGVar6 = pUVar7[uVar10].gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                this.Show_MultiBrim = true;
                pTVar8 = this.IFEIIDPDPBI;
                pTVar9 = pTVar8[uVar10];
                bVar1 = pTVar9 == null;
                if (bVar1)
                {
                    pUVar7 = this.DHPMNFFCOKB;
                    pTVar8 = this.IFEIIDPDPBI;
                    pTVar3 = pUVar7[uVar10].transform;
                    pTVar9 = pTVar3.GetComponent<TweenScale>();
                    pTVar8[uVar10] = pTVar9;
                }
                pTVar8 = this.IFEIIDPDPBI;
                pTVar9 = pTVar8[uVar10];
                bVar1 = pTVar9 != null;
                if (bVar1)
                {
                    pTVar8 = this.IFEIIDPDPBI;
                    pTVar8[uVar10].enabled = true;
                    pTVar8 = this.IFEIIDPDPBI;
                    pTVar8[uVar10].ResetToBeginning();
                    pTVar8 = this.IFEIIDPDPBI;
                    pTVar8[uVar10].PlayForward();
                }
                uVar10 = (uVar10) + (1);
            }
        }

        public void ShowTouch(Vector2 FLHHFGNJAJF)
        {
            Vector3 value;
            Transform pTVar1;
            UITweener[] pUVar2;
            int iVar4;
            int uVar5;
            UITweener pUVar6;
            Vector3 other;
            Vector3 VStack_50;

            this.Show_Touch = true;
            pTVar1 = this.LDODMBLOCFI.transform;
            other.x = (FLHHFGNJAJF.x) + (25.0f);
            other.y = (FLHHFGNJAJF.y) + (-(63.0f));
            other.z = 0.0f;
            VStack_50 = other;
            value = VStack_50;
            pTVar1.localPosition = value;
            pTVar1 = this.LDODMBLOCFI.transform;
            pUVar2 = pTVar1.GetComponentsInChildren<UITweener>();
            if (((pUVar2) != (null)) && 0 < pUVar2.Length)
            {
                uVar5 = 0;
                do
                {
                    pUVar6 = pUVar2[uVar5];
                    pUVar6.ResetToBeginning();
                    pUVar6 = pUVar2[uVar5];
                    pUVar6.PlayForward();
                    iVar4 = pUVar2.Length;
                    uVar5 = (uVar5) + (1);
                } while ((uVar5) < (iVar4));
            }
            return;
        }
    }
}