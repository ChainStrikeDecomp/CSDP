
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.Events;
using static GameDefine;
using static UPResourceManager;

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

    internal static int FUN_01a259a0(CharacterTableStr param_1, int param_2)
    {
        int iVar1;
        int index;
        int iVar2;
        SkillInfoInCharacterTableStr GVar3;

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

    internal static TCPDefine.ChatServerInfoStr FUN_01968820(TCPDefine.ChatServerInfoStr param_2, Dictionary<string, object> param_3)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        int iVar4;
        object pUVar5;
        string pSVar6;
        string ppSVar7;

        TCPDefine.ChatServerInfoStr param_1 = new();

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
                return param_1;
            }
            pUVar5 = param_3["result"];
            iVar4 = Convert.ToInt32(pUVar5);
            param_2.mResult = iVar4;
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
                                iVar4 = Convert.ToInt32(pUVar5);
                                param_2.mLoginKey = iVar4;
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
                                return param_1;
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
                    return param_1;
                }
                ppSVar7 = "[ChatServerInfoStr::Parse] parse error!(remain_sec)";
            }
        }
        LogClass.DebugLog(ppSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        pSVar6 = null;
        param_1 = new();
        param_1.mMessage = pSVar6;
        return param_1;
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

}