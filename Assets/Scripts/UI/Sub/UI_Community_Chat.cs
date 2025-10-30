using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Community_Chat : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private GameObject JNBBENINIGL;
    private GameObject JLHBNFGDCHC;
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
    }

    public void OnSubmitChat()
    {
        throw new NotImplementedException();
    }

    public void CheckAbleChat()
    {
        throw new NotImplementedException();
    }

    public void OnSubmitChannel()
    {
        throw new NotImplementedException();
    }

    public void ClickBack()
    {
        throw new NotImplementedException();
    }

    public void ToggleNormalAction()
    {
        throw new NotImplementedException();
    }

    public void ToggleGuildAction()
    {
        throw new NotImplementedException();
    }

    public void ToggleWhisperAction()
    {
        throw new NotImplementedException();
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

    private void Update()
    {
        throw new NotImplementedException();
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

    private void AddChatLabel(TCPDefine.CHAT_TYPE OMFLOJFMKNO, string OGMGIPMNILF, long NCBKBOGDOJO, GameDefine.ELEGEND_CHAR_TYPE INNLCCEGGAC, Action PLMNBDPBEGC = null, string LEJDKFDJDGO = "", string BJAAKIHHOPI = "", string ABOHHAKECIB = "", Action ADLFAOMAKBJ = null, string GFMDPGBDECJ = "", bool KFKHBGHGGEE = false, int DKNNNMIKEEO = 0, bool OAMAPIBMELE = false)
    {
        throw new NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.StopAllCoroutines();
        this.Close();
        return;
    }

}