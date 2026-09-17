using Newtonsoft.Json.Linq;
using Patch;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using static BundleDataManager;
using static UPResourceManager;

public class PCore : MonoSingletonT<PCore>
{
    private Dictionary<string, string> NNLCFFFJBGG;
    private Dictionary<string, string> IKFCIABKJLJ;
    private Dictionary<string, AssetBundle> AMKMNMKLAKF;
    private PatchEventReceiver mEvent;
    private Patch.Information FHBPENELEHB;
    private Patch.Information BKNEEJLOMCN;
    private Patch.Information JKMAGJPJNDP;
    private Patch.Information NGEFEJHDPFB;
    private bool IEAIPNGEDOF;
    private string IJODANMKBLJ;
    private AssetBundle MLALJJFMGHC;
    private AssetBundleManifest OAFNIOJDFNH;
    private bool GCDENIJIPHK;
    private bool KJLLHFMBOAF;

    public delegate void PatchEventReceiver(Patch.Enum.State BCNHBNINJPN, object KMMBCADGIMN = null, object EEODNPGKBDI = null, object ODICDFOPJHL = null, object DIEIMAPCLDP = null, object KEDHDPLMHFG = null, object KHAOBCDNMPF = null);

    private event PatchEventReceiver BGOCKDHIHLA;

    public void Awake()
    {
        UnityEngine.Object target;
        target = this.gameObject;
        DontDestroyOnLoad(target);
        return;
    }

    public void Release(bool JEIHCEKBMOE)
    {
        bool bVar1;
        string pSVar2;
        List<Form> pLVar3;
        UnityEngine.Object pOVar4;
        this.StopAllCoroutines();
        this.UnloadLoadedBundles(JEIHCEKBMOE);
        this.IKFCIABKJLJ.Clear();
        this.NNLCFFFJBGG.Clear();
        this.mEvent = null;
        if ((this.BKNEEJLOMCN) != (null))
        {
            pLVar3 = this.BKNEEJLOMCN.files;
            pLVar3.Clear();
            this.BKNEEJLOMCN = null;
        }
        if ((this.JKMAGJPJNDP) != (null))
        {
            pLVar3 = this.JKMAGJPJNDP.files;
            pLVar3.Clear();
            this.JKMAGJPJNDP = null;
        }
        pOVar4 = this.OAFNIOJDFNH;
        bVar1 = pOVar4 != null;
        if (bVar1)
        {
            pOVar4 = this.OAFNIOJDFNH;
            DestroyImmediate(pOVar4, true);
            this.OAFNIOJDFNH = null;
        }
        pOVar4 = this.MLALJJFMGHC;
        bVar1 = pOVar4 != null;
        if (bVar1)
        {
            this.MLALJJFMGHC.Unload(true);
            this.MLALJJFMGHC = null;
        }
        pSVar2 = String.Empty;
        this.GCDENIJIPHK = false;
        this.IJODANMKBLJ = pSVar2;
        return;
    }

    public Dictionary<string, string> GetABPaths()
    {
        return this.NNLCFFFJBGG;
    }

    public String GetABPath(string LHMIFGOPIPP)
    {
        bool bVar1;
        string pSVar2;
        string pUVar3;
        pSVar2 = LHMIFGOPIPP.ToLower();
        pSVar2 = pSVar2.Replace("//", "/");
        pSVar2 = pSVar2.Replace("\\", "/");
        bVar1 = this.NNLCFFFJBGG.ContainsKey(pSVar2);
        if (bVar1)
        {
            pUVar3 = this.NNLCFFFJBGG[pSVar2];
        }
        else
        {
            pUVar3 = null;
        }
        return pUVar3;
    }

    public void CheckPatch(PatchEventReceiver KPPBJBBGNJO)
    {
        bool bVar1;
        string pSVar2;
        Patch.Information pIVar3;
        NetworkManager this_00;
        HttpData_CheckPatch BMNGCPCMGPJ;
        string IBCMBJBAJOD;

        this.KJLLHFMBOAF = false;
        this.Release(true);
        this.NGEFEJHDPFB = null;
        pSVar2 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
        IBCMBJBAJOD = Patch.Path.DATA_INFO_FILE_NAME_LOCAL;
        pSVar2 = UtilityClass.StrFormat("{0}/{1}", pSVar2, IBCMBJBAJOD);
        pSVar2 = pSVar2.Replace("\\", "/");
        bVar1 = File.Exists(pSVar2);
        if (bVar1)
        {
            pIVar3 = Patch.Information.DeserializeFromFile(pSVar2);
            this.NGEFEJHDPFB = pIVar3;
        }
        this.mEvent += KPPBJBBGNJO;
        this.mEvent.Invoke(Patch.Enum.State.Check, null, null, null, null, null, null);
        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_CheckPatch>(BMNGCPCMGPJ, (IHDIMAPMCNH) =>
        {
            TableManager pTVar1;
            GameInfo this_00;
            object pUVar2;
            string pSVar3;
            ObscuredString LNENGBAHBKI;
            IEnumerator routine;

            pTVar1 = TableManager.Instance;
            pTVar1.ParseFunctionControl(IHDIMAPMCNH);
            pTVar1 = TableManager.Instance;
            pTVar1.SetTestFunctionControlStr();
            this_00 = GameInfo.Instance;
            pUVar2 = IHDIMAPMCNH["cdn_url"];
            pSVar3 = Convert.ToString(pUVar2);
            LNENGBAHBKI = pSVar3;
            this_00.CDN_BASE_URL = LNENGBAHBKI;
            pUVar2 = IHDIMAPMCNH["patch_version"];
            pSVar3 = Convert.ToString(pUVar2);
#if CSDP_EXTEND_URLS
            NetworkManager.Instance.SendPacket<HttpData_GetGameUrls>(new(EditorGameOption.ServerType), (response) =>
            {
                DecompDefine.Instance.AuthUrl = response["auth_url"] as string;
                DecompDefine.Instance.PromotionUrl = response["promotion_url"] as string;
                DecompDefine.Instance.ServiceUrl = response["service_url"] as string;
                DecompDefine.Instance.CdnUrl = response["cdn_url"] as string;
                DecompDefine.Instance.ReportUrl = response["report_url"] as string;
                DecompDefine.Instance.ChatWebUrl = response["chat_web_url"] as string;

                this_00.CDN_BASE_URL = DecompDefine.Instance.CdnUrl;

                routine = this.CheckPatchInfo(pSVar3);
                this.StartCoroutine(routine);
            }, false);
#else
            routine = this.CheckPatchInfo(pSVar3);
            this.StartCoroutine(routine);
#endif
            return;
        }, false);
        return;
    }

    public void PrepareGameDataToUseAssetBundleFiles()
    {
        bool bVar1;
        string pSVar2;
        AssetBundle this_00;
        AssetBundleManifest pAVar3;
        UnityEngine.Object x;

        x = this.MLALJJFMGHC;
        bVar1 = x != null;
        if (bVar1)
        {
            this.MLALJJFMGHC.Unload(true);
            this.MLALJJFMGHC = null;
        }
        pSVar2 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
#if !CSDP_BUNDLES_AS_TEXT
        pSVar2 = string.Concat(pSVar2, "/total");
        this_00 = AssetBundle.LoadFromFile(pSVar2);
        this.MLALJJFMGHC = this_00;
        pAVar3 = this_00.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
        this.OAFNIOJDFNH = pAVar3;
#endif
        this.mEvent.Invoke(Patch.Enum.State.Complete, this.IJODANMKBLJ, null, null, null, null, null);
        return;
    }

    public Information GetValidPatchInfo()
    {
        SystemLanguage MHNIKAMKINO;
        int iVar2;
        GameInfo this_00;
        string pSVar4;
        object pOVar5;
        SystemLanguage pSVar7;
        TableManager this_01;
        int iVar11;
        GameDefine.VoiceControl GVar12;
        Information auVar12;
        GameDefine.DOWNLOAD_VOICE auVar13;
        Form auVar14;

        this_00 = GameInfo.Instance;
        pSVar4 = this_00.CurrentLanguage;
        pOVar5 = System.Enum.Parse(typeof(SystemLanguage), pSVar4);
        pSVar7 = (SystemLanguage)pOVar5;
        MHNIKAMKINO = pSVar7;
        this_01 = TableManager.Instance;
        if ((this_01) != (null))
        {
            GVar12 = this_01.GetVoiceControl(MHNIKAMKINO);
            if (GVar12.mDownload_voice == GameDefine.eDOWNLOAD_VOICE.NONE)
            {
                LocalPlayerData.SetData_2(LocalPlayerData.Type.DOWNLOAD_VOICE, GameDefine.DOWNLOAD_VOICE.YES.ToString());
            }
            auVar12 = new();
            pSVar4 = LocalPlayerData.GetString(LocalPlayerData.Type.DOWNLOAD_VOICE);
            pOVar5 = System.Enum.Parse(typeof(GameDefine.DOWNLOAD_VOICE), pSVar4);
            auVar13 = (GameDefine.DOWNLOAD_VOICE) pOVar5;
            if (auVar13 == GameDefine.DOWNLOAD_VOICE.YES)
            {
                iVar11 = 0;
                while (true)
                {
                    iVar2 = this.BKNEEJLOMCN.Count;
                    if ((iVar2) <= (iVar11))
                    {
                        break;
                    }
                    auVar14 = this.BKNEEJLOMCN[iVar11];
                    auVar12.AddForm(auVar14);
                    iVar11 = (iVar11) + (1);
                }
                iVar11 = 0;
                while (true)
                {
                    iVar2 = this.JKMAGJPJNDP.Count;
                    if ((iVar2) <= (iVar11))
                    {
                        break;
                    }
                    auVar14 = this.JKMAGJPJNDP[iVar11];
                    auVar12.AddForm(auVar14);
                    iVar11 = (iVar11) + (1);
                }
            }
            else
            {
                iVar11 = 0;
                while (true)
                {
                    iVar2 = this.BKNEEJLOMCN.Count;
                    if ((iVar2) <= (iVar11))
                    {
                        break;
                    }
                    auVar14 = this.BKNEEJLOMCN[iVar11];
                    auVar12.AddForm(auVar14);
                    iVar11 = (iVar11) + (1);
                }
            }
            return auVar12;
        }
        return null;
    }


    public void StartPatch()
    {
        bool bVar1;
        RuntimePlatform RVar2;
        object pOVar3;
        string pSVar4;
        GameObject pGVar5;
        TableManager this_00;
        Information PHCIOFDAIAM;
        PatchEventReceiver this_01;
        Downloader this_02;
        RuntimePlatform RStack_3c;
        RuntimePlatform RStack_38;
        RuntimePlatform RStack_34;

        RStack_34 = Application.platform;
        pOVar3 = RStack_34.ToString();
        pSVar4 = string.Concat("StartPatch Platform : ", pOVar3);
        LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_PATCH, 0, null);
        RVar2 = Application.platform;
        switch (RVar2)
        {
            case RuntimePlatform.OSXEditor:
            case RuntimePlatform.WindowsPlayer:
            case RuntimePlatform.WindowsEditor:
                pGVar5 = this.gameObject;
                this_02 = pGVar5.GetComponent<Foregrounder_Common>();
                bVar1 = this_02 == null;
                if (!(bVar1))
                {
                    break;
                }
                pGVar5 = this.gameObject;
                this_02 = pGVar5.AddComponent<Foregrounder_Common>();
                break;
            default:
                RStack_38 = Application.platform;
                pOVar3 = RStack_38.ToString();
                pSVar4 = UtilityClass.StrFormat("[error] Unknown runtime platform : {0}", pOVar3);
                LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_PATCH, 0, null);
                this_02 = null;
                break;
            case RuntimePlatform.IPhonePlayer:
                pGVar5 = this.gameObject;
                this_02 = pGVar5.GetComponent<Backgrounder_iOS>();
                bVar1 = this_02 == null;
                if (!(bVar1))
                {
                    break;
                }
                pGVar5 = this.gameObject;
                this_02 = pGVar5.AddComponent<Backgrounder_iOS>();
                break;
            case RuntimePlatform.Android:
                pGVar5 = this.gameObject;
                this_02 = pGVar5.GetComponent<Backgrounder_Android>();
                bVar1 = this_02 == null;
                if (!(bVar1))
                {
                    break;
                }
                pGVar5 = this.gameObject;
                this_02 = pGVar5.AddComponent<Backgrounder_Android>();
                break;
        }
        bVar1 = this_02 == null;
        if (bVar1)
        {
            this_01 = this.mEvent;
            this_00 = TableManager.Instance;
            pSVar4 = this_00.GetDescription("title0013");
            RStack_3c = Application.platform;
            pOVar3 = RStack_3c.ToString();
            this_01.Invoke(Patch.Enum.State.Error, pSVar4, pOVar3, null, null, null, null);
        }
        else
        {
            PHCIOFDAIAM = this.GetValidPatchInfo();
            this_02.StartPatch(PHCIOFDAIAM, this.mEvent);
        }
        return;
    }

    public void StartVoicePatch()
    {
        List<Patch.Form> this_00;
        this_00 = this.BKNEEJLOMCN.files;
        this_00.Clear();
        this.StartPatch();
        return;
    }

    public UnityEngine.Object LoadAsset(string HCHAAJELBLG)
    {
        bool bVar1;
        string pSVar2;
        string pUVar3;
        AssetBundle pUVar4;
        UnityEngine.Object pOVar4;
        string pSVar5;
        string[] pSVar6;
        string pUVar7;
        char[] separator;
        UnityEngine.Object x;
        Dictionary<string, AssetBundle> pDVar9;
        AssetBundleManifest this_00;
        string IBCMBJBAJOD;
        uint uVar10;

        pSVar2 = HCHAAJELBLG.ToLower();
        pSVar2 = pSVar2.Replace("//", "/");
        pSVar2 = pSVar2.Replace("\\", "/");
        bVar1 = this.NNLCFFFJBGG.ContainsKey(pSVar2);
        if (bVar1)
        {
            pDVar9 = this.AMKMNMKLAKF;
            pUVar3 = this.NNLCFFFJBGG[pSVar2];
            bVar1 = pDVar9.ContainsKey(pUVar3);
            if (bVar1)
            {
                pDVar9 = this.AMKMNMKLAKF;
                pUVar3 = this.NNLCFFFJBGG[pSVar2];
                pUVar4 = pDVar9[pUVar3];
            }
            else
            {
                pUVar3 = this.NNLCFFFJBGG[pSVar2];
                pUVar4 = BundleUtil.LoadFromFile(pUVar3);
                pDVar9 = this.AMKMNMKLAKF;
                pUVar7 = this.NNLCFFFJBGG[pSVar2];
                pDVar9.Add(pUVar7, pUVar4);
            }
            this_00 = this.OAFNIOJDFNH;
            pSVar5 = pUVar4.name;
            pSVar6 = this_00.GetAllDependencies(pSVar5);
            uVar10 = 0;
            while (true)
            {
                if ((pSVar6.Length) <= (uVar10))
                {
                    break;
                }
                pSVar5 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                IBCMBJBAJOD = pSVar6[uVar10];
                pSVar5 = UtilityClass.StrFormat("{0}/{1}", pSVar5, IBCMBJBAJOD);
                pSVar5 = pSVar5.Replace("//", "/");
                pSVar5 = pSVar5.Replace("\\", "/");
                bVar1 = this.AMKMNMKLAKF.ContainsKey(pSVar5);
                if (!(bVar1))
                {
                    pUVar4 = BundleUtil.LoadFromFile(pSVar5);
                    bVar1 = pUVar4 != null;
                    if (bVar1)
                    {
                        this.AMKMNMKLAKF.Add(pSVar5, pUVar4);
                    }
                }
                uVar10 = (uVar10) + (1);
            }
            bVar1 = pUVar3 != null;
            pOVar4 = null;
            if (bVar1)
            {
                separator = new char[1];
                separator[0] = '/';
                pSVar6 = pSVar2.Split(separator);
                x = BundleUtil.LoadAsset<UnityEngine.Object>(pUVar4, pSVar6[pSVar6.Length - 1]);
                bVar1 = x == null;
                pOVar4 = null;
                if (!(bVar1))
                {
                    pSVar2 = UtilityClass.StrFormat("used assetbundle : {0}", HCHAAJELBLG);
                    LogClass.DebugLog(pSVar2, LogClass.EDEBUG_CATEGORY.DEBUG_PATCH, 0, null);
                    pOVar4 = x;
                }
            }
        }
        else
        {
            pOVar4 = null;
        }
        return pOVar4;
    }

    public UnityEngine.Object LoadSceneAsset(string MIKHKKCGIMP)
    {
        bool bVar1;
        string pSVar2;
        string path;
        UnityEngine.Object pOVar3;
        Dictionary<string, string> pDVar4;

        pDVar4 = this.IKFCIABKJLJ;
        pSVar2 = MIKHKKCGIMP.ToLower();
        bVar1 = pDVar4.ContainsKey(pSVar2);
        if (bVar1)
        {
            pDVar4 = this.IKFCIABKJLJ;
            pSVar2 = MIKHKKCGIMP.ToLower();
            path = pDVar4[pSVar2];
            pOVar3 = AssetBundle.LoadFromFile(path);
        }
        else
        {
            pOVar3 = null;
        }
        return pOVar3;
    }

    public void AddToLocalInfo(FileInfo ENFEJOHFFOH)
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        Form this_01;
        Form value;
        Information pIVar6;
        List<Form> this_03;
        FileInfo pOVar7;

        if ((this.NGEFEJHDPFB) != (null))
        {
            pIVar6 = this.FHBPENELEHB;
            pSVar3 = ENFEJOHFFOH.Name;
            this_01 = pIVar6.GetForm(pSVar3);
            pOVar7 = ENFEJOHFFOH;
            value = new(pOVar7, "", null);
            if ((this_01) != (null))
            {
                bVar1 = this_01.Equals(value);
                if (bVar1)
                {
                    value.mHash128 = this_01.mHash128;
                }
                else
                {
                    pOVar7 = ENFEJOHFFOH;
                    string pIVar5 = pOVar7.Name;
                    pSVar3 = System.IO.Path.GetExtension(pSVar3);
                    iVar2 = pSVar3.CompareTo(".idx");
                    if ((iVar2) != (0))
                    {
                        pOVar7 = ENFEJOHFFOH;
                        pIVar5 = pOVar7.Name;
                        pSVar3 = System.IO.Path.GetExtension(pSVar3);
                        iVar2 = pSVar3.CompareTo(".inf");
                        if ((iVar2) != (0))
                        {
                            this.KJLLHFMBOAF = true;
                            pOVar7 = ENFEJOHFFOH;
                            pIVar5 = pOVar7.Name;
                            UtilityClass.DeviceTestLogger($"patch downloaded file {pIVar5}", pSVar3);
                        }
                    }
                }
            }
            this_03 = this.NGEFEJHDPFB.files;
            iVar2 = this_03.FindIndex((LBMMGPPOFME) =>
            {
                String value;
                String this_00;
                FileInfo pFVar2;

                pFVar2 = ENFEJOHFFOH;
                this_00 = LBMMGPPOFME.mName;
                value = pFVar2.Name;
                return this_00.Equals(value);
            });
            pIVar6 = this.NGEFEJHDPFB;
            if ((iVar2) < (0))
            {
                pIVar6.AddForm(value);
            }
            else
            {
                pIVar6.files[iVar2] = value;
            }
            this.IEAIPNGEDOF = true;
        }
        return;
    }

    public void SaveLocalInfo()
    {
        string pSVar1;
        Information this_00;
        string IBCMBJBAJOD;

        if ((this.IEAIPNGEDOF) != (false))
        {
            this_00 = this.NGEFEJHDPFB;
            pSVar1 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
            IBCMBJBAJOD = Patch.Path.DATA_INFO_FILE_NAME_LOCAL;
            pSVar1 = UtilityClass.StrFormat("{0}/{1}", pSVar1, IBCMBJBAJOD);
            pSVar1 = pSVar1.Replace("\\", "/");
            this_00.SerializeToFile(pSVar1);
            this.IEAIPNGEDOF = false;
        }
        return;
    }

    public int CompareVersions(string IDCEJLPDKJH, string CLCNGAKLFAB)
    {
        int iVar1;
        int iVar2;
        char[] pCVar3;
        string[] pSVar5;
        string[] pSVar6;
        string message;
        uint uVar8;
        int iStack_34;
        int iVar7;

        iStack_34 = 0;
        pCVar3 = new char[1];
        pCVar3[0] = '.';
        pSVar5 = IDCEJLPDKJH.Split(pCVar3);
        pCVar3 = new char[1];
        pCVar3[0] = '.';
        pSVar6 = CLCNGAKLFAB.Split(pCVar3);
        if ((pSVar5) != (null))
        {
            if ((pSVar5.Length) == (3))
            {
                if ((pSVar6.Length) == (3))
                {
                    iVar7 = pSVar5.Length;
                    if ((0) < (iVar7))
                    {
                        uVar8 = 0;
                        do
                        {
                            iStack_34 = int.Parse(pSVar5[uVar8]);
                            iVar1 = int.Parse(pSVar6[uVar8]);
                            iVar2 = iStack_34 < iVar1 ? -1 : (iVar1 < iStack_34 ? 1 : 0);
                            if ((iVar2) != (0))
                            {
                                return iVar2;
                            }
                            iVar7 = pSVar5.Length;
                            uVar8 = (uVar8) + (1);
                        } while ((uVar8) < (iVar7));
                    }
                    return 0;
                }
            }
            message = UtilityClass.StrFormat("Could not determine versions. {0} | {1}", IDCEJLPDKJH, CLCNGAKLFAB);
            LogClass.DebugLogError(message, null);
            return -(2);
        }
        return 0;
    }

    public bool IsGoodsPopupImg(string IBNNNEKJJJF)
    {
        bool bVar1;
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_");
        return bVar1;
    }

    public void UnloadLoadedBundles(bool JEIHCEKBMOE)
    {
        bool uVar1;
        AssetBundle this_00;
        KeyValuePair<string, AssetBundle> auVar2;
        KeyValuePair<string, AssetBundle> local_78;
        Dictionary<string, AssetBundle>.Enumerator local_68;

        local_68 = this.AMKMNMKLAKF.GetEnumerator();
        uVar1 = local_68.MoveNext();
        while (uVar1)
        {
            auVar2 = local_68.Current;
            local_78 = auVar2;
            this_00 = local_78.Value;
            this_00.Unload(JEIHCEKBMOE);
            uVar1 = local_68.MoveNext();
        }
        this.AMKMNMKLAKF.Clear();
        return;
    }

    public bool IsDownloaderError()
    {
        return this.KJLLHFMBOAF;
    }

    public PCore()
    {
        this.NNLCFFFJBGG = new();
        this.IKFCIABKJLJ = new();
        this.AMKMNMKLAKF = new();
        this.IJODANMKBLJ = String.Empty;
    }

    public IEnumerator ReadyAssetBundls_New()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        string pSVar4;
        BundleDataManager pBVar5;
        DirectoryInfo this_00;
        FileInfo[] pFVar6;
        Dictionary<string, string> this_01;
        string arg1;
        BundleDataManager.AssetInfo pDVar8;
        string pUVar9;
        IEnumerator routine;
        Coroutine pCVar10;
        FileInfo ppFVar11;
        PCore this_02;
        List<BundleDataManager.AssetInfo> this_03;
        int iVar12;
        List<BundleDataManager.AssetInfo> this_04;
        string pSVar13;
        FileInfo pFVar14;
        uint uVar15;

        while (true)
        {
            bVar1 = false;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                iVar2 = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                this_02 = this;
                DKPPOLODFOJ = -(1);
                this_02.NNLCFFFJBGG.Clear();
                this_02.IKFCIABKJLJ.Clear();
                pSVar4 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                pSVar4 = string.Format("{0}/{1}", pSVar4, BundleDataManager.BUNDLE_DATA_FILE_NAME);
                pBVar5 = BundleDataManager.MakeByJson(pSVar4, true);
                if ((pBVar5) == (null))
                {
                    pSVar4 = UtilityClass.StrFormat("[ReadyAssetBundls_New] BundleDataManager could not convert bundle data. {0}", pSVar4);
                    UtilityClass.DeviceTestLogger(pSVar4, string.Empty);
                    routine = this_02.ReadyAssetBundls();
                    pCVar10 = this_02.StartCoroutine(routine);
                    HNDLHAEMIJF = pCVar10;
                    iVar2 = 1;
                    bVar1 = true;
                }
                else
                {
                    pSVar4 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                    this_00 = new(pSVar4);
                    pFVar6 = this_00.GetFiles();
                    this_01 = new();
                    uVar15 = 0;
                    while (true)
                    {
                        if ((pFVar6.Length) <= (uVar15))
                        {
                            break;
                        }
                        ppFVar11 = pFVar6[uVar15];
                        pSVar4 = ppFVar11.DirectoryName;
                        pFVar14 = ppFVar11;
                        arg1 = pFVar14.Name;
                        pSVar4 = string.Format("{0}/{1}", pSVar4, arg1);
                        pSVar4 = pSVar4.Replace("//", "/");
                        pUVar9 = pSVar4.Replace("\\", "/");
                        pFVar14 = ppFVar11;
                        pSVar4 = pFVar14.Name;
                        this_01.Add(pSVar4, pUVar9);
                        uVar15 = (uVar15) + (1);
                    }
                    iVar12 = 0;
                    this_04 = pBVar5.asset_list;
                    this_03 = pBVar5.scene_list;
                    while (true)
                    {
                        iVar2 = this_04.Count;
                        if ((iVar2) <= (iVar12))
                        {
                            break;
                        }
                        pDVar8 = this_04[iVar12];
                        bVar1 = this_01.ContainsKey(pDVar8.bundle_name);
                        if (bVar1)
                        {
                            bVar1 = this_02.NNLCFFFJBGG.ContainsKey(pDVar8.path);
                            pSVar4 = pDVar8.bundle_name;
                            if (bVar1)
                            {
                                pSVar13 = pDVar8.path;
                                pSVar4 = UtilityClass.StrFormat("[asset] already added to list during patch: {0}, {1}", pSVar4, pSVar13);
                                UtilityClass.DeviceTestLogger(pSVar4, string.Empty);
                            }
                            else
                            {
                                pUVar9 = this_01[pSVar4];
                                this_02.NNLCFFFJBGG.Add(pDVar8.path, pUVar9);
                            }
                        }
                        iVar12 = (iVar12) + (1);
                    }
                    iVar12 = 0;
                    while (true)
                    {
                        iVar2 = this_03.Count;
                        if ((iVar2) <= (iVar12))
                        {
                            break;
                        }
                        pDVar8 = this_03[iVar12];
                        bVar1 = this_01.ContainsKey(pDVar8.bundle_name);
                        if (bVar1)
                        {
                            bVar1 = this_02.IKFCIABKJLJ.ContainsKey(pDVar8.path);
                            pSVar4 = pDVar8.bundle_name;
                            if (bVar1)
                            {
                                pSVar13 = pDVar8.path;
                                pSVar4 = UtilityClass.StrFormat("[scene] already added to list during patch: {0}, {1}", pSVar4, pSVar13);
                                UtilityClass.DeviceTestLogger(pSVar4, string.Empty);
                            }
                            else
                            {
                                pUVar9 = this_01[pSVar4];
                                this_02.IKFCIABKJLJ.Add(pDVar8.path, pUVar9);
                            }
                        }
                        iVar12 = (iVar12) + (1);
                    }
                    bVar1 = true;
                    iVar2 = 2;
                    HNDLHAEMIJF = null;
                }
            }
            DKPPOLODFOJ = iVar2;

            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator ReadyAssetBundls()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        int MHMBALLKBJF = 0;
        string[] CNEFPHFFGDP = null;
        int MNJNOJGPCCC = 0;
        UI_Title NJCCKIOPCCF = null;

        bool bVar2;
        int iVar3;
        UIManager this_00;
        UI_Title pUVar4;
        string pSVar5;
        string[] pSVar6;
        string value;
        AssetBundle x;
        char[] pCVar8;
        string[] pSVar9;
        string pSVar10;
        int uVar11;
        int iVar12;
        Dictionary<string, string> pDVar13;
        int uVar14;
        PCore pPVar15;
        float JEFBFBMCNKI;

        while (true)
        {
            pPVar15 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                iVar12 = (MHMBALLKBJF) + (1);
                DKPPOLODFOJ = -(1);
                MHMBALLKBJF = iVar12;
                pSVar6 = CNEFPHFFGDP;
                goto joined_r0x01b59df0;
            }
            if ((DKPPOLODFOJ) != (0))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            pPVar15.NNLCFFFJBGG.Clear();
            pPVar15.IKFCIABKJLJ.Clear();
            MNJNOJGPCCC = 0;
            this_00 = UIManager.Instance;
            pUVar4 = this_00.GetCurrentMainUI() as UI_Title;
            NJCCKIOPCCF = pUVar4;
            pSVar5 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
            pSVar6 = Directory.GetFiles(pSVar5);
            CNEFPHFFGDP = pSVar6;
            iVar12 = 0;
            MHMBALLKBJF = 0;
            if ((pSVar6.Length) <= (iVar12))
            {
                yield break;
            }
        joined_r0x01b59df0:
            pSVar6 = CNEFPHFFGDP;
            uVar14 = MHMBALLKBJF;
            pSVar5 = pSVar6[uVar14].Replace("//", "/");
            value = pSVar5.Replace("\\", "/");
            pSVar5 = System.IO.Path.GetExtension(value);
            iVar3 = pSVar5.CompareTo(".ab");
            if ((iVar3) == (0))
            {
                x = AssetBundle.LoadFromFile(value);
                bVar2 = x != null;
                if (bVar2)
                {
                    pSVar6 = x.GetAllAssetNames();
                    uVar14 = 0;
                    while (true)
                    {
                        if ((pSVar6.Length) <= (uVar14))
                        {
                            break;
                        }
                        pSVar5 = pSVar6[uVar14];
                        pSVar9 = Regex.Split(pSVar5, "assets/resources/");
                        pSVar5 = pSVar9[1];
                        pCVar8 = new char[1];
                        pCVar8[0] = '.';
                        pSVar9 = pSVar5.Split(pCVar8);
                        pSVar5 = pSVar9[0];
                        bVar2 = pPVar15.NNLCFFFJBGG.ContainsKey(pSVar5);
                        if (bVar2)
                        {
                            pSVar10 = x.name;
                            pSVar5 = UtilityClass.StrFormat("[asset] already added to list: {0}, {1}", pSVar10, pSVar5);
                            UtilityClass.DeviceTestLogger(pSVar5, string.Empty);
                        }
                        else
                        {
                            pPVar15.NNLCFFFJBGG.Add(pSVar5, value);
                            MNJNOJGPCCC = (MNJNOJGPCCC) + (1);
                        }
                        uVar14 = (uVar14) + (1);
                    }
                    pSVar6 = x.GetAllScenePaths();
                    uVar14 = 0;
                    while (true)
                    {
                        if ((pSVar6.Length) <= (uVar14))
                        {
                            break;
                        }
                        pSVar5 = pSVar6[uVar14];
                        pCVar8 = new char[2];
                        uVar11 = pCVar8.Length;
                        pCVar8[0] = '/';
                        pCVar8[1] = '.';
                        pSVar9 = pSVar5.Split(pCVar8);
                        pSVar5 = pSVar9[pSVar9.Length - 2];
                        pDVar13 = pPVar15.IKFCIABKJLJ;
                        pSVar10 = pSVar5.ToLower();
                        bVar2 = pDVar13.ContainsKey(pSVar10);
                        if (bVar2)
                        {
                            pSVar10 = x.name;
                            pSVar5 = UtilityClass.StrFormat("[scene] scene already added to list: {0}, {1}", pSVar10, pSVar5);
                            UtilityClass.DeviceTestLogger(pSVar5, string.Empty);
                        }
                        else
                        {
                            pDVar13 = pPVar15.IKFCIABKJLJ;
                            pSVar5 = pSVar5.ToLower();
                            pDVar13.Add(pSVar5, value);
                            MNJNOJGPCCC = (MNJNOJGPCCC) + (1);
                        }
                        uVar14 = (uVar14) + (1);
                    }
                    x.Unload(true);
                }
                else
                {
                    pSVar5 = string.Concat("error : ", value);
                    LogClass.DebugLogError(pSVar5, null);
                }
            }
            pUVar4 = NJCCKIOPCCF;
            bVar2 = pUVar4 != null;
            if (bVar2)
            {
                pSVar6 = CNEFPHFFGDP;
                JEFBFBMCNKI = (MHMBALLKBJF) / (pSVar6.Length);
                NJCCKIOPCCF.SetLoadingProgress(JEFBFBMCNKI, ((JEFBFBMCNKI) * (0.29f)) + (0.0f));
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void ConfirmVoice()
    {
        int iVar1;
        int iVar2;
        long value;
        TableManager this_00;
        string pSVar3;
        CommonMessageBox this_01;
        string AACDGMKJPIM;
        int iStack_38;

        iVar2 = this.JKMAGJPJNDP.Count;
        if ((iVar2) < (1))
        {
            LocalPlayerData.SetData_2(LocalPlayerData.Type.DOWNLOAD_VOICE, GameDefine.DOWNLOAD_VOICE.NO.ToString());
            this.mEvent.Invoke(Patch.Enum.State.PrepareGameData, null, null, null, null, null, null);
        }
        else
        {
            value = this.JKMAGJPJNDP.TotalBytes;
            iVar2 = Convert.ToInt32(value);
            iVar1 = (iVar2) + ((1024 * 1024) - 1);
            if ((-(1)) < (iVar2))
            {
                iVar1 = iVar2;
            }
            this_00 = TableManager.Instance;
            pSVar3 = this_00.GetDescription("server_msg0032");
            iStack_38 = (iVar1) >> (0x14);
            pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_38);
            this_01 = CommonMessageBox.Instance;
            AACDGMKJPIM = String.Empty;
            this_01.ShowYesNo(pSVar3, AACDGMKJPIM, AACDGMKJPIM, (IHDIMAPMCNH) =>
            {
                string HHHAAPFAKPI;

                if ((IHDIMAPMCNH) == (UI_MessageBox.Action.OKorNO))
                {
                    HHHAAPFAKPI = GameDefine.DOWNLOAD_VOICE.NO.ToString();
                    LocalPlayerData.SetData_2(LocalPlayerData.Type.DOWNLOAD_VOICE, HHHAAPFAKPI);
                    this.mEvent.Invoke(Patch.Enum.State.PrepareGameData, null, null, null, null, null, null);
                }
                else if (IHDIMAPMCNH == UI_MessageBox.Action.Yes)
                {
                    HHHAAPFAKPI = GameDefine.DOWNLOAD_VOICE.YES.ToString();
                    LocalPlayerData.SetData_2(LocalPlayerData.Type.DOWNLOAD_VOICE, HHHAAPFAKPI);
                    this.StartVoicePatch();
                }
                return;
            });
        }
        return;
    }

    public IEnumerator CheckPatchInfo(string serverPatchVersion)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        List<FileInfo> LKCCKDOBMFE = new();

        bool bVar1;
        int iVar2;
        string pSVar3;
        IEnumerator pIVar4;
        Coroutine pCVar5;
        Information this_00;
        Form pFVar6;
        List<FileInfo> FNCCAKMIHGB;
        PCore this_01;
        PatchEventReceiver this_02;
        int iVar10;
        long iStack_70;
        int iStack_64;

        
        while (true)
        {
            iVar10 = DKPPOLODFOJ;
            this_01 = this;
            if ((iVar10) == (2))
            {
                DKPPOLODFOJ = -(1);
                if ((this_01.GCDENIJIPHK) == (false))
                {
                    var pMVar9 = LKCCKDOBMFE;
                    UnnecessaryFiles(pMVar9);
                    this_00 = this_01.GetValidPatchInfo();
                    bVar1 = this_00.HasPatchFiles;
                    if (bVar1)
                    {
                        bVar1 = EditorGameOption.IsShowLog;
                        if (bVar1)
                        {
                            pSVar3 = serverPatchVersion;
                            var pMVar9_s = UPVersionInfo.ClientPatchVersion;
                            bVar1 = pSVar3 == pMVar9_s;
                            if (bVar1)
                            {
                                iVar10 = 0;
                                while (true)
                                {
                                    iVar2 = this_00.Count;
                                    if ((iVar2) <= (iVar10))
                                    {
                                        break;
                                    }
                                    iStack_64 = iVar10;
                                    pFVar6 = this_00[iVar10];
                                    pSVar3 = pFVar6.mName;
                                    pFVar6 = this_00[iVar10];
                                    iStack_70 = pFVar6.mSize;
                                    pSVar3 = UtilityClass.StrFormat("patch file {0}. {1}({2}) ", iStack_64.ToString(), pSVar3, iStack_70.ToString());
                                    UtilityClass.DeviceTestLogger(pSVar3, string.Empty);
                                    iVar10 = (iVar10) + (1);
                                }
                            }
                        }
                        this_02 = this_01.mEvent;
                        iStack_70 = this_00.TotalBytes;
                        this_02.Invoke(Patch.Enum.State.Ready, iStack_70, null, null, null, null, null);
                    }
                    else
                    {
                        UtilityClass.DeviceTestLogger("No patch files in patch bundle!", string.Empty);
                        this_01.PrepareGameDataToUseAssetBundleFiles();
                    }
                }
            }
            else if (iVar10 == 1)
            {
                DKPPOLODFOJ = -(1);
                if ((this_01.GCDENIJIPHK) == (false))
                {
                    this_01.BKNEEJLOMCN = new();
                    this_01.JKMAGJPJNDP = new();
                    FNCCAKMIHGB = new();
                    LKCCKDOBMFE = FNCCAKMIHGB;
                    pIVar4 = this_01.CheckValidPatch(serverPatchVersion, this_01.BKNEEJLOMCN, this_01.JKMAGJPJNDP, FNCCAKMIHGB);
                    pCVar5 = this_01.StartCoroutine(pIVar4);
                    HNDLHAEMIJF = pCVar5;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (iVar10 == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_01) != (null))
                {
                    this_01.IJODANMKBLJ = serverPatchVersion;
                    pSVar3 = Application.version;
                    pSVar3 = UtilityClass.StrFormat("Application Version : {0}", pSVar3);
                    UtilityClass.DeviceTestLogger(pSVar3, string.Empty);
                    pSVar3 = UtilityClass.StrFormat("Server Patch Version : {0}", serverPatchVersion);
                    UtilityClass.DeviceTestLogger(pSVar3, string.Empty);
                    pSVar3 = UPVersionInfo.ClientPatchVersion;
                    pSVar3 = UtilityClass.StrFormat("Client Patch Version : {0}", pSVar3);
                    UtilityClass.DeviceTestLogger(pSVar3, string.Empty);
                    pIVar4 = this_01.CheckPatchVersionList(serverPatchVersion);
                    pCVar5 = this_01.StartCoroutine(pIVar4); 
                    HNDLHAEMIJF = pCVar5;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator CheckPatchVersionList(string serverPatchVersion)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        string pSVar3;
        string pSVar4;
        IEnumerator routine;
        Coroutine pCVar5;
        int iVar6;
        PCore this_00;

        while (true)
        {
            bVar1 = false;
            if ((DKPPOLODFOJ) == (1))
            {
                iVar6 = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = this;
                pSVar3 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                bVar1 = Directory.Exists(pSVar3);
                if (!(bVar1))
                {
                    pSVar3 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                    Directory.CreateDirectory(pSVar3);
                }
                pSVar3 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                pSVar4 = string.Concat(serverPatchVersion, Patch.Path.VERSION_INDEX_FILE_EXTENSION);
                pSVar3 = string.Format("{0}/{1}", pSVar3, pSVar4);
                var method_00 = pSVar3.Replace("\\", "/");
    
                pSVar3 = Patch.Path.CDN_VERSION_INDEX_PATH;
                pSVar4 = string.Concat(serverPatchVersion, Patch.Path.VERSION_INDEX_FILE_EXTENSION);
                pSVar3 = System.IO.Path.Combine(pSVar3, pSVar4);
                pSVar3 = pSVar3.Replace("\\", "/");
    
                routine = this_00.DownloadFile(pSVar3, method_00);
                pCVar5 = this_00.StartCoroutine(routine);
                HNDLHAEMIJF = pCVar5;
                iVar6 = 1;
                bVar1 = true;
            }
            DKPPOLODFOJ = iVar6;

            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public IEnumerator DownloadFile(string url, string output_path)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        WWW JHIOLEAGGEG = null;

        bool bVar1;
        int uVar2;
        string pSVar3;
        FileStream this_00;
        byte[] pBVar4;
        WWW this_01;
        CommonMessageBox this_02;
        TableManager this_03;
        PCore pPVar11;
        string AHFAENKFOJE;

        while (true)
        {
            pPVar11 = this;
            if ((DKPPOLODFOJ) == (0))
            {
                DKPPOLODFOJ = -(1);
                pPVar11.GCDENIJIPHK = false;
                pSVar3 = url;
                this_01 = new(pSVar3);
                bVar1 = true;
                JHIOLEAGGEG = this_01;
                HNDLHAEMIJF = this_01;
                DKPPOLODFOJ = 1;
            }
            else if (DKPPOLODFOJ == 1)
            {
                DKPPOLODFOJ = -(3);
                pSVar3 = JHIOLEAGGEG.error;
                bVar1 = string.IsNullOrEmpty(pSVar3);
                if (bVar1)
                {
                    pSVar3 = output_path;
                    this_00 = new(pSVar3, FileMode.Create, FileAccess.Write);
                    pBVar4 = JHIOLEAGGEG.bytes;
                    uVar2 = JHIOLEAGGEG.bytesDownloaded;
                    this_00.Write(pBVar4, 0, uVar2);
                    this_00.Close();
                }
                else
                {
                    LogClass.DebugLogError($"Error during patch download from {JHIOLEAGGEG.url}: {JHIOLEAGGEG.error}", this);
                    pPVar11.GCDENIJIPHK = true;
                    pSVar3 = String.Empty;
                    this_02 = CommonMessageBox.Instance;
                    this_03 = TableManager.Instance;
                    var method_00 = this_03.GetDescription("common_msg0057");
                    AHFAENKFOJE = String.Empty;
                    this_02.ShowOk(method_00, pSVar3, AHFAENKFOJE, (PIMCCONDLBI) =>
                    {
                        UPSceneManager.Instance.GameStart(true);
                    });
                }
                JHIOLEAGGEG.Dispose();
                bVar1 = false;
                JHIOLEAGGEG = null;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public void UnnecessaryFiles(List<FileInfo> FNCCAKMIHGB)
    {
        int iVar1;
        FileInfo pDVar2;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = FNCCAKMIHGB.Count;
            if ((iVar1) <= (index))
            {
                GC.Collect();
                return;
            }
            pDVar2 = FNCCAKMIHGB[index];
            if ((pDVar2) == (null))
            {
                break;
            }
            pDVar2.Delete();
            index = (index) + (1);
        }
    }

    public IEnumerator CheckValidPatch(string patch_index, Information valid_patch_info, Information valid_patch_info_voice, List<FileInfo> unnecessaryFiles)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        string FFEKDDIJALJ = null;

        bool bVar1;
        bool bVar3;
        int iVar4;
        SystemLanguage MHNIKAMKINO;
        string pSVar6;
        IEnumerator routine;
        Information pIVar8;
        Coroutine pCVar9;
        DirectoryInfo this_00;
        bool uVar10;
        FileInfo[] collection;
        TableManager this_02;
        Form pFVar14;
        Form pFVar15;
        FileInfo pFVar16;
        Form pPVar17;
        List<FileInfo> pOVar12;
        FileInfo pDVar18;
        string ppSVar21;
        PCore this_03;
        string path2;
        List<FileInfo> pLVar22;
        List<FileInfo> this_04;
        int iVar24;
        List<Form> pLVar25;
        List<FileInfo> pLVar26;
        GameDefine.VoiceControl GVar29;

        while (true)
        {
            this_03 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((this_03.GCDENIJIPHK) == (false))
                {
                    pIVar8 = Information.DeserializeFromFile(FFEKDDIJALJ);
                    this_03.FHBPENELEHB = pIVar8;
                    bVar3 = (this_03.NGEFEJHDPFB) == (null);
                    if (bVar3)
                    {
                        this_03.NGEFEJHDPFB = new();
                    }
                    pSVar6 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                    this_00 = new(pSVar6);
                    uVar10 = this_00.Exists;
                    if (!uVar10)
                    {
                        pSVar6 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                        Directory.CreateDirectory(pSVar6);
                    }
                    pOVar12 = new();
                    collection = this_00.GetFiles();
                    pOVar12.AddRange(collection);
                    iVar24 = 0;
                    while (true)
                    {
                        pLVar22 = pOVar12;
                        iVar4 = pLVar22.Count;
                        if ((iVar4) <= (iVar24))
                        {
                            break;
                        }
                        pLVar25 = this_03.FHBPENELEHB.files;
                        var pSVar6_fo = pLVar25.Find((LBMMGPPOFME) => pOVar12[iVar24].Name.Equals(LBMMGPPOFME.mName));
                        if ((pSVar6_fo) == (null))
                        {
                            pLVar22 = pOVar12;
                            pDVar18 = pLVar22[iVar24];
                            pSVar6 = pDVar18.Name;
                            bVar1 = pSVar6.Equals(Patch.Path.DATA_INFO_FILE_NAME_LOCAL);
                            if (!(bVar1))
                            {
                                pLVar26 = unnecessaryFiles;
                                pLVar22 = pOVar12;
                                pDVar18 = pLVar22[iVar24];
                                pLVar26.Add(pDVar18);
                            }
                        }
                        iVar24 = iVar24 + 1;
                    }
                    if (bVar3)
                    {
                        iVar24 = 0;
                        while (true)
                        {
                            iVar4 = pOVar12.Count;
                            if ((iVar4) <= (iVar24))
                            {
                                break;
                            }
                            pDVar18 = pOVar12[iVar24];
                            pSVar6 = pDVar18.Name;
                            pSVar6 = System.IO.Path.GetExtension(pSVar6);
                            iVar4 = pSVar6.CompareTo(".idx");
                            if ((iVar4) != (0))
                            {
                                pDVar18 = pOVar12[iVar24];
                                pSVar6 = pDVar18.Name;
                                pSVar6 = System.IO.Path.GetExtension(pSVar6);
                                iVar4 = pSVar6.CompareTo(".inf");
                                if ((iVar4) != (0))
                                {
                                    pIVar8 = this_03.NGEFEJHDPFB;
                                    pFVar16 = pOVar12[iVar24];
                                    pIVar8.AddFileInfo(pFVar16, string.Empty, null);
                                    this_03.IEAIPNGEDOF = true;
                                }
                            }
                            iVar24 = (iVar24) + (1);
                        }
                    }
                    else
                    {
                        iVar24 = 0;
                        while (true)
                        {
                            iVar4 = this_03.NGEFEJHDPFB.Count;
                            if ((iVar4) <= (iVar24))
                            {
                                break;
                            }
                            this_04 = pOVar12;
                            var pSVar6_fi = this_04.Find((LBMMGPPOFME) => LBMMGPPOFME.Name.CompareTo(NGEFEJHDPFB[iVar24].mName) == 0);
                            if ((pSVar6_fi) == (null))
                            {
                                pLVar25 = this_03.NGEFEJHDPFB.files;
                                pLVar25.RemoveAt(iVar24);
                                iVar24 = iVar24 - 1;
                            }
                            iVar24 = iVar24 + (1);
                        }
                        iVar24 = 0;
                        while (true)
                        {
                            pLVar22 = pOVar12;
                            iVar4 = pLVar22.Count;
                            if ((iVar4) <= (iVar24))
                            {
                                break;
                            }
                            pLVar22 = pOVar12;
                            pDVar18 = pLVar22[iVar24];
                            pSVar6 = pDVar18.Name;
                            pSVar6 = System.IO.Path.GetExtension(pSVar6);
                            iVar4 = pSVar6.CompareTo(".idx");
                            if ((iVar4) != (0))
                            {
                                pLVar22 = pOVar12;
                                pDVar18 = pLVar22[iVar24];
                                pSVar6 = pDVar18.Name;
                                pSVar6 = System.IO.Path.GetExtension(pSVar6);
                                iVar4 = pSVar6.CompareTo(".inf");
                                if ((iVar4) != (0))
                                {
                                    if ((this_03.NGEFEJHDPFB) != (null))
                                    {
                                        // TODO: this is really complicated. come back to it.
                                        // FUN_01b59004 thru to Application_get_systemLanguage call
                                        // i ripped this implementation out of old (non-auto) csdp, it is likely wrong.
                                        if (NGEFEJHDPFB.files.Find(x => x.mName.CompareTo(pDVar18.Name) == 0) == null)
                                            NGEFEJHDPFB.AddFileInfo(pDVar18, patch_index, null);
                                        IEAIPNGEDOF = true;
                                    }
                                }
                            }
                            iVar24 = iVar24 + (1);
                        }
                    }
                    MHNIKAMKINO = Application.systemLanguage;
                    this_02 = TableManager.Instance;
                    GVar29 = this_02.GetVoiceControl(MHNIKAMKINO);
                    var pLVar22_s = new List<string>();
                    iVar24 = 0;
                    do
                    {
                        iVar4 = this_03.FHBPENELEHB.Count;
                        if ((iVar4) <= (iVar24))
                        {
                            iVar24 = 0;
                            while (true)
                            {
                                iVar4 = pLVar22_s.Count;
                                if ((iVar4) <= (iVar24))
                                {
                                    if ((this_03.IEAIPNGEDOF) == (false))
                                    {
                                        yield break;
                                    }
                                    this_03.SaveLocalInfo();
                                    yield break;
                                }
                                pIVar8 = this_03.NGEFEJHDPFB;
                                var pDVar18_s = pLVar22_s[iVar24];
                                if ((pIVar8) == (null))
                                {
                                    break;
                                }
                                pIVar8.Remove(pDVar18_s);
                                iVar24 = (iVar24) + (1);
                                this_03.IEAIPNGEDOF = true;
                            }
                        }
                        pLVar25 = this_03.NGEFEJHDPFB.files;
                        pFVar14 = pLVar25.Find((LBMMGPPOFME) => LBMMGPPOFME.mName.CompareTo(FHBPENELEHB[iVar24].mName) == 0);
                        if ((pFVar14) == (null))
                        {
                            pFVar14 = this_03.FHBPENELEHB[iVar24];
                            bVar3 = pFVar14.mName.Contains("__voice__");
                            if (bVar3)
                            {
                                if ((GVar29.mDownload_voice) == GameDefine.eDOWNLOAD_VOICE.JPN)
                                {
                                    pFVar14 = this_03.FHBPENELEHB[iVar24];
                                    pSVar6 = pFVar14.mName;
                                    ppSVar21 = "__voice__jpn";
                                }
                                else
                                {
                                    if ((GVar29.mDownload_voice) != GameDefine.eDOWNLOAD_VOICE.KOR)
                                    {
                                        iVar24 = iVar24 + (1);
                                        continue;
                                    }
                                    pFVar14 = this_03.FHBPENELEHB[iVar24];
                                    pSVar6 = pFVar14.mName;
                                    ppSVar21 = "__voice__kor";
                                }
                                bVar3 = pSVar6.Contains(ppSVar21);
                                if (!(bVar3))
                                {
                                    iVar24 = iVar24 + (1);
                                    continue;
                                }
                                pIVar8 = valid_patch_info_voice;
                            }
                            else
                            {
                                pPVar17 = this_03.FHBPENELEHB[iVar24];
                                bVar3 = IsGoodsPopupImg(pPVar17.mName);
                                if (bVar3)
                                {
                                    pPVar17 = this_03.FHBPENELEHB[iVar24];
                                    bVar3 = IsValidGoodsPopupImg(pPVar17.mName);
                                    if (!(bVar3))
                                    {
                                        iVar24 = iVar24 + (1);
                                        continue;
                                    }
                                }
                                pIVar8 = valid_patch_info;
                            }
                            var pMVar7 = this_03.FHBPENELEHB[iVar24];
                            pIVar8.AddForm(pMVar7);
                        }
                        else
                        {
                            pFVar15 = this_03.FHBPENELEHB[iVar24];
                            bVar3 = pFVar14.Equals(pFVar15);
                            if (!(bVar3))
                            {
                                pSVar6 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                                pSVar6 = string.Format("{0}/{1}", pSVar6, pFVar14.mName);
                                pLVar26 = unnecessaryFiles;
                                pFVar16 = new(pSVar6);
                                pLVar26.Add(pFVar16);
                                pFVar14 = this_03.FHBPENELEHB[iVar24];
                                pLVar22_s.Add(pFVar14.mName);
                                pFVar14 = this_03.FHBPENELEHB[iVar24];
                                bVar3 = pFVar14.mName.Contains("__voice__");
                                if (bVar3)
                                {
                                    if ((GVar29.mDownload_voice) == GameDefine.eDOWNLOAD_VOICE.JPN)
                                    {
                                        pFVar14 = this_03.FHBPENELEHB[iVar24];
                                        pSVar6 = pFVar14.mName;
                                        ppSVar21 = "__voice__jpn";
                                    }
                                    else
                                    {
                                        if ((GVar29.mDownload_voice) != GameDefine.eDOWNLOAD_VOICE.KOR)
                                        {
                                            iVar24 = iVar24 + (1);
                                            continue;
                                        }
                                        pFVar14 = this_03.FHBPENELEHB[iVar24];
                                        pSVar6 = pFVar14.mName;
                                        ppSVar21 = "__voice__kor";
                                    }
                                    bVar3 = pSVar6.Contains(ppSVar21);
                                    if (!(bVar3))
                                    {
                                        iVar24 = iVar24 + (1);
                                        continue;
                                    }
                                    pIVar8 = valid_patch_info_voice;
                                }
                                else
                                {
                                    pPVar17 = this_03.FHBPENELEHB[iVar24];
                                    bVar3 = IsGoodsPopupImg(pPVar17.mName);
                                    if (bVar3)
                                    {
                                        pPVar17 = this_03.FHBPENELEHB[iVar24];
                                        bVar3 = IsValidGoodsPopupImg(pPVar17.mName);
                                        if (!(bVar3))
                                        {
                                            iVar24 = iVar24 + (1);
                                            continue;
                                        }
                                    }
                                    pIVar8 = valid_patch_info;
                                }
                                var pMVar7 = this_03.FHBPENELEHB[iVar24];
                                pIVar8.AddForm(pMVar7);
                                iVar24 = iVar24 + (1);
                                continue;
                            }
                            pFVar15 = this_03.FHBPENELEHB[iVar24];
                            pFVar14.mHash128 = pFVar15.mHash128;
                        }
                        iVar24 = iVar24 + (1);
                    } while (true);
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pSVar6 = Patch.Path.DOWNLOAD_ARCHIVE_FULL_PATH;
                pSVar6 = string.Format("{0}/{1}{2}", pSVar6, patch_index, ".inf");
                var pMVar7 = pSVar6.Replace("\\", "/");
                FFEKDDIJALJ = pMVar7;
                pSVar6 = Patch.Path.CDN_VERSION_INDEX_PATH;
                path2 = patch_index;
                pSVar6 = System.IO.Path.Combine(pSVar6, path2);
                pSVar6 = string.Format("{0}/{1}", pSVar6, Patch.Path.DATA_INFO_FILE_NAME);
                pMVar7 = null;
                pSVar6 = pSVar6.Replace("\\", "/");
                routine = this_03.DownloadFile(pSVar6, FFEKDDIJALJ);
                pCVar9 = this_03.StartCoroutine(routine);
                HNDLHAEMIJF = pCVar9;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public bool IsValidGoodsPopupImg(string IBNNNEKJJJF)
    {
        bool bVar1;
        GameInfo pGVar2;
        string pSVar3;
        string pSVar5;

        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_kor");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.Korean.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_zhcn");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.ChineseSimplified.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_zhtw");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.ChineseTraditional.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_eng");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.English.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_jpn");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.Japanese.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true; 
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_frn");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.French.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_ger");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.German.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_tha");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.Thai.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_esp");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.Spanish.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_prt");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.Portuguese.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        bVar1 = IBNNNEKJJJF.Contains("atlas_sg_rus");
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pSVar3 = pGVar2.CurrentLanguage;
            pSVar5 = GameDefine.ELANGUAGE_TYPE.Russian.ToString();
            bVar1 = pSVar3 == pSVar5;
            if (bVar1)
            {
                return true;
            }
        }
        return false;
    }

}
