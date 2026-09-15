using System;
using System.Collections;
using static GameDefine;
using static Goto.ToMove;
using static UPSceneManager;

namespace Goto
{
    public class ToReverse : MonoSingletonT<ToReverse>
    {
        private Goto.Type JFNGPHLLBLD;
        private Goto.Type AJIOGNNPGFB;
        private object MBGDGCPMPCG;
        private object CJJBNGNGBBM;
        private bool GFIPGJGPHMN;
        private int CPGIPDHKKKG;
        private int IKLMOHDBMEA;
        private bool _KJGFPCJKOAM_k__BackingField;
        private bool _LEPDFMDEALJ_k__BackingField;

        public static bool ReverseToBeginnig()
        {
            bool bVar1;
            ToReverse pAVar2;
            UPSceneManager this_01;

            pAVar2 = ToReverse.Instance;
            if ((pAVar2.AJIOGNNPGFB) == Goto.Type.MAX)
            {
                bVar1 = false;
            }
            else
            {
                this_01 = UPSceneManager.Instance;
                this_01.BeginFade(ToReverse_c__ReverseToBeginnig_b__17_0, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                bVar1 = true;
            }
            return bVar1;
        }

        private static void ToReverse_c__ReverseToBeginnig_b__17_0()
        {
            ToReverse this_00;
            ToReverse pAVar1;

            this_00 = ToReverse.Instance;
            pAVar1 = ToReverse.Instance;
            this_00.Process(pAVar1.AJIOGNNPGFB);
            pAVar1 = ToReverse.Instance;
            pAVar1.AJIOGNNPGFB = Goto.Type.MAX;
            return;
        }

        public void End()
        {
            UPSceneManager this_00;
            IEnumerator routine;

            if ((this.GFIPGJGPHMN) == (false))
            {
                routine = this.StepByStep();
                this.StartCoroutine(routine);
                return;
            }
            this_00 = UPSceneManager.Instance;
            this_00.BeginFade(() =>
            {
                SceneType UVar1;
                UPSceneManager pUVar2;
                IEnumerator routine;

                pUVar2 = UPSceneManager.Instance;
                UVar1 = pUVar2.CurrentSceneType;
                if ((UVar1) != (UPSceneManager.SceneType.Lobby))
                {
                    this._LEPDFMDEALJ_k__BackingField = true;
                    pUVar2 = UPSceneManager.Instance;
                    pUVar2.ChangeScene(UPSceneManager.SceneType.Lobby, true, () => this._LEPDFMDEALJ_k__BackingField = false);
                }
                routine = this.StepByStep();
                this.StartCoroutine(routine);
                return;
            }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        }

        public IEnumerator StepByStep()
        {
            int DKPPOLODFOJ = 0;
            object HNDLHAEMIJF = null;

            ToReverse this_00;
            while (true)
            {
                if ((DKPPOLODFOJ) < (2))
                {
                    this_00 = this;
                    DKPPOLODFOJ = -(1);
                    if ((this_00._LEPDFMDEALJ_k__BackingField) != (false))
                    {
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    this_00.Process(this_00.JFNGPHLLBLD);
                }
                yield break;
            }
        }

        public static ToReverse Begin(Type GMKMOPDFDJM)
        {
            ToReverse pAVar1;
            ToReverse pAVar2;
            ToReverse pAVar3;
            ToReverse pAVar4;
            ToReverse pAVar5;
            ToReverse pTVar1;

            pAVar1 = ToReverse.Instance;
            pAVar1.JFNGPHLLBLD = Type.MAX;
            pAVar2 = ToReverse.Instance;
            pAVar2.AJIOGNNPGFB = GMKMOPDFDJM;
            pAVar3 = ToReverse.Instance;
            pAVar3.MBGDGCPMPCG = null;
            pAVar4 = ToReverse.Instance;
            pAVar4.CJJBNGNGBBM = null;
            pAVar5 = ToReverse.Instance;
            pAVar5.GFIPGJGPHMN = true;
            pTVar1 = ToReverse.Instance;
            return pTVar1;
        }

        public ToReverse GotoType(Type OMFLOJFMKNO, int GJFGDJHLAGM, int PLLDLJHECJA)
        {
            ToReverse pTVar1;
            this.JFNGPHLLBLD = OMFLOJFMKNO;
            this.CPGIPDHKKKG = GJFGDJHLAGM;
            this.IKLMOHDBMEA = PLLDLJHECJA;
            pTVar1 = ToReverse.Instance;
            return pTVar1;
        }

        public ToReverse Parameter(object IGAGNHKLIIK, object MCMPKOODPEA, bool NANPLCOGDFF)
        {
            ToReverse pTVar1;
            this.MBGDGCPMPCG = IGAGNHKLIIK;
            this.CJJBNGNGBBM = MCMPKOODPEA;
            this.GFIPGJGPHMN = NANPLCOGDFF;
            pTVar1 = ToReverse.Instance;
            return pTVar1;
        }

        public void Process(Type OMFLOJFMKNO)
        {
            bool bVar3;
            int iVar4;
            UIManager this_00;
            UI_Lobby this_01;
            UPSceneManager this_02;
            GameInfo pGVar5;
            TableManager pTVar6;
            bool uVar7;
            GameInfo pGVar8;
            object pOVar9;
            ActionPack HOEKIKJFBFP;
            ChapterStr GStack_938;
            StageStr GStack_8b0;
            StageStr GStack_7b8;
            StageStr GStack_6c0;
            ChapterStr GStack_5c8;
            StageStr GStack_540;
            ChapterStr GStack_448;
            StageStr GStack_3c0;
            StageStr GStack_2c8;
            ChapterStr GStack_1d0;
            StageStr GStack_148;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby) as UI_Lobby;
            bVar3 = this_01 == null;
            if (bVar3)
            {
                return;
            }
            switch (OMFLOJFMKNO)
            {
                case Goto.Type.Lobby:
                    this_01.SetCameraStateMain();
                    this_02 = UPSceneManager.Instance;
                    this_02.EndFade(null, 0.5f);
                    break;
                default:
                    this_02 = UPSceneManager.Instance;
                    this_02.EndFade(null, 0.5f);
                    break;
                case Goto.Type.StageReady:
                    this_01.SetCameraStateContents();
                    pOVar9 = this.MBGDGCPMPCG;
                    iVar4 = Convert.ToInt32(pOVar9);
                    pTVar6 = TableManager.Instance;
                    GStack_3c0 = pTVar6.GetStage_1(iVar4);
                    GStack_148 = GStack_3c0;
                    uVar7 = Inlined.FUN_01b28bac(GStack_148);
                    if (uVar7)
                    {
                        pGVar5 = GameInfo.Instance;
                        pTVar6 = TableManager.Instance;
                        var GStack_8b0_1 = pTVar6.GetChapter_1(GStack_148.mChapter_id);
                        GStack_448 = GStack_8b0_1;
                        pGVar5.CurrentChapter = GStack_448;
                        pGVar5 = GameInfo.Instance;
                        GStack_3c0 = new();
                        GStack_540 = GStack_3c0;
                        pGVar5.CurrentStage = GStack_540;
                        pGVar5 = GameInfo.Instance;
                        pGVar5.CurrentComplex = GameDefine.ComplexType.NONE;
                        pGVar5 = GameInfo.Instance;
                        GStack_5c8 = pGVar5.CurrentChapter;
                        GStack_1d0 = GStack_5c8;
                        uVar7 = Inlined.FUN_01a25100(GStack_1d0);
                        if (!uVar7)
                        {
                            return;
                        }
                        pGVar5 = GameInfo.Instance;
                        var GStack_3c0_1 = pGVar5.CurrentChapter;
                        if ((GStack_3c0_1.mType) != (GameDefine.ChapterType.All_Material))
                        {
                            pGVar5 = GameInfo.Instance;
                            GStack_3c0_1 = pGVar5.CurrentChapter;
                            if ((GStack_3c0_1.mType) != (GameDefine.ChapterType.RealTime_PVP))
                            {
                                pGVar5 = GameInfo.Instance;
                                GStack_3c0 = GStack_148;
                                GStack_6c0 = GStack_3c0;
                                pGVar5.CurrentStage = GStack_6c0;
                            }
                        }
                        pGVar5 = GameInfo.Instance;
                        GStack_3c0_1 = pGVar5.CurrentChapter;
                        if ((GStack_3c0_1.mType) != (GameDefine.ChapterType.NormalBattle))
                        {
                            pGVar5 = GameInfo.Instance;
                            GStack_3c0_1 = pGVar5.CurrentChapter;
                            if ((GStack_3c0_1.mType) != (GameDefine.ChapterType.Cronous))
                            {
                                pGVar5 = GameInfo.Instance;
                                var GStack_3c0_4 = pGVar5.CurrentChapter;
                                bVar3 = true;
                                this_01.ClickChapter(GStack_3c0_4.mType, bVar3, true);
                                return;
                            }
                        }
                        pGVar5 = GameInfo.Instance;
                        pGVar8 = GameInfo.Instance;
                        GStack_3c0_1 = pGVar8.CurrentChapter;
                        pGVar5.CurrentComplex = GStack_3c0_1.mGrade;
                    }
                    pGVar5 = GameInfo.Instance;
                    var GStack_3c0_2 = pGVar5.CurrentChapter;
                    bVar3 = true;
                    this_01.ClickChapter(GStack_3c0_2.mType, bVar3, true);
                    return;
                case Goto.Type.Summon:
                    this_01.SetCameraStateMain();
                    this_01.ClickSummon();
                    break;
                case Goto.Type.Char:
                    this_01.SetCameraStateMain();
                    pTVar6 = TableManager.Instance;
                    bVar3 = pTVar6.IsBlockedFunctionControl("135_7_3");
                    if (bVar3)
                    {
                        this_01.ClickGotoCharacter();
                    }
                    else
                    {
                        iVar4 = this.IKLMOHDBMEA;
                        HOEKIKJFBFP.mValue2 = iVar4;
                        HOEKIKJFBFP.mType = Type.Char;
                        HOEKIKJFBFP.mValue1 = CPGIPDHKKKG;
                        UIUtilityClass.GotoScene(HOEKIKJFBFP, true, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    }
                    break;
                case Goto.Type.Refinery:
                    this_01.SetCameraStateMain();
                    this_01.ClickRefinery();
                    break;
                case Goto.Type.Community:
                    this_01.SetCameraStateMain();
                    this_01.ClickCommunity();
                    break;
                case Goto.Type.Collection:
                    this_01.SetCameraStateMain();
                    this_01.ClickCollection();
                    break;
                case Goto.Type.Shop_Normal:
                    this_01.SetCameraStateMain();
                    this_01.ClickShop(UI_Cheat.eTAB.TAB1, false, false);
                    break;
                case Goto.Type.StageNotReady:
                    this_01.SetCameraStateContents();
                    pOVar9 = this.MBGDGCPMPCG;
                    iVar4 = Convert.ToInt32(pOVar9);
                    pGVar5 = GameInfo.Instance;
                    GStack_3c0 = new();
                    GStack_7b8 = GStack_3c0;
                    pGVar5.CurrentStage = GStack_7b8;
                    pTVar6 = TableManager.Instance;
                    GStack_8b0 = pTVar6.GetStage_1(iVar4);
                    GStack_2c8 = GStack_8b0;
                    uVar7 = Inlined.FUN_01b28bac(GStack_2c8);
                    if (uVar7)
                    {
                        pGVar5 = GameInfo.Instance;
                        pTVar6 = TableManager.Instance;
                        var GStack_3c0_1 = pTVar6.GetChapter_1(GStack_2c8.mChapter_id);
                        GStack_938 = GStack_3c0_1;
                        pGVar5.CurrentChapter = GStack_938;
                        pGVar5 = GameInfo.Instance;
                        pGVar5.CurrentComplex = GameDefine.ComplexType.NONE;
                        pGVar5 = GameInfo.Instance;
                        var GStack_8b0_1 = pGVar5.CurrentChapter;
                        if ((GStack_8b0_1.mType) == ChapterType.NormalBattle)
                        {
                            pGVar5 = GameInfo.Instance;
                            pGVar8 = GameInfo.Instance;
                            GStack_3c0_1 = pGVar8.CurrentChapter;
                            pGVar5.CurrentComplex = GStack_3c0_1.mGrade;
                        }
                    }
                    pGVar5 = GameInfo.Instance;
                    var GStack_3c0_3 = pGVar5.CurrentChapter;
                    bVar3 = false;
                    this_01.ClickChapter(GStack_3c0_3.mType, bVar3, true);
                    break;
            }
            return;
        }
    }
}