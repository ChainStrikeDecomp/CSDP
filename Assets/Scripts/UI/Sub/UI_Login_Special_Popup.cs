using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Login_Special_Popup : BaseSubUI
{
    private UILabel MHIKJNKBMPE;
    private UIGrid MENOGHPGLEG;
    private List<SetDayRewardGroup> DBACGJINJMK;
    private GameObject PPKDKONCJNG;
    private GameObject IAMPFOKCBIJ;

    public enum eSTATE
    {
        NONE = 0,
        CAN = 1,
        TAKEN = 2
    }

    public enum eUSERTYPE
    {
        NEW_CAMEBACK = 1012,
        OLD = 1013
    }

    private class SetDayRewardGroup : MonoBehaviour
    {
        private Transform NBFJLOLOIPM;
        private Transform KIBMPHJPENP;
        private UIButton KGHCNHDEJCE;
        private Transform NGAJOFJFEPF;
        private UIButtonScale BNPGADPDMHB;
        private UILabel NGGJNGBGEAN;
        private UILabel HBLOKLJOGGL;
        private UILabel AFBLNPHPCNL;
        private List<ItemSet> NMEDMHLPIKE;
        private int BHBAKMEEPNP;

        public void Init(int OONFINKBMPG, int NDHDPAFBIAI)
        {
            int iVar1;
            bool bVar2;
            Transform pTVar3;
            UILabel pUVar4;
            GameObject pGVar5;
            TableManager pTVar6;
            string pSVar8;
            UIButton this_01;
            UIButtonScale pUVar9;
            UserInfo pPVar10;
            List<ItemSet> this_02;
            ItemSet pDVar11;
            ItemSet this_04;
            UIEventTrigger pUVar13;
            int NDHDPAFBIAI_00;
            int index;
            List<EventDelegate> pLVar15;
            PackageStr GVar16;
            SpecialAttendanceRewardObj GStack_80;

            var day = NDHDPAFBIAI;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Me");
            this.NBFJLOLOIPM = pTVar3;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Group_Default");
            this.KIBMPHJPENP = pTVar3;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Label_Data");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            this.NGGJNGBGEAN = pUVar4;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Label_Data_Last");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            this.HBLOKLJOGGL = pUVar4;
            if (day == (7))
            {
                pGVar5 = this.NGGJNGBGEAN.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                pUVar4 = this.HBLOKLJOGGL;
                pTVar6 = TableManager.Instance;
                pSVar8 = UtilityClass.StrFormat("event_speciallogin_{0:D2}", day + (3));
                pSVar8 = pTVar6.GetDescription(pSVar8);
                pUVar4.text = pSVar8;
                pTVar3 = this.HBLOKLJOGGL.transform;
                pTVar3 = pTVar3.Find("Label_Data_des");
                pUVar4 = pTVar3.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar8 = "shop_10040_desc";
            }
            else
            {
                pGVar5 = pUVar4.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                pUVar4 = this.NGGJNGBGEAN;
                pTVar6 = TableManager.Instance;
                pSVar8 = UtilityClass.StrFormat("event_speciallogin_{0:D2}", day + (3));
            }
            pSVar8 = pTVar6.GetDescription(pSVar8);
            pUVar4.text = pSVar8;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("UI_Login_Special_Popup_Btn_Get");
            bVar2 = pTVar3 == null;
            pTVar3 = this.transform;
            pSVar8 = "UI_Login_Special_Popup_Btn_Get";
            if (bVar2)
            {
                pSVar8 = "UI_Login_Special_Popup_Btn_Get_Tuto";
            }
            pTVar3 = pTVar3.Find(pSVar8);
            this_01 = pTVar3.GetComponent<UIButton>();
            this.KGHCNHDEJCE = this_01;
            if (day == (1))
            {
                pTVar3 = this_01.transform;
                pTVar3.name = "UI_Login_Special_Popup_Btn_Get_Tuto";
                this_01 = this.KGHCNHDEJCE;
            }
            pTVar3 = this_01.transform;
            if ((pTVar3) != (null))
            {
                pTVar3 = pTVar3.Find("Background/Dim");
                this.NGAJOFJFEPF = pTVar3;
                pTVar3 = this.KGHCNHDEJCE.transform;
                pTVar3 = pTVar3.Find("Label_BtnInfo");
                pUVar4 = pTVar3.GetComponent<UILabel>();
                this.AFBLNPHPCNL = pUVar4;
                pTVar3 = this.KGHCNHDEJCE.transform;
                pUVar9 = pTVar3.GetComponent<UIButtonScale>();
                this.BNPGADPDMHB = pUVar9;
                this.BHBAKMEEPNP = OONFINKBMPG;
                pPVar10 = UserInfo.Instance;
                GStack_80 = pPVar10.mSpecialAttendanceObjList[0];
                iVar1 = GStack_80.mUserType;
                pTVar6 = TableManager.Instance;
                if ((pTVar6) != (null))
                {
                    GVar16 = pTVar6.GetPackageTable(this.BHBAKMEEPNP);
                    this_02 = new();
                    this.NMEDMHLPIKE = this_02;
                    index = 0;
                    while (true)
                    {
                        pTVar3 = this.transform;
                        pSVar8 = UtilityClass.StrFormat("Group_Reward/Reward0{0}", index);
                        pTVar3 = pTVar3.Find(pSVar8);
                        pGVar5 = pTVar3.gameObject;
                        pDVar11 = pGVar5.AddComponent<ItemSet>();
                        this.NMEDMHLPIKE.Add(pDVar11);
                        NDHDPAFBIAI_00 = index;
                        this_04 = this.NMEDMHLPIKE[index];
                        if ((this_04) == (null))
                        {
                            break;
                        }
                        this_04.Init(NDHDPAFBIAI_00, ((iVar1) == (0x3f4)) && ((index) == (0)));
                        pTVar6 = TableManager.Instance;
                        var GStack_80_1 = GVar16.mRewards[index];
                        var pOVar12 = pTVar6.GetRewardTable(GStack_80_1.mRewardTableID);
                        var rewardsList = pOVar12;
                        pDVar11 = this.NMEDMHLPIKE[index];
                        pGVar5 = pDVar11.gameObject;
                        pUVar13 = pGVar5.GetComponent<UIEventTrigger>();
                        pLVar15 = pUVar13.onClick;
                        EventDelegate.Add(pLVar15, () =>
                        {
                            var this_00 = rewardsList;
                            var auStack_48 = this_00[0];
                            var auStack_70 = auStack_48;
                            this.ClickItemInfo(auStack_70);
                            return;
                        });
                        index = (index) + (1);
                        if ((index) == (3))
                        {
                            pLVar15 = this.KGHCNHDEJCE.onClick;
                            EventDelegate.Add(pLVar15, () => this.ClickGet(day));
                            pTVar3 = this.transform;
                            pTVar3 = pTVar3.Find("Group_Default/Label_Ongoing");
                            pUVar4 = pTVar3.GetComponent<UILabel>();
                            pTVar6 = TableManager.Instance;
                            if ((pTVar6) != (null))
                            {
                                pSVar8 = pTVar6.GetDescription("achievement_btn_0004");
                                if ((pUVar4) != (null))
                                {
                                    pUVar4.text = pSVar8;
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }

        public void ClickGet(int NDHDPAFBIAI)
        {
            bool bVar1;
            int iVar2;
            TableManager pTVar3;
            List<RewardTableStr> this_00;
            NetworkManager this_01;
            UserInfo pPVar4;
            HttpData_GetSpecialAttendanceReward this_02;
            CommonMessageBox this_04;
            string NIALLLEJJJA;
            List<InnerPackageDataStr> this_05;
            int ICCHFBBAFKP;
            int index;
            int index_00;
            PackageStr GVar5;
            RewardTableStr GStack_88;

            pTVar3 = TableManager.Instance;
            GVar5 = pTVar3.GetPackageTable(this.BHBAKMEEPNP);
            this_05 = GVar5.mRewards;
            index = 0;
            ICCHFBBAFKP = 0;
            while (true)
            {
                iVar2 = this_05.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pTVar3 = TableManager.Instance;
                var auStack_f0 = this_05[index];
                this_00 = pTVar3.GetRewardTable(auStack_f0.mRewardTableID);
                index_00 = 0;
                while (true)
                {
                    iVar2 = this_00.Count;
                    if ((iVar2) <= (index_00))
                    {
                        break;
                    }
                    var auStack_f0_1 = this_00[index_00];
                    if ((auStack_f0_1.mType) == EGAME_GOODS_TYPE.CHAR)
                    {
                        auStack_f0_1 = this_00[index_00];
                        ICCHFBBAFKP = (auStack_f0_1.mReward_value) + (ICCHFBBAFKP);
                    }
                    else
                    {
                        auStack_f0_1 = this_00[index_00];
                        if ((auStack_f0_1.mType) == EGAME_GOODS_TYPE.EQUIPMENT)
                        {
                            pTVar3 = TableManager.Instance;
                            GStack_88 = this_00[index_00];
                            var auStack_f0_2 = pTVar3.GetEquipmentMainTable(GStack_88.mRewardID);
                            if (((auStack_f0_2.mEquipmentType) == EQUIPMENT_TYPE.RELIC) || ((auStack_f0_2.mEquipmentType) == EQUIPMENT_TYPE.EQUIP))
                            {
                                auStack_f0_1 = this_00[index_00];
                            }
                        }
                        else
                        {
                            auStack_f0_1 = this_00[index_00];
                            if ((auStack_f0_1.mType) == EGAME_GOODS_TYPE.ITEM)
                            {
                                pTVar3 = TableManager.Instance;
                                GStack_88 = this_00[index_00];
                                var auStack_f0_3 = pTVar3.GetItemInfo(GStack_88.mRewardID);
                                iVar2 = auStack_f0_3.mPackageId;
                                if ((auStack_f0_3.mType) == EITEM_TYPE.randombox_immediately)
                                {
                                    pTVar3 = TableManager.Instance;
                                    GVar5 = pTVar3.GetPackageTable(iVar2);
                                    auStack_f0 = GVar5.mRewards[0];
                                }
                            }
                        }
                    }
                    index_00 = (index_00) + (1);
                }
                index = (index) + (1);
            }
            if ((0) < (ICCHFBBAFKP))
            {
                bVar1 = UIUtilityClass.IsEnoughSlot(ICCHFBBAFKP);
                if (!(bVar1))
                {
                    this_04 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    if ((pTVar3) != (null))
                    {
                        NIALLLEJJJA = pTVar3.GetDescription("shop0011");
                        if ((this_04) != (null))
                        {
                            this_04.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                            return;
                        }
                    }
                }
            }
            this_01 = NetworkManager.Instance;
            pPVar4 = UserInfo.Instance;
            if ((pPVar4) != (null))
            {
                var auStack_f0 = pPVar4.mSpecialAttendanceObjList[(NDHDPAFBIAI) + (-(1))];
                this_02 = new(auStack_f0.mUserType, NDHDPAFBIAI);
                if ((this_01) != (null))
                {
                    this_01.SendPacket<HttpData_GetSpecialAttendanceReward>(this_02, (KPKFOPLHEJN) =>
                    {
                        bool bVar2;
                        int iVar3;
                        List<object> this_00;
                        List<RewardItemObj> this_01;
                        Dictionary<string, object> GDCDAPAAKAG;
                        int index;
                        RewardItemObj item;

                        bVar2 = KPKFOPLHEJN.ContainsKey("reward_list");
                        if (!(bVar2))
                        {
                            return;
                        }
                        this_00 = KPKFOPLHEJN["reward_list"] as List<object>;
                        this_01 = new();
                        index = 0;
                        while (true)
                        {
                            iVar3 = this_00.Count;
                            if ((iVar3) <= (index))
                            {
                                this.Set(eSTATE.TAKEN);
                                this.RefreshLoginSpecialPopup();
                                return;
                            }
                            GDCDAPAAKAG = this_00[index] as Dictionary<string, object>;
                            item = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                            if ((this_01) == (null))
                            {
                                break;
                            }
                            this_01.Add(item);
                            this.InsertToInven(item);
                            index = (index) + (1);
                        }
                    }, true);
                    return;
                }
            }
        }

        public void ClickItemInfo(RewardTableStr LJDDCBCBPLE)
        {
            TableManager pTVar3;
            UIManager pUVar4;
            UI_Popup_PlayerInfo this_00;
            UI_Common_MaterialTooltip pUVar6;

            var uVar1 = LJDDCBCBPLE.mType;
            if ((uVar1) != (0))
            {
                if ((uVar1) == EGAME_GOODS_TYPE.ITEM)
                {
                    pTVar3 = TableManager.Instance;
                    var GStack_350 = pTVar3.GetItemInfo(LJDDCBCBPLE.mRewardID);
                    var auStack_80 = GStack_350;
                    pUVar4 = UIManager.Instance;
                    pUVar6 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                    var auStack_3a0 = auStack_80;
                    var GStack_3f0 = auStack_3a0;
                    pUVar6.SetData(GStack_3f0);
                }
                else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar3 = TableManager.Instance;
                    var GStack_180 = pTVar3.GetCharacterTable(LJDDCBCBPLE.mRewardID);
                    pUVar4 = UIManager.Instance;
                    this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                    this_00.Init(GStack_180.mID, 1, false, new());
                }
                else
                {
                    pTVar3 = TableManager.Instance;
                    var GStack_438 = pTVar3.GetGoodsTable(LJDDCBCBPLE.mType);
                    var auStack_c8 = GStack_438;
                    pUVar4 = UIManager.Instance;
                    pUVar6 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                    var auStack_480 = auStack_c8;
                    var GStack_4c8 = auStack_480;
                    pUVar6.SetData_1(GStack_4c8);
                }
            }
            return;
        }

        public void Set(UI_Login_Special_Popup.eSTATE FIBLPHIFJJN)
        {
            string ppSVar1;
            TableManager pTVar2;
            List<RewardTableStr> this_00;
            ItemSet this_01;
            GameObject pGVar3;
            UILabel this_02;
            int index;
            string pSVar4;
            PackageStr GVar5;
            InnerPackageDataStr GStack_78;

            pTVar2 = TableManager.Instance;
            GVar5 = pTVar2.GetPackageTable(this.BHBAKMEEPNP);
            index = 0;
            do
            {
                pTVar2 = TableManager.Instance;
                GStack_78 = GVar5.mRewards[index];
                this_00 = pTVar2.GetRewardTable(GStack_78.mRewardTableID);
                this_01 = this.NMEDMHLPIKE[index];
                var auStack_a0 = this_00[0];
                var GStack_c8 = this_00[0];
                var auStack_f0 = auStack_a0;
                this_01.SetReward(auStack_f0, FIBLPHIFJJN, GStack_c8.mReward_value);
                index = (index) + (1);
            } while ((index) != (3));
            this_02 = this.AFBLNPHPCNL;
            ppSVar1 = "event_speciallogin_12";
            if ((FIBLPHIFJJN) != (eSTATE.TAKEN))
            {
                ppSVar1 = "event_speciallogin_11";
            }
            pSVar4 = ppSVar1;
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription(pSVar4);
            this_02.text = pSVar4;
            pGVar3 = this.NGAJOFJFEPF.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (FIBLPHIFJJN) == (eSTATE.TAKEN));
            pGVar3 = this.KIBMPHJPENP.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (FIBLPHIFJJN) == (eSTATE.NONE));
            pGVar3 = this.KGHCNHDEJCE.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, FIBLPHIFJJN == eSTATE.CAN || FIBLPHIFJJN == eSTATE.TAKEN);
            pGVar3 = this.NBFJLOLOIPM.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (FIBLPHIFJJN) == (eSTATE.CAN));
            this.BNPGADPDMHB.enabled = (FIBLPHIFJJN) != (eSTATE.TAKEN);
            this.KGHCNHDEJCE.enabled = (FIBLPHIFJJN) != (eSTATE.TAKEN);
            return;
        }

        public void InsertToInven(RewardItemObj EOLKNNEFNDK)
        {
            int iVar2;
            UserInfo pUVar3;
            List<RewardItemObj.Item> this_00;
            int index;
            EquipmentObj GStack_360;
            CharacterObj GStack_318;

            this_00 = EOLKNNEFNDK.mReward_item_obj_list;
            index = 0;
            do
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    return;
                }
                var uVar1 = EOLKNNEFNDK.mItemType;
                if ((uVar1) < EGAME_GOODS_TYPE.CHALLENGE_TICKET)
                {
                    if (uVar1 == EGAME_GOODS_TYPE.ITEM || uVar1 == EGAME_GOODS_TYPE.GOLD || uVar1 == EGAME_GOODS_TYPE.ELYON || uVar1 == EGAME_GOODS_TYPE.PVP_TICKET || uVar1 == EGAME_GOODS_TYPE.PVE_TICKET || uVar1 == EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET || uVar1 == EGAME_GOODS_TYPE.LEGEND_SUMMON_TICKET)
                    {
                        pUVar3 = UserInfo.Instance;
                        var auStack_198 = this_00[index];
                        pUVar3.AddItemObj(auStack_198.mItemObj);
                    }
                    else if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
                    {
                        pUVar3 = UserInfo.Instance;
                        var auStack_198 = this_00[index];
                        var auStack_258 = auStack_198;
                        GStack_318 = auStack_258.mCharObj;
                        pUVar3.AddNewChar(GStack_318);
                    }
                    else if (uVar1 == EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        pUVar3 = UserInfo.Instance;
                        var auStack_198 = this_00[index];
                        var auStack_258 = auStack_198.mEquipObj;
                        GStack_360 = auStack_258;
                        pUVar3.AddNewEquip(GStack_360);
                    }
                }
                else if ((uVar1 == EGAME_GOODS_TYPE.ANCIENT_SUMMON_TICKET) || (uVar1 == EGAME_GOODS_TYPE.FOURSTAR_SUMMON_TICKET))
                {
                    pUVar3 = UserInfo.Instance;
                    var auStack_198 = this_00[index];
                    pUVar3.AddItemObj(auStack_198.mItemObj);
                }
                index = (index) + (1);
            } while (true);
        }

        public void RefreshLoginSpecialPopup()
        {
            NetworkManager this_00;
            HttpData_SetRefreshLobbyInfo BMNGCPCMGPJ;

            this_00 = NetworkManager.Instance;
            BMNGCPCMGPJ = new();
            this_00.SendPacket<HttpData_SetRefreshLobbyInfo>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
            {
                bool bVar1;
                UserInfo this_00;
                bVar1 = KPKFOPLHEJN.ContainsKey("special_attendance_list");
                if (!(bVar1))
                {
                    return;
                }
                this_00 = UserInfo.Instance;
                this_00.SetSpecialAttandanceObj(KPKFOPLHEJN);
                return;
            }, false);
            return;
        }
    }

    public class ItemSet : MonoBehaviour
    {
        private Transform DPAMAPBECPN;
        private Transform GIFHNBCEBEL;
        private Transform OHHHMJLFGOE;
        private Transform FJBDIIBGJFJ;
        private UILabel GIFKONNLIDJ;
        private UISprite PIFAGFFNMCF;
        private UISprite KOKEPNMHLDK;
        private UIGrid FJMNMEINIOG;
        private List<UISprite> EFICLHBIADB;
        private UISprite CCJPKKMLDIF;
        private UILabel GLDGOFEDPFF;
        private UIGrid MINBCNKFEAG;
        private List<UISprite> KOIMHOAPNLL;
        private UISprite FHDIGDKECBN;
        private UISprite OLKABPJHHEO;
        private UISprite IGOECKACAOC;
        private bool IIIIFDPNIPE;

        public void Init(int NDHDPAFBIAI, bool LBLIEJEOGHP)
        {
            Transform pTVar1;
            UILabel pUVar2;
            UISprite pUVar3;
            UIGrid pUVar4;
            List<UISprite> pLVar5;
            string pSVar7;
            int iVar8;
            int iStack_68;
            int iStack_64;

            this.IIIIFDPNIPE = LBLIEJEOGHP;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Item");
            this.DPAMAPBECPN = pTVar1;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Char");
            this.GIFHNBCEBEL = pTVar1;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Equip");
            this.OHHHMJLFGOE = pTVar1;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Img_Get");
            this.FJBDIIBGJFJ = pTVar1;
            pTVar1 = this.DPAMAPBECPN.Find("Label_Info");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.GIFKONNLIDJ = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Item/Item");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.PIFAGFFNMCF = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Char/Moverange");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.KOKEPNMHLDK = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Char/GradeGroup");
            pUVar4 = pTVar1.GetComponent<UIGrid>();
            this.FJMNMEINIOG = pUVar4;
            pUVar4.pivot = 0;
            pLVar5 = new();
            this.EFICLHBIADB = pLVar5;
            pTVar1 = this.transform;
            iVar8 = 0;
            do
            {
                iStack_64 = iVar8;
                pSVar7 = UtilityClass.StrFormat("Char/GradeGroup/Grade{0}", iStack_64);
                pTVar1 = pTVar1.Find(pSVar7);
                var pUVar4_1 = pTVar1.GetComponent<UISprite>();
                this.EFICLHBIADB.Add(pUVar4_1);
                iVar8 = (iVar8) + (1);
                pTVar1 = this.transform;
            } while ((iVar8) != (6));
            pTVar1 = pTVar1.Find("Char/Portrait");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.CCJPKKMLDIF = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Char/Label_Info");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.GLDGOFEDPFF = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Equip/GradeGroup");
            pUVar4 = pTVar1.GetComponent<UIGrid>();
            this.MINBCNKFEAG = pUVar4;
            pUVar4.pivot = 0;
            pLVar5 = new();
            this.KOIMHOAPNLL = pLVar5;
            pTVar1 = this.transform;
            iVar8 = 0;
            do
            {
                iStack_68 = iVar8;
                pSVar7 = UtilityClass.StrFormat("Equip/GradeGroup/Grade{0}", iStack_68);
                pTVar1 = pTVar1.Find(pSVar7);
                var pUVar4_1 = pTVar1.GetComponent<UISprite>();
                this.KOIMHOAPNLL.Add(pUVar4_1);
                iVar8 = (iVar8) + (1);
                pTVar1 = this.transform;
            } while ((iVar8) != (6));
            pTVar1 = pTVar1.Find("Equip/SetIcon");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.FHDIGDKECBN = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Equip/Portrait");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.OLKABPJHHEO = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Equip/Portrait/Back");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.IGOECKACAOC = pUVar3;
            return;
        }

        public void SetReward(RewardTableStr LJDDCBCBPLE, UI_Login_Special_Popup.eSTATE FIBLPHIFJJN, int NLMOPKPKLFN)
        {
            bool bVar2;
            int BNIBFABJFMI;
            ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
            GameObject pGVar3;
            TableManager pTVar4;
            TableManager pTVar5;
            UIAtlas pUVar6;
            string pSVar8;
            UISprite pDVar9;
            UILabel pUVar10;
            int iVar11;
            UIGrid pUVar12;
            UISprite pUVar13;
            CharRscTableStr GStack_258;
            CharacterTableStr GStack_118;
            GoodsStr auStack_1d0_4;

            pGVar3 = this.FJBDIIBGJFJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (FIBLPHIFJJN) == (eSTATE.TAKEN));
            var bVar1 = LJDDCBCBPLE.mType;
            if ((bVar1) < EGAME_GOODS_TYPE.CHALLENGE_TICKET)
            {
                switch (bVar1)
                {
                    case EGAME_GOODS_TYPE.CHAR:
                        pGVar3 = this.DPAMAPBECPN.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pGVar3 = this.OHHHMJLFGOE.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pTVar4 = TableManager.Instance;
                        var auStack_1d0 = pTVar4.GetCharacterTable(LJDDCBCBPLE.mRewardID);
                        GStack_118 = auStack_1d0;
                        pTVar4 = TableManager.Instance;
                        BNIBFABJFMI = Inlined.FUN_01a25718(GStack_118);
                        GStack_258 = pTVar4.GetCharResourceTable(BNIBFABJFMI);
                        pUVar13 = this.CCJPKKMLDIF;
                        UIUtilityClass.SetSprite(GStack_258.mPortraitSprite, pUVar13);
                        pTVar4 = TableManager.Instance;
                        OMFLOJFMKNO = pTVar4.GetAttackRangeType(GStack_118.mAttackRangeTableID);
                        pSVar8 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
                        pGVar3 = this.KOKEPNMHLDK.gameObject;
                        bVar2 = pSVar8.Equals(string.Empty);
                        UtilityClass.SetActiveSafe(pGVar3, !bVar2);
                        this.KOKEPNMHLDK.spriteName = pSVar8;
                        iVar11 = 0;
                        do
                        {
                            pUVar13 = this.EFICLHBIADB[iVar11];
                            bVar2 = GStack_118.mIsAwaken;
                            pSVar8 = UIUtilityClass.GetSpriteName_Grade((bVar2) != (false));
                            pUVar13.spriteName = pSVar8;
                            pDVar9 = this.EFICLHBIADB[iVar11];
                            pGVar3 = pDVar9.gameObject;
                            UtilityClass.SetActiveSafe(pGVar3, (iVar11) < (GStack_118.mGrade));
                            iVar11 = (iVar11) + (1);
                        } while ((iVar11) != (6));
                        pUVar12 = this.FJMNMEINIOG;
                        pUVar12.Reposition();
                        pUVar10 = this.GLDGOFEDPFF;
                        pSVar8 = UtilityClass.StrFormat("x{0}", NLMOPKPKLFN);
                        if ((pUVar10) != (null))
                        {
                            pUVar10.text = pSVar8;
                            return;
                        }
                        return;
                    case EGAME_GOODS_TYPE.ITEM:
                        pGVar3 = this.OHHHMJLFGOE.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pGVar3 = this.GIFHNBCEBEL.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pTVar4 = TableManager.Instance;
                        var auStack_1d0_5 = pTVar4.GetItemInfo(LJDDCBCBPLE.mRewardID);
                        pTVar4 = TableManager.Instance;
                        var GStack_258_5 = pTVar4.GetCommonRscInfo(auStack_1d0_5.mCommonRscTableId);
                        pUVar13 = this.PIFAGFFNMCF;
                        pUVar6 = UIUtilityClass.LoadAtlas(GStack_258_5.mRsc1);
                        pUVar13.atlas = pUVar6;
                        this.PIFAGFFNMCF.spriteName = GStack_258_5.mRsc1_Sprite;
                        pUVar10 = this.GIFKONNLIDJ;
                        pSVar8 = UtilityClass.StrFormat("x{0}", NLMOPKPKLFN);
                        if ((pUVar10) != (null))
                        {
                            pUVar10.text = pSVar8;
                            return;
                        }
                        return;
                    case EGAME_GOODS_TYPE.EQUIPMENT:
                        pGVar3 = this.DPAMAPBECPN.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pGVar3 = this.GIFHNBCEBEL.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pTVar4 = TableManager.Instance;
                        var auStack_1d0_1 = pTVar4.GetEquipmentMainTable(LJDDCBCBPLE.mRewardID);
                        iVar11 = 0;
                        do
                        {
                            pDVar9 = this.KOIMHOAPNLL[iVar11];
                            pGVar3 = pDVar9.gameObject;
                            UtilityClass.SetActiveSafe(pGVar3, (iVar11) < (auStack_1d0_1.mGrade));
                            iVar11 = (iVar11) + (1);
                        } while ((iVar11) != (6));
                        pUVar12 = this.MINBCNKFEAG;
                        pUVar12.Reposition();
                        pUVar13 = this.FHDIGDKECBN;
                        UIUtilityClass.SetSprite_EquipSetOption(pUVar13, auStack_1d0_1.mSetType);
                        UIUtilityClass.SetCommonRsc(this.OLKABPJHHEO, auStack_1d0_1.mResource);
                        pUVar13 = this.IGOECKACAOC;
                        pSVar8 = UIUtilityClass.GetSpriteName_EquipBackground(-(1));
                        if ((pUVar13) != (null))
                        {
                            pUVar13.spriteName = pSVar8;
                            return;
                        }
                        return;
                    default:
                        pGVar3 = this.OHHHMJLFGOE.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pGVar3 = this.GIFHNBCEBEL.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pTVar4 = TableManager.Instance;
                        pTVar5 = TableManager.Instance;
                        var auStack_1d0_2 = pTVar5.GetGoodsTable(LJDDCBCBPLE.mType);
                        var GStack_258_1 = pTVar4.GetCommonRscInfo(auStack_1d0_2.mResourceID);
                        pUVar13 = this.PIFAGFFNMCF;
                        pUVar6 = UIUtilityClass.LoadAtlas(GStack_258_1.mRsc1);
                        if ((pUVar13) != (null))
                        {
                            pUVar13.atlas = pUVar6;
                            this.PIFAGFFNMCF.spriteName = GStack_258_1.mRsc1_Sprite;
                            pUVar10 = this.GIFKONNLIDJ;
                            pSVar8 = UtilityClass.StrFormat("x{0}", NLMOPKPKLFN);
                            if ((pUVar10) != (null))
                            {
                                pUVar10.text = pSVar8;
                                pSVar8 = string.Concat("Check this out! doesn't exist item type! default : ", LJDDCBCBPLE.mType);
                                LogClass.DebugLog(pSVar8, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                                return;
                            }
                        }
                        pGVar3 = this.OHHHMJLFGOE.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pGVar3 = this.GIFHNBCEBEL.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pTVar4 = TableManager.Instance;
                        pTVar5 = TableManager.Instance;
                        auStack_1d0_4 = pTVar5.GetGoodsTable(LJDDCBCBPLE.mType);
                        var GStack_258_4 = pTVar4.GetCommonRscInfo(auStack_1d0_4.mResourceID);
                        pUVar13 = this.PIFAGFFNMCF;
                        pUVar6 = UIUtilityClass.LoadAtlas(GStack_258_4.mRsc1);
                        pUVar13.atlas = pUVar6;
                        this.PIFAGFFNMCF.spriteName = GStack_258_4.mRsc1_Sprite;
                        pUVar10 = this.GIFKONNLIDJ;
                        pSVar8 = UtilityClass.StrFormat("x{0}", NLMOPKPKLFN);
                        if ((pUVar10) != (null))
                        {
                            pUVar10.text = pSVar8;
                            return;
                        }
                        return;
                    case EGAME_GOODS_TYPE.GOLD:
                    case EGAME_GOODS_TYPE.ELYON:
                    case EGAME_GOODS_TYPE.PVP_TICKET:
                    case EGAME_GOODS_TYPE.PVE_TICKET:
                    case EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET:
                    case EGAME_GOODS_TYPE.LEGEND_SUMMON_TICKET:
                        pGVar3 = this.OHHHMJLFGOE.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pGVar3 = this.GIFHNBCEBEL.gameObject;
                        UtilityClass.SetActiveSafe(pGVar3, false);
                        pTVar4 = TableManager.Instance;
                        pTVar5 = TableManager.Instance;
                        auStack_1d0_4 = pTVar5.GetGoodsTable(LJDDCBCBPLE.mType);
                        var GStack_258_3 = pTVar4.GetCommonRscInfo(auStack_1d0_4.mResourceID);
                        pUVar13 = this.PIFAGFFNMCF;
                        pUVar6 = UIUtilityClass.LoadAtlas(GStack_258_3.mRsc1);
                        pUVar13.atlas = pUVar6;
                        this.PIFAGFFNMCF.spriteName = GStack_258_3.mRsc1_Sprite;
                        pUVar10 = this.GIFKONNLIDJ;
                        pSVar8 = UtilityClass.StrFormat("x{0}", NLMOPKPKLFN);
                        if ((pUVar10) != (null))
                        {
                            pUVar10.text = pSVar8;
                            return;
                        }
                        return;
                }
            }
            else
            {
                if (((bVar1) != EGAME_GOODS_TYPE.ANCIENT_SUMMON_TICKET) && ((bVar1) != EGAME_GOODS_TYPE.FOURSTAR_SUMMON_TICKET))
                {
                    pGVar3 = this.OHHHMJLFGOE.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    pGVar3 = this.GIFHNBCEBEL.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    pTVar4 = TableManager.Instance;
                    pTVar5 = TableManager.Instance;
                    var auStack_1d0_2 = pTVar5.GetGoodsTable(LJDDCBCBPLE.mType);
                    var GStack_258_1 = pTVar4.GetCommonRscInfo(auStack_1d0_2.mResourceID);
                    pUVar13 = this.PIFAGFFNMCF;
                    pUVar6 = UIUtilityClass.LoadAtlas(GStack_258_1.mRsc1);
                    if ((pUVar13) != (null))
                    {
                        pUVar13.atlas = pUVar6;
                        this.PIFAGFFNMCF.spriteName = GStack_258_1.mRsc1_Sprite;
                        pUVar10 = this.GIFKONNLIDJ;
                        pSVar8 = UtilityClass.StrFormat("x{0}", NLMOPKPKLFN);
                        if ((pUVar10) != (null))
                        {
                            pUVar10.text = pSVar8;
                            pSVar8 = string.Concat("Check this out! doesn't exist item type! default : ", LJDDCBCBPLE.mType);
                            LogClass.DebugLog(pSVar8, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                            return;
                        }
                    }
                    pGVar3 = this.OHHHMJLFGOE.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    pGVar3 = this.GIFHNBCEBEL.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    pTVar4 = TableManager.Instance;
                    pTVar5 = TableManager.Instance;
                    auStack_1d0_4 = pTVar5.GetGoodsTable(LJDDCBCBPLE.mType);
                    var GStack_258_3 = pTVar4.GetCommonRscInfo(auStack_1d0_4.mResourceID);
                    pUVar13 = this.PIFAGFFNMCF;
                    pUVar6 = UIUtilityClass.LoadAtlas(GStack_258_3.mRsc1);
                    pUVar13.atlas = pUVar6;
                    this.PIFAGFFNMCF.spriteName = GStack_258_3.mRsc1_Sprite;
                    pUVar10 = this.GIFKONNLIDJ;
                    pSVar8 = UtilityClass.StrFormat("x{0}", NLMOPKPKLFN);
                    if ((pUVar10) != (null))
                    {
                        pUVar10.text = pSVar8;
                        return;
                    }
                    return;
                }
                pGVar3 = this.OHHHMJLFGOE.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this.GIFHNBCEBEL.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pTVar4 = TableManager.Instance;
                pTVar5 = TableManager.Instance;
                auStack_1d0_4 = pTVar5.GetGoodsTable(LJDDCBCBPLE.mType);
            }
            var GStack_258_2 = pTVar4.GetCommonRscInfo(auStack_1d0_4.mResourceID);
            pUVar13 = this.PIFAGFFNMCF;
            pUVar6 = UIUtilityClass.LoadAtlas(GStack_258_2.mRsc1);
            pUVar13.atlas = pUVar6;
            this.PIFAGFFNMCF.spriteName = GStack_258_2.mRsc1_Sprite;
            pUVar10 = this.GIFKONNLIDJ;
            pSVar8 = UtilityClass.StrFormat("x{0}", NLMOPKPKLFN);
            if ((pUVar10) != (null))
            {
                pUVar10.text = pSVar8;
                return;
            }
            return;
        }
    }

    public override void Awake()
    {
        UserInfo pPVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        GameObject pGVar6;
        UIGrid pUVar7;
        List<SetDayRewardGroup> this_00;
        Transform value;
        SetDayRewardGroup item;
        GameObject pUVar9;
        UIGrid pUVar10;
        List<EventDelegate> pLVar11;
        int iVar14;
        Vector3 VVar15;
        Quaternion value_00;
        SpecialAttendanceRewardObj GStack_a0;

        base.Awake();
        pPVar1 = UserInfo.Instance;
        GStack_a0 = pPVar1.mSpecialAttendanceObjList[0];
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Top/Label_User");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.MHIKJNKBMPE = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("event_speciallogin_01");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Login_Special_Popup_Btn_Ok/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_List_Return");
        pGVar6 = pTVar2.gameObject;
        this.IAMPFOKCBIJ = pGVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_List_Return/Grid");
        pUVar7 = pTVar2.GetComponent<UIGrid>();
        this.MENOGHPGLEG = pUVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_List_Return/Grid/Bar00");
        pGVar6 = pTVar2.gameObject;
        this.PPKDKONCJNG = pGVar6;
        pTVar2 = this.IAMPFOKCBIJ.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("event_speciallogin_13");
        pUVar3.text = pSVar5;
        this_00 = new();
        this.DBACGJINJMK = this_00;
        pUVar9 = this.PPKDKONCJNG;
        iVar14 = 7;
        do
        {
            pUVar9 = GameObject.Instantiate<GameObject>(pUVar9);
            pTVar2 = pUVar9.transform;
            value = this.MENOGHPGLEG.transform;
            pTVar2.parent = value;
            pTVar2 = pUVar9.transform;
            VVar15 = Vector3.one;
            pTVar2.localScale = VVar15;
            pTVar2 = pUVar9.transform;
            VVar15 = Vector3.zero;
            pTVar2.localPosition = VVar15;
            pTVar2 = pUVar9.transform;
            value_00 = Quaternion.identity;
            pTVar2.localRotation = value_00;
            item = pUVar9.AddComponent<SetDayRewardGroup>();
            this.DBACGJINJMK.Add(item);
            pUVar9 = this.PPKDKONCJNG;
            iVar14 = (iVar14) + (-(1));
        } while ((iVar14) != (0));
        UtilityClass.SetActiveSafe(pUVar9, false);
        pUVar10 = this.MENOGHPGLEG;
        pUVar10.Reposition();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Login_Special_Popup_Btn_Ok");
        var pUVar7_1 = pTVar2.GetComponent<UIButton>();
        pLVar11 = pUVar7_1.onClick;
        EventDelegate.Set(pLVar11, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Login_Special_Popup);
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Login_Special_Popup_Btn_Exit");
        pUVar7_1 = pTVar2.GetComponent<UIButton>();
        pLVar11 = pUVar7_1.onClick;
        EventDelegate.Set(pLVar11, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Login_Special_Popup);
            return;
        });
        pPVar1 = UserInfo.Instance;
        this.InitRewards(pPVar1.mSpecialAttendanceObjList);
        return;
    }


    public override void UpdateTarget()
    {
        UserInfo pPVar1;

        pPVar1 = UserInfo.Instance;
        this.InitRewards(pPVar1.mSpecialAttendanceObjList);
        return;
    }


    public override void CustomBackFunction()
    {
        bool bVar2;
        TableManager pTVar3;
        UIManager pUVar4;
        UI_Popup_Update this_00;
        string OEFKFMBJIHA;

        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsNewApp();
        if (bVar2)
        {
            pUVar4 = UIManager.Instance;
            this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Update) as UI_Popup_Update;
            pTVar3 = TableManager.Instance;
            OEFKFMBJIHA = pTVar3.GetFindNewPatchDesId();
            this_00.Init(OEFKFMBJIHA, null);
        }
        pUVar4 = UIManager.Instance;
        if ((pUVar4) != (null))
        {
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Login_Special_Popup);
            return;
        }
    }

    public void InitRewards(List<SpecialAttendanceRewardObj> PBAEJJNBHPC)
    {
        string ppSVar1;
        int index;
        int iVar2;
        TableManager pTVar3;
        List<SpecialMissionStr> this_00;
        SetDayRewardGroup pUVar4;
        UI_Login_Special_Popup.eSTATE FIBLPHIFJJN;
        UILabel this_01;
        int NDHDPAFBIAI;
        string pSVar5;

        var auStack_a8 = PBAEJJNBHPC[0];
        this_01 = this.MHIKJNKBMPE;
        ppSVar1 = "event_speciallogin_02";
        if ((auStack_a8.mUserType) != (0x3f4))
        {
            ppSVar1 = "event_speciallogin_03";
        }
        pSVar5 = ppSVar1;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription(pSVar5);
        this_01.text = pSVar5;
        pTVar3 = TableManager.Instance;
        auStack_a8 = PBAEJJNBHPC[0];
        this_00 = pTVar3.GetSpecialMissionTable(auStack_a8.mUserType);
        FIBLPHIFJJN = eSTATE.NONE;
        NDHDPAFBIAI = 1;
        while (true)
        {
            index = (NDHDPAFBIAI) + (-(1));
            iVar2 = this.DBACGJINJMK.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pUVar4 = this.DBACGJINJMK[index];
            var auStack_a8_1 = this_00[index];
            pUVar4.Init(auStack_a8_1.mPackageId, NDHDPAFBIAI);
            iVar2 = PBAEJJNBHPC.Count;
            if ((index) < (iVar2))
            {
                auStack_a8 = PBAEJJNBHPC[index];
                if ((NDHDPAFBIAI) == (auStack_a8.mAttandanceDay))
                {
                    auStack_a8 = PBAEJJNBHPC[index];
                    FIBLPHIFJJN = eSTATE.CAN;
                    if ((auStack_a8.mRewardId) != (0))
                    {
                        FIBLPHIFJJN = eSTATE.TAKEN;
                    }
                }
            }
            else
            {
                FIBLPHIFJJN = eSTATE.NONE;
            }
            if ((this.DBACGJINJMK) == (null))
            {
                break;
            }
            pUVar4 = this.DBACGJINJMK[index];
            pUVar4.Set(FIBLPHIFJJN);
            NDHDPAFBIAI = (NDHDPAFBIAI) + (1);
        }
    }
}