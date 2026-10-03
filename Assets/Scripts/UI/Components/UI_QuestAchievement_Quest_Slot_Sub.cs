using Goto;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_QuestAchievement_Quest_Slot_Sub : UI_QuestAchievement_Quest_Slot
{
    private GameObject PGDEPKIEMAJ;
    private GameObject EKEJEIBHNOL;
    private GameObject BGMKCAHLFKD;
    private GameObject LMHBIBGAHEG;
    private GameObject FAMDGBHIIFK;
    private UILabel IICANPMPENE;
    private UILabel JCPLOBGOOGA;
    private UILabel AGHDJKNCMGF;
    private UILabel IMIAHLBLMCJ;
    private UILabel MOAHNOAMKPA;
    private UILabel OCDBOJLKBHG;
    private UILabel BPGOADHFCGH;
    private UILabel OIBNIHHJADF;
    private UISprite ADPGKHJFOIO;
    private UISprite PHLKOKIHKLC;
    private UISprite CKLKHOAANPH;
    private UILabel AANOLOCJADB;
    private UILabel BPEHCFPLGIB;

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        UIButton pUVar4;
        Callback pEVar5;
        UISprite pUVar6;
        TableManager this_00;
        string LNENGBAHBKI;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pTVar1 = pTVar1.Find("Bar_Side_Simple");
        pGVar2 = pTVar1.gameObject;
        this.PGDEPKIEMAJ = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Simple/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.IICANPMPENE = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Simple/Btn_Down");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            this.ChangeState(State.Detail);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail");
        pGVar2 = pTVar1.gameObject;
        this.EKEJEIBHNOL = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.JCPLOBGOOGA = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Group_Reward/Label_chapter");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.AGHDJKNCMGF = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Light/Portrait");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Group_Reward/Group_Item/Label_Item/Icon");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Group_Reward/Group_Item/Label_Item");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.AANOLOCJADB = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Group_Reward/Label_chapter/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.IMIAHLBLMCJ = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Group_Reward/Btn_Connect/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BPEHCFPLGIB = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Group_Reward/Btn_Connect/Background");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.CKLKHOAANPH = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Btn_Down");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            this.ChangeState(State.Simple);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Detail/Group_Reward/Btn_Connect");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            int iVar1;
            bool bVar2;
            TableManager this_00;
            string GKPINPJNDFO;

            iVar1 = this.KNMJKOEKELH.mID;
            bVar2 = Quest.Manager.IsClear(iVar1);
            if (!(bVar2))
            {
                ToMove.Excute((Goto.Type)this.KNMJKOEKELH.mGoto_Type, true, this.KNMJKOEKELH.mGoto_Value, 0);
                return;
            }
            iVar1 = this.KNMJKOEKELH.mID;
            this_00 = TableManager.Instance;
            GKPINPJNDFO = this_00.GetDescription(this.KNMJKOEKELH.mCondition_Desc);
            Quest.Manager.ReqReward(iVar1, GKPINPJNDFO);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Locked");
        pGVar2 = pTVar1.gameObject;
        this.BGMKCAHLFKD = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Locked/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.MOAHNOAMKPA = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Clear");
        pGVar2 = pTVar1.gameObject;
        this.LMHBIBGAHEG = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Clear/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.OCDBOJLKBHG = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Clear/Btn_Down");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            this.ChangeState(State.Clear_Detail);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Clear_Detail");
        pGVar2 = pTVar1.gameObject;
        this.FAMDGBHIIFK = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Clear_Detail/Group_Reward/Label_chapter");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.OIBNIHHJADF = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Clear_Detail/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BPGOADHFCGH = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Clear_Detail/Group_Reward/Label_Clear");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("common2015");
        pUVar3.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Side_Clear_Detail/Btn_Down");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            this.ChangeState(State.Clear);
            return;
        });
        return;
    }

    public virtual void EventHandler(int LNENGBAHBKI)
    {
        QuestMainStr GStack_70;

        GStack_70 = this.KNMJKOEKELH;
        this.SetData(GStack_70, this.BJKHOEDNLOB);
        return;
    }

    public UI_QuestAchievement_Quest_Slot_Sub SetData(QuestMainStr HHHAAPFAKPI, UITable PGOLDJJCLBL)
    {
        int DACPJPKFMAG;
        TableManager pTVar1;
        string pSVar2;
        bool uVar3;
        UI_QuestAchievement_Quest_Slot.State IINBFAGPPKF;
        string ppSVar5;
        UILabel pUVar6;

        this.KNMJKOEKELH = HHHAAPFAKPI;
        this.BJKHOEDNLOB = PGOLDJJCLBL;
        this.ADPGKHJFOIO.spriteName = this.KNMJKOEKELH.mIcon_Res;
        pUVar6 = this.AGHDJKNCMGF;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription(this.KNMJKOEKELH.mCondition_Desc);
        pUVar6.text = pSVar2;
        DACPJPKFMAG = this.KNMJKOEKELH.mID;
        var auStack_a8 = Quest.Manager.Get(DACPJPKFMAG);
        var auStack_80 = auStack_a8;
        uVar3 = Inlined.FUN_01b27ae4(auStack_80);
        pUVar6 = this.IMIAHLBLMCJ;
        int pEVar4;
        int IBCMBJBAJOD;
        if (!uVar3)
        {
            pEVar4 = auStack_80.mCondition_Value;
            IBCMBJBAJOD = this.KNMJKOEKELH.mCondition_Value;
            ppSVar5 = "({0}/{1})";
        }
        else
        {
            pEVar4 = this.KNMJKOEKELH.mCondition_Value;
            IBCMBJBAJOD = this.KNMJKOEKELH.mCondition_Value;
            ppSVar5 = "[20F020]({0}/{1})[-]";
        }
        pSVar2 = UtilityClass.StrFormat_1(ppSVar5, pEVar4, IBCMBJBAJOD);
        pUVar6.text = pSVar2;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription(this.KNMJKOEKELH.mTitle);
        this.IICANPMPENE.text = pSVar2;
        if ((this.JCPLOBGOOGA) != (null))
        {
            this.JCPLOBGOOGA.text = pSVar2;
            this.MOAHNOAMKPA.text = pSVar2;
            this.OCDBOJLKBHG.text = pSVar2;
            this.BPGOADHFCGH.text = pSVar2;
            pUVar6 = this.OIBNIHHJADF;
            if ((this.AGHDJKNCMGF) != (null))
            {
                pSVar2 = this.AGHDJKNCMGF.text;
                pUVar6.text = pSVar2;
                var iStack_44 = 0;
                this.GetRewardInfo(this.KNMJKOEKELH.mReward_ID, this.PHLKOKIHKLC, out iStack_44);
                pUVar6 = this.AANOLOCJADB;
                pSVar2 = UtilityClass.StrFormat("x {0}", iStack_44);
                if ((pUVar6) != (null))
                {
                    pUVar6.text = pSVar2;
                    uVar3 = Inlined.FUN_01b27a98(auStack_80);
                    if (!uVar3)
                    {
                        IINBFAGPPKF = State.Locked;
                    }
                    else
                    {
                        uVar3 = Inlined.FUN_01b27b14(auStack_80);
                        IINBFAGPPKF = State.Clear;
                        if (!uVar3)
                        {
                            IINBFAGPPKF = State.Detail;
                        }
                    }
                    this.ChangeState(IINBFAGPPKF);
                    return this;
                }
            }
        }
        return this;
    }

    public void ChangeState(State IINBFAGPPKF)
    {
        int DACPJPKFMAG;
        bool bVar2;
        TableManager pTVar3;
        string pSVar4;
        string ppSVar5;
        UITable pUVar6;
        UILabel this_00;
        UISprite this_01;
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.PGDEPKIEMAJ;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (IINBFAGPPKF) == (State.Simple));
        UtilityClass.SetActiveSafe(this.EKEJEIBHNOL, (IINBFAGPPKF) == (State.Detail));
        UtilityClass.SetActiveSafe(this.BGMKCAHLFKD, (IINBFAGPPKF) == (State.Locked));
        UtilityClass.SetActiveSafe(this.LMHBIBGAHEG, (IINBFAGPPKF) == (State.Clear));
        UtilityClass.SetActiveSafe(this.FAMDGBHIIFK, (IINBFAGPPKF) == (State.Clear_Detail));
        if ((IINBFAGPPKF) == (State.Detail))
        {
            DACPJPKFMAG = this.KNMJKOEKELH.mID;
            bVar2 = Quest.Manager.IsClear(DACPJPKFMAG);
            this_00 = this.BPEHCFPLGIB;
            if (bVar2)
            {
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("quest_btn_0006");
                this_00.text = pSVar4;
                this_01 = this.CKLKHOAANPH;
                ppSVar5 = "ui_btn_3";
            }
            else
            {
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("quest_btn_0001");
                this_00.text = pSVar4;
                this_01 = this.CKLKHOAANPH;
                ppSVar5 = "ui_btn_2";
            }
            this_01.spriteName = ppSVar5;
        }
        pUVar6 = this.BJKHOEDNLOB;
        pUVar6.Reposition();
        return;
    }
}