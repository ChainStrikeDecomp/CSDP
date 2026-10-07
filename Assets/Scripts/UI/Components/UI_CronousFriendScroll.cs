using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_CronousFriendScroll : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject LJKCGPKBBLF;
    private GameObject MBCAPAJFOND;
    private GameObject LLJPLIMGGHF;
    private Transform BHLKLDPIONH;
    private UIGrid KNLGJKILICE;
    private List<Slot> ADDKAAINAKP;
    private List<GameDefine.FriendCronusInfoObj> FEEGLJLGLFF;

    private class Slot : MonoBehaviour
    {
        private UISprite PMMKEBLHHKF;
        private UIButton BLPLCMNDAPE;
        private UILabel JNOCGLGJCKH;

        public void Awake()
        {
            Transform pTVar1;
            Transform this_00;
            UISprite pUVar2;
            UIButton pUVar3;
            UILabel pUVar4;

            pTVar1 = this.transform;
            this_00 = pTVar1.Find("Profile");
            pUVar2 = this_00.GetComponent<UISprite>();
            this.PMMKEBLHHKF = pUVar2;
            if ((pTVar1) != (null))
            {
                pUVar3 = pTVar1.GetComponent<UIButton>();
                this.BLPLCMNDAPE = pUVar3;
                pTVar1 = pTVar1.Find("Label_Lv");
                pUVar4 = pTVar1.GetComponent<UILabel>();
                this.JNOCGLGJCKH = pUVar4;
                return;
            }
        }

        public void Set(int LBHJDPEKBFF, long NCBKBOGDOJO, int OMAHPJCPLCM)
        {
            TableManager this_01;
            string pSVar1;
            List<EventDelegate> GKMEFHBPPKM;
            UILabel this_03;
            UISprite AFGHGGHIJIN;
            int iStack_44;

            this_03 = this.JNOCGLGJCKH;
            this_01 = TableManager.Instance;
            pSVar1 = this_01.GetDescription("common0027");
            iStack_44 = OMAHPJCPLCM;
            pSVar1 = UtilityClass.StrFormat(pSVar1, iStack_44);
            this_03.text = pSVar1;
            AFGHGGHIJIN = this.PMMKEBLHHKF;
            UIUtilityClass.SetSprite_RepresentativeCharacter(LBHJDPEKBFF, AFGHGGHIJIN, 0);
            var selectedFriendId = NCBKBOGDOJO;
            GKMEFHBPPKM = this.BLPLCMNDAPE.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                NetworkManager this_00;
                HttpData_GetUserInfo this_01;
                long NCBKBOGDOJO;

                this_00 = NetworkManager.Instance;
                NCBKBOGDOJO = selectedFriendId;
                this_01 = new(NCBKBOGDOJO);
                this_00.SendPacket<HttpData_GetUserInfo>(this_01, (Dictionary<string, object> CABEIFEDMFA) =>
                {
                    bool bVar2;
                    int EEMBMICGNJJ;
                    int DMADOBKMJCC;
                    Dictionary<string, object> GDCDAPAAKAG;
                    UIManager pUVar3;
                    UI_Cronous this_00;
                    UI_Community_Info_Popup this_01;
                    object pUVar4;
                    string NJOIIICCHFM;

                    bVar2 = CABEIFEDMFA.ContainsKey("user_info");
                    if (!(bVar2))
                    {
                        return;
                    }
                    bVar2 = CABEIFEDMFA.ContainsKey("representative");
                    if (!(bVar2))
                    {
                        return;
                    }
                    bVar2 = CABEIFEDMFA.ContainsKey("battle_score");
                    if (!(bVar2))
                    {
                        return;
                    }
                    bVar2 = CABEIFEDMFA.ContainsKey("guild_name");
                    if (!(bVar2))
                    {
                        return;
                    }
                    GDCDAPAAKAG = CABEIFEDMFA["user_info"] as Dictionary<string, object>;
                    var GStack_380 = ServerObjectParser.ParseUserInfoObj(GDCDAPAAKAG);
                    var auStack_128 = GStack_380;
                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.GetCurrentMainUI() as UI_Cronous;
                    this_00.SetParticleObjects(false);
                    pUVar3 = UIManager.Instance;
                    this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Community_Info_Popup) as UI_Community_Info_Popup;
                    var auStack_448 = auStack_128;
                    pUVar4 = CABEIFEDMFA["representative"];
                    EEMBMICGNJJ = Convert.ToInt32(pUVar4);
                    pUVar4 = CABEIFEDMFA["battle_score"];
                    DMADOBKMJCC = Convert.ToInt32(pUVar4);
                    pUVar4 = CABEIFEDMFA["guild_name"];
                    NJOIIICCHFM = Convert.ToString(pUVar4);
                    var auStack_2b8 = auStack_448;
                    var auStack_1f0 = auStack_2b8;
                    if ((this_01) != (null))
                    {
                        var GStack_510 = auStack_1f0;
                        this_01.Init(GStack_510, EEMBMICGNJJ, DMADOBKMJCC, NJOIIICCHFM, UI_Community_Info_Popup.OpenType.Cronous, () =>
                        {
                            UIManager this_00;
                            UI_Cronous this_01;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.GetCurrentMainUI() as UI_Cronous;
                            this_01.SetParticleObjects(true);
                            return;
                        });
                        return;
                    }
                }, true);
                return;
            });
            return;
        }
    }

    public void Init(int DPBKIMFLPJN)
    {
        bool bVar1;
        int iVar2;
        GameInfo this_00;
        List<FriendCronusInfoObj> pLVar3;
        GameObject pGVar4;
        Slot this_01;
        UIGrid pUVar5;
        int iVar6;

        this_00 = GameInfo.Instance;
        pLVar3 = this_00.GetFriendCronusListByFloor(DPBKIMFLPJN);
        this.FEEGLJLGLFF = pLVar3;
        pGVar4 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pGVar4 = this.LJKCGPKBBLF;
        iVar2 = this.FEEGLJLGLFF.Count;
        UtilityClass.SetActiveSafe(pGVar4, (3) < (iVar2));
        pGVar4 = this.MBCAPAJFOND;
        iVar2 = this.FEEGLJLGLFF.Count;
        UtilityClass.SetActiveSafe(pGVar4, (3) < (iVar2));
        iVar6 = 0;
        while (true)
        {
            iVar2 = this.ADDKAAINAKP.Count;
            if ((iVar2) <= (iVar6))
            {
                break;
            }
            this_01 = this.ADDKAAINAKP[iVar6];
            pGVar4 = this_01.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            iVar6 = (iVar6) + (1);
        }
        pGVar4 = this.gameObject;
        iVar2 = this.FEEGLJLGLFF.Count;
        UtilityClass.SetActiveSafe(pGVar4, ((0) < (DPBKIMFLPJN)) && ((0) < (iVar2)));
        pGVar4 = this.gameObject;
        bVar1 = pGVar4.activeSelf;
        if (!(bVar1))
        {
            return;
        }
        iVar6 = 0;
        while (true)
        {
            iVar2 = this.FEEGLJLGLFF.Count;
            if ((iVar2) <= (iVar6))
            {
                break;
            }
            this.AddSlot(iVar6);
            iVar6 = (iVar6) + (1);
        }
        pUVar5 = this.KNLGJKILICE;
        pUVar5.Reposition();
        return;
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIGrid pUVar3;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("L_Arrow");
        pGVar2 = pTVar1.gameObject;
        this.LJKCGPKBBLF = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("R_Arrow");
        pGVar2 = pTVar1.gameObject;
        this.MBCAPAJFOND = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Profile/Grid");
        this.BHLKLDPIONH = pTVar1;
        pUVar3 = pTVar1.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Profile/Slot");
        pGVar2 = pTVar1.gameObject;
        this.LLJPLIMGGHF = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        return;
    }

    public UI_CronousFriendScroll()
    {
        List<Slot> this_00;

        this_00 = new();
        this.ADDKAAINAKP = this_00;
        return;
    }

    public void AddSlot(int IDMNGAEOCBB)
    {
        int iVar1;
        Slot this_00;
        Transform pTVar2;
        string value;
        GameObject BGPFPBHEKJL;
        GameObject pUVar3;
        Vector3 value_00;
        FriendCronusInfoObj GStack_c0;
        FriendCronusInfoObj GStack_a0;
        FriendCronusInfoObj GStack_80;

        iVar1 = this.ADDKAAINAKP.Count;
        if ((IDMNGAEOCBB) < (iVar1))
        {
            this_00 = this.ADDKAAINAKP[IDMNGAEOCBB];
        }
        else
        {
            pUVar3 = this.LLJPLIMGGHF;
            pUVar3 = Instantiate<GameObject>(pUVar3);
            this_00 = pUVar3.AddComponent<Slot>();
            pTVar2 = this_00.transform;
            pTVar2.parent = this.BHLKLDPIONH;
            pTVar2 = this_00.transform;
            value_00 = Vector3.one;
            pTVar2.localScale = value_00;
            value = UtilityClass.StrFormat("item_{0}", IDMNGAEOCBB);
            this_00.name = value;
            this.ADDKAAINAKP.Add(this_00);
        }
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        GStack_80 = this.FEEGLJLGLFF[IDMNGAEOCBB];
        GStack_a0 = this.FEEGLJLGLFF[IDMNGAEOCBB];
        GStack_c0 = this.FEEGLJLGLFF[IDMNGAEOCBB];
        this_00.Set(GStack_80.mRepresentCharId, GStack_a0.mUserId, GStack_c0.mLevel);
        return;
    }
}