using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Dimension_Shift_BornList : MonoBehaviour
{
    private UIGrid KNLGJKILICE;
    private int[] LEPJFDGHGKH;
    private List<UI_Dimension_Shift_SelectListSlot_Born> POHPHFMMOEO;
    private GameObject INLOBFMNNPJ;

    public void Init(int[] ODNAJNMKPBO)
    {
        Vector3 value;
        int[] pIVar1;
        Transform pTVar2;
        UIGrid pUVar3;
        UIManager pUVar4;
        Transform pTVar5;
        UIGrid pUVar6;
        float fVar7;
        float fVar9;
        Vector3 VVar10;
        Vector2 VVar11;
        Vector2 VVar12;
        Vector3 VStack_50;
        float fVar8;

        pIVar1 = ODNAJNMKPBO.Reverse().ToArray();
        this.LEPJFDGHGKH = pIVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List");
        pUVar3 = pTVar2.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar3;
        this.CreateItem();
        pUVar4 = UIManager.Instance;
        VVar11 = pUVar4.GetFullScreenSize();
        pUVar4 = UIManager.Instance;
        VVar12 = pUVar4.GetFullScreenSize();
        fVar7 = ((VVar11.x) / (VVar12.y)) / (0.5625f);
        if ((fVar7) <= (1.0f))
        {
            pTVar2 = this.transform;
            pTVar5 = this.transform;
            VVar10 = pTVar5.localPosition;
            fVar8 = VVar10.y;
            pTVar5 = this.transform;
            VVar10 = pTVar5.localPosition;
            fVar9 = VVar10.z;
            fVar7 = -(115.0f);
        }
        else
        {
            pTVar2 = this.transform;
            pTVar5 = this.transform;
            VVar10 = pTVar5.localPosition;
            fVar8 = VVar10.y;
            pTVar5 = this.transform;
            VVar10 = pTVar5.localPosition;
            fVar9 = VVar10.z;
            fVar7 = (-(115.0f)) - (((fVar7) + (-(1.0f))) * (360.0f));
        }
        VVar10.y = fVar8;
        VVar10.x = fVar7;
        VVar10.z = fVar9;
        VStack_50 = new(VVar10.x, VVar10.y, VVar10.z);
        value.z = VStack_50.z;
        value.x = VStack_50.x;
        value.y = VStack_50.y;
        pTVar2.localPosition = value;
        pUVar6 = this.KNLGJKILICE;
        pUVar6.Reposition();
        return;
    }

    private void CreateItem()
    {
        throw new NotImplementedException();
    }

    public void RefreshCombinationChars()
    {
        UI_Dimension_Shift_SelectListSlot_Born.ePERCENT_TYPE HHIOFJNMCLM;
        bool uVar1;
        bool bVar2;
        int iVar3;
        List<int> this_00;
        string pSVar4;
        UI_Dimension_Shift_SelectListSlot_Born pUVar5;
        UI_Dimension_Shift_SelectListSlotBase this_01;
        int index;
        int[] pIVar7;
        LegendCombinationProbabilityObj GStack_80;

        this_00 = new();
        pSVar4 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_BORN_NEW_LIST);
        bVar2 = pSVar4.Equals(String.Empty);
        if (!(bVar2))
        {
            pSVar4 = LocalPlayerData.GetString(LocalPlayerData.Type.DIMENSION_SHIFT_BORN_NEW_LIST);
            this_00 = UtilityClass.GetStringSplitIntList(pSVar4, ',');
        }
        index = 0;
        while (true)
        {
            iVar3 = this.POHPHFMMOEO.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            pUVar5 = this.POHPHFMMOEO[index];
            pIVar7 = this.LEPJFDGHGKH;
            pUVar5.SetData(pIVar7[index]);
            pIVar7 = this.LEPJFDGHGKH;
            if ((pIVar7.Length) <= (index))
            {
                break;
            }
            GStack_80 = this.FindLegendCombinationProbability(pIVar7[index]);
            uVar1 = GStack_80.mEvent;
            pSVar4 = GStack_80.mValue;
            HHIOFJNMCLM = GStack_80.mPercentType;
            pUVar5 = this.POHPHFMMOEO[index];
            pUVar5.ShowPercentAndEvent(HHIOFJNMCLM, pSVar4, uVar1);
            this_01 = this.POHPHFMMOEO[index];
            pIVar7 = this.LEPJFDGHGKH;
            bVar2 = this_00.Contains(pIVar7[index]);
            this_01.ShowNew(!bVar2);
            index = (index) + (1);
        }
    }

    public void Start() => RefreshCombinationChars();


    public UI_Dimension_Shift_BornList()
    {
        List<UI_Dimension_Shift_SelectListSlot_Born> this_00;

        this_00 = new();
        this.POHPHFMMOEO = this_00;
        return;
    }

    public LegendCombinationProbabilityObj FindLegendCombinationProbability(int EOFAECOMDFL)
    {
        UserInfo pPVar1;
        List<LegendCombinationProbabilityObj> this_02;

        pPVar1 = UserInfo.Instance;
        this_02 = pPVar1.mLegendProbabilityObjList;
        // EOFAECOMDFL
        return this_02.Find((LGMPNDOONNL) => LGMPNDOONNL.mGroupID == TableManager.Instance.GetCharacterTable(EOFAECOMDFL).mCharacterGroupUID);
    }

}