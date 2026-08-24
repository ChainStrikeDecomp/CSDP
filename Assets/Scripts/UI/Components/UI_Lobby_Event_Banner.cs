using MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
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
}