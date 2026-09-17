using MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using static ChatManager;
using static EventDelegate;
using static GameDefine;
using static TCPDefine;
using static UIRect;

public class UI_Community_Chat : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private GameObject JNBBENINIGL;
    public GameObject JLHBNFGDCHC;
    private UISprite LCJJPAHGLBG;
    private UIInput PAKJPIDJLMA;
    private UIButton KGPKAEGACJD;
    private UIInput DNGCBGOGNEL;
    private UILabel OOCLAECPKJC;
    private UIToggle PNJMPHLMDFF;
    private UIToggle EDONIPOBKHC;
    private UIToggle IONIFNLDMLH;
    private GameObject OFINGHOBNLH;
    private UILabel KHHIHBKEFNE;
    private GameObject PIOLMCOPCBI;
    private UITable JEMPPJFNIEM;
    private Transform FBJBNAIFHNG;
    private GameObject FELACLMIEBO;
    private GameObject FKBHBALAEHK;
    private UI_Community_ChatWhisper OBHIJLAEIKA;
    private InputState GGIJIHMECNI;
    private List<ChatLabel> EIJAOAPKOMM;
    private int EAGHOLIFCKE;
    private long GDMJKCPHADE;
    private bool MOGOIDONBIH;
    private bool JOMEGBDMAAP;
    private WaitForSeconds KDMFJOENAKA;
    private bool EFDKPNGGBLA;
    private BoxCollider NLNILNDMNAF;
    private bool MFPLDPKCHKH;

    private enum InputState
    {
        None = 0,
        Waiting = 1,
        Reconnect = 2
    }

    public bool IsSystemEnable
    {
        get
        {
            return ChatManager.Instance.IsAlived;
        }
    }

    public class ChatLabel : MonoBehaviour
    {
        public readonly Color NoticeColor;
        public readonly Color AlarmColor;
        public readonly Color NormalColor;
        public readonly Color AcquireColor;
        public readonly Color WhisperColor;
        public readonly Color GuildColor;
        public readonly Color MyColor;
        private Transform JJMOAMBLDHO;
        private UILabel KHHIHBKEFNE;
        private GameObject NFBOCLBAIMO;
        private GameObject AIMJKECBPHP;
        private UILabel LJGPIBIDCMC;
        private UIButton KCLMBHFLNLC;
        public UILabel mLbNormal;
        private GameObject NFFCNMCBAKC;
        private UILabel FKLJHPCGMMC;
        private GameObject GGFMIJGLJMM;
        private GameObject MINNMELDKEJ;
        private UIButton AOCOCAOOJHD;
        private UILabel OGAJLHLDKKJ;
        private GameObject[] JKKBMEKJAKG;
        private UILabel HKGJFPOFGCM;
        private GameObject NBINIHBCLGF;
        private UILabel ICFDGLEAIMP;
        private GameObject NMKENJNFOME;
        private UIButton DNGLCPGKGJE;
        private UILabel IOGJMPDNPAM;
        private UILabel BNAPMLKEFBG;
        private GameObject CMGGDMIKOKG;

        public void Awake()
        {
            Vector3 b;
            bool bVar1;
            Transform pTVar2;
            Transform pTVar3;
            GameObject pGVar4;
            UILabel pUVar5;
            UIButton pUVar6;
            GameObject[] pGVar7;
            float uVar10;
            float uVar11;
            float uVar12;
            Vector3 VVar13;
            Vector3 VStack_70;

            pTVar2 = this.transform;
            this.JJMOAMBLDHO = pTVar2;
            pTVar3 = pTVar2.Find("00_Common");
            pGVar4 = pTVar3.gameObject;
            this.NFBOCLBAIMO = pGVar4;
            pUVar5 = pGVar4.GetComponent<UILabel>();
            this.KHHIHBKEFNE = pUVar5;
            pTVar3 = pTVar2.Find("01_Name");
            pGVar4 = pTVar3.gameObject;
            this.AIMJKECBPHP = pGVar4;
            pUVar5 = pGVar4.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar5;
            pTVar3 = pUVar5.transform;
            VVar13 = pTVar3.localPosition;
            VStack_70.z = -5f;
            VStack_70.x = 0.0f;
            VStack_70.y = 0.0f;
            b.z = VStack_70.z;
            b.x = VStack_70.x;
            b.y = VStack_70.y;
            uVar12 = VVar13.z;
            uVar11 = VVar13.y;
            uVar10 = VVar13.x;
            VVar13 += b;
            VVar13.x = uVar10;
            VVar13.y = uVar11;
            VVar13.z = uVar12;
            pTVar3.localPosition = VVar13;
            pUVar6 = this.AIMJKECBPHP.GetComponent<UIButton>();
            this.KCLMBHFLNLC = pUVar6;
            pTVar3 = pTVar2.Find("02_Esq");
            pGVar4 = pTVar3.gameObject;
            this.NFFCNMCBAKC = pGVar4;
            pUVar5 = pGVar4.GetComponent<UILabel>();
            this.mLbNormal = pUVar5;
            pTVar3 = pTVar2.Find("03_Get_Cha");
            pGVar4 = pTVar3.gameObject;
            this.MINNMELDKEJ = pGVar4;
            pTVar3 = pTVar2.Find("03_Get_Cha/Label_Name");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.OGAJLHLDKKJ = pUVar5;
            pTVar3 = pTVar2.Find("03_Get_Cha/Label_Name/Bg");
            pUVar6 = pTVar3.GetComponent<UIButton>();
            this.AOCOCAOOJHD = pUVar6;
            pGVar7 = new GameObject[2];
            pTVar3 = pTVar2.Find("03_Get_Cha/Label_Name/Icon_Star1");
            pGVar4 = pTVar3.gameObject;
            pGVar7[0] = pGVar4;
            pTVar3 = pTVar2.Find("03_Get_Cha/Label_Name/Icon_Star2");
            pGVar4 = pTVar3.gameObject;
            pGVar7[1] = pGVar4;
            this.JKKBMEKJAKG = pGVar7;
            pTVar3 = pTVar2.Find("03_Get_Cha/Label_Name/Label_Num");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.HKGJFPOFGCM = pUVar5;
            if ((pTVar2) != (null))
            {
                pTVar3 = pTVar2.Find("03_Text");
                pGVar4 = pTVar3.gameObject;
                this.NBINIHBCLGF = pGVar4;
                pUVar5 = pGVar4.GetComponent<UILabel>();
                this.ICFDGLEAIMP = pUVar5;
                pTVar3 = pTVar2.Find("04_Get_Item");
                pGVar4 = pTVar3.gameObject;
                this.NMKENJNFOME = pGVar4;
                pTVar3 = pTVar2.Find("04_Get_Item/Label_Name/Bg");
                pUVar6 = pTVar3.GetComponent<UIButton>();
                this.DNGLCPGKGJE = pUVar6;
                pTVar3 = pTVar2.Find("04_Get_Item/Label_Name");
                if ((pTVar3) != (null))
                {
                    pUVar5 = pTVar3.GetComponent<UILabel>();
                    this.IOGJMPDNPAM = pUVar5;
                    pTVar3 = pTVar2.Find("04_Text");
                    pGVar4 = pTVar3.gameObject;
                    this.CMGGDMIKOKG = pGVar4;
                    pUVar5 = pGVar4.GetComponent<UILabel>();
                    this.BNAPMLKEFBG = pUVar5;
                    if ((pTVar2) != (null))
                    {
                        pTVar2 = pTVar2.Find("02_MultiLineText");
                        bVar1 = pTVar2 != null;
                        if (bVar1)
                        {
                            pGVar4 = pTVar2.gameObject;
                            this.GGFMIJGLJMM = pGVar4;
                            pUVar5 = pTVar2.GetComponent<UILabel>();
                            this.FKLJHPCGMMC = pUVar5;
                            pUVar5.supportEncoding = false;
                        }
                        return;
                    }
                }
            }
        }

        public ChatLabel()
        {
            Color CStack_90;
            Color CStack_80;
            Color CStack_70;
            Color CStack_60;
            Color CStack_50;
            Color CStack_40;
            Color CStack_30;
            CStack_30 = new(1.0f, 0.0f, 0.87f);
            this.NoticeColor = CStack_30;
            CStack_40 = new(1, 1, 0);
            this.AlarmColor = CStack_40;
            CStack_50 = new(0.96f, 0.96f, 0.96f);
            this.NormalColor = CStack_50;
            CStack_60 = new(0.09f, 0.95f, 0.99f);
            this.AcquireColor = CStack_60;
            CStack_70 = new(1.0f, 0.39f, 0.0f);
            this.WhisperColor = CStack_70;
            CStack_80 = new(0.0f, 0.98f, 0.0f);
            this.GuildColor = CStack_80;
            CStack_90 = new(1.0f, 0.75f, 0.47f);
            this.MyColor = CStack_90;
        }

        public void Set(CHAT_TYPE OMFLOJFMKNO, string CGNEHDAOPEB, long NCBKBOGDOJO, ELEGEND_CHAR_TYPE INNLCCEGGAC, Action PLMNBDPBEGC, string LEJDKFDJDGO, string BJAAKIHHOPI, string ABOHHAKECIB, Action ADLFAOMAKBJ, string GFMDPGBDECJ, bool KFKHBGHGGEE, int DKNNNMIKEEO, bool OAMAPIBMELE, bool DBECNKGHNKI)
        {
            bool bVar2;
            UserInfo this_01;
            bool uVar3;
            string pSVar5;
            UISprite this_02;
            UIWidget pUVar6;
            UIWidget pUVar8;
            CHAT_TYPE TVar9;
            Transform pTVar10;
            AnchorPoint this_03;
            List<EventDelegate> pLVar12;
            GameObject[] pGVar13;
            UILabel pUVar14;
            GameObject pGVar15;
            float FKBKDOOOEKO;
            float LFEIHHANEIF;

            var nameAction = PLMNBDPBEGC;
            var iconAction = ADLFAOMAKBJ;
            this_01 = UserInfo.Instance;
            var local_130 = this_01.UserInfoObj;
            uVar3 = Inlined.FUN_024e6cac(NCBKBOGDOJO, local_130.mUserId);
            TVar9 = OMFLOJFMKNO;
            if (!uVar3)
            {
                if (OAMAPIBMELE)
                {
                    TVar9 = CHAT_TYPE.GUILD;
                }
            }
            else if ((OMFLOJFMKNO != CHAT_TYPE.GUILD) && (OMFLOJFMKNO != CHAT_TYPE.WHISPHER))
            {
                TVar9 = CHAT_TYPE.MINE;
            }
            this.SetColor(TVar9);
            bVar2 = string.IsNullOrEmpty(CGNEHDAOPEB);
            pUVar14 = this.LJGPIBIDCMC;
            if (bVar2)
            {
                pUVar14.text = string.Empty;
            }
            else
            {
                pSVar5 = UtilityClass.StrFormat("[ {0} ]", CGNEHDAOPEB);
                pUVar14.text = pSVar5;
                pLVar12 = this.KCLMBHFLNLC.onClick;
                EventDelegate.Set(pLVar12, () => nameAction.Invoke());
                pGVar15 = this.LJGPIBIDCMC.gameObject;
                NGUITools.UpdateWidgetCollider(pGVar15, true);
            }
            pGVar15 = this.MINNMELDKEJ;
            UtilityClass.SetActiveSafe(pGVar15, false);
            UtilityClass.SetActiveSafe(this.NBINIHBCLGF, false);
            UtilityClass.SetActiveSafe(this.NMKENJNFOME, false);
            UtilityClass.SetActiveSafe(this.CMGGDMIKOKG, false);
            UtilityClass.SetActiveSafe(this.NFBOCLBAIMO, false);
            pGVar15 = this.AIMJKECBPHP;
            if (DBECNKGHNKI)
            {
                bVar2 = true;
            }
            else
            {
                bVar2 = string.IsNullOrEmpty(CGNEHDAOPEB);
                bVar2 = !bVar2;
            }
            UtilityClass.SetActiveSafe(pGVar15, bVar2);
            UtilityClass.SetActiveSafe(this.NFFCNMCBAKC, true);
            UtilityClass.SetActiveSafe(this.GGFMIJGLJMM, false);
            this.mLbNormal.text = LEJDKFDJDGO;
            bVar2 = string.IsNullOrEmpty(BJAAKIHHOPI);
            if (bVar2)
            {
                pUVar14 = this.FKLJHPCGMMC;
                bVar2 = pUVar14 != null;
                if (bVar2)
                {
                    this.FKLJHPCGMMC.supportEncoding = (OMFLOJFMKNO) == (CHAT_TYPE.ACQUIRE);
                    if ((OMFLOJFMKNO) < (CHAT_TYPE.GUILD_BATTLE_DAY_START))
                    {
                        if (((((CHAT_TYPE.GUILD) < (OMFLOJFMKNO)) || (OMFLOJFMKNO != CHAT_TYPE.NORMAL && OMFLOJFMKNO != CHAT_TYPE.WHISPHER && OMFLOJFMKNO != CHAT_TYPE.GUILD) && (OMFLOJFMKNO < CHAT_TYPE.DEBUG_LOG_DAMAGE || OMFLOJFMKNO > CHAT_TYPE.DEBUG_LOG_SPELL)) && ((OMFLOJFMKNO) != (CHAT_TYPE.ACQUIRE))))
                        {
                            if ((DBECNKGHNKI) && string.IsNullOrEmpty(BJAAKIHHOPI))
                            {
                                this.mLbNormal.overflowMethod = UILabel.Overflow.ClampContent;
                                this_03 = this.mLbNormal.rightAnchor;
                                pTVar10 = this.JJMOAMBLDHO.parent;
                                pTVar10 = pTVar10.Find("Bg");
                                FKBKDOOOEKO = 1.0f;
                                LFEIHHANEIF = 1.0f;
                            }
                            else
                            {
                                this.mLbNormal.overflowMethod = UILabel.Overflow.ResizeFreely;
                                this_03 = this.mLbNormal.rightAnchor;
                                FKBKDOOOEKO = 0.0f;
                                LFEIHHANEIF = 0.0f;
                                pTVar10 = null;
                            }
                            this_03.Set(pTVar10, FKBKDOOOEKO, LFEIHHANEIF);
                            this.mLbNormal.ResetAndUpdateAnchors();
                            if ((OMFLOJFMKNO) == (CHAT_TYPE.ALARM))
                            {
                                bVar2 = this.AIMJKECBPHP.activeSelf;
                                pUVar8 = this.NFFCNMCBAKC.GetComponent<UIWidget>();
                                if (bVar2)
                                {
                                    pUVar8.updateAnchors = AnchorUpdate.OnUpdate;
                                }
                                else
                                {
                                    pUVar8.updateAnchors = AnchorUpdate.OnEnable;
                                }
                            }
                            else
                            {
                                pUVar8 = this.NFFCNMCBAKC.GetComponent<UIWidget>();
                                pUVar8.updateAnchors = AnchorUpdate.OnUpdate;
                            }
                            return;
                        }
                    }
                    else if ((OMFLOJFMKNO > CHAT_TYPE.GUILD_BATTLE_GUARDIAN_END || OMFLOJFMKNO < CHAT_TYPE.GUILD_BATTLE_DAY_START) && (OMFLOJFMKNO != TCPDefine.CHAT_TYPE.DEBUG))
                    {
                        if ((DBECNKGHNKI) && string.IsNullOrEmpty(BJAAKIHHOPI))
                        {
                            this.mLbNormal.overflowMethod = UILabel.Overflow.ClampContent;
                            this_03 = this.mLbNormal.rightAnchor;
                            pTVar10 = this.JJMOAMBLDHO.parent;
                            pTVar10 = pTVar10.Find("Bg");
                            FKBKDOOOEKO = 1.0f;
                            LFEIHHANEIF = 1.0f;
                        }
                        else
                        {
                            this.mLbNormal.overflowMethod = UILabel.Overflow.ResizeFreely;
                            this_03 = this.mLbNormal.rightAnchor;
                            FKBKDOOOEKO = 0.0f;
                            LFEIHHANEIF = 0.0f;
                            pTVar10 = null;
                        }
                        this_03.Set(pTVar10, FKBKDOOOEKO, LFEIHHANEIF);
                        this.mLbNormal.ResetAndUpdateAnchors();
                        if ((OMFLOJFMKNO) == (CHAT_TYPE.ALARM))
                        {
                            bVar2 = this.AIMJKECBPHP.activeSelf;
                            pUVar8 = this.NFFCNMCBAKC.GetComponent<UIWidget>();
                            if (bVar2)
                            {
                                pUVar8.updateAnchors = AnchorUpdate.OnUpdate;
                            }
                            else
                            {
                                pUVar8.updateAnchors = AnchorUpdate.OnEnable;
                            }
                        }
                        else
                        {
                            pUVar8 = this.NFFCNMCBAKC.GetComponent<UIWidget>();
                            pUVar8.updateAnchors = AnchorUpdate.OnUpdate;
                        }
                        return;
                    }
                    this.FKLJHPCGMMC.text = LEJDKFDJDGO;
                    pGVar15 = this.NFFCNMCBAKC;
                    UtilityClass.SetActiveSafe(pGVar15, false);
                    UtilityClass.SetActiveSafe(this.GGFMIJGLJMM, true);
                }
            }
            else
            {
                bVar2 = string.IsNullOrEmpty(ABOHHAKECIB);
                if (bVar2)
                {
                    bVar2 = string.IsNullOrEmpty(GFMDPGBDECJ);
                    if (bVar2)
                    {
                        if ((DBECNKGHNKI) && string.IsNullOrEmpty(BJAAKIHHOPI))
                        {
                            this.mLbNormal.overflowMethod = UILabel.Overflow.ClampContent;
                            this_03 = this.mLbNormal.rightAnchor;
                            pTVar10 = this.JJMOAMBLDHO.parent;
                            pTVar10 = pTVar10.Find("Bg");
                            FKBKDOOOEKO = 1.0f;
                            LFEIHHANEIF = 1.0f;
                        }
                        else
                        {
                            this.mLbNormal.overflowMethod = UILabel.Overflow.ResizeFreely;
                            this_03 = this.mLbNormal.rightAnchor;
                            FKBKDOOOEKO = 0.0f;
                            LFEIHHANEIF = 0.0f;
                            pTVar10 = null;
                        }
                        this_03.Set(pTVar10, FKBKDOOOEKO, LFEIHHANEIF);
                        this.mLbNormal.ResetAndUpdateAnchors();
                        if ((OMFLOJFMKNO) == (CHAT_TYPE.ALARM))
                        {
                            bVar2 = this.AIMJKECBPHP.activeSelf;
                            pUVar8 = this.NFFCNMCBAKC.GetComponent<UIWidget>();
                            if (bVar2)
                            {
                                pUVar8.updateAnchors = AnchorUpdate.OnUpdate;
                            }
                            else
                            {
                                pUVar8.updateAnchors = AnchorUpdate.OnEnable;
                            }
                        }
                        else
                        {
                            pUVar8 = this.NFFCNMCBAKC.GetComponent<UIWidget>();
                            pUVar8.updateAnchors = AnchorUpdate.OnUpdate;
                        }
                        return;
                    }
                    pGVar15 = this.MINNMELDKEJ;
                    UtilityClass.SetActiveSafe(pGVar15, true);
                    UtilityClass.SetActiveSafe(this.NBINIHBCLGF, true);
                    pGVar13 = this.JKKBMEKJAKG;
                    UtilityClass.SetActiveSafe(pGVar13[0], !KFKHBGHGGEE);
                    if ((INNLCCEGGAC) == (GameDefine.ELEGEND_CHAR_TYPE.NONE))
                    {
                        pSVar5 = UIUtilityClass.GetSpriteName_Grade(KFKHBGHGGEE);
                    }
                    else
                    {
                        pSVar5 = UIUtilityClass.GetSpriteName_GradeLegend(KFKHBGHGGEE);
                    }
                    pGVar13 = this.JKKBMEKJAKG;
                    this_02 = pGVar13[1].GetComponent<UISprite>();
                    this_02.spriteName = pSVar5;
                    pGVar13 = this.JKKBMEKJAKG;
                    pGVar15 = pGVar13[1];
                    UtilityClass.SetActiveSafe(pGVar15, KFKHBGHGGEE);
                    pUVar14 = this.HKGJFPOFGCM;
                    pSVar5 = string.Empty;
                    if ((0) < (DKNNNMIKEEO))
                    {
                        pSVar5 = UtilityClass.StrFormat("{0}", DKNNNMIKEEO);
                    }
                    pUVar14.text = pSVar5;
                    this.OGAJLHLDKKJ.text = GFMDPGBDECJ;
                    this.ICFDGLEAIMP.text = BJAAKIHHOPI;
                    pUVar6 = this.AOCOCAOOJHD.GetComponent<UIWidget>();
                    pUVar6.ResizeCollider();
                    pLVar12 = this.AOCOCAOOJHD.onClick;
                    EventDelegate.Set(pLVar12, () => iconAction.Invoke());
                }
                else
                {
                    pGVar15 = this.NMKENJNFOME;
                    UtilityClass.SetActiveSafe(pGVar15, true);
                    UtilityClass.SetActiveSafe(this.CMGGDMIKOKG, true);
                    UtilityClass.SetActiveSafe(this.AIMJKECBPHP, true);
                    this.IOGJMPDNPAM.text = ABOHHAKECIB;
                    this.BNAPMLKEFBG.text = BJAAKIHHOPI;
                    pUVar6 = this.DNGLCPGKGJE.GetComponent<UIWidget>();
                    pUVar6.ResizeCollider();
                    pLVar12 = this.DNGLCPGKGJE.onClick;
                    EventDelegate.Set(pLVar12, () => iconAction.Invoke());
                }
            }
            if ((DBECNKGHNKI) && string.IsNullOrEmpty(BJAAKIHHOPI))
            {
                this.mLbNormal.overflowMethod = UILabel.Overflow.ClampContent;
                this_03 = this.mLbNormal.rightAnchor;
                pTVar10 = this.JJMOAMBLDHO.parent;
                pTVar10 = pTVar10.Find("Bg");
                FKBKDOOOEKO = 1.0f;
                LFEIHHANEIF = 1.0f;
            }
            else
            {
                this.mLbNormal.overflowMethod = UILabel.Overflow.ResizeFreely;
                this_03 = this.mLbNormal.rightAnchor;
                FKBKDOOOEKO = 0.0f;
                LFEIHHANEIF = 0.0f;
                pTVar10 = null;
            }
            this_03.Set(pTVar10, FKBKDOOOEKO, LFEIHHANEIF);
            this.mLbNormal.ResetAndUpdateAnchors();
            if ((OMFLOJFMKNO) == (CHAT_TYPE.ALARM))
            {
                bVar2 = this.AIMJKECBPHP.activeSelf;
                pUVar8 = this.NFFCNMCBAKC.GetComponent<UIWidget>();
                if (bVar2)
                {
                    pUVar8.updateAnchors = AnchorUpdate.OnUpdate;
                }
                else
                {
                    pUVar8.updateAnchors = AnchorUpdate.OnEnable;
                }
            }
            else
            {
                pUVar8 = this.NFFCNMCBAKC.GetComponent<UIWidget>();
                pUVar8.updateAnchors = AnchorUpdate.OnUpdate;
            }
            return;
        }

        public void SetColor(CHAT_TYPE OMFLOJFMKNO)
        {
            Color LNENGBAHBKI;
            Color LNENGBAHBKI_00;
            Color LNENGBAHBKI_01;
            Color LNENGBAHBKI_02;
            Color LNENGBAHBKI_03;
            Color LNENGBAHBKI_04;
            Color LNENGBAHBKI_05;
            bool bVar1;
            UILabel x;
            float fVar2;
            float fVar5;
            float fVar6;
            Color local_60;
            Color uVar3;

            local_60 = this.NormalColor;
            if ((OMFLOJFMKNO) <= CHAT_TYPE.NOTICE_WHISPER)
            {
                if ((OMFLOJFMKNO) <= CHAT_TYPE.WHISPHER)
                {
                    if ((OMFLOJFMKNO) == (CHAT_TYPE.NORMAL))
                    {
                        LNENGBAHBKI = local_60;
                        this.LJGPIBIDCMC.color = LNENGBAHBKI;
                        LNENGBAHBKI_00 = local_60;
                        this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
                        LNENGBAHBKI_01 = local_60;
                        this.mLbNormal.color = LNENGBAHBKI_01;
                        LNENGBAHBKI_02 = local_60;
                        this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
                        LNENGBAHBKI_03 = local_60;
                        this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
                        LNENGBAHBKI_04 = local_60;
                        this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
                        x = this.FKLJHPCGMMC;
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            LNENGBAHBKI_05 = local_60;
                            this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
                        }
                        return;
                    }
                    if ((OMFLOJFMKNO) == (CHAT_TYPE.MINE))
                    {
                        uVar3 = this.MyColor;
                    }
                    else
                    {
                        if ((OMFLOJFMKNO) != (CHAT_TYPE.WHISPHER))
                        {
                            LNENGBAHBKI = local_60;
                            this.LJGPIBIDCMC.color = LNENGBAHBKI;
                            LNENGBAHBKI_00 = local_60;
                            this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
                            LNENGBAHBKI_01 = local_60;
                            this.mLbNormal.color = LNENGBAHBKI_01;
                            LNENGBAHBKI_02 = local_60;
                            this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
                            LNENGBAHBKI_03 = local_60;
                            this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
                            LNENGBAHBKI_04 = local_60;
                            this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
                            x = this.FKLJHPCGMMC;
                            bVar1 = x != null;
                            if (bVar1)
                            {
                                LNENGBAHBKI_05 = local_60;
                                this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
                            }
                            return;
                        }
                        uVar3 = this.WhisperColor;
                    }
                }
                else if (OMFLOJFMKNO == CHAT_TYPE.GUILD)
                {
                    uVar3 = this.GuildColor;
                }
                else
                {
                    if (OMFLOJFMKNO == CHAT_TYPE.GUILD_ALARM_NOTICE || OMFLOJFMKNO == CHAT_TYPE.GUILD_ALARM_JOIN || OMFLOJFMKNO == CHAT_TYPE.GUILD_ALARM_WITHDRAW || OMFLOJFMKNO == CHAT_TYPE.GUILD_ALARM_MASTER || OMFLOJFMKNO == CHAT_TYPE.GUILD_ALARM_SUBMASTER)
                    {
                        uVar3 = this.AlarmColor;
                    }
                    else if (OMFLOJFMKNO != CHAT_TYPE.NOTICE_NORMAL && OMFLOJFMKNO != CHAT_TYPE.NOTICE_GUILD && OMFLOJFMKNO != CHAT_TYPE.NOTICE_WHISPER)
                    {
                        LNENGBAHBKI = local_60;
                        this.LJGPIBIDCMC.color = LNENGBAHBKI;
                        LNENGBAHBKI_00 = local_60;
                        this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
                        LNENGBAHBKI_01 = local_60;
                        this.mLbNormal.color = LNENGBAHBKI_01;
                        LNENGBAHBKI_02 = local_60;
                        this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
                        LNENGBAHBKI_03 = local_60;
                        this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
                        LNENGBAHBKI_04 = local_60;
                        this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
                        x = this.FKLJHPCGMMC;
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            LNENGBAHBKI_05 = local_60;
                            this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
                        }
                        return;
                    }
                    else
                    {
                        uVar3 = this.NoticeColor;
                    }
                }
            }
            else
            {
                if (CHAT_TYPE.ACQUIRE_GUILD < (OMFLOJFMKNO))
                {
                    if ((OMFLOJFMKNO) == (CHAT_TYPE.DEBUG_LOG_DAMAGE))
                    {
                        fVar2 = 1.0f;
                        fVar5 = 0.0f;
                        fVar6 = 0.0f;
                    }
                    else if (OMFLOJFMKNO == CHAT_TYPE.DEBUG_LOG_AI)
                    {
                        fVar2 = 1.0f;
                        fVar6 = 0.0f;
                        fVar5 = 1.0f;
                    }
                    else
                    {
                        if ((OMFLOJFMKNO) != (CHAT_TYPE.DEBUG_LOG_SPELL))
                        {
                            if (OMFLOJFMKNO < CHAT_TYPE.GUILD_BATTLE_DAY_START || OMFLOJFMKNO > CHAT_TYPE.GUILD_BATTLE_GUARDIAN_END)
                            {
                                LNENGBAHBKI = local_60;
                                this.LJGPIBIDCMC.color = LNENGBAHBKI;
                                LNENGBAHBKI_00 = local_60;
                                this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
                                LNENGBAHBKI_01 = local_60;
                                this.mLbNormal.color = LNENGBAHBKI_01;
                                LNENGBAHBKI_02 = local_60;
                                this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
                                LNENGBAHBKI_03 = local_60;
                                this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
                                LNENGBAHBKI_04 = local_60;
                                this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
                                x = this.FKLJHPCGMMC;
                                bVar1 = x != null;
                                if (bVar1)
                                {
                                    LNENGBAHBKI_05 = local_60;
                                    this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
                                }
                                return;
                            }
                            else
                            {
                                uVar3 = this.GuildColor;
                                local_60 = uVar3;
                                LNENGBAHBKI = local_60;
                                this.LJGPIBIDCMC.color = LNENGBAHBKI;
                                LNENGBAHBKI_00 = local_60;
                                this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
                                LNENGBAHBKI_01 = local_60;
                                this.mLbNormal.color = LNENGBAHBKI_01;
                                LNENGBAHBKI_02 = local_60;
                                this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
                                LNENGBAHBKI_03 = local_60;
                                this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
                                LNENGBAHBKI_04 = local_60;
                                this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
                                x = this.FKLJHPCGMMC;
                                bVar1 = x != null;
                                if (bVar1)
                                {
                                    LNENGBAHBKI_05 = local_60;
                                    this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
                                }
                                return;
                            }
                        }
                        fVar5 = 1.0f;
                        fVar2 = 0.0f;
                        fVar6 = fVar5;
                    }
                    local_60 = new(fVar2, fVar5, fVar6);
                    LNENGBAHBKI = local_60;
                    this.LJGPIBIDCMC.color = LNENGBAHBKI;
                    LNENGBAHBKI_00 = local_60;
                    this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
                    LNENGBAHBKI_01 = local_60;
                    this.mLbNormal.color = LNENGBAHBKI_01;
                    LNENGBAHBKI_02 = local_60;
                    this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
                    LNENGBAHBKI_03 = local_60;
                    this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
                    LNENGBAHBKI_04 = local_60;
                    this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
                    x = this.FKLJHPCGMMC;
                    bVar1 = x != null;
                    if (bVar1)
                    {
                        LNENGBAHBKI_05 = local_60;
                        this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
                    }
                    return;
                }
                if ((OMFLOJFMKNO) == (CHAT_TYPE.ALARM))
                {
                    uVar3 = this.AlarmColor;
                }
                else
                {
                    if ((OMFLOJFMKNO) != (CHAT_TYPE.ACQUIRE))
                    {
                        if ((OMFLOJFMKNO) != (CHAT_TYPE.ACQUIRE_GUILD))
                        {
                            LNENGBAHBKI = local_60;
                            this.LJGPIBIDCMC.color = LNENGBAHBKI;
                            LNENGBAHBKI_00 = local_60;
                            this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
                            LNENGBAHBKI_01 = local_60;
                            this.mLbNormal.color = LNENGBAHBKI_01;
                            LNENGBAHBKI_02 = local_60;
                            this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
                            LNENGBAHBKI_03 = local_60;
                            this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
                            LNENGBAHBKI_04 = local_60;
                            this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
                            x = this.FKLJHPCGMMC;
                            bVar1 = x != null;
                            if (bVar1)
                            {
                                LNENGBAHBKI_05 = local_60;
                                this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
                            }
                            return;
                        }
                        uVar3 = this.GuildColor;
                        local_60 = uVar3;
                        LNENGBAHBKI = local_60;
                        this.LJGPIBIDCMC.color = LNENGBAHBKI;
                        LNENGBAHBKI_00 = local_60;
                        this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
                        LNENGBAHBKI_01 = local_60;
                        this.mLbNormal.color = LNENGBAHBKI_01;
                        LNENGBAHBKI_02 = local_60;
                        this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
                        LNENGBAHBKI_03 = local_60;
                        this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
                        LNENGBAHBKI_04 = local_60;
                        this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
                        x = this.FKLJHPCGMMC;
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            LNENGBAHBKI_05 = local_60;
                            this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
                        }
                        return;
                    }
                    uVar3 = this.AcquireColor;
                }
            }
            local_60 = uVar3;
            LNENGBAHBKI = local_60;
            this.LJGPIBIDCMC.color = LNENGBAHBKI;
            LNENGBAHBKI_00 = local_60;
            this.KCLMBHFLNLC.defaultColor = LNENGBAHBKI_00;
            LNENGBAHBKI_01 = local_60;
            this.mLbNormal.color = LNENGBAHBKI_01;
            LNENGBAHBKI_02 = local_60;
            this.KHHIHBKEFNE.color = LNENGBAHBKI_02;
            LNENGBAHBKI_03 = local_60;
            this.ICFDGLEAIMP.color = LNENGBAHBKI_03;
            LNENGBAHBKI_04 = local_60;
            this.BNAPMLKEFBG.color = LNENGBAHBKI_04;
            x = this.FKLJHPCGMMC;
            bVar1 = x != null;
            if (bVar1)
            {
                LNENGBAHBKI_05 = local_60;
                this.FKLJHPCGMMC.color = LNENGBAHBKI_05;
            }
            return;
        }
    }

    public void OnSubmitChat()
    {
        bool bVar2;
        int iVar3;
        string pSVar4;
        string oldValue;
        TableManager pTVar5;
        ChatManager pAVar6;
        ChatManager pCVar7;
        UserInfo this_00;
        CommonMessageBox this_01;
        List<HistoryStr> this_02;
        GameObject KPABBBGBLAP;
        Vector3 AOBHAHKJLNJ;
        HistoryStr CStack_3f0;
        HistoryStr CStack_228;

        bVar2 = this.IsSystemEnable;
        if (!(bVar2))
        {
            this.Lock(true);
            pCVar7 = ChatManager.Instance;
            if ((pCVar7) != (null))
            {
                pCVar7.MakeDisconnectAlarm();
                pCVar7 = ChatManager.Instance;
                if ((pCVar7) != (null))
                {
                    pCVar7.ReConnect(true);
                    return;
                }
            }
        }
        if (!this.EFDKPNGGBLA)
        {
            this.EFDKPNGGBLA = true;
            pSVar4 = this.PAKJPIDJLMA.value;
            oldValue = Environment.NewLine;
            pSVar4 = pSVar4.Replace(oldValue, string.Empty);
            pSVar4 = pSVar4.Replace("\n", string.Empty);
            pTVar5 = TableManager.Instance;
            bVar2 = pTVar5.IsBlockedFunctionControl("CHAT_CSMANTIS_0157627");
            if (!(bVar2))
            {
                pTVar5 = TableManager.Instance;
                bVar2 = pSVar4.Equals(pTVar5.GetDescription("chat_default_005"));
                if (bVar2)
                {
                    this.SetDefaultInputText();
                    this.PAKJPIDJLMA.enabled = true;
                    if ((this.PAKJPIDJLMA) != (null))
                    {
                        this.PAKJPIDJLMA.RemoveFocus();
                        this.EFDKPNGGBLA = false;
                        this.GGIJIHMECNI = 0;
                        return;
                    }
                }
            }
            pTVar5 = TableManager.Instance;
            pSVar4 = pTVar5.CheckProhibitWordReceive(pSVar4);
            this.StartCoroutine("ChatInputCoolTime");
            pAVar6 = ChatManager.Instance;
            if ((pAVar6.mChatTabType) == CHAT_TYPE.WHISPHER)
            {
                var CHDOKKDHBEI = this.GDMJKCPHADE;
                if ((CHDOKKDHBEI) < (1))
                {
                    this_01 = CommonMessageBox.Instance;
                    pTVar5 = TableManager.Instance;
                    if ((pTVar5) != (null))
                    {
                        pSVar4 = pTVar5.GetDescription("dm_select_002");
                        if ((this_01) != (null))
                        {
                            this_01.ShowOk(pSVar4, string.Empty, string.Empty, null);
                            return;
                        }
                    }
                }
                pCVar7 = ChatManager.Instance;
                pAVar6 = ChatManager.Instance;
                pSVar4 = this.MakeChatMessage(pSVar4, pAVar6.mChatTabType);
                pCVar7.Req_UserWhisper(pSVar4, CHDOKKDHBEI);
            }
            else
            {
                pAVar6 = ChatManager.Instance;
                if ((pAVar6.mChatTabType) == CHAT_TYPE.GUILD)
                {
                    this_00 = UserInfo.Instance;
                    var CStack_228_1 = this_00.mGuildUserInfo;
                    if ((CStack_228_1.mGuildUID) < (1))
                    {
                        pCVar7 = ChatManager.Instance;
                        pCVar7.AddAlarmToWithdraw();
                        pCVar7 = ChatManager.Instance;
                        this_02 = pCVar7.GetHistoryList();
                        iVar3 = this_02.Count;
                        CStack_228 = this_02[(iVar3) + (-(1))];
                        CStack_3f0 = CStack_228;
                        this.ParseMessege(CStack_3f0);
                    }
                    else
                    {
                        pCVar7 = ChatManager.Instance;
                        pSVar4 = this.MakeChatMessage(pSVar4, CHAT_TYPE.GUILD);
                        pCVar7.SendUserGuildChat(pSVar4);
                    }
                }
                else
                {
                    pCVar7 = ChatManager.Instance;
                    pAVar6 = ChatManager.Instance;
                    pSVar4 = this.MakeChatMessage(pSVar4, pAVar6.mChatTabType);
                    pCVar7.SendUserChat(pSVar4);
                }
            }
            this.GGIJIHMECNI = 0;
            this.PAKJPIDJLMA.isSelected = false;
            this.PAKJPIDJLMA.value = String.Empty;
            this.PAKJPIDJLMA.RemoveFocus();
            KPABBBGBLAP = this.PIOLMCOPCBI;
            AOBHAHKJLNJ = Vector3.zero;
            SpringPanel.Begin(KPABBBGBLAP, AOBHAHKJLNJ, 8.0f);
        }
        return;
    }

    public void CheckAbleChat()
    {
        ChatManager pAVar1;
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;

        if ((this.MOGOIDONBIH) != (false))
        {
            pAVar1 = ChatManager.Instance;
            if ((pAVar1.mChatTabType) == CHAT_TYPE.WHISPHER)
            {
                this_00 = CommonMessageBox.Instance;
                this_01 = TableManager.Instance;
                NIALLLEJJJA = this_01.GetDescription("dm_select_002");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, (_) => PAKJPIDJLMA.isSelected = false);
                return;
            }
        }
        this.GGIJIHMECNI = InputState.Waiting;
        this.PAKJPIDJLMA.value = String.Empty;
        return;
    }

    public void OnSubmitChannel()
    {
        bool bVar1;
        int EPDMKHIJJIG;
        int iVar2;
        string pSVar3;
        string value;
        ChatManager pCVar4;
        TableManager pTVar5;
        UIManager this_00;
        UILabel pUVar7;
        UIInput pUVar8;
        UIInput ppUVar9;

        bVar1 = this.IsSystemEnable;
        if (bVar1)
        {
            ppUVar9 = this.DNGCBGOGNEL;
            pSVar3 = ppUVar9.value;
            value = Regex.Replace(pSVar3, "\\D", string.Empty);
            bVar1 = string.IsNullOrEmpty(value);
            pSVar3 = "0";
            if (!(bVar1))
            {
                pSVar3 = value;
            }
            EPDMKHIJJIG = int.Parse(pSVar3);
            if (((EPDMKHIJJIG) < (0)) || string.IsNullOrEmpty(value))
            {
                pUVar8 = ppUVar9;
                pCVar4 = ChatManager.Instance;
                var iStack_44 = pCVar4.GetJoinedChannel();
                pSVar3 = Inlined.FUN_024e61d4(iStack_44);
                pUVar8.value = pSVar3;
                pUVar7 = this.OOCLAECPKJC;
                pTVar5 = TableManager.Instance;
                if ((pTVar5) != (null))
                {
                    pSVar3 = pTVar5.GetDescription("chat_default_004");
                    pCVar4 = ChatManager.Instance;
                    var iStack_48 = pCVar4.GetJoinedChannel();
                    pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_48);
                    if ((pUVar7) != (null))
                    {
                        pUVar7.text = pSVar3;
                        return;
                    }
                }
            }
            pCVar4 = ChatManager.Instance;
            iVar2 = pCVar4.GetJoinedChannel();
            if ((EPDMKHIJJIG) == (iVar2))
            {
                this.SetDefaultInputText();
                this.DNGCBGOGNEL.RemoveFocus();
                pUVar8 = ppUVar9;
                pCVar4 = ChatManager.Instance;
                var iStack_44 = pCVar4.GetJoinedChannel();
                pSVar3 = Inlined.FUN_024e61d4(iStack_44);
                pUVar8.value = pSVar3;
                pUVar7 = this.OOCLAECPKJC;
                pTVar5 = TableManager.Instance;
                pSVar3 = pTVar5.GetDescription("chat_default_004");
                pCVar4 = ChatManager.Instance;
                var iStack_4c = pCVar4.GetJoinedChannel();
                pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_4c);
                pUVar7.text = pSVar3;
            }
            else
            {
                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_Indicator);
                pCVar4 = ChatManager.Instance;
                pCVar4.SendChangeGroup(EPDMKHIJJIG);
            }
        }
        else
        {
            this.Lock(true);
            pCVar4 = ChatManager.Instance;
            pCVar4.MakeDisconnectAlarm();
            pCVar4 = ChatManager.Instance;
            pCVar4.ReConnect(true);
        }
        pUVar8 = this.DNGCBGOGNEL;
        pUVar8.isSelected = false;
        pUVar8 = this.DNGCBGOGNEL;
        if ((pUVar8) != (null))
        {
            pUVar8.RemoveFocus();
            this.JOMEGBDMAAP = true;
            return;
        }
    }

    public void ClickBack()
    {
        ChatManager this_00;
        IWhisperBadge pIVar6;

        pIVar6 = this.mWhisper;
        pIVar6.Unsubscribe();
        this_00 = ChatManager.Instance;
        this_00.CloseMainUI();
        return;
    }

    public void ToggleNormalAction()
    {
        bool bVar1;
        ChatManager pAVar2;

        bVar1 = this.PNJMPHLMDFF.value;
        if (!(bVar1))
        {
            return;
        }
        pAVar2 = ChatManager.Instance;
        pAVar2.mChatTabType = CHAT_TYPE.NORMAL;
        this.ClearChat();
        this.SetHistory();
        this.OBHIJLAEIKA.Close();
        Inlined.FUN_01e6f42c(this);
        return;
    }

    public void ToggleGuildAction()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox pCVar3;
        string pSVar4;
        UserInfo this_00;
        ChatManager pAVar5;
        GameInfo pPVar6;
        GameObject BGPFPBHEKJL;
        GuildUserObj GStack_a8;

        bVar1 = this.EDONIPOBKHC.value;
        if (bVar1)
        {
            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("ChatGuild");
            if (bVar1)
            {
                pCVar3 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                pSVar4 = pTVar2.GetDescription("common_msg0052");
                pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, null);
                return;
            }
            this_00 = UserInfo.Instance;
            GStack_a8 = this_00.mGuildUserInfo;
            if ((GStack_a8.mGuildUID) == (0))
            {
                pCVar3 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                pSVar4 = pTVar2.GetDescription("chat_default_014");
                pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, (_) =>
                {
                    ChatManager pAVar1;
                    UIToggle this_00;

                    pAVar1 = ChatManager.Instance;
                    if ((pAVar1.mChatTabType) == CHAT_TYPE.WHISPHER)
                    {
                        this_00 = this.IONIFNLDMLH;
                    }
                    else
                    {
                        this_00 = this.PNJMPHLMDFF;
                    }
                    this_00.Set(true, true);
                    return;
                });
            }
            else
            {
                pAVar5 = ChatManager.Instance;
                pAVar5.mChatTabType = CHAT_TYPE.GUILD;
                this.ClearChat();
                this.SetHistory();
                this.OBHIJLAEIKA.Close();
                pPVar6 = GameInfo.Instance;
                this.AddNoticeChat(pPVar6.mGMSChatFixObj.mMessage);
                BGPFPBHEKJL = this.JLHBNFGDCHC;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
        }
        return;
    }

    public void ToggleWhisperAction()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string pSVar3;
        ChatManager pAVar4;
        GameObject BGPFPBHEKJL;

        bVar1 = this.IONIFNLDMLH.value;
        if (bVar1)
        {
            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("ChatWhisper");
            if (bVar1)
            {
                this_00 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("common_msg0052");
                this_00.ShowOk(pSVar3, string.Empty, string.Empty, null);
                return;
            }
            pAVar4 = ChatManager.Instance;
            pAVar4.mChatTabType = CHAT_TYPE.WHISPHER;
            this.ClearChat();
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("dm_select_001");
            this.AddChatLabel(CHAT_TYPE.ALARM, string.Empty, 0, GameDefine.ELEGEND_CHAR_TYPE.NONE, null, pSVar3, string.Empty, string.Empty, null, string.Empty, false, 0, false);
            this.SetHistory();
            this.OBHIJLAEIKA.Open();
            BGPFPBHEKJL = this.JLHBNFGDCHC;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        }
        else
        {
            this.OBHIJLAEIKA.Close();
        }
        bVar1 = this.IONIFNLDMLH.value;
        this.ChangeChatInputSize(bVar1);
        return;
    }

    public void Stop_AllCoroutines()
    {
        this.StopAllCoroutines();
        return;
    }

    public void Close()
    {
        bool bVar1;
        TableManager this_00;
        GameObject BGPFPBHEKJL;

        this.PAKJPIDJLMA.value = String.Empty;
        this.PAKJPIDJLMA.RemoveFocus();
        this.InputDefaultTextDescriptionSetting();
        this.EFDKPNGGBLA = false;
        this.GGIJIHMECNI = 0;
        this.SetCamera(false);
        BGPFPBHEKJL = this.JNBBENINIGL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("135_8_2");
        if (bVar1)
        {
            return;
        }
        UICamera.activeTouches.Clear();
        return;
    }

    private void InputDefaultTextDescriptionSetting()
    {
        PAKJPIDJLMA.defaultText = TableManager.Instance.GetDescription("chat_default_005");
    }

    public void SetCamera(bool KFANMCOGEGM)
    {
        if (FKBHBALAEHK != null)
        {
            UtilityClass.SetActiveSafe(FKBHBALAEHK, KFANMCOGEGM);
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UISprite pUVar3;
        UIInput pUVar4;
        BoxCollider pUVar6;
        UIButton pUVar6_1;
        UITable pUVar6_2;
        UIButton pUVar7;
        UILabel pUVar8;
        UIToggle pUVar9;
        UI_Community_ChatWhisper this_00;
        TableManager pTVar10;
        string pSVar11;
        List<EventDelegate> pLVar13;

        base.Awake();
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pGVar2 = this.gameObject;
        this.JNBBENINIGL = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Chat/Chat_Text_Bar");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.LCJJPAHGLBG = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Chat/Chat_Text_Bar/Label");
        pUVar4 = pTVar1.GetComponent<UIInput>();
        this.PAKJPIDJLMA = pUVar4;
        pLVar13 = pUVar4.onSubmit;
        EventDelegate.Set(pLVar13, OnSubmitChat);
        this.PAKJPIDJLMA.selectAllTextOnFocus = false;
        pUVar6 = this.PAKJPIDJLMA.GetComponent<BoxCollider>();
        this.NLNILNDMNAF = pUVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Chat/Chat_Text_Bar/Label");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        this.KGPKAEGACJD = pUVar7;
        pLVar13 = pUVar7.onClick;
        EventDelegate.Set(pLVar13, CheckAbleChat);
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Channel");
        pGVar2 = pTVar1.gameObject;
        this.JLHBNFGDCHC = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Channel/Icon_Change/Label");
        pUVar4 = pTVar1.GetComponent<UIInput>();
        this.DNGCBGOGNEL = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Channel/Icon_Change/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.OOCLAECPKJC = pUVar8;
        pLVar13 = this.DNGCBGOGNEL.onSubmit;
        EventDelegate.Set(pLVar13, OnSubmitChannel);
        this.DNGCBGOGNEL.selectAllTextOnFocus = false;
        this.JOMEGBDMAAP = true;
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar6_1 = pTVar1.GetComponent<UIButton>();
        pLVar13 = pUVar6_1.onClick;
        EventDelegate.Set(pLVar13, ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab1");
        pUVar9 = pTVar1.GetComponent<UIToggle>();
        this.PNJMPHLMDFF = pUVar9;
        pUVar9.Set(false, true);
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab2");
        pUVar9 = pTVar1.GetComponent<UIToggle>();
        this.EDONIPOBKHC = pUVar9;
        pUVar9.Set(false, true);
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab3");
        pUVar9 = pTVar1.GetComponent<UIToggle>();
        this.IONIFNLDMLH = pUVar9;
        pUVar9.Set(false, true);
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab3/Badge");
        pGVar2 = pTVar1.gameObject;
        this.OFINGHOBNLH = pGVar2;
        pLVar13 = this.PNJMPHLMDFF.onChange;
        EventDelegate.Set(pLVar13, ToggleNormalAction);
        pLVar13 = this.EDONIPOBKHC.onChange;
        EventDelegate.Set(pLVar13, ToggleGuildAction);
        pLVar13 = this.IONIFNLDMLH.onChange;
        EventDelegate.Set(pLVar13, ToggleWhisperAction);
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Chat/NoticeLabel");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.KHHIHBKEFNE = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Chat/Scroll View");
        pGVar2 = pTVar1.gameObject;
        this.PIOLMCOPCBI = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Chat/Scroll View/Table");
        this.FBJBNAIFHNG = pTVar1;
        pUVar6_2 = pTVar1.GetComponent<UITable>();
        this.JEMPPJFNIEM = pUVar6_2;
        pUVar6_2.onCustomSort = (OAOFHECPFFP, MMPNOKBLHED) =>
        {
            return int.Parse(MMPNOKBLHED.name) - int.Parse(MMPNOKBLHED.name);
        };
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Chat/Chat_Text_Bar/Whisper/Chat_Whispers");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_Community_ChatWhisper>();
        this.OBHIJLAEIKA = this_00;
        this_00.Init();
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Chat/Scroll View/Table_Item");
        pGVar2 = pTVar1.gameObject;
        this.FELACLMIEBO = pGVar2;
        pGVar2 = pGVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.JJMOAMBLDHO.Find("Camera");
        pGVar2 = pTVar1.gameObject;
        this.FKBHBALAEHK = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab1/Background/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pSVar11 = pTVar10.GetDescription("chat_default_001");
        pUVar8.text = pSVar11;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab1/Checkmark/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pSVar11 = pTVar10.GetDescription("chat_default_001");
        pUVar8.text = pSVar11;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab2/Background/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pSVar11 = pTVar10.GetDescription("chat_default_002");
        pUVar8.text = pSVar11;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab2/Checkmark/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pSVar11 = pTVar10.GetDescription("chat_default_002");
        pUVar8.text = pSVar11;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab3/Background/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pSVar11 = pTVar10.GetDescription("chat_default_003");
        pUVar8.text = pSVar11;
        pTVar1 = this.JJMOAMBLDHO.Find("BackGround/Group_Top/Menu_Tab/Btn_Tab3/CheckMark/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar10 = TableManager.Instance;
        pSVar11 = pTVar10.GetDescription("chat_default_003");
        pUVar8.text = pSVar11;
        return;
    }

    public void Start()
    {
        Vector3 value;
        bool bVar1;
        TableManager this_00;
        Transform this_01;
        Vector3 VStack_30;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("chat_auto_close_disable");
        if (bVar1)
        {
            this_01 = this.transform;
            VStack_30.z = 0;
            VStack_30.x = 3000;
            VStack_30.y = 0;
            value.z = VStack_30.z;
            value.x = VStack_30.x;
            value.y = VStack_30.y;
            this_01.localPosition = value;
        }
        return;
    }

    public void OnDisable()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Community_Info_Popup);
        return;
    }

    public void Update()
    {
        bool bVar1;
        bool bVar2;
        string pSVar3;
        ChatManager pCVar4;
        TableManager this_00;
        UILabel this_01;
        UIInput pUVar5;
        int iStack_38;
        int iStack_34;

        iStack_34 = 0;
        bVar2 = this.MFPLDPKCHKH;
        bVar1 = this.IsSystemEnable;
        if (((bVar2) != (false)) != (bVar1))
        {
            bVar2 = this.IsSystemEnable;
            this.MFPLDPKCHKH = bVar2;
            bVar2 = this.IsSystemEnable;
            if (!(bVar2))
            {
                bVar2 = this.IsSystemEnable;
                this.Lock(!bVar2);
                this.PAKJPIDJLMA.RemoveFocus();
                pUVar5 = this.PAKJPIDJLMA;
                pSVar3 = pUVar5.value;
                pUVar5.defaultText = pSVar3;
                this.GGIJIHMECNI = InputState.Reconnect;
            }
            this.NLNILNDMNAF.enabled = (this.MFPLDPKCHKH) != (false);
        }
        if ((this.GGIJIHMECNI) == (0))
        {
            bVar2 = this.PAKJPIDJLMA.isSelected;
            if ((bVar2) && ((this.EFDKPNGGBLA) == (false)))
            {
                this.GGIJIHMECNI = InputState.Waiting;
                this.PAKJPIDJLMA.value = String.Empty;
            }
        }
        if ((this.JOMEGBDMAAP) != (false))
        {
            bVar2 = this.DNGCBGOGNEL.isSelected;
            if (bVar2)
            {
                this.JOMEGBDMAAP = false;
                if ((this.DNGCBGOGNEL) != (null))
                {
                    this.DNGCBGOGNEL.value = String.Empty;
                    return;
                }
            }
            if ((this.JOMEGBDMAAP) != (false))
            {
                return;
            }
        }
        bVar2 = this.DNGCBGOGNEL.isSelected;
        if (!(bVar2))
        {
            this.JOMEGBDMAAP = true;
            pUVar5 = this.DNGCBGOGNEL;
            pCVar4 = ChatManager.Instance;
            iStack_34 = pCVar4.GetJoinedChannel();
            pSVar3 = Inlined.FUN_024e61d4(iStack_34);
            pUVar5.value = pSVar3;
            this_01 = this.OOCLAECPKJC;
            this_00 = TableManager.Instance;
            pSVar3 = this_00.GetDescription("chat_default_004");
            pCVar4 = ChatManager.Instance;
            iStack_38 = pCVar4.GetJoinedChannel();
            pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_38);
            this_01.text = pSVar3;
        }
        return;
    }

    public UI_Community_Chat()
    {
        List<ChatLabel> this_00;
        WaitForSeconds this_01;

        this_00 = new();
        this.EIJAOAPKOMM = this_00;
        this.GDMJKCPHADE = -(1);
        this_01 = new(1.0f);
        this.KDMFJOENAKA = this_01;
    }

    public void AddNoticeChat(string NNAHIDHNOAG)
    {
        this.KHHIHBKEFNE.text = NNAHIDHNOAG;
        return;
    }

    public bool IsActive()
    {
        bool bVar1;
        Transform x;
        UnityEngine.Object x_00;

        x = this.JJMOAMBLDHO;
        bVar1 = x != null;
        if (bVar1)
        {
            x_00 = this.JNBBENINIGL;
            bVar1 = x_00 != null;
            if (bVar1)
            {
                bVar1 = this.JNBBENINIGL.activeSelf;
                return bVar1;
            }
        }
        return false;
    }

    public void AddAlarmChat(string NNAHIDHNOAG)
    {
        ChatManager this_00;
        this.AddChatLabel(TCPDefine.CHAT_TYPE.ALARM, "", 0, GameDefine.ELEGEND_CHAR_TYPE.NONE, null, NNAHIDHNOAG, "", "", null, "", false, 0, false);
        this_00 = ChatManager.Instance;
        this_00.AddAlarmToHistory(NNAHIDHNOAG);
        return;
    }

    public void AddChatLabel(CHAT_TYPE OMFLOJFMKNO, string OGMGIPMNILF, long NCBKBOGDOJO, ELEGEND_CHAR_TYPE INNLCCEGGAC, Action PLMNBDPBEGC, string LEJDKFDJDGO, string BJAAKIHHOPI, string ABOHHAKECIB, Action ADLFAOMAKBJ, string GFMDPGBDECJ, bool KFKHBGHGGEE, int DKNNNMIKEEO, bool OAMAPIBMELE)
    {
        bool bVar1;
        int iVar2;
        GameObject pGVar3;
        Transform pTVar4;
        string value;
        UITable pUVar5;
        ChatLabel this_00;
        GameObject pUVar6;
        Vector3 value_00;
        int local_74;

        iVar2 = this.EIJAOAPKOMM.Count;
        if ((iVar2) < (50))
        {
            this_00 = null;
        }
        else
        {
            this_00 = this.EIJAOAPKOMM[(this.EAGHOLIFCKE) % (50)];
        }
        bVar1 = this_00 == null;
        if (bVar1)
        {
            pUVar6 = this.FELACLMIEBO;
            pUVar6 = Instantiate<GameObject>(pUVar6);
            this_00 = pUVar6.AddComponent<ChatLabel>();
            this.EIJAOAPKOMM.Add(this_00);
        }
        pGVar3 = this_00.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        pTVar4 = this_00.transform;
        pTVar4.parent = this.FBJBNAIFHNG;
        pTVar4 = this_00.transform;
        value_00 = Vector3.one;
        pTVar4.localScale = value_00;
        local_74 = this.EAGHOLIFCKE;
        value = UtilityClass.StrFormat("{0}", local_74);
        this_00.name = value;
        this_00.Set(OMFLOJFMKNO, OGMGIPMNILF, NCBKBOGDOJO, INNLCCEGGAC, PLMNBDPBEGC, LEJDKFDJDGO, BJAAKIHHOPI, ABOHHAKECIB, ADLFAOMAKBJ, GFMDPGBDECJ, KFKHBGHGGEE, DKNNNMIKEEO, OAMAPIBMELE, false);
        pUVar5 = this.JEMPPJFNIEM;
        this.EAGHOLIFCKE = (this.EAGHOLIFCKE) + (1);
        pUVar5.Reposition();
        pGVar3 = this.gameObject;
        bVar1 = pGVar3.activeSelf;
        if (bVar1)
        {
            this.StartCoroutine("RepositionChatTable");
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.StopAllCoroutines();
        this.Close();
        return;
    }

    public void JoinChannel(int HNIPGCBLNMK)
    {
        bool bVar1;
        string pSVar2;
        ChatManager pCVar3;
        TableManager pTVar4;
        UIInput pUVar7;
        UILabel this_00;
        int iStack_54;
        int iStack_48;
        int iStack_44;

        pUVar7 = this.PAKJPIDJLMA;
        pSVar2 = pUVar7.defaultText;
        pUVar7.value = pSVar2;
        this.PAKJPIDJLMA.RemoveFocus();
        this.EFDKPNGGBLA = false;
        this.DNGCBGOGNEL.RemoveFocus();
        pUVar7 = this.DNGCBGOGNEL;
        pCVar3 = ChatManager.Instance;
        iStack_44 = pCVar3.GetJoinedChannel();
        pSVar2 = Inlined.FUN_024e61d4(iStack_44);
        pUVar7.value = pSVar2;
        this_00 = this.OOCLAECPKJC;
        pTVar4 = TableManager.Instance;
        pSVar2 = pTVar4.GetDescription("chat_default_004");
        pCVar3 = ChatManager.Instance;
        iStack_48 = pCVar3.GetJoinedChannel();
        var pMVar6 = UtilityClass.StrFormat(pSVar2, iStack_48);
        this_00.text = pMVar6;
        bVar1 = this.IsSystemEnable;
        this.Lock(!bVar1);
        pTVar4 = TableManager.Instance;
        pSVar2 = pTVar4.GetDescription("chat_sys_001");
        pCVar3 = ChatManager.Instance;
        iStack_54 = pCVar3.GetJoinedChannel();
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_54);
        this.AddAlarmChat(pSVar2);
        return;
    }

    public void ParseMessege(HistoryStr PGHADIBGBJC)
    {
        ChatManager pAVar1;
        HistoryStr CStack_598;
        HistoryStr CStack_3d0;
        HistoryStr CStack_208;

        pAVar1 = ChatManager.Instance;
        if ((pAVar1.mChatTabType) == TCPDefine.CHAT_TYPE.GUILD)
        {
            CStack_208 = PGHADIBGBJC;
            this.AddGuildMessage(CStack_208);
        }
        else
        {
            pAVar1 = ChatManager.Instance;
            if (pAVar1.mChatTabType == TCPDefine.CHAT_TYPE.WHISPHER)
            {
                CStack_3d0 = PGHADIBGBJC;
                this.AddWhisperMessage(CStack_3d0);
            }
            else
            {
                CStack_598 = PGHADIBGBJC;
                this.AddMessage(CStack_598);
            }
        }
        return;
    }

    public void AddGuildMessage(HistoryStr PGHADIBGBJC)
    {
        ELEGEND_CHAR_TYPE INNLCCEGGAC;
        UserInfo this_00;
        bool uVar1;
        GameInfo pPVar2;
        ChatManager this_01;
        string NCBKBOGDOJO;
        Action PLMNBDPBEGC;
        CHAT_TYPE OMFLOJFMKNO;
        long NCBKBOGDOJO_00;
        string OGMGIPMNILF;
        bool OAMAPIBMELE;
        GuildUserObj GStack_d8;

        OMFLOJFMKNO = PGHADIBGBJC.type;
        if ((OMFLOJFMKNO) < CHAT_TYPE.NOTICE_WHISPER)
        {
            if (OMFLOJFMKNO > CHAT_TYPE.GUILD_ALARM_SUBMASTER)
            {
                if ((OMFLOJFMKNO) != (CHAT_TYPE.NOTICE_GUILD))
                {
                    return;
                }
                pPVar2 = GameInfo.Instance;
                if ((pPVar2) != (null))
                {
                    this.AddNoticeChat(pPVar2.mGMSChatFixObj.mMessage);
                    return;
                }
            }
        }
        else if (OMFLOJFMKNO != CHAT_TYPE.ALARM)
        {
            if (OMFLOJFMKNO == CHAT_TYPE.ACQUIRE || OMFLOJFMKNO == CHAT_TYPE.ACQUIRE_GUILD)
            {
                if ((PGHADIBGBJC.guildUID) < (1))
                {
                    return;
                }
                this_00 = UserInfo.Instance;
                GStack_d8 = this_00.mGuildUserInfo;
                uVar1 = Inlined.FUN_024e6cac(PGHADIBGBJC.guildUID, GStack_d8.mGuildUID);
                if (!uVar1)
                {
                    return;
                }
                OMFLOJFMKNO = PGHADIBGBJC.type;
                OAMAPIBMELE = true;
                NCBKBOGDOJO_00 = PGHADIBGBJC.userID;
                OGMGIPMNILF = PGHADIBGBJC.nickname;
                INNLCCEGGAC = PGHADIBGBJC.legendType;
                this_01 = ChatManager.Instance;
                NCBKBOGDOJO = Inlined.FUN_024e6cc8(PGHADIBGBJC.userID);
                if ((this_01) != (null))
                {
                    PLMNBDPBEGC = this_01.SetNameAction(NCBKBOGDOJO);
                    this.AddChatLabel(OMFLOJFMKNO, OGMGIPMNILF, NCBKBOGDOJO_00, INNLCCEGGAC, PLMNBDPBEGC, PGHADIBGBJC.label1, PGHADIBGBJC.label2, PGHADIBGBJC.itemName, PGHADIBGBJC.objectAction, PGHADIBGBJC.charName, (PGHADIBGBJC.isObjectAwaken) != (false), PGHADIBGBJC.objectGrade, OAMAPIBMELE);
                    return;
                }
                return;
            }
            if (OMFLOJFMKNO > CHAT_TYPE.GUILD_BATTLE_GUARDIAN_END || OMFLOJFMKNO < CHAT_TYPE.GUILD_BATTLE_DAY_START)
            {
                return;
            }
        }
        OAMAPIBMELE = false;
        NCBKBOGDOJO_00 = PGHADIBGBJC.userID;
        OGMGIPMNILF = PGHADIBGBJC.nickname;
        INNLCCEGGAC = PGHADIBGBJC.legendType;
        this_01 = ChatManager.Instance;
        NCBKBOGDOJO = Inlined.FUN_024e6cc8(PGHADIBGBJC.userID);
        if ((this_01) != (null))
        {
            PLMNBDPBEGC = this_01.SetNameAction(NCBKBOGDOJO);
            this.AddChatLabel(OMFLOJFMKNO, OGMGIPMNILF, NCBKBOGDOJO_00, INNLCCEGGAC, PLMNBDPBEGC, PGHADIBGBJC.label1, PGHADIBGBJC.label2, PGHADIBGBJC.itemName, PGHADIBGBJC.objectAction, PGHADIBGBJC.charName, (PGHADIBGBJC.isObjectAwaken) != (false), PGHADIBGBJC.objectGrade, OAMAPIBMELE);
            return;
        }
        return;
    }

    public void AddMessage(HistoryStr PGHADIBGBJC)
    {
        CHAT_TYPE uVar1;
        CHAT_TYPE OMFLOJFMKNO;
        ELEGEND_CHAR_TYPE INNLCCEGGAC;
        bool OAMAPIBMELE;
        GameInfo pPVar2;
        UserInfo pUVar3;
        ChatManager this_00;
        string NCBKBOGDOJO;
        Action PLMNBDPBEGC;
        string OGMGIPMNILF;
        long NCBKBOGDOJO_00;
        GuildUserObj GStack_d8;

        uVar1 = PGHADIBGBJC.type;
        if (uVar1 == CHAT_TYPE.NOTICE_NORMAL || uVar1 == CHAT_TYPE.NOTICE_GUILD || uVar1 == CHAT_TYPE.NOTICE_WHISPER)
        {
            pPVar2 = GameInfo.Instance;
            this.AddNoticeChat(pPVar2.mGMSChatFixObj.mMessage);
            return;
        }
        if (uVar1 == CHAT_TYPE.ACQUIRE || uVar1 == CHAT_TYPE.ACQUIRE_GUILD)
        {
            pUVar3 = UserInfo.Instance;
            GStack_d8 = pUVar3.mGuildUserInfo;
            if ((0) < (GStack_d8.mGuildUID))
            {
                pUVar3 = UserInfo.Instance;
                GStack_d8 = pUVar3.mGuildUserInfo;
                OAMAPIBMELE = (GStack_d8.mGuildUID) == (PGHADIBGBJC.guildUID);
                OMFLOJFMKNO = PGHADIBGBJC.type;
                OGMGIPMNILF = PGHADIBGBJC.nickname;
                NCBKBOGDOJO_00 = PGHADIBGBJC.userID;
                INNLCCEGGAC = PGHADIBGBJC.legendType;
                this_00 = ChatManager.Instance;
                NCBKBOGDOJO = Inlined.FUN_024e6cc8(PGHADIBGBJC.userID);
                PLMNBDPBEGC = this_00.SetNameAction(NCBKBOGDOJO);
                this.AddChatLabel(OMFLOJFMKNO, OGMGIPMNILF, NCBKBOGDOJO_00, INNLCCEGGAC, PLMNBDPBEGC, PGHADIBGBJC.label1, PGHADIBGBJC.label2, PGHADIBGBJC.itemName, PGHADIBGBJC.objectAction, PGHADIBGBJC.charName, (PGHADIBGBJC.isObjectAwaken) != (false), PGHADIBGBJC.objectGrade, OAMAPIBMELE);
                return;
            }
        }
        OAMAPIBMELE = false;
        OMFLOJFMKNO = PGHADIBGBJC.type;
        OGMGIPMNILF = PGHADIBGBJC.nickname;
        NCBKBOGDOJO_00 = PGHADIBGBJC.userID;
        INNLCCEGGAC = PGHADIBGBJC.legendType;
        this_00 = ChatManager.Instance;
        NCBKBOGDOJO = Inlined.FUN_024e6cc8(PGHADIBGBJC.userID);
        PLMNBDPBEGC = this_00.SetNameAction(NCBKBOGDOJO);
        this.AddChatLabel(OMFLOJFMKNO, OGMGIPMNILF, NCBKBOGDOJO_00, INNLCCEGGAC, PLMNBDPBEGC, PGHADIBGBJC.label1, PGHADIBGBJC.label2, PGHADIBGBJC.itemName, PGHADIBGBJC.objectAction, PGHADIBGBJC.charName, (PGHADIBGBJC.isObjectAwaken) != (false), PGHADIBGBJC.objectGrade, OAMAPIBMELE);
        return;
    }

    public void AddWhisperMessage(HistoryStr PGHADIBGBJC)
    {
        CHAT_TYPE OMFLOJFMKNO;
        ELEGEND_CHAR_TYPE INNLCCEGGAC;
        ChatManager pCVar1;
        string NCBKBOGDOJO;
        Action PLMNBDPBEGC;
        GameInfo pPVar2;
        long NCBKBOGDOJO_00;
        string OGMGIPMNILF;

        if ((PGHADIBGBJC.type) == CHAT_TYPE.NOTICE_WHISPER)
        {
            pPVar2 = GameInfo.Instance;
            this.AddNoticeChat(pPVar2.mGMSChatFixObj.mMessage);
            return;
        }
        if ((PGHADIBGBJC.type) == CHAT_TYPE.WHISPHER)
        {
            if (((this.GDMJKCPHADE) == (PGHADIBGBJC.userID)) || ((this.GDMJKCPHADE) == (PGHADIBGBJC.whisperID)))
            {
                pCVar1 = ChatManager.Instance;
                pCVar1.ReadWhisper(this.GDMJKCPHADE);
                OMFLOJFMKNO = PGHADIBGBJC.type;
                OGMGIPMNILF = PGHADIBGBJC.nickname;
                NCBKBOGDOJO_00 = PGHADIBGBJC.userID;
                INNLCCEGGAC = PGHADIBGBJC.legendType;
                pCVar1 = ChatManager.Instance;
                NCBKBOGDOJO = Inlined.FUN_024e6cc8(PGHADIBGBJC.userID);
                PLMNBDPBEGC = pCVar1.SetNameAction(NCBKBOGDOJO);
                this.AddChatLabel(OMFLOJFMKNO, OGMGIPMNILF, NCBKBOGDOJO_00, INNLCCEGGAC, PLMNBDPBEGC, PGHADIBGBJC.label1, PGHADIBGBJC.label2, PGHADIBGBJC.itemName, PGHADIBGBJC.objectAction, PGHADIBGBJC.charName, (PGHADIBGBJC.isObjectAwaken) != (false), PGHADIBGBJC.objectGrade, false);
            }
        }
        return;
    }

    public void Init()
    {
        UserInfo this_00;
        ChatManager pCVar2;
        string pSVar3;
        TableManager this_01;
        GameObject pGVar4;
        ChatManager pAVar5;
        SubscribeWhisperBadge this_02;
        UIInput this_03;
        UILabel this_04;

        this_00 = UserInfo.Instance;
        var local_b8 = this_00.mGuildUserInfo;
        if ((local_b8.mGuildUID) < (1))
        {
            pCVar2 = ChatManager.Instance;
            pCVar2.LeaveGuildChatChannel();
        }
        else
        {
            pCVar2 = ChatManager.Instance;
            pCVar2.EnterGuildChatChannel();
        }
        this.InputDefaultTextDescriptionSetting();
        this.PAKJPIDJLMA.enabled = true;
        this.PAKJPIDJLMA.RemoveFocus();
        this.SetDefaultInputText();
        this.KGPKAEGACJD.enabled = true;
        this.DNGCBGOGNEL.RemoveFocus();
        this_03 = this.DNGCBGOGNEL;
        pCVar2 = ChatManager.Instance;
        var local_34 = pCVar2.GetJoinedChannel();
        pSVar3 = Inlined.FUN_024e61d4(local_34);
        this_03.value = pSVar3;
        this_04 = this.OOCLAECPKJC;
        this_01 = TableManager.Instance;
        pSVar3 = this_01.GetDescription("chat_default_004");
        pCVar2 = ChatManager.Instance;
        var local_b8_00 = pCVar2.GetJoinedChannel();
        pSVar3 = UtilityClass.StrFormat(pSVar3, local_b8_00);
        this_04.text = pSVar3;
        pGVar4 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        UtilityClass.SetActiveSafe(this.PIOLMCOPCBI, false);
        pAVar5 = ChatManager.Instance;
        if (pAVar5.mChatTabType == CHAT_TYPE.GUILD)
        {
            this.EDONIPOBKHC.Set(true, true);
            this.ToggleGuildAction();
        }
        else
        {
            this.PNJMPHLMDFF.Set(true, true);
            this.ToggleNormalAction();
            this.ChangeChatInputSize(false);
        }
        this.SetCamera(true);
        pGVar4 = this.OFINGHOBNLH;
        this_02 = new(pGVar4);
        this.mWhisper = this_02;
        return;
    }

    public void Lock(bool FBLHDFJALGJ)
    {
        this.PAKJPIDJLMA.enabled = !(FBLHDFJALGJ);
        this.DNGCBGOGNEL.enabled = !(FBLHDFJALGJ);
        return;
    }

    public void ChangeChatInputSize(bool NBJCMABECBM)
    {
        int iVar1;
        AnchorPoint pUVar2;
        pUVar2 = this.LCJJPAHGLBG.leftAnchor;
        iVar1 = 200;
        if (!(NBJCMABECBM))
        {
            iVar1 = 0xf;
        }
        pUVar2.absolute = iVar1;
        this.LCJJPAHGLBG.ResetAnchors();
        return;
    }

    public void SetDefaultInputText()
    {
        bool bVar1;
        ChatManager pAVar2;
        TableManager pTVar3;
        string pSVar4;
        UIInput this_00;

        pAVar2 = ChatManager.Instance;
        if (((pAVar2.mChatTabType) == CHAT_TYPE.WHISPHER) && ((this.MOGOIDONBIH) != (false)))
        {
            this_00 = this.PAKJPIDJLMA;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("dm_select_002");
        }
        else
        {
            pSVar4 = this.PAKJPIDJLMA.defaultText;
            pTVar3 = TableManager.Instance;
            var method_00 = pTVar3.GetDescription("chat_default_005");
            bVar1 = pSVar4.Equals(method_00);
            if (!(bVar1))
            {
                this.InputDefaultTextDescriptionSetting();
            }
            this_00 = this.PAKJPIDJLMA;
            pSVar4 = this_00.defaultText;
        }
        this_00.value = pSVar4;
        return;
    }

    public IEnumerator ChatInputCoolTime()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        WaitForSeconds pWVar2;
        UI_Community_Chat this_00;
        this_00 = this;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00.PAKJPIDJLMA.enabled = true;
                this_00.PAKJPIDJLMA.RemoveFocus();
                bVar1 = false;
                this_00.EFDKPNGGBLA = false;
                this_00.GGIJIHMECNI = 0;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00.SetDefaultInputText();
                this_00.PAKJPIDJLMA.enabled = false;
                pWVar2 = this_00.KDMFJOENAKA;
                bVar1 = true;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar2;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator RepositionChatTable()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        WaitForFixedUpdate this_00;
        int iVar3;
        UITable pUVar4;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            bVar2 = false;
            if ((iVar1) == (2))
            {
                iVar3 = -(1);
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    pUVar4 = this.JEMPPJFNIEM;
                    pUVar4.Reposition();
                    this_00 = null;
                    iVar3 = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    this_00 = new();
                    iVar3 = 1;
                }
                bVar2 = true;
                HNDLHAEMIJF = this_00;
            }
            DKPPOLODFOJ = iVar3;
            if (bVar2)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public void ClearChat()
    {
        bool bVar1;
        int iVar2;
        ChatLabel pDVar3;
        GameObject x;
        GameObject BGPFPBHEKJL;
        int index;

        index = 0;
        do
        {
            iVar2 = this.EIJAOAPKOMM.Count;
            if ((iVar2) <= (index))
            {
                this.EAGHOLIFCKE = 0;
                return;
            }
            pDVar3 = this.EIJAOAPKOMM[index];
            bVar1 = pDVar3 != null;
            if (bVar1)
            {
                pDVar3 = this.EIJAOAPKOMM[index];
                x = pDVar3.gameObject;
                bVar1 = x != null;
                if (bVar1)
                {
                    pDVar3 = this.EIJAOAPKOMM[index];
                    BGPFPBHEKJL = pDVar3.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public String MakeChatMessage(string ANHFBLBMMPK, CHAT_TYPE MIKGDGFOFFE)
    {
        Dictionary<string, object> this_00;
        UserInfo pUVar2;
        string pSVar3;
        long iStack_388;
        UserInfoObj GStack_380;
        UserInfoObj GStack_2b8;
        ELANGUAGE_TYPE GStack_1ec;
        UserInfoObj GStack_1e8;
        CHAT_TYPE TStack_11c;
        UserInfoObj GStack_118;

        this_00 = new();
        TStack_11c = MIKGDGFOFFE;
        this_00["chat_type"] = (int)TStack_11c;
        this_00["message"] = ANHFBLBMMPK;
        pUVar2 = UserInfo.Instance;
        GStack_1e8 = pUVar2.UserInfoObj;
        GStack_118 = GStack_1e8;
        GStack_1ec = GStack_118.GetLanguage();
        this_00["lang_code"] = (int)GStack_1ec;
        pUVar2 = UserInfo.Instance;
        GStack_2b8 = pUVar2.UserInfoObj;
        this_00["nickname"] = GStack_2b8.mGameNickName;
        pUVar2 = UserInfo.Instance;
        GStack_380 = pUVar2.UserInfoObj;
        iStack_388 = GStack_380.mUserId;
        this_00["userId"] = iStack_388;
        if ((MIKGDGFOFFE) == (CHAT_TYPE.WHISPHER))
        {
            this_00["whisper_id"] = this.GDMJKCPHADE;
        }
        pSVar3 = Json.Serialize(this_00);
        return pSVar3;
    }

    public void SetHistory()
    {
        bool bVar1;
        int iVar2;
        ChatManager pCVar3;
        List<HistoryStr> this_00;
        GameObject pGVar4;
        UITable pUVar5;
        int index;
        HistoryStr CStack_3d0;
        HistoryStr CStack_208;

        bVar1 = this.IsSystemEnable;
        if (!(bVar1))
        {
            this.Lock(true);
            pGVar4 = this.PIOLMCOPCBI;
            UtilityClass.SetActiveSafe(pGVar4, true);
            pCVar3 = ChatManager.Instance;
            if ((pCVar3) != (null))
            {
                pCVar3.MakeDisconnectAlarm();
                pCVar3 = ChatManager.Instance;
                if ((pCVar3) != (null))
                {
                    pCVar3.ReConnect(true);
                    return;
                }
            }
        }
        pCVar3 = ChatManager.Instance;
        this_00 = pCVar3.GetHistoryList();
        if ((this_00) != (null))
        {
            iVar2 = this_00.Count;
            if ((iVar2) < (0x33))
            {
                index = 0;
            }
            else
            {
                iVar2 = this_00.Count;
                index = (iVar2) + (-(50));
            }
            iVar2 = this_00.Count;
            if ((index) < (iVar2))
            {
                do
                {
                    CStack_208 = this_00[index];
                    CStack_3d0 = CStack_208;
                    this.ParseMessege(CStack_3d0);
                    index = (index) + (1);
                    iVar2 = this_00.Count;
                } while ((index) < (iVar2));
            }
            pGVar4 = this.PIOLMCOPCBI;
            UtilityClass.SetActiveSafe(pGVar4, true);
            pUVar5 = this.JEMPPJFNIEM;
            pUVar5.Reposition();
        }
        this.SetDefaultInputText();
        return;
    }

    public void SetWhisperNoUser(bool NIFOIEHBMKD)
    {
        this.MOGOIDONBIH = NIFOIEHBMKD;
        return;
    }

    public void SetWhisperScroll()
    {
        bool bVar1;
        GameInfo pPVar2;
        TableManager this_00;
        string LEJDKFDJDGO;
        UI_Community_ChatWhisper x;

        x = this.OBHIJLAEIKA;
        bVar1 = x != null;
        if (bVar1)
        {
            this.GDMJKCPHADE = this.OBHIJLAEIKA.mSelectedUserId;
            this.ClearChat();
            this.SetHistory();
            pPVar2 = GameInfo.Instance;
            this.AddNoticeChat(pPVar2.mGMSChatFixObj.mMessage);
            this_00 = TableManager.Instance;
            LEJDKFDJDGO = this_00.GetDescription("dm_select_001");
            this.AddChatLabel(CHAT_TYPE.ALARM, string.Empty, 0, GameDefine.ELEGEND_CHAR_TYPE.NONE, null, LEJDKFDJDGO, string.Empty, string.Empty, null, string.Empty, false, 0, false);
        }
        return;
    }
}