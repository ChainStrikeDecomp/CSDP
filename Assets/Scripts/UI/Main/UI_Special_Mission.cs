using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;
using static UIManager;

public class UI_Special_Mission : BaseMainUI
{
    private const float GIBNMIELBJM = 250f;
    private Dictionary<eTabType, TabPage> PDJGHFJAKGN;
    private GameObject NELPNOHAGDB;
    private CameraClearFlags _FGPDDDADBDJ_k__BackingField;
    private Color _IOGPBIKHLGD_k__BackingField;

    public enum eTabType : byte
    {
        Training = 0,
        Boss = 1,
        Levelup = 2,
        Pvp = 3,
        Chapter = 4,
        MAX = 5
    }

    private class TabPage
    {
        private GameObject PKINAHBMCLA;
        private UIToggle MIKBNPOEIEL;
        private GameObject EIHBECNPLHF;
        private int CNPNKFPCCBP;

        public TabPage(BaseSubUI GPKNGPIELFH, UIToggle GAMBDAIAECF)
        {
            GameObject pGVar1;
            Transform pTVar2;

            pGVar1 = GPKNGPIELFH.gameObject;
            this.PKINAHBMCLA = pGVar1;
            this.MIKBNPOEIEL = GAMBDAIAECF;
            pTVar2 = GAMBDAIAECF.transform;
            pTVar2 = pTVar2.Find("Badge");
            pGVar1 = pTVar2.gameObject;
            this.EIHBECNPLHF = pGVar1;
            this.CNPNKFPCCBP = 0;
            pGVar1.SetActive(false);
            return;
        }


        public int GetClearCount()
        {
            return this.CNPNKFPCCBP;
        }

        public void SetClearCount(int IKNPJEDDCOB)
        {
            this.CNPNKFPCCBP = IKNPJEDDCOB;
            return;
        }

        public void UpdateBadgeState()
        {
            this.EIHBECNPLHF.SetActive((0) < (this.CNPNKFPCCBP));
            return;
        }

        public void Select()
        {
            this.MIKBNPOEIEL.Set(true, true);
            return;
        }

        public void SetActive(bool KFANMCOGEGM)
        {
            this.PKINAHBMCLA.SetActive(KFANMCOGEGM);
            return;
        }
    }

    public override void Awake()
    {
        Vector3 value;
        int iVar2;
        CameraClearFlags CVar3;
        UIManager pUVar4;
        UI_TopInfo this_00;
        eGOODS[] MKIHBKGJBNC;
        Transform pTVar6;
        UIButton pUVar7;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameObject BGPFPBHEKJL;
        UI_ChatBar this_03;
        UIRoot pUVar9;
        Transform this_04;
        UICamera this_05;
        List<EventDelegate> pLVar11;
        int index;
        int iVar12;
        Color CVar18;
        Vector3 VStack_80;

        base.Awake();
        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_00.ShowOtherType(MKIHBKGJBNC);
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_Top/Btn_Back");
        pUVar7 = pTVar6.GetComponent<UIButton>();
        pLVar11 = pUVar7.onClick;
        EventDelegate.Set(pLVar11, this.CustomBackFunction);
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_Top/Label_Title");
        this_01 = pTVar6.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("special_mission_001");
        this_01.text = LNENGBAHBKI;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("UI_Special_Mission_Btn_chat");
        pUVar7 = pTVar6.GetComponent<UIButton>();
        pLVar11 = pUVar7.onClick;
        EventDelegate.Set(pLVar11, this.OnClickEvent_Chat);
        pTVar6 = pUVar7.transform;
        pTVar6 = pTVar6.Find("Background/Badge");
        BGPFPBHEKJL = pTVar6.gameObject;
        this.NELPNOHAGDB = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pUVar4 = UIManager.Instance;
        this_03 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar6 = pUVar7.transform;
        this_03.Init_1(pTVar6, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        this.MakeTabInfo<UI_TrainingMission>(eTabType.Training, UIManager.eSUB_UI.UI_TrainingMission, "special_mission_002");
        this.MakeTabInfo<UI_Popup_Event_Chapter>(eTabType.Boss, UIManager.eSUB_UI.UI_Popup_Event_Chapter, "special_mission_003");
        this.MakeTabInfo<UI_Popup_Event_Levelup>(eTabType.Levelup, UIManager.eSUB_UI.UI_Popup_Event_Levelup, "special_mission_004");
        this.MakeTabInfo<UI_Popup_Event_Pvp>(eTabType.Pvp, UIManager.eSUB_UI.UI_Popup_Event_Pvp, "special_mission_005");
        this.MakeTabInfo<UI_Popup_Event_S_Rank>(eTabType.Chapter, UIManager.eSUB_UI.UI_Popup_Event_S_Rank, "special_mission_006");
        pUVar4 = UIManager.Instance;
        pUVar9 = pUVar4.mUiRoot;
        iVar12 = pUVar9.manualWidth;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_Tap/Pivots");
        index = 0;
        while (true)
        {
            iVar2 = pTVar6.childCount;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_04 = pTVar6.GetChild(index);
            VStack_80 = new(((iVar12) * ((0.2f) * (index))) - ((iVar12) * (0.5f)), 0.0f, 0.0f);
            value.y = VStack_80.y;
            value.x = VStack_80.x;
            value.z = VStack_80.z;
            this_04.localPosition = value;
            index = (index) + (1);
        }
        this.UpdateData();
        pUVar4 = UIManager.Instance;
        this_05 = pUVar4.mUiCamera;
        var pUVar7_00 = this_05.GetComponent<Camera>();
        CVar3 = pUVar7_00.clearFlags;
        this._FGPDDDADBDJ_k__BackingField = CVar3;
        CVar18 = pUVar7_00.backgroundColor;
        this._IOGPBIKHLGD_k__BackingField = CVar18;
        pUVar7_00.clearFlags = CameraClearFlags.Color;
        CVar18 = Color.black;
        if ((pUVar7) != (null))
        {
            pUVar7_00.backgroundColor = CVar18;
            return;
        }
    }

    public void Start()
    {
        SubscribeWhisperBadge this_00;
        GameObject DFHNONAEDNG;

        this.SetFirstPage();
        this.UpdateBadge();
        DFHNONAEDNG = this.NELPNOHAGDB;
        this_00 = new(DFHNONAEDNG);
        this.mIWhisper = this_00;
        return;
    }

    public override void UpdateTarget()
    {
        this.UpdateData();
        this.UpdateBadge();
        return;
    }

    public override void CustomBackFunction()
    {
        ChatManager this_00;
        UIManager pUVar1;
        UICamera this_01;
        Camera this_02;

        this_00 = ChatManager.Instance;
        this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
        pUVar1 = UIManager.Instance;
        pUVar1.GoPrevMainUI();
        pUVar1 = UIManager.Instance;
        this_01 = pUVar1.mUiCamera;
        this_02 = this_01.GetComponent<Camera>();
        this_02.clearFlags = this._FGPDDDADBDJ_k__BackingField;
        this_02.backgroundColor = this._IOGPBIKHLGD_k__BackingField;
        return;
    }

    public UI_Special_Mission()
    {
        Dictionary<eTabType, TabPage> this_00;

        this_00 = new();
        this.PDJGHFJAKGN = this_00;
        return;
    }

    public void OnClickEvent_Chat()
    {
        ChatManager this_00;

        this_00 = ChatManager.Instance;
        this_00.OpenMainUI();
        return;
    }

    public void SetFirstPage()
    {
        bool bVar2;
        int uVar3;
        UPTutorialManager pUVar4;
        TabPage this_01;
        UIManager this_02;
        UI_Popup_Event_Pvp this_03;
        int uVar5;

        pUVar4 = UPTutorialManager.Instance;
        pUVar4.Check();
        pUVar4 = UPTutorialManager.Instance;
        bVar2 = pUVar4.IsRunning;
        if (!(bVar2))
        {
            eTabType key = eTabType.Training;
            do
            {
                bVar2 = this.IsCompleted(key);
                if (!(bVar2))
                {
                    this_01 = this.PDJGHFJAKGN[key];
                    uVar3 = this_01.GetClearCount();
                    if ((0) < (uVar3))
                    {
                        if (key != (0))
                        {
                            this.Selection(key);
                            return;
                        }
                        break;
                    }
                }
                key = (key) + (1);
                uVar5 = (int)key;
            } while ((uVar5) < (5));
            this_02 = UIManager.Instance;
            this_03 = this_02.GetSubUI(UIManager.eSUB_UI.UI_Popup_Event_Pvp) as UI_Popup_Event_Pvp;
            bVar2 = this_03 != null;
            if (bVar2)
            {
                bVar2 = this_03.IsOpen;
                key = eTabType.Pvp;
                if (!(bVar2))
                {
                    key = eTabType.Training;
                }
                this.Selection(key);
                return;
            }
        }
        this.Selection(eTabType.Training);
        return;
    }

    public void UpdateBadge()
    {
        TabPage this_00;
        int uVar1;

        eTabType key = eTabType.Training;
        while (true)
        {
            this_00 = this.PDJGHFJAKGN[key];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.UpdateBadgeState();
            key = (key) + (1);
            uVar1 = (int)key;
            if ((4) < (uVar1))
            {
                return;
            }
        }
    }

    public void UpdateData()
    {
        bool bVar2;
        int iVar3;
        TabPage pUVar4;
        TableManager this_00;
        UIManager pUVar5;
        UI_Popup_Event_Chapter this_01;
        UI_Popup_Event_Levelup this_02;
        UI_Popup_Event_Pvp this_03;
        UI_Popup_Event_S_Rank this_04;

        pUVar4 = this.PDJGHFJAKGN[eTabType.Training];
        this_00 = TableManager.Instance;
        iVar3 = this_00.GetTrainingMissionRewardCount();
        pUVar4.SetClearCount(iVar3);
        pUVar5 = UIManager.Instance;
        this_01 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Popup_Event_Chapter) as UI_Popup_Event_Chapter;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            pUVar4 = this.PDJGHFJAKGN[eTabType.Boss];
            iVar3 = this_01.GetClearCount();
            pUVar4.SetClearCount(iVar3);
        }
        pUVar5 = UIManager.Instance;
        this_02 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Popup_Event_Levelup) as UI_Popup_Event_Levelup;
        bVar2 = this_02 != null;
        if (bVar2)
        {
            pUVar4 = this.PDJGHFJAKGN[eTabType.Levelup];
            iVar3 = this_02.GetClearCount();
            pUVar4.SetClearCount(iVar3);
        }
        pUVar5 = UIManager.Instance;
        this_03 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Popup_Event_Pvp) as UI_Popup_Event_Pvp;
        bVar2 = this_03 != null;
        if (bVar2)
        {
            pUVar4 = this.PDJGHFJAKGN[eTabType.Pvp];
            iVar3 = this_03.GetClearCount();
            pUVar4.SetClearCount(iVar3);
        }
        pUVar5 = UIManager.Instance;
        this_04 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Popup_Event_S_Rank) as UI_Popup_Event_S_Rank;
        bVar2 = this_04 != null;
        if (!(bVar2))
        {
            return;
        }
        pUVar4 = this.PDJGHFJAKGN[eTabType.Chapter];
        if ((this_04) != (null))
        {
            iVar3 = this_04.GetClearCount();
            if ((pUVar4) != (null))
            {
                pUVar4.SetClearCount(iVar3);
                return;
            }
        }
    }

    public bool IsCompleted(eTabType OMFLOJFMKNO)
    {
        int iVar2;
        int iVar3;
        int iVar4;
        TableManager pTVar5;
        List<SpecialMissionStr> pLVar6;
        UserInfo pPVar7;
        List<SpecialMissionLogObj> pLVar8;

        switch (OMFLOJFMKNO)
        {
            case eTabType.Training:
                var stack88 = Quest.Manager.Get(0x100f);
                var bVar1 = Inlined.FUN_01b27b14(stack88);
                return bVar1;
            case eTabType.Boss:
                pTVar5 = TableManager.Instance;
                pLVar6 = pTVar5.GetSpecialMissionTable(0x3e9);
                iVar2 = pLVar6.Count;
                pPVar7 = UserInfo.Instance;
                var pPVar10 = pPVar7.mSpecialMissionObjList;
                pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                {
                    return ((LGMPNDOONNL.mId) == (0x3e9)) && ((LGMPNDOONNL.mRewardId) != (0));
                });
                iVar3 = pLVar8.Count;
                return (iVar2) <= (iVar3);
            case eTabType.Levelup:
                pTVar5 = TableManager.Instance;
                pLVar6 = pTVar5.GetSpecialMissionTable(0x3ea);
                iVar2 = pLVar6.Count;
                pPVar7 = UserInfo.Instance;
                pPVar10 = pPVar7.mSpecialMissionObjList;
                pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                {
                    return ((LGMPNDOONNL.mId) == (0x3ea)) && ((LGMPNDOONNL.mRewardId) != (0));
                });
                iVar3 = pLVar8.Count;
                return (iVar2) <= (iVar3);
            case eTabType.Pvp:
                pPVar7 = UserInfo.Instance;
                pPVar10 = pPVar7.mSpecialMissionObjList;
                pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                {
                    return ((LGMPNDOONNL.mId) == (0x3ef)) && ((LGMPNDOONNL.mRewardId) != (0));
                });
                iVar3 = pLVar8.Count;
                if ((0) < (iVar3))
                {
                    pPVar7 = UserInfo.Instance;
                    pPVar10 = pPVar7.mSpecialMissionObjList;
                    pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                    {
                        return ((LGMPNDOONNL.mId) == (0x3f0)) && ((LGMPNDOONNL.mRewardId) != (0));
                    });
                    iVar3 = pLVar8.Count;
                    if ((0) < (iVar3))
                    {
                        pPVar7 = UserInfo.Instance;
                        pPVar10 = pPVar7.mSpecialMissionObjList;
                        pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                        {
                            return ((LGMPNDOONNL.mId) == (0x3f1)) && ((LGMPNDOONNL.mRewardId) != (0));
                        });
                        iVar3 = pLVar8.Count;
                        if ((0) < (iVar3))
                        {
                            pPVar7 = UserInfo.Instance;
                            pPVar10 = pPVar7.mSpecialMissionObjList;
                            pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                            {
                                return ((LGMPNDOONNL.mId) == (0x3f2)) && ((LGMPNDOONNL.mRewardId) != (0));
                            });
                            iVar3 = pLVar8.Count;
                            if ((0) < (iVar3))
                            {
                                pPVar7 = UserInfo.Instance;
                                pPVar10 = pPVar7.mSpecialMissionObjList;
                                pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                                {
                                    return ((LGMPNDOONNL.mId) == (0x3f3)) && ((LGMPNDOONNL.mRewardId) != (0));
                                });
                                iVar3 = pLVar8.Count;
                                if ((0) < (iVar3))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }
                break;
            case eTabType.Chapter:
                pTVar5 = TableManager.Instance;
                pLVar6 = pTVar5.GetSpecialMissionTable(0x3eb);
                iVar3 = pLVar6.Count;
                pPVar7 = UserInfo.Instance;
                pPVar10 = pPVar7.mSpecialMissionObjList;
                pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                {
                    return ((LGMPNDOONNL.mId) == (0x3eb)) && ((LGMPNDOONNL.mRewardId) != (0));
                });
                iVar4 = pLVar8.Count;
                if ((iVar3) <= (iVar4))
                {
                    pTVar5 = TableManager.Instance;
                    pLVar6 = pTVar5.GetSpecialMissionTable(0x3ec);
                    iVar3 = pLVar6.Count;
                    pPVar7 = UserInfo.Instance;
                    pPVar10 = pPVar7.mSpecialMissionObjList;
                    pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                    {
                        return ((LGMPNDOONNL.mId) == (0x3ec)) && ((LGMPNDOONNL.mRewardId) != (0));
                    });
                    iVar4 = pLVar8.Count;
                    if ((iVar3) <= (iVar4))
                    {
                        pTVar5 = TableManager.Instance;
                        pLVar6 = pTVar5.GetSpecialMissionTable(0x3ed);
                        iVar3 = pLVar6.Count;
                        pPVar7 = UserInfo.Instance;
                        pPVar10 = pPVar7.mSpecialMissionObjList;
                        pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                        {
                            return ((LGMPNDOONNL.mId) == (0x3ed)) && ((LGMPNDOONNL.mRewardId) != (0));
                        });
                        iVar4 = pLVar8.Count;
                        if ((iVar3) <= (iVar4))
                        {
                            pTVar5 = TableManager.Instance;
                            pLVar6 = pTVar5.GetSpecialMissionTable(0x3ee);
                            iVar3 = pLVar6.Count;
                            pPVar7 = UserInfo.Instance;
                            pPVar10 = pPVar7.mSpecialMissionObjList;
                            pLVar8 = pPVar10.FindAll((SpecialMissionLogObj LGMPNDOONNL) =>
                            {
                                return ((LGMPNDOONNL.mId) == (0x3ee)) && ((LGMPNDOONNL.mRewardId) != (0));
                            });
                            iVar4 = pLVar8.Count;
                            if ((iVar3) <= (iVar4))
                            {
                                return true;
                            }
                        }
                    }
                }
                break;
        }
        return false;
    }

    public void Selection(UI_Special_Mission.eTabType JAGNGAEKOCK)
    {
        bool bVar1;
        TabPage this_00;

        bVar1 = this.PDJGHFJAKGN.ContainsKey(JAGNGAEKOCK);
        if (!(bVar1))
        {
            return;
        }
        this_00 = this.PDJGHFJAKGN[JAGNGAEKOCK];
        this_00.Select();
        return;
    }

    public T MakeTabInfo<T>(eTabType JAGNGAEKOCK, eSUB_UI EAPJIFECIJN, string FBFJAKODNFH)
        where T : BaseSubUI
    {
        bool bVar2;
        string pSVar3;
        Transform pTVar4;
        T pUVar6;
        UILabel this_00;
        TableManager this_01;
        UIManager this_03;
        BaseSubUI GPKNGPIELFH;
        Transform value;
        TabPage this_04;
        Dictionary<eTabType, TabPage> this_05;
        int iStack_64;

        var tabType = JAGNGAEKOCK;
        iStack_64 = (int)JAGNGAEKOCK + (1);
        pSVar3 = UtilityClass.StrFormat("Group_Tap/Btn_{0:D2}", iStack_64);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find(pSVar3);
        var pOVar5 = pTVar4.GetComponent<UIToggle>();
        var tg = pOVar5;
        bVar2 = pOVar5 == null;
        pUVar6 = null;
        if (!(bVar2))
        {
            pTVar4 = tg.transform;
            pTVar4 = pTVar4.Find("Checkmark/Label");
            this_00 = pTVar4.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            pSVar3 = this_01.GetDescription(FBFJAKODNFH);
            this_00.text = pSVar3;
            var GKMEFHBPPKM = tg.onChange;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                if (tg.value)
                {
                    this.SetPage(tabType);
                }
            });
            this_03 = UIManager.Instance;
            GPKNGPIELFH = this_03.CreateSubUI(EAPJIFECIJN);
            pTVar4 = GPKNGPIELFH.transform;
            value = this.transform;
            pTVar4.parent = value;
            this_05 = this.PDJGHFJAKGN;
            var bVar1 = tabType;
            pOVar5 = tg;
            this_04 = new(GPKNGPIELFH, pOVar5);
            this_05[bVar1] = this_04;
            pUVar6 = GPKNGPIELFH as T;
        }
        return pUVar6;
    }

    public void SetPage(UI_Special_Mission.eTabType JAGNGAEKOCK)
    {
        bool bVar1;
        int iVar2;
        TabPage this_00;
        UIManager this_01;
        UIRoot pUVar3;
        Transform pTVar4;
        Transform this_02;
        Transform this_03;
        int uVar5;
        int iVar6;
        float fVar7;
        Vector3 VVar8;
        Vector3 VStack_70;

        uVar5 = 0;
        eTabType key = 0;
        do
        {
            bVar1 = this.PDJGHFJAKGN.ContainsKey(key);
            if (bVar1)
            {
                this_00 = this.PDJGHFJAKGN[key];
                this_00.SetActive(key == JAGNGAEKOCK);
            }
            key = (key) + (1);
            uVar5 = (int)key;
        } while ((uVar5) < (5));
        this_01 = UIManager.Instance;
        pUVar3 = this_01.mUiRoot;
        iVar6 = pUVar3.manualWidth;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Tap/Pivots");
        uVar5 = 0;
        while (true)
        {
            iVar2 = pTVar4.childCount;
            if (((iVar2) + (-(1))) <= ((uVar5) + (1)))
            {
                return;
            }
            this_02 = pTVar4.GetChild((uVar5) + (1));
            this_03 = pTVar4.GetChild(uVar5);
            if ((this_03) == (null))
            {
                break;
            }
            VVar8 = this_03.localPosition;
            fVar7 = 250.0f;
            if ((int)JAGNGAEKOCK != (uVar5))
            {
                fVar7 = ((iVar6) + (-(250.0f))) * (0.25f);
            }
            VStack_70 = new((fVar7) + (VVar8.x), 0.0f, 0.0f);
            VVar8.z = VStack_70.z;
            VVar8.x = VStack_70.x;
            VVar8.y = VStack_70.y;
            this_02.localPosition = VVar8;
            uVar5 = (uVar5) + (1);
        }
    }
}