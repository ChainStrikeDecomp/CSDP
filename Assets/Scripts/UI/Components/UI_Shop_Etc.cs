using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

public class UI_Shop_Etc : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UIScrollView IHNKHGMGELB;
    private UITable ODAMIKCNFEE;
    private UI_Shop_NormalSlot HJKAGCCIABM;
    private List<UI_Shop_NormalSlot> ADDKAAINAKP;
    private List<GameDefine.ShopStr> HLPNNJFFNAJ;
    private Action<GameDefine.ShopStr> CFBEMLFHCDL;
    public UI_Shop_Talk mTalk;
    private bool DEALLOODDFN;
    private GameObject NELPNOHAGDB;

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UIScrollView pUVar3;
        UITable pUVar4;
        GameObject pGVar5;
        UI_Shop_NormalSlot this_00;
        UI_Shop_Talk pUVar6;
        string n;

        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Scroll View");
        pUVar3 = pTVar2.GetComponent<UIScrollView>();
        this.IHNKHGMGELB = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Scroll View/Table");
        pUVar4 = pTVar2.GetComponent<UITable>();
        this.ODAMIKCNFEE = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Scroll View/Slot");
        pGVar5 = pTVar2.gameObject;
        if ((pGVar5) != (null))
        {
            this_00 = pGVar5.AddComponent<UI_Shop_NormalSlot>();
            this.HJKAGCCIABM = this_00;
            pGVar5 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pTVar2 = this.JJMOAMBLDHO.Find("Group_Character");
            pGVar5 = pTVar2.gameObject;
            if ((pGVar5) != (null))
            {
                pUVar6 = pGVar5.AddComponent<UI_Shop_Talk>();
                this.mTalk = pUVar6;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Btn_Chat");
                bVar1 = pTVar2 != null;
                pTVar2 = this.transform;
                n = "UI_Shop_Guild_Battle_Btn_Chat";
                if (bVar1)
                {
                    n = "Btn_Chat";
                }
                pTVar2 = pTVar2.Find(n);
                this.ChatSetting(pTVar2);
                return;
            }
        }
    }

    public void ChatSetting(Transform MCLAGEIGKFF)
    {
        eMAIN_UI UVar3;
        GameObject pGVar4;
        UIButton this_00;
        Transform pTVar5;
        UIManager pUVar6;
        UI_ChatBar this_01;
        List<EventDelegate> GKMEFHBPPKM;

        pGVar4 = MCLAGEIGKFF.gameObject;
        pGVar4.SetActive(true);
        this_00 = MCLAGEIGKFF.GetComponent<UIButton>();
        GKMEFHBPPKM = this_00.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar5 = this_00.transform;
        pTVar5 = pTVar5.Find("Background/Badge");
        pGVar4 = pTVar5.gameObject;
        this.NELPNOHAGDB = pGVar4;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pUVar6 = UIManager.Instance;
        UVar3 = pUVar6.GetCurrentMainUiType();
        if ((UVar3) == (UIManager.eMAIN_UI.UI_Lobby))
        {
            pUVar6 = UIManager.Instance;
            this_01 = pUVar6.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        }
        else
        {
            pUVar6 = UIManager.Instance;
            this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        }
        pTVar5 = this_00.transform;
        this_01.Init_1(pTVar5, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        return;
    }

    public void Set(List<ShopStr> CLPCNOCINAL, Action<ShopStr> KECDAHMHGMD, bool GFIPEAAINFG)
    {
        bool bVar1;
        int iVar2;
        UI_Shop_NormalSlot this_00;
        GameObject BGPFPBHEKJL;
        UI_Shop_NormalSlot pUVar3;
        UITable pUVar7;
        int index;
        int iVar8;
        List<ShopStr> this_02;
        ShopStr GStack_460;
        ShopStr GStack_360;
        ShopStr GStack_260;
        ShopStr GStack_160;

        CLPCNOCINAL.Sort((ShopStr LGMPNDOONNL, ShopStr OAFDACCHLCL) =>
        {
            int iVar1;

            iVar1 = Inlined.FUN_024e6118(LGMPNDOONNL.mDisplayOrder, OAFDACCHLCL.mDisplayOrder);
            return iVar1;
        });
        this.HLPNNJFFNAJ = CLPCNOCINAL;
        this.CFBEMLFHCDL = KECDAHMHGMD;
        iVar8 = 0;
        while (true)
        {
            iVar2 = this.ADDKAAINAKP.Count;
            if ((iVar2) <= (iVar8))
            {
                index = 0;
                bVar1 = false;
                iVar8 = 0;
                do
                {
                    iVar2 = this.HLPNNJFFNAJ.Count;
                    if ((iVar2) <= (index))
                    {
                        if (GFIPEAAINFG)
                        {
                            pUVar7 = this.ODAMIKCNFEE;
                            pUVar7.Reposition();
                            this.IHNKHGMGELB.ResetPosition();
                        }
                        this.DEALLOODDFN = true;
                        return;
                    }
                    GStack_160 = this.HLPNNJFFNAJ[index];
                    if ((GStack_160.mProductSize) == Shop_Product_Size.Big)
                    {
                        pUVar3 = this.GetSlot(iVar8);
                        GStack_160 = this.HLPNNJFFNAJ[index];
                        GStack_260 = GStack_160;
                        pUVar3.SetBig(GStack_260, this.BuyAction);
                        bVar1 = false;
                        iVar8 = (iVar8) + (1);
                    }
                    else
                    {
                        GStack_160 = this.HLPNNJFFNAJ[index];
                        if ((GStack_160.mProductSize) == Shop_Product_Size.Small)
                        {
                            pUVar3 = this.GetSlot(iVar8);
                            this_02 = this.HLPNNJFFNAJ;
                            if (bVar1)
                            {
                                GStack_160 = this_02[index];
                                GStack_360 = GStack_160;
                                pUVar3.SetSmallRight(GStack_360, this.BuyAction);
                                iVar8 = (iVar8) + (1);
                            }
                            else
                            {
                                GStack_160 = this_02[index];
                                GStack_460 = GStack_160;
                                pUVar3.SetSmallLeft(GStack_460, this.BuyAction);
                            }
                            bVar1 = !bVar1;
                        }
                    }
                    index = (index) + (1);
                } while (true);
            }
            this_00 = this.ADDKAAINAKP[iVar8];
            if ((this_00) == (null))
            {
                break;
            }
            BGPFPBHEKJL = this_00.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            iVar8 = (iVar8) + (1);
        }
    }

    public void Start()
    {
        IEnumerator routine;
        ChatManager this_00;

        routine = this.FirstPosition();
        this.StartCoroutine(routine);
        this_00 = ChatManager.Instance;
        this_00.SubscribeWhisper(this.NELPNOHAGDB);
        return;
    }

    public UI_Shop_Etc()
    {
        List<UI_Shop_NormalSlot> this_00;

        this_00 = new();
        this.ADDKAAINAKP = this_00;
        return;
    }

    public IEnumerator FirstPosition()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIScrollView pUVar1;
        UI_Shop_Etc pUVar2;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar2 = this;
                DKPPOLODFOJ = -(1);
                pUVar1 = pUVar2.IHNKHGMGELB;
                pUVar1.SetDragAmount(0, 0, false);
                if ((pUVar2.DEALLOODDFN) != (false))
                {
                    yield break;
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void BuyAction(ShopStr IBGOEPGMGBN)
    {
        ShopStr GStack_130;

        var this_00 = this.CFBEMLFHCDL;
        var auStack_230 = IBGOEPGMGBN;
        GStack_130 = auStack_230;
        this_00.Invoke(GStack_130);
        return;
    }

    public UI_Shop_NormalSlot GetSlot(int IDMNGAEOCBB)
    {
        bool bVar1;
        int iVar2;
        UI_Shop_NormalSlot this_00;
        Transform pTVar3;
        UI_Shop_NormalSlot original;
        string value;
        UI_Shop_NormalSlot x;
        int iStack_34;

        iVar2 = this.ADDKAAINAKP.Count;
        if ((IDMNGAEOCBB) < (iVar2))
        {
            this_00 = this.ADDKAAINAKP[IDMNGAEOCBB];
        }
        else
        {
            bVar1 = this == null;
            this_00 = null;
            if (!(bVar1))
            {
                x = this.HJKAGCCIABM;
                bVar1 = x == null;
                if (bVar1)
                {
                    pTVar3 = this.JJMOAMBLDHO.Find("Scroll View/Slot");
                    original = pTVar3.GetComponent<UI_Shop_NormalSlot>();
                    this.HJKAGCCIABM = original;
                }
                else
                {
                    original = this.HJKAGCCIABM;
                }
                this_00 = Instantiate<UI_Shop_NormalSlot>(original);
                var this_01 = this_00.gameObject;
                iStack_34 = IDMNGAEOCBB;
                value = UtilityClass.StrFormat("slot_{0}", iStack_34);
                this_01.name = value;
                pTVar3 = this.ODAMIKCNFEE.transform;
                this_00.InitVertical(pTVar3);
                this.ADDKAAINAKP.Add(this_00);
            }
        }
        return this_00;
    }
}