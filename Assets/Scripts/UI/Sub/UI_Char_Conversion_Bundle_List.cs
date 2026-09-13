using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Conversion_Bundle_List : BaseSubUI
{
    public List<GameDefine.CharacterObj> FKMGCHPHCGI;
    public Action MLGGBJFANOP;
    public Action HGIINHOMBEM;
    private UI_UPGridReuse KNLGJKILICE;
    private GameDefine.CharacterObj MLODHGNHGDE;

    public void Init(List<CharacterObj> IAJBENMNGCK, Action CLMJEMIFADL, Action CPPLOAFBNCM)
    {
        this.FKMGCHPHCGI = IAJBENMNGCK;
        this.MLGGBJFANOP = CLMJEMIFADL;
        this.HGIINHOMBEM = CPPLOAFBNCM;
        this.InitButtons();
        this.InitScrollView();
        return;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UI_UPGridReuse pUVar5;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tween/Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0284");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tween/Group_Text/Label_Confirm");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0285");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Tween/Group_Text/Label_Confirm/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0290");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_List_Scroll View/UI_Char_Enchant_Bundle_List_Scroll View_Grid");
        pUVar5 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.KNLGJKILICE = pUVar5;
        return;
    }

    public override  void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Bundle_List);
        if ((this.HGIINHOMBEM) != (null))
        {
            this.HGIINHOMBEM.Invoke();
            return;
        }
        return;
    }

    public void InitButtons()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_Button_Enchant");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Enchant");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            int iVar1;
            UserInfo this_01;
            List<int> this_02;
            NetworkManager this_03;
            HttpData_SetCharDisassemble this_04;
            int index;
            CharacterObj GStack_120;

            this_01 = UserInfo.Instance;
            iVar1 = this_01.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.SOUL_STONE);
            var after = 0;
            var before = iVar1;
            this_02 = new();
            index = 0;
            while (true)
            {
                iVar1 = this.FKMGCHPHCGI.Count;
                if ((iVar1) <= (index))
                {
                    this_03 = NetworkManager.Instance;
                    this_04 = new(this_02);
                    this_03.SendPacket<HttpData_SetCharDisassemble>(this_04, (KPKFOPLHEJN) =>
                    {
                        bool bVar3;
                        int iVar4;
                        UIManager pUVar5;
                        UI_Char this_00;
                        UserInfo pUVar7;
                        UI_Char_Conversion_Result this_01;
                        TableManager this_02;
                        UI_Char_Conversion_Popup this_03;
                        int index;
                        List<CharacterObj> pLVar11;
                        CharacterObj GStack_358;
                        CharacterTableStr GStack_298;
                        CharacterObj GStack_1e0;
                        CharacterObj GStack_120;

                        index = 0;
                        while (true)
                        {
                            pLVar11 = this.FKMGCHPHCGI;
                            iVar4 = pLVar11.Count;
                            if ((iVar4) <= (index))
                            {
                                break;
                            }
                            pUVar7 = UserInfo.Instance;
                            pLVar11 = this.FKMGCHPHCGI;
                            GStack_120 = pLVar11[index];
                            pUVar7.RemoveChar(GStack_120.mUID);
                            index = (index) + (1);
                        }
                        pUVar5 = UIManager.Instance;
                        this_00 = pUVar5.GetCurrentMainUI() as UI_Char;
                        GStack_120 = new();
                        GStack_1e0 = GStack_120;
                        this_00.Refresh(GStack_1e0, true);
                        bVar3 = this_00.CheckSelectedCharInList();
                        if (!(bVar3))
                        {
                            var pAVar12 = this.MLGGBJFANOP;
                            pAVar12 = (Action)Delegate.Combine(pAVar12, (Action) (() =>
                            {
                                UIManager this_00;

                                this_00 = UIManager.Instance;
                                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
                                return;
                            }));
                            this.MLGGBJFANOP = pAVar12;
                        }
                        pUVar7 = UserInfo.Instance;
                        iVar4 = pUVar7.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.SOUL_STONE);
                        after = iVar4;
                        pUVar5 = UIManager.Instance;
                        this_01 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Result) as UI_Char_Conversion_Result;
                        this_01.Set((after) - (before));
                        this.CustomBackFunction();
                        this_02 = TableManager.Instance;
                        GStack_120 = this_00.GetSelectedChar();
                        GStack_298 = this_02.GetCharacterTable(GStack_120.mID);
                        if ((((GStack_298.mBorn_grade) < (3)) || ((GStack_298.mLegendType) != (0))) || ((GStack_298.mMaterial_type) != (0)))
                        {
                            pUVar5 = UIManager.Instance;
                            pUVar5.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
                        }
                        else
                        {
                            if ((GStack_298.mCombination) != (1))
                            {
                                pUVar5 = UIManager.Instance;
                                this_03 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup) as UI_Char_Conversion_Popup;
                                GStack_120 = this_00.GetSelectedChar();
                                GStack_358 = GStack_120;
                                this_03.ClickChar(GStack_358);
                            }
                            else
                            {
                                pUVar5 = UIManager.Instance;
                                pUVar5.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
                            }
                        }
                        if ((this.MLGGBJFANOP) != (null))
                        {
                            this.MLGGBJFANOP.Invoke();
                        }
                        return;
                    }, true);
                    return;
                }
                GStack_120 = this.FKMGCHPHCGI[index];
                if ((this_02) == (null))
                {
                    break;
                }
                this_02.Add(GStack_120.mUID);
                index = (index) + (1);
            }
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_Button_Cancel");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Sell");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0008");
        pUVar3.text = pSVar5;
        pLVar7 = pUVar2.onClick;
        EventDelegate.Set(pLVar7, this.CustomBackFunction);
        return;
    }

    public void InitScrollView()
    {
        int NFCBLLCLGHM;
        UI_UPGridReuse pUVar1;

        pUVar1 = this.KNLGJKILICE;
        pUVar1.InitSlots<UI_CharSlot>(this.InitSlot);
        pUVar1 = this.KNLGJKILICE;
        NFCBLLCLGHM = this.FKMGCHPHCGI.Count;
        pUVar1.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_CharSlot this_01;
        bool uVar5;
        CharacterObj GStack_2a0;
        CharacterObj GStack_120;

        var nIndex = FGNBLEPEEJI;
        this_01 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        pGVar1 = this.MLODHGNHGDE;
        uVar5 = pGVar1.Equals(new CharacterObj());
        bVar2 = false;
        if (!uVar5)
        {
            GStack_120 = this_01.mCharObj;
            var auStack_1e0 = GStack_120;
            uVar5 = pGVar1.Equals(auStack_1e0);
            if (uVar5)
            {
                bVar2 = this_01.GetSelected();
                bVar2 = !bVar2;
            }
        }
        this_01.SetRemoveBtnSelecting(bVar2);
        GStack_120 = this.FKMGCHPHCGI[nIndex];
        GStack_2a0 = GStack_120;
        this_01.SetData_1(GStack_2a0, this.ClickChar, this.ShowPlayerInfo, () =>
        {
            int iVar1;
            UI_Char_Conversion_Bundle_List pUVar2;
            List<CharacterObj> pLVar3;
            UI_UPGridReuse this_00;
            CharacterObj GStack_1c0;
            CharacterObj GStack_100;

            pLVar3 = this.FKMGCHPHCGI;
            GStack_1c0 = this.FKMGCHPHCGI[nIndex];
            GStack_100 = GStack_1c0;
            pLVar3.Remove(GStack_100);
            this_00 = this.KNLGJKILICE;
            iVar1 = this.FKMGCHPHCGI.Count;
            this_00.UpdateSlotDatas(iVar1);
            pLVar3 = this.FKMGCHPHCGI;
            iVar1 = pLVar3.Count;
            if ((iVar1) == (0))
            {
                this.CustomBackFunction();
            }
            return;
        });
        return;
    }

    public void ClickChar(CharacterObj EANLOPNHBIE)
    {
        int NFCBLLCLGHM;
        bool uVar3;
        UI_UPGridReuse this_00;

        uVar3 = EANLOPNHBIE.Equals(new CharacterObj());
        if (!uVar3)
        {
            this.MLODHGNHGDE = EANLOPNHBIE;
        }
        else
        {
            this.MLODHGNHGDE = new();
        }
        this_00 = this.KNLGJKILICE;
        NFCBLLCLGHM = this.FKMGCHPHCGI.Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void ShowPlayerInfo(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        UIManager this_00;
        UI_Popup_PlayerInfo_Detail this_01;
        UserInfo pUVar3;
        List<EquipmentObj> JKPIFMEIOFG;
        CharEquipmentObj GStack_220;
        CharacterObj GStack_1f8;
        CharEquipmentObj GStack_138;

        bVar2 = this.KNLGJKILICE.IsDragging();
        if (!(bVar2))
        {
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail) as UI_Popup_PlayerInfo_Detail;
            var auStack_110 = EANLOPNHBIE;
            pUVar3 = UserInfo.Instance;
            JKPIFMEIOFG = pUVar3.GetInstalledEquips(EANLOPNHBIE.mUID);
            pUVar3 = UserInfo.Instance;
            GStack_138 = pUVar3.GetCharEquipObj(EANLOPNHBIE.mUID);
            GStack_1f8 = auStack_110;
            GStack_220 = GStack_138;
            this_01.Init(GStack_1f8, JKPIFMEIOFG, GStack_220);
            this.KNLGJKILICE.StopDrag();
        }
        return;
    }
}