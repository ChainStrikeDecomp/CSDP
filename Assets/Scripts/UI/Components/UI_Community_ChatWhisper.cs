using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static TCPDefine;
using static UPResourceManager;

public class UI_Community_ChatWhisper : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject LPMAADBCPKP;
    private UIButton EJPIDOFKEIE;
    private GameObject ALBHCNEABFB;
    private GameObject EIHBECNPLHF;
    private GameObject KPFHEEEBINB;
    private UIButton KCLMBHFLNLC;
    private UILabel LJGPIBIDCMC;
    private UILabel GKNMHLPDKNA;
    private UIToggle HHBEMNDIJPH;
    private UIToggle ODFMKJAIDLP;
    private UI_UPGridReuse OKANNJAGFLH;
    private GameObject GDNDEKDPGNB;
    private GameObject PEMLEINJLAI;
    public long mSelectedUserId;
    private ListType JPDLBCHGGGP;
    private List<GameDefine.FriendObj> FEEGLJLGLFF;
    private List<GameDefine.GuildUserObj> GANAOGOPDML;
    private List<TCPDefine.UserChatInfo> EDNPEMIGIOP;
    private Coroutine MOIDCEPDKEN;
    private bool DOPLMABDCBJ;
    private IWhisperBadge LJGADIFBIHK;
    private WaitForSeconds LPGJJHFFAJF;
    private WaitForSeconds MEFOJKMOAPI;

    private class WhisperSlot : MonoBehaviour
    {
        private UIButton GEEBCHFPLPA;
        private GameObject IOLAGFKKJHB;
        private GameObject EIHBECNPLHF;
        private GameObject AKLLBIPCLKL;
        private GameObject DCBHMGNABJK;
        private UILabel JNOCGLGJCKH;
        private UILabel LJGPIBIDCMC;
        private UISprite BIFBPKFIGOL;
        private bool BBFJAHPHKLF;

        public void Awake()
        {
            Transform pTVar1;
            UIButton pUVar2;
            Transform pTVar3;
            GameObject pGVar4;
            UILabel pUVar5;
            UISprite pUVar6;
            TableManager this_00;
            string LNENGBAHBKI;

            if ((this.BBFJAHPHKLF) != (false))
            {
                return;
            }
            pTVar1 = this.transform;
            pUVar2 = pTVar1.GetComponent<UIButton>();
            this.GEEBCHFPLPA = pUVar2;
            pTVar3 = pTVar1.Find("Highlight");
            pGVar4 = pTVar3.gameObject;
            this.IOLAGFKKJHB = pGVar4;
            pTVar3 = pTVar1.Find("Badge");
            pGVar4 = pTVar3.gameObject;
            this.EIHBECNPLHF = pGVar4;
            pTVar3 = pTVar1.Find("Label_Online");
            pGVar4 = pTVar3.gameObject;
            this.AKLLBIPCLKL = pGVar4;
            pTVar3 = pTVar1.Find("Dim");
            pGVar4 = pTVar3.gameObject;
            this.DCBHMGNABJK = pGVar4;
            pTVar3 = pTVar1.Find("Light/Label_Level");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.JNOCGLGJCKH = pUVar5;
            pTVar3 = pTVar1.Find("Light/Label_Name");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar5;
            pTVar3 = pTVar1.Find("Profile/Image");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            this.BIFBPKFIGOL = pUVar6;
            this.BBFJAHPHKLF = true;
            pTVar1 = pTVar1.Find("Label_Online");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this_00 = TableManager.Instance;
            LNENGBAHBKI = this_00.GetDescription("chat_default_011");
            pUVar5.text = LNENGBAHBKI;
            return;
        }

        public void Init()
        {
            Transform pTVar1;
            UIButton pUVar2;
            Transform pTVar3;
            GameObject pGVar4;
            UILabel pUVar5;
            UISprite pUVar6;
            TableManager this_00;
            string LNENGBAHBKI;

            if ((this.BBFJAHPHKLF) != (false))
            {
                return;
            }
            pTVar1 = this.transform;
            pUVar2 = pTVar1.GetComponent<UIButton>();
            this.GEEBCHFPLPA = pUVar2;
            pTVar3 = pTVar1.Find("Highlight");
            pGVar4 = pTVar3.gameObject;
            this.IOLAGFKKJHB = pGVar4;
            pTVar3 = pTVar1.Find("Badge");
            pGVar4 = pTVar3.gameObject;
            this.EIHBECNPLHF = pGVar4;
            pTVar3 = pTVar1.Find("Label_Online");
            pGVar4 = pTVar3.gameObject;
            this.AKLLBIPCLKL = pGVar4;
            pTVar3 = pTVar1.Find("Dim");
            pGVar4 = pTVar3.gameObject;
            this.DCBHMGNABJK = pGVar4;
            pTVar3 = pTVar1.Find("Light/Label_Level");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.JNOCGLGJCKH = pUVar5;
            pTVar3 = pTVar1.Find("Light/Label_Name");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar5;
            pTVar3 = pTVar1.Find("Profile/Image");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            this.BIFBPKFIGOL = pUVar6;
            this.BBFJAHPHKLF = true;
            pTVar1 = pTVar1.Find("Label_Online");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            this_00 = TableManager.Instance;
            LNENGBAHBKI = this_00.GetDescription("chat_default_011");
            pUVar5.text = LNENGBAHBKI;
            return;
        }

        public void SetData(int IDMNGAEOCBB, long BPEEGAMCDDK, string IBNNNEKJJJF, int OMAHPJCPLCM, bool HPEJCKPDIBM, int PPKALMHACFN, int KONIDHEPJPH, int FOPCNALIBFF, Action<long, string> HPKAGJKGDMC)
        {
            bool bVar1;
            TableManager this_01;
            string pSVar2;
            ChatManager this_02;
            List<EventDelegate> GKMEFHBPPKM;
            GameObject BGPFPBHEKJL;
            UISprite AFGHGGHIJIN;
            UILabel this_04;
            
            var uid = BPEEGAMCDDK;
            var action = HPKAGJKGDMC;
            var name = IBNNNEKJJJF;
            this.LJGPIBIDCMC.text = IBNNNEKJJJF;
            this_04 = this.JNOCGLGJCKH;
            this_01 = TableManager.Instance;
            pSVar2 = this_01.GetDescription("battleready0021");
            var local_64 = OMAHPJCPLCM;
            pSVar2 = UtilityClass.StrFormat(pSVar2, local_64);
            this_04.text = pSVar2;
            UtilityClass.SetActiveSafe(this.IOLAGFKKJHB, HPEJCKPDIBM);
            this_02 = ChatManager.Instance;
            var local_88 = this_02.GetWhisperTimeStampInfo(uid);
            UtilityClass.SetActiveSafe(this.EIHBECNPLHF, (0) < (local_88.message_count));
            UtilityClass.SetActiveSafe(this.AKLLBIPCLKL, PPKALMHACFN >= 0);
            BGPFPBHEKJL = this.DCBHMGNABJK;
            bVar1 = this.AKLLBIPCLKL.activeSelf;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar1);
            AFGHGGHIJIN = this.BIFBPKFIGOL;
            UIUtilityClass.SetSprite_RepresentativeCharacter(KONIDHEPJPH, AFGHGGHIJIN, FOPCNALIBFF);
            GKMEFHBPPKM = this.GEEBCHFPLPA.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                if ((action) != (null))
                {
                    action.Invoke(uid, name);
                    return;
                }
                return;
            });
            return;
        }
    }

    public enum ListType
    {
        Friend = 0,
        Guild = 1
    }

    public void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Btn_Choice/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("chat_default_009");
        pUVar2.text = pSVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Background/Top/Toggle_Friend/Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("friend_default_001");
        pUVar2.text = pSVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Background/Top/Toggle_Friend/Checkmark/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("friend_default_001");
        pUVar2.text = pSVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Background/Top/Toggle_Guild/Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("chat_default_002");
        pUVar2.text = pSVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Background/Top/Toggle_Guild/Checkmark/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("chat_default_002");
        pUVar2.text = pSVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Friend_Icon/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("friend_default_021");
        pUVar2.text = pSVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Guild_Icon/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GKNMHLPDKNA = pUVar2;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("rankgame_0022");
        pUVar2.text = pSVar4;
        return;
    }

    public void Init()
    {
        GameObject pGVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIToggle pUVar5;
        UI_UPGridReuse pUVar6;
        SubscribeWhisperBadge this_03;
        List<EventDelegate> pLVar7;

        pGVar1 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pTVar2 = this.JJMOAMBLDHO.Find("Dimmed");
        pGVar1 = pTVar2.gameObject;
        this.LPMAADBCPKP = pGVar1;
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Choice");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.EJPIDOFKEIE = pUVar3;
        pLVar7 = pUVar3.onClick;
        EventDelegate.Set(pLVar7, this.Open);
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Choice/Dimd");
        pGVar1 = pTVar2.gameObject;
        this.ALBHCNEABFB = pGVar1;
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Choice/Badge");
        pGVar1 = pTVar2.gameObject;
        this.EIHBECNPLHF = pGVar1;
        pTVar2 = this.JJMOAMBLDHO.Find("Background");
        pGVar1 = pTVar2.gameObject;
        this.KPFHEEEBINB = pGVar1;
        pTVar2 = this.JJMOAMBLDHO.Find("Chat_Text_Bar_Whispers");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.KCLMBHFLNLC = pUVar3;
        pLVar7 = pUVar3.onClick;
        EventDelegate.Set(pLVar7, this.Open);
        pTVar2 = this.JJMOAMBLDHO.Find("Chat_Text_Bar_Whispers/Label");
        this_00 = pTVar2.GetComponent<UILabel>();
        this.LJGPIBIDCMC = this_00;
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("chat_default_009");
        this_00.text = LNENGBAHBKI;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Top/Toggle_Friend");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        this.HHBEMNDIJPH = pUVar5;
        pLVar7 = pUVar5.onChange;
        EventDelegate.Set(pLVar7, this.ToggleFriendAction);
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Top/Toggle_Guild");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        this.ODFMKJAIDLP = pUVar5;
        pLVar7 = pUVar5.onChange;
        EventDelegate.Set(pLVar7, this.ToggleGuildAction);
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Group_List_Info/Scroll View/Grid");
        pUVar6 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar6;
        pUVar6.InitSlots<WhisperSlot>(this.InitSlot);
        pTVar2 = this.JJMOAMBLDHO.Find("Friend_Icon");
        pGVar1 = pTVar2.gameObject;
        this.GDNDEKDPGNB = pGVar1;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pTVar2 = this.JJMOAMBLDHO.Find("Guild_Icon");
        pGVar1 = pTVar2.gameObject;
        this.PEMLEINJLAI = pGVar1;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.DOPLMABDCBJ = false;
        pTVar2 = this.JJMOAMBLDHO.Find("Background/Btn_Exit");
        var pUVar6_00 = pTVar2.GetComponent<UIButton>();
        pLVar7 = pUVar6_00.onClick;
        EventDelegate.Set(pLVar7, this.CloseSelectUI);
        UtilityClass.SetActiveSafe(this.EIHBECNPLHF, false);
        pGVar1 = this.EIHBECNPLHF;
        this_03 = new(pGVar1);
        this.LJGADIFBIHK = this_03;
        return;
    }

    public UI_Community_ChatWhisper()
    {
        List<FriendObj> this_00;
        List<GuildUserObj> this_01;
        WaitForSeconds pWVar1;

        this_00 = new();
        this.FEEGLJLGLFF = this_00;
        this_01 = new();
        this.GANAOGOPDML = this_01;
        pWVar1 = new(1.0f);
        this.LPGJJHFFAJF = pWVar1;
        pWVar1 = new(0.8f);
        this.MEFOJKMOAPI = pWVar1;
    }

    public void Close()
    {
        bool bVar1;
        GameObject pGVar2;

        pGVar2 = this.gameObject;
        bVar1 = pGVar2.activeSelf;
        if (bVar1)
        {
            this.CloseSelectUI();
        }
        pGVar2 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        UtilityClass.SetActiveSafe(this.ALBHCNEABFB, false);
        return;
    }

    public void Open()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        UtilityClass.SetActiveSafe(this.ALBHCNEABFB, true);
        this.OpenSelectUI();
        return;
    }

    public void CloseSelectUI()
    {
        bool bVar2;
        string pSVar3;
        GameObject pGVar4;
        UIManager this_00;
        UI_Community_Chat this_01;
        TableManager this_02;
        string value;
        ulong uVar9;
        ulong uVar10;
        int piVar11;
        UIButton x;
        GameObject x_00;
        IWhisperBadge pIVar12;

        x = this.EJPIDOFKEIE;
        bVar2 = x != null;
        if (bVar2)
        {
            pSVar3 = this.LJGPIBIDCMC.text;
            bVar2 = pSVar3.Equals(string.Empty);
            if (!(bVar2))
            {
                pGVar4 = this.EJPIDOFKEIE.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
            }
        }
        x_00 = this.KPFHEEEBINB;
        bVar2 = x_00 != null;
        if (bVar2)
        {
            pGVar4 = this.KPFHEEEBINB;
            UtilityClass.SetActiveSafe(pGVar4, false);
        }
        pIVar12 = this.LJGADIFBIHK;
        pIVar12.Unsubscribe();
        pGVar4 = this.LPMAADBCPKP;
        UtilityClass.SetActiveSafe(pGVar4, false);
        UtilityClass.SetActiveSafe(this.ALBHCNEABFB, false);
        UtilityClass.SetActiveSafe(this.GDNDEKDPGNB, false);
        UtilityClass.SetActiveSafe(this.PEMLEINJLAI, false);
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        if (bVar2)
        {
            bVar2 = this_01.IsActive();
            if (bVar2)
            {
                pSVar3 = this.LJGPIBIDCMC.text;
                this_02 = TableManager.Instance;
                value = this_02.GetDescription("chat_default_009");
                bVar2 = pSVar3.Equals(value);
                this_01.SetWhisperNoUser(bVar2);
                this_01.SetWhisperScroll();
            }
        }
        return;
    }

    public void OpenSelectUI()
    {
        bool bVar1;
        GameObject pGVar3;

        pGVar3 = this.LPMAADBCPKP;
        UtilityClass.SetActiveSafe(pGVar3, true);
        pGVar3 = this.EJPIDOFKEIE.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        UtilityClass.SetActiveSafe(this.KPFHEEEBINB, true);
        this.SetToggleBlock(false);
        bVar1 = this.HHBEMNDIJPH.value;
        if (bVar1)
        {
            this.SetFriendList();
            return;
        }
        this.SetGuildList();
        return;
    }

    public void SetFriendList()
    {
        NetworkManager this_00;
        HttpData_FriendList this_01;

        if ((this.DOPLMABDCBJ) != (false))
        {
            return;
        }
        this.SetToggleBlock(true);
        this_00 = NetworkManager.Instance;
        this_01 = new(1);
        this_00.SendPacket<HttpData_FriendList>(this_01, (HGHKHGHPLOG) =>
        {
            long iVar2;
            long NCBKBOGDOJO;
            bool bVar4;
            int iVar5;
            object pUVar6;
            UserInfo pPVar7;
            List<object> this_00;
            List<long> this_01;
            Dictionary<string, object> GDCDAPAAKAG;
            ChatManager pCVar8;
            GameObject BGPFPBHEKJL;
            List<FriendObj> this_04;
            UI_UPGridReuse this_05;
            int index;
            ChatManager.WhisperTimeStamp CStack_190;
            
            bVar4 = this == null;
            if (bVar4)
            {
                return;
            }
            bVar4 = HGHKHGHPLOG.ContainsKey("friend_request_receive_count");
            if (bVar4)
            {
                pUVar6 = HGHKHGHPLOG["friend_request_receive_count"];
                if ((pUVar6) == (null))
                {
                    pPVar7 = UserInfo.Instance;
                    iVar5 = 0;
                }
                else
                {
                    pPVar7 = UserInfo.Instance;
                    pUVar6 = HGHKHGHPLOG["friend_request_receive_count"];
                    iVar5 = Convert.ToInt32(pUVar6);
                }
            }
            else
            {
                pPVar7 = UserInfo.Instance;
                iVar5 = 0;
            }
            pPVar7.FriendReceiveCount = iVar5;
            bVar4 = HGHKHGHPLOG.ContainsKey("friend_list");
            if (bVar4)
            {
                this_00 = HGHKHGHPLOG["friend_list"] as List<object>;
            }
            else
            {
                this_00 = new();
            }
            this_01 = new();
            this.FEEGLJLGLFF.Clear();
            this_01.Clear();
            index = 0;
            while (true)
            {
                iVar5 = this_00.Count;
                if ((iVar5) <= (index))
                {
                    iVar5 = this_01.Count;
                    if ((iVar5) < (1))
                    {
                        this.EDNPEMIGIOP = null;
                        this_04 = this.FEEGLJLGLFF;
                        this_04.Sort(this.CompareFriends);
                        this_05 = this.OKANNJAGFLH;
                        iVar5 = this.FEEGLJLGLFF.Count;
                        this_05.UpdateSlotDatas(iVar5);
                        BGPFPBHEKJL = this.GDNDEKDPGNB;
                        iVar5 = this.FEEGLJLGLFF.Count;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar5) < (1));
                    }
                    else
                    {
                        pCVar8 = ChatManager.Instance;
                        pCVar8.GetConnectUser(this_01, (FNFMGAEGLJP) =>
                        {
                            int iVar1;
                            UI_UPGridReuse this_01;
                            GameObject BGPFPBHEKJL;
                            List<FriendObj> this_02;

                            BGPFPBHEKJL = this.GDNDEKDPGNB;
                            this.EDNPEMIGIOP = FNFMGAEGLJP;
                            iVar1 = this.FEEGLJLGLFF.Count;
                            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) < (1));
                            this_02 = this.FEEGLJLGLFF;
                            this_02.Sort(this.CompareFriends);
                            this_01 = this.OKANNJAGFLH;
                            iVar1 = this.FEEGLJLGLFF.Count;
                            this_01.UpdateSlotDatas(iVar1);
                            return;
                        });
                    }
                    return;
                }
                GDCDAPAAKAG = this_00[index] as Dictionary<string, object>;
                var auStack_170 = ServerObjectParser.ParseFriendObj(GDCDAPAAKAG);
                NCBKBOGDOJO = auStack_170.mUserId;
                pCVar8 = ChatManager.Instance;
                CStack_190 = pCVar8.GetWhisperTimeStampInfo(NCBKBOGDOJO);
                iVar2 = CStack_190.last_timestamp;
                pCVar8 = ChatManager.Instance;
                var iStack_1b0 = pCVar8.GetWhisperTimeStampInfo(NCBKBOGDOJO);
                if ((this.FEEGLJLGLFF) == (null))
                {
                    break;
                }
                var auStack_c0 = auStack_170;
                auStack_c0.message_count = (int)iStack_1b0.message_count;
                auStack_c0.mLatestWhisperTimeStamp = CStack_190.last_timestamp;
                this.FEEGLJLGLFF.Add(auStack_c0);
                this_01.Add(NCBKBOGDOJO);
                index = (index) + (1);
            }
        }, true);
        return;
    }

    public void SetToggleBlock(bool ADKDOLJJAHD)
    {
        bool bVar1;
        UIToggle pUVar2;

        this.DOPLMABDCBJ = ADKDOLJJAHD;
        pUVar2 = this.HHBEMNDIJPH;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            this.HHBEMNDIJPH.enabled = !ADKDOLJJAHD;
        }
        pUVar2 = this.ODFMKJAIDLP;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            this.ODFMKJAIDLP.enabled = !ADKDOLJJAHD;
        }
        if ((this.DOPLMABDCBJ) != (false))
        {
            this.StartCoroutine("ResolveToggleBlock");
            return;
        }
        return;
    }

    public void SetGuildList()
    {
        long lVar1;
        UserInfo pUVar2;
        NetworkManager this_00;
        HttpData_GetGuildInfo this_01;
        GameObject BGPFPBHEKJL;
        GuildUserObj GStack_130;
        GuildUserObj GStack_b8;

        BGPFPBHEKJL = this.PEMLEINJLAI;
        pUVar2 = UserInfo.Instance;
        GStack_b8 = pUVar2.mGuildUserInfo;
        lVar1 = GStack_b8.mGuildUID;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (lVar1) < (1));
        pUVar2 = UserInfo.Instance;
        GStack_130 = pUVar2.mGuildUserInfo;
        if ((GStack_130.mGuildUID) < (1))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(0);
        }
        else if (this.DOPLMABDCBJ == false)
        {
            this.SetToggleBlock(true);
            this_00 = NetworkManager.Instance;
            pUVar2 = UserInfo.Instance;
            GStack_b8 = pUVar2.mGuildUserInfo;
            this_01 = new(GStack_b8.mGuildUID);
            this_00.SendPacket<HttpData_GetGuildInfo>(this_01, (KPKFOPLHEJN) =>
            {
                long NCBKBOGDOJO;
                string pSVar3;
                int iVar6;
                List<object> this_00;
                List<long> this_01;
                Dictionary<string, object> LKOBEGMOCCD;
                ChatManager pCVar7;
                TableManager this_04;
                UserInfo pUVar9;
                UILabel this_05;
                List<GuildUserObj> pLVar10;
                UI_UPGridReuse this_06;
                GameObject BGPFPBHEKJL;
                int index;
                ChatManager.WhisperTimeStamp CStack_220;

                this_00 = KPKFOPLHEJN["guild_user_list"] as List<object>;
                this_01 = new();
                this.GANAOGOPDML.Clear();
                this_01.Clear();
                index = 0;
                while (true)
                {
                    iVar6 = this_00.Count;
                    if ((iVar6) <= (index))
                    {
                        break;
                    }
                    LKOBEGMOCCD = this_00[index] as Dictionary<string, object>;
                    var auStack_138 = ServerObjectParser.ParseGuildUserObj(LKOBEGMOCCD);
                    NCBKBOGDOJO = auStack_138.mUserId;
                    pUVar9 = UserInfo.Instance;
                    var auStack_200 = pUVar9.UserInfoObj;
                    if ((NCBKBOGDOJO) != (auStack_200.mUserId))
                    {
                        pCVar7 = ChatManager.Instance;
                        CStack_220 = pCVar7.GetWhisperTimeStampInfo(NCBKBOGDOJO);
                        var pSVar8 = CStack_220.last_timestamp;
                        pCVar7 = ChatManager.Instance;
                        var iStack_240 = pCVar7.GetWhisperTimeStampInfo(NCBKBOGDOJO);
                        iVar6 = (int)iStack_240.message_count;
                        pLVar10 = this.GANAOGOPDML;
                        var auStack_200_00 = auStack_138;
                        auStack_200_00.mLatestWhisperTimeStamp = pSVar8;
                        auStack_200_00.message_count = iVar6;
                        pLVar10.Add(auStack_200_00);
                        this_01.Add(NCBKBOGDOJO);
                    }
                    index = (index) + (1);
                }
                iVar6 = this_01.Count;
                if ((iVar6) < (1))
                {
                    this.EDNPEMIGIOP = null;
                    pLVar10 = this.GANAOGOPDML;
                    pLVar10.Sort(this.CompareGuilds);
                    this_06 = this.OKANNJAGFLH;
                    iVar6 = this.GANAOGOPDML.Count;
                    this_06.UpdateSlotDatas(iVar6);
                    BGPFPBHEKJL = this.PEMLEINJLAI;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    this_05 = this.GKNMHLPDKNA;
                    this_04 = TableManager.Instance;
                    var pSVar8 = this_04.GetDescription("guild_member_22");
                    this_05.text = pSVar8;
                }
                else
                {
                    pCVar7 = ChatManager.Instance;
                    pCVar7.GetConnectUser(this_01, (FNFMGAEGLJP) =>
                    {
                        int iVar1;
                        GameObject BGPFPBHEKJL;
                        List<GuildUserObj> this_01;
                        UI_UPGridReuse this_02;

                        this.EDNPEMIGIOP = FNFMGAEGLJP;
                        this_01 = this.GANAOGOPDML;
                        this_01.Sort(this.CompareGuilds);
                        this_02 = this.OKANNJAGFLH;
                        iVar1 = this.GANAOGOPDML.Count;
                        this_02.UpdateSlotDatas(iVar1);
                        BGPFPBHEKJL = this.GDNDEKDPGNB;
                        iVar1 = this.GANAOGOPDML.Count;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) < (1));
                        return;
                    });
                }
                pUVar9 = UserInfo.Instance;
                if ((pUVar9) != (null))
                {
                    pUVar9.SetGuildAttendanceObj(KPKFOPLHEJN);
                    return;
                }
            }, true);
        }
        return;
    }

    public IEnumerator ResolveToggleBlock()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar1;
        UI_Community_ChatWhisper this_00;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00.SetToggleBlock(false);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    pWVar1 = this_00.MEFOJKMOAPI;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public int CompareFriends(FriendObj LGMPNDOONNL, FriendObj OAFDACCHLCL)
    {
        int iVar1;
        bool uVar2;
        int piVar3;
        int piVar4;
        int iStack_34;

        iStack_34 = this.GetUserChattingChannel(LGMPNDOONNL.mUserId);
        iVar1 = this.GetUserChattingChannel(OAFDACCHLCL.mUserId);
        uVar2 = Inlined.FUN_024e61bc(iStack_34, iVar1);
        if (!uVar2)
        {
            iStack_34 = this.GetUserChattingChannel(OAFDACCHLCL.mUserId);
            iVar1 = this.GetUserChattingChannel(LGMPNDOONNL.mUserId);
            piVar3 = iStack_34;
        }
        else
        {
            piVar3 = OAFDACCHLCL.message_count;
            piVar4 = LGMPNDOONNL.message_count;
            uVar2 = Inlined.FUN_024e61bc(piVar4, piVar3);
            if (uVar2)
            {
                uVar2 = Inlined.FUN_024e6cac(LGMPNDOONNL.mLatestWhisperTimeStamp, OAFDACCHLCL.mLatestWhisperTimeStamp);
                if (!uVar2)
                {
                    iVar1 = Inlined.FUN_024e6c08(OAFDACCHLCL.mLatestWhisperTimeStamp, LGMPNDOONNL.mLatestWhisperTimeStamp);
                    return iVar1;
                }
                piVar3 = OAFDACCHLCL.mLevel;
                piVar4 = LGMPNDOONNL.mLevel;
                uVar2 = Inlined.FUN_024e61bc(piVar4, piVar3);
                if (uVar2)
                {
                    iVar1 = string.Compare(LGMPNDOONNL.mNickname, OAFDACCHLCL.mNickname, true);
                    return iVar1;
                }
            }
            iVar1 = piVar4;
        }
        iVar1 = Inlined.FUN_024e6118(piVar3, iVar1);
        return iVar1;
    }

    public int CompareGuilds(GuildUserObj LGMPNDOONNL, GuildUserObj OAFDACCHLCL)
    {
        int iVar1;
        bool uVar2;
        int piVar3;
        int piVar4;
        int iStack_34;

        iStack_34 = this.GetUserChattingChannel(LGMPNDOONNL.mUserId);
        iVar1 = this.GetUserChattingChannel(OAFDACCHLCL.mUserId);
        uVar2 = Inlined.FUN_024e61bc(iStack_34, iVar1);
        if (!uVar2)
        {
            iStack_34 = this.GetUserChattingChannel(OAFDACCHLCL.mUserId);
            iVar1 = this.GetUserChattingChannel(LGMPNDOONNL.mUserId);
            piVar3 = iStack_34;
        }
        else
        {
            piVar3 = OAFDACCHLCL.message_count;
            piVar4 = LGMPNDOONNL.message_count;
            uVar2 = Inlined.FUN_024e61bc(piVar4, piVar3);
            if (uVar2)
            {
                uVar2 = Inlined.FUN_024e6cac(LGMPNDOONNL.mLatestWhisperTimeStamp, OAFDACCHLCL.mLatestWhisperTimeStamp);
                if (!uVar2)
                {
                    iVar1 = Inlined.FUN_024e6c08(OAFDACCHLCL.mLatestWhisperTimeStamp, LGMPNDOONNL.mLatestWhisperTimeStamp);
                    return iVar1;
                }
                piVar3 = OAFDACCHLCL.mLevel;
                piVar4 = LGMPNDOONNL.mLevel;
                uVar2 = Inlined.FUN_024e61bc(piVar4, piVar3);
                if (uVar2)
                {
                    iVar1 = string.Compare(LGMPNDOONNL.mNickname, OAFDACCHLCL.mNickname, true);
                    return iVar1;
                }
            }
            iVar1 = piVar4;
        }
        iVar1 = Inlined.FUN_024e6118(piVar3, iVar1);
        return iVar1;
    }

    public int GetUserChattingChannel(long LACPDNMMLBI)
    {
        int index;
        int iVar1;
        List<UserChatInfo> this_02;
        UserChatInfo TVar2;

        var userID = LACPDNMMLBI;
        this_02 = this.EDNPEMIGIOP;
        if ((this_02) != (null))
        {
            index = this_02.FindIndex((LGMPNDOONNL) => LGMPNDOONNL.channel_user_id == userID);
            if ((-(1)) < (index))
            {
                iVar1 = this.EDNPEMIGIOP.Count;
                if ((index) < (iVar1))
                {
                    if ((this.EDNPEMIGIOP) != (null))
                    {
                        TVar2 = this.EDNPEMIGIOP[index];
                        return (TVar2.user_group_num) % (1000);
                    }
                }
            }
        }
        return -(1);
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool HPEJCKPDIBM;
        int PPKALMHACFN;
        WhisperSlot this_00;
        string IBNNNEKJJJF;
        object IPJKHGDPJFJ;
        int IDMNGAEOCBB;
        long BPEEGAMCDDK;
        long lVar2;
        GuildUserObj GStack_138;
        FriendObj GStack_c0;

        this_00 = KPABBBGBLAP.GetComponent<WhisperSlot>();
        this_00.Init();
        if ((this.JPDLBCHGGGP) == (0))
        {
            GStack_c0 = this.FEEGLJLGLFF[FGNBLEPEEJI];
            BPEEGAMCDDK = GStack_c0.mUserId;
            IPJKHGDPJFJ = Inlined.FUN_01a26d10(GStack_c0);
            IBNNNEKJJJF = UtilityClass.StrFormat("{0}", IPJKHGDPJFJ);
            lVar2 = this.mSelectedUserId;
            PPKALMHACFN = this.GetUserChattingChannel(GStack_c0.mUserId);
            IDMNGAEOCBB = 0;
            HPEJCKPDIBM = (lVar2) == (GStack_c0.mUserId);
            GStack_138.mLevel = GStack_c0.mLevel;
            GStack_138.mRepresentativeCharId = GStack_c0.mRepresentativeCharId;
            GStack_138.mRepresentativeCostumeId = GStack_c0.mRepresentativeCostumeId;
            this_00.SetData(IDMNGAEOCBB, BPEEGAMCDDK, IBNNNEKJJJF, GStack_138.mLevel, HPEJCKPDIBM, PPKALMHACFN, GStack_138.mRepresentativeCharId, GStack_138.mRepresentativeCostumeId, (long BPEEGAMCDDK, string IBNNNEKJJJF) =>
            {
                this.SetUser(BPEEGAMCDDK, IBNNNEKJJJF);
                this.CloseSelectUI();
                return;
            });
        }
        else
        {
            GStack_138 = this.GANAOGOPDML[FGNBLEPEEJI];
            IBNNNEKJJJF = UtilityClass.StrFormat("{0}", GStack_138.mNickname);
            lVar2 = this.mSelectedUserId;
            PPKALMHACFN = this.GetUserChattingChannel(GStack_138.mUserId);
            IDMNGAEOCBB = 0;
            HPEJCKPDIBM = (lVar2) == (GStack_138.mUserId);
            BPEEGAMCDDK = GStack_138.mUserId;
            this_00.SetData(IDMNGAEOCBB, BPEEGAMCDDK, IBNNNEKJJJF, GStack_138.mLevel, HPEJCKPDIBM, PPKALMHACFN, GStack_138.mRepresentativeCharId, GStack_138.mRepresentativeCostumeId, (long BPEEGAMCDDK, string IBNNNEKJJJF) =>
            {
                this.SetUser(BPEEGAMCDDK, IBNNNEKJJJF);
                this.CloseSelectUI();
                return;
            });
        }
        return;
    }

    public void ToggleFriendAction()
    {
        bool bVar1;
        GameObject pGVar2;

        bVar1 = this.HHBEMNDIJPH.value;
        if (bVar1)
        {
            this.JPDLBCHGGGP = ListType.Friend;
            pGVar2 = this.PEMLEINJLAI;
            UtilityClass.SetActiveSafe(pGVar2, false);
            this.SetFriendList();
            return;
        }
        pGVar2 = this.GDNDEKDPGNB;
        UtilityClass.SetActiveSafe(pGVar2, false);
        return;
    }

    public void ToggleGuildAction()
    {
        bool bVar1;
        GameObject pGVar2;

        bVar1 = this.ODFMKJAIDLP.value;
        if (bVar1)
        {
            this.JPDLBCHGGGP = ListType.Guild;
            pGVar2 = this.GDNDEKDPGNB;
            UtilityClass.SetActiveSafe(pGVar2, false);
            this.SetGuildList();
            return;
        }
        pGVar2 = this.PEMLEINJLAI;
        UtilityClass.SetActiveSafe(pGVar2, false);
        return;
    }

    public void SetUser(long NCBKBOGDOJO, string IBNNNEKJJJF)
    {
        string LNENGBAHBKI;
        ChatManager this_00;
        UILabel this_01;
        
        var mSelectedUserId = NCBKBOGDOJO;
        this_01 = this.LJGPIBIDCMC;
        LNENGBAHBKI = UtilityClass.StrFormat("{0}", IBNNNEKJJJF);
        this_01.text = LNENGBAHBKI;
        this_00 = ChatManager.Instance;
        this_00.LoadUserWhisper(NCBKBOGDOJO, () =>
        {
            bool bVar2;
            UIManager this_00;
            UI_Community_Chat this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
            bVar2 = this_01 != null;
            if (bVar2)
            {
                bVar2 = this_01.IsActive();
                if (bVar2)
                {
                    this_01.SetWhisperNoUser(false);
                    this_01.SetWhisperScroll();
                }
            }
            return;
        });
        return;
    }

}