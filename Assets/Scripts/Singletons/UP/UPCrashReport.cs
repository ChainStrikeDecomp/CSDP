using MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using static GameDefine;
using static NetworkManager;

public class UPCrashReport : MonoSingletonT<UPCrashReport>
{
    private List<string> NJGHODDFHOI;
    private List<string> LKKAIJPDJGE;
    private WaitForEndOfFrame JPOMJDABIJM;

    private class Formatter
    {
        public string mGID;
        public string mNickName;
        public string mPlayTime;
        public string mNetworkType;
        public string mDeviceModelName;
        public string mDeviceOS;
        public string mDeviceOSVersion;
        public string mDeviceMemory;
        public string mGraphicsModelName;
        public string mGraphicsMemory;
        public string mCallStack;
        public string mScreenShot;
        public string mReplayData;
        public string mAppVersion;
        public string mPatchVersion;
        public string mServerURL;

        public Formatter(string JGFFFHHCMPB, string KGLABNIDGKH)
        {
            int iVar1;
            UserInfo pPVar2;
            string pSVar2;
            GameInfo this_00;
            string method_01;
            NetworkManager this_01;
            ObscuredString value;
            float fVar3;
            UserInfoObj auStack_108;

            pPVar2 = UserInfo.Instance;
            auStack_108 = pPVar2.ALLJPPADCJC;
            pSVar2 = auStack_108.mUserId.ToString();
            this.mGID = pSVar2;
            this.mNickName = auStack_108.mGameNickName;
            fVar3 = Time.realtimeSinceStartup;
            pSVar2 = fVar3.ToString();
            this.mPlayTime = pSVar2;
            this_00 = GameInfo.Instance;
            pSVar2 = this_00.NetworkConnectionState;
            this.mNetworkType = pSVar2;
            pSVar2 = SystemInfo.deviceModel;
            this.mDeviceModelName = pSVar2;
            pSVar2 = SystemInfo.operatingSystem;
            this.mDeviceOS = pSVar2;
            pSVar2 = SystemInfo.graphicsDeviceVersion;
            this.mDeviceOSVersion = pSVar2;
            iVar1 = SystemInfo.systemMemorySize;
            pSVar2 = iVar1.ToString();
            this.mDeviceMemory = pSVar2;
            pSVar2 = SystemInfo.graphicsDeviceName;
            this.mGraphicsModelName = pSVar2;
            iVar1 = SystemInfo.graphicsMemorySize;
            pSVar2 = iVar1.ToString();
            this.mGraphicsMemory = pSVar2;
            pSVar2 = string.Concat(JGFFFHHCMPB, "\n\n\n", KGLABNIDGKH);
            this.mCallStack = pSVar2;
            method_01 = UPVersionInfo.AppVersion;
            this.mAppVersion = method_01;
            pSVar2 = UPVersionInfo.ClientPatchVersion;
            this.mPatchVersion = pSVar2;
            this_01 = NetworkManager.Instance;
            value = this_01.CurrentServerURL;
            pSVar2 = value;
            this.mServerURL = pSVar2;
            return;
        }

        public String ToJson()
        {
            EGAME_SERVER GVar1;
            Dictionary<string, string> this_00;
            StringBuilder this_01;
            object arg0;
            NetworkManager this_02;
            object arg1;
            string value;
            string pSVar2;
            ServerType NStack_44;

            this_00 = new();
            this_00["gid"] = this.mGID;
            this_00["nickname"] = this.mNickName;
            this_00["play_time"] = this.mPlayTime;
            this_00["network_type"] = this.mNetworkType;
            this_00["device_modelname"] = this.mDeviceModelName;
            this_00["device_os"] = this.mDeviceOS;
            this_00["device_osversion"] = this.mDeviceOSVersion;
            this_00["device_memory"] = this.mDeviceMemory;
            this_00["graphics_modelname"] = this.mGraphicsModelName;
            this_00["graphics_memory"] = this.mGraphicsMemory;
            this_00["callstack"] = this.mCallStack;
            this_00["app_version"] = this.mAppVersion;
            this_00["patch_version"] = this.mPatchVersion;
            this_00["server_url"] = this.mServerURL;
            this_00["screenshot"] = this.mScreenShot;
            this_00["replay"] = this.mReplayData;
            this_01 = new();
            NStack_44 = EditorGameOption.ServerType;
            arg0 = NStack_44.ToString();
            this_02 = NetworkManager.Instance;
            GVar1 = this_02.GameServerType;
            arg1 = GVar1.ToString();
            this_01.AppendFormat("{0}_{1}_{2}", arg0, arg1, this.mAppVersion);
            value = this_01.ToString();
            this_00["env"] = value;
            pSVar2 = Json.Serialize(this_00);
            return pSVar2;
        }


    }

    [Flags]
    public enum AttachmentProcessingFlag
    {
        None = 0,
        ScreenShot = 1,
        BattleReplay = 2,
        LocalTableData = 4,
        Success = 7
    }

    public void RequestCrashReport(string JHKCJFBIDOI)
    {
        bool bVar1;
        string value;
        Formatter this_02;
        IEnumerator routine;
        string JGFFFHHCMPB;
        List<string> this_03;

        this_03 = this.NJGHODDFHOI;
        value = this_03.Find(JLNHJOIDLFH => JLNHJOIDLFH.CompareTo(JHKCJFBIDOI) == 0);
        bVar1 = string.IsNullOrEmpty(value);
        if (bVar1)
        {
            this.NJGHODDFHOI.Add(JHKCJFBIDOI);
            JGFFFHHCMPB = JHKCJFBIDOI;
            this_02 = new(JGFFFHHCMPB, "custom log");
            routine = this.SendToURL(this_02);
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public void RequestCrashReport_1(string JHKCJFBIDOI, string KGLABNIDGKH, LogType OMFLOJFMKNO)
    {
        bool bVar1;
        string value;
        Formatter this_02;
        IEnumerator routine;
        List<string> this_03;
        string JGFFFHHCMPB;

        this_03 = this.NJGHODDFHOI;

        value = this_03.Find(JLNHJOIDLFH => JLNHJOIDLFH.CompareTo(JHKCJFBIDOI) == 0);
        bVar1 = string.IsNullOrEmpty(value);
        if (bVar1)
        {
            this.NJGHODDFHOI.Add(JHKCJFBIDOI);
            JGFFFHHCMPB = JHKCJFBIDOI;
            this_02 = new(JGFFFHHCMPB, KGLABNIDGKH);
            routine = this.SendToURL(this_02);
            this.StartCoroutine(routine);
        }

        // special cases handled by CSDP.
        if (OMFLOJFMKNO == LogType.Exception && JHKCJFBIDOI.StartsWith("NotImplementedException"))
        {
            // this is required, otherwise the 'current' obj becomes null if the exception was caused by a click event.
            UIButton.ResetCurrent();
            UIEventTrigger.ResetCurrent();
            CommonMessageBox.Instance.ShowOk($"The requested game feature has not yet been implemented.", "", "Invalid Function", (_) => { });
        }
        if (OMFLOJFMKNO == LogType.Exception && JHKCJFBIDOI.StartsWith("NullReferenceException") && KGLABNIDGKH.StartsWith("UIManager.CreateMainUI"))
        {
            // this is required, otherwise the 'current' obj becomes null if the exception was caused by a click event.
            UIButton.ResetCurrent();
            UIEventTrigger.ResetCurrent();
            CommonMessageBox.Instance.ShowOk($"The requested game feature has not yet been implemented. You will be returned to the title screen.", "", "Invalid Function", (_) => 
            {
                UPSceneManager.Instance.GameStart(true);
            });
        }
        return;
    }

    private IEnumerator SendToURL(Formatter form)
    {
        int iVar1;
        Rect source;
        int width;
        int height;
        int iVar2;
        int iVar3;
        TextureFormat textureFormat;
        int iVar4;
        int iVar5;
        Texture2D this_00;
        Texture2D this_01;
        Color[] colors;
        byte uVar6;
        byte[] pBVar7;
        string pSVar8;
        ReplayManager this_02;
        IEnumerator routine;
        object pOVar9;
        UPCrashReport this_03;
        Formatter pUVar10;
        uint uVar11;
        float fVar12;
        float y;
        Color CVar13;
        int DKPPOLODFOJ = 0;

        while (true)
        {
            this_03 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                width = Screen.width;
                height = Screen.height;
                this_00 = new(width, height, TextureFormat.RGB24, false);
                source = new Rect(0, 0, width, height);
                uVar6 = 0;
                this_00.ReadPixels(source, 0, 0);
                this_00.Apply();
                iVar2 = this_00.width;
                iVar3 = this_00.height;
                textureFormat = this_00.format;
                if ((iVar2) < (0))
                {
                    iVar2 = (iVar2) + (1);
                }
                if ((iVar3) < (0))
                {
                    iVar3 = (iVar3) + (1);
                }
                this_01 = new(iVar2 >> (1), (iVar3) >> (1), textureFormat, true);
                colors = this_01.GetPixels(0);
                iVar2 = this_00.width;
                if ((iVar2) < (0))
                {
                    iVar2 = (iVar2) + (1);
                }
                iVar3 = this_00.height;
                if ((iVar3) < (0))
                {
                    iVar3 = (iVar3) + (1);
                }
                uVar11 = 0;
                while (true)
                {
                    if ((colors.Length) <= (uVar11))
                    {
                        break;
                    }
                    iVar4 = this_00.width;
                    iVar5 = this_00.width;
                    if ((iVar5) < (0))
                    {
                        iVar5 = (iVar5) + (1);
                    }
                    if ((iVar4) < (0))
                    {
                        iVar4 = (iVar4) + (1);
                    }
                    iVar1 = 0;
                    if (((iVar5) >> (1)) != (0))
                    {
                        iVar1 = (int)((uVar11) / ((iVar5) >> (1)));
                    }
                    fVar12 = uVar11 % (iVar4 >> 1);
                    fVar12 = ((1.0f) / ((iVar2) >> (1))) * (fVar12);
                    y = ((1.0f) / ((iVar3) >> (1))) * (iVar1);
                    CVar13 = this_00.GetPixelBilinear(fVar12, y);
                    colors[uVar11].r = fVar12;
                    colors[uVar11].g = y;
                    colors[uVar11].b = uVar6;
                    colors[uVar11].a = (uVar6) >> (0x20);
                    uVar11 = (uVar11) + (1);
                }
                this_01.SetPixels(colors, 0);
                this_01.Apply();
                pBVar7 = ImageConversion.EncodeToJPG(this_01);
                pUVar10 = form;
                pSVar8 = Convert.ToBase64String(pBVar7);
                pUVar10.mScreenShot = pSVar8;
                Destroy(this_00);
                Destroy(this_01);
                pUVar10 = form;
                this_02 = ReplayManager.Instance;
                pBVar7 = this_02.GetReplayData();
                pSVar8 = Convert.ToBase64String(pBVar7);
                pUVar10.mReplayData = pSVar8;
                pSVar8 = form.ToJson();
                routine = this_03.SendToURL(pSVar8);
                this_03.StartCoroutine(routine);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_03) != (null))
                {
                    pOVar9 = this_03.JPOMJDABIJM;
                    DKPPOLODFOJ = 1;
                    yield return pOVar9;
                    continue;
                }
            } else
            {
                yield break;
            }
        }
    }

    private IEnumerator SendToURL(string data)
    {
        int iVar1;
        bool bVar2;
        string value;
        Dictionary<string, string> this_00;
        NetworkManager this_01;
        Crypto this_02;
        Encoding pEVar3;
        byte[] pBVar4;
        WWW this_03;
        WWW JHIOLEAGGEG = null;
        WaitForEndOfFrame pWVar5;
        UPCrashReport pUVar6;
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            pUVar6 = this;
            if ((iVar1) == (0))
            {
                DKPPOLODFOJ = -(1);
                pWVar5 = pUVar6.JPOMJDABIJM;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar5;
            }
            else if (iVar1 == 1)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new();
#if CSDP_EXTEND_URLS
                this_03 = new(DecompDefine.Instance.GetReportUrl(), Encoding.UTF8.GetBytes(data), this_00);
#else
                this_00["Content-Type"] = "application/octet-stream";
                this_01 = NetworkManager.Instance;
                this_02 = this_01.GetDefaultCrypto();
                pEVar3 = Encoding.UTF8;
                pBVar4 = pEVar3.GetBytes(data);
                pBVar4 = this_02.AES128Encrypt(pBVar4);
                this_03 = new("https://chainstrike-crocs.qpyou.cn/reports/create", pBVar4, this_00);
#endif
                JHIOLEAGGEG = this_03;
                HNDLHAEMIJF = this_03;
                DKPPOLODFOJ = 2;
            }
            else if (iVar1 == 2)
            {
                DKPPOLODFOJ = -(3);
                value = JHIOLEAGGEG.error;
                bVar2 = string.IsNullOrEmpty(value);
                JHIOLEAGGEG.Dispose();
                JHIOLEAGGEG = null;
                yield break;
            }
            else
            {
                yield break;
            }
            yield return HNDLHAEMIJF;
        }
    }


    public void Awake()
    {
        GameObject target;
        target = this.gameObject;
        DontDestroyOnLoad(target);
        this.NJGHODDFHOI.Clear();
        return;
    }

    public UPCrashReport()
    {
        List<string> pLVar1;
        WaitForEndOfFrame this_00;

        pLVar1 = new();
        this.NJGHODDFHOI = pLVar1;
        pLVar1 = new();
        this.LKKAIJPDJGE = pLVar1;
        this_00 = new();
        this.JPOMJDABIJM = this_00;
        return;
    }
}