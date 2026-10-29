
using Google.Protobuf.WellKnownTypes;
using Goto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

/** This class is a misnomer. It's used for anything which is exported out of a source function into an anonymous (FUN_) call.
 *  (By the time I realized the name was a mistake, it was too much effort to fix. Fix once decomp is done). */
public static class Inlined
{
    public static int UserInfoObj_GetLanguageCode(UserInfoObj param_1)
    {
        bool bVar1;
        GameInfo pPVar2;
        string pSVar3;
        int GVar5;
        string this_00;
        ELANGUAGE_TYPE local_34;

        local_34 = GameDefine.ELANGUAGE_TYPE.English;
        pPVar2 = GameInfo.Instance;
        this_00 = pPVar2.AHENHAPBAPI;
        local_34 = GameDefine.ELANGUAGE_TYPE.Korean;
        pSVar3 = local_34.ToString();
        bVar1 = this_00.Equals(pSVar3);
        if (bVar1)
        {
            GVar5 = 1;
        }
        else
        {
            local_34 = GameDefine.ELANGUAGE_TYPE.Japanese;
            pSVar3 = local_34.ToString();
            bVar1 = this_00.Equals(pSVar3);
            if (bVar1)
            {
                GVar5 = 2;
            }
            else
            {
                local_34 = GameDefine.ELANGUAGE_TYPE.Thai;
                pSVar3 = local_34.ToString();
                bVar1 = this_00.Equals(pSVar3);
                GVar5 = 3;
                if (!(bVar1))
                {
                    local_34 = GameDefine.ELANGUAGE_TYPE.ChineseSimplified;
                    pSVar3 = local_34.ToString();
                    bVar1 = this_00.Equals(pSVar3);
                    GVar5 = 4;
                    if (!(bVar1))
                    {
                        local_34 = GameDefine.ELANGUAGE_TYPE.ChineseTraditional;
                        pSVar3 = local_34.ToString();
                        bVar1 = this_00.Equals(pSVar3);
                        if (bVar1)
                        {
                            GVar5 = 5;
                        }
                        else
                        {
                            local_34 = GameDefine.ELANGUAGE_TYPE.German;
                            pSVar3 = local_34.ToString();
                            bVar1 = this_00.Equals(pSVar3);
                            if (bVar1)
                            {
                                GVar5 = 7;
                            }
                            else
                            {
                                local_34 = GameDefine.ELANGUAGE_TYPE.Spanish;
                                pSVar3 = local_34.ToString();
                                bVar1 = this_00.Equals(pSVar3);
                                if (bVar1)
                                {
                                    GVar5 = 8;
                                }
                                else
                                {
                                    local_34 = GameDefine.ELANGUAGE_TYPE.French;
                                    pSVar3 = local_34.ToString();
                                    bVar1 = this_00.Equals(pSVar3);
                                    GVar5 = 9;
                                    if (!(bVar1))
                                    {
                                        local_34 = GameDefine.ELANGUAGE_TYPE.Portuguese;
                                        pSVar3 = local_34.ToString();
                                        bVar1 = this_00.Equals(pSVar3);
                                        if (bVar1)
                                        {
                                            GVar5 = 10;
                                        }
                                        else
                                        {
                                            local_34 = GameDefine.ELANGUAGE_TYPE.Russian;
                                            pSVar3 = local_34.ToString();
                                            bVar1 = this_00.Equals(pSVar3);
                                            GVar5 = 11;
                                            if (!(bVar1))
                                            {
                                                GVar5 = 6;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return GVar5;
    }

    public static bool FUN_01a25728(GameDefine.CharacterTableStr param_1)
    {
        if (param_1.mSkillInfoList == null)
        {
            return false;
        }

        var index = 0;
        while (true)
        {
            var iVar1 = param_1.mSkillInfoList.Count;
            if (iVar1 <= index)
            {
                return false;
            }

            if (param_1.mSkillInfoList[index].mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL) return true;
            index += 1;
        }
    }

    public static int FUN_01a257f8(GameDefine.CharacterTableStr param_1)
    {
        var index = 0;
        while (true)
        {
            var iVar1 = param_1.mSkillInfoList.Count;
            if (iVar1 <= index)
            {
                return 0;
            }

            if (param_1.mSkillInfoList[index].mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL) return param_1.mSkillInfoList[index].mSkillTableID;
            index += 1;
        }
    }

    public static int FUN_012403e4(bool param_1, bool param_2)
    {
        if (param_1 == param_2) return 0;
        else if (param_1 == false) return -1;
        else return 1;
    }

    public static int FUN_01208248(float param_1, float param_2)
    {
        if (param_2 < param_1) return -1;
        if (param_2 <= param_1)
        {
            if (param_2 == param_1) return 0;
            if (float.IsNaN(param_2) && float.IsNaN(param_1)) return 0;
        }
        return 1;
    }

    public static int FUN_024e6118(int param_1, int param_2)
    {
        if (param_1 < param_2) return -1;
        return (param_2 < param_1) ? 1 : 0;
    }

    public static bool FUN_0153f0a0(ObscuredInt param_1, ObscuredInt param_2)
    {
        return param_1 == param_2;
    }

    public static int FUN_0153f254(ObscuredInt param_1, ObscuredInt param_2)
    {
        return param_1 - param_2;
    }

    public static bool FUN_01241938(int param_1, int param_2)
    {
        return param_1 == param_2;
    }

    public static bool FUN_012402dc(bool param_1, bool param_2)
    {
        return param_1 == param_2;
    }

    public static bool FUN_024e61bc(int param_1, int param_2)
    {
        return param_1 == param_2;
    }

    public static bool FUN_024e5400(short param_1, short param_2)
    {
        return param_1 == param_2;
    }

    internal static int FUN_01a25718(CharacterTableStr gStack_108)
    {
        return gStack_108._mResourceTableID_k__BackingField;
    }

    internal static EquipmentCostumeStr FUN_01a25344(CharacterObj eANLOPNHBIE)
    {
        return eANLOPNHBIE.mEquipmentCostume;
    }

    internal static string FUN_01240194(bool acStack_24)
    {
        return acStack_24 ? "True" : "False";
    }

    internal static int FUN_01a259a0(CharacterTableStr param_1, int param_2, out int param_3)
    {
        int iVar1;
        int index;
        int iVar2;
        SkillInfoInCharacterTableStr GVar3;

        param_3 = 0;
        index = 0;
        iVar2 = -(1);
        while (true)
        {
            iVar1 = param_1.mSkillInfoList.Count;
            if ((iVar1) <= (index))
            {
                return 0;
            }
            GVar3 = param_1.mSkillInfoList[index];
            param_3 = (int)GVar3.mNaturalTypeEnum;
            if (GVar3.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.NORMAL_SKILL && ++iVar2 == param_2)
            {
                break;
            }
            index = (index) + (1);
        }
        if ((index) < (0))
        {
            return 0;
        }
        GVar3 = param_1.mSkillInfoList[index];
        return GVar3.mSkillTableID;
    }

    internal static void FUN_01968820(ref TCPDefine.ChatServerInfoStr param_1, ref TCPDefine.ChatServerInfoStr param_2, Dictionary<string, object> param_3)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        int iVar4;
        object pUVar5;
        string pSVar6;
        string ppSVar7;

        if ((param_3) == (null))
        {
            ppSVar7 = "[ChatServerInfoStr::Parse] parse error!(result)";
        }
        else
        {
            bVar3 = param_3.ContainsKey("result");
            if (!(bVar3))
            {
                ppSVar7 = "[ChatServerInfoStr::Parse] parse error!(result)";
                LogClass.DebugLog(ppSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                pSVar6 = null;
                param_1 = new();
                param_1.mMessage = pSVar6;
                return;
            }
            pUVar5 = param_3["result"];
            iVar4 = Convert.ToInt32(pUVar5);
            param_2.mResult = iVar4;
            param_1.mResult = iVar4;
            if ((iVar4) == (100))
            {
                bVar3 = param_3.ContainsKey("message");
                if (bVar3)
                {
                    bVar3 = param_3.ContainsKey("server_ip");
                    if (bVar3)
                    {
                        bVar3 = param_3.ContainsKey("server_port");
                        if (bVar3)
                        {
                            bVar3 = param_3.ContainsKey("game_server_id");
                            if ((bVar3) && param_3.ContainsKey("login_key"))
                            {
                                pUVar5 = param_3["message"];
                                pSVar6 = Convert.ToString(pUVar5);
                                param_2.mMessage = pSVar6;
                                pUVar5 = param_3["server_ip"];
                                pSVar6 = Convert.ToString(pUVar5);
                                param_2.mServerIP = pSVar6;
                                pUVar5 = param_3["server_dns"];
                                pSVar6 = Convert.ToString(pUVar5);
                                param_2.mServerDNS = pSVar6;
                                pUVar5 = param_3["server_port"];
                                iVar4 = Convert.ToInt32(pUVar5);
                                param_2.mPort = iVar4;
                                pUVar5 = param_3["game_server_id"];
                                iVar4 = Convert.ToInt32(pUVar5);
                                param_2.mGameServerID = iVar4;
                                pUVar5 = param_3["login_key"];
                                param_2.mLoginKey = pUVar5 as string;
                                param_2.mWaitSeconds = 0;
                                bVar3 = param_3.ContainsKey("game_server_name");
                                if (bVar3)
                                {
                                    pUVar5 = param_3["game_server_name"];
                                    pSVar6 = Convert.ToString(pUVar5);
                                    param_2.mGameServerName = pSVar6;
                                }
                                else
                                {
                                    param_2.mGameServerName = string.Empty;
                                }
                                param_1.mGameServerName = param_2.mGameServerName;
                                iVar4 = param_2.mWaitSeconds;
                                iVar1 = param_2.mPort;
                                iVar2 = param_2.mGameServerID;
                                param_1.mLoginKey = param_2.mLoginKey;
                                param_1.mWaitSeconds = iVar4;
                                param_1.mPort = iVar1;
                                param_1.mGameServerID = iVar2;
                                pSVar6 = param_2.mServerIP;
                                param_1.mServerDNS = param_2.mServerDNS;
                                param_1.mServerIP = pSVar6;
                                pSVar6 = param_2.mMessage;
                                param_1.mMessage = pSVar6;
                                return;
                            }
                        }
                    }
                }
                ppSVar7 = "[ChatServerInfoStr::Parse] parse error!";
            }
            else
            {
                bVar3 = param_3.ContainsKey("remain_sec");
                if (bVar3)
                {
                    pUVar5 = param_3["remain_sec"];
                    iVar4 = Convert.ToInt32(pUVar5);
                    param_2.mWaitSeconds = iVar4;
                    param_1.mGameServerName = param_2.mGameServerName;
                    iVar4 = param_2.mWaitSeconds;
                    iVar1 = param_2.mPort;
                    iVar2 = param_2.mGameServerID;
                    param_1.mLoginKey = param_2.mLoginKey;
                    param_1.mWaitSeconds = iVar4;
                    param_1.mPort = iVar1;
                    param_1.mGameServerID = iVar2;
                    pSVar6 = param_2.mServerIP;
                    param_1.mServerDNS = param_2.mServerDNS;
                    param_1.mServerIP = pSVar6;
                    pSVar6 = param_2.mMessage;
                    param_1.mMessage = pSVar6;
                    return;
                }
                ppSVar7 = "[ChatServerInfoStr::Parse] parse error!(remain_sec)";
            }
        }
        LogClass.DebugLog(ppSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        pSVar6 = null;
        param_1 = new();
        param_1.mMessage = pSVar6;
        return;
    }

    internal static bool FUN_01967254(TCPDefine.ChatServerInfoStr param_1)
    {
        return !param_1.Equals(new TCPDefine.ChatServerInfoStr());
    }

    internal static string FUN_024e61d4(int param_1)
    {
        return param_1.ToString(NumberFormatInfo.CurrentInfo);
    }

    public static bool FUN_01a25264(CharacterObj param_1)
    {
        bool uVar1;
        CharacterObj auStack_f0;

        auStack_f0 = new();
        uVar1 = param_1.Equals(auStack_f0);
        return !uVar1;
    }

    internal static void FUN_01b270e0(ref JoinBattleCharacterStr param_1)
    {
        param_1.mNormalSkillLevelList = new();
        param_1.mChainSkillLevelList = new();
        param_1.mNexusBuffSkillDictionary = new();
        param_1.mEquipmentTableIDList = new();
        param_1.mEquipmentList = new();
        param_1.mAddSkillTableIDList = new();

        param_1.mNormalStat = BattlePawnStatStr.New();
        param_1.mEquipStat = BattlePawnStatStr.New();
        param_1.mSetStat = BattlePawnStatStr.New();
        param_1.mCostumeStat = BattlePawnStatStr.New();

        FUN_01a2538c(ref param_1.mCostumeInfo);
        return;
    }

    public static void FUN_01a2538c(ref EquipmentCostumeStr mCostumeInfo)
    {
        mCostumeInfo.mUID = 0;
        mCostumeInfo.mTableID = 0;
        mCostumeInfo.mOwnerCharUID = 0;
        mCostumeInfo.mVisibleType = ECOSTUME_VISIBLE_TYPE.MESH_AND_SHADER;
        return;
    }

    internal static int FUN_0160dca8(AnimatorStateInfo uStack_80)
    {
        return uStack_80.fullPathHash;
    }

    internal static void FUN_0161fc44(ref ParticleSystem.EmissionModule pStack_58, bool v)
    {
        pStack_58.enabled = v;
    }

    internal static void FUN_01a241ac(ref BattlePawnSkillStr param_1, int param_2, int param_3, ESKILL_NATURAL_TYPE param_4, int param_5, int param_6, EquipmentCostumeStr param_7)
    {
        int iVar2;
        TableManager pTVar3;
        string pSVar4;
        List<List<BattlePawnSpellStr>> pLVar5;
        List<SkillHitInfoStr> this_00;
        List<BattlePawnSpellStr> pLVar6;
        SkillHitInfoStr GVar7;
        int iVar8;
        int iVar9;
        SkillResourceTableStr GStack_358;
        EquipmentCostumeStr local_310;
        SkillTableLevelDataStr GStack_2e0;
        SkillTableStr GStack_258;
        BattlePawnSpellStr GStack_1f0;
        BattlePawnSpellStr GStack_1a0;
        SkillTableLevelDataStr auStack_150;
        SkillTableStr local_c8;

        local_c8 = new();
        auStack_150 = new();
        GStack_1a0 = new();
        GStack_1f0 = new();
        param_1 = new();
        pTVar3 = TableManager.Instance;
        GStack_258 = pTVar3.GetSkillTable(param_2);
        local_c8 = GStack_258;
        param_1.mTableID = param_2;
        param_1.mLevel = param_3;
        pTVar3 = TableManager.Instance;
        GStack_2e0 = pTVar3.GetSkillTableLevelData(param_2, param_3);
        auStack_150 = GStack_2e0;
        pTVar3 = TableManager.Instance;
        local_310 = param_7;
        iVar2 = Inlined.FUN_01b2897c(local_c8, local_310);
        if ((pTVar3) != (null))
        {
            GStack_358 = pTVar3.GetSkillResourceTable(iVar2);
            param_1.mIsPassive = (local_c8.mIsPassive) != (false);
            param_1.mTotalHitValue = local_c8.mTotalHitValue;
            param_1.mTermsEnum = local_c8.mTermsTypeEnum;
            param_1.mPowerHitRate = auStack_150.mPowerHitRate;
            param_1.mCoolTime_Origin = auStack_150.mCoolTime;
            iVar2 = 0;
            if ((local_c8.mIsFullCoolTime) != (false))
            {
                iVar2 = auStack_150.mCoolTime;
            }
            param_1.mCoolTime_Current = iVar2;
            param_1.mObjectBuffType = local_c8.mObjectBuffType;
            param_1.mIsFixedCoolTime = (local_c8.mIsFixedCoolTime) != (false);
            param_1.mWaitingCoolTime_Origin = auStack_150.mAdditionalCoolTime;
            param_1.mWaitingCoolTime_Current = auStack_150.mAdditionalCoolTime;
            param_1.mRangeTypeEnum = auStack_150.mRangeTypeEnum;
            param_1.mTargetTypeEnum = auStack_150.mTargetTypeEnum;
            param_1.mTargetCount = auStack_150.mTargetCount;
            param_1.mReachTypeEnum = GStack_358.mSkillReachTypeEnum;
            param_1.mTypeEnum = auStack_150.mSkillTypeEnum;
            param_1.mEquipmentTypeEnum = local_c8.mEquimentSkillType;
            param_1.mActiveRate_Origin = auStack_150.mActiveRate;
            param_1.mActiveRate_Current = auStack_150.mActiveRate;
            param_1.mAnimationTypeEnum = local_c8.mActiveSkillAnimStateTypeEnum;
            param_1.mNaturalTypeEnum = param_4;
            param_1.mPowerHitSkillReadyAnimStateTypeEnum = local_c8.mPowerHitSkillReadyAnimStateTypeEnum;
            param_1.mUseLimitCount = auStack_150.mUseLimitCount;
            param_1.mTimingTypeEnum = local_c8.mTimingTypeEnum;
            param_1.mUseAP = local_c8.mUseAP;
            param_1.mIsCharacterUseAgain = (local_c8.mIsCharacterUseAgain) != (false);
            param_1.mReActTermsTypeEnum = local_c8.mReActTermsTypeEnum;
            param_1.mReActRate = auStack_150.mReActRate;
            var local_380 = param_7;
            pSVar4 = Inlined.FUN_01b28a60(local_c8, local_380);
            param_1.mDamageApplyTypeEnum = GStack_358.mDamageApplyTypeEnum;
            param_1.mDamageApplyDelay = GStack_358.mDamageDelay;
            param_1.mFixDirectionTypeEnum = GStack_358.mFixDirectionTypeEnum;
            param_1.mIconNameStr = pSVar4;
            param_1.mNameStr = local_c8.mNameStr;
            param_1.mDescriptionStr = auStack_150.mDescriptionStr;
            param_1.mIsHideSkill = (local_c8.mIsHideSkill) != (false);
            param_1.mIsContinuePrepareWaitingCoolSkill = (local_c8.mIsContinuePrepareWaitingCoolSkill) != (false);
            param_1.mChainSkillType = local_c8.mChainSkillType;
            param_1.mAppliedCount = 0;
            param_1.mCoolTimeDownByReset = 0;
            param_1.mChainSkillActiveChapterTypeEnum = local_c8.mChainSkillActiveChapterTypeEnum;
            if ((((param_3) < (1)) || ((param_6) < (local_c8.mCharNeedGrade))) || ((local_c8.mCharNeedGrade) == (1)))
            {
                pLVar5 = new();
                param_1.mSpellList = pLVar5;
                iVar8 = 0;
                while (true)
                {
                    iVar2 = auStack_150.mHitInfoList.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        break;
                    }
                    pLVar6 = new();
                    iVar9 = 0;
                    while (true)
                    {
                        GVar7 = auStack_150.mHitInfoList[iVar8];
                        iVar2 = GVar7.mSpellTableIDList.Count;
                        if ((iVar2) <= (iVar9))
                        {
                            break;
                        }
                        GVar7 = auStack_150.mHitInfoList[iVar8];
                        iVar2 = GVar7.mSpellTableIDList[iVar9];
                        FUN_01a24854(ref GStack_1a0, iVar2, param_5);
                        GStack_1a0.mIsPassiveSkill = param_1.mIsPassive;
                        var GStack_258_bpsp = GStack_1a0;
                        var GStack_2e0_bpsp = GStack_258_bpsp;
                        pLVar6.Add(GStack_2e0_bpsp);
                        iVar9 = (iVar9) + (1);
                    }
                    param_1.mSpellList.Add(pLVar6);
                    iVar8 = (iVar8) + (1);
                }
            }
            else
            {
                pLVar5 = new();
                param_1.mSpellList = pLVar5;
                this_00 = Inlined.FUN_01b285f8(auStack_150);
                iVar8 = 0;
                while (true)
                {
                    iVar2 = this_00.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        break;
                    }
                    pLVar6 = new();
                    iVar9 = 0;
                    while (true)
                    {
                        GVar7 = this_00[iVar8];
                        iVar2 = GVar7.mSpellTableIDList.Count;
                        if ((iVar2) <= (iVar9))
                        {
                            break;
                        }
                        GVar7 = this_00[iVar8];
                        iVar2 = GVar7.mSpellTableIDList[iVar9];
                        FUN_01a24854(ref GStack_1f0, iVar2, param_5);
                        GStack_1f0.mIsPassiveSkill = param_1.mIsPassive;
                        var GStack_258_bpsp = GStack_1f0;
                        var GStack_2e0_bpsp = GStack_258_bpsp;
                        pLVar6.Add(GStack_2e0_bpsp);
                        iVar9 = (iVar9) + (1);
                    }
                    param_1.mSpellList.Add(pLVar6);
                    iVar8 = (iVar8) + (1);
                }
            }
        }
        return;
    }

    public static void FUN_01a24854(ref BattlePawnSpellStr param_1, int param_2, int param_3)
    {
        TableManager this_00;
        SpellTableStr local_78;

        param_1 = new();
        param_1.mActiveRate = new();
        param_1.mTableID = param_2;
        this_00 = TableManager.Instance;
        local_78 = this_00.GetSpellTable(param_2);
        param_1.mTermsValue = local_78.mTermsTypeValue;
        param_1.mIsCanResistanceBoss = local_78.mIsCanResistanceBoss;
        param_1.mIsCanResistanceGimmick = local_78.mIsCanResistanceGimmick;
        param_1.mIsPassiveSkill = false;
        param_1.mActiveRate = local_78.mActiveRate;
        param_1.mTypeEnum = local_78.mTypeEnum;
        param_1.mTargetGroupEnum = local_78.mTargetGroupEnum;
        param_1.mTargetEnum = local_78.mTargetTypeEnum;
        param_1.mTargetCount = local_78.mTargetCount;
        param_1.mCategory01Enum = local_78.mCategoryTypeEnum01;
        param_1.mCategory02Enum = local_78.mCategoryTypeEnum02;
        param_1.mFunctionEnum = local_78.mFunctionTypeEnum;
        param_1.mResistancePriority = local_78.mResistancePriority;
        param_1.mKeepTurn = local_78.mKeepTurn;
        param_1.mMaxOverlayCount = local_78.mMaxOverlayCount;
        param_1.mApplyLimitGroup = local_78.mApplyLimitGroup;
        param_1.mSourcePawnUID = param_3;
        param_1.mEquipmentSkillTypeEnum = local_78.mEquipmentSkillTypeEnum;
        param_1.mChangeValue01 = local_78.mChangeValue01;
        param_1.mChangeValue02 = local_78.mChangeValue02;
        param_1.mCheckSpellValue = local_78.mCheckSpellValue;
        param_1.mTextShowTypeEnum_WhenApplySpell = local_78.mTextShowTypeEnum_WhenApplySpell;
        param_1.mTextShowTypeEnum_WhenDamageState = local_78.mTextShowTypeEnum_WhenDamageState;
        param_1.mTermsEnum = local_78.mTermsTypeEnum;
        param_1.mIsCanResistance = local_78.mIsCanResistance;
        param_1.mIsOverlapApply = local_78.mIsOverlapApply;
        return;
    }

    public static int FUN_01a25488(CharacterTableStr param_1, EquipmentCostumeStr param_2)
    {
        TableManager this_00;
        EquipmentCostumeTableStr GStack_80;

        if (((param_2.mTableID) < (1)) || ((param_2.mVisibleType) == (0)))
        {
            GStack_80.mCharRsc = param_1._mResourceTableID_k__BackingField;
        }
        else
        {
            this_00 = TableManager.Instance;
            GStack_80 = this_00.GetEquipmentCostumeTable(param_2.mTableID);
        }
        return GStack_80.mCharRsc;
    }

    public static int FUN_01a258dc(CharacterTableStr param_1)
    {
        int iVar1;
        int iVar2;
        int index;
        SkillInfoInCharacterTableStr GVar3;

        index = 0;
        iVar2 = 0;
        while (true)
        {
            iVar1 = param_1.mSkillInfoList.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            GVar3 = param_1.mSkillInfoList[index];
            if (GVar3.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
            {
                iVar2 = (iVar2) + (1);
            }
            index = (index) + (1);
        }
        return iVar2;
    }

    public static int FUN_01a25aac(CharacterTableStr param_1)
    {
        int iVar1;
        iVar1 = param_1.mSkillInfoList.Count;
        return iVar1;
    }

    public static SkillInfoInCharacterTableStr FUN_01a25b0c(CharacterTableStr param_1, int param_2)
    {
        SkillInfoInCharacterTableStr GVar1;

        GVar1 = param_1.mSkillInfoList[param_2];
        return GVar1;
    }

    public static int FUN_01a25ba4(CharacterTableStr param_1)
    {
        int iVar1;
        iVar1 = param_1.mNexusSkillInfoList.Count;
        return iVar1;
    }

    public static SkillInfoInCharacterTableStr FUN_01a25c04(CharacterTableStr param_1, int param_2)
    {
        SkillInfoInCharacterTableStr GVar1;
        GVar1 = param_1.mNexusSkillInfoList[param_2];
        return GVar1;
    }

    public static bool FUN_01a25c7c(EquipmentCostumeStr param_1)
    {
        if (((0) < (param_1.mTableID)) && ((param_1.mVisibleType) != ECOSTUME_VISIBLE_TYPE.NONE))
        {
            return true;
        }
        return false;
    }

    public static bool FUN_01a26c1c(EquipmentCostumeStr param_1)
    {
        if (((0) < (param_1.mTableID)) && ((param_1.mVisibleType) == ECOSTUME_VISIBLE_TYPE.MESH_AND_SHADER))
        {
            return true;
        }
        return false;
    }

    public static bool FUN_01a26c44(EquipmentCostumeStr param_1)
    {
        return (0) < (param_1.mTableID);
    }

    public static void FUN_01b271f0(ref CharRscTableStr param_1, JoinBattleCharacterStr param_2)
    {
        TableManager this_00;
        EquipmentCostumeStr local_1e0;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        GStack_f8 = new();
        this_00 = TableManager.Instance;
        GStack_1b0 = this_00.GetCharacterTable(param_2.mCharacterTableID);
        GStack_f8 = GStack_1b0;
        local_1e0 = param_2.mCostumeInfo;
        FUN_01a25648(ref param_1, GStack_f8, local_1e0);
        return;
    }

    public static void FUN_01a25648(ref CharRscTableStr param_1, CharacterTableStr param_2, EquipmentCostumeStr param_3)
    {
        int BNIBFABJFMI;
        TableManager this_00;
        EquipmentCostumeStr local_60;

        local_60 = param_3;
        BNIBFABJFMI = FUN_01a25488(param_2, local_60);
        this_00 = TableManager.Instance;
        param_1 = this_00.GetCharResourceTable(BNIBFABJFMI);
        return;
    }

    public static int FUN_01b27328(NexusObj param_1)
    {
        return (param_1.mAttack_level) + (param_1.mCritical_damage_rate_level) + (param_1.mCritical_rate_level) + (param_1.mDefense_level) + (param_1.mHp_level) + (param_1.mSpell_resistance_rate_level) + -6;
    }

    public static bool FUN_01b27a88(PlacementTableStr param_1)
    {
        return (param_1.mTableID) != (0);
    }

    public static List<SkillHitInfoStr> FUN_01b285f8(SkillTableLevelDataStr param_1)
    {
        int iVar1;
        List<SkillHitInfoStr> this_01;
        SkillHitInfoStr item;
        SkillHitInfoStr GVar2;
        List<int> pLVar3;
        int index;
        int iVar4;
        List<SkillHitInfoStr> this_00;

        this_01 = new();
        item = new();
        index = 0;
        do
        {
            iVar1 = param_1.mHitInfoList.Count;
            if ((iVar1) <= (index))
            {
                return this_01;
            }
            item.mSpellTableIDList = new();
            iVar4 = 0;
            while (true)
            {
                GVar2 = param_1.mHitInfoList[index];
                iVar1 = GVar2.mSpellTableIDList.Count;
                this_00 = param_1.mHitInfoList;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                GVar2 = this_00[index];
                iVar1 = GVar2.mSpellTableIDList[iVar4];
                item.mSpellTableIDList.Add((iVar1) + (1000));
                iVar4 = (iVar4) + (1);
            }
            iVar1 = this_00.Count;
            if ((index) == (iVar1 - 1))
            {
                pLVar3 = param_1.mHitInfo_EvoAddSpell.mSpellTableIDList;
                if (pLVar3 != null)
                {
                    iVar1 = pLVar3.Count;
                    if (0 < iVar1)
                    {
                        iVar4 = 0;
                        while (true)
                        {
                            pLVar3 = param_1.mHitInfo_EvoAddSpell.mSpellTableIDList;
                            iVar1 = pLVar3.Count;
                            if ((iVar1) <= (iVar4))
                            {
                                break;
                            }
                            pLVar3 = param_1.mHitInfo_EvoAddSpell.mSpellTableIDList;
                            iVar1 = pLVar3[iVar4];
                            item.mSpellTableIDList.Add(iVar1);
                            iVar4 = (iVar4) + (1);
                        }
                    }
                }
            }
            this_01.Add(item);
            index = (index) + (1);
        } while (true);
    }

    public static int FUN_01b2897c(SkillTableStr param_1, EquipmentCostumeStr param_2)
    {
        int iVar1;
        bool uVar2;
        TableManager this_00;
        EquipmentCostumeSkillRscTableStr.RscData lVar3;
        int piVar4;
        EquipmentCostumeSkillRscTableStr local_40;

        uVar2 = FUN_01a25c7c(param_2);
        if (uVar2)
        {
            iVar1 = param_1.mTableID;
            this_00 = TableManager.Instance;
            local_40 = this_00.GetEquipmentCostumeSkillRsc(param_2.mTableID);
            lVar3 = FUN_01a26b18(local_40, iVar1);
            if ((lVar3) != null)
            {
                piVar4 = lVar3.mSkillRscID;
                return piVar4;
            }
        }
        piVar4 = param_1._mResourceTableID_k__BackingField;
        return piVar4;
    }

    public static EquipmentCostumeSkillRscTableStr.RscData FUN_01a26b18(EquipmentCostumeSkillRscTableStr param_1, int param_2)
    {
        int iVar1;
        EquipmentCostumeSkillRscTableStr.RscData pDVar3;
        EquipmentCostumeSkillRscTableStr.RscData pDVar2;
        int index;
        List<EquipmentCostumeSkillRscTableStr.RscData> this_00;

        this_00 = param_1.mDataList;
        if ((this_00) == (null))
        {
            return null;
        }
        else
        {
            index = 0;
            while (true)
            {
                iVar1 = this_00.Count;
                if ((iVar1) <= (index))
                {
                    return null;
                }
                pDVar3 = param_1.mDataList[index];
                if ((pDVar3.mSkillID) == (param_2))
                {
                    break;
                }
                this_00 = param_1.mDataList;
                index = (index) + (1);
            }
            pDVar2 = param_1.mDataList[index];
        }
        return pDVar2;
    }

    public static string FUN_01b28a60(SkillTableStr param_1, EquipmentCostumeStr param_2)
    {
        int iVar1;
        bool uVar2;
        TableManager this_00;
        EquipmentCostumeSkillRscTableStr.RscData lVar3;
        string ppSVar4;
        EquipmentCostumeSkillRscTableStr local_40;

        uVar2 = FUN_01a25c7c(param_2);
        if (uVar2)
        {
            iVar1 = param_1.mTableID;
            this_00 = TableManager.Instance;
            local_40 = this_00.GetEquipmentCostumeSkillRsc(param_2.mTableID);
            lVar3 = FUN_01a26b18(local_40, iVar1);
            if ((lVar3) != null)
            {
                ppSVar4 = lVar3.mSkillIcon;
                return ppSVar4;
            }
        }
        ppSVar4 = param_1._mIconSprite_k__BackingField;
        return ppSVar4;
    }

    internal static void FUN_01df8d68(ref BattlePawn.Attack_EachHitStr param_1)
    {
        param_1.mIsDamageHit = false;
        param_1.mIsCriticalDamageHit = false;
        param_1.mTargetDead = false;
        param_1.mTargetUIDList.Clear();
        param_1.mEquipmentSkillTypeList.Clear();
        param_1.mCurrentHitSpellTargetUIDListForChangeAction.Clear();
        param_1.mTotalDamageDictionary.Clear();
        param_1.mAddSpellTableTypeList.Clear();
        return;
    }

    internal static void FUN_01df8e60(ref BattlePawn.Attack_EachTurnStr param_1)
    {
        param_1.mDamagedTargetUIDList.Clear();
        param_1.mCoopJoinTargetUIDList.Clear();
        param_1.mDieTargetUIDList.Clear();
        param_1.mIsForceMove = false;
        param_1.mIsDoingAttack = false;
        param_1.mIsDoingDelayDamage = false;
        param_1.mAverageHpRate = 0;
        param_1.mFireProjectileList.Clear();
        param_1.mIsActivePowerHit = false;
        param_1.mIsUseDamageSkill = false;
        param_1.mIsHide = false;
        param_1.mTotalDamage = 0;
        param_1.mTotalDamageInOneSkill = 0;
        return;
    }

    public static void FUN_01a25f10(ref DamageStr param_1)
    {
        Dictionary<int, int> this_00;
        Vector2 local_28;

        param_1.mSourcePawnUID = 0;
        param_1.mDamageValue = 0;
        param_1.mIsCritical = false;
        param_1.mSpellTableID = 0;
        param_1.mIsDestroyShield = false;
        param_1.mIsCoopAttack = false;
        param_1.mIsRealCoopAttack = false;
        param_1.mIgnoreDamageEffect = false;
        param_1.mIsReflectDamage = false;
        param_1.mIsShareDamage = false;
        param_1.mIsPassiveSkill = false;
        param_1.mHitIndex = -(1);
        param_1.mSkillPawnUID = -(1);
        param_1.mSkillIndex = -(1);
        param_1.mSpellTypeEnum = 0;
        param_1.mSpellCategoryType02Enum = 0;
        local_28 = new(-1, -1);
        this_00 = param_1.mShowSpellTextDictionary;
        param_1.mTile.x = local_28.x;
        param_1.mTile.y = local_28.y;
        if ((this_00) != (null))
        {
            this_00.Clear();
        }
        return;
    }

    public static void FUN_01df8f40(ref BattlePawn.Damage_EachHitStr param_1)
    {
        param_1.mIsDamaged = false;
        param_1.mIsCriticalDamaged = false;
        param_1.mIsReflectDamaged = false;
        param_1.mAppliedSpellList.Clear();
        param_1.mIsFinalDamage = false;
        param_1.mIsFreeze = false;
        param_1.mIsStun = false;
        param_1.mIsStone = false;
        param_1.mAddSpellTypeList.Clear();
        param_1.mBloodSuckValue = 0;
        param_1.mDamageValue = 0;
        param_1.mAttackerPawnUID = 0;
        param_1.mDamageSkillAttackerUID = 0;
        param_1.mShareDamageValue = 0;
        return;
    }

    public static void FUN_01df8fe4(ref BattlePawn.Damage_EachTurnStr param_1)
    {
        param_1.mIsDamaged = false;
        param_1.mIsCriticalDamaged = false;
        param_1.mFreezeCount = 0;
        param_1.mStunCount = 0;
        param_1.mStoneCount = 0;
        param_1.mIsDie = false;
        param_1.mDamageSkillAttackerUID = 0;
        param_1.mIsKeepDamage = false;
        param_1.mIsBombDamage = false;
        param_1.mIsDamageAction = false;
        param_1.mIsForceMove = false;
        return;
    }

    public static void FUN_01a249d4(ref BattlePawnSkillStr param_1)
    {
        param_1.mAppliedCount = 0;
        param_1.mCoolTimeDownByReset = 0;
        return;
    }

    internal static void FUN_018ca23c(ref DungeonRankMissionManager.OneTurnSaveInfoStr param_1)
    {
        param_1.mDieMyPartyMemberUIDList.Clear();
        param_1.mKillEnemyGimmickCount = 0;
        param_1.mKillEnemyCharacterAndBossCount = 0;
        param_1.mKillEnemyCharacterCount = 0;
        param_1.mUsedSkillCount = 0;
        param_1.mIsDoneUseAllAP = false;
        param_1.mDamagedCoopAttackCount = 0;
        param_1.mIsKillEnemyByCoopAttack = false;
    }

    internal static void FUN_01b28c18(float x, float y, ref UPVector2 local_28)
    {
        local_28.x = x;
        local_28.y = y;
    }

    internal static bool CompareFloat(float param_1, float param_2)
    {
        if (param_1 == param_2) return true;
        if (float.IsNaN(param_1) || param_1 == 0)
        {
            return float.IsNaN(param_2) || param_2 == 0;
        }
        return false;
    }

    internal static int FUN_012083ac(float param_1)
    {
        if (param_1 == 0.0) return 0;
        return (int)param_1;
    }

    public static int FUN_01a25f04(DamageStr param_1)
    {
        return (param_1.mBossShieldDamageValue) + (param_1.mDamageValue);
    }

    public static Vector3 FUN_031e9e08(Vector3 param_1)
    {
        Vector3 VVar1;
        VVar1 = param_1;
        VVar1 = Vector3.Normalize(VVar1);
        return VVar1;
    }

    internal static string FUN_01242e4c(char auStack_44)
    {
        return new(auStack_44, 1);
    }

    internal static bool FUN_031e904c(Vector2 param_1, Vector2 param_2)
    {
        if (CompareFloat(param_1.x, param_2.x))
        {
            return CompareFloat(param_1.y, param_2.y);
        }
        return false;
    }

    internal static float FUN_031e90b0(Vector2 param_1)
    {
        return param_1.x * param_1.x + param_1.y * param_1.y;
    }

    internal static Collider FUN_0161ee04(RaycastHit lastHit)
    {
        return lastHit.collider;
    }

    public static int FUN_01a249cc(BattlePawnSkillStr param_1)
    {
        return param_1.mCoolTime_Origin;
    }

    public static bool FUN_01a249dc(BattlePawnSkillStr param_1)
    {
        int iVar1;
        List<BattlePawnSpellStr> pLVar2;
        int index;
        int index_00;
        BattlePawnSpellStr GStack_a0;

        if ((0) < (param_1.mTotalHitValue))
        {
            index = 0;
            do
            {
                index_00 = 0;
                while (true)
                {
                    pLVar2 = param_1.mSpellList[index];
                    iVar1 = pLVar2.Count;
                    if ((iVar1) <= (index_00))
                    {
                        break;
                    }
                    pLVar2 = param_1.mSpellList[index];
                    GStack_a0 = pLVar2[index_00];
                    index_00 = (index_00) + (1);
                    if ((GStack_a0.mTypeEnum) == ESPELL_TYPE.TELEPORT)
                    {
                        return true;
                    }
                }
                index = (index) + (1);
            } while ((index) < (param_1.mTotalHitValue));
        }
        return false;
    }

    public static void FUN_01a2743c(ref IntRect param_1, int param_2, int param_3, int param_4, int param_5)
    {
        param_1.mMinX = param_2;
        param_1.mMinY = param_3;
        param_1.mMaxX = param_4;
        param_1.mMaxY = param_5;
        return;
    }

    public static string FUN_024e6208(int param_1, string param_2)
    {
        int value;
        NumberFormatInfo info;

        value = param_1;
        info = NumberFormatInfo.CurrentInfo;

        return value.ToString(param_2, info);
    }

    public static float FUN_0160dcb8(AnimatorStateInfo param_1)
    {
        return param_1.length;
    }

    public static void FUN_026676e8(float param_1, float param_2, float param_3, float param_4, ref Rect param_5)
    {
        param_5.xMin = param_1;
        param_5.yMin = param_2;
        param_5.width = param_3;
        param_5.height = param_4;
        return;
    }

    internal static void FUN_024103b8(ref SpellResourceTableStr? param_1, SpellResourceTableStr param_2)
    {
        param_1 = param_2;
    }

    public static bool FUN_0160dc58(AnimatorStateInfo param_1, string param_2)
    {
        return param_1.IsName(param_2);
    }

    public static float FUN_0160dcb0(AnimatorStateInfo param_1)
    {
        return param_1.normalizedTime;
    }

    internal static Vector3 FUN_01526914(Bounds param_1)
    {
        return param_1.extents * 2.0f;
    }

    public static void FUN_01a24074(ref AppliedSpellStr param_1, AppliedSpellStr param_2)
    {
        AppliedSpellStr auStack_558;
        AppliedSpellStr auStack_3a0;
        AppliedSpellStr auStack_1e8;

        param_1.mUID = param_2.mUID;
        param_1.mKeepTurn_Current = param_2.mKeepTurn_Current;
        param_1.mKeepTurn_Origin = param_2.mKeepTurn_Origin;
        param_1.mSourcePawnUID = param_2.mSourcePawnUID;
        param_1.mSourcePawnList = param_2.mSourcePawnList;
        param_1.mValue = param_2.mValue;
        auStack_1e8 = param_2;
        param_1.mSpellInfo = auStack_1e8.mSpellInfo;
        auStack_3a0 = param_2;
        param_1.mResourceTable = auStack_3a0.mResourceTable;
        auStack_558 = param_2;
        param_1.mStat_Delta = auStack_558.mStat_Delta;
        param_1.mIsFinalHit = (param_2.mIsFinalHit) != (false);
        param_1.mIsPassiveSkill = (param_2.mIsPassiveSkill) != (false);
        param_1.mIsCoopAttack = (param_2.mIsCoopAttack) != (false);
        param_1.mKeepEffect = param_2.mKeepEffect;
        param_1.mDamageEffect = param_2.mDamageEffect;
        param_1.mActiveSkillPawnUID = param_2.mActiveSkillPawnUID;
        param_1.mActiveSkillIndex = param_2.mActiveSkillIndex;
        param_1.mActiveSkillHitIndex = param_2.mActiveSkillHitIndex;
        param_1.mActiveSkillID = param_2.mActiveSkillID;
        param_1.mOverlapValue01 = param_2.mOverlapValue01;
        param_1.mSkillTargetCount = param_2.mSkillTargetCount;
        return;
    }

    public static bool FUN_01712008(List<int> param_1, float param_2, float param_3)
    {
        int iVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn pBVar3;
        int index;
        float f;
        float f_00;

        index = 0;
        while (true)
        {
            iVar2 = param_1.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            this_00 = BattlePartyManager.Instance;
            iVar2 = param_1[index];
            pBVar3 = this_00.GetPawnByUID(iVar2, false);
            if ((pBVar3) == (null))
            {
                break;
            }
            if ((pBVar3.CNAHPPGCNJK) == ECHARACTER_TYPE.GIMMICK_TOWER)
            {
                f_00 = pBVar3.LGJNABFPJOO.x;
                f = pBVar3.LGJNABFPJOO.y;
                iVar2 = Mathf.FloorToInt(f_00);
                iVar1 = Mathf.FloorToInt(param_2);
                iVar2 = Mathf.Abs((iVar2) - (iVar1));
                if ((iVar2) < (2))
                {
                    iVar2 = Mathf.FloorToInt(f);
                    iVar1 = Mathf.FloorToInt(param_3);
                    iVar2 = Mathf.Abs((iVar2) - (iVar1));
                    if ((iVar2) < (2))
                    {
                        return true;
                    }
                }
            }
            index = (index) + (1);
        }
        return false;
    }

    internal static bool FUN_026629dc(Plane param_1, Ray param_2, out float param_3)
    {
        Vector3 lhs;
        Vector3 rhs;
        bool bVar1;
        float fVar2;
        float fVar3;
        float fVar4;

        lhs = param_2.direction;
        rhs = param_1.normal;
        fVar2 = Vector3.Dot(lhs, rhs);
        fVar3 = Vector3.Dot(param_2.origin, param_1.normal);
        fVar4 = param_1.distance;
        bVar1 = Mathf.Approximately(fVar2, 0.0f);
        if (bVar1)
        {
            bVar1 = false;
            param_3 = 0.0f;
        }
        else
        {
            fVar2 = ((-(fVar3)) - (fVar4)) / (fVar2);
            bVar1 = (0.0) < (fVar2);
            param_3 = fVar2;
        }
        return bVar1;
    }

    internal static Vector3 FUN_026674bc(float param_1, Ray param_2)
    {
        Vector3 a;
        Vector3 VVar1;

        a = param_2.origin;
        VVar1 = param_2.direction;
        VVar1 = VVar1 * param_1;
        VVar1 = a + VVar1;
        return VVar1;
    }

    internal static bool FUN_01b28c08(StoryTableStr.Narrator param_1)
    {
        return param_1.mState != Story.Enum.NarratorState.None;
    }

    internal static Rigidbody FUN_0161efd8(RaycastHit param_1)
    {
        var x = FUN_0161ee04(param_1);
        if (x != null)
        {
            var auVar3 = FUN_0161ee04(param_1);
            return auVar3.attachedRigidbody;
        }
        return null;
    }

    internal static Transform FUN_0161eed4(RaycastHit param_1)
    {
        var pOVar2 = FUN_0161efd8(param_1);
        if (pOVar2 != null)
        {
            return pOVar2.transform;
        }
        else
        {
            var pOVar3 = FUN_0161ee04(param_1);
            if (pOVar3 == null) return null;
            pOVar3 = FUN_0161ee04(param_1);
            if (pOVar3 != null) return pOVar3.transform;
        }
        return null;
    }

    internal static Vector3 FUN_0161eeb4(RaycastHit param_1)
    {
        return param_1.point;
    }

    internal static object FUN_031e8cf0(Vector2 param_1)
    {
        var args = new object[2];
        args[0] = param_1.x;
        args[1] = param_1.y;
        return string.Format("({0:F1}, {1:F1})", args);
    }

    internal static bool FUN_012082a4(float x, float y)
    {
        if (x == y)
        {
            return true;
        }
        if (float.IsNaN(x))
        {
            return float.IsNaN(y);
        }
        return false;
    }

    internal static void FUN_01a261bc(ref DungeonClearMissionTableStr param_1, int param_2, Dictionary<int, List<InnerDungeonClearMissionTableStr>> param_3)
    {
        int key;
        int iVar3;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_01;
        bool uVar4;
        List<InnerDungeonClearMissionTableStr> this_00;
        List<InnerDungeonClearMissionTableStr> pLVar5;
        int index;
        InnerDungeonClearMissionTableStr GStack_130;
        InnerDungeonClearMissionTableStr GStack_110;
        InnerDungeonClearMissionTableStr local_f0;

        param_1.mTableID = param_2;
        this_01 = new();
        param_1.mClearMissionInfoByRoundDictionary = this_01;
        var local_a8 = param_3.GetEnumerator();
        uVar4 = local_a8.MoveNext();
        if (uVar4)
        {
            do
            {
                var auVar6 = local_a8.Current;
                var local_b8 = auVar6;
                key = local_b8.Key;
                this_00 = new();
                index = 0;
                while (true)
                {
                    auVar6 = local_a8.Current;
                    local_b8 = auVar6;
                    pLVar5 = local_b8.Value;
                    iVar3 = pLVar5.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    auVar6 = local_a8.Current;
                    local_b8 = auVar6;
                    pLVar5 = local_b8.Value;
                    local_f0 = pLVar5[index];
                    var uVar2 = local_f0.mClearMissionTypeEnum;
                    auVar6 = local_a8.Current;
                    local_b8 = auVar6;
                    pLVar5 = local_b8.Value;
                    GStack_110 = pLVar5[index];
                    var uVar1 = GStack_110.mDefeatMissionTypeEnum;
                    auVar6 = local_a8.Current;
                    local_b8 = auVar6;
                    pLVar5 = local_b8.Value;
                    GStack_130 = pLVar5[index];

                    this_00.Add(new()
                    {
                        mClearMissionTypeEnum = uVar2,
                        mDefeatMissionTypeEnum = uVar1,
                        mDescriptionStr = GStack_130.mDescriptionStr,
                        mIsClear = false
                    });
                    index = (index) + (1);
                }
                param_1.mClearMissionInfoByRoundDictionary.Add(key, this_00);
                uVar4 = local_a8.MoveNext();
            } while (uVar4);
        }
        return;
    }

    internal static void FUN_01a1a148(BattlePartyManager unaff_x19, List<int> param_1)
    {
        var index = 0;
        while(true)
        {
            var iVar1 = param_1.Count;
            if (iVar1 <= index)
            {
                return;
            }
            iVar1 = param_1[index];
            var this_00 = unaff_x19.LAIMNCMCEOJ;
            var this_01 = this_00[iVar1];
            this_01.SetEnableCheckIdle(true);
            index = index + 1;
        }
    }

    internal static void FUN_020f2cdc(BattleRule unaff_x19)
    {
        BattleRule.EBATTLE_RULE_STATE BJEPGOLHPMH;

        var this_xx = BattlePartyManager.Instance;
        var iVar2 = unaff_x19.ECHLHPKPELI.GetCurrentTurnPartyUID();
        var this_00 = this_xx.GetPartyByUID(iVar2);
        iVar2 = this_00.GetMemberCount(false, false);

        if (0 < iVar2)
        {
            var iVar3 = 0;
            do
            {
                var this_01 = this_00.GetMemberByIndex(iVar3, false, false);
                var bVar1 = this_01.IsCanUsePassiveSkill_TurnEnd1();
                if (bVar1)
                {
                    var this_02 = unaff_x19.FLCJADDDCIE;
                    var item = this_01.GetUID();
                    this_02.Add(item);
                }
                iVar3 = iVar3 + 1;
            } while (iVar2 != iVar3);
        }

        iVar2 = unaff_x19.FLCJADDDCIE.Count;
        if (0 < iVar2)
        {
            var iVar3 = unaff_x19.FLCJADDDCIE.Count;
            if (iVar3 < iVar2)
            {
                iVar2 = unaff_x19.FLCJADDDCIE[unaff_x19.PELCFJHFEDC];
                unaff_x19.FDMIJBFFOMO = iVar2;
                unaff_x19.PELCFJHFEDC += 1;
                unaff_x19.IEDLEDCBPCA = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd1;
                if (0.0f < unaff_x19.LKMMLKABHEH)
                {
                    iVar2 = 0x14;
                    unaff_x19.MHGKEHIOKCN = (BattleRule.EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.SetInfo_SkillReAct;
                unaff_x19.SetState(BJEPGOLHPMH);
                return;
            }
        }
        if (0.0 < unaff_x19.LKMMLKABHEH)
        {
            iVar2 = 0x14;
            unaff_x19.MHGKEHIOKCN = (BattleRule.EBATTLE_RULE_STATE)iVar2;
            return;
        }
        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd2;
        unaff_x19.SetState(BJEPGOLHPMH);
        return;
    }

    internal static DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE FUN_018d4868(DungeonClearMissionManager dungeonClearMissionManager)
    {
        var pBVar5 = BattlePartyManager.Instance;
        var iVar1 = pBVar5.GetEnemyFriendPartyCount();
        if (0 < iVar1)
        {
            var iVar10 = 0;
            var iVar8 = 0;
            do
            {
                var pBVar6 = pBVar5.GetEnemyFriendPartyByIndex(iVar8);
                var iVar2 = pBVar6.GetMemberCount(true, true);
                if (0 < iVar2)
                {
                    var iVar9 = 0;
                    do
                    {
                        var pBVar7 = pBVar6.GetMemberByIndex(iVar9, true, true);
                        var GVar3 = pBVar7.GetCharacterTypeEnum();
                        if (GVar3 == ECHARACTER_TYPE.GIMMICK_TOWER)
                        {
                            var iVar4 = pBVar7.GetPlacementTableID();
                            if (0 < iVar4)
                            {
                                iVar10 = iVar10 + 1;
                            }
                        }
                        iVar9 += 1;
                    } while (iVar2 != iVar9);
                }
                iVar8 += 1;
            } while (iVar8 != iVar1);
            if (0 < iVar1)
            {
                var iVar9 = 0;
                var iVar8_1 = 0;
                do
                {
                    var pBVar6 = pBVar5.GetEnemyFriendPartyByIndex(iVar8_1);
                    var iVar2 = pBVar6.GetDeadMemberCount(true);
                    if (0 < iVar2)
                    {
                        var IDMNGAEOCBB = 0;
                        do
                        {
                            var pBVar7 = pBVar6.GetDeadMemberByIndex(IDMNGAEOCBB, true);
                            var GVar3 = pBVar7.GetCharacterTypeEnum();
                            if (GVar3 == ECHARACTER_TYPE.GIMMICK_TOWER)
                            {
                                var iVar4 = pBVar7.GetPlacementTableID();
                                if (0 < iVar4)
                                {
                                    iVar9 += 1;
                                }
                            }
                            IDMNGAEOCBB += 1;
                        } while (iVar2 != IDMNGAEOCBB);
                    }
                    iVar8_1 += 1;
                    if (iVar8_1 == iVar1)
                    {
                        return iVar10 <= iVar9 ? DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS : DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.NONE;
                    }
                } while (true);
            }
        }
        return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.NONE;
    }

    internal static void FUN_020f2cd4(List<BattlePawn> param_1)
    {
        var index = 0;
        while (true)
        {
            var iVar1 = param_1.Count;
            if (iVar1 <= index) return;
            var this_00 = param_1[index];
            this_00.ActivatePassiveSkill_PreMissionCheck_2();
            index += 1;
        }
    }

    internal static void FUN_01b87490(UI_Battle_Portrait_SkillGroup unaff_x19, Transform param_1)
    {
        var pCVar1 = param_1.GetComponent<UIGrid>();
        unaff_x19.KNLGJKILICE = pCVar1;
        var iStack0c = 0;
        while(true)
        {
            var pTVar1 = unaff_x19.transform;
            var pSVar2 = Inlined.FUN_024e61d4(iStack0c);
            pSVar2 = string.Concat("Skill", pSVar2);
            pTVar1 = pTVar1.Find(pSVar2);
            var this_01 = pTVar1.gameObject;
            this_01.SetActive(false);
            var this_00 = new UI_Battle_Portrait_SkillGroup.SlotInfo();
            this_00.Init(pTVar1);
            unaff_x19.ADDKAAINAKP.Add(this_00);
            iStack0c += 1;
            if (2 < iStack0c)
            {
                unaff_x19.IPDDFLPKDJB = 0;
                return;
            }
        }
    }

    internal static bool FUN_0160dcc0(AnimatorStateInfo local_a0)
    {
        return local_a0.loop;
    }

    internal static void FUN_01c238e4(ref ToMove.ActionPack param_1, Goto.Type param_2, int param_3, int param_4)
    {
        param_1.mType = param_2;
        param_1.mValue1 = param_3;
        param_1.mValue2 = param_4;
    }

    public static bool FUN_01b27aa8(QuestAchievementObj param_1)
    {
        if (((0) < (param_1.mID)) && (((param_1.mReward_ID) != (0)) || ((param_1.mCondition_Value) < (param_1.mGoalValue))))
        {
            return (param_1.mReward_ID) == (0);
        }
        return false;
    }

    public static bool FUN_01b27b14(QuestAchievementObj param_1)
    {
        if ((0) < (param_1.mID))
        {
            return (param_1.mReward_ID) != (0);
        }
        return false;
    }

    public static void FUN_01f91214(int param_1, ref UI_Result_Sub_Reward.Reward param_2, RewardItemObj.Item param_3, GoodsStr param_4)
    {
        var pTVar1 = TableManager.Instance;
        var pPVar2 = UserInfo.Instance;
        var param_13 = pPVar2.mEventGoodsType;
        var mNameDesStr = string.Format("event_item_{0:D2}", param_13);
        var mDescriptionStr = string.Format("event_item_description_{0:D2}", param_13);
        var mResourceID = param_1;
        var stack20 = pTVar1.GetCommonRscInfo(param_1);
        var LNENGBAHBKI = stack20.mRsc1_Sprite;
        var LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(stack20.mRsc1);
        param_2.mSpItem.atlas = LNENGBAHBKI_00;
        param_2.mSpItem.spriteName = LNENGBAHBKI;
        var param_11 = param_3.mItemObj.mCount;
        var this_00 = param_2.mLbNum;
        var pSVar3 = UtilityClass.StrFormat("x{0}", param_11);
        this_00.text = pSVar3;
        UtilityClass.SetActiveSafe(param_2.mSpItem.transform.parent.gameObject, true);
        EventDelegate.Set(param_2.mEtItem.onClick, () =>
        {
            UIManager this_00;
            UI_Common_MaterialTooltip this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
            var goods = param_4;
            goods.mDescriptionStr = TableManager.Instance.GetDescription(mDescriptionStr);
            goods.mNameDesStr = TableManager.Instance.GetDescription(mNameDesStr);
            goods.mResourceID = mResourceID;
            this_01.SetData_1(goods);
            return;
        });
    }

    public static void FUN_01fa4b2c(EGAME_GOODS_TYPE param_1, ref UI_Result_Sub_Reward.Reward param_2, RewardItemObj.Item param_3)
    {
        var pTVar1 = TableManager.Instance;
        var goodsTable = pTVar1.GetGoodsTable(param_1);
        var stack20 = pTVar1.GetCommonRscInfo(goodsTable.mResourceID);
        var LNENGBAHBKI = stack20.mRsc1_Sprite;
        var LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(stack20.mRsc1);
        param_2.mSpItem.atlas = LNENGBAHBKI_00;
        param_2.mSpItem.spriteName = LNENGBAHBKI;
        var param_11 = param_3.mItemObj.mCount;
        var this_00 = param_2.mLbNum;
        var pSVar3 = UtilityClass.StrFormat("x{0}", param_11);
        this_00.text = pSVar3;
        UtilityClass.SetActiveSafe(param_2.mSpItem.transform.parent.gameObject, true);
        EventDelegate.Set(param_2.mEtItem.onPress, () =>
        {
            UIManager this_00;
            UI_Common_MaterialTooltip this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
            this_01.SetData_1(goodsTable);
            return;
        });
    }

    internal static string FUN_0120842c(float param_1, string param_2)
    {
        return param_1.ToString(param_2, NumberFormatInfo.CurrentInfo);
    }

    internal static void FUN_013a39e8(ref DateTime param_1, int param_2, int param_3, int param_4)
    {
        param_1 = new(param_2, param_3, param_4);
    }

    internal static int FUN_013a57f8(DateTime param_1)
    {
        return param_1.Day;
    }

    internal static string FUN_01241c68(byte param_1)
    {
        return param_1.ToString(string.Empty, NumberFormatInfo.CurrentInfo);
    }

    internal static bool FUN_01b27ce8(QuestMainStr auStack_a0)
    {
        return !auStack_a0.Equals(new QuestMainStr());
    }

    internal static string FUN_01b28974(SkillTableStr param_1)
    {
        return param_1.mNameStr;
    }

    internal static bool FUN_01b28bbc(StoryRscTableStr param_1)
    {
        return param_1.mAwakenIDs != null && param_1.mAwakenIDs.Length > 0 && param_1.mAwakenIDs[0] != 0;
    }

    internal static bool FUN_01b27ae4(QuestAchievementObj param_1)
    {
        if (0 < param_1.mID && param_1.mReward_ID == 0)
        {
            return param_1.mGoalValue <= param_1.mCondition_Value;
        }
        return false;
    }

    public static void FUN_01c7cbe0(Transform param_1, UI_Refinery_Dismantle_Result param_2)
    {
        int NFCBLLCLGHM;
        UIButton pUVar1;
        Transform pTVar2;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;

        pUVar1 = param_1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, param_2.ClickOk);
        pTVar2 = pUVar1.transform;
        pTVar2 = pTVar2.Find("Label_No");
        this_00 = pTVar2.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("common0001");
        this_00.text = LNENGBAHBKI;
        pTVar2 = param_2.transform;
        pTVar2 = pTVar2.Find("Base/List/Grid");
        var pCVar3 = pTVar2.GetComponent<UI_UPGridReuse>();
        param_2.OKANNJAGFLH = pCVar3;
        pCVar3.InitSlots<UI_Refinery_Dismantle_Result.Slot>(param_2.InitScrollItem);
        NFCBLLCLGHM = param_2.EFLDEKKBELL.Count;
        pCVar3.UpdateSlotDatas(NFCBLLCLGHM);
        pTVar2 = param_2.transform;
        pTVar2 = pTVar2.Find("Base");
        var pUVar1_1 = pTVar2.GetComponent<UIPlayTween>();
        pUVar1_1.Play(true);
        SoundHelper.Play("se_ui_pop", 0.0f);
        return;
    }

    internal static void FUN_01a26abc(ref EquipmentCostumeSkillRscTableStr param_1)
    {
        param_1.mDataList.Clear();
        param_1.mDataList = null;
    }

    internal static string FUN_013a6648(DateTime param_1, string param_2)
    {
        return param_1.ToString(param_2, DateTimeFormatInfo.CurrentInfo);
    }

    internal static bool FUN_01a25100(ChapterStr param_1)
    {
        return !param_1.Equals(new ChapterStr());
    }

    internal static bool FUN_01b28bac(StageStr param_1)
    {
        return 0 < param_1.mID;
    }

    internal static int FUN_013a5854(DateTime param_1)
    {
        return param_1.DayOfYear;
    }

    internal static long FUN_00fafb44(TimeSpan param_1)
    {
        return param_1.Ticks;
    }

    internal static double FUN_00fafc6c(TimeSpan param_1)
    {
        return param_1.TotalHours;
    }

    internal static int FUN_00fafb4c(TimeSpan param_1)
    {
        return param_1.Days;
    }

    internal static int FUN_00fafb78(TimeSpan param_1)
    {
        return param_1.Hours;
    }

    internal static int FUN_00fafbc0(TimeSpan param_1)
    {
        return param_1.Minutes;
    }

    internal static int FUN_00fafc08(TimeSpan param_1)
    {
        return param_1.Seconds;
    }

    internal static bool SBORROW4(int param_1, int param_2)
    {
        long result = (long)param_1 - (long)param_2;
        return result < int.MinValue || result > int.MaxValue;
    }

    internal static void FUN_01b272ec(out LobbyIconOrder result, bool param_1, int param_2, int param_3, bool param_4)
    {
        result = new()
        {
            mRemainTime = param_2,
            mIconType = param_3,
            mUseTime = param_1,
            mUsePurchase = param_4
        };
    }

    public static void FUN_01695794(UI_WorldMap.RewardStep param_1)
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = param_1.mGo_Clear;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UtilityClass.SetActiveSafe(param_1.mGo_ClearFx, false);
        Inlined.FUN_01695820(param_1, false);
        return;
    }

    public static void FUN_01695820(UI_WorldMap.RewardStep param_1, bool param_2)
    {
        UtilityClass.SetActiveSafe(param_1.mGoRoot, param_2);
    }

    internal static string FUN_01c358cc(HiveV4Info.BandBanner param_1)
    {
        return FUN_024e61d4(param_1.pid);
    }

    internal static void FUN_0169589c(UI_WorldMap.RewardStep param_1, int param_2)
    {
        param_1.mLb_Count.text = FUN_024e61d4(param_2);
    }

    internal static void FUN_01695a70(UI_WorldMap.RewardStep param_1, ChapterStr param_2, int param_3)
    {
        var pTVar1 = TableManager.Instance;
        var pIVar3 = param_2.mStepRewardIDs;
        var GVar4 = pTVar1.GetPackageTable(pIVar3[param_3]);
        var GStack_88 = GVar4.mRewards[0];
        var uStack_70 = GStack_88;
        var LNENGBAHBKI = FUN_024e61d4(uStack_70.mQuantity);
        param_1.mLb_RewardCount.text = LNENGBAHBKI;
        var GStack_140 = pTVar1.GetPackageRscTable(pIVar3[param_3]);
        var GStack_160 = pTVar1.GetCommonRscInfo(GStack_140.mRscID);
        param_1.mSp_Reward.atlas = UIUtilityClass.LoadAtlas(GStack_160.mRsc1);
        param_1.mSp_Reward.spriteName = GStack_160.mRsc1_Sprite;
    }

    internal static void FUN_016958f0(UI_WorldMap.RewardStep param_1)
    {
        UtilityClass.SetActiveSafe(param_1.mGo_Clear, true);
        UtilityClass.SetActiveSafe(param_1.mGo_ClearFx, true);
    }

    internal static void FUN_016959f0(UI_WorldMap.RewardStep param_1)
    {
        UtilityClass.SetActiveSafe(param_1.mGo_Clear, false);
        UtilityClass.SetActiveSafe(param_1.mGo_ClearFx, false);
    }

    internal static void FUN_01695970(UI_WorldMap.RewardStep param_1)
    {
        UtilityClass.SetActiveSafe(param_1.mGo_Clear, false);
        UtilityClass.SetActiveSafe(param_1.mGo_ClearFx, true);
    }

    internal static float FUN_00c009d0(float param_1, int param_2)
    {
        return Mathf.Pow(param_1, param_2);
    }

    internal static float FUN_00c01a90(float param_1)
    {
        return Mathf.Log(param_1);
    }

    internal static DateTime FUN_01c33d30(HiveV4Info.BandBanner param_1)
    {
        return DateTime.Parse(param_1.start_date);
    }

    internal static DateTime FUN_01c33d9c(HiveV4Info.BandBanner param_1)
    {
        return DateTime.Parse(param_1.end_date);
    }

    internal static void FUN_01a46434(UI_Lobby_RightButtons.GuardianMission param_1, Dictionary<string, object> param_2)
    {
        var this_00 = UserInfo.Instance;
        this_00.ParseGuardianMissionInfo(param_2);
        param_1.RefreshBadge();
        param_1.RefreshRemainTime();
    }

    internal static bool FUN_01a269d0(DungeonStageObj param_1)
    {
        return !param_1.Equals(new DungeonStageObj());
    }

    internal static void FUN_01a26d38(ref GuardianMissionInfo param_1)
    {
        if (param_1.mMissions != null)
        {
            param_1.mMissions.Clear();
            param_1.mMissions = null;
        }
        param_1.mCanReward = false;
        param_1.mRewardPoint = 0;
        param_1.mMaxPoint = 0;
        param_1.mMissions = null;
        param_1.mRemainTime = 0;
        param_1.mRewardID = 0;
        param_1.mCurrentPoint = 0;
        param_1.mSetID = 0;
        param_1.mCurrentDay = 0;
    }

    internal static void FUN_01d55b14(UI_QuestAchievement_TimeLimited param_1)
    {
        var stack18 = ServerTimeInfo.GetDateTimeMidNightInToday();
        var IAMCPHFLFLO = FUN_013a57a8(stack18);
        var this_00 = Quest.Manager.GetsForTemp(Quest.Enum.WorkType.TimeLimited, IAMCPHFLFLO);
        param_1.IENANJHPMPM = this_00;

        this_00.Sort((QuestAchievementObj FJEDBJAPJOF, QuestAchievementObj OIHJFBFCPOI) =>
        {
            bool uVar1;
            int iVar2;
            bool uVar3;

            var abStack_24 = FUN_01b27ae4(FJEDBJAPJOF);
            uVar1 = FUN_01b27ae4(OIHJFBFCPOI);
            uVar3 = Inlined.FUN_012402dc(abStack_24, uVar1);
            if (uVar3 == false)
            {
                abStack_24 = FUN_01b27ae4(FJEDBJAPJOF);
                uVar1 = FUN_01b27ae4(OIHJFBFCPOI);
                iVar2 = Inlined.FUN_012403e4(abStack_24, uVar1);
                iVar2 = -(iVar2);
            }
            else
            {
                abStack_24 = Inlined.FUN_01b27b14(FJEDBJAPJOF);
                uVar1 = Inlined.FUN_01b27b14(OIHJFBFCPOI);
                uVar3 = Inlined.FUN_012402dc(abStack_24, uVar1);
                if (uVar3 == false)
                {
                    abStack_24 = Inlined.FUN_01b27b14(FJEDBJAPJOF);
                    uVar1 = Inlined.FUN_01b27b14(OIHJFBFCPOI);
                    iVar2 = Inlined.FUN_012403e4(abStack_24, uVar1);
                }
                else
                {
                    uVar3 = Inlined.FUN_024e61bc(FJEDBJAPJOF.mID, OIHJFBFCPOI.mID);
                    if (uVar3 == false)
                    {
                        iVar2 = Inlined.FUN_024e6118(FJEDBJAPJOF.mID, OIHJFBFCPOI.mID);
                    }
                    else
                    {
                        iVar2 = 0;
                    }
                }
            }
            return iVar2;
        });
        var this_01 = param_1.OKANNJAGFLH;
        var NFCBLLCLGHM = param_1.IENANJHPMPM.Count;
        this_01.UpdateSlotDatas(NFCBLLCLGHM);
        var KPABBBGBLAP = param_1.DIPAEFNKOJG.gameObject;
        var stack00 = Vector3.zero;
        SpringPanel.Begin(KPABBBGBLAP, stack00, 13.0f);
        param_1.UpdateRemainText();
    }

    public static long FUN_013a57a8(DateTime param_1)
    {
        return param_1.Ticks;
    }

    internal static void FUN_013a3cc0(out long uStack_48, int year, int month, int day, int v1, int v2, int v3)
    {
        var iVar1 = new DateTime(year, month, day).Ticks;
        var iVar2 = new TimeSpan(v1, v2, v3).Ticks;
        uStack_48 = iVar1 + iVar2;
    }

    internal static DateTime FUN_013a4758(double param_1, long param_2)
    {
        return new DateTime(param_2).AddDays(param_1);
    }

    internal static bool FUN_01b27a98(QuestAchievementObj param_1)
    {
        return 0 < param_1.mID;
    }

    internal static bool FUN_01b27b38(QuestArchievementStr param_1)
    {
        return !param_1.Equals(new QuestArchievementStr());
    }

    internal static string FUN_01b280a4(ShopStr param_1)
    {
        return param_1.mPidAnd;
    }

    public static int FUN_01b27354(PackageRscStr param_1)
    {
        bool bVar1;
        GameInfo pPVar2;
        string pSVar4;
        string pSVar7;
        int puVar6;

        pPVar2 = GameInfo.Instance;
        pSVar7 = pPVar2.AHENHAPBAPI;
        pSVar4 = ELANGUAGE_TYPE.Korean.ToString();
        bVar1 = pSVar7 == pSVar4;
        if (bVar1)
        {
            puVar6 = param_1.mRscID_Kor;
        }
        else
        {
            pPVar2 = GameInfo.Instance;
            pSVar4 = ELANGUAGE_TYPE.ChineseSimplified.ToString();
            bVar1 = pSVar7 == pSVar4;
            if (bVar1)
            {
                puVar6 = param_1.mRscID_Zhcn;
            }
            else
            {
                pPVar2 = GameInfo.Instance;
                pSVar4 = ELANGUAGE_TYPE.ChineseTraditional.ToString();
                bVar1 = pSVar7 == pSVar4;
                if (bVar1)
                {
                    puVar6 = param_1.mRscID_Zhtw;
                }
                else
                {
                    pPVar2 = GameInfo.Instance;
                    pSVar4 = ELANGUAGE_TYPE.English.ToString();
                    bVar1 = pSVar7 == pSVar4;
                    if (bVar1)
                    {
                        puVar6 = param_1.mRscID_Eng;
                    }
                    else
                    {
                        pPVar2 = GameInfo.Instance;
                        pSVar4 = ELANGUAGE_TYPE.Japanese.ToString();
                        bVar1 = pSVar7 == pSVar4;
                        if (bVar1)
                        {
                            puVar6 = param_1.mRscID_Jpn;
                        }
                        else
                        {
                            pPVar2 = GameInfo.Instance;
                            pSVar4 = ELANGUAGE_TYPE.French.ToString();
                            bVar1 = pSVar7 == pSVar4;
                            if (bVar1)
                            {
                                puVar6 = param_1.mRscID_Frn;
                            }
                            else
                            {
                                pPVar2 = GameInfo.Instance;
                                pSVar4 = ELANGUAGE_TYPE.German.ToString();
                                bVar1 = pSVar7 == pSVar4;
                                if (bVar1)
                                {
                                    puVar6 = param_1.mRscID_Ger;
                                }
                                else
                                {
                                    pPVar2 = GameInfo.Instance;
                                    pSVar4 = ELANGUAGE_TYPE.Thai.ToString();
                                    bVar1 = pSVar7 == pSVar4;
                                    if (bVar1)
                                    {
                                        puVar6 = param_1.mRscID_Tha;
                                    }
                                    else
                                    {
                                        pPVar2 = GameInfo.Instance;
                                        pSVar4 = ELANGUAGE_TYPE.Spanish.ToString();
                                        bVar1 = pSVar7 == pSVar4;
                                        if (bVar1)
                                        {
                                            puVar6 = param_1.mRscID_Esp;
                                        }
                                        else
                                        {
                                            pPVar2 = GameInfo.Instance;
                                            pSVar4 = ELANGUAGE_TYPE.Portuguese.ToString();
                                            bVar1 = pSVar7 == pSVar4;
                                            if (bVar1)
                                            {
                                                puVar6 = param_1.mRscID_Prt;
                                            }
                                            else
                                            {
                                                pPVar2 = GameInfo.Instance;
                                                pSVar4 = ELANGUAGE_TYPE.Russian.ToString();
                                                bVar1 = pSVar7 == pSVar4;
                                                if (bVar1)
                                                {
                                                    puVar6 = param_1.mRscID_Rus;
                                                }
                                                else
                                                {
                                                    puVar6 = param_1.mRscID;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return puVar6;
    }

    internal static System.DayOfWeek FUN_013a5800(DateTime param_1)
    {
        return param_1.DayOfWeek;
    }

    internal static void FUN_00faf9bc(out TimeSpan param_1, int param_2, int param_3, long param_4)
    {
        param_1 = new TimeSpan(param_2, param_3, (int)param_4);
    }

    public static int FUN_01a253a0(CharacterObj param_1)
    {
        TableManager this_00;
        EquipmentCostumeStr local_1d0;
        CharacterTableStr GStack_1a0;
        CharacterTableStr GStack_e8;

        GStack_e8 = new();
        this_00 = TableManager.Instance;
        GStack_1a0 = this_00.GetCharacterTable(param_1.mID);
        GStack_e8 = GStack_1a0;
        local_1d0 = param_1.mEquipmentCostume;
        return FUN_01a25488(GStack_e8, local_1d0);
    }

    public static Vector3 FUN_01526a48(Bounds param_1)
    {
        Vector3 b;
        Vector3 VVar1;

        VVar1 = param_1.center;
        b = param_1.extents;
        VVar1 = VVar1 - b;
        return VVar1;
    }

    public static Vector3 FUN_01526b40(Bounds param_1)
    {
        Vector3 b;
        Vector3 VVar1;

        VVar1 = param_1.center;
        b = param_1.extents;
        VVar1 = VVar1 + b;
        return VVar1;
    }

    internal static double FUN_00c00df0(float param_1, out int param_2)
    {
        // param_2 receives the integer part
        param_2 = Mathf.FloorToInt(param_1);
        // param_1 gets the fractional part
        return param_1 - param_2;
    }

    internal static void FUN_031e8a3c(int v1, int v2, ref Vector2 param)
    {
        param.x = v1;
        param.y = v2;
    }

    public static void FUN_01526e80(float param_1, float param_2, float param_3, ref Bounds param_4)
    {
        Vector3 VVar1;
        Vector3 VVar2;
        Vector3 rhs;
        VVar1 = Inlined.FUN_01526a48(param_4);
        VVar2.y = param_2;
        VVar2.x = param_1;
        VVar2.z = param_3;
        VVar1 = Vector3.Min(VVar1, VVar2);
        VVar2 = Inlined.FUN_01526b40(param_4);
        rhs.y = param_2;
        rhs.x = param_1;
        rhs.z = param_3;
        VVar2 = Vector3.Max(VVar2, rhs);
        Inlined.FUN_01526be0(VVar1.x, VVar1.y, VVar1.z, VVar2.x, VVar2.y, VVar2.z, ref param_4);
        return;
    }

    public static void FUN_015266ac(float param_1, float param_2, float param_3, float param_4, float param_5, float param_6, ref Bounds param_7)
    {
        Vector3 VVar1;

        param_7.center = new(param_1, param_2, param_3);
        VVar1.y = param_5;
        VVar1.x = param_4;
        VVar1.z = param_6;
        VVar1 = VVar1 * 0.5f;
        param_7.extents = VVar1;
        return;
    }

    public static void FUN_01526be0(float param_1, float param_2, float param_3, float param_4, float param_5, float param_6, ref Bounds param_7)
    {
        Vector3 VVar1;
        Vector3 a;
        Vector3 b;

        VVar1.y = param_5;
        VVar1.x = param_4;
        VVar1.z = param_6;
        b.y = param_2;
        b.x = param_1;
        b.z = param_3;
        VVar1 = VVar1 - b;
        VVar1 = VVar1 * 0.5f;
        param_7.extents = VVar1;
        a.y = param_2;
        a.x = param_1;
        a.z = param_3;
        VVar1 = a + VVar1;
        param_7.center = VVar1;
        return;
    }

    public static bool FUN_01a25b94(CharacterTableStr param_1)
    {
        return (param_1.mCharacterTypeEnum) == ECHARACTER_TYPE.GIMMICK_TOWER;
    }

    public static bool FUN_01a25b84(CharacterTableStr param_1)
    {
        return (param_1.mCharacterTypeEnum) == ECHARACTER_TYPE.BOSS;
    }

    internal static int FUN_012418a4(byte param_1, byte param_2)
    {
        return param_1 - param_2;
    }

    public static void FUN_01a26790(ref DungeonRankMissionTableStr param_1, int param_2, List<InnerDungeonRankMissionTableStr> param_3)
    {
        string pSVar1;
        int iVar2;
        int iVar3;
        int iVar5;
        List<InnerDungeonRankMissionTableStr> this_00;
        int index;
        InnerDungeonRankMissionTableStr GStack_228;
        InnerDungeonRankMissionTableStr GStack_1e8;
        InnerDungeonRankMissionTableStr GStack_1a8;
        InnerDungeonRankMissionTableStr GStack_168;
        InnerDungeonRankMissionTableStr GStack_128;
        InnerDungeonRankMissionTableStr local_e8;

        param_1.mTableID = param_2;
        this_00 = new();
        param_1.mRankMissionInfoList = this_00;
        index = 0;
        while (true)
        {
            iVar5 = param_3.Count;
            if ((iVar5) <= (index))
            {
                return;
            }
            local_e8 = param_3[index];
            var uVar4 = local_e8.mRankMissionTypeEnum;
            GStack_128 = param_3[index];
            iVar5 = GStack_128.mTurnLimitCount;
            GStack_168 = param_3[index];
            iVar3 = GStack_168.mValue_1;
            GStack_1a8 = param_3[index];
            iVar2 = GStack_1a8.mValue_2;
            GStack_1e8 = param_3[index];
            pSVar1 = GStack_1e8.mDescricptionStr;
            if ((param_3) == (null))
            {
                break;
            }
            GStack_228 = param_3[index];
            var local_a0 = new InnerDungeonRankMissionTableStr
            {
                mTurnLimitCount = iVar5,
                mValue_1 = iVar3,
                mValue_2 = iVar2,
                mDescriptionTableID = null,
                mDescricptionStr = pSVar1,
                mReadyDescriptionTableID = null,
                mReadyDescricptionStr = GStack_228.mReadyDescricptionStr,
                mCurrentValue_1 = 0,
                mCurrentValue_2 = 0,
                mCurrentTurnLimitCount = iVar5,
                mResultTypeEnum = EDungeonRankMissionResultType.NONE,
                mRankMissionTypeEnum = uVar4
            };
            param_1.mRankMissionInfoList.Add(local_a0);
            index = (index) + (1);
        }
    }

    internal static DateTime FUN_013a4dac(long param_1)
    {
        return DateTimeOffset.FromUnixTimeSeconds(param_1).UtcDateTime;
    }

    internal static void FUN_02667474(float x1, float y1, float z1, float x2, float y2, float z2, out Ray rStack_88)
    {
        rStack_88 = new();
        rStack_88.origin = new(x1, y1, z1);
        var VVar1 = FUN_031e9e08(new(x2, y2, z2));
        rStack_88.direction = VVar1;
    }

    internal static Vector2 FUN_031e8cc4(Vector2 param_1)
    {
        return FUN_031e8afc(param_1);
    }

    internal static Vector2 FUN_031e8afc(Vector2 param_1)
    {
        var VVar4 = Vector2.zero;
        var fVar1 = Inlined.FUN_031e8bb8(param_1);
        if (fVar1 <= 1e-05f)
        {
            VVar4 = Vector2.zero;
        }
        else
        {
            VVar4 = new(param_1.x / fVar1, param_1.y / fVar1);
        }
        return VVar4;
    }

    private static float FUN_031e8bb8(Vector2 param_1)
    {
        return param_1.magnitude;
    }

    internal static string FUN_01c358d4(HiveV4Info.BandBanner param_1)
    {
        return param_1.image.Replace("\\/", "/");
    }

    internal static float FUN_0266773c(Rect param_1)
    {
        return param_1.yMin;
    }

    internal static void FUN_02667744(float param_1, ref Rect param_2)
    {
        param_2.yMin = param_1;
    }

    internal static float FUN_00c00e50(float param_1, float param_2)
    {
        return param_1 % param_2;
    }

    internal static void FUN_02662728(Vector3 param_1, Vector3 param_2, ref Plane param_3)
    {
        var rhs = param_2;
        var VVar2 = param_1;
        VVar2 = VVar2.normalized;
        param_3.normal = VVar2;
        param_3.distance = Vector3.Dot(VVar2, rhs);
    }

    internal static void FUN_031e9980(float param_1, float param_2, float param_3, ref Vector3 param_4)
    {
        param_4.x = param_4.x * param_1;
        param_4.y = param_4.y * param_1;
        param_4.z = param_4.z * param_1;
    }

    internal static int FUN_01968f58(BinaryReader param_1)
    {
        return IPAddress.NetworkToHostOrder(param_1.ReadInt32());
    }

    internal static TCPDefine.Pack_Value FUN_019692d0(BinaryReader param_1)
    {
        var result = IPAddress.NetworkToHostOrder(param_1.ReadInt32());
        var value = IPAddress.NetworkToHostOrder(param_1.ReadInt32());
        return new()
        {
            result = result,
            value = value
        };
    }

    internal static TCPDefine.Pack_Message FUN_01968c08(BinaryReader param_1)
    {
        var result = new TCPDefine.Pack_Message();
        var network = IPAddress.NetworkToHostOrder((short)param_1.ReadUInt16());

        if (network != 0)
        {
            var inArray = param_1.ReadChars(network);
            result.mBuffer = Convert.FromBase64CharArray(inArray, 0, network);
#if !CSDP_BUNDLES_AS_TEXT
            result.mBuffer = NetworkManager.Instance.GetDefaultCrypto().AES128Decrypt(result.mBuffer);
#endif
        }

        return result;
    }

    internal static TCPDefine.Pack_V2_Login FUN_019691b8(BinaryReader param_1)
    {
        var mUserSeq = IPAddress.NetworkToHostOrder(param_1.ReadInt64());
        var mChannel = IPAddress.NetworkToHostOrder(param_1.ReadInt32());
        var mLangCode = IPAddress.NetworkToHostOrder(param_1.ReadInt32());
        var mGuildIndex = IPAddress.NetworkToHostOrder(param_1.ReadInt32());
        return new()
        {
            mUserSeq = mUserSeq,
            mChannel = mChannel,
            mLangCode = mLangCode,
            mGuildIndex = mGuildIndex,
        };
    }

    internal static TCPDefine.Pack_User_Info_List FUN_0196900c(BinaryReader param_1)
    {
        var result = new TCPDefine.Pack_User_Info_List()
        {
            result = IPAddress.NetworkToHostOrder(param_1.ReadInt32()),
            _DPHCNNHKEIF_k__BackingField = new()
        };

        var iVar2 = IPAddress.NetworkToHostOrder(param_1.ReadInt32());
        if (0 < iVar2)
        {
            do
            {
                var channel_user_id = IPAddress.NetworkToHostOrder(param_1.ReadInt64());
                var user_group_num = IPAddress.NetworkToHostOrder(param_1.ReadInt32());
                var info = new TCPDefine.UserChatInfo()
                {
                    channel_user_id = channel_user_id,
                    user_group_num = user_group_num
                };
                result._DPHCNNHKEIF_k__BackingField.Add(info);
                iVar2 -= 1;
            } while (iVar2 != 0);
        }

        return result;
    }

    internal static TCPDefine.Pack_Message_Whisper FUN_01968d7c(BinaryReader param_1)
    {
        var result = new TCPDefine.Pack_Message_Whisper();

        result.mSend_channel_user_id = IPAddress.NetworkToHostOrder(param_1.ReadInt64());
        result.mRecv_channel_user_id = IPAddress.NetworkToHostOrder(param_1.ReadInt64());
        result.mTimestamp = IPAddress.NetworkToHostOrder(param_1.ReadInt64());
        var network = IPAddress.NetworkToHostOrder((short)param_1.ReadUInt16());
        var inArray = param_1.ReadChars(network);
        result.mBuffer = Convert.FromBase64CharArray(inArray, 0, network);
#if !CSDP_BUNDLES_AS_TEXT
        result.mBuffer = NetworkManager.Instance.GetDefaultCrypto().AES128Decrypt(result.mBuffer);
#endif

        return result;
    }

    internal static List<TCPDefine.UserChatInfo> FUN_01968ffc(TCPDefine.Pack_User_Info_List param_1)
    {
        return param_1._DPHCNNHKEIF_k__BackingField;
    }

    internal static bool FUN_024e6cac(long param_1, long param_2)
    {
        return param_1 == param_2;
    }

    internal static bool FUN_0175d6cc(object unaff_x26, ChatManager local_res28, ChatManager.HistoryStr stackf68)
    {
        stackf68.label1 = UtilityClass.StrFormat("{0}", unaff_x26);
        if (!string.IsNullOrEmpty(stackf68.label1))
        {
            if (!stackf68.label1.Equals(""))
            {
                var iVar2 = local_res28.DPILPBMGPOH.Count;
                if (50 < iVar2)
                {
                    local_res28.DPILPBMGPOH.RemoveAt(0);
                }
                local_res28.DPILPBMGPOH.Add(stackf68);
                return true;
            }
        }
        return false;
    }

    internal static DateTime FUN_0139f744(long param_1)
    {
        return new DateTime(param_1);   
    }

    internal static string FUN_024e6cc8(long userID)
    {
        return userID.ToString(NumberFormatInfo.CurrentInfo);
    }

    internal static void FUN_01e6f42c(UI_Community_Chat unaff_x19)
    {
        unaff_x19.AddNoticeChat(GameInfo.Instance.mGMSChatFixObj.mMessage);
        UtilityClass.SetActiveSafe(unaff_x19.JLHBNFGDCHC, true);
    }

    internal static string FUN_01a26d10(FriendObj param_1)
    {
        return param_1.mNickname;
    }

    internal static int FUN_024e6c08(long param_1, long param_2)
    {
        if (param_1 < param_2) return -1;
        return (param_2 < param_1) ? 1 : 0;
    }

    internal static CharRscTableStr FUN_01a25d58(CharacterTableStr param_1, int param_2)
    {
        var BNIBFABJFMI = FUN_01a25ca0(param_1, param_2);
        return TableManager.Instance.GetCharResourceTable(BNIBFABJFMI);
    }

    private static int FUN_01a25ca0(CharacterTableStr param_1, int param_2)
    {
        if (param_2 < 1)
        {
            return param_1._mResourceTableID_k__BackingField;
        }
        return TableManager.Instance.GetEquipmentCostumeTable(param_2).mCharRsc;
    }

    internal static string FUN_01c9eddc(TableManager param_1, string param_2)
    {
        return param_1.GetDescription(param_2);
    }

    internal static T? FUN_0240fd54<T>(T param_1)
    {
        return param_1;
    }

    internal static void FUN_00effca0(UI_Char_Equip_Awaken.Effect param_1)
    {
        var BPG = param_1.mGo.gameObject;
        UtilityClass.SetActiveSafe(BPG, true);
        param_1.mPt.Play(true);
        var uVar3 = 0;
        while (true)
        {
            var pPVar2 = param_1.mPss;
            if (pPVar2.Length <= uVar3) break;
            pPVar2[uVar3].Play();
            uVar3 += 1;
        }
    }

    internal static void FUN_00f062ec(UI_Char_Equip_Enchant.Effect param_1)
    {
        var BPG = param_1.mGo.gameObject;
        UtilityClass.SetActiveSafe(BPG, true);
        param_1.mPt.Play(true);
        var uVar3 = 0;
        while (true)
        {
            var pPVar2 = param_1.mPss;
            if (pPVar2.Length <= uVar3) break;
            pPVar2[uVar3].Play();
            uVar3 += 1;
        }
    }

    internal static void FUN_01c778a4(UI_Refinery_Dismantle.Effect param_1)
    {
        var BPG = param_1.mPt.gameObject;
        UtilityClass.SetActiveSafe(BPG, true);
        param_1.mPt.Play(true);
        var uVar3 = 0;
        while (true)
        {
            var pPVar2 = param_1.mPss;
            if (pPVar2.Length <= uVar3) break;
            pPVar2[uVar3].Play();
            uVar3 += 1;
        }
    }

    internal static float FUN_02667870(Rect param_1)
    {
        return param_1.height;
    }

    internal static List<TrainingMissionInfo> FUN_016947c8(int unaff_w20, TableManager unaff_x21)
    {
        var unaff_x19 = new List<TrainingMissionInfo>();
        var index = 0;
        do
        {
            var iVar4 = unaff_x21.PODCKFOCBDD.Count;
            if (iVar4 <= index)
            {
                unaff_x19.Sort((TrainingMissionInfo AMOPNDFJNNK, TrainingMissionInfo IAPKMNEACKA) =>
                {
                    int iVar1;
                    int iVar2;

                    if ((AMOPNDFJNNK.mIsGetReward) == (false))
                    {
                        if ((IAPKMNEACKA.mIsGetReward) != (false))
                        {
                            return -(1);
                        }
                    }
                    else if (IAPKMNEACKA.mIsGetReward == false)
                    {
                        return 1;
                    }
                    iVar1 = AMOPNDFJNNK.mStr.mId;
                    iVar2 = IAPKMNEACKA.mStr.mId;
                    if ((iVar2) < (iVar1))
                    {
                        return 1;
                    }
                    return -((iVar1) < (iVar2) ? 1 : 0);
                });
                return unaff_x19;
            }
            var x29_a0 = unaff_x21.PODCKFOCBDD[index];
            if (x29_a0.mGroupId == unaff_w20)
            {
                var param_5 = unaff_x21.PODCKFOCBDD[index];
                iVar4 = param_5.mId;
                var param_4 = Quest.Manager.Get_1(Quest.Enum.WorkType.TrainingMission, iVar4);
                var iVar2 = param_4.mReward_ID;
                var iVar3 = param_4.mCondition_Value;
                var param_3 = unaff_x21.PODCKFOCBDD[index];
                var x29_e8 = param_3;
                var param_2 = unaff_x21.PODCKFOCBDD[index];
                var bVar1 = param_2.mConditionValue <= iVar3;
                var param_1 = x29_e8;
                unaff_x19.Add(new()
                {
                    mStr = param_1,
                    mValue = iVar3,
                    mIsComplete = bVar1,
                    mIsGetReward = iVar2 != 0
                });
            }
            index = index + 1;
        } while (true);
    }

    internal static bool FUN_01a26d18(GuardianMissionInfo param_1)
    {
        if (param_1.mCanReward != false)
        {
            return param_1.mRewardPoint <= param_1.mCurrentPoint;
        }
        return false;
    }

    public static bool FUN_01a273b4(GuardianMissionStr param_1)
    {
        bool bVar1;
        bool uVar2;

        uVar2 = Inlined.FUN_01a272d4(param_1);
        if ((!uVar2) || (Inlined.FUN_01a272d4(param_1) && param_1.mRewardIdToServer != 0))
        {
            bVar1 = false;
        }
        else
        {
            bVar1 = (param_1.mConditionValue) <= (param_1.mProgressValueToServer);
        }
        return bVar1;
    }

    public static bool FUN_01a27404(GuardianMissionStr param_1)
    {
        bool bVar1;
        bool uVar2;

        uVar2 = Inlined.FUN_01a272d4(param_1);
        if (!uVar2)
        {
            bVar1 = false;
        }
        else
        {
            bVar1 = (param_1.mRewardIdToServer) != (0);
        }
        return bVar1;
    }

    public static bool FUN_01a272d4(GuardianMissionStr param_1)
    {
        bool uVar1;

        uVar1 = param_1.Equals(new GuardianMissionStr());
        return !uVar1;
    }

    internal static void FUN_00fafb3c(out TimeSpan param_1, System.DayOfWeek param_2, int param_3, int param_4, int param_5)
    {
        param_1 = new((int)param_2, param_3, param_4, param_5);
    }

    internal static int FUN_013a586c(DateTime param_1)
    {
        return param_1.Hour;
    }

    internal static int FUN_013a5904(DateTime param_1)
    {
        return param_1.Minute;
    }

    internal static int FUN_013a5afc(DateTime param_1)
    {
        return param_1.Second;
    }

    internal static TimeSpan FUN_00fafcb4(TimeSpan param_1, TimeSpan param_2)
    {
        return param_1.Add(param_2);
    }

    internal static double FUN_00fafc54(TimeSpan param_1)
    {
        return param_1.TotalDays;
    }

    public static bool FUN_01c25044(ActionPack param_1)
    {
        bool uVar2;

        uVar2 = param_1.Equals(new ActionPack());
        return !uVar2;
    }

    internal static string FUN_010493b4(double param_1)
    {
        return param_1.ToString(NumberFormatInfo.CurrentInfo);
    }

    internal static string FUN_024e6d34(long param_1, string param_2)
    {
        return param_1.ToString(param_2, NumberFormatInfo.CurrentInfo);
    }

    internal static void FUN_01db5c10(ref UI_Sort.MenuData param_1, string param_2, Action param_3)
    {
        param_1 = new()
        {
            mName = param_2,
            mCallback = param_3
        };
    }

    internal static void FUN_01a25360(ref PvPBattleCharacterInfoStr param_1, EquipmentCostumeStr param_2)
    {
        param_1.mCharObj.mEquipmentCostume = param_2;
    }
}