using Patch;
using System.Net.Security;
using System.Net;
using System.Runtime.CompilerServices;
using System.Collections;
using System.Security.Cryptography.X509Certificates;
using System;
using static GameDefine;
using System.IO;
using UnityEngine;
using System.Collections.Specialized;
using Unity.SharpZipLib.GZip;

public class Foregrounder_Common : Downloader
{
    private const int IKMCBCIJNNF = 5;
    private const int IOAGFEHFKEH = 5242880;
    private byte[] LKFJPOGCILE;
    private bool _KGGJACMNLEK_k__BackingField;

    public Foregrounder_Common()
    {
        byte[] pBVar1;
        pBVar1 = new byte[5242880];
        this.LKFJPOGCILE = pBVar1;
        return;
    }

    protected override void DownloadStart(Information PHCIOFDAIAM)
    {
        IEnumerator routine;

        ServicePointManager.ServerCertificateValidationCallback = MyRemoteCertificateValidationCallback;
        routine = this.ApplyInfo(PHCIOFDAIAM);
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator ApplyInfo(Information PHCIOFDAIAM)
    {
        int DKPPOLODFOJ = 0;
        Information info = PHCIOFDAIAM;
        int GKNKCCCADCJ = 0;
        object HNDLHAEMIJF;

        EDevicePerformanceType GVar1;
        int iVar2;
        TableManager this_00;
        FileInfo this_01;
        string pSVar3;
        Form pFVar4;
        string pSVar5;
        IEnumerator routine;
        Coroutine pCVar6;
        Foregrounder_Common this_02;
        int iVar7;
        Information pIVar8;
        int piVar9;
        Information ppIVar10;

        while (true)
        {
            this_02 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((this_02._KGGJACMNLEK_k__BackingField) != (false))
                {
                    this_00 = TableManager.Instance;
                    if ((this_00) != (null))
                    {
                        pSVar3 = this_00.GetDescription("common_msg0019");
                        this_02.Messaging(Patch.Enum.State.Error, pSVar3, null, null, null, null, null);
                        yield break;
                    }
                }
                this_02.GLEMMFJBAHI = (this_02.GLEMMFJBAHI) + (1);
                pSVar3 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                piVar9 = GKNKCCCADCJ;
                pIVar8 = info;
                pFVar4 = pIVar8[piVar9];
                pSVar5 = pFVar4.mName;
                pSVar3 = UtilityClass.StrFormat("{0}/{1}", pSVar3, pSVar5);
                this_01 = new(pSVar3);
                pIVar8 = info;
                pFVar4 = pIVar8[piVar9];
                pSVar3 = pFVar4.GetCDNPath();
                this_02.DownloadSuccess(pSVar3, this_01);
                GVar1 = DeviceInfo.GetDeviceMemoryType();
                if ((GVar1) < (GameDefine.EDevicePerformanceType.Normal))
                {
                    GC.Collect();
                }
                iVar7 = (piVar9) + (1);
                piVar9 = iVar7;
                GKNKCCCADCJ = piVar9;
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_02._KGGJACMNLEK_k__BackingField = false;
                GKNKCCCADCJ = 0;
                iVar7 = 0;
            }
            ppIVar10 = info;
            iVar2 = ppIVar10.Count;
            if ((iVar2) <= (iVar7))
            {
                this_02.GLEMMFJBAHI = 0;
                this_02.SessionCompleted(true);
                yield break;
            }
            pSVar3 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
            pFVar4 = ppIVar10[GKNKCCCADCJ];
            pSVar3 = string.Format("{0}/{1}", pSVar3, pFVar4.mName);
            pFVar4 = ppIVar10[GKNKCCCADCJ];
            pSVar5 = pFVar4.GetCDNPath();
            routine = this_02.DownloadFile(pSVar5, pSVar3);
            pCVar6 = this_02.StartCoroutine(routine);
            HNDLHAEMIJF = pCVar6;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF;
        }
    }

    private IEnumerator DownloadFile(string NEDBIDMHJIO, string EFAFBLGJLPI)
    {
        string url = NEDBIDMHJIO;
        string output_path = EFAFBLGJLPI;
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        int FIHFEHODCBJ = 0;
        HttpWebResponse HMEBAPKCFAL = null;
        int DLODOKOPPMB = 0;
        bool JKIDIMCDLDG = false;
        Stream JMKMHMCLOJH = null;
        FileStream JGEFPJAANND = null;

        int LCAHIEFHJIE;
        int iVar1 = 0;
        int CAIIKFNNAEP;
        int NDFDDPHNMOD;
        bool bVar2;
        HttpWebResponse pHVar3;
        WebRequest pWVar4;
        NameValueCollection pNVar5;
        Stream baseInputStream;
        Stream this_00;
        Stream NCEMIJMLHPD = null;
        FileStream pFVar6;
        long PCGKHLBDEGM;
        Stream pSVar7;
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        WaitForSecondsRealtime this_01;
        bool bVar8;
        Foregrounder_Common this_02;
        string pSVar10;
        Stream pSVar9;
        byte[] pBVar11;
        int uStack_48;
        int iStack_44;
        int auVar12;

        while (true)
        {
            if ((3) < (DKPPOLODFOJ))
            {
                bVar8 = false;
                yield break;
            }
            this_02 = this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    bVar2 = string.IsNullOrEmpty(url);
                    if ((bVar2) || string.IsNullOrEmpty(output_path))
                    {
                        bVar8 = false;
                        yield break;
                    }
                    FIHFEHODCBJ = 0;
                    HMEBAPKCFAL = null;
                    FIHFEHODCBJ = iVar1;
                    if ((5) < (iVar1))
                    {
                        bVar8 = false;
                        this_02._KGGJACMNLEK_k__BackingField = true;
                        yield break;
                    }
                    HMEBAPKCFAL = null;
                    pSVar10 = url;
                    pWVar4 = WebRequest.Create(pSVar10) as HttpWebRequest;
                    if ((pWVar4) != (null))
                    {
                        pWVar4.Timeout = (5000);
                        pNVar5 = pWVar4.Headers;
                        pNVar5["Accept-Encoding"] = "gzip";
                        pHVar3 = pWVar4.GetResponse() as HttpWebResponse;
                        if ((pHVar3) != (null))
                        {
                            HMEBAPKCFAL = pHVar3;
                            DLODOKOPPMB = 0;
                            JKIDIMCDLDG = false;
                            pNVar5 = pHVar3.Headers;
                            pSVar10 = pNVar5["Content-Encoding"];
                            pHVar3 = HMEBAPKCFAL;
                            baseInputStream = pHVar3.GetResponseStream();
                            JMKMHMCLOJH = baseInputStream;
                            DKPPOLODFOJ = -(3);
                            bVar2 = pSVar10 == "gzip";
                            this_00 = baseInputStream;
                            if (bVar2)
                            {
                                this_00 = new GZipInputStream(baseInputStream);
                            }
                            NCEMIJMLHPD = this_00;
                            pSVar10 = output_path;
                            pFVar6 = new(pSVar10, FileMode.Create, FileAccess.Write);
                            JGEFPJAANND = pFVar6;
                            DKPPOLODFOJ = -(4);
                            pBVar11 = this_02.LKFJPOGCILE;
                            Array.Clear(pBVar11, 0, pBVar11.Length);
                            pSVar9 = NCEMIJMLHPD;
                            pBVar11 = this_02.LKFJPOGCILE;
                            auVar12 = pSVar9.Read(pBVar11, 0, pBVar11.Length);
                            if ((auVar12) < (1))
                            {
                                if (JGEFPJAANND != null)
                                {
                                    JGEFPJAANND.Dispose();
                                }
                                pSVar7 = NCEMIJMLHPD;
                                JGEFPJAANND = null;
                                if ((pSVar7) != (null))
                                {
                                    pSVar7.Close();
                                }
                                if (JMKMHMCLOJH != null)
                                {
                                    JMKMHMCLOJH.Dispose();
                                }
                                bVar8 = JKIDIMCDLDG;
                                JMKMHMCLOJH = null;
                                if (bVar8 != false)
                                {
                                    iStack_44 = (FIHFEHODCBJ) + (1);
                                    IPJKHGDPJFJ = iStack_44.ToString();
                                    uStack_48 = 5;
                                    IBCMBJBAJOD = uStack_48.ToString();
                                    pSVar10 = UtilityClass.StrFormat("Download file ({0}/{1})", IPJKHGDPJFJ, IBCMBJBAJOD);
                                    UtilityClass.DeviceTestLogger("Web Exception", pSVar10);
                                    this_01 = new(2.0f);
                                    HNDLHAEMIJF = this_01;
                                    DKPPOLODFOJ = 2;
                                    bVar8 = true;
                                }
                            }
                            else
                            {
                                pFVar6 = JGEFPJAANND;
                                pFVar6.Write(this_02.LKFJPOGCILE, 0, auVar12);
                                LCAHIEFHJIE = (DLODOKOPPMB) + (auVar12);
                                DLODOKOPPMB = LCAHIEFHJIE;
                                CAIIKFNNAEP = this_02.GLEMMFJBAHI;
                                pHVar3 = HMEBAPKCFAL;
                                NDFDDPHNMOD = this_02.NOLIMJCCFDL;
                                PCGKHLBDEGM = pHVar3.ContentLength;
                                this_02.Downloading(CAIIKFNNAEP, NDFDDPHNMOD, LCAHIEFHJIE, PCGKHLBDEGM);
                                bVar8 = true;
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 1;
                            }
                            if (bVar8 == true)
                            {
                                yield return HNDLHAEMIJF;
                                continue;
                            }
                            else yield break;
                        }
                        HMEBAPKCFAL = null;
                        DLODOKOPPMB = 0;
                        JKIDIMCDLDG = false;
                    }
                    break;
                case 1:
                    DKPPOLODFOJ = -(4);
                    pSVar9 = NCEMIJMLHPD;
                    pBVar11 = this_02.LKFJPOGCILE;
                    auVar12 = pSVar9.Read(pBVar11, 0, pBVar11.Length);
                    if ((auVar12) < (1))
                    {
                        if (JGEFPJAANND != null)
                        {
                            JGEFPJAANND.Dispose();
                        }
                        pSVar7 = NCEMIJMLHPD;
                        JGEFPJAANND = null;
                        if ((pSVar7) != (null))
                        {
                            pSVar7.Close();
                        }
                        if (JMKMHMCLOJH != null)
                        {
                            JMKMHMCLOJH.Dispose();
                        }
                        bVar8 = JKIDIMCDLDG;
                        JMKMHMCLOJH = null;
                        if (bVar8 != false)
                        {
                            iStack_44 = (FIHFEHODCBJ) + (1);
                            IPJKHGDPJFJ = iStack_44.ToString();
                            uStack_48 = 5;
                            IBCMBJBAJOD = uStack_48.ToString();
                            pSVar10 = UtilityClass.StrFormat("2ì´? í?? ì?¬ì??ë?? ({0}/{1})", IPJKHGDPJFJ, IBCMBJBAJOD);
                            UtilityClass.DeviceTestLogger("Web Exception ë°?ì?? 2", pSVar10);
                            this_01 = new(2.0f);
                            HNDLHAEMIJF = this_01;
                            DKPPOLODFOJ = 2;
                            bVar8 = true;
                        }
                    }
                    else
                    {
                        pFVar6 = JGEFPJAANND;
                        pFVar6.Write(this_02.LKFJPOGCILE, 0, auVar12);
                        LCAHIEFHJIE = (DLODOKOPPMB) + (auVar12);
                        DLODOKOPPMB = LCAHIEFHJIE;
                        CAIIKFNNAEP = this_02.GLEMMFJBAHI;
                        pHVar3 = HMEBAPKCFAL;
                        NDFDDPHNMOD = this_02.NOLIMJCCFDL;
                        PCGKHLBDEGM = pHVar3.ContentLength;
                        this_02.Downloading(CAIIKFNNAEP, NDFDDPHNMOD, LCAHIEFHJIE, PCGKHLBDEGM);
                        bVar8 = true;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                    }
                    if (bVar8 == true)
                    {
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                    else yield break;
                case 2:
                    DKPPOLODFOJ = -(1);
                    NCEMIJMLHPD = null;
                    break;
                case 3:
                    DKPPOLODFOJ = -(1);
                    break;
            }
            pHVar3 = HMEBAPKCFAL;
            if ((pHVar3) != (null))
            {
                pHVar3.Close();
            }
            iVar1 = (FIHFEHODCBJ) + (1);
            HMEBAPKCFAL = null;
            FIHFEHODCBJ = iVar1;
            if ((5) < (iVar1))
            {
                bVar8 = false;
                this_02._KGGJACMNLEK_k__BackingField = true;
                yield break;
            }
            HMEBAPKCFAL = null;
            pSVar10 = url;
            pWVar4 = WebRequest.Create(pSVar10) as HttpWebRequest;
            if ((pWVar4) != (null))
            {
                pWVar4.Timeout = (5000);
                pNVar5 = pWVar4.Headers;
                pNVar5["Accept-Encoding"] = "gzip";
                pHVar3 = pWVar4.GetResponse() as HttpWebResponse;
                if ((pHVar3) != (null))
                {
                    HMEBAPKCFAL = pHVar3;
                    DLODOKOPPMB = 0;
                    JKIDIMCDLDG = false;
                    pNVar5 = pHVar3.Headers;
                    pSVar10 = pNVar5["Content-Encoding"];
                    pHVar3 = HMEBAPKCFAL;
                    baseInputStream = pHVar3.GetResponseStream();
                    JMKMHMCLOJH = baseInputStream;
                    DKPPOLODFOJ = -(3);
                    bVar2 = pSVar10 == "gzip";
                    this_00 = baseInputStream;
                    if (bVar2)
                    {
                        this_00 = new GZipInputStream(baseInputStream);
                    }
                    NCEMIJMLHPD = this_00;
                    pSVar10 = output_path;
                    pFVar6 = new(pSVar10, FileMode.Create, FileAccess.Write);
                    JGEFPJAANND = pFVar6;
                    DKPPOLODFOJ = -(4);
                    pBVar11 = this_02.LKFJPOGCILE;
                    Array.Clear(pBVar11, 0, pBVar11.Length);
                    pSVar9 = NCEMIJMLHPD;
                    pBVar11 = this_02.LKFJPOGCILE;
                    auVar12 = pSVar9.Read(pBVar11, 0, pBVar11.Length);
                    if ((auVar12) < (1))
                    {
                        if (JGEFPJAANND != null)
                        {
                            JGEFPJAANND.Dispose();
                        }
                        pSVar7 = NCEMIJMLHPD;
                        JGEFPJAANND = null;
                        if ((pSVar7) != (null))
                        {
                            pSVar7.Close();
                        }
                        if (JMKMHMCLOJH != null)
                        {
                            JMKMHMCLOJH.Dispose();
                        }
                        bVar8 = JKIDIMCDLDG;
                        JMKMHMCLOJH = null;
                        if (bVar8 != false)
                        {
                            iStack_44 = (FIHFEHODCBJ) + (1);
                            IPJKHGDPJFJ = iStack_44.ToString();
                            uStack_48 = 5;
                            IBCMBJBAJOD = uStack_48.ToString();
                            pSVar10 = UtilityClass.StrFormat("2ì´? í?? ì?¬ì??ë?? ({0}/{1})", IPJKHGDPJFJ, IBCMBJBAJOD);
                            UtilityClass.DeviceTestLogger("Web Exception ë°?ì?? 2", pSVar10);
                            this_01 = new(2.0f);
                            HNDLHAEMIJF = this_01;
                            DKPPOLODFOJ = 2;
                            bVar8 = true;
                        }
                    }
                    else
                    {
                        pFVar6 = JGEFPJAANND;
                        pFVar6.Write(this_02.LKFJPOGCILE, 0, auVar12);
                        LCAHIEFHJIE = (DLODOKOPPMB) + (auVar12);
                        DLODOKOPPMB = LCAHIEFHJIE;
                        CAIIKFNNAEP = this_02.GLEMMFJBAHI;
                        pHVar3 = HMEBAPKCFAL;
                        NDFDDPHNMOD = this_02.NOLIMJCCFDL;
                        PCGKHLBDEGM = pHVar3.ContentLength;
                        this_02.Downloading(CAIIKFNNAEP, NDFDDPHNMOD, LCAHIEFHJIE, PCGKHLBDEGM);
                        bVar8 = true;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                    }
                    if (bVar8 == true)
                    {
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                    else yield break;
                }
                HMEBAPKCFAL = null;
                DLODOKOPPMB = 0;
                JKIDIMCDLDG = false;
            }
        }
    }

    public bool MyRemoteCertificateValidationCallback(object IDJJDIBNNDJ, X509Certificate AKIMNBHCCGL, X509Chain NONIMOPMMAA, SslPolicyErrors NGAJHIBIIKG)
    {
        bool bVar2;
        X509ChainStatus iVar3;
        X509ChainPolicy pXVar5;
        X509ChainStatus[] pXVar6;
        X509Certificate2 certificate;
        uint uVar8;
        TimeSpan TStack_50;

        if ((NGAJHIBIIKG) != (SslPolicyErrors.None))
        {
            uVar8 = 0;
            while (true)
            {
                pXVar6 = NONIMOPMMAA.ChainStatus;
                if ((pXVar6.Length) <= (uVar8))
                {
                    break;
                }
                pXVar6 = NONIMOPMMAA.ChainStatus;
                iVar3 = pXVar6[uVar8];
                if (iVar3.Status != X509ChainStatusFlags.RevocationStatusUnknown)
                {
                    pXVar5 = NONIMOPMMAA.ChainPolicy;
                    pXVar5.RevocationFlag = X509RevocationFlag.EntireChain;
                    pXVar5 = NONIMOPMMAA.ChainPolicy;
                    pXVar5.RevocationMode = X509RevocationMode.Online;
                    pXVar5 = NONIMOPMMAA.ChainPolicy;
                    TStack_50 = new(0);
                    pXVar5.UrlRetrievalTimeout = TStack_50;
                    pXVar5 = NONIMOPMMAA.ChainPolicy;
                    pXVar5.VerificationFlags = X509VerificationFlags.AllFlags;
                    if ((AKIMNBHCCGL) == (null))
                    {
                        certificate = null;
                    }
                    else
                    {
                        certificate = AKIMNBHCCGL as X509Certificate2;
                    }
                    bVar2 = NONIMOPMMAA.Build(certificate);
                    if (!(bVar2))
                    {
                        return false;
                    }
                }
                uVar8 = (uVar8) + (1);
            }
        }
        return true;
    }

}