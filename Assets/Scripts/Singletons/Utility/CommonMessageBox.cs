using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class CommonMessageBox : SingletonT<CommonMessageBox>
{
    public UI_MessageBox EDFGNHCDMDO;
    public string MJHCDKEAFDE;
    public string GJCMKLHPBAD;
    public MessageBoxID PFKJHHNKLDD;

    public enum DepthDefine
    {
        Over_Tutorial = 1010,
        Top = 2000,
        High_Top = 3000
    }

    public enum MessageBoxID
    {
        None = 0,
        Battle_001 = 10,
        GuildWar_001 = 20
    }

    public bool IsActivated
    {
        get
        {
            bool bVar1;
            UI_MessageBox x;

            x = this.EDFGNHCDMDO;
            bVar1 = x == null;
            if (bVar1)
            {
                return false;
            }
            bVar1 = this.EDFGNHCDMDO.isActiveAndEnabled;
            return bVar1;
        }
    }

    public CommonMessageBox SetDepthOnce(CommonMessageBox.DepthDefine MPFFGBMJENO)
    {
        bool bVar1;
        UI_MessageBox x;

        x = this.EDFGNHCDMDO;
        bVar1 = x != null;
        if (bVar1)
        {
            this.EDFGNHCDMDO.SetUIDepth(MPFFGBMJENO);
        }
        return this;
    }

    public CommonMessageBox ShowOk(string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, Action<UI_MessageBox.Action> CLMJEMIFADL)
    {
        Vector3 AOBHAHKJLNJ;
        bool bVar1;
        UPSceneManager this_00;
        UI_MessageBox pUVar3;

        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        this.LoadResource();
        this.Hide();
        this.PFKJHHNKLDD = 0;
        pUVar3 = this.EDFGNHCDMDO;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.EDFGNHCDMDO.SetIcon(GameDefine.EGAME_GOODS_TYPE.NONE);
            this.EDFGNHCDMDO.Show_OK(AHFAENKFOJE, NIALLLEJJJA, AACDGMKJPIM, this.MJHCDKEAFDE, CLMJEMIFADL);
            pUVar3 = this.EDFGNHCDMDO;
            AOBHAHKJLNJ = new(0, 30, 0);
            pUVar3.SetBodyPos(AOBHAHKJLNJ);
        }
        this.DefaultText_YesNo();
        return this;
    }

    public void DefaultText_YesNo()
    {
        TableManager pTVar1;
        string MOEGCBPHBAM;
        string DNPCLAAMBEK;

        pTVar1 = TableManager.Instance;
        MOEGCBPHBAM = pTVar1.GetDescription("common0001");
        pTVar1 = TableManager.Instance;
        DNPCLAAMBEK = pTVar1.GetDescription("common0008");
        this.SetText_YesNo(MOEGCBPHBAM, DNPCLAAMBEK);
        return;
    }

    public void Hide()
    {
        bool bVar1;
        UI_MessageBox x;

        x = this.EDFGNHCDMDO;
        bVar1 = x != null;
        if (bVar1)
        {
            this.EDFGNHCDMDO.Hide();
            return;
        }
        return;
    }

    public void LoadResource()
    {
        bool bVar2;
        UIManager this_00;
        UI_MessageBox pUVar5;

        pUVar5 = this.EDFGNHCDMDO;
        bVar2 = pUVar5 == null;
        if (bVar2)
        {
            this_00 = UIManager.Instance;
            pUVar5 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_MessageBox) as UI_MessageBox;
            this.EDFGNHCDMDO = pUVar5;
            pUVar5.Hide();
            bVar2 = string.IsNullOrEmpty(this.MJHCDKEAFDE);
            if (!(bVar2))
            {
                bVar2 = string.IsNullOrEmpty(this.GJCMKLHPBAD);
                if (!(bVar2))
                {
                    return;
                }
            }
            this.DefaultText_YesNo();
        }
        return;
    }

    public void SetText_YesNo(string MOEGCBPHBAM, string DNPCLAAMBEK)
    {
        bool bVar1;
        this.MJHCDKEAFDE = MOEGCBPHBAM;
        bVar1 = string.IsNullOrEmpty(MOEGCBPHBAM);
        if (bVar1)
        {
            this.MJHCDKEAFDE = "OK";
        }
        this.GJCMKLHPBAD = DNPCLAAMBEK;
        bVar1 = string.IsNullOrEmpty(DNPCLAAMBEK);
        if (bVar1)
        {
            this.GJCMKLHPBAD = "Cancel";
        }
        return;
    }

    public CommonMessageBox ShowYesNo_1(string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, string KFMOFADCKDD, string LCNLOPPLHPI, Action<UI_MessageBox.Action> CLMJEMIFADL)
    {
        TableManager pTVar1;
        string MOEGCBPHBAM;
        string DNPCLAAMBEK;
        CommonMessageBox pCVar2;

        pTVar1 = TableManager.Instance;
        MOEGCBPHBAM = pTVar1.GetDescription(KFMOFADCKDD);
        pTVar1 = TableManager.Instance;
        DNPCLAAMBEK = pTVar1.GetDescription(LCNLOPPLHPI);
        this.SetText_YesNo(MOEGCBPHBAM, DNPCLAAMBEK);
        pCVar2 = this.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, CLMJEMIFADL);
        return pCVar2;
    }

    public CommonMessageBox ShowYesNo(string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, Action<UI_MessageBox.Action> CLMJEMIFADL)
    {
        Vector3 AOBHAHKJLNJ;
        bool bVar1;
        UPSceneManager this_00;
        UI_MessageBox pUVar3;

        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        this.LoadResource();
        this.Hide();
        this.PFKJHHNKLDD = 0;
        pUVar3 = this.EDFGNHCDMDO;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.EDFGNHCDMDO.SetIcon(GameDefine.EGAME_GOODS_TYPE.NONE);
            this.EDFGNHCDMDO.Show_YesNo(AHFAENKFOJE, NIALLLEJJJA, AACDGMKJPIM, this.MJHCDKEAFDE, this.GJCMKLHPBAD, CLMJEMIFADL);
            pUVar3 = this.EDFGNHCDMDO;
            AOBHAHKJLNJ = new(0, 30, 0);
            pUVar3.SetBodyPos(AOBHAHKJLNJ);
        }
        this.DefaultText_YesNo();
        return this;
    }

    public CommonMessageBox ShowDebug(string NIALLLEJJJA, string AACDGMKJPIM)
    {
        bool bVar1;
        CommonMessageBox this_00;
        UtilityClass.DeviceTestLogger(NIALLLEJJJA, AACDGMKJPIM);
        bVar1 = Application.isEditor;
        if (bVar1)
        {
            if ((EditorGameOption._JMNGHHPFDNC_k__BackingField) == NetworkManager.ServerType.DEV)
            {
                this_00 = this.ShowOk(NIALLLEJJJA, AACDGMKJPIM, "Client Debug Message", null);
                this_00.DefaultText_YesNo();
            }
        }
        return this;
    }

    public void Init()
    {
        TableManager pTVar1;
        string MOEGCBPHBAM;
        string DNPCLAAMBEK;

        pTVar1 = TableManager.Instance;
        MOEGCBPHBAM = pTVar1.GetDescription("common0001");
        pTVar1 = TableManager.Instance;
        DNPCLAAMBEK = pTVar1.GetDescription("common0008");
        this.SetText_YesNo(MOEGCBPHBAM, DNPCLAAMBEK);
        return;
    }

    public void Close(CommonMessageBox.MessageBoxID DACPJPKFMAG)
    {
        if ((this.PFKJHHNKLDD) == (DACPJPKFMAG))
        {
            this.Hide();
        }
        this.PFKJHHNKLDD = 0;
        return;
    }

    public CommonMessageBox ShowSelectTwo(string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, string CNBCFCIFIHL, string LKJNAFBMDCA, Action<UI_MessageBox.Action> CLMJEMIFADL)
    {
        Vector3 AOBHAHKJLNJ;
        bool bVar1;
        UPSceneManager this_00;
        TableManager pTVar2;
        string NAKDACFCHAO;
        string PCIPPBPNEPM;
        UI_MessageBox pUVar3;
        Vector3 VStack_70;

        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        this.LoadResource();
        this.Hide();
        this.PFKJHHNKLDD = 0;
        pUVar3 = this.EDFGNHCDMDO;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.EDFGNHCDMDO.SetIcon(GameDefine.EGAME_GOODS_TYPE.NONE);
            pUVar3 = this.EDFGNHCDMDO;
            pTVar2 = TableManager.Instance;
            NAKDACFCHAO = pTVar2.GetDescription(CNBCFCIFIHL);
            pTVar2 = TableManager.Instance;
            PCIPPBPNEPM = pTVar2.GetDescription(LKJNAFBMDCA);
            pUVar3.Show_SelectTwo(AHFAENKFOJE, NIALLLEJJJA, AACDGMKJPIM, NAKDACFCHAO, PCIPPBPNEPM, CLMJEMIFADL);
            pUVar3 = this.EDFGNHCDMDO;
            VStack_70 = new(0, 30, 0);
            AOBHAHKJLNJ = VStack_70;
            pUVar3.SetBodyPos(AOBHAHKJLNJ);
        }
        return this;
    }

    public void SetPopupID(CommonMessageBox.MessageBoxID DACPJPKFMAG)
    {
        this.PFKJHHNKLDD = DACPJPKFMAG;
        return;
    }

    public CommonMessageBox ShowYesNo_UseIcon(EGAME_GOODS_TYPE OMFLOJFMKNO, string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, Action<UI_MessageBox.Action> CLMJEMIFADL)
    {
        Vector3 AOBHAHKJLNJ;
        bool bVar1;
        UPSceneManager this_00;
        UI_MessageBox pUVar3;
        Vector3 VStack_60;

        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        this.LoadResource();
        this.Hide();
        this.PFKJHHNKLDD = 0;
        pUVar3 = this.EDFGNHCDMDO;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.EDFGNHCDMDO.SetIcon(OMFLOJFMKNO);
            this.EDFGNHCDMDO.Show_YesNo(AHFAENKFOJE, NIALLLEJJJA, AACDGMKJPIM, this.MJHCDKEAFDE, this.GJCMKLHPBAD, CLMJEMIFADL);
            pUVar3 = this.EDFGNHCDMDO;
            VStack_60 = new(0, 30, 0);
            AOBHAHKJLNJ.z = VStack_60.z;
            AOBHAHKJLNJ.x = VStack_60.x;
            AOBHAHKJLNJ.y = VStack_60.y;
            pUVar3.SetBodyPos(AOBHAHKJLNJ);
        }
        this.DefaultText_YesNo();
        return this;
    }

    public CommonMessageBox TempShowYesNo(string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, string KFMOFADCKDD, string LCNLOPPLHPI, Action<UI_MessageBox.Action> CLMJEMIFADL)
    {
        CommonMessageBox pCVar1;
        this.SetText_YesNo(KFMOFADCKDD, LCNLOPPLHPI);
        pCVar1 = this.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, CLMJEMIFADL);
        return pCVar1;
    }

    public void ShowYesNo_Move(string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, string KFMOFADCKDD, string LCNLOPPLHPI, Action<UI_MessageBox_Move.Action> CLMJEMIFADL)
    {
        Vector3 AOBHAHKJLNJ;
        bool bVar2;
        UIManager this_00;
        UI_MessageBox_Move this_01;
        Vector3 VStack_60;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_MessageBox_Move) as UI_MessageBox_Move;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            this_01.Show_YesNo(AHFAENKFOJE, NIALLLEJJJA, AACDGMKJPIM, this.MJHCDKEAFDE, this.GJCMKLHPBAD, CLMJEMIFADL);
            VStack_60 = new(0, 30, 0);
            AOBHAHKJLNJ.z = VStack_60.z;
            AOBHAHKJLNJ.x = VStack_60.x;
            AOBHAHKJLNJ.y = VStack_60.y;
            this_01.SetBodyPos(AOBHAHKJLNJ);
        }
        return;
    }

    public CommonMessageBox ShowSelectTwoAndClose(string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, string CNBCFCIFIHL, string LKJNAFBMDCA, Action<UI_MessageBox.Action> CLMJEMIFADL)
    {
        Vector3 AOBHAHKJLNJ;
        bool bVar1;
        UPSceneManager this_00;
        TableManager pTVar2;
        string NAKDACFCHAO;
        string PCIPPBPNEPM;
        UI_MessageBox pUVar3;
        Vector3 local_70;

        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        this.LoadResource();
        this.Hide();
        this.PFKJHHNKLDD = 0;
        pUVar3 = this.EDFGNHCDMDO;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.EDFGNHCDMDO.SetIcon(GameDefine.EGAME_GOODS_TYPE.NONE);
            pUVar3 = this.EDFGNHCDMDO;
            pTVar2 = TableManager.Instance;
            NAKDACFCHAO = pTVar2.GetDescription(CNBCFCIFIHL);
            pTVar2 = TableManager.Instance;
            PCIPPBPNEPM = pTVar2.GetDescription(LKJNAFBMDCA);
            pUVar3.Show_SelectTwoAndClose(AHFAENKFOJE, NIALLLEJJJA, AACDGMKJPIM, NAKDACFCHAO, PCIPPBPNEPM, CLMJEMIFADL);
            pUVar3 = this.EDFGNHCDMDO;
            local_70 = new(0, 30, 0);
            AOBHAHKJLNJ.z = local_70.z;
            AOBHAHKJLNJ.x = local_70.x;
            AOBHAHKJLNJ.y = local_70.y;
            pUVar3.SetBodyPos(AOBHAHKJLNJ);
        }
        return this;
    }

    public CommonMessageBox ShowYesNo_CheckBox(string NIALLLEJJJA, string AACDGMKJPIM, string AHFAENKFOJE, bool EODADNFFEKJ, string LGLOFOELJLN, Action<UI_MessageBox.Action, bool> CLMJEMIFADL)
    {
        Vector3 AOBHAHKJLNJ;
        bool bVar1;
        UI_MessageBox pUVar2;
        Vector3 VStack_60;

        var callback = CLMJEMIFADL;
        this.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, (UI_MessageBox.Action IHDIMAPMCNH) =>
        {
            bool arg2;
            UI_MessageBox this_01;

            var this_00 = callback;
            this_01 = this.EDFGNHCDMDO;
            arg2 = this_01.GetToggleValue();
            this_00.Invoke(IHDIMAPMCNH, arg2);
            return;
        });
        pUVar2 = this.EDFGNHCDMDO;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            pUVar2 = this.EDFGNHCDMDO;
            VStack_60 = new(0.0f, 72.0f, 0.0f);
            AOBHAHKJLNJ.z = VStack_60.z;
            AOBHAHKJLNJ.x = VStack_60.x;
            AOBHAHKJLNJ.y = VStack_60.y;
            pUVar2.SetBodyPos(AOBHAHKJLNJ);
            this.EDFGNHCDMDO.SetCheckBox(EODADNFFEKJ, LGLOFOELJLN);
            this.EDFGNHCDMDO.SetActive_CheckBox(true);
        }
        return this;
    }
}
