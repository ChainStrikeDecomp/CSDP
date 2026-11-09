using Kino;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UPResourceManager;

[CanBack]
public class UI_Collection_Forum_Popup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private GameObject MNJFBEGCJAA;
    private UIToggle[] FPMKLLEOJPL;
    private GameObject NFFCNMCBAKC;
    private GameObject[] EHEGLMEOMFP;
    private UISprite[] OGFFBHAHLAI;
    private UILabel LJGPIBIDCMC;
    private GameObject OIKJOAFOLFG;
    private GameObject[] JMMLCMLCNLN;
    private UISprite[] NMKCPGNNGJA;
    private UILabel PFNGMAEKNHE;
    private UISprite ADPGKHJFOIO;
    private UIToggle[] IJIDNBJECGI;
    private UIToggle GAFCCMHNFLH;
    private UIInput DGAPCPMCLJM;
    private UIButton COBFKOLGMIA;
    private GameObject HAFNILBEKHC;
    private UITable OGKCEAJENLD;
    private Transform EHNKEKEBNJJ;
    private UIScrollView IHNKHGMGELB;
    private List<Slot> ADDKAAINAKP;
    private GameObject FELACLMIEBO;
    private GameObject BOJEDACNLGE;
    private UIProgressBar IPIGEDNDCOL;
    private UIProgressBar JGGFJOEBEEO;
    private UILabel NCONCLBDIOA;
    private UILabel LFIGGBEHKJN;
    private int DJFFFDOALDJ;
    private int BOPKACEFPPP;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, GameDefine.CharacterTableStr> OCCEDKJKDOM;
    private List<GameDefine.CollectionBoardObj> HCEMMPGDGFH;
    private bool MMJOGNLFCND;
    private bool MLNMMOMCAOE;
    private bool HCECBNAGDAI;

    public E_SORT_TYPE SortType
    {
        get
        {
            bool bVar1;
            UIToggle[] pUVar3;

            pUVar3 = this.IJIDNBJECGI;
            if ((pUVar3) != (null))
            {
                bVar1 = pUVar3[0].value;
                if (bVar1)
                {
                    return E_SORT_TYPE.NEW;
                }
                pUVar3 = this.IJIDNBJECGI;
                if ((pUVar3) != (null))
                {
                    bVar1 = pUVar3[1].value;
                    if (bVar1)
                    {
                        return E_SORT_TYPE.LIKE;
                    }
                }
            }
            return E_SORT_TYPE.OWN_CHAR;
        }
    }

    public bool IsShowOwnChar
    {
        get
        {
            bool bVar1;
            UIToggle x;

            x = this.GAFCCMHNFLH;
            bVar1 = x != null;
            if (bVar1)
            {
                bVar1 = this.GAFCCMHNFLH.value;
                if (bVar1)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public enum E_SORT_TYPE
    {
        NEW = 1,
        LIKE = 2,
        OWN_CHAR = 3
    }

    private class Slot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UISprite FFNLCICBJCC;
        private UIButton FKBHPOAEPNN;
        private UILabel OKECODHKCIO;
        private UILabel JNOCGLGJCKH;
        private UILabel[] LJGPIBIDCMC;
        private UIButton KCLMBHFLNLC;
        private UILabel[] HJBHJCJIEEN;
        private UIButton OBEIHNANDCG;
        private GameObject[] NKLAECLOKCC;
        private UILabel ALCFMKKIMKC;
        private UIButton IHICMIKPLJM;
        public GameDefine.CollectionBoardObj mBoardObj;
        private Action<int> NKPEOOODIKC;
        private Action<int> CFHCHGKLJKI;

        public void Awake()
        {
            Transform pTVar1;
            UISprite pUVar2;
            UIButton pUVar3;
            UILabel pUVar4;
            UILabel[] pUVar5;
            GameObject[] pGVar8;
            GameObject pGVar9;
            Callback pEVar10;
            List<EventDelegate> pLVar11;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.FFNLCICBJCC = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn_Delete");
            pUVar3 = pTVar1.GetComponent<UIButton>();
            this.FKBHPOAEPNN = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Contents");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            this.OKECODHKCIO = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Lv");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            this.JNOCGLGJCKH = pUVar4;
            pUVar5 = new UILabel[2];
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Lv/Label_Name");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pUVar5[0] = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Lv/Label_Name_Bt");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pUVar5[1] = pUVar4;
            this.LJGPIBIDCMC = pUVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Lv/Label_Name_Bt");
            pUVar3 = pTVar1.GetComponent<UIButton>();
            this.KCLMBHFLNLC = pUVar3;
            pUVar5 = new UILabel[2];
            pTVar1 = this.JJMOAMBLDHO.Find("Right_Like/Label_Num");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pUVar5[0] = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Right_Like/Label_Num/Label_Num_My");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pUVar5[1] = pUVar4;
            this.HJBHJCJIEEN = pUVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Right_Like/Button");
            pUVar3 = pTVar1.GetComponent<UIButton>();
            this.OBEIHNANDCG = pUVar3;
            pGVar8 = new GameObject[2];
            pTVar1 = this.JJMOAMBLDHO.Find("Right_Like/Button/Icon_Gray");
            pGVar9 = pTVar1.gameObject;
            if ((pGVar8) != (null))
            {
                pGVar8[0] = pGVar9;
                pTVar1 = this.JJMOAMBLDHO.Find("Right_Like/Button/Icon_Gold");
                pGVar9 = pTVar1.gameObject;
                pGVar8[1] = pGVar9;
                this.NKLAECLOKCC = pGVar8;
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar1 = this.JJMOAMBLDHO.Find("Label_Date");
                    pUVar4 = pTVar1.GetComponent<UILabel>();
                    this.ALCFMKKIMKC = pUVar4;
                    pTVar1 = this.JJMOAMBLDHO.Find("UI_Collection_Forum_Popup_Btn_Visit");
                    pUVar3 = pTVar1.GetComponent<UIButton>();
                    this.IHICMIKPLJM = pUVar3;
                    if ((this.FKBHPOAEPNN) != (null))
                    {
                        pLVar11 = this.FKBHPOAEPNN.onClick;
                        EventDelegate.Set(pLVar11, this.ClickDel);
                        if ((this.OBEIHNANDCG) != (null))
                        {
                            pLVar11 = this.OBEIHNANDCG.onClick;
                            EventDelegate.Set(pLVar11, this.ClickLike);
                            if ((this.IHICMIKPLJM) != (null))
                            {
                                pLVar11 = this.IHICMIKPLJM.onClick;
                                EventDelegate.Set(pLVar11, this.ClickVisit);
                                return;
                            }
                        }
                    }
                }
            }
        }

        public void ClickDel()
        {
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;

            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("collection_txt_0014");
            this_00.ShowYesNo(NIALLLEJJJA, string.Empty, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
            {
                if (((JPJMAICOPIE) == (UI_MessageBox.Action.Yes)) && ((this.NKPEOOODIKC) != (null)))
                {
                    this.NKPEOOODIKC.Invoke(this.mBoardObj.mIdx);
                    return;
                }
                return;
            });
            return;
        }

        public void ClickLike()
        {
            CommonMessageBox pCVar1;
            TableManager pTVar2;
            string pSVar3;
            UserInfo this_00;
            long lVar4;
            UserInfoObj GStack_f8;

            if ((this.mBoardObj.mLikeState) == (1))
            {
                pCVar1 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("collection_txt_0012");
                pCVar1.ShowOk(pSVar3, string.Empty, string.Empty, null);
                return;
            }
            lVar4 = this.mBoardObj.mUserId;
            this_00 = UserInfo.Instance;
            GStack_f8 = this_00.UserInfoObj;
            if ((lVar4) == (GStack_f8.mUserId))
            {
                pCVar1 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("collection_txt_0013");
                pCVar1.ShowOk(pSVar3, string.Empty, string.Empty, null);
            }
            else if (this.CFHCHGKLJKI != null)
            {
                this.CFHCHGKLJKI.Invoke(this.mBoardObj.mIdx);
            }
            return;
        }

        public void ClickVisit()
        {
            ActionPack LNENGBAHBKI;
            GameInfo this_00;
            string MALGFADEIPN;
            long HBKDNMBEJPE;
            ActionPack TStack_30;

            this_00 = GameInfo.Instance;
            TStack_30 = new();
            Inlined.FUN_01c238e4(ref TStack_30, Goto.Type.COLLECTION_FORUM, 0, 0);
            LNENGBAHBKI.mValue2 = TStack_30.mValue2;
            LNENGBAHBKI.mType = TStack_30.mType;
            LNENGBAHBKI.mValue1 = TStack_30.mValue1;
            this_00.VisitFromWhere = LNENGBAHBKI;
            HBKDNMBEJPE = this.mBoardObj.mUserId;
            MALGFADEIPN = this.mBoardObj.mNickname;
            UIUtilityClass.VisitAction(HBKDNMBEJPE, MALGFADEIPN, true);
            return;
        }

        public void Set(CollectionBoardObj CDMGFBKLJPL, Action<int> OIOIILPCLKF, Action<int> GICMNJCLBDC)
        {
            bool bVar1;
            int uVar2;
            int iVar3;
            int iVar4;
            TableManager this_00;
            string pSVar5;
            UserInfo this_01;
            GameObject[] pGVar9;
            GameObject pGVar10;
            long POLJIIDCPPP;
            UISprite pUVar11;
            UILabel pUVar12;
            UILabel[] pUVar13;
            long lVar14;
            DateTime DStack_168;
            int iStack_160;
            CollectionBoardObj GStack_98;

            this.mBoardObj = CDMGFBKLJPL;
            this.NKPEOOODIKC = OIOIILPCLKF;
            this.CFHCHGKLJKI = GICMNJCLBDC;
            pUVar12 = this.OKECODHKCIO;
            bVar1 = pUVar12 == null;
            if (bVar1)
            {
                this.Awake();
            }
            this.OKECODHKCIO.text = this.mBoardObj.mComment;
            pUVar12 = this.JNOCGLGJCKH;
            this_00 = TableManager.Instance;
            pSVar5 = this_00.GetDescription("battleready0021");
            iStack_160 = this.mBoardObj.mLevel;
            pSVar5 = UtilityClass.StrFormat(pSVar5, iStack_160);
            pUVar12.text = pSVar5;
            pUVar13 = this.LJGPIBIDCMC;
            pUVar13[0].text = this.mBoardObj.mNickname;
            pUVar13 = this.LJGPIBIDCMC;
            pUVar13[1].text = string.Empty;
            GStack_98 = this.mBoardObj;
            this.SetLikeCount(GStack_98);
            pGVar9 = this.NKLAECLOKCC;
            pGVar10 = pGVar9[0];
            if ((this.mBoardObj.mLikeCount) == (0))
            {
                bVar1 = true;
            }
            else
            {
                bVar1 = (3) < (this.mBoardObj.mLikeRank);
            }
            UtilityClass.SetActiveSafe(pGVar10, bVar1);
            pGVar9 = this.NKLAECLOKCC;
            pGVar10 = pGVar9[1];
            if ((this.mBoardObj.mLikeCount) < (1))
            {
                bVar1 = false;
            }
            else
            {
                bVar1 = (this.mBoardObj.mLikeRank) < (4);
            }
            UtilityClass.SetActiveSafe(pGVar10, bVar1);
            pGVar10 = this.FKBHPOAEPNN.gameObject;
            lVar14 = this.mBoardObj.mUserId;
            this_01 = UserInfo.Instance;
            var iStack_160_00 = this_01.UserInfoObj;
            UtilityClass.SetActiveSafe(pGVar10, (lVar14) == iStack_160_00.mUserId);
            pGVar10 = this.KCLMBHFLNLC.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, (0) < (this.mBoardObj.mCharUId));
            POLJIIDCPPP = this.mBoardObj.mInsertTime;
            DStack_168 = ServerTimeInfo.GetTimeStamp(POLJIIDCPPP, true);
            pUVar12 = this.ALCFMKKIMKC;
            pSVar5 = string.Format("{0:yyyy.MM.dd}", DStack_168);
            pUVar12.text = pSVar5;
            pSVar5 = this.JJMOAMBLDHO.name;
            pSVar5 = Regex.Replace(pSVar5, "\\D", string.Empty);
            pUVar11 = this.FFNLCICBJCC;
            uVar2 = int.Parse(pSVar5);
            pSVar5 = "ui_forum_list_bg0{0}";
            iStack_160 = ((uVar2) & (1)) + (1);
            pSVar5 = UtilityClass.StrFormat(pSVar5, iStack_160);
            pUVar11.spriteName = pSVar5;
            this.FFNLCICBJCC.height = 0x6a;
            iVar3 = this.OKECODHKCIO.height;
            if ((0x40) < (iVar3))
            {
                pUVar11 = this.FFNLCICBJCC;
                iVar3 = pUVar11.height;
                iVar4 = this.OKECODHKCIO.height;
                pUVar11.height = (iVar3) + ((iVar4) + (-(0x40)));
            }
            return;
        }

        public void SetLikeCount(CollectionBoardObj IOBNACOKDCD)
        {
            string pSVar3;
            UILabel[] pUVar4;
            UILabel pUVar5;
            GameObject[] pGVar6;
            GameObject pGVar7;
            bool bVar8;
            int iStack_38;
            int iStack_34;

            this.mBoardObj = IOBNACOKDCD;
            pUVar4 = this.HJBHJCJIEEN;
            if ((pUVar4) != (null))
            {
                pUVar5 = pUVar4[0];
                pSVar3 = string.Empty;
                if ((IOBNACOKDCD.mLikeState) == (0))
                {
                    iStack_34 = IOBNACOKDCD.mLikeCount;
                    pSVar3 = UtilityClass.StrFormat("{0:n0}", iStack_34);
                }
                pUVar5.text = pSVar3;
                pUVar4 = this.HJBHJCJIEEN;
                pUVar5 = pUVar4[1];
                pSVar3 = string.Empty;
                if ((IOBNACOKDCD.mLikeState) == (1))
                {
                    iStack_38 = IOBNACOKDCD.mLikeCount;
                    pSVar3 = UtilityClass.StrFormat("{0:n0}", iStack_38);
                }
                pUVar5.text = pSVar3;
                pGVar6 = this.NKLAECLOKCC;
                pGVar7 = pGVar6[0];
                if ((IOBNACOKDCD.mLikeCount) == (0))
                {
                    bVar8 = true;
                }
                else
                {
                    bVar8 = (3) < (IOBNACOKDCD.mLikeRank);
                }
                UtilityClass.SetActiveSafe(pGVar7, bVar8);
                pGVar6 = this.NKLAECLOKCC;
                pGVar7 = pGVar6[1];
                if ((IOBNACOKDCD.mLikeCount) < (1))
                {
                    bVar8 = false;
                }
                else
                {
                    bVar8 = (IOBNACOKDCD.mLikeRank) < (4);
                }
                UtilityClass.SetActiveSafe(pGVar7, bVar8);
            }
            return;
        }
    }

    public override void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIToggle[] pUVar4;
        UIToggle pUVar5;
        int lVar6;
        string pSVar9;
        UISprite pUVar11;
        UILabel pUVar12;
        UIInput this_00;
        TableManager pTVar13;
        UIButton pUVar15;
        UIScrollView pUVar16;
        UIProgressBar pUVar17;
        UIManager pUVar18;
        BaseSubUI x;
        SystemOption this_01;
        UICamera this_02;
        Bloom obj;
        List<EventDelegate> pLVar19;
        int uVar20;
        int iVar21;
        GameObject[] pGVar22;
        UISprite[] pUVar23;
        int iStack_68;
        int iStack_64;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background");
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Group_Top/Group_Btn");
        pGVar3 = pTVar2.gameObject;
        this.MNJFBEGCJAA = pGVar3;
        pUVar4 = new UIToggle[5];
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_Btn/Toggle_Btn01");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        pUVar4[0] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_Btn/Toggle_Btn02");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        pUVar4[1] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_Btn/Toggle_Btn03");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        pUVar4[2] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_Btn/Toggle_Btn04");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        pUVar4[3] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_Btn/Toggle_Btn05");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        pUVar4[4] = pUVar5;
        this.FPMKLLEOJPL = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Info_Normal");
        pGVar3 = pTVar2.gameObject;
        this.NFFCNMCBAKC = pGVar3;
        lVar6 = 4;
        do
        {
            pGVar22 = this.EHEGLMEOMFP;
            pTVar2 = this.JJMOAMBLDHO;
            iVar21 = (lVar6) + (-(3));
            iStack_64 = iVar21;
            pSVar9 = UtilityClass.StrFormat("Group_Top/Info_Normal/Grade_Star/Grade0{0}", iStack_64);
            pTVar2 = pTVar2.Find(pSVar9);
            pGVar3 = pTVar2.gameObject;
            uVar20 = (lVar6) - (4);
            pGVar22[(lVar6) + (-(4))] = pGVar3;
            pUVar23 = this.OGFFBHAHLAI;
            pTVar2 = this.JJMOAMBLDHO;
            iStack_68 = iVar21;
            pSVar9 = UtilityClass.StrFormat("Group_Top/Info_Normal/Grade_Awaken/Grade0{0}", iStack_68);
            pTVar2 = pTVar2.Find(pSVar9);
            pUVar11 = pTVar2.GetComponent<UISprite>();
            pUVar23[(lVar6) + (-(4))] = pUVar11;
            pGVar22 = this.EHEGLMEOMFP;
            UtilityClass.SetActiveSafe(pGVar22[(lVar6) + (-(4))], false);
            pUVar23 = this.OGFFBHAHLAI;
            pGVar3 = pUVar23[(lVar6) + (-(4))].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            lVar6 = (lVar6) + (1);
        } while ((lVar6) != (10));
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Info_Normal/Label");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar12;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Info_Special");
        pGVar3 = pTVar2.gameObject;
        this.OIKJOAFOLFG = pGVar3;
        lVar6 = 4;
        do
        {
            pGVar22 = this.JMMLCMLCNLN;
            pTVar2 = this.JJMOAMBLDHO;
            iVar21 = (lVar6) + (-(3));
            iStack_64 = iVar21;
            pSVar9 = UtilityClass.StrFormat("Group_Top/Info_Special/Grade_Star/Grade0{0}", iStack_64);
            pTVar2 = pTVar2.Find(pSVar9);
            pGVar3 = pTVar2.gameObject;
            uVar20 = (lVar6) - (4);
            pGVar22[(lVar6) + (-(4))] = pGVar3;
            pUVar23 = this.NMKCPGNNGJA;
            pTVar2 = this.JJMOAMBLDHO;
            iStack_68 = iVar21;
            pSVar9 = UtilityClass.StrFormat("Group_Top/Info_Special/Grade_Awaken/Grade0{0}", iStack_68);
            pTVar2 = pTVar2.Find(pSVar9);
            pUVar11 = pTVar2.GetComponent<UISprite>();
            pUVar23[(lVar6) + (-(4))] = pUVar11;
            pGVar22 = this.JMMLCMLCNLN;
            UtilityClass.SetActiveSafe(pGVar22[(lVar6) + (-(4))], false);
            pUVar23 = this.NMKCPGNNGJA;
            pGVar3 = pUVar23[(lVar6) + (-(4))].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            lVar6 = (lVar6) + (1);
        } while ((lVar6) != (10));
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Cha_Frame/Frame_Legend");
        pGVar3 = pTVar2.gameObject;
        this.BOJEDACNLGE = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Info_Special/Label");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        this.PFNGMAEKNHE = pUVar12;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Cha_Frame/Cha");
        pUVar11 = pTVar2.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar11;
        pUVar4 = new UIToggle[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Mid_Check/Toggle_Checkbox01");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        pUVar4[0] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Mid_Check/Toggle_Checkbox02");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        pUVar4[1] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Mid_Check/Toggle_Checkbox03");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        pUVar4[2] = pUVar5;
        this.IJIDNBJECGI = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Bottom/Toggle_Checkbox01");
        pUVar5 = pTVar2.GetComponent<UIToggle>();
        this.GAFCCMHNFLH = pUVar5;
        pUVar5.Set(false, true);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Bottom/Sprite/Label");
        this_00 = pTVar2.GetComponent<UIInput>();
        this.DGAPCPMCLJM = this_00;
        pTVar13 = TableManager.Instance;
        pSVar9 = pTVar13.GetDescription("collection_txt_0008");
        this_00.defaultText = pSVar9;
        pLVar19 = this.DGAPCPMCLJM.onSubmit;
        EventDelegate.Set(pLVar19, this.SubmitOpinion);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_More_Btn/Sprite");
        pUVar15 = pTVar2.GetComponent<UIButton>();
        this.COBFKOLGMIA = pUVar15;
        pLVar19 = pUVar15.onClick;
        EventDelegate.Set(pLVar19, this.ClickMore);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_More_Btn");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.JJMOAMBLDHO.Find("Scroll View");
        pUVar16 = pTVar2.GetComponent<UIScrollView>();
        this.IHNKHGMGELB = pUVar16;
        pTVar2 = this.JJMOAMBLDHO.Find("Notice");
        pGVar3 = pTVar2.gameObject;
        this.HAFNILBEKHC = pGVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Scroll View/Table");
        this.EHNKEKEBNJJ = pTVar2;
        var pUVar17_1 = pTVar2.GetComponent<UITable>();
        this.OGKCEAJENLD = pUVar17_1;
        pTVar2 = this.JJMOAMBLDHO.Find("Scroll View/Slot");
        pGVar3 = pTVar2.gameObject;
        this.FELACLMIEBO = pGVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Scroll View/ProgressBar_readMore");
        pUVar17 = pTVar2.GetComponent<UIProgressBar>();
        this.IPIGEDNDCOL = pUVar17;
        this.IHNKHGMGELB.verticalScrollBar = pUVar17;
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Exit");
        var pUVar17_2 = pTVar2.GetComponent<UIButton>();
        pLVar19 = pUVar17_2.onClick;
        EventDelegate.Set(pLVar19, this.ClickBack);
        this.DGAPCPMCLJM.selectAllTextOnFocus = false;
        this.HCECBNAGDAI = false;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_User_Grade/Star_Color");
        pUVar17 = pTVar2.GetComponent<UIProgressBar>();
        this.JGGFJOEBEEO = pUVar17;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_User_Grade/Label_Num");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        this.NCONCLBDIOA = pUVar12;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_User_Grade/Label_Per");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        this.LFIGGBEHKJN = pUVar12;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Group_User_Grade/Label_User");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar9 = pTVar13.GetDescription("collection_txt_0019");
        pUVar12.text = pSVar9;
        pTVar2 = this.JJMOAMBLDHO.Find("Title/Label_Title");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar9 = pTVar13.GetDescription("collection_txt_0004");
        pUVar12.text = pSVar9;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Mid_Check/Toggle_Checkbox01/Label");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar9 = pTVar13.GetDescription("collection_txt_0005");
        pUVar12.text = pSVar9;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Mid_Check/Toggle_Checkbox02/Label");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar9 = pTVar13.GetDescription("collection_txt_0006");
        pUVar12.text = pSVar9;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Mid_Check/Toggle_Checkbox03/Label");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar9 = pTVar13.GetDescription("collection_btn_0009");
        pUVar12.text = pSVar9;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar2 = this.JJMOAMBLDHO.Find("Group_Bottom/Toggle_Checkbox01/Label");
            pUVar12 = pTVar2.GetComponent<UILabel>();
            pTVar13 = TableManager.Instance;
            pSVar9 = pTVar13.GetDescription("collection_txt_0007");
            pUVar12.text = pSVar9;
            pTVar2 = this.JJMOAMBLDHO.Find("Notice/Label");
            pUVar12 = pTVar2.GetComponent<UILabel>();
            pTVar13 = TableManager.Instance;
            pSVar9 = pTVar13.GetDescription("collection_txt_0015");
            pUVar12.text = pSVar9;
            pTVar2 = this.JJMOAMBLDHO.Find("Group_More_Btn/Sprite/Label");
            pUVar12 = pTVar2.GetComponent<UILabel>();
            pTVar13 = TableManager.Instance;
            pSVar9 = pTVar13.GetDescription("collection_btn_0006");
            pUVar12.text = pSVar9;
            pGVar3 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar18 = UIManager.Instance;
            x = pUVar18.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup);
            bVar1 = x != null;
            if (bVar1)
            {
                this_01 = SystemOption.Instance;
                bVar1 = this_01.IsEnableBloom();
                if (bVar1)
                {
                    pUVar18 = UIManager.Instance;
                    this_02 = pUVar18.mUiCamera;
                    pGVar3 = this_02.gameObject;
                    obj = pGVar3.GetComponent<Bloom>();
                    Destroy(obj);
                }
            }
            pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/UI_Collection_Forum_Popup_Btn_Star/Label");
            pUVar12 = pTVar2.GetComponent<UILabel>();
            pTVar13 = TableManager.Instance;
            pSVar9 = pTVar13.GetDescription("collection_txt_0019");
            pUVar12.text = pSVar9;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/UI_Collection_Forum_Popup_Btn_Star/Sprite");
                pUVar17_2 = pTVar2.GetComponent<UIButton>();
                if ((pUVar17_2) != (null))
                {
                    pLVar19 = pUVar17_2.onClick;
                    EventDelegate.Set(pLVar19, () =>
                    {
                        bool bVar2;
                        int iVar3;
                        UserInfo pUVar4;
                        UIManager this_00;
                        UI_MessageBox_Collection_Recommend this_01;
                        Action<int> this_02;
                        Action<Transform> this_03;
                        CommonMessageBox this_04;
                        TableManager this_05;
                        string NIALLLEJJJA;
                        CharacterTableStr GStack_1b0;

                        pUVar4 = UserInfo.Instance;
                        bVar2 = pUVar4.CheckCharInCollection(this.NGGAIBLPEGG.mID);
                        if ((!(bVar2)) && ((this.NGGAIBLPEGG.mMaterial_type) == (0)))
                        {
                            pUVar4 = UserInfo.Instance;
                            iVar3 = pUVar4.GetCollectionCharacter(this.NGGAIBLPEGG.mCharacterGroupUID, this.NGGAIBLPEGG.mAttackRangeTableID);
                            if ((iVar3) == (0))
                            {
                                this_04 = CommonMessageBox.Instance;
                                this_05 = TableManager.Instance;
                                if ((this_05) != (null))
                                {
                                    NIALLLEJJJA = this_05.GetDescription("collection_txt_0022");
                                    if ((this_04) != (null))
                                    {
                                        this_04.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                                        return;
                                    }
                                }
                            }
                        }
                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_MessageBox_Collection_Recommend) as UI_MessageBox_Collection_Recommend;
                        var auStack_f8 = this.NGGAIBLPEGG;
                        iVar3 = this.DJFFFDOALDJ;
                        GStack_1b0 = auStack_f8;
                        this_01.SetCharInfo(GStack_1b0, iVar3, this.SetMyPoint, this.SetPointInfo);
                        return;
                    });
                    return;
                }
            }
        }
    }

    public new void OnDestroy()
    {
        bool bVar1;
        UIManager pUVar2;
        BaseSubUI x;
        SystemOption this_00;
        UICamera this_01;
        GameObject this_02;

        pUVar2 = UIManager.Instance;
        x = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup);
        bVar1 = x != null;
        if (bVar1)
        {
            this_00 = SystemOption.Instance;
            bVar1 = this_00.IsEnableBloom();
            if (bVar1)
            {
                pUVar2 = UIManager.Instance;
                this_01 = pUVar2.mUiCamera;
                this_02 = this_01.gameObject;
                this_02.AddComponent<Bloom>();
                return;
            }
        }
        return;
    }

    public void Update()
    {
        bool bVar1;
        float fVar2;

        if ((this.HCECBNAGDAI) != (false))
        {
            bVar1 = this.DGAPCPMCLJM.isSelected;
            if (bVar1)
            {
                this.HCECBNAGDAI = false;
                this.DGAPCPMCLJM.value = String.Empty;
            }
        }
        if ((this.MMJOGNLFCND) == (false))
        {
            fVar2 = this.IPIGEDNDCOL.value;
            if (((0.98) <= (fVar2)) && ((this.MLNMMOMCAOE) == (false)))
            {
                this.MoreList();
                return;
            }
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public void ClickBack()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Collection_Info_Popup this_00;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Forum_Popup);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
        bVar2 = this_00 != null;
        if (!(bVar2))
        {
            return;
        }
        this_00.SetHide(false);
        return;
    }

    public void MoreList()
    {
        int iVar3;
        E_SORT_TYPE OBCFAOCIBCB;
        NetworkManager this_01;
        HttpData_CollectionBoardReadMore this_02;
        List<CollectionBoardObj> this_04;
        CollectionBoardObj GStack_98;

        if ((this.MLNMMOMCAOE) == (false))
        {
            this.MLNMMOMCAOE = true;
            iVar3 = this.HCEMMPGDGFH.Count;
            if ((iVar3) < (1))
            {
                GStack_98.mIdx = 0;
            }
            else
            {
                this_04 = this.HCEMMPGDGFH;
                iVar3 = this_04.Count;
                GStack_98 = this_04[(iVar3) - 1];
            }
            var lastItemId = GStack_98.mIdx;
            this_01 = NetworkManager.Instance;
            var sVar1 = this.NGGAIBLPEGG.mCharacterGroupUID;
            var sVar2 = this.NGGAIBLPEGG.mAttackRangeTableID;
            OBCFAOCIBCB = this.SortType;
            iVar3 = lastItemId;
            this_02 = new(sVar1, sVar2, (int)OBCFAOCIBCB, iVar3);
            this_01.SendPacket<HttpData_CollectionBoardReadMore>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
            {
                bool bVar2;
                int iVar3;
                int iVar4;
                List<object> this_00;
                Dictionary<string, object> GNBGAECDLEP;
                object pUVar5;
                TableManager pTVar6;
                string pSVar7;
                GameObject BGPFPBHEKJL;
                string ppSVar9;
                UILabel pUVar11;
                UIProgressBar this_01;
                int index;
                List<CollectionBoardObj> this_02;
                float fVar12;
                CollectionBoardObj GStack_100;
                CollectionBoardObj GStack_b8;

                bVar2 = this != null;
                if (!(bVar2))
                {
                    return;
                }
                var x = this.gameObject;
                bVar2 = x != null;
                if (!(bVar2))
                {
                    return;
                }
                if ((this.HCEMMPGDGFH) == (null))
                {
                    return;
                }
                this_00 = KPKFOPLHEJN["collection_board_list"] as List<object>;
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    this_02 = this.HCEMMPGDGFH;
                    GNBGAECDLEP = this_00[index] as Dictionary<string, object>;
                    GStack_100 = ServerObjectParser.ParseCollectionBoardObj(GNBGAECDLEP);
                    GStack_b8 = GStack_100;
                    this_02.Add(GStack_b8);
                    index = (index) + (1);
                }
                pUVar5 = KPKFOPLHEJN["is_end"];
                bVar2 = Convert.ToBoolean(pUVar5);
                this.MMJOGNLFCND = bVar2;
                bVar2 = KPKFOPLHEJN.ContainsKey("total_num_people");
                if (bVar2)
                {
                    pUVar5 = KPKFOPLHEJN["total_num_people"];
                    iVar3 = Convert.ToInt32(pUVar5);
                    this.BOPKACEFPPP = iVar3;
                    pTVar6 = TableManager.Instance;
                    pSVar7 = pTVar6.GetDescription("collection_txt_0021");
                    pUVar11 = this.LFIGGBEHKJN;
                    var n = this.BOPKACEFPPP;
                    if (n < (1000))
                    {
                        ppSVar9 = "({0} {1})";
                    }
                    else
                    {
                        ppSVar9 = "({0:0,###} {1})";
                    }
                    pSVar7 = string.Format(ppSVar9, n, pSVar7);
                    pUVar11.text = pSVar7;
                }
                pUVar11 = this.LFIGGBEHKJN;
                BGPFPBHEKJL = pUVar11.gameObject;
                pTVar6 = TableManager.Instance;
                bVar2 = pTVar6.IsBlockedFunctionControl("139_9_1");
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar2);
                bVar2 = KPKFOPLHEJN.ContainsKey("avg_grade");
                if (bVar2)
                {
                    pUVar5 = KPKFOPLHEJN["avg_grade"];
                    pSVar7 = Convert.ToString(pUVar5);
                    fVar12 = float.Parse(pSVar7, NumberStyles.Any, CultureInfo.InvariantCulture);
                    pUVar11 = this.NCONCLBDIOA;
                    pSVar7 = "0";
                    if ((fVar12) != (0.0))
                    {
                        pSVar7 = string.Format("{0:0.##}", fVar12);
                    }
                    pUVar11.text = pSVar7;
                    this_01 = this.JGGFJOEBEEO;
                    this_01.value = (fVar12) / (5.0f);
                }
                bVar2 = KPKFOPLHEJN.ContainsKey("give_grade");
                if (bVar2)
                {
                    pUVar5 = KPKFOPLHEJN["give_grade"];
                    iVar4 = Convert.ToInt32(pUVar5);
                    iVar3 = 3;
                    if ((iVar4) != (0))
                    {
                        iVar3 = iVar4;
                    }
                    this.DJFFFDOALDJ = iVar3;
                }
                this.SetList(lastItemId);
                this.MLNMMOMCAOE = false;
                return;
            }, true);
        }
        return;
    }

    public void SubmitOpinion()
    {
        short sVar1;
        short sVar2;
        bool bVar3;
        int iVar4;
        UI_Collection_Forum_Popup.E_SORT_TYPE OBCFAOCIBCB;
        string pSVar5;
        string pSVar6;
        UserInfo pUVar7;
        TableManager pTVar8;
        NetworkManager this_00;
        HttpData_CollectionBoardWrite this_01;
        CommonMessageBox this_03;
        int EGOOIMNGCMA;
        GameTableDataStr GVar10;

        if ((this.MLNMMOMCAOE) == (false))
        {
            pSVar5 = this.DGAPCPMCLJM.value;
            pSVar6 = this.DGAPCPMCLJM.defaultText;
            bVar3 = pSVar5.Equals(pSVar6);
            if (bVar3)
            {
                pSVar5 = this.DGAPCPMCLJM.value;
                bVar3 = string.IsNullOrEmpty(pSVar5);
                if (bVar3)
                {
                    return;
                }
            }
            pUVar7 = UserInfo.Instance;
            bVar3 = pUVar7.CheckCharInCollection(this.NGGAIBLPEGG.mID);
            if ((!(bVar3)) && ((this.NGGAIBLPEGG.mMaterial_type) == (0)))
            {
                pUVar7 = UserInfo.Instance;
                iVar4 = pUVar7.GetCollectionCharacter(this.NGGAIBLPEGG.mCharacterGroupUID, this.NGGAIBLPEGG.mAttackRangeTableID);
                if ((iVar4) == (0))
                {
                    this_03 = CommonMessageBox.Instance;
                    pTVar8 = TableManager.Instance;
                    pSVar5 = pTVar8.GetDescription("collection_txt_0022");
                    this_03.ShowOk(pSVar5, string.Empty, string.Empty, null);
                    return;
                }
            }
            this.MLNMMOMCAOE = true;
            pTVar8 = TableManager.Instance;
            GVar10 = pTVar8.GetGameInfo(0x49571, 0);
            if ((GVar10.mValue01) == (1))
            {
                pUVar7 = UserInfo.Instance;
                iVar4 = pUVar7.GetCollectionCharacter(this.NGGAIBLPEGG.mCharacterGroupUID, this.NGGAIBLPEGG.mAttackRangeTableID);
                if ((iVar4) == (0))
                {
                    this_03 = CommonMessageBox.Instance;
                    pTVar8 = TableManager.Instance;
                    pSVar5 = pTVar8.GetDescription("collection_txt_0009");
                    pSVar6 = this.NGGAIBLPEGG.mCharNameStr;
                    pSVar5 = UtilityClass.StrFormat(pSVar5, pSVar6);
                    this_03.ShowOk(pSVar5, string.Empty, string.Empty, null);
                    return;
                }
            }
            pSVar5 = this.DGAPCPMCLJM.value;
            pTVar8 = TableManager.Instance;
            pSVar5 = pTVar8.CheckProhibitWordReceive(pSVar5);
            pSVar6 = this.DGAPCPMCLJM.defaultText;
            bVar3 = pSVar5.Equals(pSVar6);
            if ((!(bVar3)) && !string.IsNullOrEmpty(pSVar5))
            {
                pUVar7 = UserInfo.Instance;
                EGOOIMNGCMA = this.NGGAIBLPEGG.mCharacterGroupUID;
                iVar4 = pUVar7.GetCollectionCharacter(EGOOIMNGCMA, this.NGGAIBLPEGG.mAttackRangeTableID);
                this_00 = NetworkManager.Instance;
                sVar1 = this.NGGAIBLPEGG.mCharacterGroupUID;
                sVar2 = this.NGGAIBLPEGG.mAttackRangeTableID;
                OBCFAOCIBCB = this.SortType;
                bVar3 = this.IsShowOwnChar;
                if (!(bVar3))
                {
                    iVar4 = 0;
                }
                this_01 = new(sVar1, sVar2, (int)OBCFAOCIBCB, pSVar5, iVar4);
                this_00.SendPacket<HttpData_CollectionBoardWrite>(this_01, (Dictionary<string, object> KPKFOPLHEJN) =>
                {
                    bool bVar2;
                    int iVar3;
                    List<object> this_00;
                    Dictionary<string, object> GNBGAECDLEP;
                    object value;
                    Slot this_01;
                    GameObject pGVar5;
                    int iVar6;
                    List<CollectionBoardObj> this_02;
                    CollectionBoardObj GStack_f0;
                    CollectionBoardObj GStack_a8;

                    bVar2 = this != null;
                    if (!(bVar2))
                    {
                        this.MLNMMOMCAOE = false;
                        return;
                    }
                    var x = this.gameObject;
                    bVar2 = x != null;
                    if ((!(bVar2)) || ((this.HCEMMPGDGFH) == (null)))
                    {
                        this.MLNMMOMCAOE = false;
                        return;
                    }
                    this.HCEMMPGDGFH.Clear();
                    bVar2 = KPKFOPLHEJN.ContainsKey("collection_board_list");
                    if (bVar2)
                    {
                        this_00 = KPKFOPLHEJN["collection_board_list"] as List<object>;
                        iVar6 = 0;
                        while (true)
                        {
                            iVar3 = this_00.Count;
                            if ((iVar3) <= (iVar6))
                            {
                                break;
                            }
                            this_02 = this.HCEMMPGDGFH;
                            GNBGAECDLEP = this_00[iVar6] as Dictionary<string, object>;
                            GStack_f0 = ServerObjectParser.ParseCollectionBoardObj(GNBGAECDLEP);
                            GStack_a8 = GStack_f0;
                            this_02.Add(GStack_a8);
                            iVar6 = (iVar6) + (1);
                        }
                    }
                    bVar2 = KPKFOPLHEJN.ContainsKey("is_end");
                    if (bVar2)
                    {
                        value = KPKFOPLHEJN["is_end"];
                        bVar2 = Convert.ToBoolean(value);
                    }
                    else
                    {
                        bVar2 = true;
                    }
                    this.MMJOGNLFCND = bVar2;
                    iVar6 = 0;
                    while (true)
                    {
                        iVar3 = this.ADDKAAINAKP.Count;
                        if ((iVar3) <= (iVar6))
                        {
                            break;
                        }
                        this_01 = this.ADDKAAINAKP[iVar6];
                        pGVar5 = this_01.gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        iVar6 = (iVar6) + (1);
                    }
                    pGVar5 = this.HAFNILBEKHC;
                    iVar3 = this.HCEMMPGDGFH.Count;
                    UtilityClass.SetActiveSafe(pGVar5, (iVar3) == (0));
                    this.SetList(0);
                    this.DisableInputLabel();
                    this.MLNMMOMCAOE = false;
                    return;
                }, true);
                return;
            }
        }
        return;
    }

    public UI_Collection_Forum_Popup()
    {
        GameObject[] pGVar1;
        UISprite[] pUVar2;
        List<Slot> this_00;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, CharacterTableStr> this_01;
        List<CollectionBoardObj> this_02;

        pGVar1 = new GameObject[6];
        this.EHEGLMEOMFP = pGVar1;
        pUVar2 = new UISprite[6];
        this.OGFFBHAHLAI = pUVar2;
        pGVar1 = new GameObject[6];
        this.JMMLCMLCNLN = pGVar1;
        pUVar2 = new UISprite[6];
        this.NMKCPGNNGJA = pUVar2;
        this_00 = new();
        this.ADDKAAINAKP = this_00;
        this_01 = new();
        this.OCCEDKJKDOM = this_01;
        this_02 = new();
        this.HCEMMPGDGFH = this_02;
        return;
    }

    public void ClickMore() => MoreList();

    public void Set(CharacterTableStr HPFPEOIINDC, Action CDLJJDOFOEG)
    {
        short sVar1;
        short sVar2;
        UI_Collection_Forum_Popup.E_SORT_TYPE OBCFAOCIBCB;
        NetworkManager this_01;
        HttpData_CollectionBoardReadMore this_02;
        
        var openAction = CDLJJDOFOEG;
        if ((this.MLNMMOMCAOE) != (false))
        {
            return;
        }
        this.NGGAIBLPEGG = HPFPEOIINDC;
        this.MLNMMOMCAOE = true;
        this_01 = NetworkManager.Instance;
        sVar1 = this.NGGAIBLPEGG.mCharacterGroupUID;
        sVar2 = this.NGGAIBLPEGG.mAttackRangeTableID;
        OBCFAOCIBCB = this.SortType;
        this_02 = new(sVar1, sVar2, (int)OBCFAOCIBCB, 0);
        this_01.SendPacket<HttpData_CollectionBoardReadMore>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            bool bVar2;
            int iVar3;
            int iVar4;
            List<object> this_00;
            Dictionary<string, object> GNBGAECDLEP;
            object pUVar5;
            TableManager pTVar6;
            string pSVar7;
            GameObject pGVar9;
            string ppSVar10;
            UIScrollView this_01;
            List<CollectionBoardObj> pLVar12;
            UILabel pUVar13;
            UIProgressBar this_02;
            int index;
            float fVar14;
            CollectionBoardObj GStack_100;
            CollectionBoardObj GStack_b8;

            bVar2 = this != null;
            if (!(bVar2))
            {
                if ((openAction) != (null))
                {
                    openAction.Invoke();
                }
                return;
            }
            var x = this.gameObject;
            bVar2 = x != null;
            if (!(bVar2))
            {
                if ((openAction) != (null))
                {
                    openAction.Invoke();
                }
                return;
            }
            if ((this.HCEMMPGDGFH) == (null))
            {
                if ((openAction) != (null))
                {
                    openAction.Invoke();
                }
                return;
            }
            pLVar12 = this.HCEMMPGDGFH;
            pLVar12.Clear();
            bVar2 = KPKFOPLHEJN.ContainsKey("collection_board_list");
            if (bVar2)
            {
                this_00 = KPKFOPLHEJN["collection_board_list"] as List<object>;
            }
            else
            {
                this_00 = new();
            }
            index = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                pLVar12 = this.HCEMMPGDGFH;
                GNBGAECDLEP = this_00[index] as Dictionary<string, object>;
                GStack_100 = ServerObjectParser.ParseCollectionBoardObj(GNBGAECDLEP);
                GStack_b8 = GStack_100;
                pLVar12.Add(GStack_b8);
                index = (index) + (1);
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("is_end");
            if (bVar2)
            {
                pUVar5 = KPKFOPLHEJN["is_end"];
                bVar2 = Convert.ToBoolean(pUVar5);
            }
            else
            {
                bVar2 = true;
            }
            this.MMJOGNLFCND = bVar2;
            bVar2 = KPKFOPLHEJN.ContainsKey("total_num_people");
            if (bVar2)
            {
                pUVar5 = KPKFOPLHEJN["total_num_people"];
                iVar3 = Convert.ToInt32(pUVar5);
                this.BOPKACEFPPP = iVar3;
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("collection_txt_0021");
                pUVar13 = this.LFIGGBEHKJN;
                var n = this.BOPKACEFPPP;
                if ((n) < (1000))
                {
                    ppSVar10 = "({0} {1})";
                }
                else
                {
                    ppSVar10 = "({0:0,###} {1})";
                }
                pSVar7 = string.Format(ppSVar10, n, pSVar7);
                pUVar13.text = pSVar7;
            }
            pUVar13 = this.LFIGGBEHKJN;
            pGVar9 = pUVar13.gameObject;
            pTVar6 = TableManager.Instance;
            bVar2 = pTVar6.IsBlockedFunctionControl("139_9_1");
            UtilityClass.SetActiveSafe(pGVar9, !bVar2);
            bVar2 = KPKFOPLHEJN.ContainsKey("avg_grade");
            if (bVar2)
            {
                pUVar5 = KPKFOPLHEJN["avg_grade"];
                pSVar7 = Convert.ToString(pUVar5);
                fVar14 = float.Parse(pSVar7, NumberStyles.Any, CultureInfo.InvariantCulture);
                pUVar13 = this.NCONCLBDIOA;
                pSVar7 = "0";
                if ((fVar14) != (0.0))
                {
                    pSVar7 = string.Format("{0:0.##}", fVar14);
                }
                pUVar13.text = pSVar7;
                this_02 = this.JGGFJOEBEEO;
                this_02.value = (fVar14) / (5.0f);
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("give_grade");
            if (bVar2)
            {
                pUVar5 = KPKFOPLHEJN["give_grade"];
                iVar4 = Convert.ToInt32(pUVar5);
                iVar3 = 3;
                if ((iVar4) != (0))
                {
                    iVar3 = iVar4;
                }
                this.DJFFFDOALDJ = iVar3;
            }
            this.SetUI();
            this.MLNMMOMCAOE = false;
            this_01 = this.IHNKHGMGELB;
            this_01.ResetPosition();
            pGVar9 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, true);
            if ((openAction) != (null))
            {
                openAction.Invoke();
            }
            return;
        }, false);
        return;
    }

    public void SetMyPoint(int IMGKIIOIJLD)
    {
        this.DJFFFDOALDJ = IMGKIIOIJLD;
        return;
    }

    public void SetPointInfo(Dictionary<string, object> KPKFOPLHEJN)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        object pUVar5;
        TableManager pTVar6;
        string pSVar7;
        GameObject BGPFPBHEKJL;
        string ppSVar9;
        UILabel pUVar10;
        float fVar11;
        float fStack_54;
        int iStack_48;
        int iStack_44;
        int pEVar8;

        bVar2 = KPKFOPLHEJN.ContainsKey("total_num_people");
        if (bVar2)
        {
            pUVar5 = KPKFOPLHEJN["total_num_people"];
            iVar3 = Convert.ToInt32(pUVar5);
            this.BOPKACEFPPP = iVar3;
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("collection_txt_0021");
            iVar1 = this.BOPKACEFPPP;
            pUVar10 = this.LFIGGBEHKJN;
            if ((iVar1) < (1000))
            {
                iStack_44 = iVar1;
                pEVar8 = iStack_44;
                ppSVar9 = "({0} {1})";
            }
            else
            {
                iStack_48 = iVar1;
                pEVar8 = iStack_48;
                ppSVar9 = "({0:0,###} {1})";
            }
            pSVar7 = string.Format(ppSVar9, pEVar8, pSVar7);
            pUVar10.text = pSVar7;
        }
        BGPFPBHEKJL = this.LFIGGBEHKJN.gameObject;
        pTVar6 = TableManager.Instance;
        bVar2 = pTVar6.IsBlockedFunctionControl("139_9_1");
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar2);
        bVar2 = KPKFOPLHEJN.ContainsKey("avg_grade");
        if (bVar2)
        {
            pUVar5 = KPKFOPLHEJN["avg_grade"];
            pSVar7 = Convert.ToString(pUVar5);
            fVar11 = float.Parse(pSVar7, NumberStyles.Any, CultureInfo.InvariantCulture);
            pUVar10 = this.NCONCLBDIOA;
            pSVar7 = "0";
            if ((fVar11) != (0.0))
            {
                fStack_54 = fVar11;
                pSVar7 = string.Format("{0:0.##}", fStack_54);
            }
            pUVar10.text = pSVar7;
            this.JGGFJOEBEEO.value = (fVar11) / (5.0f);
        }
        bVar2 = KPKFOPLHEJN.ContainsKey("give_grade");
        if (bVar2)
        {
            pUVar5 = KPKFOPLHEJN["give_grade"];
            iVar4 = Convert.ToInt32(pUVar5);
            iVar3 = 3;
            if ((iVar4) != (0))
            {
                iVar3 = iVar4;
            }
            this.DJFFFDOALDJ = iVar3;
        }
        return;
    }

    public void DisableInputLabel()
    {
        string LNENGBAHBKI;
        UIInput this_00;

        this.DGAPCPMCLJM.Start();
        this.DGAPCPMCLJM.RemoveFocus();
        this.DGAPCPMCLJM.isSelected = false;
        this_00 = this.DGAPCPMCLJM;
        if ((this_00) != (null))
        {
            LNENGBAHBKI = this_00.defaultText;
            this_00.value = LNENGBAHBKI;
            this.HCECBNAGDAI = true;
            return;
        }
    }

    public void SetUI()
    {
        int iVar2;
        TableManager pTVar3;
        string LNENGBAHBKI;
        Slot this_01;
        int iVar6;
        UISprite[] pUVar7;
        GameObject[] pGVar8;
        List<EventDelegate> pLVar9;
        GameObject pGVar10;
        UIToggle[] pUVar11;
        UISprite pUVar12;
        bool bVar13;
        int uVar14;

        this.CreateCharList();
        pTVar3 = TableManager.Instance;
        var auStack_e8 = pTVar3.GetAttackRangeTable(this.NGGAIBLPEGG.mAttackRangeTableID);
        pGVar10 = this.NFFCNMCBAKC;
        UtilityClass.SetActiveSafe(pGVar10, true);
        UtilityClass.SetActiveSafe(this.OIKJOAFOLFG, false);
        UtilityClass.SetActiveSafe(this.MNJFBEGCJAA, (this.NGGAIBLPEGG.mMaterial_type) == (0));
        if ((this.NGGAIBLPEGG.mMaterial_type) == (0))
        {
            pUVar11 = this.FPMKLLEOJPL;
            pUVar11[(int)auStack_e8.mAttackRangeTypeEnum - 1].Set(true, false);
            uVar14 = 0;
            while (true)
            {
                if ((this.FPMKLLEOJPL.Length) <= (uVar14))
                {
                    break;
                }
                var toggleIndex = uVar14;
                pUVar11 = this.FPMKLLEOJPL;
                pLVar9 = pUVar11[uVar14].onChange;
                EventDelegate.Set(pLVar9, () =>
                {
                    this.ToggleMove(toggleIndex);
                    return;
                });
                uVar14 = (uVar14) + (1);
            }
        }
        var lVar15 = 4;
        do
        {
            pUVar7 = this.OGFFBHAHLAI;
            var uVar16 = (lVar15) - (4);
            pGVar10 = pUVar7[(lVar15) + (-(4))].gameObject;
            if ((this.NGGAIBLPEGG.mIsAwaken) == (false))
            {
                bVar13 = false;
            }
            else
            {
                bVar13 = (uVar16) < (this.NGGAIBLPEGG.mGrade);
            }
            UtilityClass.SetActiveSafe(pGVar10, bVar13);
            pGVar8 = this.EHEGLMEOMFP;
            pGVar10 = pGVar8[(lVar15) + (-(4))];
            if ((this.NGGAIBLPEGG.mIsAwaken) == (false))
            {
                bVar13 = (uVar16) < (this.NGGAIBLPEGG.mGrade);
            }
            else
            {
                bVar13 = false;
            }
            UtilityClass.SetActiveSafe(pGVar10, bVar13);
            if ((this.NGGAIBLPEGG.mIsAwaken) != (false))
            {
                pUVar7 = this.OGFFBHAHLAI;
                pUVar12 = pUVar7[(lVar15) + (-(4))];
                bVar13 = this.NGGAIBLPEGG.mIsAwaken;
                if ((this.NGGAIBLPEGG.mLegendType) == (0))
                {
                    LNENGBAHBKI = UIUtilityClass.GetSpriteName_Grade((bVar13) != (false));
                }
                else
                {
                    LNENGBAHBKI = UIUtilityClass.GetSpriteName_GradeLegend((bVar13) != (false));
                }
                pUVar12.spriteName = LNENGBAHBKI;
            }
            lVar15 = (lVar15) + (1);
        } while ((lVar15) != (10));
        this.LJGPIBIDCMC.text = this.NGGAIBLPEGG.mCharNameStr;
        pTVar3 = TableManager.Instance;
        iVar2 = Inlined.FUN_01a25718(this.NGGAIBLPEGG);
        var auStack_e8_00 = pTVar3.GetCharResourceTable(iVar2);
        pUVar12 = this.ADPGKHJFOIO;
        UIUtilityClass.SetSprite(auStack_e8_00.mPortraitSprite, pUVar12);
        pGVar10 = this.BOJEDACNLGE;
        iVar6 = (int)this.NGGAIBLPEGG.mLegendType;
        UtilityClass.SetActiveSafe(pGVar10, (iVar6) != (0));
        iVar6 = 0;
        while (true)
        {
            iVar2 = this.ADDKAAINAKP.Count;
            if ((iVar2) <= (iVar6))
            {
                break;
            }
            this_01 = this.ADDKAAINAKP[iVar6];
            pGVar10 = this_01.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, false);
            iVar6 = (iVar6) + (1);
        }
        pGVar10 = this.HAFNILBEKHC;
        iVar2 = this.HCEMMPGDGFH.Count;
        UtilityClass.SetActiveSafe(pGVar10, (iVar2) == (0));
        this.SetList(0);
        pUVar11 = this.IJIDNBJECGI;
        pLVar9 = pUVar11[0].onChange;
        EventDelegate.Set(pLVar9, () =>
        {
            this.ToggleSort(0);
            return;
        });
        pUVar11 = this.IJIDNBJECGI;
        pLVar9 = pUVar11[1].onChange;
        EventDelegate.Set(pLVar9, () =>
        {
            this.ToggleSort(1);
            return;
        });
        pUVar11 = this.IJIDNBJECGI;
        pLVar9 = pUVar11[2].onChange;
        EventDelegate.Set(pLVar9, () =>
        {
            this.ToggleSort(2);
            return;
        });
        pLVar9 = this.GAFCCMHNFLH.onChange;
        EventDelegate.Set(pLVar9, this.ToggleShowOwn);
        return;
    }

    public void SetList(int MFPFMPJENCC)
    {
        bool bVar1;
        int index;
        int iVar2;
        Slot this_02;
        Transform pTVar3;
        Transform value;
        string value_00;
        GameObject pGVar4;
        List<CollectionBoardObj> this_05;
        UITable pUVar5;
        GameObject pUVar6;
        Vector3 value_01;
        CollectionBoardObj GStack_110;
        CollectionBoardObj GStack_c8;
        
        var lastItemId = MFPFMPJENCC;
        this_05 = this.HCEMMPGDGFH;
        index = this_05.FindIndex((CollectionBoardObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mIdx) == (lastItemId);
        });
        do
        {
            index = (index) + (1);
            iVar2 = this.HCEMMPGDGFH.Count;
            if ((iVar2) <= (index))
            {
                pUVar5 = this.OGKCEAJENLD;
                pUVar5.Reposition();
                pGVar4 = this.COBFKOLGMIA.gameObject;
                bVar1 = this.MMJOGNLFCND;
                UtilityClass.SetActiveSafe(pGVar4, (bVar1) == (false));
                pGVar4 = this.HAFNILBEKHC;
                iVar2 = this.HCEMMPGDGFH.Count;
                UtilityClass.SetActiveSafe(pGVar4, (iVar2) == (0));
                return;
            }
            iVar2 = this.ADDKAAINAKP.Count;
            if ((index) < (iVar2))
            {
                this_02 = this.ADDKAAINAKP[index];
            }
            else
            {
                pUVar6 = this.FELACLMIEBO;
                pUVar6 = Instantiate<GameObject>(pUVar6);
                this_02 = pUVar6.AddComponent<Slot>();
                pTVar3 = this_02.transform;
                value = this.EHNKEKEBNJJ.transform;
                pTVar3.parent = value;
                pTVar3 = this_02.transform;
                value_01 = Vector3.one;
                pTVar3.localScale = value_01;
                value_00 = UtilityClass.StrFormat("item_{0}", this.ADDKAAINAKP.Count);
                this_02.name = value_00;
                this.ADDKAAINAKP.Add(this_02);
            }
            pGVar4 = this_02.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, true);
            GStack_c8 = this.HCEMMPGDGFH[index];
            GStack_110 = GStack_c8;
            this_02.Set(GStack_110, this.RemoveAction, this.LikeAction);
        } while (true);
    }

    public void CreateCharList()
    {
        int iVar2;
        TableManager pTVar3;
        Dictionary<int, CharacterTableStr> this_00;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, CharacterTableStr> this_01;
        CharacterTableStr GStack_478;
        CharacterAttackRangeTableStr GStack_3b8;

        iVar2 = this.OCCEDKJKDOM.Count;
        if ((iVar2) == (0))
        {
            pTVar3 = TableManager.Instance;
            this_00 = pTVar3.GetAllCharacterTable();
            var DStack_2d0 = this_00.GetEnumerator();
            var auStack_138 = DStack_2d0;
            var uVar4 = auStack_138.MoveNext();
            while (uVar4)
            {
                var auStack_1f8 = auStack_138.Current;
                GStack_478 = auStack_1f8.Value;
                if ((GStack_478.mCollection) != (0))
                {
                    pTVar3 = TableManager.Instance;
                    auStack_1f8 = auStack_138.Current;
                    var auStack_388 = auStack_1f8.Value;
                    GStack_3b8 = pTVar3.GetAttackRangeTable(auStack_388.mAttackRangeTableID);
                    var bVar1 = GStack_3b8.mAttackRangeTypeEnum;
                    auStack_1f8 = auStack_138.Current;
                    var auStack_530 = auStack_1f8.Value;
                    if ((auStack_530.mGrade) == (this.NGGAIBLPEGG.mGrade))
                    {
                        auStack_1f8 = auStack_138.Current;
                        GStack_478 = auStack_1f8.Value;
                        if ((GStack_478.mCharacterGroupUID) == (this.NGGAIBLPEGG.mCharacterGroupUID))
                        {
                            auStack_1f8 = auStack_138.Current;
                            GStack_478 = auStack_1f8.Value;
                            if (((GStack_478.mIsAwaken) != (false)) == ((this.NGGAIBLPEGG.mIsAwaken) != (false)))
                            {
                                auStack_1f8 = auStack_138.Current;
                                GStack_478 = auStack_1f8.Value;
                                if ((GStack_478.mLegendType) == (this.NGGAIBLPEGG.mLegendType))
                                {
                                    this_01 = this.OCCEDKJKDOM;
                                    auStack_1f8 = auStack_138.Current;
                                    auStack_388 = auStack_1f8.Value;
                                    GStack_478 = auStack_388;
                                    this_01[bVar1] = GStack_478;
                                }
                            }
                        }
                    }
                }
                uVar4 = auStack_138.MoveNext();
            }
        }
        return;
    }

    public void LikeAction(int LCGDOCKGKMG)
    {
        int iVar1;
        E_SORT_TYPE OBCFAOCIBCB;
        NetworkManager this_02;
        HttpData_CollectionBoardLike this_03;
        List<CollectionBoardObj> this_05;
        CollectionBoardObj GStack_138;
        CollectionBoardObj GStack_f0;
        CollectionBoardObj GStack_a8;
        
        var idx = LCGDOCKGKMG;
        this_05 = this.HCEMMPGDGFH;
        iVar1 = this_05.FindIndex((CollectionBoardObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mIdx) == (idx);
        });
        var boardIndex = iVar1;
        this_02 = NetworkManager.Instance;
        GStack_a8 = this.HCEMMPGDGFH[boardIndex];
        GStack_f0 = this.HCEMMPGDGFH[boardIndex];
        OBCFAOCIBCB = this.SortType;
        GStack_138 = this.HCEMMPGDGFH[boardIndex];
        this_03 = new(GStack_a8.mCharGroup, GStack_f0.mAttackRange, (int)OBCFAOCIBCB, GStack_138.mIdx);
        this_02.SendPacket<HttpData_CollectionBoardLike>(this_03, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            bool bVar3;
            UI_Collection_Forum_Popup.E_SORT_TYPE UVar4;
            int iVar5;
            object value;
            List<object> this_01;
            Slot this_03;
            Dictionary<string, object> GNBGAECDLEP;
            Slot this_04;
            List<Slot> pLVar7;
            GameObject pGVar8;
            int iVar9;
            List<CollectionBoardObj> pLVar11;
            CollectionBoardObj GStack_138;
            CollectionBoardObj GStack_f0;
            CollectionBoardObj GStack_a8;

            bVar3 = this != null;
            if (!(bVar3))
            {
                return;
            }
            var x = this.gameObject;
            bVar3 = x != null;
            if (!(bVar3))
            {
                return;
            }
            if ((this.HCEMMPGDGFH) == (null))
            {
                return;
            }
            UVar4 = this.SortType;
            if ((UVar4) == (E_SORT_TYPE.NEW))
            {
                pLVar11 = this.HCEMMPGDGFH;
                GStack_a8 = pLVar11[boardIndex];
                var newBoardObj = GStack_a8;
                bVar3 = KPKFOPLHEJN.ContainsKey("like_count");
                if (bVar3)
                {
                    value = KPKFOPLHEJN["like_count"];
                    iVar5 = Convert.ToInt32(value);
                }
                else
                {
                    iVar5 = 0;
                }
                newBoardObj.mLikeCount = iVar5;
                newBoardObj.mLikeState = 1;
                pLVar11 = this.HCEMMPGDGFH;
                pLVar11.RemoveAt(boardIndex);
                pLVar11 = this.HCEMMPGDGFH;
                iVar5 = boardIndex;
                GStack_f0 = newBoardObj;
                GStack_a8 = GStack_f0;
                pLVar11.Insert(iVar5, GStack_a8);
                pLVar7 = this.ADDKAAINAKP;
                iVar5 = pLVar7.FindIndex((Slot LGMPNDOONNL) =>
                {
                    return (LGMPNDOONNL.mBoardObj.mIdx) == (newBoardObj.mIdx);
                });
                if ((iVar5) < (0))
                {
                    return;
                }
                pLVar7 = this.ADDKAAINAKP;
                this_03 = pLVar7[iVar5];
                GStack_a8 = newBoardObj;
                if ((this_03) != (null))
                {
                    GStack_138 = GStack_a8;
                    this_03.SetLikeCount(GStack_138);
                    return;
                }
            }
            pLVar11 = this.HCEMMPGDGFH;
            pLVar11.Clear();
            bVar3 = KPKFOPLHEJN.ContainsKey("collection_board_list");
            if (bVar3)
            {
                this_01 = KPKFOPLHEJN["collection_board_list"] as List<object>;
                this_01 = null;
            }
            else
            {
                this_01 = new();
            }
            iVar9 = 0;
            while (true)
            {
                iVar5 = this_01.Count;
                if ((iVar5) <= (iVar9))
                {
                    iVar9 = 0;
                    while (true)
                    {
                        pLVar7 = this.ADDKAAINAKP;
                        iVar5 = pLVar7.Count;
                        if ((iVar5) <= (iVar9))
                        {
                            break;
                        }
                        this_04 = this.ADDKAAINAKP[iVar9];
                        pGVar8 = this_04.gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        iVar9 = (iVar9) + (1);
                    }
                    pGVar8 = this.HAFNILBEKHC;
                    pLVar11 = this.HCEMMPGDGFH;
                    if ((pLVar11) != (null))
                    {
                        iVar5 = pLVar11.Count;
                        UtilityClass.SetActiveSafe(pGVar8, (iVar5) == (0));
                        if ((this) != (null))
                        {
                            this.SetList(0);
                            return;
                        }
                    }
                }
                pLVar11 = this.HCEMMPGDGFH;
                if ((this_01) == (null))
                {
                    break;
                }
                GNBGAECDLEP = this_01[iVar9] as Dictionary<string, object>;
                GStack_f0 = ServerObjectParser.ParseCollectionBoardObj(GNBGAECDLEP);
                GStack_a8 = GStack_f0;
                pLVar11.Add(GStack_a8);
                iVar9 = (iVar9) + (1);
            }
        }, true);
        return;
    }

    public void RemoveAction(int LCGDOCKGKMG)
    {
        int IBOEHDJAPBB;
        NetworkManager this_01;
        HttpData_CollectionBoardDelete this_02;
        
        var idx = LCGDOCKGKMG;
        this_01 = NetworkManager.Instance;
        IBOEHDJAPBB = idx;
        this_02 = new(IBOEHDJAPBB);
        this_01.SendPacket<HttpData_CollectionBoardDelete>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            bool bVar1;
            int iVar2;
            Slot this_00;
            GameObject pGVar3;
            List<CollectionBoardObj> pLVar5;
            List<Slot> pLVar6;
            UITable pUVar7;

            bVar1 = this != null;
            if (bVar1)
            {
                var x = this.gameObject;
                bVar1 = x != null;
                if (bVar1)
                {
                    if ((this.HCEMMPGDGFH) != (null))
                    {
                        pLVar5 = this.HCEMMPGDGFH;
                        iVar2 = pLVar5.FindIndex((CollectionBoardObj LGMPNDOONNL) =>
                        {
                            return (LGMPNDOONNL.mIdx) == (idx);
                        });
                        if ((-(1)) < (iVar2))
                        {
                            pLVar5 = this.HCEMMPGDGFH;
                            pLVar5.RemoveAt(iVar2);
                            pLVar6 = this.ADDKAAINAKP;
                            iVar2 = pLVar6.FindIndex((Slot LGMPNDOONNL) =>
                            {
                                return (LGMPNDOONNL.mBoardObj.mIdx) == (idx);
                            });
                            if ((-(1)) < (iVar2))
                            {
                                pLVar6 = this.ADDKAAINAKP;
                                this_00 = pLVar6[iVar2];
                                pGVar3 = this_00.gameObject;
                                UtilityClass.SetActiveSafe(pGVar3, false);
                            }
                        }
                        pUVar7 = this.OGKCEAJENLD;
                        pUVar7.Reposition();
                        pGVar3 = this.HAFNILBEKHC;
                        iVar2 = this.HCEMMPGDGFH.Count;
                        UtilityClass.SetActiveSafe(pGVar3, (iVar2) == (0));
                        return;
                    }
                }
            }
            return;
        }, true);
        return;
    }

    public void ToggleShowOwn()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;

        bVar1 = this.GAFCCMHNFLH.value;
        if (bVar1)
        {
            this_00 = UserInfo.Instance;
            iVar2 = this_00.GetCollectionCharacter(this.NGGAIBLPEGG.mCharacterGroupUID, this.NGGAIBLPEGG.mAttackRangeTableID);
            if ((iVar2) == (0))
            {
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                NIALLLEJJJA = this_02.GetDescription("collection_txt_0010");
                this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                this.GAFCCMHNFLH.Set(false, false);
                return;
            }
        }
        return;
    }

    public void ToggleMove(int FGNBLEPEEJI)
    {
        bool bVar1;
        UIToggle[] pUVar3;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        pUVar3 = this.FPMKLLEOJPL;
        bVar1 = pUVar3[FGNBLEPEEJI].value;
        if (bVar1)
        {
            this.GAFCCMHNFLH.Set(false, true);
            var key = (ECHAR_ATTACK_RANGE_TYPE) ((FGNBLEPEEJI) + (1));
            GStack_f8 = this.OCCEDKJKDOM[key];
            if (((this.NGGAIBLPEGG.mID) != (GStack_f8.mID)) && ((this.NGGAIBLPEGG.mLegendType) == (GStack_f8.mLegendType)))
            {
                this.DisableInputLabel();
                GStack_f8 = this.OCCEDKJKDOM[key];
                GStack_1b0 = GStack_f8;
                this.Set(GStack_1b0, null);
            }
        }
        return;
    }

    public void ToggleSort(int FGNBLEPEEJI)
    {
        bool bVar1;
        UIToggle[] pUVar3;
        CharacterTableStr GStack_e8;

        pUVar3 = this.IJIDNBJECGI;
        bVar1 = pUVar3[FGNBLEPEEJI].value;
        if (bVar1)
        {
            GStack_e8 = this.NGGAIBLPEGG;
            this.Set(GStack_e8, null);
        }
        return;
    }
}