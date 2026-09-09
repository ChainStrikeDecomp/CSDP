using Kino;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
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

        private void ClickDel()
        {
            throw new NotImplementedException();
        }

        private void ClickLike()
        {
            throw new NotImplementedException();
        }

        private void ClickVisit()
        {
            throw new NotImplementedException();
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

    private void ClickBack()
    {
        throw new NotImplementedException();
    }

    private void ClickMore()
    {
        throw new NotImplementedException();
    }

    private void SubmitOpinion()
    {
        throw new NotImplementedException();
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

    public void MoreList()
    {
        throw new NotImplementedException();
    }

    public void Set(CharacterTableStr HPFPEOIINDC, Action CDLJJDOFOEG)
    {
        throw new NotImplementedException();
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
            fVar11 = float.Parse(pSVar7);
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
}