using Newtonsoft.Json.Linq;
using Patch;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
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

    private event PatchEventReceiver BGOCKDHIHLA
    {
        add
        {
            this.mEvent += value;
            return;
        }
        remove
        {
            this.mEvent -= value;
            return;
        }
    }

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
        this_00.SendPacket<HttpData_CheckPatch>(BMNGCPCMGPJ, PCore__CheckPatch_b__21_0, false);
        return;
    }

    private void PCore__CheckPatch_b__21_0(Dictionary<string, object> dictionary)
    {
        throw new NotImplementedException();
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
        pSVar2 = string.Concat(pSVar2, "/total");
        this_00 = AssetBundle.LoadFromFile(pSVar2);
        this.MLALJJFMGHC = this_00;
        pAVar3 = this_00.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
        this.OAFNIOJDFNH = pAVar3;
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
        GameDefine.eDOWNLOAD_VOICE auVar13;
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
                LocalPlayerData.SetData_2(LocalPlayerData.Type.DOWNLOAD_VOICE, GameDefine.eDOWNLOAD_VOICE.KOR.ToString());
            }
            auVar12 = new();
            pSVar4 = LocalPlayerData.GetString(LocalPlayerData.Type.DOWNLOAD_VOICE);
            pOVar5 = System.Enum.Parse(typeof(GameDefine.eDOWNLOAD_VOICE), pSVar4);
            auVar13 = (GameDefine.eDOWNLOAD_VOICE) pOVar5;
            if (auVar13 == GameDefine.eDOWNLOAD_VOICE.KOR)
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
                x = BundleUtil.LoadAsset<UnityEngine.Object>(pUVar4, pSVar6[(((pSVar6.Length) << (0x20)) + (-(0x100000000))) >> (0x20)]);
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
        object this_00;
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
                            UtilityClass.DeviceTestLogger("patch downloader file error", pSVar3);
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
}
