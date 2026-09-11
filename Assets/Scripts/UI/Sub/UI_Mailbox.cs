using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Mailbox : BaseSubUI
{
    private WaitForSeconds KGOLNKHFKEM;
    private Transform JJMOAMBLDHO;
    private UIToggle AOAEJAHIGNP;
    private UIToggle PNJMPHLMDFF;
    private GameObject NBPMOPBKNCF;
    private UIToggle IJIDNBJECGI;
    private UIButton JLIPDCMKLHB;
    private GameObject NHMHKKHCPGA;
    private UILabel JOHBLLDMNCJ;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.MailBoxObj> AMMLDDNHKGJ;
    private Badge[] BNPGFNLFDPH;
    private Badge[] HCLAFCJAOKF;
    public bool DOPLMABDCBJ;
    public Action CNAMJNBMBAC;

    public enum TabType
    {
        Friend = 0,
        Normal = 1
    }

    private struct Badge
    {
        public GameObject mGo;
    }

    public TabType tabType
    {
        get => AOAEJAHIGNP.value ? TabType.Friend : TabType.Normal;
    }

    public bool sortAscending { get => IJIDNBJECGI.value; }

    public override void OnRefreshMidNight()
    {
        LocalPlayerData.Clear(LocalPlayerData.Type.LIMITEDGOODS_DAILY_OPEN_ID);
        return;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UIToggle pUVar2;
        GameObject pGVar3;
        UIButton pUVar4;
        UILabel pUVar5;
        UI_UPGridReuse pUVar6;
        TableManager pTVar8;
        string pSVar9;
        Badge[] pUVar10;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background");
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Menu_Tab/Btn_Tab1");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.AOAEJAHIGNP = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.PNJMPHLMDFF = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/EmptyLabel");
        pGVar3 = pTVar1.gameObject;
        this.NBPMOPBKNCF = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Text_Bg/Toggle_Newest");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.IJIDNBJECGI = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Text_Bg/Btn_All_Get");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.JLIPDCMKLHB = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Text_Bg/Friendship");
        pGVar3 = pTVar1.gameObject;
        this.NHMHKKHCPGA = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Text_Bg/Friendship/Bg/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.JOHBLLDMNCJ = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Scroll View/Grid");
        pUVar6 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar6;
        pUVar6.InitSlots<UI_MailboxSlot>(InitSlots);
        pUVar10 = this.BNPGFNLFDPH;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Badge");
        pGVar3 = pTVar1.gameObject;
        pUVar10[0].mGo = pGVar3;
        pUVar10 = this.BNPGFNLFDPH;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Badge_Check");
        pGVar3 = pTVar1.gameObject;
        pUVar10[1].mGo = pGVar3;
        pUVar10 = this.HCLAFCJAOKF;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2/Badge");
        pGVar3 = pTVar1.gameObject;
        pUVar10[0].mGo = pGVar3;
        pUVar10 = this.HCLAFCJAOKF;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2/Badge_Check");
        pGVar3 = pTVar1.gameObject;
        pUVar10[1].mGo = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        var pUVar6_butt = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar6_butt.onClick, ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("Title/Label_Title");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("letter_sys_001");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("letter_sys_002");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1/Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("letter_sys_002");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("letter_sys_003");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2/Checkmark/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("letter_sys_003");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Text_Bg/Toggle_Newest/Background/GameObject/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common2013");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Text_Bg/Toggle_Newest/Checkmark/GameObject/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common2013");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Text_Bg/Btn_All_Get/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("letter_sys_010");
        pUVar5.text = pSVar9;
        pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Text_Bg/Btn_Refresh/Background/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("letter_sys_004");
        pUVar5.text = pSVar9;
        pUVar5 = this.NBPMOPBKNCF.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("letter_not_exist_02");
        pUVar5.text = pSVar9;
        return;
    }

    public void Start()
    {
        UIManager this_00;

        this.RefreshDataList();
        EventDelegate.Set(this.AOAEJAHIGNP.onChange, ToggleFriend);
        EventDelegate.Set(this.PNJMPHLMDFF.onChange, ToggleNormal);
        EventDelegate.Set(this.IJIDNBJECGI.onChange, ToggleSort);
        EventDelegate.Set(this.JLIPDCMKLHB.onClick, AllGet);
        this.PNJMPHLMDFF.Set(true, true);
        this.ToggleNormal();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }

    public void Update()
    {
        bool bVar1;
        UserInfo pUVar2;
        UserGoodsObj pGVar3;
        string LNENGBAHBKI;
        UILabel this_00;
        int iStack_34;

        bVar1 = this.NHMHKKHCPGA.activeSelf;
        if (bVar1)
        {
            pUVar2 = UserInfo.Instance;
            pGVar3 = pUVar2.Goods;
            if ((pGVar3) != (null))
            {
                this_00 = this.JOHBLLDMNCJ;
                pUVar2 = UserInfo.Instance;
                pGVar3 = pUVar2.Goods;
                iStack_34 = pGVar3.mFriendshipPoint;
                LNENGBAHBKI = UtilityClass.StrFormat("{0}", iStack_34.ToString());
                this_00.text = LNENGBAHBKI;
            }
        }
        return;
    }

    public UI_Mailbox()
    {
        WaitForSeconds this_00;
        List<MailBoxObj> this_01;
        Badge[] pUVar1;

        this_00 = new(3.0f);
        this.KGOLNKHFKEM = this_00;
        this_01 = new();
        this.AMMLDDNHKGJ = this_01;
        pUVar1 = new Badge[2];
        this.BNPGFNLFDPH = pUVar1;
        pUVar1 = new Badge[2];
        this.HCLAFCJAOKF = pUVar1;
    }

    public void ClickBack()
    {
        UIManager this_00;

        if ((this.DOPLMABDCBJ) == (false))
        {
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Mailbox);
            if ((this.CNAMJNBMBAC) != (null))
            {
                this.CNAMJNBMBAC.Invoke();
                this.CNAMJNBMBAC = null;
            }
        }
        return;
    }

    public void InitSlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_MailboxSlot this_00;
        MailBoxObj GStack_f0;
        MailBoxObj GStack_90;

        this_00 = KPABBBGBLAP.GetComponent<UI_MailboxSlot>();
        GStack_90 = this.AMMLDDNHKGJ[FGNBLEPEEJI];
        GStack_f0 = GStack_90;
        this_00.SetData(GStack_f0, SetScroll);
        return;
    }

    public void RefreshDataList()
    {
        NetworkManager this_00;
        HttpData_GetMailBoxList BMNGCPCMGPJ;

        if ((this.DOPLMABDCBJ) != (false))
        {
            return;
        }
        this.DOPLMABDCBJ = true;
        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_GetMailBoxList>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
        {
            bool bVar2;
            UserInfo this_00;

            bVar2 = KPKFOPLHEJN.ContainsKey("mail_box_list");
            if (!(bVar2))
            {
                this.SetScroll();
                this.DOPLMABDCBJ = false;
                return;
            }
            this_00 = UserInfo.Instance;
            var method_00 = KPKFOPLHEJN["mail_box_list"] as List<object>;
            this_00.UpdateMailBoxList(method_00);
            this.SetScroll();
            this.DOPLMABDCBJ = false;
            return;
        }, true);
        return;
    }

    public void SetBlock(bool HMJKFJGNEOP)
    {
        this.DOPLMABDCBJ = HMJKFJGNEOP;
        return;
    }

    public void ToggleFriend()
    {
        bool bVar1;
        GameObject pGVar4;

        bVar1 = this.AOAEJAHIGNP.value;
        if ((!(bVar1)) || tabType != TabType.Friend)
        {
            return;
        }
        pGVar4 = this.NHMHKKHCPGA;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pGVar4 = this.JLIPDCMKLHB.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        this.SetScroll();
        return;
    }

    public void ToggleNormal()
    {
        bool bVar1;
        GameObject pGVar4;

        bVar1 = this.PNJMPHLMDFF.value;
        if ((!(bVar1)) || tabType != TabType.Normal)
        {
            return;
        }
        pGVar4 = this.NHMHKKHCPGA;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pGVar4 = this.JLIPDCMKLHB.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        this.SetScroll();
        return;
    }

    public void SetScroll()
    {
        bool bVar2;
        UI_Mailbox.TabType UVar3;
        int iVar4;
        UIManager this_00;
        UI_Mailbox x;
        UserInfo pUVar5;
        List<MailBoxObj> pLVar6;
        UI_UPGridReuse pUVar9;
        GameObject BGPFPBHEKJL;
        Comparison<MailBoxObj> this_01;

        bVar2 = this == null;
        if (!(bVar2))
        {
            this_00 = UIManager.Instance;
            x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Mailbox) as UI_Mailbox;
            bVar2 = x == null;
            if (!(bVar2))
            {
                pUVar9 = this.OKANNJAGFLH;
                bVar2 = pUVar9 == null;
                if ((!(bVar2)) && ((this.AMMLDDNHKGJ) != (null)))
                {
                    UVar3 = this.tabType;
                    if ((UVar3) == (UI_Mailbox.TabType.Friend))
                    {
                        pUVar5 = UserInfo.Instance;
                        pLVar6 = pUVar5.GetFriendMailBoxList();
                    }
                    else
                    {
                        pUVar5 = UserInfo.Instance;
                        pLVar6 = pUVar5.GetNormalMailBoxList();
                    }
                    this.AMMLDDNHKGJ = pLVar6;
                    bVar2 = this.sortAscending;
                    pLVar6 = this.AMMLDDNHKGJ;
                    if (bVar2)
                    {
                        this_01 = (NJMBLOOJCCK, CNEOBMGIODA) =>
                        {
                            int iVar1;
                            int iVar2;

                            iVar1 = NJMBLOOJCCK.mLimitTime.CompareTo(CNEOBMGIODA.mLimitTime);
                            if ((iVar1) != (0))
                            {
                                return iVar1;
                            }
                            iVar2 = NJMBLOOJCCK.mGoodsType.CompareTo(CNEOBMGIODA.mGoodsType);
                            return iVar2;
                        };
                    }
                    else
                    {
                        this_01 = (NJMBLOOJCCK, CNEOBMGIODA) =>
                        {
                            int iVar1;

                            iVar1 = NJMBLOOJCCK.mLimitTime.CompareTo(CNEOBMGIODA.mLimitTime);
                            if ((iVar1) == (0))
                            {
                                iVar1 = NJMBLOOJCCK.mGoodsType.CompareTo(CNEOBMGIODA.mGoodsType);
                            }
                            return -(iVar1);
                        };
                    }
                    if ((pLVar6) != (null))
                    {
                        pLVar6.Sort(this_01);
                        pUVar9 = this.OKANNJAGFLH;
                        iVar4 = this.AMMLDDNHKGJ.Count;
                        if ((pUVar9) != (null))
                        {
                            pUVar9.UpdateSlotDatas(iVar4);
                            BGPFPBHEKJL = this.NBPMOPBKNCF;
                            if ((this.AMMLDDNHKGJ) != (null))
                            {
                                iVar4 = this.AMMLDDNHKGJ.Count;
                                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar4) < (1));
                                this.UpdateBadges();
                                return;
                            }
                        }
                    }
                }
            }
        }
        return;
    }

    public void AllGet()
    {
        UI_Mailbox.TabType UVar2;
        int iVar3;
        UIManager this_01;
        UserInfo pUVar5;
        List<MailBoxObj> this_02;
        List<int> this_03;
        UserGoodsObj pGVar6;
        TableManager pTVar7;
        NetworkManager this_04;
        HttpData_GetMailBoxItemReward this_05;
        CommonMessageBox this_08;
        string NIALLLEJJJA;
        int index;
        int iVar9;
        MailBoxObj GStack_120;
        FriendshipStr auStack_c0;

        if ((this.DOPLMABDCBJ) != (false))
        {
            return;
        }
        UVar2 = this.tabType;
        if ((UVar2) == (UI_Mailbox.TabType.Friend))
        {
            pUVar5 = UserInfo.Instance;
            this_02 = pUVar5.GetFriendMailBoxList();
            this_03 = new();
            pUVar5 = UserInfo.Instance;
            pGVar6 = pUVar5.Goods;
            iVar9 = pGVar6.mFriendshipPoint;
            pTVar7 = TableManager.Instance;
            auStack_c0 = pTVar7.GetFriendshipTable(0x67);
            index = 0;
            do
            {
                iVar3 = this_02.Count;
                if ((iVar3) <= (index))
                {
                    iVar3 = this_03.Count;
                    if ((iVar3) < (1))
                    {
                        return;
                    }
                    this.DOPLMABDCBJ = true;
                    this_04 = NetworkManager.Instance;
                    this_05 = new(this_03, null);
                    if ((this_04) != (null))
                    {
                        this_04.SendPacket<HttpData_GetMailBoxItemReward>(this_05, _AllGet_b__36_0, false);
                        return;
                    }
                }
                var auStack_c0_mb = this_02[index];
                if ((auStack_c0.mValue) < ((auStack_c0_mb.mItemCount) + (iVar9)))
                {
                    this_08 = CommonMessageBox.Instance;
                    pTVar7 = TableManager.Instance;
                    NIALLLEJJJA = pTVar7.GetDescription("letter_present_max_01");
                    this_08.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    iVar3 = this_03.Count;
                    if ((iVar3) < (1))
                    {
                        return;
                    }
                    this.DOPLMABDCBJ = true;
                    this_04 = NetworkManager.Instance;
                    this_05 = new(this_03, null);
                    if ((this_04) != (null))
                    {
                        this_04.SendPacket<HttpData_GetMailBoxItemReward>(this_05, _AllGet_b__36_0, false);
                        return;
                    }
                    return;
                }
                auStack_c0_mb = this_02[index];
                iVar9 = (auStack_c0_mb.mItemCount) + (iVar9);
                GStack_120 = this_02[index];
                this_03.Add(GStack_120.mId);
                index = (index) + (1);
            } while (true);
        }
        this_01 = UIManager.Instance;
        var pOVar4 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Mailbox_SettingPopup) as UI_Mailbox_SettingPopup;
        if ((pOVar4) != (null))
        {
            pOVar4.ALENGOLELHN = _AllGet_b__1;
            return;
        }
    }

    public void _AllGet_b__1(bool OBFENGHIIMN, bool NNLNEAGCCFG)
    {
        string AACDGMKJPIM;
        bool bVar3;
        int iVar4;
        UserInfo pUVar5;
        List<MailBoxObj> this_00;
        List<int> this_01;
        NetworkManager this_02;
        HttpData_GetMailBoxItemReward this_03;
        CommonMessageBox pCVar6;
        TableManager pTVar7;
        string pSVar8;
        int index;

        pUVar5 = UserInfo.Instance;
        pUVar5.mIsGetMailBoxCharSlotOver = false;
        pUVar5 = UserInfo.Instance;
        this_00 = pUVar5.GetNormalMailBoxList();
        this_01 = new();
        var iStack_124 = 0;
        index = 0;
        do
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (index))
            {
                bVar3 = this_00.Exists((LGMPNDOONNL) =>
                {
                    bool bVar1;
                    object[] args;
                    string b;
                    string a;

                    a = LGMPNDOONNL.mDescId;
                    args = Array.Empty<object>();
                    b = string.Format("letter_dailypack_reward_028", args);
                    bVar1 = a == b;
                    return bVar1;
                });
                if (bVar3)
                {
                    this.CNAMJNBMBAC = () =>
                    {
                        GameInfo this_00;

                        this_00 = GameInfo.Instance;
                        this_00.CheckLimitedGoodsDaily();
                        return;
                    };
                }
                iVar4 = this_01.Count;
                if ((iVar4) < (1))
                {
                    if ((iStack_124) < (1))
                    {
                        pCVar6 = CommonMessageBox.Instance;
                        pTVar7 = TableManager.Instance;
                        pSVar8 = pTVar7.GetDescription("letter_sys_018");
                        pCVar6.ShowOk(pSVar8, string.Empty, string.Empty, null);
                    }
                    else
                    {
                        pCVar6 = CommonMessageBox.Instance;
                        pTVar7 = TableManager.Instance;
                        pSVar8 = pTVar7.GetDescription("letter_sys_009");
                        AACDGMKJPIM = string.Empty;
                        pCVar6.ShowYesNo(pSVar8, AACDGMKJPIM, AACDGMKJPIM, (LABJNIFOOAE) =>
                        {
                            UIManager this_00;
                            if ((LABJNIFOOAE) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }
                            this_00 = UIManager.Instance;
                            this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                            return;
                        });
                    }
                }
                else
                {
                    pUVar5 = UserInfo.Instance;
                    bVar3 = UIUtilityClass.IsEnoughSlot(iStack_124);
                    pUVar5.mIsGetMailBoxCharSlotOver = !bVar3;
                    this.DOPLMABDCBJ = true;
                    this_02 = NetworkManager.Instance;
                    this_03 = new(this_01, null);
                    this_02.SendPacket<HttpData_GetMailBoxItemReward>(this_03, (HGHKHGHPLOG) =>
                    {
                        bool bVar2;
                        int iVar3;
                        UserInfo pUVar4;
                        List<object> LCGELDNLNJM;
                        UIManager this_00;
                        UI_Mailbox_SettingPopup this_01;
                        CommonMessageBox this_02;
                        TableManager this_03;

                        pUVar4 = UserInfo.Instance;
                        pUVar4.SetCollectionStoryRewardCount(HGHKHGHPLOG);
                        bVar2 = HGHKHGHPLOG.ContainsKey("reward_item_list");
                        List<object> method_00 = null;
                        if (bVar2)
                        {
                            method_00 = HGHKHGHPLOG["reward_item_list"] as List<object>;
                        }
                        else
                        {
                            method_00 = new();
                        }
                        bVar2 = HGHKHGHPLOG.ContainsKey("mail_box_list");
                        if (bVar2)
                        {
                            pUVar4 = UserInfo.Instance;
                            LCGELDNLNJM = HGHKHGHPLOG["mail_box_list"] as List<object>;
                            pUVar4.UpdateMailBoxList(LCGELDNLNJM);
                        }
                        iVar3 = method_00.Count;
                        if ((iVar3) < (1))
                        {
                            this_02 = CommonMessageBox.Instance;
                            this_03 = TableManager.Instance;
                            var method_00_1 = this_03.GetDescription("letter_sys_018");
                            this_02.ShowOk(method_00_1, string.Empty, string.Empty, null);
                        }
                        else
                        {
                            this_00 = UIManager.Instance;
                            var this_01_00 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Mailbox_Result_Popup) as UI_Mailbox_Result_Popup;
                            this_01_00.Set(method_00);
                        }
                        this.ClickBack();
                        this.SetScroll();
                        this.DOPLMABDCBJ = false;
                        return;
                    }, false);
                }
                return;
            }
            if (OBFENGHIIMN)
            {
                var GStack_c0 = this_00[index];
                if ((GStack_c0.mGoodsType) != EGAME_GOODS_TYPE.PVE_TICKET)
                {
                    GStack_c0 = this_00[index];
                    if ((GStack_c0.mGoodsType) == EGAME_GOODS_TYPE.CHAR)
                    {
                        if (!(NNLNEAGCCFG))
                        {
                            pTVar7 = TableManager.Instance;
                            GStack_c0 = this_00[index];
                            var bVar2 = GStack_c0.mGoodsType;
                            var GStack_120 = this_00[index];
                            bVar3 = pTVar7.IsCollectAllMail(bVar2, GStack_120.mItemId);
                            if (bVar3)
                            {
                                iStack_124 = (iStack_124) + (1);
                                bVar3 = UIUtilityClass.IsEnoughSlot(iStack_124);
                                if (bVar3)
                                {
                                    pTVar7 = TableManager.Instance;
                                    GStack_c0 = this_00[index];
                                    bVar2 = GStack_c0.mGoodsType;
                                    GStack_120 = this_00[index];
                                    bVar3 = pTVar7.IsCollectAllMail(bVar2, GStack_120.mItemId);
                                    if (bVar3)
                                    {
                                        GStack_c0 = this_00[index];
                                        this_01.Add(GStack_c0.mId);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        pTVar7 = TableManager.Instance;
                        GStack_c0 = this_00[index];
                        var bVar2 = GStack_c0.mGoodsType;
                        var GStack_120 = this_00[index];
                        bVar3 = pTVar7.IsCollectAllMail(bVar2, GStack_120.mItemId);
                        if (bVar3)
                        {
                            GStack_c0 = this_00[index];
                            this_01.Add(GStack_c0.mId);
                        }
                    }
                }
            }
            else
            {
                var GStack_c0 = this_00[index];
                if ((GStack_c0.mGoodsType) == EGAME_GOODS_TYPE.CHAR)
                {
                    if (!(NNLNEAGCCFG))
                    {
                        pTVar7 = TableManager.Instance;
                        GStack_c0 = this_00[index];
                        var bVar2 = GStack_c0.mGoodsType;
                        var GStack_120 = this_00[index];
                        bVar3 = pTVar7.IsCollectAllMail(bVar2, GStack_120.mItemId);
                        if (bVar3)
                        {
                            iStack_124 = (iStack_124) + (1);
                            bVar3 = UIUtilityClass.IsEnoughSlot(iStack_124);
                            if (bVar3)
                            {
                                pTVar7 = TableManager.Instance;
                                GStack_c0 = this_00[index];
                                bVar2 = GStack_c0.mGoodsType;
                                GStack_120 = this_00[index];
                                bVar3 = pTVar7.IsCollectAllMail(bVar2, GStack_120.mItemId);
                                if (bVar3)
                                {
                                    GStack_c0 = this_00[index];
                                    this_01.Add(GStack_c0.mId);
                                }
                            }
                        }
                    }
                }
                else
                {
                    pTVar7 = TableManager.Instance;
                    GStack_c0 = this_00[index];
                    var bVar2 = GStack_c0.mGoodsType;
                    var GStack_120 = this_00[index];
                    bVar3 = pTVar7.IsCollectAllMail(bVar2, GStack_120.mItemId);
                    if (bVar3)
                    {
                        GStack_c0 = this_00[index];
                        this_01.Add(GStack_c0.mId);
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void ToggleSort()
    {
        SetScroll();
    }

    public void UpdateBadges()
    {
        bool LNENGBAHBKI;
        int iVar1;
        int iVar2;
        UI_Mailbox.TabType UVar3;
        UserInfo pUVar4;
        List<MailBoxObj> pLVar5;
        Badge[] pUVar8;
        GameObject pGVar9;
        bool uVar10;

        pUVar4 = UserInfo.Instance;
        pLVar5 = pUVar4.GetFriendMailBoxList();
        iVar1 = pLVar5.Count;
        pUVar4 = UserInfo.Instance;
        pLVar5 = pUVar4.GetNormalMailBoxList();
        iVar2 = pLVar5.Count;
        pUVar8 = this.BNPGFNLFDPH;
        pGVar9 = pUVar8[0].mGo;
        if ((iVar1) < (1))
        {
            uVar10 = false;
        }
        else
        {
            UVar3 = this.tabType;
            uVar10 = (UVar3) != (UI_Mailbox.TabType.Friend);
        }
        UtilityClass.SetActiveSafe(pGVar9, uVar10);
        pUVar8 = this.BNPGFNLFDPH;
        pGVar9 = pUVar8[1].mGo;
        if ((iVar1) < (1))
        {
            uVar10 = false;
        }
        else
        {
            UVar3 = this.tabType;
            uVar10 = (UVar3) == (UI_Mailbox.TabType.Friend);
        }
        UtilityClass.SetActiveSafe(pGVar9, uVar10);
        pUVar8 = this.HCLAFCJAOKF;
        pGVar9 = pUVar8[0].mGo;
        if ((iVar2) < (1))
        {
            uVar10 = false;
        }
        else
        {
            UVar3 = this.tabType;
            uVar10 = (UVar3) != (UI_Mailbox.TabType.Normal);
        }
        UtilityClass.SetActiveSafe(pGVar9, uVar10);
        pUVar8 = this.HCLAFCJAOKF;
        pGVar9 = pUVar8[1].mGo;
        if ((iVar2) < (1))
        {
            LNENGBAHBKI = false;
        }
        else
        {
            UVar3 = this.tabType;
            LNENGBAHBKI = (UVar3) == (UI_Mailbox.TabType.Normal);
        }
        UtilityClass.SetActiveSafe(pGVar9, LNENGBAHBKI);
        return;
    }

    public void _AllGet_b__36_0(Dictionary<string, object> HGHKHGHPLOG)
    {
        RewardItemObj LDINNJBBFJJ;
        bool bVar2;
        int iVar3;
        UserInfo pUVar4;
        List<object> this_00;
        Dictionary<string, object> GDCDAPAAKAG;
        UIManager this_01;
        UI_Popup_Reward_Simple this_02;
        int PLKKJMFEJAA;
        int index;
        RewardItemObj GVar5;
        RewardItemObj.Item GStack_198;

        pUVar4 = UserInfo.Instance;
        pUVar4.SetCollectionStoryRewardCount(HGHKHGHPLOG);
        bVar2 = HGHKHGHPLOG.ContainsKey("reward_item_list");
        if (bVar2)
        {
            this_00 = HGHKHGHPLOG["reward_item_list"] as List<object>;
        }
        else
        {
            this_00 = new();
        }
        LDINNJBBFJJ = new();
        index = 0;
        PLKKJMFEJAA = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            GDCDAPAAKAG = this_00[index] as Dictionary<string, object>;
            GVar5 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
            if (GVar5.mItemType == EGAME_GOODS_TYPE.FRIENDSHIP_POINT)
            {
                GStack_198 = GVar5.mReward_item_obj_list[0];
                PLKKJMFEJAA = (PLKKJMFEJAA) + (GStack_198.mItemObj.mCount);
                LDINNJBBFJJ = GVar5;
            }
            index = (index) + (1);
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
        this_02.Init(LDINNJBBFJJ, false, PLKKJMFEJAA, null);
        bVar2 = HGHKHGHPLOG.ContainsKey("mail_box_list");
        if (!(bVar2))
        {
            this.SetScroll();
            this.DOPLMABDCBJ = false;
            return;
        }
        pUVar4 = UserInfo.Instance;
        var method_00 = HGHKHGHPLOG["mail_box_list"] as List<object>;
        pUVar4.UpdateMailBoxList(method_00);
        this.SetScroll();
        this.DOPLMABDCBJ = false;
        return;
    }

}