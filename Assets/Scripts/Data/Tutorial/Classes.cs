using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using static GameDefine;

namespace Tutorial
{
    public class Classes
    {
        public class TuAction
        {
            protected object LNENGBAHBKI;

            public virtual void Execute() { }
        }

        public class TuCondition
        {
            protected object LNENGBAHBKI;

            public virtual bool IsMatch() => true;
        }

        public class ConditionCreator
        {
            public static TuCondition Create(string LIAADGEJKJJ, object LNENGBAHBKI)
            {
                throw new NotImplementedException();
            }
        }

        public class ActionCreator
        {
            public static TuAction Create(string LIAADGEJKJJ, object LNENGBAHBKI)
            {
                throw new NotImplementedException();
            }
        }

        public class Step
        {
            public int mID;
            public int mOrder;
            public int mRewardID;
            public bool mIsRepeat;
            public Enum.InputType mInputState;
            public Enum.UIFocusType mFocusType;
            public List<TuCondition> mConditions;
            public List<TuAction> mEnterActions;
            public List<TuAction> mPostActions;
            public string mPortraitSpriteName;
            public string mDialogueTextID;
            public string mPopupImage;
            public string mTargetObjectName;
            public int mIndicatorType;
            public float mDialogueYOffset;
            public string mVoiceSoundTableID;

            public bool IsWait
            {
                get => mInputState != Enum.InputType.None && mInputState != Enum.InputType.NoMessage;
            }

            public void ExecuteEnterActions()
            {
                int iVar1;
                TuAction pDVar2;
                string message;
                TuAction pDVar3;
                int index;

                index = 0;
                while (true)
                {
                    iVar1 = this.mEnterActions.Count;
                    if ((iVar1) <= (index))
                    {
                        return;
                    }
                    pDVar2 = this.mEnterActions[index];
                    message = UtilityClass.StrFormat("[EnterAction] {0}", pDVar2);
                    LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                    if ((this.mEnterActions) == (null))
                    {
                        break;
                    }
                    pDVar3 = this.mEnterActions[index];
                    pDVar3.Execute();
                    index = (index) + (1);
                }
            }

            public Step(TutorialTableStr FPFPKMALOOM)
            {
                int iVar1;
                List<TuCondition> pLVar2;
                List<TuAction> pLVar3;
                List<TuAction> pLVar4;
                TuCondition pDVar3;
                TuAction pDVar4;
                object IPJKHGDPJFJ;
                object IBCMBJBAJOD;
                string message;
                int local_38;
                int local_34;

                pLVar2 = new();
                this.mConditions = pLVar2;
                pLVar3 = new();
                this.mEnterActions = pLVar3;
                pLVar4 = new();
                this.mPostActions = pLVar4;
                this.mID = FPFPKMALOOM.mID;
                this.mOrder = FPFPKMALOOM.mOrder;
                this.mRewardID = FPFPKMALOOM.mRewardID;
                this.mInputState = FPFPKMALOOM.mInputState;
                this.mFocusType = FPFPKMALOOM.mFocusType;
                this.mIsRepeat = (FPFPKMALOOM.mIsRepeat) != (false);
                this.mIndicatorType = FPFPKMALOOM.mIndicatorType;
                this.mPortraitSpriteName = FPFPKMALOOM.mPortraitSpriteName;
                this.mDialogueTextID = FPFPKMALOOM.mDialogueTextID;
                this.mDialogueYOffset = FPFPKMALOOM.mDialogueYOffset;
                this.mPopupImage = FPFPKMALOOM.mPopupImage;
                this.mTargetObjectName = FPFPKMALOOM.mTargetObjectName;
                this.mVoiceSoundTableID = FPFPKMALOOM.mVoiceSoundTableID;
                pDVar3 = ConditionCreator.Create(FPFPKMALOOM.mCond_1, FPFPKMALOOM.mCond_Value_1);
                if ((pDVar3) != (null))
                {
                    this.mConditions.Add(pDVar3);
                }
                pDVar3 = ConditionCreator.Create(FPFPKMALOOM.mCond_2, FPFPKMALOOM.mCond_Value_2);
                if ((pDVar3) != (null))
                {
                    this.mConditions.Add(pDVar3);
                }
                pDVar3 = ConditionCreator.Create(FPFPKMALOOM.mCond_3, FPFPKMALOOM.mCond_Value_3);
                if ((pDVar3) != (null))
                {
                    this.mConditions.Add(pDVar3);
                }
                iVar1 = this.mConditions.Count;
                if ((iVar1) == (0))
                {
                    local_34 = this.mID;
                    IPJKHGDPJFJ = local_34.ToString();
                    local_38 = this.mOrder;
                    IBCMBJBAJOD = local_38.ToString();
                    message = UtilityClass.StrFormat("No conditions were created during step creation. id({0}) order({1})", IPJKHGDPJFJ, IBCMBJBAJOD);
                    LogClass.DebugLogError(message, null);
                }
                pDVar4 = ActionCreator.Create(FPFPKMALOOM.mEnter_Action, FPFPKMALOOM.mEnter_Action_Value);
                if ((pDVar4) != (null))
                {
                    this.mEnterActions.Add(pDVar4);
                }
                pDVar4 = ActionCreator.Create(FPFPKMALOOM.mPost_Action_1, FPFPKMALOOM.mPost_Action_Value_1);
                if ((pDVar4) != (null))
                {
                    this.mPostActions.Add(pDVar4);
                }
                pDVar4 = ActionCreator.Create(FPFPKMALOOM.mPost_Action_2, FPFPKMALOOM.mPost_Action_Value_2);
                if ((pDVar4) != (null))
                {
                    this.mPostActions.Add(pDVar4);
                }
                pDVar4 = ActionCreator.Create(FPFPKMALOOM.mPost_Action_3, FPFPKMALOOM.mPost_Action_Value_3);
                if ((pDVar4) != (null))
                {
                    this.mPostActions.Add(pDVar4);
                }
                return;
            }

            public void ExecutePostActions()
            {
                int iVar1;
                TuAction pDVar2;
                string message;
                TuAction pDVar3;
                int index;

                index = 0;
                while (true)
                {
                    iVar1 = this.mPostActions.Count;
                    if ((iVar1) <= (index))
                    {
                        return;
                    }
                    pDVar2 = this.mPostActions[index];
                    message = UtilityClass.StrFormat("[PostAction] {0}", pDVar2);
                    LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                    if ((this.mPostActions) == (null))
                    {
                        break;
                    }
                    pDVar3 = this.mPostActions[index];
                    pDVar3.Execute();
                    index = (index) + (1);
                }
            }


            public bool IsMatchs()
            {
                int iVar1;
                TuCondition pDVar2;
                bool uVar3;
                object IPJKHGDPJFJ;
                object IBCMBJBAJOD;
                string message;
                int index;
                int iStack_38;
                int iStack_34;

                if (((this.mConditions) == (null)) || mConditions.Count == 0)
                {
                    iStack_34 = this.mID;
                    IPJKHGDPJFJ = iStack_34.ToString();
                    iStack_38 = this.mOrder;
                    IBCMBJBAJOD = iStack_38.ToString();
                    message = UtilityClass.StrFormat("Tutorial Invalid Data ID({0}), Order({1})! conditions container is null or zero-count", IPJKHGDPJFJ, IBCMBJBAJOD);
                    LogClass.DebugLogWarning(message, null);
                }
                else
                {
                    index = 0;
                    do
                    {
                        iVar1 = this.mConditions.Count;
                        if ((iVar1) <= (index))
                        {
                            return true;
                        }
                        pDVar2 = this.mConditions[index];
                        uVar3 = pDVar2.IsMatch();
                        index = (index) + (1);
                    } while (uVar3);
                }
                return false;
            }

        }

        public class Pack
        {
            public List<Step> mSteps;
            private bool _ICAGEGJGKPO_k__BackingField;

            public Step CheckHeader
            {
                get
                {
                    if (mSteps.Count < 1) return null;
                    return mSteps[0];
                }
            }

            public bool IsClosed
            {
                get => this._ICAGEGJGKPO_k__BackingField;
                set => this._ICAGEGJGKPO_k__BackingField = value;
            }

            public bool IsRepeat
            {
                get
                {
                    Step pCVar1;
                    bool pCVar2 = false;
                    pCVar1 = this.CheckHeader;
                    if ((pCVar1) != (null))
                    {
                        pCVar1 = this.CheckHeader;
                        pCVar2 = (pCVar1.mIsRepeat) != (false);
                    }
                    return pCVar2;
                }
            }

            public Step GetAt(int IDMNGAEOCBB)
            {
                int iVar1;
                Step pCVar2;
                if ((-(1)) < (IDMNGAEOCBB))
                {
                    iVar1 = this.mSteps.Count;
                    if ((IDMNGAEOCBB) < (iVar1))
                    {
                        if ((this.mSteps) != (null))
                        {
                            pCVar2 = this.mSteps[IDMNGAEOCBB];
                            return pCVar2;
                        }
                    }
                }
                return null;
            }

            public bool IsMatch()
            {
                Step pCVar2;

                if (this._ICAGEGJGKPO_k__BackingField == false && CheckHeader != null)
                {
                    pCVar2 = CheckHeader;
                    if (pCVar2.IsMatchs()) return true;
                }

                return false;
            }

            public void Release()
            {
                int iVar1;
                int index;
                List<Step> this_00;
                index = 0;
                while (true)
                {
                    iVar1 = this.mSteps.Count;
                    this_00 = this.mSteps;
                    if ((this_00) == (null))
                    {
                        break;
                    }
                    if ((iVar1) <= (index))
                    {
                        this_00.Clear();
                        return;
                    }
                    this_00[index] = null;
                    index = (index) + (1);
                }
            }

            public void Add(TutorialTableStr FPFPKMALOOM)
            {
                int iVar1;
                Step this_02;
                List<Step> this_03;
                List<Step> this_04;
                TutorialTableStr GStack_1c0;
                TutorialTableStr auStack_100;

                auStack_100 = FPFPKMALOOM;
                this_04 = this.mSteps;
                iVar1 = this_04.FindIndex((LBMMGPPOFME) => auStack_100.mID == LBMMGPPOFME.mID && auStack_100.mOrder == LBMMGPPOFME.mOrder);
                if ((iVar1) < (0))
                {
                    this_03 = this.mSteps;
                    GStack_1c0 = auStack_100;
                    this_02 = new(GStack_1c0);
                    this_03.Add(this_02);
                }
                return;
            }

        }
    }
}