using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_MailboxSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject AOLNFIBCENL;
    private GameObject CBCKNIIAEMG;
    private UILabel MKLOPPKJOPM;
    private UISprite NJHPCANBICL;
    private GameObject GPGBJOABDAH;
    private UISprite JBFJCHLNKBD;
    private UISprite[] KNCCHFDLCFG;
    private UISprite HPFILEGLBOF;
    private GameObject PEMIFMANBPP;
    private UISprite[] EPANCGMMFBD;
    private UISprite KAOHPOHIDGL;
    private UISprite HIFAJHOGBOI;
    private UISprite IMEFBGACNFI;
    private GameObject HPJOAFFJANN;
    private UISprite PMMKEBLHHKF;
    private GameObject HDHKNNAIHBP;
    private UILabel OLFKONOCDCO;
    private GameObject KANGPBBCPOB;
    private UILabel BGGKHINFCHJ;
    private UILabel JOHBLLDMNCJ;
    private UILabel INEJCLDLMMF;
    private UIButton GALKCHPIKJA;
    private UISprite MPJDPCIEBOM;
    private GameObject FCHPBGMDCPM;
    private GameDefine.MailBoxObj CGGGCFPHIPA;
    private Action ALENGOLELHN;
    private UI_Mailbox KPOHJPCKGGA;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        UISprite[] pUVar5;
        UIButton pUVar8;
        TableManager this_00;

        string LNENGBAHBKI;
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Reward");
        pGVar2 = pTVar1.gameObject;
        this.AOLNFIBCENL = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Item");
        pGVar2 = pTVar1.gameObject;
        this.CBCKNIIAEMG = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Item/Label_Info");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.MKLOPPKJOPM = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Item/Item");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.NJHPCANBICL = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Item/Portrait_Char");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.MPJDPCIEBOM = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char");
        pGVar2 = pTVar1.gameObject;
        this.GPGBJOABDAH = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/Moverange");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.JBFJCHLNKBD = pUVar4;
        pUVar5 =  new UISprite[6];
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade0");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[0] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade1");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[1] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade2");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[2] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade3");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[3] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade4");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[4] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade5");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[5] = pUVar4;
        this.KNCCHFDLCFG = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/Portrait");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.HPFILEGLBOF = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip");
        pGVar2 = pTVar1.gameObject;
        this.PEMIFMANBPP = pGVar2;
        pUVar5 = new UISprite[6];
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade0");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[0] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade1");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[1] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade2");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[2] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade3");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[3] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade4");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[4] = pUVar4;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade5");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            pUVar5[5] = pUVar4;
            this.EPANCGMMFBD = pUVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/SetIcon");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.KAOHPOHIDGL = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/Portrait");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.HIFAJHOGBOI = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/Portrait/Back");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.IMEFBGACNFI = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Profile");
            pGVar2 = pTVar1.gameObject;
            this.HPJOAFFJANN = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Profile/Texture");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.PMMKEBLHHKF = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("NormalText");
            pGVar2 = pTVar1.gameObject;
            this.HDHKNNAIHBP = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("NormalText/Label_Name");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.OLFKONOCDCO = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("FriendPointText");
            pGVar2 = pTVar1.gameObject;
            this.KANGPBBCPOB = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("FriendPointText/Label_Name");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.BGGKHINFCHJ = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("FriendPointText/Label_Friendship_Num");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.JOHBLLDMNCJ = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Time/Icon/Label_Day");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.INEJCLDLMMF = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn_Get/Background");
            pUVar8 = pTVar1.GetComponent<UIButton>();
            this.GALKCHPIKJA = pUVar8;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Fx");
            pGVar2 = pTVar1.gameObject;
            this.FCHPBGMDCPM = pGVar2;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pTVar1 = this.JJMOAMBLDHO.Find("Btn_Get/Background/Label_Visit");
            pUVar3 = pTVar1.GetComponentInChildren<UILabel>();
            this_00 = TableManager.Instance;
            if ((this_00) != (null))
            {
                LNENGBAHBKI = this_00.GetDescription("letter_sys_007");
                if ((pUVar3) != (null))
                {
                    pUVar3.text = LNENGBAHBKI;
                    return;
                }
            }
        }
    }

    public void SetData(MailBoxObj BGPFPBHEKJL, Action BODIMOANDDD)
    {
        byte bVar1;
        EGAME_GOODS_TYPE uVar2;
        bool bVar3;
        UIManager this_00;
        UI_Mailbox pUVar4;
        UI_MailboxSlot pUVar5;
        string LNENGBAHBKI;
        GameObject pGVar7;
        UILabel this_02;

        this_00 = UIManager.Instance;
        pUVar4 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Mailbox) as UI_Mailbox;
        this.KPOHJPCKGGA = pUVar4;
        this.ALENGOLELHN = BODIMOANDDD;
        pGVar7 = this.AOLNFIBCENL;
        uVar2 = this.CGGGCFPHIPA.mGoodsType;
        UtilityClass.SetActiveSafe(pGVar7, (uVar2) != EGAME_GOODS_TYPE.FRIENDSHIP_POINT);
        UtilityClass.SetActiveSafe(this.HDHKNNAIHBP, (this.CGGGCFPHIPA.mGoodsType) != EGAME_GOODS_TYPE.FRIENDSHIP_POINT);
        UtilityClass.SetActiveSafe(this.HPJOAFFJANN, (this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.FRIENDSHIP_POINT);
        bVar3 = (this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.FRIENDSHIP_POINT;
        UtilityClass.SetActiveSafe(this.KANGPBBCPOB, bVar3);
        pGVar7 = this.FCHPBGMDCPM;
        bVar3 = this.IsRandomBoxEquipChoose();
        UtilityClass.SetActiveSafe(pGVar7, bVar3);
        pUVar5 = this;
        if ((this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.FRIENDSHIP_POINT)
        {
            this.SetFriendUI();
        }
        else
        {
            this.SetNormalUI();
        }
        this_02 = this.INEJCLDLMMF;
        LNENGBAHBKI = pUVar5.GetTimeString(this.CGGGCFPHIPA.mLimitTime);
        if ((this_02) != (null))
        {
            this_02.text = LNENGBAHBKI;
            if ((this.GALKCHPIKJA) != (null))
            {
                EventDelegate.Set(this.GALKCHPIKJA.onClick, ClickGet);
                return;
            }
        }
    }

}