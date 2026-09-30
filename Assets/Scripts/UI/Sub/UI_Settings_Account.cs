using hive;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static hive.AuthV4;
using static HiveV4Info;
using static UPResourceManager;

[CanBack]
public class UI_Settings_Account : BaseSubUI
{
    private Dictionary<AuthV4.ProviderType, IDPObject> ODNLKDKBCIA;

    private class IDPObject
    {
        private GameObject PKINAHBMCLA;
        private GameObject CEAKCLDANCE;
        private GameObject DCBHMGNABJK;

        public IDPObject(Transform GFEELOADGKL, string MKADJALBKND, string KOCIEHJGKKM, Callback IMMKEIJDGMD)
        {
            Transform pTVar1;
            GameObject pGVar2;
            UILabel this_00;

            pTVar1 = GFEELOADGKL.Find(MKADJALBKND);
            pGVar2 = pTVar1.gameObject;
            this.PKINAHBMCLA = pGVar2;
            pTVar1 = pGVar2.transform;
            pTVar1 = pTVar1.Find("Toggle_Btn/Checkmark");
            pGVar2 = pTVar1.gameObject;
            this.CEAKCLDANCE = pGVar2;
            pTVar1 = this.PKINAHBMCLA.transform;
            pTVar1 = pTVar1.Find("Text");
            this_00 = pTVar1.GetComponent<UILabel>();
            this_00.text = KOCIEHJGKKM;
            pTVar1 = this.PKINAHBMCLA.transform;
            pTVar1 = pTVar1.Find("Toggle_Btn");
            var pUVar2 = pTVar1.GetComponent<UIButton>();
            var GKMEFHBPPKM = pUVar2.onClick;
            EventDelegate.Set(GKMEFHBPPKM, IMMKEIJDGMD);
            var pTVar3 = PKINAHBMCLA.transform;
            pTVar3 = pTVar3.Find("Dim_FaceBook");
            if (pTVar3 != null)
            {
                DCBHMGNABJK = pTVar3.gameObject;
                DCBHMGNABJK.SetActive(false);
            }

            this.SetActive(false, false);
            return;
        }

        public void SetActive(bool PDGPAHHFJCA, bool LOKAGMIKOAB)
        {
            bool bVar1;
            GameObject x;
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.PKINAHBMCLA;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, PDGPAHHFJCA);
            x = this.DCBHMGNABJK;
            bVar1 = x != null;
            if (bVar1)
            {
                this.DCBHMGNABJK.SetActive(LOKAGMIKOAB);
                return;
            }
            return;
        }

        public void UpdateState(bool NBNACMOKGHF)
        {
            bool bVar1;
            GameObject BGPFPBHEKJL;
            bVar1 = this.PKINAHBMCLA.activeSelf;
            if (bVar1)
            {
                BGPFPBHEKJL = this.CEAKCLDANCE;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, NBNACMOKGHF);
                return;
            }
            return;
        }
    }

    public void Init()
    {
        bool bVar1;
        bool bVar2;
        ProviderType AVar3;
        int iVar4;
        IDPObject pUVar6;

        HiveV4Info.UpdatePlayer();
        var auStack_b8 = this.ODNLKDKBCIA.GetEnumerator();
        var pDStack_80 = auStack_b8;
        while (true)
        {
            var uVar5 = pDStack_80.MoveNext();
            if (!uVar5)
            {
                pDStack_80.Dispose();
                return;
            }
            var auStack_90 = pDStack_80.Current;
            AVar3 = auStack_90.Key;
            bVar1 = HiveV4Info.IsProvidedType(AVar3);
            bVar2 = HiveV4Info.IsIP_China;
            if (bVar2)
            {
                auStack_90 = pDStack_80.Current;
                iVar4 = (int)auStack_90.Key;
                if ((iVar4) == (2))
                {
                    auStack_90 = pDStack_80.Current;
                    pUVar6 = auStack_90.Value;
                    pUVar6.SetActive(true, true);
                }
                else
                {
                    auStack_90 = pDStack_80.Current;
                    pUVar6 = auStack_90.Value;
                    pUVar6.SetActive(bVar1, false);
                }
            }
            else
            {
                auStack_90 = pDStack_80.Current;
                pUVar6 = auStack_90.Value;
                pUVar6.SetActive(bVar1, false);
            }
            auStack_90 = pDStack_80.Current;
            pUVar6 = auStack_90.Value;
            auStack_90 = pDStack_80.Current;
            AVar3 = auStack_90.Key;
            bVar1 = HiveV4Info.IsConnected(AVar3);
            if ((pUVar6) == (null))
            {
                break;
            }
            pUVar6.UpdateState(bVar1);
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager pTVar2;
        string pSVar3;
        UIButton pUVar4;
        IDPObject pUVar5;
        List<EventDelegate> GKMEFHBPPKM;
        Dictionary<ProviderType, IDPObject> pDVar8;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Title/Label_Title");
        this_00 = pTVar1.GetComponent<UILabel>();
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("server_msg0020");
        this_00.text = pSVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Btn_Exit");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar4.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Account);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Grid");
        pDVar8 = this.ODNLKDKBCIA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("game_option_008");
        pUVar5 = new(pTVar1, "Hive", pSVar3, () =>
        {
            this.OnChangeConnectionState(AuthV4.ProviderType.HIVE);
            return;
        });
        pDVar8[ProviderType.HIVE] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("title0009");
        pUVar5 = new(pTVar1, "Facebook", pSVar3, () =>
        {
            this.OnChangeConnectionState(AuthV4.ProviderType.FACEBOOK);
            return;
        });
        pDVar8[ProviderType.FACEBOOK] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("title0011");
        pUVar5 = new(pTVar1, "Google", pSVar3, () =>
        {
            this.OnChangeConnectionState(AuthV4.ProviderType.GOOGLE);
            return;
        });
        pDVar8[ProviderType.GOOGLE] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("title0010");
        pUVar5 = new(pTVar1, "IOS", pSVar3, () =>
        {
            this.OnChangeConnectionState(AuthV4.ProviderType.APPLE);
            return;
        });
        pDVar8[ProviderType.APPLE] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pUVar5 = new(pTVar1, "Apple", "Sign in with Apple", () =>
        {
            this.OnChangeConnectionState(AuthV4.ProviderType.SIGNIN_APPLE);
            return;
        });
        pDVar8[ProviderType.SIGNIN_APPLE] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pUVar5 = new(pTVar1, "Unity", "Sign in with Unity", () =>
        {
            this.OnChangeConnectionState(AuthV4.ProviderType.UNITY);
            return;
        });
        pDVar8[ProviderType.UNITY] = pUVar5;
        return;
    }

    public UI_Settings_Account()
    {
        Dictionary<ProviderType, IDPObject> this_00;

        this_00 = new();
        this.ODNLKDKBCIA = this_00;
        return;
    }

    public void OnChangeConnectionState(ProviderType OMFLOJFMKNO)
    {
        ProviderType OMFLOJFMKNO_00;
        bool bVar1;
        int iVar2;
        NetworkManager this_01;
        TableManager pTVar3;
        CommonMessageBox this_02;
        string pSVar4;
        string ppSVar7;

        var type = OMFLOJFMKNO;
        this_01 = NetworkManager.Instance;
        bVar1 = this_01.CheckNetworkState();
        if (bVar1)
        {
            OMFLOJFMKNO_00 = type;
            bVar1 = HiveV4Info.IsConnected(OMFLOJFMKNO_00);
            if (!(bVar1))
            {
                this.Connect(type);
                return;
            }
            pTVar3 = TableManager.Instance;
            bVar1 = pTVar3.IsBlockedFunctionControl("5002001");
            if (bVar1)
            {
                this_02 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                ppSVar7 = "game_option_099";
            }
            else
            {
                iVar2 = HiveV4Info.ConnectedIDPCount;
                if ((0) < (iVar2))
                {
                    iVar2 = HiveV4Info.ConnectedIDPCount;
                    if (iVar2 == 1)
                    {
                        this_02 = CommonMessageBox.Instance;
                        pTVar3 = TableManager.Instance;
                        var pSVar11 = pTVar3.GetDescription("game_option_101");
                        this_02.ShowOk(pSVar11, string.Empty, string.Empty, null);
                        return;
                    }
                    this_02 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    var pSVar1 = pTVar3.GetDescription("game_option_069");
                    pSVar4 = type.ToString();
                    var AACDGMKJPIM = UtilityClass.StrFormat("[{0}]", pSVar4);
                    var AHFAENKFOJE = pTVar3.GetDescription("common0003");
                    this_02.ShowYesNo(pSVar1, AACDGMKJPIM, AHFAENKFOJE, (UI_MessageBox.Action PIMCCONDLBI) =>
                    {
                        if ((PIMCCONDLBI) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this.DisConnect(type);
                        return;
                    });
                    return;
                }
                pSVar4 = type.ToString();
                UtilityClass.DeviceTestLogger("[ì?¤ë¥?] ì?°ê²°ë?? IDPê°? ì??ë??ë?° í?´ì ?ë¥¼ ì??ë??í??ë?¤!", pSVar4);
                this_02 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                ppSVar7 = "game_option_102";
            }
        }
        else
        {
            this_02 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            ppSVar7 = "common_msg0022";
        }
        pSVar4 = pTVar3.GetDescription(ppSVar7);
        this_02.ShowOk(pSVar4, string.Empty, string.Empty, null);
        return;
    }

    public void Connect(ProviderType OMFLOJFMKNO)
    {
        ProviderType NCPMFIEDBCB;
        string pSVar2;
        PlayerInfo this_01;
        string MOBPMGIGFHI;
        
        var type = OMFLOJFMKNO;
        pSVar2 = type.ToString();
        UtilityClass.DeviceTestLogger("try to change connection state", pSVar2);
        this.StopAllCoroutines();
        this_01 = AuthV4.getPlayerInfo();
        if ((this_01) == (null))
        {
            pSVar2 = "ì?°ë??ì??ë??. í??ë ?ì?´ì?´ ì ?ë³´ê°? ì??ë?¤.";
            MOBPMGIGFHI = "player_info is null";
        }
        else
        {
            MOBPMGIGFHI = this_01.toString();
            pSVar2 = "ì?°ë??ì??ë??. í??ë ?ì?´ì?´ ì ?ë³´ê°? ì??ë?¤.";
        }
        UtilityClass.DeviceTestLogger(pSVar2, MOBPMGIGFHI);
        NCPMFIEDBCB = type;
        AuthV4.connect(NCPMFIEDBCB, (ResultAPI NOOCCCJJMLB, PlayerInfo BCGJELBANGE) =>
        {
            int iVar1;
            bool bVar3;
            string pSVar5;
            CommonMessageBox pCVar6;
            Account pHVar8;
            NetworkManager this_01;
            HttpData_GetUserInfoByPlayerId this_02;
            TableManager pTVar9;
            string AACDGMKJPIM;
            string ppSVar11;
            int piVar12;
            int piVar13;
            int iStack_54;

            piVar13 = (int)type;
            iStack_54 = piVar13;
            pSVar5 = NOOCCCJJMLB.toString();
            pSVar5 = UtilityClass.StrFormat_1("Type({0}) - {1}", iStack_54, pSVar5);
            UtilityClass.DeviceTestLogger("idp connect result", pSVar5);
            bVar3 = NOOCCCJJMLB.isSuccess();
            if (bVar3)
            {
                this.UpdateSync();
                pCVar6 = CommonMessageBox.Instance;
                pSVar5 = type.ToString();
                if ((pCVar6) != (null))
                {
                    pCVar6.ShowDebug("ê³?ì ? ì?°ë??ì?? ì?±ê³µí??ì??ì?µë??ë?¤.", pSVar5);
                    return;
                }
            }
            piVar12 = (int)NOOCCCJJMLB.errorCode;
            iVar1 = piVar12;
            if ((iVar1) == (-(3)))
            {
                pCVar6 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                ppSVar11 = "server_msg0038";
            }
            else if (iVar1 == -6)
            {
                if ((piVar13) != (8))
                {
                    return;
                }
                pCVar6 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                ppSVar11 = "game_option_071";
            }
            else
            {
                if ((iVar1) == (-(0xb)))
                {
                    if ((BCGJELBANGE) != (null))
                    {
                        var pOVar10 = BCGJELBANGE.playerId;
                        var used_pid = pOVar10;
                        pHVar8 = HiveV4Info.Player;
                        pSVar5 = Inlined.FUN_024e6cc8(pHVar8.ID);
                        UtilityClass.DeviceTestLogger("í??ì?¬ player id", pSVar5);
                        pSVar5 = Inlined.FUN_024e6cc8(BCGJELBANGE.playerId);
                        UtilityClass.DeviceTestLogger("ì?´ì ? player id", pSVar5);
                        this_01 = NetworkManager.Instance;
                        pOVar10 = used_pid;
                        this_02 = new(pOVar10);
                        if ((this_01) != (null))
                        {
                            this_01.SendPacket<HttpData_GetUserInfoByPlayerId>(this_02, (Dictionary<string, object> IHDIMAPMCNH) =>
                            {
                                bool bVar2;
                                int FFKGAOKGKID;
                                int FFKGAOKGKID_00;
                                Dictionary<string, object> this_00;
                                CommonMessageBox pCVar3;
                                TableManager pTVar4;
                                string pSVar5;
                                object pUVar6;
                                JSONObject this_01;
                                string pSVar7;
                                JSONObject this_02;
                                string ppSVar9;
                                long piVar10;

                                UtilityClass.DeviceTestLogger("HttpData_GetUserInfoByPlayerId ì??ë?µ", string.Empty);
                                if ((IHDIMAPMCNH) == (null))
                                {
                                    pCVar3 = CommonMessageBox.Instance;
                                    ppSVar9 = "HttpData_GetUserInfoByPlayerId dataê°? nullì?´ë?¤";
                                }
                                else
                                {
                                    bVar2 = IHDIMAPMCNH.ContainsKey("user_info");
                                    if (bVar2)
                                    {
                                        this_00 = IHDIMAPMCNH["user_info"] as Dictionary<string, object>;
                                        if (this_00 != null)
                                        {
                                            pSVar5 = "unknown";
                                            bVar2 = this_00.ContainsKey("nickname");
                                            if (bVar2)
                                            {
                                                pUVar6 = this_00["nickname"];
                                                pSVar5 = Convert.ToString(pUVar6);
                                            }
                                            bVar2 = this_00.ContainsKey("level");
                                            if (bVar2)
                                            {
                                                pUVar6 = this_00["level"];
                                                FFKGAOKGKID = Convert.ToInt32(pUVar6);
                                            }
                                            else
                                            {
                                                FFKGAOKGKID = 0;
                                            }
                                            bVar2 = IHDIMAPMCNH.ContainsKey("gold");
                                            if (bVar2)
                                            {
                                                pUVar6 = IHDIMAPMCNH["gold"];
                                                FFKGAOKGKID_00 = Convert.ToInt32(pUVar6);
                                            }
                                            else
                                            {
                                                FFKGAOKGKID_00 = 0;
                                            }
                                            this_01 = new();
                                            piVar10 = used_pid;
                                            this_01.AddField_3("player_id", piVar10);
                                            pSVar7 = Inlined.FUN_024e6cc8(piVar10);
                                            UtilityClass.DeviceTestLogger("ë³´ë?¸ player_id", pSVar7);
                                            this_02 = new();
                                            pTVar4 = TableManager.Instance;
                                            pSVar7 = pTVar4.GetDescription("common2017");
                                            this_02.AddField_3(pSVar7, piVar10);
                                            pTVar4 = TableManager.Instance;
                                            pSVar7 = pTVar4.GetDescription("common2018");
                                            this_02.AddField_2(pSVar7, FFKGAOKGKID_00);
                                            pTVar4 = TableManager.Instance;
                                            pSVar7 = pTVar4.GetDescription("common2019");
                                            this_02.AddField_2(pSVar7, FFKGAOKGKID);
                                            pTVar4 = TableManager.Instance;
                                            pSVar7 = pTVar4.GetDescription("common2020");
                                            this_02.AddField_5(pSVar7, pSVar5);
                                            this_01.AddField_6("game_data", this_02);
                                            AuthV4.showConflictSelection(null, this_01, this.onAuthV4ShowConflictSelection);
                                            return;
                                        }
                                        pCVar3 = CommonMessageBox.Instance;
                                        pTVar4 = TableManager.Instance;
                                        pSVar5 = pTVar4.GetDescription("server_msg0042");
                                        pCVar3.ShowOk(pSVar5, string.Empty, string.Empty, null);
                                        AuthV4.resolveConflict((ResultAPI PIMCCONDLBI) =>
                                        {
                                            string LHHOMOBODPM;
                                            LHHOMOBODPM = PIMCCONDLBI.toString();
                                            UtilityClass.DeviceTestLogger(LHHOMOBODPM, string.Empty);
                                            return;
                                        });
                                        return;
                                    }
                                    pCVar3 = CommonMessageBox.Instance;
                                    ppSVar9 = "ì¶©ë??ì?´ ë°?ì??í??ì§?ë§? ê²?ì??ì??ë²?ì??ì?? ì? ì ?ì ?ë³´ë¥¼ ì£¼ì§? ì??ì??ì?? ì?¤í?µ!";
                                }
                                pCVar3.ShowDebug(ppSVar9, string.Empty);
                                return;
                            }, false);
                            return;
                        }
                    }
                    pCVar6 = CommonMessageBox.Instance;
                    AACDGMKJPIM = BCGJELBANGE.toString();
                    pSVar5 = "ê³?ì ? ì¶©ë?? ì²?ë¦¬ ì?¤í?µ";
                    pCVar6.ShowOk(pSVar5, AACDGMKJPIM, string.Empty, null);
                    return;
                }
                if ((iVar1) != (-(5)))
                {
                    pCVar6 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar5 = pTVar9.GetDescription("server_msg0041");
                    AACDGMKJPIM = type.ToString();
                    pCVar6.ShowOk(pSVar5, AACDGMKJPIM, string.Empty, null);
                    return;
                }
                pCVar6 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                ppSVar11 = "common_msg0022";
            }
            pSVar5 = pTVar9.GetDescription(ppSVar11);
            AACDGMKJPIM = string.Empty;
            pCVar6.ShowOk(pSVar5, AACDGMKJPIM, string.Empty, null);
            return;
        });
        return;
    }

    public void DisConnect(ProviderType OMFLOJFMKNO)
    {
        ProviderType NCPMFIEDBCB;
        string MOBPMGIGFHI;

        var type = OMFLOJFMKNO;
        MOBPMGIGFHI = type.ToString();
        UtilityClass.DeviceTestLogger("idp disconnect called", MOBPMGIGFHI);
        NCPMFIEDBCB = type;
        AuthV4.disconnect(NCPMFIEDBCB, (ResultAPI NOOCCCJJMLB) =>
        {
            bool bVar2;
            string pSVar3;
            CommonMessageBox this_00;
            TableManager this_01;
            string ppSVar4;
            int iStack_34;

            iStack_34 = (int)type;
            pSVar3 = NOOCCCJJMLB.toString();
            pSVar3 = UtilityClass.StrFormat_1("Type({0}) - {1}", iStack_34, pSVar3);
            UtilityClass.DeviceTestLogger("idp disconnect", pSVar3);
            bVar2 = NOOCCCJJMLB.isSuccess();
            if (bVar2)
            {
                this.UpdateSync();
                this_00 = CommonMessageBox.Instance;
                this_01 = TableManager.Instance;
                ppSVar4 = "game_option_100";
            }
            else
            {
                if (((int)NOOCCCJJMLB.errorCode) == (-(5)))
                {
                    this_00 = CommonMessageBox.Instance;
                    this_01 = TableManager.Instance;
                    ppSVar4 = "common_msg0022";
                }
                else
                {
                    this_00 = CommonMessageBox.Instance;
                    this_01 = TableManager.Instance;
                    ppSVar4 = "game_option_102";
                }
            }
            pSVar3 = this_01.GetDescription(ppSVar4);
            this_00.ShowOk(pSVar3, string.Empty, string.Empty, null);
            return;
        });
        return;
    }

    public void UpdateSync()
    {
        bool bVar1;
        bool bVar2;
        ProviderType AVar3;
        int iVar4;
        bool uVar5;
        IDPObject pUVar6;

        HiveV4Info.UpdatePlayer();
        var auStack_b8 = this.ODNLKDKBCIA.GetEnumerator();
        var pDStack_80 = auStack_b8;
        while (true)
        {
            uVar5 = pDStack_80.MoveNext();
            if (!uVar5)
            {
                pDStack_80.Dispose();
                return;
            }
            var auVar7 = pDStack_80.Current;
            var auStack_90 = auVar7;
            AVar3 = auStack_90.Key;
            bVar1 = HiveV4Info.IsProvidedType(AVar3);
            bVar2 = HiveV4Info.IsIP_China;
            if (bVar2)
            {
                auVar7 = pDStack_80.Current;
                auStack_90 = auVar7;
                iVar4 = (int)auStack_90.Key;
                if ((iVar4) == (2))
                {
                    auVar7 = pDStack_80.Current;
                    auStack_90 = auVar7;
                    pUVar6 = auStack_90.Value;
                    pUVar6.SetActive(true, true);
                }
                else
                {
                    auVar7 = pDStack_80.Current;
                    auStack_90 = auVar7;
                    pUVar6 = auStack_90.Value;
                    pUVar6.SetActive(bVar1, false);
                }
            }
            else
            {
                auVar7 = pDStack_80.Current;
                auStack_90 = auVar7;
                pUVar6 = auStack_90.Value;
                pUVar6.SetActive(bVar1, false);
            }
            auVar7 = pDStack_80.Current;
            auStack_90 = auVar7;
            pUVar6 = auStack_90.Value;
            auVar7 = pDStack_80.Current;
            auStack_90 = auVar7;
            AVar3 = auStack_90.Key;
            bVar1 = HiveV4Info.IsConnected(AVar3);
            if ((pUVar6) == (null))
            {
                break;
            }
            pUVar6.UpdateState(bVar1);
        }
    }

    public void onAuthV4ShowConflictSelection(ResultAPI NOOCCCJJMLB, PlayerInfo KDGECNELKLF)
    {
        bool bVar2;
        string pSVar3;
        CommonMessageBox pCVar4;
        TableManager pTVar5;
        string pSVar9;

        pSVar3 = NOOCCCJJMLB.toString();
        UtilityClass.DeviceTestLogger("ê³?ì ? ì¶©ë?? ê²°ê³¼", pSVar3);
        bVar2 = NOOCCCJJMLB.isSuccess();
        if (!(bVar2))
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar5 = TableManager.Instance;
            pSVar3 = pTVar5.GetDescription("server_msg0041");
            pSVar9 = NOOCCCJJMLB.errorCode.ToString();
            pCVar4.ShowDebug(pSVar3, pSVar9);
            return;
        }
        pCVar4 = CommonMessageBox.Instance;
        pTVar5 = TableManager.Instance;
        pSVar3 = pTVar5.GetDescription("game_option_049");
        pSVar9 = String.Empty;
        pCVar4.ShowOk(pSVar3, pSVar9, pSVar9, (UI_MessageBox.Action PIMCCONDLBI) =>
        {
            UPSceneManager this_00;
            if ((PIMCCONDLBI) != (UI_MessageBox.Action.OKorNO))
            {
                return;
            }
            this_00 = UPSceneManager.Instance;
            this_00.GameStart(true);
            return;
        });
        return;
    }
}