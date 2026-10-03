using Goto;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_QuestAchievement_Quest_Slot_Main : UI_QuestAchievement_Quest_Slot
{
    private GameObject PGDEPKIEMAJ;
    private GameObject EKEJEIBHNOL;
    private GameObject BGMKCAHLFKD;
    private GameObject LMHBIBGAHEG;
    private GameObject FAMDGBHIIFK;
    private UILabel IICANPMPENE;
    private UILabel JCPLOBGOOGA;
    private UILabel IMIAHLBLMCJ;
    private UILabel AGHDJKNCMGF;
    private UILabel DAMPALGIMAM;
    private UILabel MOAHNOAMKPA;
    private UILabel OCDBOJLKBHG;
    private UILabel BPGOADHFCGH;
    private UILabel OIBNIHHJADF;
    private UILabel HFLICPLMGEK;
    private UISprite IMNJGLLEPFG;
    private UISprite KJAMOPHCMMO;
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
        UISprite pUVar6;
        TableManager this_00;
        string LNENGBAHBKI;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pTVar1 = pTVar1.Find("Bar_Main_Simple");
        pGVar2 = pTVar1.gameObject;
        this.PGDEPKIEMAJ = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Simple/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.IICANPMPENE = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Simple/Btn_Down");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            this.ChangeState(State.Detail);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail");
        pGVar2 = pTVar1.gameObject;
        this.EKEJEIBHNOL = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.JCPLOBGOOGA = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Textbox/Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.DAMPALGIMAM = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Group_Reward/Label_chapter");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.AGHDJKNCMGF = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Group_Reward/Label_chapter/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.IMIAHLBLMCJ = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Light/Portrait");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.IMNJGLLEPFG = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Group_Reward/Group_Item/Label_Item/Icon");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Group_Reward/Group_Item/Label_Item");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.AANOLOCJADB = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Group_Reward/Btn_Connect/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BPEHCFPLGIB = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Group_Reward/Btn_Connect/Background");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.CKLKHOAANPH = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Btn_Down");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            this.ChangeState(State.Simple);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Group_Reward/Btn_Connect");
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
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Locked");
        pGVar2 = pTVar1.gameObject;
        this.BGMKCAHLFKD = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Locked/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.MOAHNOAMKPA = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear");
        pGVar2 = pTVar1.gameObject;
        this.LMHBIBGAHEG = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.OCDBOJLKBHG = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear/Btn_Down");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            this.ChangeState(State.Clear_Detail);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear_Detail");
        pGVar2 = pTVar1.gameObject;
        this.FAMDGBHIIFK = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear_Detail/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BPGOADHFCGH = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear_Detail/Group_Reward/Label_chapter");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.OIBNIHHJADF = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear_Detail/Light/Portrait");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.KJAMOPHCMMO = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear_Detail/Textbox/Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HFLICPLMGEK = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear_Detail/Group_Reward/Label_Clear");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("achievement_btn_0006");
        pUVar3.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("Bar_Main_Clear_Detail/Btn_Down");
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

    public UI_QuestAchievement_Quest_Slot_Main SetData(QuestMainStr HHHAAPFAKPI, UITable PGOLDJJCLBL)
    {
        bool bVar2;
        int iVar3;
        Transform x;
        string pSVar5;
        TableManager pTVar6;
        bool uVar7;
        UI_QuestAchievement_Quest_Slot.State IINBFAGPPKF;
        string ppSVar8;
        string pSVar9;
        UILabel pUVar10;
        UISprite pUVar11;
        CharRscTableStr GStack_1a8;

        x = this.LOOBBJGDEEF.Find("Bar_Main_Detail/Group_Reward/Btn_Connect");
        bVar2 = x != null;
        if (bVar2)
        {
            pSVar5 = UtilityClass.StrFormat("Btn_Connect_{0}", HHHAAPFAKPI.mID);
            x.name = pSVar5;
        }
        this.KNMJKOEKELH = HHHAAPFAKPI;
        this.BJKHOEDNLOB = PGOLDJJCLBL;
        pUVar10 = this.DAMPALGIMAM;
        pTVar6 = TableManager.Instance;
        pSVar5 = pTVar6.GetDescription(HHHAAPFAKPI.mDescription);
        pUVar10.text = pSVar5;
        pUVar10 = this.AGHDJKNCMGF;
        pTVar6 = TableManager.Instance;
        pSVar5 = pTVar6.GetDescription(HHHAAPFAKPI.mCondition_Desc);
        pUVar10.text = pSVar5;
        pUVar10 = this.HFLICPLMGEK;
        pTVar6 = TableManager.Instance;
        pSVar5 = pTVar6.GetDescription(HHHAAPFAKPI.mDescription);
        pUVar10.text = pSVar5;
        iVar3 = this.KNMJKOEKELH.mID;
        var auStack_120 = Quest.Manager.Get(iVar3);
        var auStack_90 = auStack_120;
        uVar7 = Inlined.FUN_01b27ae4(auStack_90);
        pUVar10 = this.IMIAHLBLMCJ;
        int pEVar4;
        int IBCMBJBAJOD;
        if (!uVar7)
        {
            pEVar4 = auStack_90.mCondition_Value;
            IBCMBJBAJOD = this.KNMJKOEKELH.mCondition_Value;
            ppSVar8 = "({0}/{1})";
        }
        else
        {
            pEVar4 = this.KNMJKOEKELH.mCondition_Value;
            IBCMBJBAJOD = this.KNMJKOEKELH.mCondition_Value;
            ppSVar8 = "[20F020]({0}/{1})[-]";
        }
        pSVar5 = UtilityClass.StrFormat_1(ppSVar8, pEVar4, IBCMBJBAJOD);
        pUVar10.text = pSVar5;
        pTVar6 = TableManager.Instance;
        pSVar5 = pTVar6.GetDescription(this.KNMJKOEKELH.mTitle);
        pSVar9 = this.KNMJKOEKELH.mIcon_Res;
        bVar2 = UIUtilityClass.IsAwaken(pSVar9);
        pSVar9 = this.KNMJKOEKELH.mIcon_Res;
        if (bVar2)
        {
            var auStack_120_00 = Story.Manager.GetRsc(pSVar9);
            pSVar9 = auStack_120_00.mAwakenCharRscID;
        }
        else
        {
            var auStack_120_00 = Story.Manager.GetRsc(pSVar9);
            pSVar9 = auStack_120_00.mNormalCharRscID;
        }
        bVar2 = string.IsNullOrEmpty(pSVar9);
        if (!(bVar2))
        {
            pTVar6 = TableManager.Instance;
            iVar3 = pTVar6.GetCharacterResourceTabelID(pSVar9);
            if ((iVar3) != (0))
            {
                pTVar6 = TableManager.Instance;
                var auStack_120_01 = pTVar6.GetCharResourceTable(iVar3);
                pUVar11 = this.IMNJGLLEPFG;
                UIUtilityClass.SetSprite(auStack_120_01.mPortraitIngame, pUVar11);
                pUVar11 = this.IMNJGLLEPFG;
                pUVar11.MakePixelPerfect();
                pTVar6 = TableManager.Instance;
                GStack_1a8 = pTVar6.GetCharResourceTable(iVar3);
                UIUtilityClass.SetSprite(GStack_1a8.mPortraitIngame, this.KJAMOPHCMMO);
                pUVar11 = this.KJAMOPHCMMO;
                pUVar11.MakePixelPerfect();
            }
        }
        this.IICANPMPENE.text = pSVar5;
        this.JCPLOBGOOGA.text = pSVar5;
        this.MOAHNOAMKPA.text = pSVar5;
        if ((this.OCDBOJLKBHG) != (null))
        {
            this.OCDBOJLKBHG.text = pSVar5;
            this.BPGOADHFCGH.text = pSVar5;
            pUVar10 = this.OIBNIHHJADF;
            pSVar5 = this.AGHDJKNCMGF.text;
            pUVar10.text = pSVar5;
            var iStack_94 = 0;
            this.GetRewardInfo(this.KNMJKOEKELH.mReward_ID, this.PHLKOKIHKLC, out iStack_94);
            pUVar10 = this.AANOLOCJADB;
            pSVar5 = UtilityClass.StrFormat("x {0}", iStack_94);
            if ((pUVar10) != (null))
            {
                pUVar10.text = pSVar5;
                uVar7 = Inlined.FUN_01b27a98(auStack_90);
                if (!uVar7)
                {
                    IINBFAGPPKF = State.Locked;
                }
                else
                {
                    uVar7 = Inlined.FUN_01b27b14(auStack_90);
                    IINBFAGPPKF = State.Clear;
                    if (!uVar7)
                    {
                        IINBFAGPPKF = State.Detail;
                    }
                }
                this.ChangeState(IINBFAGPPKF);
                return this;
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