using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_WorldBoss_Attack_RewardPopup : BaseSubUI
{
    private UIGrid JGCHLIGPICL;
    private List<UIGrid> PKABAKJBLDP;
    private readonly int KKLGDOCKJNA;

    public class Equip : MonoBehaviour
    {
        private UISprite ELBIEHFFNCN;
        private UISprite[] MCAHEPGLOOO;
        private UISprite ADPGKHJFOIO;
        private UISprite KHMNBGHIMDF;
        private readonly int EJINCIKABAJ;

        public void Init()
        {
            bool bVar1;
            Transform pTVar2;
            UISprite pUVar3;
            UISprite[] pUVar4;
            string n;
            int uVar7;
            int uStack_54;

            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("SetIcon");
            pUVar3 = pTVar2.GetComponent<UISprite>();
            this.ELBIEHFFNCN = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Portrait");
            pUVar3 = pTVar2.GetComponent<UISprite>();
            this.ADPGKHJFOIO = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("GradeGroup");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pUVar4 = new UISprite[6];
                this.MCAHEPGLOOO = pUVar4;
                uVar7 = 0;
                while (true)
                {
                    if ((pUVar4.Length) <= (uVar7))
                    {
                        break;
                    }
                    pUVar4 = this.MCAHEPGLOOO;
                    pTVar2 = this.transform;
                    uStack_54 = uVar7;
                    n = UtilityClass.StrFormat("GradeGroup/Grade{0}", uStack_54);
                    pTVar2 = pTVar2.Find(n);
                    pUVar3 = pTVar2.GetComponent<UISprite>();
                    pUVar4[uVar7] = pUVar3;
                    pUVar4 = this.MCAHEPGLOOO;
                    uVar7 = (uVar7) + (1);
                }
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Portrait/Img_Class");
                pUVar3 = pTVar2.GetComponent<UISprite>();
                this.KHMNBGHIMDF = pUVar3;
            }
            return;
        }

        public void Show(bool EHBAEIFKANF)
        {
            GameObject BGPFPBHEKJL;
            BGPFPBHEKJL = this.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
            return;
        }

        public Equip()
        {
            this.EJINCIKABAJ = 4;
            return;
        }

        public void SetData(EquipmentObj DKEENLDPPDI)
        {
            int BONFCMBAJPH;
            string LNENGBAHBKI;
            TableManager pTVar5;
            UIAtlas LNENGBAHBKI_00;
            int[] pIVar6;
            UISprite pUVar7;
            CommonRscStr GStack_b0;
            ItemTableStr GStack_90;

            this.Show(true);
            var uVar3 = DKEENLDPPDI.Equals(new EquipmentObj());
            pUVar7 = this.KHMNBGHIMDF;
            if (!uVar3)
            {
                pIVar6 = DKEENLDPPDI.mSub_opt_value_list;
                GStack_b0.mRsc1_Sprite = UIUtilityClass.GetSpriteName_EquipBackground(pIVar6.Length);
            }
            else
            {
                BONFCMBAJPH = this.EJINCIKABAJ;
                LNENGBAHBKI = UIUtilityClass.GetSpriteName_EquipBackground(BONFCMBAJPH);
                pUVar7.spriteName = LNENGBAHBKI;
                pTVar5 = TableManager.Instance;
                GStack_90 = pTVar5.GetItemInfo(UIUtilityClass.WORLD_BOSS_ATTACK_COMMON_EQUIP);
                pTVar5 = TableManager.Instance;
                GStack_b0 = pTVar5.GetCommonRscInfo(GStack_90.mCommonRscTableId);
                pUVar7 = this.ADPGKHJFOIO;
                LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(GStack_b0.mRsc1);
                pUVar7.atlas = LNENGBAHBKI_00;
                pUVar7 = this.ADPGKHJFOIO;
            }
            pUVar7.spriteName = GStack_b0.mRsc1_Sprite;
            return;
        }
    }

    public class Slot : MonoBehaviour
    {
        private GameObject DMMFELOBPHN;
        private UISprite MDCEIFPBLPD;
        private UILabel AANOLOCJADB;
        private UIEventTrigger JOEABCEBOLH;
        private UI_PortraitInfo BNLKLGBLHPN;
        private UIEventTrigger EMABBPKCADG;
        private Equip HHDCLGBKOLN;
        private UIEventTrigger BKCEDLLMGPN;

        public void Awake()
        {
            bool bVar1;
            Transform pTVar2;
            GameObject pGVar3;
            UISprite pUVar4;
            UILabel this_00;
            UIEventTrigger pUVar5;
            UI_PortraitInfo this_01;
            Equip this_02;

            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Fx_Light");
            pGVar3 = pTVar2.gameObject;
            this.DMMFELOBPHN = pGVar3;
            pGVar3.SetActive(false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Item/Item");
            pUVar4 = pTVar2.GetComponent<UISprite>();
            this.MDCEIFPBLPD = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Item/Num");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Item/Num");
                this_00 = pTVar2.GetComponent<UILabel>();
                this.AANOLOCJADB = this_00;
                pGVar3 = this_00.gameObject;
                pGVar3.SetActive(false);
            }
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Item");
            pUVar5 = pTVar2.GetComponent<UIEventTrigger>();
            this.JOEABCEBOLH = pUVar5;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Char");
            pGVar3 = pTVar2.gameObject;
            this_01 = pGVar3.AddComponent<UI_PortraitInfo>();
            this.BNLKLGBLHPN = this_01;
            this_01.Init();
            pTVar2 = this.BNLKLGBLHPN.transform;
            pUVar5 = pTVar2.GetComponent<UIEventTrigger>();
            this.EMABBPKCADG = pUVar5;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Equip");
            pGVar3 = pTVar2.gameObject;
            this_02 = pGVar3.AddComponent<Equip>();
            this.HHDCLGBKOLN = this_02;
            this_02.Init();
            pTVar2 = this.HHDCLGBKOLN.transform;
            pUVar5 = pTVar2.GetComponent<UIEventTrigger>();
            this.BKCEDLLMGPN = pUVar5;
            return;
        }

        public void FxActive(bool ALFACNADOGJ)
        {
            this.DMMFELOBPHN.SetActive(ALFACNADOGJ);
            return;
        }

        public void SetCommonEquip()
        {
            bool bVar1;
            GameObject pGVar2;
            TableManager pTVar3;
            UIAtlas LNENGBAHBKI;
            List<EventDelegate> GKMEFHBPPKM;
            UILabel x;
            UISprite this_02;
            CommonRscStr GStack_b0;
            ItemTableStr GStack_90;

            pGVar2 = this.BNLKLGBLHPN.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.HHDCLGBKOLN.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.JOEABCEBOLH.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pTVar3 = TableManager.Instance;
            GStack_90 = pTVar3.GetItemInfo(UIUtilityClass.WORLD_BOSS_ATTACK_COMMON_EQUIP);
            var item = GStack_90;
            pTVar3 = TableManager.Instance;
            GStack_b0 = pTVar3.GetCommonRscInfo(item.mCommonRscTableId);
            this_02 = this.MDCEIFPBLPD;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_b0.mRsc1);
            this_02.atlas = LNENGBAHBKI;
            this.MDCEIFPBLPD.spriteName = GStack_b0.mRsc1_Sprite;
            x = this.AANOLOCJADB;
            bVar1 = x != null;
            if (bVar1)
            {
                pGVar2 = this.AANOLOCJADB.gameObject;
                pGVar2.SetActive(false);
            }
            GKMEFHBPPKM = this.JOEABCEBOLH.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                UIManager this_00;
                UI_Common_MaterialTooltip this_01;
                ItemTableStr GStack_c0;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                var auStack_70 = item;
                GStack_c0 = auStack_70;
                this_01.SetData(GStack_c0);
                this_01.SetActiveTotalCount(false);
                return;
            });
            return;
        }

        public void Set(RewardItemObj BGPFPBHEKJL)
        {
            bool bVar2;
            GameObject pGVar3;
            TableManager pTVar4;
            UIAtlas pUVar6;
            string pSVar7;
            Equip this_02;
            UI_PortraitInfo this_03;
            List<EventDelegate> pLVar9;
            List<RewardItemObj.Item> pLVar10;
            UILabel pUVar11;
            UISprite pUVar12;
            EquipmentObj GStack_608;

            var obj = BGPFPBHEKJL;
            pGVar3 = this.BNLKLGBLHPN.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.HHDCLGBKOLN.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.JOEABCEBOLH.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            var cVar1 = obj.mItemType;
            if ((cVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
            {
                pGVar3 = this.HHDCLGBKOLN.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pTVar4 = TableManager.Instance;
                pLVar10 = obj.mReward_item_obj_list;
                var GStack_2c0 = pLVar10[0];
                var auStack_4b8 = pTVar4.GetEquipmentMainTable(GStack_2c0.mEquipObj.mID);
                var tbEquip = auStack_4b8;
                this_02 = this.HHDCLGBKOLN;
                pLVar10 = obj.mReward_item_obj_list;
                var auStack_3f8 = pLVar10[0];
                var auStack_5c0 = auStack_3f8.mEquipObj;
                GStack_608 = auStack_5c0;
                this_02.SetData(GStack_608);
                pLVar9 = this.BKCEDLLMGPN.onClick;
                EventDelegate.Set(pLVar9, () =>
                {
                    EQUIPMENT_TYPE iVar1;
                    UIManager pUVar3;
                    UI_Popup_Equip_Result this_00;
                    List<RewardItemObj.Item> pLVar7;
                    EquipmentObj GStack_3c0;
                    EquipmentObj GStack_1f8;

                    iVar1 = tbEquip.mEquipmentType;
                    if ((iVar1) == EQUIPMENT_TYPE.RELIC)
                    {
                        pUVar3 = UIManager.Instance;
                        var this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Relic_Result) as UI_Popup_Relic_Result;
                        pLVar7 = obj.mReward_item_obj_list;
                        var auStack_330 = pLVar7[0];
                        GStack_3c0 = auStack_330.mEquipObj;
                        this_01.Init(GStack_3c0, null);
                    }
                    else if (iVar1 == EQUIPMENT_TYPE.EQUIP)
                    {
                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result) as UI_Popup_Equip_Result;
                        pLVar7 = obj.mReward_item_obj_list;
                        var auStack_168 = pLVar7[0];
                        GStack_1f8 = auStack_168.mEquipObj;
                        this_00.Init(GStack_1f8, null, 0, null, false);
                    }
                    return;
                });
            }
            else if (cVar1 == EGAME_GOODS_TYPE.ITEM)
            {
                pGVar3 = this.JOEABCEBOLH.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pTVar4 = TableManager.Instance;
                var GStack_2c0 = obj.mReward_item_obj_list[0];
                var auStack_3f8 = pTVar4.GetItemInfo(GStack_2c0.mItemObj.mId);
                var item = auStack_3f8;
                pTVar4 = TableManager.Instance;
                var auStack_4b8 = pTVar4.GetCommonRscInfo(item.mCommonRscTableId);
                pUVar12 = this.MDCEIFPBLPD;
                pUVar6 = UIUtilityClass.LoadAtlas(auStack_4b8.mRsc1);
                pUVar12.atlas = pUVar6;
                this.MDCEIFPBLPD.spriteName = auStack_4b8.mRsc1_Sprite;
                pUVar11 = this.AANOLOCJADB;
                bVar2 = pUVar11 != null;
                if (bVar2)
                {
                    pUVar11 = this.AANOLOCJADB;
                    GStack_2c0 = obj.mReward_item_obj_list[0];
                    var auStack_188 = GStack_2c0;
                    pSVar7 = Inlined.FUN_024e6208(auStack_188.mItemObj.mCount, "N0");
                    pUVar11.text = pSVar7;
                    pGVar3 = this.AANOLOCJADB.gameObject;
                    var auStack_3f8_00 = obj.mReward_item_obj_list[0];
                    pGVar3.SetActive((0) < (auStack_3f8_00.mItemObj.mCount));
                }
                pLVar9 = this.JOEABCEBOLH.onClick;
                EventDelegate.Set(pLVar9, () =>
                {
                    UIManager this_00;
                    UI_Common_MaterialTooltip this_01;
                    ItemTableStr GStack_c8;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                    var auStack_78 = item;
                    GStack_c8 = auStack_78;
                    this_01.SetData(GStack_c8);
                    return;
                });
            }
            else
            {
                if ((cVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pGVar3 = this.BNLKLGBLHPN.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pTVar4 = TableManager.Instance;
                    var GStack_2c0_00 = obj.mReward_item_obj_list[0];
                    var auStack_3f8_00 = pTVar4.GetCharacterTable(GStack_2c0_00.mCharObj.mID);
                    this_03 = this.BNLKLGBLHPN;
                    var auStack_3f8_01 = obj.mReward_item_obj_list[0];
                    var auStack_4b8 = auStack_3f8_01;
                    var GStack_578 = auStack_4b8;
                    this_03.SetData(GStack_578.mCharObj, EPARTY_TYPE.USER, null);
                    this.BNLKLGBLHPN.SetEnabledLevel(false);
                    pLVar9 = this.EMABBPKCADG.onClick;
                    EventDelegate.Set(pLVar9, () =>
                    {
                        UIManager this_00;
                        UI_Popup_PlayerInfo this_01;
                        List<RewardItemObj.Item> this_02;

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                        this_02 = obj.mReward_item_obj_list;
                        var auStack_188 = this_02[0];
                        this_01.Init(auStack_188.mCharObj.mID, auStack_188.mCharObj.mLevel, false, auStack_188.mCharObj);
                        return;
                    });
                    pLVar9 = this.EMABBPKCADG.onRelease;
                    EventDelegate.Set(pLVar9, this.StopAllCoroutines);
                    return;
                }
                pGVar3 = this.JOEABCEBOLH.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pTVar4 = TableManager.Instance;
                var GStack_2c0 = pTVar4.GetGoodsTable(obj.mItemType);
                var goodsTable = GStack_2c0;
                pTVar4 = TableManager.Instance;
                var auStack_3f8 = pTVar4.GetCommonRscInfo(goodsTable.mResourceID);
                pUVar12 = this.MDCEIFPBLPD;
                pUVar6 = UIUtilityClass.LoadAtlas(auStack_3f8.mRsc1);
                pUVar12.atlas = pUVar6;
                this.MDCEIFPBLPD.spriteName = auStack_3f8.mRsc1_Sprite;
                pUVar11 = this.AANOLOCJADB;
                bVar2 = pUVar11 != null;
                if (bVar2)
                {
                    pUVar11 = this.AANOLOCJADB;
                    var auStack_188 = obj.mReward_item_obj_list[0];
                    pSVar7 = Inlined.FUN_024e6208(auStack_188.mItemObj.mCount, "N0");
                    pUVar11.text = pSVar7;
                    pGVar3 = this.AANOLOCJADB.gameObject;
                    auStack_188 = obj.mReward_item_obj_list[0];
                    pGVar3.SetActive((0) < (auStack_188.mItemObj.mCount));
                }
                pLVar9 = this.JOEABCEBOLH.onClick;
                EventDelegate.Set(pLVar9, () =>
                {
                    UIManager this_00;
                    UI_Common_MaterialTooltip this_01;
                    GoodsStr GStack_b8;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                    var auStack_70 = goodsTable;
                    GStack_b8 = auStack_70;
                    this_01.SetData_1(GStack_b8);
                    return;
                });
            }
            return;
        }
    }

    public override void Awake()
    {
        int iVar1;
        bool bVar3;
        int iVar4;
        Transform pTVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        Transform pTVar9;
        GameObject pUVar11;
        List<RewardItemObj> pLVar13;
        List<UIGrid> this_01;
        TableManager this_02;
        GameObject pUVar15;
        GameObject pGVar16;
        Transform value;
        Slot pUVar17;
        List<EventDelegate> GKMEFHBPPKM;
        UIGrid pUVar19;
        int iVar20;
        int index;
        int iVar21;
        RewardItemObj GVar22;
        PackageStr GVar23;
        Vector3 VVar24;
        InnerPackageDataStr GStack_220;
        ItemTableStr GStack_208;
        RewardItemObj.Item GStack_1b8;
        int iStack_74;
        bool bVar2;

        base.Awake();
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Title");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("cronous_tower_txt_06");
        pUVar6.text = pSVar8;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_List_Reward01");
        pTVar9 = pTVar5.Find("Label_Item");
        pUVar6 = pTVar9.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("worldboss_attack_0006");
        pUVar6.text = pSVar8;
        pTVar9 = pTVar5.Find("List/Grid");
        var pUVar10 = pTVar9.GetComponent<UIGrid>();
        this.JGCHLIGPICL = pUVar10;
        pTVar5 = pTVar5.Find("List/Slot");
        pUVar11 = pTVar5.gameObject;
        var pAVar12 = WorldBossAttackManager.Instance;
        iVar4 = pAVar12.mWorldBossAttackTable.mJoinReward;
        pLVar13 = UIUtilityClass.GetRewardItemObjList(iVar4);
        var this_00 = new List<EGAME_GOODS_TYPE>();
        iVar20 = 0;
        while (true)
        {
            iVar4 = pLVar13.Count;
            if ((iVar4) <= (iVar20))
            {
                break;
            }
            GVar22 = pLVar13[iVar20];
            bVar3 = this_00.Contains(GVar22.mItemType);
            if (!(bVar3))
            {
                GVar22 = pLVar13[iVar20];
                this_00.Add(GVar22.mItemType);
                pUVar15 = GameObject.Instantiate<GameObject>(pUVar11);
                pTVar5 = pUVar15.transform;
                pGVar16 = this.JGCHLIGPICL.gameObject;
                pTVar9 = pGVar16.transform;
                pTVar5.parent = pTVar9;
                pTVar5 = pUVar15.transform;
                VVar24 = Vector3.one;
                pTVar5.localScale = VVar24;
                pUVar17 = pUVar15.AddComponent<Slot>();
                GVar22 = pLVar13[iVar20];
                pUVar17.Set(GVar22);
                if ((iVar20) == (0))
                {
                    pUVar17.FxActive(true);
                }
            }
            iVar20 = (iVar20) + (1);
        }
        pUVar19 = this.JGCHLIGPICL;
        pUVar19.Reposition();
        UtilityClass.SetActiveSafe(pUVar11, false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_List_Reward02");
        pTVar9 = pTVar5.Find("Label_Item");
        pUVar6 = pTVar9.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("worldboss_attack_0007");
        pUVar6.text = pSVar8;
        this_01 = new();
        this.PKABAKJBLDP = this_01;
        if ((this.KKLGDOCKJNA) < (1))
        {
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Btn_Exit");
            var pUVar10_00 = pTVar5.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar10_00.onClick;
            EventDelegate.Add(GKMEFHBPPKM, () =>
            {
                UIManager pUVar1;

                pUVar1 = UIManager.Instance;
                pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                pUVar1 = UIManager.Instance;
                pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_WorldBoss_Attack_RewardPopup);
                return;
            });
            return;
        }
        iVar20 = 0;
        do
        {
            iVar1 = (iVar20) + (1);
            iStack_74 = iVar1;
            pSVar8 = UtilityClass.StrFormat("List0{0}/Grid", iStack_74);
            pTVar9 = pTVar5.Find(pSVar8);
            pUVar10 = pTVar9.GetComponent<UIGrid>();
            this_01.Add(pUVar10);
            var pDVar14 = this.PKABAKJBLDP[iVar20];
            pTVar9 = pDVar14.transform;
            pTVar9 = pTVar9.parent;
            pTVar9 = pTVar9.Find("Slot");
            pUVar11 = pTVar9.gameObject;
            pTVar7 = TableManager.Instance;
            this_02 = TableManager.Instance;
            pAVar12 = WorldBossAttackManager.Instance;
            iVar4 = pAVar12.mWorldBossAttackTable.mClearRewardList[iVar20];
            pLVar13 = UIUtilityClass.GetRewardItemObjList(iVar4);
            GVar22 = pLVar13[0];
            GStack_1b8 = GVar22.mReward_item_obj_list[0];
            GStack_208 = this_02.GetItemInfo(GStack_1b8.mItemObj.mId);
            GVar23 = pTVar7.GetPackageTable(GStack_208.mPackageId);
            GStack_220 = GVar23.mRewards[0];
            pLVar13 = UIUtilityClass.GetRewardItemObjList(GStack_220.mRewardTableID);
            index = 0;
            iVar21 = 0;
            while (true)
            {
                iVar4 = pLVar13.Count;
                if ((iVar4) <= (index))
                {
                    break;
                }
                GVar22 = pLVar13[index];
                if (GVar22.mItemType == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    iVar21 = (iVar21) + (1);
                    if ((iVar21) < (2))
                    {
                        bVar2 = true;
                        pUVar15 = Instantiate<GameObject>(pUVar11);
                        pTVar9 = pUVar15.transform;
                        pDVar14 = this.PKABAKJBLDP[iVar20];
                        pGVar16 = pDVar14.gameObject;
                        value = pGVar16.transform;
                        pTVar9.parent = value;
                        pTVar9 = pUVar15.transform;
                        VVar24 = Vector3.one;
                        pTVar9.localScale = VVar24;
                        pUVar17 = pUVar15.AddComponent<Slot>();
                        if ((bVar2) && ((iVar21) == (1)))
                        {
                            pUVar17.SetCommonEquip();
                        }
                        else
                        {
                            GVar22 = pLVar13[index];
                            pUVar17.Set(GVar22);
                        }
                        if ((index) == (0))
                        {
                            pUVar17.FxActive(true);
                        }
                    }
                }
                else
                {
                    bVar2 = false;
                    pUVar15 = Instantiate<GameObject>(pUVar11);
                    pTVar9 = pUVar15.transform;
                    pDVar14 = this.PKABAKJBLDP[iVar20];
                    pGVar16 = pDVar14.gameObject;
                    value = pGVar16.transform;
                    pTVar9.parent = value;
                    pTVar9 = pUVar15.transform;
                    VVar24 = Vector3.one;
                    pTVar9.localScale = VVar24;
                    pUVar17 = pUVar15.AddComponent<Slot>();
                    if ((bVar2) && ((iVar21) == (1)))
                    {
                        pUVar17.SetCommonEquip();
                    }
                    else
                    {
                        GVar22 = pLVar13[index];
                        pUVar17.Set(GVar22);
                    }
                    if ((index) == (0))
                    {
                        pUVar17.FxActive(true);
                    }
                }
                index = (index) + (1);
            }
            pDVar14 = this.PKABAKJBLDP[iVar20];
            pDVar14.Reposition();
            UtilityClass.SetActiveSafe(pUVar11, false);
            if ((this.KKLGDOCKJNA) <= (iVar1))
            {
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("Btn_Exit");
                var pUVar10_00 = pTVar5.GetComponent<UIButton>();
                GKMEFHBPPKM = pUVar10_00.onClick;
                EventDelegate.Add(GKMEFHBPPKM, () =>
                {
                    UIManager pUVar1;

                    pUVar1 = UIManager.Instance;
                    pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    pUVar1 = UIManager.Instance;
                    pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_WorldBoss_Attack_RewardPopup);
                    return;
                });
                return;
            }
            this_01 = this.PKABAKJBLDP;
            iVar20 = iVar1;
        } while (true);
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public UI_WorldBoss_Attack_RewardPopup()
    {
        this.KKLGDOCKJNA = 3;
        return;
    }

    public void ClickBack()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_WorldBoss_Attack_RewardPopup);
        return;
    }

}