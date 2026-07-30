using Patch;
using System;
using System.IO;
using UnityEngine;
using static PCore;

public class Downloader : MonoBehaviour
{
    private PCore.PatchEventReceiver deleEventReceiver;
    protected int GLEMMFJBAHI;
    protected int NOLIMJCCFDL;
    private StateFlag _MECNFKAFEAG_k__BackingField;

    public StateFlag DownloadState { get => _MECNFKAFEAG_k__BackingField; set => _MECNFKAFEAG_k__BackingField = value; }

    public enum StateFlag
    {
        NONE = -1,
        DOWNLOAD_PREPARE = 0,
        DOWNLOADING = 1,
        DOWNLOAD_SUCCESS = 2,
        ALL_SESSION_COMPLETE = 3,
        ERROR = 4,
        STOP = 5
    }

    public enum ErrorCodeSymbol
    {
        ETC_ERROR = -9999,
        ERROR_BY_CONNECTION = -1002,
        ERROR_BY_SYSTEM = -1,
        ERROR_BY_RESOURCES = 2,
        STOP_BY_USER = 3
    }

    public void Update()
    {
        this.UpdateDataLoop();
        return;
    }

    public void OnDestroy()
    {
        this.StopAllCoroutines();
        LogClass.DebugLog("OnDestroy", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        return;
    }

    public void OnApplicationPause(bool MMKKNOHBNHH)
    {
        PCore this_00;
        if (!(MMKKNOHBNHH))
        {
            return;
        }
        this_00 = PCore.Instance;
        this_00.SaveLocalInfo();
        return;
    }

    protected virtual void UpdateDataLoop() { }
    protected virtual void DownloadStart(Information PHCIOFDAIAM) { }

    public void StartPatch(Information PHCIOFDAIAM, PatchEventReceiver EPHLNKGCMDP)
    {
        int iVar1;
        this.deleEventReceiver = EPHLNKGCMDP;
        iVar1 = PHCIOFDAIAM.Count;
        this.NOLIMJCCFDL = iVar1;
        this.DownloadStart(PHCIOFDAIAM);
        return;
    }

    public void Messaging(Patch.Enum.State IINBFAGPPKF, object KMMBCADGIMN, object EEODNPGKBDI, object ODICDFOPJHL, object DIEIMAPCLDP, object KEDHDPLMHFG, object KHAOBCDNMPF)
    {
        if ((this.deleEventReceiver) != (null))
        {
            this.deleEventReceiver.Invoke(IINBFAGPPKF, KMMBCADGIMN, EEODNPGKBDI, ODICDFOPJHL, DIEIMAPCLDP, KEDHDPLMHFG, KHAOBCDNMPF);
            return;
        }
        return;
    }

    public void Downloading(int CAIIKFNNAEP, int NDFDDPHNMOD, long LCAHIEFHJIE, long PCGKHLBDEGM)
    {
        object KMMBCADGIMN;
        object EEODNPGKBDI;
        object ODICDFOPJHL;
        object DIEIMAPCLDP;
        long iStack_58;
        long iStack_50;
        int iStack_48;
        int iStack_44;
        iStack_44 = CAIIKFNNAEP;
        KMMBCADGIMN = iStack_44;
        iStack_48 = NDFDDPHNMOD;
        EEODNPGKBDI = iStack_48;
        iStack_50 = LCAHIEFHJIE;
        ODICDFOPJHL = iStack_50;
        iStack_58 = PCGKHLBDEGM;
        DIEIMAPCLDP = iStack_58;
        if ((this.deleEventReceiver) != (null))
        {
            this.deleEventReceiver.Invoke(Patch.Enum.State.Download, KMMBCADGIMN, EEODNPGKBDI, ODICDFOPJHL, DIEIMAPCLDP, null, null);
        }
        return;
    }

    public void DownloadSuccess(string DDDHGNHOBPL, FileInfo ENFEJOHFFOH)
    {
        string message;
        PCore this_00;
        message = UtilityClass.StrFormat("[DownloadSuccess] File download success : {0}", DDDHGNHOBPL);
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_PATCH, 0, null);
        this_00 = PCore.Instance;
        this_00.AddToLocalInfo(ENFEJOHFFOH);
        return;
    }

    public void DownloadError(ErrorCodeSymbol GGENKBKPLEH, string ANHFBLBMMPK)
    {
        TableManager this_00;
        string pSVar1;
        PCore this_01;
        long plVar2;
        ErrorCodeSymbol pDVar3;
        UPCrashReport this_02;
        object IPJKHGDPJFJ;
        ErrorCodeSymbol DStack_28;
        ErrorCodeSymbol DStack_24;

        DStack_24 = GGENKBKPLEH;
        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription("common_msg0057");
        if ((this.deleEventReceiver) != (null))
        {
            this.deleEventReceiver.Invoke(Patch.Enum.State.Error, pSVar1, ANHFBLBMMPK, null, null, null, null);
        }
        this_01 = PCore.Instance;
        this_01.SaveLocalInfo();
        pSVar1 = DStack_24.ToString();
        UtilityClass.DeviceTestLogger("patch download errorCode", pSVar1);
        this_02 = UPCrashReport.Instance;
        DStack_28 = DStack_24;
        IPJKHGDPJFJ = DStack_28.ToString();
        pSVar1 = UtilityClass.StrFormat("patch download errorCode: {0}", IPJKHGDPJFJ);
        this_02.RequestCrashReport(pSVar1);
        return;
    }

    public void SessionCompleted(bool LBDNPKENLHJ)
    {
        bool bVar1;
        PCore pPVar2;
        TableManager pTVar3;
        string pSVar4;
        object pOVar5;
        int piVar7;
        Patch.Enum.State BCNHBNINJPN;
        PatchEventReceiver this_00;
        bool auStack_40;
        int uStack_3c;

        if (LBDNPKENLHJ)
        {
            pPVar2 = PCore.Instance;
            bVar1 = pPVar2.IsDownloaderError();
            if (bVar1)
            {
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("common_patch0007");
                uStack_3c = 0xcb;
                pOVar5 = uStack_3c;
                pSVar4 = string.Format("{0}({1})", pSVar4, pOVar5);

                this_00 = this.deleEventReceiver;
                if ((this_00) == (null))
                {
                    pPVar2 = PCore.Instance;
                    pPVar2.SaveLocalInfo();
                    auStack_40 = LBDNPKENLHJ;
                    pOVar5 = auStack_40;
                    pSVar4 = UtilityClass.StrFormat("[SessionCompleted] File download finished : {0}", pOVar5);
                    UtilityClass.DeviceTestLogger(pSVar4, "");
                    return;
                }
                BCNHBNINJPN = Patch.Enum.State.Error;

                this_00.Invoke(BCNHBNINJPN, pSVar4, null, null, null, null, null);
                pPVar2 = PCore.Instance;
                pPVar2.SaveLocalInfo();
                auStack_40 = LBDNPKENLHJ;
                pOVar5 = auStack_40;
                pSVar4 = UtilityClass.StrFormat("[SessionCompleted] File download finished : {0}", pOVar5);
                UtilityClass.DeviceTestLogger(pSVar4, "");
                return;
            }
            pSVar4 = LocalPlayerData.GetString(LocalPlayerData.Type.DOWNLOAD_VOICE);
            pOVar5 = System.Enum.Parse(typeof(GameDefine.DOWNLOAD_VOICE), pSVar4);
            piVar7 = (int) pOVar5;
            if ((piVar7) == (0))
            {
                this_00 = this.deleEventReceiver;
                if ((this_00) == (null))
                {
                    pPVar2 = PCore.Instance;
                    pPVar2.SaveLocalInfo();
                    auStack_40 = LBDNPKENLHJ;
                    pOVar5 = auStack_40;
                    pSVar4 = UtilityClass.StrFormat("[SessionCompleted] File download finished : {0}", pOVar5);
                    UtilityClass.DeviceTestLogger(pSVar4, "");
                    return;
                }
                BCNHBNINJPN = Patch.Enum.State.CheckVoice;
            }
            else
            {
                this_00 = deleEventReceiver;
                if ((piVar7 != 1 && piVar7 != 2) || this_00 == null)
                {
                    pPVar2 = PCore.Instance;
                    pPVar2.SaveLocalInfo();
                    auStack_40 = LBDNPKENLHJ;
                    pOVar5 = auStack_40;
                    pSVar4 = UtilityClass.StrFormat("[SessionCompleted] File download finished : {0}", pOVar5);
                    UtilityClass.DeviceTestLogger(pSVar4, "");
                    return;
                }
                BCNHBNINJPN = Patch.Enum.State.PrepareGameData;
            }
            pSVar4 = null;
        }
        else
        {
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common_patch0006");
            this_00 = this.deleEventReceiver;
            if ((this_00) == (null))
            {
                pPVar2 = PCore.Instance;
                pPVar2.SaveLocalInfo();
                auStack_40 = LBDNPKENLHJ;
                pOVar5 = auStack_40;
                pSVar4 = UtilityClass.StrFormat("[SessionCompleted] File download finished : {0}", pOVar5);
                UtilityClass.DeviceTestLogger(pSVar4, "");
                return;
            }
            BCNHBNINJPN = Patch.Enum.State.Error;
        }
        this_00.Invoke(BCNHBNINJPN, pSVar4, null, null, null, null, null);
        pPVar2 = PCore.Instance;
        pPVar2.SaveLocalInfo();
        auStack_40 = LBDNPKENLHJ;
        pOVar5 = auStack_40;
        pSVar4 = UtilityClass.StrFormat("[SessionCompleted] File download finished : {0}", pOVar5);
        UtilityClass.DeviceTestLogger(pSVar4, "");
        return;
    }

}