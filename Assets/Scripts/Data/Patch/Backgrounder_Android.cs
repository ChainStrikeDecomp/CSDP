using Patch;
using System;
using System.IO;
using UnityEngine;

public class Backgrounder_Android : Downloader
{
    private AndroidJavaObject FFDCMCFINLL;
    private bool IKDIMLGGKBA;

    public AndroidJavaObject helper
    {
        get
        {
            if (FFDCMCFINLL == null)
            {
                FFDCMCFINLL = new("com.com2us.android.backgrounddownload.DownloadHelper");
            }
            return FFDCMCFINLL;
        }
    }

    protected override void DownloadStart(Information PHCIOFDAIAM)
    {
        int iVar1;
        AndroidJavaObject pAVar2;
        object[] pOVar3;
        string pSVar4;
        TableManager pTVar6;
        object[] args;
        Form this_00;
        AndroidJavaObject this_01;
        int IDMNGAEOCBB;

        this.IKDIMLGGKBA = false;
        pAVar2 = this.helper;
        pOVar3 = new object[1];
        pSVar4 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
        pOVar3[0] = pSVar4;
        pAVar2.CallStatic("setDestinationPath", pOVar3);
        pAVar2 = this.helper;
        pOVar3 = new object[1];
        pTVar6 = TableManager.Instance;
        pSVar4 = pTVar6.GetDescription("common_patch0004");
        pOVar3[0] = pSVar4;
        pAVar2.CallStatic("setIngPushStr", pOVar3);
        pAVar2 = this.helper;
        pOVar3 = new object[1];
        pTVar6 = TableManager.Instance;
        pSVar4 = pTVar6.GetDescription("common_patch0005");
        pOVar3[0] = pSVar4;
        pAVar2.CallStatic("setCompletePushStr", pOVar3);
        pAVar2 = this.helper;
        pOVar3 = new object[1];
        pTVar6 = TableManager.Instance;
        pSVar4 = pTVar6.GetDescription("common_patch0006");
        pOVar3[0] = pSVar4;
        if ((pAVar2) != (null))
        {
            pAVar2.CallStatic("setCancelPushStr", pOVar3);
            pAVar2 = this.helper;
            pOVar3 = new object[1];
            pTVar6 = TableManager.Instance;
            pSVar4 = pTVar6.GetDescription("common_patch0007");
            pOVar3[0] = pSVar4;
            pAVar2.CallStatic("setErrorPushStr", pOVar3);
            pAVar2 = this.helper;
            pOVar3 = new object[1];
            pOVar3[0] = "ic_c2s_notification_small_icon";
            if ((pAVar2) != (null))
            {
                pAVar2.CallStatic("setNotificationIconPath", pOVar3);
                args = Array.Empty<object>();
                pAVar2 = new("java.util.ArrayList", args);
                IDMNGAEOCBB = 0;
                while (true)
                {
                    iVar1 = PHCIOFDAIAM.Count;
                    if ((iVar1) <= (IDMNGAEOCBB))
                    {
                        UtilityClass.DeviceTestLogger("Download service is started", "");
                        this_01 = this.helper;
                        pOVar3 = new object[1];
                        pOVar3[0] = pAVar2;
                        if ((this_01) != (null))
                        {
                            this_01.CallStatic("startDownload", pOVar3);
                            return;
                        }
                    }
                    pOVar3 = new object[1];
                    this_00 = PHCIOFDAIAM[IDMNGAEOCBB];
                    pSVar4 = this_00.GetCDNPath();
                    pOVar3[0] = pSVar4;
                    pAVar2.Call<Boolean>("add", pOVar3);
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                }
            }
        }
    }

    protected override void UpdateDataLoop()
    {
        bool bVar1;
        int iVar2;
        ErrorCodeSymbol GGENKBKPLEH;
        NetworkReachability NVar3;
        Downloader.StateFlag DVar4;
        int CAIIKFNNAEP;
        AndroidJavaObject this_00;
        string fileName;
        FileInfo this_01;
        AndroidJavaObject pAVar5;
        object[] pGVar6;
        long LCAHIEFHJIE;
        long PCGKHLBDEGM;
        string method;
        string pAVar5_1;

        if ((this.IKDIMLGGKBA) == (false))
        {
            while (true)
            {
                pAVar5 = this.helper;
                pGVar6 = Array.Empty<object>();
                bVar1 = pAVar5.CallStatic<Boolean>("IsMessageQueueNotEmpty", pGVar6);
                if (!(bVar1))
                {
                    break;
                }
                pAVar5 = this.helper;
                pGVar6 = Array.Empty<object>();
                pAVar5 = pAVar5.CallStatic<AndroidJavaObject>("getFlagFromMessageQueue", pGVar6);
                iVar2 = pAVar5.Get<Int32>("msg");
                if ((iVar2) == (4))
                {
                    GGENKBKPLEH = (ErrorCodeSymbol) pAVar5.Get<Int32>("errorCode");
                    this.DownloadError(GGENKBKPLEH, "");
                    this.IKDIMLGGKBA = true;
                }
                else
                {
                    if ((iVar2) == (3))
                    {
                        this.SessionCompleted(true);
                        this.IKDIMLGGKBA = true;
                    }
                    else if ((iVar2) == (2))
                    {
                        this_00 = this.helper;
                        pGVar6 = Array.Empty<object>();
                        method = this_00.CallStatic<String>("getDestinationPath", pGVar6);
                        pAVar5_1 = pAVar5.Get<String>("fileName");
                        fileName = UtilityClass.StrFormat("{0}/{1}", method, pAVar5_1);
                        this_01 = new(fileName);
                        this.DownloadSuccess(method, this_01);
                    }
                }
            }
            NVar3 = Application.internetReachability;
            pAVar5 = this.helper;
            pGVar6 = Array.Empty<object>();
            if ((NVar3) == (NetworkReachability.NotReachable))
            {
                pAVar5.CallStatic("onDestroy", pGVar6);
                this.DownloadError(Downloader.ErrorCodeSymbol.ERROR_BY_CONNECTION, "");
                this.IKDIMLGGKBA = true;
            }
            else
            {
                DVar4 = (StateFlag) pAVar5.CallStatic<Int32>("getCurFlag", pGVar6);
                this.DownloadState = DVar4;
                DVar4 = this.DownloadState;
                if ((DVar4) != (Downloader.StateFlag.NONE))
                {
                    DVar4 = this.DownloadState;
                    if ((DVar4) == (Downloader.StateFlag.DOWNLOADING))
                    {
                        pAVar5 = this.helper;
                        pGVar6 = Array.Empty<object>();
                        CAIIKFNNAEP = pAVar5.CallStatic<Int32>("getDownloadedFileCount", pGVar6);
                        iVar2 = this.NOLIMJCCFDL;
                        this.GLEMMFJBAHI = CAIIKFNNAEP;
                        pAVar5 = this.helper;
                        pGVar6 = Array.Empty<object>();
                        if ((pAVar5) != (null))
                        {
                            LCAHIEFHJIE = pAVar5.CallStatic<Int64>("getTotalBytesWritten", pGVar6);
                            pAVar5 = this.helper;
                            pGVar6 = Array.Empty<object>();
                            if ((pAVar5) != (null))
                            {
                                PCGKHLBDEGM = pAVar5.CallStatic<Int64>("getTotalBytesExpectedToWrite", pGVar6);
                                this.Downloading(CAIIKFNNAEP, iVar2, LCAHIEFHJIE, PCGKHLBDEGM);
                                return;
                            }
                        }
                    }
                }
            }
        }
        return;
    }


}