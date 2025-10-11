
using System;
using static GameDefine;

/** Use this for anything which was fully inlined (i.e. converted to a FUN_ call) */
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
}