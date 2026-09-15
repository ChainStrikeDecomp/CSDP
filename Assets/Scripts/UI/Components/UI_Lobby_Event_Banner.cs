using hive;
using MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using static EventDelegate;
using static HiveV4Info;
using static UPResourceManager;

public class UI_Lobby_Event_Banner : MonoBehaviour
{
    private const int KLGHDNBNLEO = 2;
    private List<HiveV4Info.BandBanner> IOMABNNEMMN;
    private int MFLECCKFAAK;
    private GameObject LIMLDLCKINB;
    private GameObject AOLBIDOEIIH;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pGVar2 = pTVar1.gameObject;
        this.LIMLDLCKINB = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scrollview");
        pGVar2 = pTVar1.gameObject;
        this.AOLBIDOEIIH = pGVar2;
        this.LIMLDLCKINB.SetActive(false);
        this.AOLBIDOEIIH.SetActive(false);
        return;
    }

    public void OnEnable()
    {
        int iVar1;
        IEnumerator routine;

        if ((this.IOMABNNEMMN) != (null))
        {
            iVar1 = this.IOMABNNEMMN.Count;
            if ((iVar1) != (0))
            {
                this.CreateBannerList();
                return;
            }
        }
        routine = this.LoadBannerInfo();
        this.StartCoroutine(routine);
        return;
    }

    public void CreateBannerList()
    {
        bool bVar1;
        UI_Lobby_Event_Banner this_00;
        Transform pTVar2;
        UI_Lobby_Event_Banner_ScrollView this_01;
        GameObject pGVar3;
        GameObject this_03;
        List<BandBanner> NHMKJALDAOK;

        this_00 = this;
        if ((this.IOMABNNEMMN) == (null))
        {
            return;
        }
        this_00.BadgeCheck(this.IOMABNNEMMN);
        this.AOLBIDOEIIH.SetActive(true);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview");
        this_01 = pTVar2.GetComponent<UI_Lobby_Event_Banner_ScrollView>();
        bVar1 = this_01 == null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Scrollview");
            pGVar3 = pTVar2.gameObject;
            this_01 = pGVar3.AddComponent<UI_Lobby_Event_Banner_ScrollView>();
        }
        NHMKJALDAOK = this.IOMABNNEMMN;
        this_01.Init(NHMKJALDAOK, this.SetBanner, true, null, 0);
        this_03 = this.LIMLDLCKINB;
        pGVar3 = this_01.gameObject;
        bVar1 = pGVar3.activeSelf;
        this_03.SetActive(bVar1);
        return;
    }


    public IEnumerator LoadBannerInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        SystemLanguage AHKBKODAAAJ;
        byte bVar1;
        bool bVar2;
        int iVar3;
        HIVE_SERVER HVar4;
        ZoneType ZVar5;
        string pSVar6;
        string json;
        Dictionary<string, object> this_00;
        object pUVar7;
        GameInfo this_01;
        object pOVar8;
        JSONObject this_02;
        JSONObject pJVar11;
        Account pHVar12;
        Encoding pEVar14;
        byte[] postData;
        WWW this_03;
        List<object> CLGKDKHODFH;
        List<BandBanner> pLVar17;
        UI_Lobby_Event_Banner this_04;
        string ppSVar18;
        int iStack_74;

        WWW JHIOLEAGGEG = null;

        while (true)
        {
            this_04 = this;
            if ((DKPPOLODFOJ) == (0))
            {
                DKPPOLODFOJ = -(1);
                this_01 = GameInfo.Instance;
                pSVar6 = this_01.CurrentLanguage;
                pOVar8 = Enum.Parse(typeof(SystemLanguage), pSVar6);
                AHKBKODAAAJ = (SystemLanguage)pOVar8;
                HiveV4Info.UpdateBandBanners(null);
                this_04.IOMABNNEMMN = null;
                bVar2 = EditorGameOption.IsValid_HiveModule;
                if (!(bVar2))
                {
                    yield break;
                }
                this_04.MFLECCKFAAK = (this_04.MFLECCKFAAK) + (1);
                this_02 = new();
                pJVar11 = new();
                pJVar11.AddField_5("uid", string.Empty);
                pHVar12 = HiveV4Info.Player;
                pJVar11.AddField_3("vid", pHVar12.ID);
                pHVar12 = HiveV4Info.Player;
                pJVar11.AddField_5("did", pHVar12.DID);
                HVar4 = HiveV4Info.HiveServerType;
                pSVar6 = HVar4.ToString();
                pJVar11.AddField_5("world", pSVar6);
                pSVar6 = UtilityClass.GetSystemLanguage_To_ISO639Code(AHKBKODAAAJ);
                if ((pJVar11) != (null))
                {
                    pJVar11.AddField_5("language", pSVar6);
                    this_02.AddField_6("user", pJVar11);
                    pJVar11 = new();
                    pSVar6 = Application.identifier;
                    pJVar11.AddField_5("appid", pSVar6);
                    pSVar6 = UPVersionInfo.AppVersion;
                    pJVar11.AddField_5("app_version", pSVar6);
                    this_02.AddField_6("game", pJVar11);
                    pJVar11 = new();
                    pJVar11.AddField_5("type_camp", "event");
                    pJVar11.AddField_5("type_banner", "small");
                    this_02.AddField_6("promotion", pJVar11);
                    pSVar6 = this_02.ToString();
                    UtilityClass.DeviceTestLogger("Load Banner Infos", pSVar6);
                    ZVar5 = EditorGameOption.HiveServerZoneType;
                    ppSVar18 = "https://sandbox-promotion.qpyou.cn/api/banner";
                    if ((ZVar5) != (ZoneType.SANDBOX))
                    {
                        ZVar5 = EditorGameOption.HiveServerZoneType;
                        if ((ZVar5) != (ZoneType.TEST))
                        {
                            ppSVar18 = "https://promotion.qpyou.cn/api/banner";
                        }
                    }
#if CSDP_EXTEND_URLS
                    ppSVar18 = DecompDefine.Instance.GetPromotionUrl("banner");
#endif
                    pSVar6 = ppSVar18;
                    pEVar14 = Encoding.UTF8;
                    var uVar15 = this_02.ToString();
                    postData = pEVar14.GetBytes(uVar15);
                    this_03 = new(pSVar6, postData);
                    JHIOLEAGGEG = this_03;
                    HNDLHAEMIJF = this_03;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((DKPPOLODFOJ) != (1))
            {
                yield break;
            }
            DKPPOLODFOJ = -(3);
            pSVar6 = JHIOLEAGGEG.error;
            bVar2 = string.IsNullOrEmpty(pSVar6);
            if (!(bVar2))
            {
                UtilityClass.DeviceTestLogger("Failed Load Banner Infos. WWW error", JHIOLEAGGEG.error);
                if ((this_04.IOMABNNEMMN) == (null))
                {
                    JHIOLEAGGEG.Dispose();
                    yield break;
                }
                JHIOLEAGGEG.Dispose();
                JHIOLEAGGEG = null;
                yield break;
            }
            pSVar6 = String.Empty;
            json = JHIOLEAGGEG.text;
            this_00 = Json.Deserialize(json) as Dictionary<string, object>;
            var uStack_70 = 0;
            bVar2 = this_00.ContainsKey("result_code");
            if (bVar2)
            {
                pUVar7 = this_00["result_code"];
                iVar3 = Convert.ToInt32(pUVar7);
                uStack_70 = iVar3;
            }
            bVar2 = this_00.ContainsKey("result_message");
            if (bVar2)
            {
                pUVar7 = this_00["result_message"];
                pSVar6 = Convert.ToString(pUVar7);
            }
            bVar2 = this_00.ContainsKey("count");
            if (bVar2)
            {
                pUVar7 = this_00["count"];
                iVar3 = Convert.ToInt32(pUVar7);
            }
            else
            {
                iVar3 = 0;
            }
            var uStack_68 = uStack_70;
            iStack_74 = iVar3;
            var method_00 = UtilityClass.StrFormat("result_code({0}), result_message({1}), count({2}) ", uStack_68, pSVar6, iStack_74);
            UtilityClass.DeviceTestLogger("Load Banner Infos", method_00);
            if ((uStack_70) != (200))
            {
                method_00 = Inlined.FUN_024e61d4(uStack_70);
                UtilityClass.DeviceTestLogger("Failed Load Banner Infos. Hive response error", method_00);
                if ((this_04.IOMABNNEMMN) == (null))
                {
                    JHIOLEAGGEG.Dispose();
                    yield break;
                }
                JHIOLEAGGEG.Dispose();
                JHIOLEAGGEG = null;
                yield break;
            }
            if (((0) < (iVar3)) && this_00.ContainsKey("banner"))
	        {
                CLGKDKHODFH = this_00["banner"] as List<object>;
                HiveV4Info.UpdateBandBanners(CLGKDKHODFH);
            }
            pLVar17 = HiveV4Info.GetLobbyBandBanners();
            this_04.IOMABNNEMMN = pLVar17;
            this_04.CreateBannerList();
            if ((this_04.IOMABNNEMMN) == (null))
            {
                JHIOLEAGGEG.Dispose();
                yield break;
            }
            JHIOLEAGGEG.Dispose();
            JHIOLEAGGEG = null;
            yield break;
        }
    }

    public void BadgeCheck(List<BandBanner> GKGMEONIFJP)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        string pSVar4;
        char[] separator;
        string[] pSVar6;
        List<string> this_00;
        string pDVar7;
        StringBuilder this_01;
        int index;
        uint uVar8;
        BandBanner HStack_98;

        pSVar4 = LocalPlayerData.GetString(LocalPlayerData.Type.LOBBY_EVENT_BANNER_BADGE);
        separator = new char[1];
        separator[0] = '|';
        pSVar6 = pSVar4.Split(separator);
        this_00 = new();
        uVar8 = 0;
        while (true)
        {
            if ((pSVar6.Length) <= (uVar8))
            {
                break;
            }
            this_00.Add(pSVar6[uVar8]);
            uVar8 = (uVar8) + (1);
        }
        iVar2 = this_00.Count;
        do
        {
            iVar2 = (iVar2) + (-(1));
            if ((iVar2) < (0))
            {
                iVar3 = this_00.Count;
                if ((0) < (iVar3))
                {
                    this_01 = new();
                    iVar2 = 0;
                    while (true)
                    {
                        iVar3 = this_00.Count;
                        if ((iVar3) <= (iVar2))
                        {
                            break;
                        }
                        pDVar7 = this_00[iVar2];
                        this_01.Append(pDVar7);
                        iVar3 = this_00.Count;
                        if ((iVar2) != ((iVar3) + (-(1))))
                        {
                            this_01.Append("|");
                        }
                        iVar2 = (iVar2) + (1);
                    }
                    pSVar4 = this_01.ToString();
                    LocalPlayerData.SetData_2(LocalPlayerData.Type.LOBBY_EVENT_BANNER_BADGE, pSVar4);
                }
                return;
            }
            index = 0;
            do
            {
                iVar3 = GKGMEONIFJP.Count;
                if ((iVar3) <= (index))
                {
                    this_00.RemoveAt(iVar2);
                    break;
                }
                pDVar7 = this_00[iVar2];
                HStack_98 = GKGMEONIFJP[index];
                bVar1 = pDVar7.Equals(HStack_98.link);
                index = (index) + (1);
            } while (!(bVar1));
        } while (true);
    }

    public void SetBanner(GameObject KPABBBGBLAP, BandBanner DFAAMFBNMDF)
    {
        bool bVar1;
        UIButton pUVar2;
        UI_Lobby_Event_Banner_GridItem this_02;

        var banner = DFAAMFBNMDF;
        pUVar2 = KPABBBGBLAP.GetComponent<UIButton>();
        var GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            BandBanner HStack_a0;

            HStack_a0 = banner;
            this.ClickBanner(KPABBBGBLAP, HStack_a0);
            return;
        });
        var pUVar2_1 = KPABBBGBLAP.GetComponent<UI_Lobby_Event_Banner_GridItem>();
        var pOStack_c0 = banner;
        pUVar2_1.LJDKHLPGINF = pOStack_c0;
        this_02 = KPABBBGBLAP.GetComponent<UI_Lobby_Event_Banner_GridItem>();
        bVar1 = this.FindBannerLink(pOStack_c0);
        this_02.ShowBadge(!bVar1);
        return;
    }

    public void ClickBanner(GameObject KPABBBGBLAP, BandBanner DFAAMFBNMDF)
    {
        bool bVar1;
        int iVar2;
        DateTime t2;
        DateTime DVar3;
        List<BandBanner> pLVar4;
        UI_Lobby_Event_Banner_GridItem pUVar5;
        string LPBKKHLHGLP;
        GameObject this_00;
        BandBanner HStack_80;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (!(bVar1))
        {
            return;
        }
        t2 = ServerTimeInfo.TempGetServerTime();
        DVar3 = Inlined.FUN_01c33d30(DFAAMFBNMDF);
        iVar2 = DateTime.Compare(DVar3, t2);
        if ((iVar2) < (1))
        {
            DVar3 = Inlined.FUN_01c33d9c(DFAAMFBNMDF);
            iVar2 = DateTime.Compare(DVar3, t2);
            if ((-(1)) < (iVar2))
            {
                pUVar5 = KPABBBGBLAP.GetComponent<UI_Lobby_Event_Banner_GridItem>();
                this_00 = pUVar5.ENEKFMAFFDB;
                bVar1 = this_00.activeSelf;
                if (bVar1)
                {
                    HStack_80 = DFAAMFBNMDF;
                    this.AddBannerLink(HStack_80);
                    this_00.SetActive(false);
                }
                LPBKKHLHGLP = Inlined.FUN_01c358cc(DFAAMFBNMDF);
                HiveV4Info.CustomWebView_1(LPBKKHLHGLP, PromotionCustomType.DIRECT);
                return;
            }
        }
        pLVar4 = HiveV4Info.GetLobbyBandBanners();
        this.IOMABNNEMMN = pLVar4;
        this.CreateBannerList();
        return;
    }

    public void AddBannerLink(BandBanner DFAAMFBNMDF)
    {
        string pSVar1;
        char[] separator;
        string[] pSVar3;
        string IBCMBJBAJOD;

        pSVar1 = LocalPlayerData.GetString(LocalPlayerData.Type.LOBBY_EVENT_BANNER_BADGE);
        separator = new char[1];
        separator[0] = '|';
        if ((pSVar1) != (null))
        {
            pSVar3 = pSVar1.Split(separator);
            if ((pSVar3) != (null))
            {
                if ((pSVar3.Length) == (0))
                {
                    pSVar1 = DFAAMFBNMDF.link;
                }
                else
                {
                    pSVar1 = LocalPlayerData.GetString(LocalPlayerData.Type.LOBBY_EVENT_BANNER_BADGE);
                    IBCMBJBAJOD = DFAAMFBNMDF.link;
                    pSVar1 = UtilityClass.StrFormat("{0}|{1}", pSVar1, IBCMBJBAJOD);
                }
                LocalPlayerData.SetData_2(LocalPlayerData.Type.LOBBY_EVENT_BANNER_BADGE, pSVar1);
                return;
            }
        }
    }

    public bool FindBannerLink(BandBanner DFAAMFBNMDF)
    {
        bool bVar1;
        string this_00;
        char[] separator;
        string[] pSVar3;
        uint uVar4;

        this_00 = LocalPlayerData.GetString(LocalPlayerData.Type.LOBBY_EVENT_BANNER_BADGE);
        separator = new char[1];
        separator[0] = ',';
        if ((this_00) != (null))
        {
            pSVar3 = this_00.Split(separator);
            uVar4 = 0;
            while (true)
            {
                if ((pSVar3.Length) <= (uVar4))
                {
                    return false;
                }
                if ((pSVar3[uVar4]) == (null))
                {
                    break;
                }
                bVar1 = pSVar3[uVar4].Equals(DFAAMFBNMDF.link);
                uVar4 = (uVar4) + (1);
                if (bVar1)
                {
                    return true;
                }
            }
        }
        return false;
    }
}