using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Combination_SelectListSlot : MonoBehaviour
{
    private GameObject _KMOMOCEDLCO_k__BackingField;
    private UISprite[] MCAHEPGLOOO;
    private UISprite CFKLGCLNNGO;
    private Action<GameDefine.CombinationCharacterStr> OOEDPDKLLFK;
    private GameDefine.CombinationCharacterStr _BDJGAIOLDAB_k__BackingField;
    private readonly int NABBKOFFDIL;
    private UILabel BKALILNOGOE;
    private GameObject LPMAADBCPKP;
    private GameObject CLGEOICJKAM;

    public GameObject mGoSelect { get => _KMOMOCEDLCO_k__BackingField; }

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UISprite[] pUVar3;
        UISprite pUVar6;
        UIButton pUVar7;
        UILabel this_01;
        TableManager this_02;
        string pSVar8;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar9;
        int uStack_54;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Select");
        pGVar2 = pTVar1.gameObject;
        this._KMOMOCEDLCO_k__BackingField = pGVar2;
        pGVar2.SetActive(false);
        pUVar3 = new UISprite[this.NABBKOFFDIL];
        this.MCAHEPGLOOO = pUVar3;
        uVar9 = 0;
        while (true)
        {
            if ((pUVar3.Length) <= (uVar9))
            {
                break;
            }
            pUVar3 = this.MCAHEPGLOOO;
            pTVar1 = this.transform;
            uStack_54 = uVar9;
            pSVar8 = UtilityClass.StrFormat("GradeGroup/Grade{0}", uStack_54);
            pTVar1 = pTVar1.Find(pSVar8);
            pUVar6 = pTVar1.GetComponent<UISprite>();
            pUVar3[uVar9] = pUVar6;
            pUVar3 = this.MCAHEPGLOOO;
            uVar9 = (uVar9) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar6;
        pUVar7 = this.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar7.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.DoClick);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Completion");
        this_01 = pTVar1.GetComponent<UILabel>();
        this.BKALILNOGOE = this_01;
        this_02 = TableManager.Instance;
        pSVar8 = this_02.GetDescription("combination_008");
        this_01.text = pSVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Dimmed");
        pGVar2 = pTVar1.gameObject;
        this.LPMAADBCPKP = pGVar2;
        pGVar2.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("New");
        if ((pTVar1) != (null))
        {
            pGVar2 = pTVar1.gameObject;
            this.CLGEOICJKAM = pGVar2;
            if ((pGVar2) != (null))
            {
                pGVar2.SetActive(false);
                return;
            }
        }
    }

    public UI_Char_Combination_SelectListSlot()
    {
        this.NABBKOFFDIL = 5;
        return;
    }

    public void DoClick()
    {
        CombinationCharacterStr GStack_60;

        if ((this.OOEDPDKLLFK) != (null))
        {
            this._KMOMOCEDLCO_k__BackingField.SetActive(true);
            GStack_60 = this._BDJGAIOLDAB_k__BackingField;
            this.OOEDPDKLLFK.Invoke(GStack_60);
        }
        return;
    }

    public void SetData(CombinationCharacterStr EANLOPNHBIE, Action<CombinationCharacterStr> NNKJNLIBJIB)
    {
        int iVar2;
        string BGJPPJGAGKJ;
        bool bVar4;
        int iVar5;
        bool uVar8;
        GameObject pGVar10;
        TableManager pTVar11;
        UserInfo this_00;
        List<int> pLVar12;
        UISprite pUVar13;
        List<int> pLVar14;
        List<int> pLVar15;
        List<int> pLVar16;
        List<int> pLVar17;

        pLVar17 = EANLOPNHBIE.mRequiredLevelList;
        pLVar16 = EANLOPNHBIE.mRequiredGradeList;
        pLVar14 = EANLOPNHBIE.mRewardCharIDList;
        iVar5 = EANLOPNHBIE.mPrice;
        pLVar12 = EANLOPNHBIE.mCreateRangeList;
        pLVar15 = EANLOPNHBIE.mCharIDList;
        iVar2 = EANLOPNHBIE.mID;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        this._BDJGAIOLDAB_k__BackingField.mRewardCharIDList = pLVar14;
        this._BDJGAIOLDAB_k__BackingField.mPrice = iVar5;
        this._BDJGAIOLDAB_k__BackingField.mCreateRangeList = pLVar12;
        this._BDJGAIOLDAB_k__BackingField.mRequiredLevelList = pLVar17;
        this._BDJGAIOLDAB_k__BackingField.mRequiredGradeList = pLVar16;
        this._BDJGAIOLDAB_k__BackingField.mCharIDList = pLVar15;
        this._BDJGAIOLDAB_k__BackingField.mID = iVar2;
        pUVar13 = this.CFKLGCLNNGO;
        bVar4 = pUVar13 != null;
        if (bVar4)
        {
            var lStack_80 = this._BDJGAIOLDAB_k__BackingField;
            uVar8 = lStack_80.Equals(new CombinationCharacterStr());
            pGVar10 = this.CFKLGCLNNGO.gameObject;
            if (!uVar8)
            {
                pGVar10.SetActive(true);
                pTVar11 = TableManager.Instance;
                iVar5 = EANLOPNHBIE.mRewardCharIDList[0];
                var auStack_108 = pTVar11.GetCharRscTable(iVar5);
                BGJPPJGAGKJ = auStack_108.mPortraitSprite;
                pUVar13 = this.CFKLGCLNNGO;
                UIUtilityClass.SetSprite(BGJPPJGAGKJ, pUVar13);
            }
            else
            {
                pGVar10.SetActive(false);
            }
        }
        pTVar11 = TableManager.Instance;
        bVar4 = pTVar11.IsBlockedFunctionControl("309005");
        if (bVar4)
        {
            iVar5 = EANLOPNHBIE.mCreateRangeList.Count;
            pGVar10 = this.BKALILNOGOE.gameObject;
            if ((4) < (iVar5))
            {
                pGVar10.SetActive(true);
                pGVar10 = this.LPMAADBCPKP;
                bVar4 = true;
                pGVar10.SetActive(bVar4);
                pGVar10 = this.CLGEOICJKAM;
                this_00 = UserInfo.Instance;
                if ((this_00) != (null))
                {
                    bVar4 = this_00.CombinationFindTableID(EANLOPNHBIE.mID);
                    if ((pGVar10) != (null))
                    {
                        pGVar10.SetActive(!bVar4);
                        return;
                    }
                }
                return;
            }
        }
        else
        {
            pGVar10 = this.BKALILNOGOE.gameObject;
        }
        pGVar10.SetActive(false);
        pGVar10 = this.LPMAADBCPKP;
        bVar4 = false;
        pGVar10.SetActive(bVar4);
        pGVar10 = this.CLGEOICJKAM;
        this_00 = UserInfo.Instance;
        if ((this_00) != (null))
        {
            bVar4 = this_00.CombinationFindTableID(EANLOPNHBIE.mID);
            if ((pGVar10) != (null))
            {
                pGVar10.SetActive(!bVar4);
                return;
            }
        }
        return;
    }
}