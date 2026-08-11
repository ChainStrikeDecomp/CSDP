using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public static class SoundHelper
{
    public static float GetVolumeFx()
    {
        UPSoundManager this_00;
        float fVar1;

        this_00 = UPSoundManager.Instance;
        fVar1 = this_00.GetVolume(UPSoundManager.Type.Fx);
        return fVar1;
    }

    public static void SetVolumeFx(float NHNKIBAMAFI)
    {
        UPSoundManager pUVar1;
        float HHHAAPFAKPI;

        pUVar1 = UPSoundManager.Instance;
        pUVar1.SetVolume(UPSoundManager.Type.Fx, NHNKIBAMAFI);
        pUVar1 = UPSoundManager.Instance;
        pUVar1.SetVolume(UPSoundManager.Type.Voice, NHNKIBAMAFI);
        pUVar1 = UPSoundManager.Instance;
        HHHAAPFAKPI = pUVar1.GetVolume(UPSoundManager.Type.Fx);
        LocalPlayerData.SetData_4(LocalPlayerData.Type.VOLUME_FX, HHHAAPFAKPI);
        return;
    }

    public static float GetVolumeBg()
    {
        UPSoundManager this_00;
        float fVar1;

        this_00 = UPSoundManager.Instance;
        fVar1 = this_00.GetVolume(UPSoundManager.Type.Bg);
        return fVar1;
    }

    public static void SetVolumeBg(float NHNKIBAMAFI)
    {
        UPSoundManager pUVar1;
        float HHHAAPFAKPI;

        pUVar1 = UPSoundManager.Instance;
        pUVar1.SetVolume(UPSoundManager.Type.Bg, NHNKIBAMAFI);
        pUVar1 = UPSoundManager.Instance;
        pUVar1.SetVolume(UPSoundManager.Type.Ambient, NHNKIBAMAFI);
        pUVar1 = UPSoundManager.Instance;
        HHHAAPFAKPI = pUVar1.GetVolume(UPSoundManager.Type.Bg);
        LocalPlayerData.SetData_4(LocalPlayerData.Type.VOLUME_BG, HHHAAPFAKPI);
        return;
    }

    public static void SetMuteFx(bool JINPCFIICLA)
    {
        UPSoundManager pUVar1;

        pUVar1 = UPSoundManager.Instance;
        pUVar1.SetMute(UPSoundManager.Type.Fx, JINPCFIICLA);
        pUVar1 = UPSoundManager.Instance;
        pUVar1.SetMute(UPSoundManager.Type.Voice, JINPCFIICLA);
        return;
    }

    public static void SetMuteBg(bool JINPCFIICLA)
    {
        UPSoundManager pUVar1;

        pUVar1 = UPSoundManager.Instance;
        pUVar1.SetMute(UPSoundManager.Type.Bg, JINPCFIICLA);
        pUVar1 = UPSoundManager.Instance;
        pUVar1.SetMute(UPSoundManager.Type.Ambient, JINPCFIICLA);
        return;
    }

    public static void StopAll()
    {
        UPSoundManager this_00;
        this_00 = UPSoundManager.Instance;
        this_00.StopAll();
        return;
    }

    public static void Stop(UPSoundManager.Type OMFLOJFMKNO)
    {
        UPSoundManager this_00;
        this_00 = UPSoundManager.Instance;
        this_00.Stop(OMFLOJFMKNO);
        return;
    }

    public static AudioSource Play(string IKDDFLFAMGN, float HOLECJCLGBI)
    {
        UPSoundManager.Type iVar1;
        bool bVar2;
        TableManager pTVar4;
        string pSVar5;
        string value;
        string value_00;
        UPSoundManager pUVar8;
        AudioSource pAVar9;
        float fVar10;
        GameDefine.SoundStr local_128;
        GameDefine.SoundStr local_f8;
        GameDefine.SoundStr local_c0;
        GameDefine.DOWNLOAD_VOICE local_8c;
        int local_78;
        bool local_74;

        local_f8 = new();
        local_128 = new();
        local_74 = false;
        local_78 = 0;
        local_8c = 0;
        pTVar4 = TableManager.Instance;
        bVar2 = pTVar4.IsBlockedFunctionControl("sound");
        if (bVar2)
        {
            return null;
        }
        bVar2 = string.IsNullOrEmpty(IKDDFLFAMGN);
        if (bVar2)
        {
            return null;
        }
        pTVar4 = TableManager.Instance;
        local_c0 = pTVar4.GetSoundTable(IKDDFLFAMGN);
        iVar1 = local_c0.mType;
        local_74 = local_c0.mLoop;
        local_78 = local_c0.mPriority;
        if ((local_c0.mType) == (UPSoundManager.Type.Voice))
        {
            pSVar5 = LocalPlayerData.GetString(LocalPlayerData.Type.DOWNLOAD_VOICE);
            local_8c = GameDefine.DOWNLOAD_VOICE.NO;
            value = local_8c.ToString();
            bVar2 = pSVar5.Equals(value);
            if (bVar2)
            {
                return null;
            }
        }
        bVar2 = string.IsNullOrEmpty(local_c0.mTextID);
        if (bVar2)
        {
            pSVar5 = string.Concat("find not id in sound.xlsx table!! - ", IKDDFLFAMGN);
        }
        else
        {
            if (((local_c0.mListFileName) != (null)) && local_c0.mListFileName.Count != 0)
            {
                value_00 = local_c0.mListFileName[0];
                bVar2 = string.IsNullOrEmpty(value_00);
                if (!(bVar2))
                {
                    fVar10 = local_c0.mDelay;
                    if ((HOLECJCLGBI) != (0.0f))
                    {
                        fVar10 = HOLECJCLGBI;
                    }
                    if ((local_c0.mType) == UPSoundManager.Type.Bg)
                    {
                        pSVar5 = UtilityClass.StrFormat("Try BG Sound ID : {0}", IKDDFLFAMGN);
                        LogClass.DebugLog(pSVar5, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                        if ((local_c0.mFade) != (false))
                        {
                            pUVar8 = UPSoundManager.Instance;
                            if ((pUVar8) != (null))
                            {
                                local_f8.mType = UPSoundManager.Type.Bg;
                                local_f8.mListFileName = local_c0.mListFileName;
                                local_f8.mLoop = local_74;
                                local_f8.mPriority = local_78;
                                local_f8.mFade = local_c0.mFade;
                                local_f8.mDelay = fVar10;
                                pUVar8.PlayFade(local_f8);
                                return null;
                            }
                        }
                    }
                    pUVar8 = UPSoundManager.Instance;
                    local_128.mType = iVar1;
                    local_128.mListFileName = local_c0.mListFileName;
                    local_128.mLoop = local_74;
                    local_128.mPriority = local_78;
                    local_128.mFade = local_c0.mFade;
                    local_128.mDelay = fVar10;
                    pAVar9 = pUVar8.Play(local_128);
                    return pAVar9;
                }
            }
            pSVar5 = UtilityClass.StrFormat("[{0}] Sound Table IDì?? ë??í?? ì?¬ì?? ëª©ë¡?ì?´ ì??ì?µë??ë?¤. ì?¬ì?´ë?? í??ì?´ë¸? ì²´í?¬ í??ì??!", IKDDFLFAMGN);
        }
        LogClass.DebugLogWarning(pSVar5, null);
        return null;
    }

    public static void PlayDirect(UPSoundManager.Type OMFLOJFMKNO, string GFFFOMGMHHB, bool AGJJOGIAPPD)
    {
        bool bVar1;
        TableManager this_02;
        List<string> this_00;
        UPSoundManager this_01;
        GameDefine.SoundStr auStack_80;

        this_02 = TableManager.Instance;
        bVar1 = this_02.IsBlockedFunctionControl("sound");
        if (!(bVar1))
        {
            this_00 = new();
            this_00.Add(GFFFOMGMHHB);
            this_01 = UPSoundManager.Instance;
            auStack_80 = new();
            auStack_80.mType = OMFLOJFMKNO;
            auStack_80.mListFileName = this_00;
            auStack_80.mLoop = AGJJOGIAPPD;
            this_01.Play(auStack_80);
        }
        return;
    }

    public static bool PreLoadingResource(string IKDDFLFAMGN)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        string message;
        string pDVar5;
        UPSoundManager pUVar6;
        Stage this_00;
        int iVar7;
        int index;
        SoundStr local_a8;
        MapTableStr local_a8_map;

        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("sound");
        if ((!(bVar1)) && !string.IsNullOrEmpty(IKDDFLFAMGN))
        {
            pTVar4 = TableManager.Instance;
            local_a8 = pTVar4.GetSoundTable(IKDDFLFAMGN);
            bVar1 = string.IsNullOrEmpty(local_a8.mTextID);
            if (bVar1)
            {
                message = string.Concat("find not id in sound.xlsx table!! - ", IKDDFLFAMGN);
                LogClass.DebugLogWarning(message, null);
            }
            else if (local_a8.mListFileName != null)
            {
                iVar2 = local_a8.mListFileName.Count;
                if ((iVar2) != (0))
                {
                    if ((local_a8.mMapProperty) == (false))
                    {
                        if ((local_a8.mUseRandom) < (1))
                        {
                            pUVar6 = UPSoundManager.Instance;
                            pDVar5 = local_a8.mListFileName[0];
                            pUVar6.LoadResource(pDVar5, local_a8.mType);
                        }
                        else
                        {
                            iVar2 = local_a8.mListFileName.Count;
                            if ((0) < (iVar2))
                            {
                                iVar7 = 0;
                                do
                                {
                                    pUVar6 = UPSoundManager.Instance;
                                    pDVar5 = local_a8.mListFileName[iVar7];
                                    pUVar6.LoadResource(pDVar5, local_a8.mType);
                                    iVar7 = (iVar7) + (1);
                                    iVar3 = local_a8.mListFileName.Count;
                                    iVar2 = 1;
                                } while ((iVar7) < (iVar3));
                                return iVar2 != 0;
                            }
                        }
                    }
                    else
                    {
                        iVar7 = 0;
                        while (true)
                        {
                            this_00 = Stage.Instance;
                            iVar2 = this_00.TotalRoundCount;
                            if ((iVar2) <= (iVar7))
                            {
                                break;
                            }
                            iVar2 = local_a8.mListFileName.Count;
                            if ((0) < (iVar2))
                            {
                                index = 0;
                                do
                                {
                                    pDVar5 = local_a8.mListFileName[index];
                                    pTVar4 = TableManager.Instance;
                                    local_a8_map = pTVar4.GetMapTableByRound(iVar7);
                                    bVar1 = pDVar5.Contains(local_a8_map.mSoundSuffix);
                                    if (bVar1)
                                    {
                                        pUVar6 = UPSoundManager.Instance;
                                        pUVar6.LoadResource(local_a8.mListFileName[index], local_a8.mType);
                                        break;
                                    }
                                    index = (index) + (1);
                                    iVar2 = local_a8.mListFileName.Count;
                                } while ((index) < (iVar2));
                            }
                            iVar7 = (iVar7) + (1);
                        }
                    }
                    iVar2 = 1;
                }
                return iVar2 != 0;
            }
        }
        iVar2 = 0;
        return iVar2 != 0;
    }

    public static void Stop_1(string IKDDFLFAMGN)
    {
        List<string> pLVar3;
        bool bVar4;
        int iVar5;
        TableManager this_01;
        string pSVar6;
        string value;
        UPSoundManager this_00;

        // this might be wrong!
        bVar4 = string.IsNullOrEmpty(IKDDFLFAMGN);
        if (!(bVar4))
        {
            this_01 = TableManager.Instance;
            var auStack_80 = this_01.GetSoundTable(IKDDFLFAMGN);
            pLVar3 = auStack_80.mListFileName;
            bVar4 = string.IsNullOrEmpty(auStack_80.mTextID);
            if (bVar4)
            {
                pSVar6 = string.Concat("find not id in sound.xlsx table!! - ", IKDDFLFAMGN);
                LogClass.DebugLogWarning(pSVar6, null);
            }
            else if ((auStack_80.mListFileName != null) && auStack_80.mListFileName.Count != 0)
            {
                iVar5 = auStack_80.mListFileName.Count;
                value = auStack_80.mListFileName[0];
                bVar4 = string.IsNullOrEmpty(value);
                if (!(bVar4))
                {
                    this_00 = UPSoundManager.Instance;
                    this_00.Stop(auStack_80.mType);
                }
            }
        }
        return;
    }
}