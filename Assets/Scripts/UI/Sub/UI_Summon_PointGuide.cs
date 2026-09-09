using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Summon_PointGuide : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private List<SlotData> ADDKAAINAKP;

    private class SlotData
    {
        public string rscName;
        public string name;
        public int point;
        public int order;
    }

    private class Slot : MonoBehaviour
    {
        private UILabel HMGMLAPEKHK;
        private UILabel ELCLEEAKBDP;
        private GameObject[] MKMBANNMHFF;
        private UISprite[] BLEEMFCEGPH;
        private UIGrid KNLGJKILICE;

        public void Awake()
        {
            Transform pTVar1;
            Transform pTVar2;
            UILabel pUVar3;
            GameObject[] pGVar4;
            GameObject pGVar5;
            UISprite[] pUVar8;
            UISprite pUVar9;
            UIGrid pUVar10;

            pTVar1 = this.transform;
            pTVar2 = pTVar1.Find("Label_Text");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.HMGMLAPEKHK = pUVar3;
            pTVar2 = pTVar1.Find("Label_Point");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.ELCLEEAKBDP = pUVar3;
            pGVar4 = new GameObject[2];
            pTVar2 = pTVar1.Find("Grid/Icon1");
            pGVar5 = pTVar2.gameObject;
            pGVar4[0] = pGVar5;
            pTVar2 = pTVar1.Find("Grid/Icon2");
            pGVar5 = pTVar2.gameObject;
            pGVar4[1] = pGVar5;
            this.MKMBANNMHFF = pGVar4;
            pUVar8 = new UISprite[2];
            pGVar4 = this.MKMBANNMHFF;
            pTVar2 = pGVar4[0].transform;
            pTVar2 = pTVar2.Find("Item");
            pUVar9 = pTVar2.GetComponent<UISprite>();
            pUVar8[0] = pUVar9;
            pGVar4 = this.MKMBANNMHFF;
            if ((pGVar4) != (null))
            {
                pTVar2 = pGVar4[1].transform;
                pTVar2 = pTVar2.Find("Item");
                if ((pTVar2) != (null))
                {
                    pUVar9 = pTVar2.GetComponent<UISprite>();
                    pUVar8[1] = pUVar9;
                    this.BLEEMFCEGPH = pUVar8;
                    if ((pTVar1) != (null))
                    {
                        pTVar1 = pTVar1.Find("Grid");
                        if ((pTVar1) != (null))
                        {
                            pUVar10 = pTVar1.GetComponent<UIGrid>();
                            this.KNLGJKILICE = pUVar10;
                            return;
                        }
                    }
                }
            }
        }

        public void Set(SlotData[] NPCGMCIPLPE)
        {
            TableManager pTVar2;
            UIAtlas LNENGBAHBKI;
            UIGrid pUVar3;
            UILabel pUVar4;
            GameObject[] pGVar5;
            string pSVar6;
            string pSVar7;
            UISprite[] pUVar8;
            UISprite this_00;
            uint uVar10;
            int iStack_80;
            string pSStack_78;
            string pSStack_70;

            var piVar9 = NPCGMCIPLPE.Length;
            pUVar4 = this.HMGMLAPEKHK;
            pSVar6 = NPCGMCIPLPE[0].name;
            if ((piVar9) == (2))
            {
                pSVar7 = NPCGMCIPLPE[1].name;
                pSVar6 = UtilityClass.StrFormat("<{0}>,<{1}>", pSVar6, pSVar7);
            }
            else
            {
                pSVar6 = UtilityClass.StrFormat("<{0}>", pSVar6);
            }
            pUVar4.text = pSVar6;
            pUVar4 = this.ELCLEEAKBDP;
            pTVar2 = TableManager.Instance;
            pSVar6 = pTVar2.GetDescription("summon_point_10");
            iStack_80 = NPCGMCIPLPE[0].point;
            pSVar6 = UtilityClass.StrFormat(pSVar6, iStack_80);
            pUVar4.text = pSVar6;
            pGVar5 = this.MKMBANNMHFF;
            UtilityClass.SetActiveSafe(pGVar5[1], (1) < (piVar9));
            if ((0) < (piVar9))
            {
                uVar10 = 0;
                do
                {
                    pTVar2 = TableManager.Instance;
                    var iStack_80_1 = pTVar2.GetCommonRscInfoByKey(NPCGMCIPLPE[uVar10].rscName);
                    pSVar7 = iStack_80_1.mRsc1_Sprite;
                    pSVar6 = iStack_80_1.mRsc1;
                    pUVar8 = this.BLEEMFCEGPH;
                    this_00 = pUVar8[uVar10];
                    LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar6);
                    this_00.atlas = LNENGBAHBKI;
                    pUVar8 = this.BLEEMFCEGPH;
                    pUVar8[uVar10].spriteName = pSVar7;
                    uVar10 = (uVar10) + (1);
                } while ((uVar10) < (piVar9));
            }
            pUVar3 = this.KNLGJKILICE;
            pUVar3.Reposition();
            return;
        }
    }

    public override void Awake()
    {
        int NFCBLLCLGHM;
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UI_UPGridReuse pUVar6;
        Callback this_01;
        List<EventDelegate> GKMEFHBPPKM;
        UI_UPGridReuse this_02;

        base.Awake();
        pTVar1 = this.transform;
        pTVar2 = pTVar1.Find("Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("summon_point_01");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("Group_Top/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("summon_point_02");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("Group_Reward_Info/Group_Reward_Info_Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleresult_0005");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("Group_Reward_Info/Base/Label_Text_ItemName");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("goods_27");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("Group_Reward_Info/Base/Label_Text_Description");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("goods_description_27");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("Group_List_Info/Group_List_Info_Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("summon_point_09");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("Group_List_Info/Scroll View/Grid");
        pUVar6 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar6;
        pUVar6.InitSlots<Slot>(this.InitSlot);
        this.InitData();
        this_02 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.ADDKAAINAKP.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        pTVar1 = pTVar1.Find("Btn_Exit");
        var pUVar6_1 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar6_1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
        return;
    }


    public UI_Summon_PointGuide()
    {
        List<SlotData> this_00;

        this_00 = new();
        this.ADDKAAINAKP = this_00;
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_PointGuide);
        return;
    }

    public void InitData()
    {
        int iVar2;
        string pSVar3;
        bool bVar4;
        TableManager pTVar5;
        Dictionary<int, SummonInfoStr> this_00;
        bool uVar6;
        string pSVar7;
        List<SlotData> this_04;
        List<SlotData> pLVar9;
        SlotData this_02;

        pTVar5 = TableManager.Instance;
        this_00 = pTVar5.GetSummonTableInfo();
        var DStack_288 = this_00.GetEnumerator();
        var auStack_120 = DStack_288;
        uVar6 = auStack_120.MoveNext();
        if (uVar6)
        {
            do
            {
                var auStack_1c8 = auStack_120.Current;
                var auStack_328 = auStack_1c8.Value;
                pSVar3 = auStack_328.mPointRsc;
                pSVar7 = auStack_328.mPointTitle;
                iVar2 = auStack_328.mPoint;
                var uVar1 = auStack_328.mOrder;
                if ((((0) < (auStack_328.mPoint)) && !string.IsNullOrEmpty(auStack_328.mPointRsc) && !string.IsNullOrEmpty(pSVar7)))
                {
                    this_02 = new();
                    this_02.rscName = pSVar3;
                    pTVar5 = TableManager.Instance;
                    pSVar7 = pTVar5.GetDescription(pSVar7);
                    this_02.name = pSVar7;
                    this_02.point = iVar2;
                    this_02.order = uVar1;
                    var data = this_02;
                    pLVar9 = this.ADDKAAINAKP;
                    bVar4 = pLVar9.Exists((LGMPNDOONNL) => LGMPNDOONNL.name.Equals(data.name));
                    if (!(bVar4))
                    {
                        pLVar9 = this.ADDKAAINAKP;
                        pLVar9.Add(data);
                    }
                }
                uVar6 = auStack_120.MoveNext();
            } while (uVar6);
        }
        this_04 = this.ADDKAAINAKP;
        this_04.Sort((SlotData LGMPNDOONNL, SlotData OAFDACCHLCL) =>
        {
            int iVar1;
            iVar1 = Inlined.FUN_024e6118(OAFDACCHLCL.point, LGMPNDOONNL.point);
            return iVar1;
        });
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        Slot this_00;
        SlotData[] NPCGMCIPLPE;
        SlotData pUVar1;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        NPCGMCIPLPE = new SlotData[1];
        pUVar1 = this.ADDKAAINAKP[IDMNGAEOCBB];
        NPCGMCIPLPE[0] = pUVar1;
        if ((this_00) != (null))
        {
            this_00.Set(NPCGMCIPLPE);
            return;
        }
    }

}