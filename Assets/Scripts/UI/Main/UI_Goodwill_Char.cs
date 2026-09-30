using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

public class UI_Goodwill_Char : BaseMainUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.CharacterObj[] FKMGCHPHCGI;
    private GameDefine.CharacterObj FNFGNLGLPEC;
    private Dictionary<eTAB, UIToggle> IAEDJENNPEH;
    private UI_Char_3DChar LDJEMDGLINO;
    private GameObject NELPNOHAGDB;

    public enum eTAB
    {
        INFO = 0,
        GROW = 1,
        EQUIP = 2,
        MAX = 3
    }

    public override void Awake()
    {
        GameDefine.ESORT_ORDER HJPNBNKHEJO;
        GameDefine.ESORT_DIRECTION NJCBOPDJKFA;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIButton pUVar6;
        UserInfo this_00;
        UserInfo pUVar8;
        CharacterObj[] pGVar9;
        GameObject pGVar10;
        UI_CommonSort_Character this_02;
        Dictionary<eTAB, UIToggle> pDVar11;
        UIManager this_04;
        UI_ChatBar this_05;
        UI_Char_3DChar this_06;
        UIToggle this_07;
        SubscribeWhisperBadge this_08;
        List<EventDelegate> pLVar14;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Scroll View/Grid/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Top/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0018");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Label_title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0018");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Top/Btn_Back");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar14 = pUVar6.onClick;
        EventDelegate.Set(pLVar14, this.ClickBack);
        this_00 = UserInfo.Instance;
        pUVar8 = UserInfo.Instance;
        HJPNBNKHEJO = pUVar8.LoadSortOrder(ECHARACTER_MATERIAL_TYPE.NONE);
        pUVar8 = UserInfo.Instance;
        NJCBOPDJKFA = pUVar8.LoadSortDirection(ECHARACTER_MATERIAL_TYPE.NONE);
        pGVar9 = this_00.GetSortedChars(HJPNBNKHEJO, NJCBOPDJKFA, true, false, null, ELEGEND_CHAR_TYPE.NORMAL);
        this.FKMGCHPHCGI = pGVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Scroll View/Grid");
        var pUVar6_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar6_00;
        pUVar6_00.InitSlots<UI_CharSlot>(this.InitSlot);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Button_Sort@Old01");
        pGVar10 = pTVar2.gameObject;
        pGVar10.SetActive(false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Button_Sort");
        pGVar10 = pTVar2.gameObject;
        this_02 = pGVar10.AddComponent<UI_CommonSort_Character>();
        this_02.Init(this.RefreshChars, ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
        pGVar10 = this_02.gameObject;
        pGVar10.SetActive(true);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Label_title/Count");
        pGVar10 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar10, false);
        pDVar11 = this.InitTabs();
        this.IAEDJENNPEH = pDVar11;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_chat");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar14 = pUVar6.onClick;
        EventDelegate.Set(pLVar14, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        this_04 = UIManager.Instance;
        this_05 = this_04.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar2 = pUVar6.transform;
        this_05.Init(pTVar2);
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.Find("Background/Badge");
        pGVar10 = pTVar2.gameObject;
        this.NELPNOHAGDB = pGVar10;
        UtilityClass.SetActiveSafe(pGVar10, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("3DChar");
        pGVar10 = pTVar2.gameObject;
        this_06 = pGVar10.AddComponent<UI_Char_3DChar>();
        this.LDJEMDGLINO = this_06;
        this_06.Init();
        if ((this.FKMGCHPHCGI) != (null))
        {
            if (0 < (this.FKMGCHPHCGI.Length))
            {
                pGVar9 = this.FKMGCHPHCGI;
                this.SetSelectedChar(pGVar9[0], true);
                this_07 = this.IAEDJENNPEH[0];
                this_07.value = true;
            }
            pGVar10 = this.NELPNOHAGDB;
            this_08 = new(pGVar10);
            this.mIWhisper = this_08;
            return;
        }
    }

    public void ClickBack()
    {
        UIManager this_00;
        UserInfo pUVar2;
        IWhisperBadge pIVar7;

        pIVar7 = this.mIWhisper;
        if ((pIVar7) != (null))
        {
            pIVar7.Unsubscribe();
            this.mIWhisper = null;
        }
        this_00 = UIManager.Instance;
        this_00.GoPrevMainUI();
        pUVar2 = UserInfo.Instance;
        pUVar2.ClearAllNewChar();
        pUVar2 = UserInfo.Instance;
        pUVar2.ClearAllNewEquip();
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        UI_CharSlot this_00;
        bool uVar5;
        bool POCNBNHDDBG;
        CharacterObj[] pGVar7;
        CharacterObj GStack_1c0;
        CharacterObj GStack_100;

        this_00 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        pGVar7 = this.FKMGCHPHCGI;
        GStack_100 = pGVar7[FGNBLEPEEJI];
        GStack_1c0 = GStack_100;
        this_00.SetData(GStack_1c0, this.ClickChar, null);
        this_00.SetPlus(false);
        pGVar1 = this.FNFGNLGLPEC;
        POCNBNHDDBG = false;
        uVar5 = pGVar1.Equals(new CharacterObj());
        if (!uVar5)
        {
            GStack_100 = this_00.mCharObj;
            var auStack_280 = GStack_100;
            uVar5 = pGVar1.Equals(auStack_280);
            if (uVar5)
            {
                POCNBNHDDBG = true;
            }
        }
        this_00.SetSelecting(POCNBNHDDBG);
        return;
    }

    public void ClickChar(CharacterObj EANLOPNHBIE)
    {
        UIManager this_00;
        CharacterObj GStack_f0;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup);
        GStack_f0 = EANLOPNHBIE;
        this.SetSelectedChar(GStack_f0, true);
        this.RefreshArea();
        return;
    }

    public Dictionary<eTAB, UIToggle> InitTabs()
    {
        Dictionary<eTAB, UIToggle> this_01;
        Transform pTVar1;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIToggle pUVar7;

        this_01 = new();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Tab/Btn_Tab1");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        var tgInfo = pOVar2;
        EventDelegate.Add(tgInfo.onChange, () =>
        {
            bool bVar1;
            UIManager this_00;

            bVar1 = tgInfo.value;
            if (bVar1)
            {
                this.ShowArea(eTAB.INFO);
                return;
            }
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Info);
            return;
        });
        pTVar1 = tgInfo.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0005");
        pUVar4.text = pSVar6;
        pTVar1 = tgInfo.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0005");
        pUVar4.text = pSVar6;
        this_01.Add(eTAB.INFO, tgInfo);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Tab/Btn_Tab2");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        var tgGrow = pOVar2;
        EventDelegate.Add(tgGrow.onChange, () =>
        {
            bool bVar1;
            UIManager this_00;

            bVar1 = tgGrow.value;
            if (bVar1)
            {
                this.ShowArea(eTAB.GROW);
                return;
            }
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Grow);
            return;
        });
        pTVar1 = tgGrow.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0128");
        pUVar4.text = pSVar6;
        pTVar1 = tgGrow.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0128");
        pUVar4.text = pSVar6;
        this_01.Add(eTAB.GROW, tgGrow);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Tab/Btn_Tab3");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        var tgEquip = pUVar7;
        EventDelegate.Add(tgEquip.onChange, () =>
        {
            bool bVar1;
            UIManager this_00;

            bVar1 = tgEquip.value;
            if (bVar1)
            {
                this.ShowArea(eTAB.EQUIP);
                return;
            }
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip);
            return;
        });
        pTVar1 = tgEquip.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment00");
        pUVar4.text = pSVar6;
        pTVar1 = tgEquip.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment00");
        pUVar4.text = pSVar6;
        this_01.Add(eTAB.EQUIP, tgEquip);
        return this_01;
    }

    public void Refresh()
    {
        GameDefine.ESORT_ORDER LGEMNOIOBAB;
        GameDefine.ESORT_DIRECTION NJCBOPDJKFA;
        UserInfo pUVar1;

        pUVar1 = UserInfo.Instance;
        LGEMNOIOBAB = pUVar1.LoadSortOrder(ECHARACTER_MATERIAL_TYPE.NONE);
        pUVar1 = UserInfo.Instance;
        NJCBOPDJKFA = pUVar1.LoadSortDirection(ECHARACTER_MATERIAL_TYPE.NONE);
        this.RefreshChars(LGEMNOIOBAB, NJCBOPDJKFA);
        this.RefreshArea();
        return;
    }

    public void RefreshArea()
    {
        bool bVar1;
        UIToggle pUVar2;
        eTAB OJONMFMKKMO;

        pUVar2 = this.IAEDJENNPEH[0];
        bVar1 = pUVar2.value;
        if (bVar1)
        {
            OJONMFMKKMO = eTAB.INFO;
        }
        else
        {
            pUVar2 = this.IAEDJENNPEH[eTAB.GROW];
            bVar1 = pUVar2.value;
            if (bVar1)
            {
                OJONMFMKKMO = eTAB.GROW;
            }
            else
            {
                pUVar2 = this.IAEDJENNPEH[eTAB.EQUIP];
                bVar1 = pUVar2.value;
                if (!(bVar1))
                {
                    return;
                }
                OJONMFMKKMO = eTAB.EQUIP;
            }
        }
        this.ShowArea(OJONMFMKKMO);
        return;
    }

    public void RefreshChars(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        UserInfo this_00;
        CharacterObj[] pGVar1;
        bool uVar4;
        UIToggle this_01;
        Dictionary<eTAB, UIToggle> this_02;
        ActionPack TVar8;
        CharacterObj GStack_1c0;

        this_00 = UserInfo.Instance;
        pGVar1 = this_00.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, true, false, null, ELEGEND_CHAR_TYPE.NORMAL);
        this.FKMGCHPHCGI = pGVar1;
        this.OKANNJAGFLH.UpdateSlotDatas(pGVar1.Length);
        uVar4 = this.FNFGNLGLPEC.Equals(new CharacterObj());
        if (uVar4)
        {
            if ((1) < (this.FKMGCHPHCGI.Length))
            {
                pGVar1 = this.FKMGCHPHCGI;
                GStack_1c0 = pGVar1[0];
                this.SetSelectedChar(GStack_1c0, true);
            }
            this_02 = this.IAEDJENNPEH;
            TVar8 = ToMove.GetData();
            this_01 = this_02[(eTAB)TVar8.mValue1];
            this_01.value = true;
        }
        return;
    }

    public void SetSelectedChar(CharacterObj EANLOPNHBIE, bool HPGGBLNDMAN)
    {
        bool uVar3;
        IEnumerator routine;
        CharacterObj GStack_1c0;

        uVar3 = EANLOPNHBIE.Equals(new CharacterObj());
        if (!uVar3)
        {
            this.FNFGNLGLPEC = EANLOPNHBIE;
            GStack_1c0 = EANLOPNHBIE;
            routine = this.SelectCharFirst(GStack_1c0, HPGGBLNDMAN);
            this.StartCoroutine(routine);
        }
        else
        {
            this.FNFGNLGLPEC = new();
        }
        if ((this.FKMGCHPHCGI) != (null))
        {
            if ((this.OKANNJAGFLH) != (null))
            {
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            }
        }
    }

    public IEnumerator SelectCharFirst(CharacterObj charObj, bool bRefresh3dChar)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UI_Char_3DChar this_00;
        CharacterObj GStack_1b0;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = this.LDJEMDGLINO;
                var auStack_f0 = charObj;
                bVar1 = bRefresh3dChar;
                GStack_1b0 = auStack_f0;
                this_00.SetCharInfo(GStack_1b0, (bVar1) != (false));
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void ShowArea(UI_Goodwill_Char.eTAB OJONMFMKKMO)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Goodwill_Char_Info this_00;
        UI_Char_Grow this_01;
        UI_Goodwill_Char_Equip this_02;
        CharacterObj GStack_340;
        CharacterObj GStack_280;
        CharacterObj GStack_1c0;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup);
        if ((OJONMFMKKMO) == (eTAB.EQUIP))
        {
            pUVar3 = UIManager.Instance;
            this_02 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip) as UI_Goodwill_Char_Equip;
            bVar2 = this_02 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_02 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip) as UI_Goodwill_Char_Equip;
            }
            var auStack_100 = this.FNFGNLGLPEC;
            GStack_340 = auStack_100;
            this_02.SetData(GStack_340);
        }
        else if (OJONMFMKKMO == eTAB.GROW)
        {
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
            bVar2 = this_01 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
            }
            var auStack_100 = this.FNFGNLGLPEC;
            GStack_280 = auStack_100;
            this_01.SetData(GStack_280);
        }
        else if (OJONMFMKKMO == eTAB.INFO)
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Info) as UI_Goodwill_Char_Info;
            bVar2 = this_00 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Info) as UI_Goodwill_Char_Info;
            }
            var auStack_100 = this.FNFGNLGLPEC;
            GStack_1c0 = auStack_100;
            this_00.SetData(GStack_1c0);
        }
        return;
    }
}