using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Settings_Language_Popup : BaseSubUI
{
    private UI_UPGridReuse KNLGJKILICE;
    private UIButton FNDJPIJPDOK;
    private GameDefine.ELANGUAGE_TYPE HLDFIALCJOA;
    private GameDefine.ELANGUAGE_TYPE JPGNGAGAOMI;
    private UIFont DBOLGIAFIBD;
    private UIFont AAFAGLHHFCM;
    private UIFont LGBKACKDFBO;
    private UIFont MBPMDBFEGOB;

    public class Slot : MonoBehaviour
    {
        private const int LIJMDDGCCJF = 200;
        private UILabel PLDKKHCGNEL;
        private UIButton AFLAPIBNIEB;
        private Action ACKOLGIHEEJ;
        private GameObject DKEGPOFOJKK;

        public void Init(int IDMNGAEOCBB, UIFont JDOFMMIJBJM, Action FMJKKOJHPCO)
        {
            bool bVar1;
            StringBuilder this_00;
            TableManager pTVar2;
            string pSVar3;
            Font LNENGBAHBKI;
            int piVar4;
            UILabel pUVar5;
            int iStack_48;
            int iStack_44;

            this.ACKOLGIHEEJ = FMJKKOJHPCO;
            this_00 = new();
            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("RussianLanguageHide");
            if (bVar1)
            {
                if ((6) < (IDMNGAEOCBB))
                {
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                }
                iStack_44 = (IDMNGAEOCBB) + (200);
                piVar4 = iStack_44;
            }
            else
            {
                iStack_48 = (IDMNGAEOCBB) + (200);
                piVar4 = iStack_48;
            }
            this_00.AppendFormat("game_option_{0}", piVar4);
            pUVar5 = this.PLDKKHCGNEL;
            pTVar2 = TableManager.Instance;
            pSVar3 = this_00.ToString();
            pSVar3 = pTVar2.GetDescription(pSVar3);
            pUVar5.text = pSVar3;
            pUVar5 = this.PLDKKHCGNEL;
            LNENGBAHBKI = JDOFMMIJBJM.dynamicFont;
            pUVar5.trueTypeFont = LNENGBAHBKI;
            return;
        }

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            UIButton pUVar3;
            GameObject pGVar4;
            List<EventDelegate> GKMEFHBPPKM;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Label");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.PLDKKHCGNEL = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Toggle_Btn");
            pUVar3 = pTVar1.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar3;
            GKMEFHBPPKM = pUVar3.onClick;
            EventDelegate.Set(GKMEFHBPPKM, this.ClickToggle);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Toggle_Btn/Checkmark");
            pGVar4 = pTVar1.gameObject;
            this.DKEGPOFOJKK = pGVar4;
            return;
        }

        public void ClickToggle()
        {
            this.ACKOLGIHEEJ.Invoke();
            return;
        }

        public void SetCheck(bool LNENGBAHBKI)
        {
            this.DKEGPOFOJKK.SetActive(LNENGBAHBKI);
            return;
        }
    }

    public override void Awake()
    {
        ELANGUAGE_TYPE iVar1;
        UIManager pUVar2;
        UIManager pAVar3;
        UIFont pUVar4;
        GameInfo this_00;
        string pSVar5;
        Transform pTVar9;
        UILabel pUVar10;
        TableManager pTVar11;
        UI_UPGridReuse pUVar12;
        UIButton pUVar13;
        List<EventDelegate> pLVar16;

        base.Awake();
        pUVar2 = UIManager.Instance;
        pAVar3 = UIManager.Instance;
        pUVar4 = pUVar2.GetFont(pAVar3.mFontName_default_medium);
        this.DBOLGIAFIBD = pUVar4;
        pUVar2 = UIManager.Instance;
        pAVar3 = UIManager.Instance;
        pUVar4 = pUVar2.GetFont(pAVar3.mFontName_japan_bold);
        this.AAFAGLHHFCM = pUVar4;
        pUVar2 = UIManager.Instance;
        pAVar3 = UIManager.Instance;
        pUVar4 = pUVar2.GetFont(pAVar3.mFontName_thai_medium);
        this.LGBKACKDFBO = pUVar4;
        pUVar2 = UIManager.Instance;
        pAVar3 = UIManager.Instance;
        pUVar4 = pUVar2.GetFont(pAVar3.mFontName_thai_medium);
        this.MBPMDBFEGOB = pUVar4;
        this_00 = GameInfo.Instance;
        pSVar5 = this_00.CurrentLanguage;
        var pOVar6 = Enum.Parse(typeof(ELANGUAGE_TYPE), pSVar5);
        iVar1 = (ELANGUAGE_TYPE)pOVar6;
        this.HLDFIALCJOA = iVar1;
        this.JPGNGAGAOMI = iVar1;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Title/Label_Title");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar5 = pTVar11.GetDescription("game_option_032");
        pUVar10.text = pSVar5;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("List/Scroll_View/Grid");
        pUVar12 = pTVar9.GetComponent<UI_UPGridReuse>();
        this.KNLGJKILICE = pUVar12;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Btn_Reset");
        pUVar13 = pTVar9.GetComponent<UIButton>();
        this.FNDJPIJPDOK = pUVar13;
        pLVar16 = pUVar13.onClick;
        EventDelegate.Add(pLVar16, () =>
        {
            UIManager this_00;
            CommonMessageBox this_01;
            TableManager this_02;
            string NIALLLEJJJA;
            string AACDGMKJPIM;

            if ((this.HLDFIALCJOA) == (this.JPGNGAGAOMI))
            {
                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Language_Popup);
                return;
            }
            this_01 = CommonMessageBox.Instance;
            this_02 = TableManager.Instance;
            NIALLLEJJJA = this_02.GetDescription("game_option_049");
            AACDGMKJPIM = String.Empty;
            this_01.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action HAIGDEJKPGC) =>
            {
                GameInfo this_00;
                string LNENGBAHBKI;
                ChatManager this_01;
                UPSceneManager this_02;

                if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                {
                    return;
                }
                this_00 = GameInfo.Instance;
                LNENGBAHBKI = this.JPGNGAGAOMI.ToString();
                this_00.CurrentLanguage = LNENGBAHBKI;
                this_01 = ChatManager.Instance;
                this_01.ChatDisconnect();
                this_02 = UPSceneManager.Instance;
                this_02.GameStart(true);
                return;
            });
            return;
        });
        pTVar9 = this.FNDJPIJPDOK.transform;
        pTVar9 = pTVar9.Find("Label");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar5 = pTVar11.GetDescription("guardianmanage_0112");
        pUVar10.text = pSVar5;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Btn_Cancel");
        var pUVar12_00 = pTVar9.GetComponent<UIButton>();
        pLVar16 = pUVar12_00.onClick;
        EventDelegate.Add(pLVar16, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Language_Popup);
            return;
        });
        pTVar9 = pUVar12_00.transform;
        pTVar9 = pTVar9.Find("Label");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar5 = pTVar11.GetDescription("common0008");
        pUVar10.text = pSVar5;
        return;
    }

    public void Start()
    {
        bool bVar1;
        TableManager this_01;
        int NFCBLLCLGHM;
        UI_UPGridReuse this_02;

        this_02 = this.KNLGJKILICE;
        this_02.InitSlots<Slot>(this.InitSlot);
        this_01 = TableManager.Instance;
        bVar1 = this_01.IsBlockedFunctionControl("RussianLanguageHide");
        if ((this.KNLGJKILICE) != (null))
        {
            if (bVar1)
            {
                NFCBLLCLGHM = 10;
            }
            else
            {
                NFCBLLCLGHM = 0xb;
            }
            this.KNLGJKILICE.UpdateSlotDatas(NFCBLLCLGHM);
            return;
        }
    }

    public void InitSlot(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        Slot pUVar5;
        TableManager this_00;
        UIFont ppUVar7;
        Slot pUVar8;
        UIFont JDOFMMIJBJM;

        var index = IDMNGAEOCBB;
        pUVar5 = KPABBBGBLAP.GetComponent<Slot>();
        var slot = pUVar5;
        this_00 = TableManager.Instance;
        bVar3 = this_00.IsBlockedFunctionControl("RussianLanguageHide");
        if (bVar3)
        {
            iVar1 = index;
            var nLanguageIndex = iVar1;
            if ((6) < (iVar1))
            {
                nLanguageIndex = (iVar1) + (1);
            }
            pUVar8 = slot;
            iVar2 = index;
            switch (nLanguageIndex)
            {
                case 2:
                    ppUVar7 = this.AAFAGLHHFCM;
                    break;
                default:
                    ppUVar7 = this.DBOLGIAFIBD;
                    break;
                case 5:
                case 8:
                case 9:
                    ppUVar7 = this.LGBKACKDFBO;
                    break;
                case 10:
                    ppUVar7 = this.MBPMDBFEGOB;
                    break;
            }
            JDOFMMIJBJM = ppUVar7;
            pUVar8.Init(iVar2, JDOFMMIJBJM, () =>
            {
                this.SeleteLanguage(slot, (ELANGUAGE_TYPE)nLanguageIndex);
                return;
            });
            pUVar8 = slot;
            bVar3 = ((int)this.JPGNGAGAOMI) == nLanguageIndex;
        }
        else
        {
            iVar2 = index;
            pUVar8 = slot;
            switch (iVar2)
            {
                case 2:
                    ppUVar7 = this.AAFAGLHHFCM;
                    break;
                default:
                    ppUVar7 = this.DBOLGIAFIBD;
                    break;
                case 5:
                case 8:
                case 9:
                    ppUVar7 = this.LGBKACKDFBO;
                    break;
                case 10:
                    ppUVar7 = this.MBPMDBFEGOB;
                    break;
            }
            JDOFMMIJBJM = ppUVar7;
            pUVar8.Init(iVar2, JDOFMMIJBJM, () =>
            {
                this.SeleteLanguage(slot, (ELANGUAGE_TYPE)index);
                return;
            });
            pUVar8 = slot;
            bVar3 = ((int)this.JPGNGAGAOMI) == (index);
        }
        pUVar8.SetCheck(bVar3);
        return;
    }

    public void SeleteLanguage(Slot OMAAIPIHBPC, ELANGUAGE_TYPE NDGIJLACEIO)
    {
        Slot this_00;
        GameObject[] pGVar2;
        int uVar3;

        this.JPGNGAGAOMI = NDGIJLACEIO;
        uVar3 = 0;
        while (true)
        {
            pGVar2 = this.KNLGJKILICE.Slots;
            if ((pGVar2.Length) <= (uVar3))
            {
                OMAAIPIHBPC.SetCheck(true);
                return;
            }
            pGVar2 = this.KNLGJKILICE.Slots;
            if ((pGVar2) == (null))
            {
                break;
            }
            this_00 = pGVar2[uVar3].GetComponent<Slot>();
            this_00.SetCheck(false);
            uVar3 = (uVar3) + (1);
        }
    }
}