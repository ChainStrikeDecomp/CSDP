using hive;
using MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static EventDelegate;
using static HiveV4Info;
using static UPResourceManager;

[CanBack]
public class UI_Popup_Event : BaseSubUI
{
    private const int KLGHDNBNLEO = 2;
    private Transform JJMOAMBLDHO;
    private UI_UPGridReuse OKANNJAGFLH;
#if CSDP_BUNDLES_AS_TEXT
    private List<GameDefineExtend.EventBannerObj> IOMABNNEMMN;
#else
    private List<HiveV4Info.BandBanner> IOMABNNEMMN;
#endif
    private int MFLECCKFAAK;

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        IEnumerator routine;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        List<EventDelegate> pLVar7;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background");
        this.JJMOAMBLDHO = pTVar1;
        this.MFLECCKFAAK = 0;
        pTVar1 = pTVar1.Find("Group_Event_list/Scroll View/Grid");
        var pUVar2_1 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar2_1;
        pUVar2_1.InitSlots<Component>(this.InitSlots);
#if CSDP_BUNDLES_AS_TEXT
        this.IOMABNNEMMN = TableManager.Instance.GetActiveEventBanners();
        pUVar2_1.UpdateSlotDatas(this.IOMABNNEMMN.Count);
#else
        routine = this.LoadBannerInfo();
        this.StartCoroutine(routine);
#endif
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Btn_Attend");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, this.ClickAttend);
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, this.ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("Title/Label_Title");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("lobby_0010");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("event_popup_01");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("event_popup_01");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Btn_Attend/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("login_reward_001_enter");
        pUVar4.text = pSVar6;
        return;
    }

    public void ClickAttend()
    {
        NetworkManager this_00;
        HttpData_AttendanceReward BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_AttendanceReward>(BMNGCPCMGPJ, (IHDIMAPMCNH) =>
        {
            bool bVar2;
            int KMJIGEAELGD;
            GameInfo this_00;
            object value;
            UIManager this_01;
            UI_Login_Reward_Popup this_02;
            string LHHOMOBODPM;
            int iStack_24;

            this_00 = GameInfo.Instance;
            this_00.IsReceivedDailyReward = true;
            value = IHDIMAPMCNH["day"];
            KMJIGEAELGD = Convert.ToInt32(value);
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Login_Reward_Popup) as UI_Login_Reward_Popup;
            bVar2 = this_02 != null;
            if (bVar2)
            {
                if (KMJIGEAELGD != 0 && KMJIGEAELGD < 29)
                {
                    if ((this_02) != (null))
                    {
                        this_02.Show(KMJIGEAELGD, false);
                        return;
                    }
                }
                iStack_24 = KMJIGEAELGD;
                LHHOMOBODPM = UtilityClass.StrFormat("ì??ë²?ì??ì?? ì£¼ë?? ì?¼ì?¼ ë³´ì?? ì ?ë³´ê°? ì??ëª»ë??ì??ì?µë??ë?¤. acquired_id:{0}", iStack_24);
                UtilityClass.DeviceTestLogger(LHHOMOBODPM, string.Empty);
            }
            return;
        }, true);
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Event);
        return;
    }

#if CSDP_BUNDLES_AS_TEXT

    public void InitSlots(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        var banner = this.IOMABNNEMMN[IDMNGAEOCBB];
        var button = KPABBBGBLAP.GetComponent<UIButton>();
        EventDelegate.Set(button.onClick, () =>
        {
            this.ClickBanner(banner);
            return;
        });

        var background = KPABBBGBLAP.transform.Find("Background").GetComponent<UISprite>();
        var icon = KPABBBGBLAP.transform.Find("Icon").GetComponent<UISprite>();
        var title = KPABBBGBLAP.transform.Find("Title").GetComponent<UILabel>();
        var subtitle = KPABBBGBLAP.transform.Find("Subtitle").GetComponent<UILabel>();
        var remain = KPABBBGBLAP.transform.Find("Remain").GetComponent<UILabel>();

        title.text = TableManager.Instance.GetDescription(banner.titleStr);
        title.gradientTop = banner.titleGradientTop;
        title.gradientBottom = banner.titleGradientBottom;
        title.effectStyle = UILabel.Effect.Outline;
        title.effectDistance = new(2, 2);

        UIUtilityClass.SetSprite(banner.backgroundRes, background);

        if (banner.descriptionStr == "0")
        {
            subtitle.gameObject.SetActive(false);
            title.bottomAnchor.absolute = -120;
        }
        else
        {
            subtitle.text = TableManager.Instance.GetDescription(banner.descriptionStr);
        }

        if (banner.iconRes == "0")
        {
            icon.gameObject.SetActive(false);
        }
        else
        {
            UIUtilityClass.SetSprite(banner.iconRes, icon);
        }

        SetRemainTime(remain, banner.endsAt);

        return;
    }

    private void SetRemainTime(UILabel label, long time)
    {
        var d1 = DateTimeOffset.FromUnixTimeSeconds(time).UtcDateTime;
        var d2 = DateTimeOffset.FromUnixTimeSeconds(ServerTimeInfo.TempGetUnixTimeStamp()).UtcDateTime;
        var diff = d1 - d2;
        var ticks = diff.Ticks;
        if ((ticks) <= 0)
        {
            label.text = "Ended - claim rewards";
        }
        else if (diff.Days > 0)
        {
            label.text = $"{diff.Days} day(s) remaining";
        }
        else
        {
            var uStack_4c = Inlined.FUN_00fafb78(diff);
            var uStack_50 = Inlined.FUN_00fafbc0(diff);
            var uStack_54 = Inlined.FUN_00fafc08(diff);
            label.text = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", uStack_4c, uStack_50, uStack_54);
        }
    }

    public void ClickBanner(GameDefineExtend.EventBannerObj banner)
    {
        var view = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_EventView) as UI_EventView;
        view.SetData(banner);
    }

#else
    public void InitSlots(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        UIButton pUVar1;
        string NEDBIDMHJIO;

        var pMStack_78 = this.IOMABNNEMMN[IDMNGAEOCBB];
        var banner = pMStack_78;
        pUVar1 = KPABBBGBLAP.GetComponent<UIButton>();
        var GKMEFHBPPKM = pUVar1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            BandBanner HStack_a0;

            HStack_a0 = banner;
            this.ClickBanner(HStack_a0);
            return;
        });
        var pUVar1_1 = KPABBBGBLAP.GetComponent<DownloadTexture>();
        NEDBIDMHJIO = Inlined.FUN_01c358d4(banner);
        pUVar1_1.Load(NEDBIDMHJIO);
        return;
    }

    public IEnumerator LoadBannerInfo()
    {

        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        SystemLanguage AHKBKODAAAJ;
        bool bVar3;
        int iVar4;
        HIVE_SERVER HVar5;
        ZoneType ZVar6;
        int NFCBLLCLGHM;
        string pSVar7;
        string pSVar8;
        Dictionary<string, object> this_00;
        object pUVar9;
        GameInfo this_01;
        object pOVar10;
        SystemLanguage pSVar12;
        JSONObject this_02;
        JSONObject pJVar13;
        Account pHVar14;
        Encoding pEVar16;
        byte[] postData;
        WWW this_03;
        List<object> CLGKDKHODFH;
        List<BandBanner> this_04;
        CommonMessageBox pCVar20;
        TableManager pTVar21;
        string ppSVar22;
        UI_UPGridReuse this_06;
        int iStack_74;

        WWW JHIOLEAGGEG = null;

        while (true)
        {
            if ((DKPPOLODFOJ) == (0))
            {
                DKPPOLODFOJ = -(1);
                this_01 = GameInfo.Instance;
                pSVar7 = this_01.CurrentLanguage;
                pOVar10 = Enum.Parse(typeof(SystemLanguage), pSVar7);
                pSVar12 = (SystemLanguage) pOVar10;
                AHKBKODAAAJ = pSVar12;
                HiveV4Info.UpdateBandBanners(null);
                this.IOMABNNEMMN = null;
                bVar3 = EditorGameOption.IsValid_HiveModule;
                if (!(bVar3))
                {
                    yield break;
                }
                MFLECCKFAAK = (MFLECCKFAAK) + (1);
                this_02 = new();
                pJVar13 = new();
                pJVar13.AddField_5("uid", string.Empty);
                pHVar14 = HiveV4Info.Player;
                pJVar13.AddField_3("vid", pHVar14.ID);
                pHVar14 = HiveV4Info.Player;
                pJVar13.AddField_5("did", pHVar14.DID);
                HVar5 = HiveV4Info.HiveServerType;
                pSVar7 = HVar5.ToString();
                pJVar13.AddField_5("world", pSVar7);
                pSVar7 = UtilityClass.GetSystemLanguage_To_ISO639Code(AHKBKODAAAJ);
                pJVar13.AddField_5("language", pSVar7);
                this_02.AddField_6("user", pJVar13);
                pJVar13 = new();
                pSVar7 = Application.identifier;
                pJVar13.AddField_5("appid", pSVar7);
                pSVar7 = UPVersionInfo.AppVersion;
                pJVar13.AddField_5("app_version", pSVar7);
                this_02.AddField_6("game", pJVar13);
                pJVar13 = new();
                if ((pJVar13) != (null))
                {
                    pJVar13.AddField_5("type_camp", "event");
                    pJVar13.AddField_5("type_banner", "small");
                    this_02.AddField_6("promotion", pJVar13);
                    pSVar7 = this_02.ToString();
                    UtilityClass.DeviceTestLogger("Load Banner Infos", pSVar7);
                    ZVar6 = EditorGameOption.HiveServerZoneType;
                    ppSVar22 = "https://sandbox-promotion.qpyou.cn/api/banner";
                    if ((ZVar6) != (ZoneType.SANDBOX))
                    {
                        ZVar6 = EditorGameOption.HiveServerZoneType;
                        if ((ZVar6) != (ZoneType.TEST))
                        {
                            ppSVar22 = "https://promotion.qpyou.cn/api/banner";
                        }
                    }
                    pSVar7 = ppSVar22;
                    pEVar16 = Encoding.UTF8;
                    var uVar17 = this_02.ToString();
                    postData = pEVar16.GetBytes(uVar17);
                    this_03 = new(pSVar7, postData);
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
            pSVar7 = JHIOLEAGGEG.error;
            bVar3 = string.IsNullOrEmpty(pSVar7);
            if (!(bVar3))
            {
                UtilityClass.DeviceTestLogger("Failed Load Banner Infos. WWW error", JHIOLEAGGEG.error);
                if ((this.IOMABNNEMMN) != (null))
                {
                    JHIOLEAGGEG.Dispose();
                    JHIOLEAGGEG = null;
                    yield break;
                }
                if ((this.MFLECCKFAAK) < (3))
                {
                    pCVar20 = CommonMessageBox.Instance;
                    pTVar21 = TableManager.Instance;
                    var pMVar19_00 = pTVar21.GetDescription("common_msg0003");
                    pSVar7 = String.Empty;
                    pTVar21 = TableManager.Instance;
                    pSVar8 = pTVar21.GetDescription("common0003");
                    pCVar20.ShowYesNo(pMVar19_00, pSVar7, pSVar8, (PIMCCONDLBI) =>
                    {
                        IEnumerator routine;
                        if ((PIMCCONDLBI) == (UI_MessageBox.Action.Yes))
                        {
                            routine = this.LoadBannerInfo();
                            this.StartCoroutine(routine);
                            return;
                        }
                        return;
                    });
                }
                else
                {
                    pCVar20 = CommonMessageBox.Instance;
                    pTVar21 = TableManager.Instance;
                    var pMVar19_00 = pTVar21.GetDescription("common_msg0019");
                    pSVar7 = String.Empty;
                    pTVar21 = TableManager.Instance;
                    pSVar8 = pTVar21.GetDescription("common0003");
                    pCVar20.ShowOk(pMVar19_00, pSVar7, pSVar8, null);
                }
                JHIOLEAGGEG.Dispose();
                yield break;
            }
            pSVar7 = String.Empty;
            pSVar8 = JHIOLEAGGEG.text;
            this_00 = Json.Deserialize(pSVar8) as Dictionary<string, object>;
            bVar3 = this_00.ContainsKey("result_code");
            var uStack_70 = 0;
            if (bVar3)
            {
                pUVar9 = this_00["result_code"];
                iVar4 = Convert.ToInt32(pUVar9);
                uStack_70 = iVar4;
            }
            bVar3 = this_00.ContainsKey("result_message");
            if (bVar3)
            {
                pUVar9 = this_00["result_message"];
                pSVar7 = Convert.ToString(pUVar9);
            }
            bVar3 = this_00.ContainsKey("count");
            if (bVar3)
            {
                pUVar9 = this_00["count"];
                iVar4 = Convert.ToInt32(pUVar9);
            }
            else
            {
                iVar4 = 0;
            }
            iStack_74 = iVar4;
            var pMVar19 = UtilityClass.StrFormat("result_code({0}), result_message({1}), count({2}) ", uStack_70, pSVar7, iStack_74);
            UtilityClass.DeviceTestLogger("Load Banner Infos", pMVar19);
            if ((uStack_70) != (200))
            {
                pMVar19 = Inlined.FUN_024e61d4(uStack_70);
                UtilityClass.DeviceTestLogger("Failed Load Banner Infos. Hive response error", pMVar19);
                if ((this.IOMABNNEMMN) != (null))
                {
                    JHIOLEAGGEG.Dispose();
                    JHIOLEAGGEG = null;
                    yield break;
                }
                if ((this.MFLECCKFAAK) < (3))
                {
                    pCVar20 = CommonMessageBox.Instance;
                    pTVar21 = TableManager.Instance;
                    pMVar19 = pTVar21.GetDescription("common_msg0003");
                    pSVar7 = String.Empty;
                    pTVar21 = TableManager.Instance;
                    pSVar8 = pTVar21.GetDescription("common0003");
                    pCVar20.ShowYesNo(pMVar19, pSVar7, pSVar8, (PIMCCONDLBI) =>
                    {
                        IEnumerator routine;
                        if ((PIMCCONDLBI) == (UI_MessageBox.Action.Yes))
                        {
                            routine = this.LoadBannerInfo();
                            this.StartCoroutine(routine);
                            return;
                        }
                        return;
                    });
                }
                else
                {
                    pCVar20 = CommonMessageBox.Instance;
                    pTVar21 = TableManager.Instance;
                    pMVar19 = pTVar21.GetDescription("common_msg0019");
                    pSVar7 = String.Empty;
                    pTVar21 = TableManager.Instance;
                    pSVar8 = pTVar21.GetDescription("common0003");
                    pCVar20.ShowOk(pMVar19, pSVar7, pSVar8, null);
                }
                JHIOLEAGGEG.Dispose();
                yield break;
            }
            if (((0) < (iVar4)) && this_00.ContainsKey("banner"))
	        {
                CLGKDKHODFH = this_00["banner"] as List<object>;
                HiveV4Info.UpdateBandBanners(CLGKDKHODFH);
            }
            this_04 = HiveV4Info.GetBandBanners();
            this.IOMABNNEMMN = this_04;
            if ((this_04) != (null))
            {
                this_06 = this.OKANNJAGFLH;
                NFCBLLCLGHM = this_04.Count;
                this_06.UpdateSlotDatas(NFCBLLCLGHM);
            }
            if ((this.IOMABNNEMMN) != (null))
            {
                JHIOLEAGGEG.Dispose();
                JHIOLEAGGEG = null;
                yield break;
            }
            if ((this.MFLECCKFAAK) < (3))
            {
                pCVar20 = CommonMessageBox.Instance;
                pTVar21 = TableManager.Instance;
                pMVar19 = pTVar21.GetDescription("common_msg0003");
                pSVar7 = String.Empty;
                pTVar21 = TableManager.Instance;
                pSVar8 = pTVar21.GetDescription("common0003");
                pCVar20.ShowYesNo(pMVar19, pSVar7, pSVar8, (PIMCCONDLBI) =>
                {
                    IEnumerator routine;
                    if ((PIMCCONDLBI) == (UI_MessageBox.Action.Yes))
                    {
                        routine = this.LoadBannerInfo();
                        this.StartCoroutine(routine);
                        return;
                    }
                    return;
                });
            }
            else
            {
                pCVar20 = CommonMessageBox.Instance;
                pTVar21 = TableManager.Instance;
                pMVar19 = pTVar21.GetDescription("common_msg0019");
                pSVar7 = String.Empty;
                pTVar21 = TableManager.Instance;
                pSVar8 = pTVar21.GetDescription("common0003");
                pCVar20.ShowOk(pMVar19, pSVar7, pSVar8, null);
            }
            JHIOLEAGGEG.Dispose();
            yield break;
        }
    }

    public void ClickBanner(BandBanner DFAAMFBNMDF)
    {
        bool bVar1;
        int iVar2;
        DateTime t2;
        DateTime DVar3;
        List<BandBanner> this_00;
        string LPBKKHLHGLP;
        UI_UPGridReuse this_01;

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
                LPBKKHLHGLP = Inlined.FUN_01c358cc(DFAAMFBNMDF);
                HiveV4Info.CustomWebView_1(LPBKKHLHGLP, PromotionCustomType.DIRECT);
                return;
            }
        }
        this_00 = HiveV4Info.GetBandBanners();
        this_01 = this.OKANNJAGFLH;
        this.IOMABNNEMMN = this_00;
        iVar2 = this_00.Count;
        this_01.UpdateSlotDatas(iVar2);
        return;
    }
#endif


}