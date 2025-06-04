using System;
using System.Collections.Generic;
using static GameDefine;
using System.Linq;
using UnityEngine;

public class UserCustomizingAIInfo
{
    internal Dictionary<int, GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE> LoadUserCustomizingAIInfo()
    {
        bool bVar1;
        int iVar2;
        Dictionary<int, EAI_CUSTOMIZE_TARGET_OPTION_TYPE> this_00;
        string value;
        SaveCustomizingData this_01;
        SaveCustomizingTargetData GVar3;
        SaveCustomizingTargetData GVar4;
        int index;

        this_00 = new();
        value = LocalPlayerData.GetString(LocalPlayerData.Type.CUSTOMIZE_AI_TARGET_LIST);
        bVar1 = string.IsNullOrEmpty(value);
        if ((!(bVar1)))
        {
            this_01 = JsonUtility.FromJson<GameDefine.SaveCustomizingData>(value);
            if (this_01.mTargetDataList != null)
            {
                iVar2 = this_01.mTargetDataList.Count;
                if ((0) < (iVar2))
                {
                    index = 0;
                    do
                    {
                        GVar3 = this_01.mTargetDataList[index];
                        bVar1 = this_00.ContainsKey(GVar3.mID);
                        if (!(bVar1))
                        {
                            GVar3 = this_01.mTargetDataList[index];
                            GVar4 = this_01.mTargetDataList[index];
                            this_00[GVar3.mID] = GVar4.mTargetOptionType;
                        }
                        index = (index) + (1);
                        iVar2 = this_01.mTargetDataList.Count;
                    } while ((index) < (iVar2));
                }
            }
        }
        return this_00;
    }
}