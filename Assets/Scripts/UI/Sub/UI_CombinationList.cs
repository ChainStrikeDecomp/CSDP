using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;

public class UI_CombinationList : BaseSubUI
{
    private UIGrid KNLGJKILICE;
    private Action<GameDefine.CombinationCharacterStr> LDNHBHEAMBK;
    private Action<GameDefine.CombinationCharacterStr> IJLGLEFNBMO;
    public GameDefine.CombinationCharacterStr[] FKELJBPLBHC;
    private GameDefine.CombinationCharacterStr LEHLAHADCNH;
    private List<UI_Char_Combination_SelectListSlot> GBLHELGDILI;
    private GameObject INLOBFMNNPJ;

    public void Init(CombinationCharacterStr[] ODNAJNMKPBO, UI_Char_Combination_SelectListSlot[] BCELDFPEPCA, Action<CombinationCharacterStr> LKPEJKPAIPB, Action<CombinationCharacterStr> JGJDDGFFKHN)
    {
        Transform pTVar1;
        UIGrid pUVar2;
        UIManager this_00;
        Transform pTVar3;
        UIGrid pUVar4;
        float fVar5;
        float fVar6;
        Vector3 VVar7;
        Vector3 VVar8;
        Vector2 VVar9;
        Vector3 VStack_60;

        this.IJLGLEFNBMO = LKPEJKPAIPB;
        this.FKELJBPLBHC = ODNAJNMKPBO;
        this.LDNHBHEAMBK = JGJDDGFFKHN;
        pTVar1 = this.LOOBBJGDEEF.Find("List");
        pUVar2 = pTVar1.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar2;
        this.CreateItem();
        this_00 = UIManager.Instance;
        VVar9 = this_00.GetFullScreenSize();
        fVar6 = (VVar9.x) / (720.0f);
        pTVar1 = this.transform;
        pTVar3 = this.transform;
        VVar7 = pTVar3.localPosition;
        pTVar3 = this.transform;
        VVar8 = pTVar3.localPosition;
        VVar7.z = VVar8.z;
        fVar5 = (-(0x10e)) - ((fVar6) * (15.0f));
        if ((fVar6) <= (1.0f))
        {
            fVar5 = -(270.0f);
        }
        VVar7.x = (fVar6) * (fVar5);
        VStack_60 = new(VVar7.x, VVar7.y, VVar7.z);
        VVar8.z = VStack_60.z;
        VVar8.x = VStack_60.x;
        VVar8.y = VStack_60.y;
        pTVar1.localPosition = VVar8;
        pUVar4 = this.KNLGJKILICE;
        pUVar4.Reposition();
        return;
    }

    public void Start() => RefreshCombinationChars_1();

    public void RefreshCombinationChars_1()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        UI_Char_Combination_SelectListSlot pUVar4;
        UserInfo pPVar6;
        GameObject this_01;
        int index;
        CombinationCharacterStr[] pGVar7;

        index = 0;
        while (true)
        {
            iVar3 = this.GBLHELGDILI.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            pUVar4 = this.GBLHELGDILI[index];
            pGVar7 = this.FKELJBPLBHC;
            var uStack_a0 = pGVar7[index];
            var auStack_e0 = uStack_a0;
            pUVar4.SetData(auStack_e0, this.ClickSelectInList);
            pGVar7 = this.FKELJBPLBHC;
            if ((pGVar7.Length) <= (index))
            {
                break;
            }
            iVar1 = pGVar7[index].mID;
            pPVar6 = UserInfo.Instance;
            iVar2 = pPVar6.mCombinationTableID;
            pUVar4 = this.GBLHELGDILI[index];
            this_01 = pUVar4.mGoSelect;
            this_01.SetActive((iVar1) == (iVar2));
            index = (index) + (1);
        }
    }

    public UI_CombinationList()
    {
        List<UI_Char_Combination_SelectListSlot> this_00;

        this_00 = new();
        this.GBLHELGDILI = this_00;
        return;
    }

    public void ClickSelectInList(CombinationCharacterStr EANLOPNHBIE)
    {
        UserInfo pPVar1;

        pPVar1 = UserInfo.Instance;
        if ((pPVar1.mCombinationCharacterStr.mID) != (EANLOPNHBIE.mID))
        {
            var pIStack_70 = EANLOPNHBIE;
            this.IJLGLEFNBMO.Invoke(pIStack_70);
            this.RefreshCombinationChars_1();
            if ((this.LDNHBHEAMBK) != (null))
            {
                pIStack_70 = EANLOPNHBIE;
                this.LDNHBHEAMBK.Invoke(pIStack_70);
            }
        }
        return;
    }

    public void CreateItem()
    {
        Transform pTVar1;
        GameObject original;
        GameObject pUVar2;
        Transform pTVar3;
        string pSVar4;
        UI_Char_Combination_SelectListSlot this_00;
        Action<CombinationCharacterStr> this_01;
        UI_Char_Combination_SelectListSlot item;
        List<UI_Char_Combination_SelectListSlot> this_02;
        CombinationCharacterStr[] pGVar6;
        int uVar7;
        Vector3 value;

        pTVar1 = this.KNLGJKILICE.transform;
        pTVar1 = pTVar1.Find("Character");
        original = pTVar1.gameObject;
        original.AddComponent<UI_Char_Combination_SelectListSlot>();
        pUVar2 = GameObject.Instantiate<GameObject>(original);
        this.INLOBFMNNPJ = pUVar2;
        pTVar1 = pUVar2.transform;
        pTVar3 = original.transform;
        pTVar3 = pTVar3.parent;
        pTVar3 = pTVar3.parent;
        pTVar1.parent = pTVar3;
        this.INLOBFMNNPJ.SetActive(false);
        uVar7 = 0;
        while (true)
        {
            if ((this.FKELJBPLBHC.Length) <= (uVar7))
            {
                return;
            }
            pUVar2 = original;
            if ((uVar7) != (0))
            {
                pUVar2 = GameObject.Instantiate<GameObject>(original);
            }
            pSVar4 = this.INLOBFMNNPJ.name;
            pSVar4 = string.Format("{0}: {1}x{2}", pSVar4, 0, uVar7);
            pUVar2.name = pSVar4;
            pTVar1 = pUVar2.transform;
            pTVar3 = original.transform;
            pTVar3 = pTVar3.parent;
            pTVar1.parent = pTVar3;
            pTVar1 = pUVar2.transform;
            pTVar3 = original.transform;
            value = pTVar3.localScale;
            pTVar1.localScale = value;
            this_00 = pUVar2.GetComponent<UI_Char_Combination_SelectListSlot>();
            pGVar6 = this.FKELJBPLBHC;
            var uStack_c0 = pGVar6[uVar7];
            var auStack_100 = uStack_c0;
            this_00.SetData(auStack_100, this.ClickSelectInList);
            this_02 = this.GBLHELGDILI;
            item = pUVar2.GetComponent<UI_Char_Combination_SelectListSlot>();
            if ((this_02) == (null))
            {
                break;
            }
            this_02.Add(item);
            uVar7 = (uVar7) + (1);
        }
    }
}