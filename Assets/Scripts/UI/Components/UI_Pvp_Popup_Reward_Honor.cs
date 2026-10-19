using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Pvp_Popup_Reward_Honor : MonoBehaviour
{
    private List<Data> FLLIHNPKMPI;
    private UI_UPGridReuse OKANNJAGFLH;

    public class Slot : MonoBehaviour
    {
        private UILabel LJGPIBIDCMC;
        private UILabel ELCLEEAKBDP;
        private UISprite PHLKOKIHKLC;

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            UISprite pUVar3;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("0/Label_Grade");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Box/Label_Point");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.ELCLEEAKBDP = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("0");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.PHLKOKIHKLC = pUVar3;
            return;
        }

        public void SetData(Data HHHAAPFAKPI)
        {
            string pSVar1;
            UISprite this_00;
            UILabel this_01;

            this.LJGPIBIDCMC.text = HHHAAPFAKPI.mName;
            this_01 = this.ELCLEEAKBDP;
            pSVar1 = Inlined.FUN_024e6208(HHHAAPFAKPI.mPoint, "N0");
            this_01.text = pSVar1;
            this_00 = this.PHLKOKIHKLC;
            pSVar1 = UIUtilityClass.GetSpriteName_PvpGrade(HHHAAPFAKPI.mGrade);
            this_00.spriteName = pSVar1;
            return;
        }
    }

    public struct Data
    {
        public string mName;
        public int mPoint;
        public int mGrade;
    }

    public void Init()
    {
        int NFCBLLCLGHM;
        List<Data> pLVar1;
        Transform pTVar2;
        UI_UPGridReuse this_00;
        UI_UPGridReuse this_02;

        pLVar1 = this.GetDatas();
        this.FLLIHNPKMPI = pLVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scroll View/Grid");
        this_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_00;
        this_00.InitSlots<Slot>(this.InitSlot);
        this_02 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.FLLIHNPKMPI.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public List<Data> GetDatas()
    {
        List<Data> this_00;
        TableManager pTVar1;
        string pSVar2;
        int MBIPNOLBBLM;
        Data item;
        PvpGrade GStack_90;
        int iStack_64;

        this_00 = new();
        var lVar3 = 0;
        while (true)
        {
            pTVar1 = TableManager.Instance;
            MBIPNOLBBLM = (lVar3) + 1;
            iStack_64 = MBIPNOLBBLM;
            pSVar2 = UtilityClass.StrFormat("pvp_grade_{0}", iStack_64);
            pSVar2 = pTVar1.GetDescription(pSVar2);
            pTVar1 = TableManager.Instance;
            GStack_90 = pTVar1.GetPvpGradeByGrade(PVP_GRADE_TYPE.PVP, MBIPNOLBBLM);
            if ((this_00) == (null))
            {
                break;
            }
            item.mPoint = GStack_90.mHonor_point;
            item.mGrade = MBIPNOLBBLM;
            item.mName = pSVar2;
            this_00.Add(item);
            lVar3 = (lVar3) + (1);
            if ((lVar3) == (10))
            {
                return this_00;
            }
        }
        return null;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        Data HHHAAPFAKPI;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        HHHAAPFAKPI = this.FLLIHNPKMPI[FGNBLEPEEJI];
        this_00.SetData(HHHAAPFAKPI);
        return;
    }
}