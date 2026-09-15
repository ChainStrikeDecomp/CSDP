using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Popup_Reward_Simple : BaseSubUI
{
	private Dictionary<UITweener, float> MIPIHEHCGIC;

    public void Init(RewardItemObj LDINNJBBFJJ, bool JPINJGPMFGE, int PLKKJMFEJAA, Action ACNMKHLKKMF)
    {
        int iVar2;
        int iVar3;
        UITweener[] pUVar4;
        bool uVar6;
        UITweener lVar7;
        Transform pTVar8;
        GameObject pGVar9;
        UI_PortraitInfo this_01;
        UI_PortraitInfo_Equip this_02;
        UISprite this_03;
        UISprite AFGHGGHIJIN;
        TableManager pTVar10;
        UIAtlas pUVar11;
        List<CharacterTableStr> pLVar12;
        UILabel this_04;
        string pSVar13;
        string pSVar14;
        UIPlayTween this_05;
        List<RewardItemObj.Item> this_07;
        int uVar16;
        UITweener key;
        List<EventDelegate> GKMEFHBPPKM;
        Dictionary<UITweener, float> pDVar17;
        float fVar19;
        float fVar20;

        this_07 = LDINNJBBFJJ.mReward_item_obj_list;
        var onFinish = ACNMKHLKKMF;
        pDVar17 = this.MIPIHEHCGIC;
        if ((pDVar17) == (null))
        {
            pDVar17 = new();
            this.MIPIHEHCGIC = pDVar17;
            pUVar4 = this.GetComponentsInChildren<UITweener>();
            var uVar18_1 = 0;
            while (true)
            {
                pDVar17 = this.MIPIHEHCGIC;
                uVar16 = pUVar4.Length;
                if ((uVar16) <= (uVar18_1))
                {
                    break;
                }
                key = pUVar4[uVar18_1];
                pDVar17.Add(key, key.duration);
                uVar18_1 = (uVar18_1) + (1);
            }
        }
        var auStack_350 = pDVar17.GetEnumerator();
        var uStack_a0 = auStack_350;
        uVar6 = uStack_a0.MoveNext();
        while (uVar6)
        {
            var auStack_b0 = uStack_a0.Current;
            lVar7 = auStack_b0.Key;
            auStack_b0 = uStack_a0.Current;
            fVar19 = auStack_b0.Value;
            fVar20 = (fVar19) * (0.5f);
            if (!(JPINJGPMFGE))
            {
                fVar20 = fVar19;
            }
            lVar7.duration = fVar20;
            uVar6 = uStack_a0.MoveNext();
        }
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("Background/Reward/Slot/Char");
        pGVar9 = pTVar8.gameObject;
        this_01 = pGVar9.AddComponent<UI_PortraitInfo>();
        this_01.Init();
        pGVar9 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("Background/Reward/Slot/Equip");
        pGVar9 = pTVar8.gameObject;
        this_02 = pGVar9.AddComponent<UI_PortraitInfo_Equip>();
        this_02.Init();
        pGVar9 = this_02.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("Background/Reward/Slot/Item");
        this_03 = pTVar8.GetComponent<UISprite>();
        pGVar9 = this_03.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("Background/Reward/Slot/Item/Portrait_Char");
        AFGHGGHIJIN = pTVar8.GetComponent<UISprite>();
        pGVar9 = AFGHGGHIJIN.gameObject;
        var uVar18 = LDINNJBBFJJ.mItemType;
        UtilityClass.SetActiveSafe(pGVar9, (uVar18) == EGAME_GOODS_TYPE.COSTUME);
        switch (uVar18)
        {
            case EGAME_GOODS_TYPE.CHAR:
                var auStack_350_1 = this_07[0];
                iVar2 = auStack_350_1.mCharObj.mUID;
                var auStack_4c8 = auStack_350_1.mCharObj;
                this_01.SetData(auStack_4c8, GameDefine.EPARTY_TYPE.USER, null);
                iVar3 = this_07.Count;
                pTVar10 = TableManager.Instance;
                var auStack_580 = pTVar10.GetCharacterTable(auStack_350_1.mCharObj.mID);
                pSVar14 = auStack_580.mCharNameStr;
                pGVar9 = this_01.gameObject;
                break;
            case EGAME_GOODS_TYPE.ITEM:
                auStack_350_1 = this_07[0];
                pTVar10 = TableManager.Instance;
                var auStack_408 = pTVar10.GetItemInfo(auStack_350_1.mItemObj.mId);
                pTVar10 = TableManager.Instance;
                var auStack_580_1 = pTVar10.GetCommonRscInfo(auStack_408.mCommonRscTableId);
                pUVar11 = UIUtilityClass.LoadAtlas(auStack_580_1.mRsc1);
                this_03.atlas = pUVar11;
                this_03.spriteName = auStack_580_1.mRsc1_Sprite;
                iVar3 = auStack_350_1.mItemObj.mCount;
                if ((0) < (PLKKJMFEJAA))
                {
                    iVar3 = PLKKJMFEJAA;
                }
                pGVar9 = this_03.gameObject;
                pSVar14 = auStack_408.mNameStr;
                UtilityClass.SetActiveSafe(pGVar9, true);
                pTVar8 = this.LOOBBJGDEEF.Find("Background/Label_Contents");
                this_04 = pTVar8.GetComponent<UILabel>();
                if ((iVar3) < (2))
                {
                    pTVar10 = TableManager.Instance;
                    pSVar13 = pTVar10.GetDescription("reward_popup_txt2");
                    pSVar14 = UtilityClass.StrFormat(pSVar13, pSVar14);
                }
                else
                {
                    pTVar10 = TableManager.Instance;
                    pSVar13 = pTVar10.GetDescription("reward_popup_txt1");
                    pSVar14 = UtilityClass.StrFormat_1(pSVar13, pSVar14, iVar3);
                }
                this_04.text = pSVar14;
                if ((this.LOOBBJGDEEF) != (null))
                {
                    this_05 = this.LOOBBJGDEEF.GetComponent<UIPlayTween>();
                    if ((this_05) != (null))
                    {
                        GKMEFHBPPKM = this_05.onFinished;
                        EventDelegate.Set(GKMEFHBPPKM, () =>
                        {
                            if (onFinish != null) onFinish.Invoke();
                        });
                        this_05.Play(true);
                        return;
                    }
                }
                return;
            case EGAME_GOODS_TYPE.EQUIPMENT:
                auStack_350_1 = this_07[0];
                var auStack_f8 = auStack_350_1.mEquipObj;
                var auStack_408_1 = auStack_350_1.mEquipObj;
                var GStack_5c8 = auStack_408_1;
                this_02.SetData(GStack_5c8, false);
                var auStack_580_2 = auStack_f8;
                var GStack_610 = auStack_580_2;
                pSVar14 = UIUtilityClass.GetEquipName(GStack_610);
                pGVar9 = this_02.gameObject;
                UtilityClass.SetActiveSafe(pGVar9, true);
                iVar3 = 0;
                pTVar8 = this.LOOBBJGDEEF.Find("Background/Label_Contents");
                this_04 = pTVar8.GetComponent<UILabel>();
                if ((iVar3) < (2))
                {
                    pTVar10 = TableManager.Instance;
                    pSVar13 = pTVar10.GetDescription("reward_popup_txt2");
                    pSVar14 = UtilityClass.StrFormat(pSVar13, pSVar14);
                }
                else
                {
                    pTVar10 = TableManager.Instance;
                    pSVar13 = pTVar10.GetDescription("reward_popup_txt1");
                    pSVar14 = UtilityClass.StrFormat_1(pSVar13, pSVar14, iVar3);
                }
                this_04.text = pSVar14;
                if ((this.LOOBBJGDEEF) != (null))
                {
                    this_05 = this.LOOBBJGDEEF.GetComponent<UIPlayTween>();
                    if ((this_05) != (null))
                    {
                        GKMEFHBPPKM = this_05.onFinished;
                        EventDelegate.Set(GKMEFHBPPKM, () =>
                        {
                            if (onFinish != null) onFinish.Invoke();
                        });
                        this_05.Play(true);
                        return;
                    }
                }
                return;
            case EGAME_GOODS_TYPE.COSTUME:
                pTVar10 = TableManager.Instance;
                auStack_350_1 = this_07[0];
                var auStack_660 = pTVar10.GetEquipmentCostumeTable(auStack_350_1.mCostumeObj.mTableID);
                var uStack_108 = auStack_660;
                pTVar10 = TableManager.Instance;
                pLVar12 = pTVar10.GetCharacterTableListByGroupId(auStack_660.mCharGroup);
                var auStack_408_2 = pLVar12[0];
                pTVar10 = TableManager.Instance;
                pSVar14 = pTVar10.GetDescription(auStack_660.mDescTitle);
                pSVar14 = UtilityClass.StrFormat_1("{0} {1}", auStack_408_2.mCharNameStr, pSVar14);
                pTVar10 = TableManager.Instance;
                var GStack_680 = pTVar10.GetCommonRscInfoByKeyWithLanguage(auStack_660.mIcon);
                pUVar11 = UIUtilityClass.LoadAtlas(GStack_680.mRsc1);
                this_03.atlas = pUVar11;
                this_03.spriteName = GStack_680.mRsc1_Sprite;
                var auStack_6f8 = uStack_108;
                var auStack_6a8 = UtilityClass.ChangeToInitEquipmentCostumeStr(auStack_6f8);
                pTVar10 = TableManager.Instance;
                pLVar12 = pTVar10.GetCharacterTableListByGroupId(auStack_660.mCharGroup);
                auStack_580 = pLVar12[0];
                var GStack_218 = auStack_580;
                var auStack_780 = new CharRscTableStr();
                Inlined.FUN_01a25648(ref auStack_780, GStack_218, auStack_6a8);
                UIUtilityClass.SetSprite(auStack_780.mPortraitSprite, AFGHGGHIJIN);
                pGVar9 = this_03.gameObject;
                UtilityClass.SetActiveSafe(pGVar9, true);
                iVar3 = 0;
                pTVar8 = this.LOOBBJGDEEF.Find("Background/Label_Contents");
                this_04 = pTVar8.GetComponent<UILabel>();
                if ((iVar3) < (2))
                {
                    pTVar10 = TableManager.Instance;
                    pSVar13 = pTVar10.GetDescription("reward_popup_txt2");
                    pSVar14 = UtilityClass.StrFormat(pSVar13, pSVar14);
                }
                else
                {
                    pTVar10 = TableManager.Instance;
                    pSVar13 = pTVar10.GetDescription("reward_popup_txt1");
                    pSVar14 = UtilityClass.StrFormat_1(pSVar13, pSVar14, iVar3);
                }
                this_04.text = pSVar14;
                if ((this.LOOBBJGDEEF) != (null))
                {
                    this_05 = this.LOOBBJGDEEF.GetComponent<UIPlayTween>();
                    if ((this_05) != (null))
                    {
                        GKMEFHBPPKM = this_05.onFinished;
                        EventDelegate.Set(GKMEFHBPPKM, () =>
                        {
                            if (onFinish != null) onFinish.Invoke();
                        });
                        this_05.Play(true);
                        return;
                    }
                }
                return;
            default:
                pTVar10 = TableManager.Instance;
                var auStack_350_2 = pTVar10.GetGoodsTable(LDINNJBBFJJ.mItemType);
                pTVar10 = TableManager.Instance;
                var auStack_408_3 = pTVar10.GetCommonRscInfo(auStack_350_2.mResourceID);
                pUVar11 = UIUtilityClass.LoadAtlas(auStack_408_3.mRsc1);
                this_03.atlas = pUVar11;
                this_03.spriteName = auStack_408_3.mRsc1_Sprite;
                iVar3 = PLKKJMFEJAA;
                if ((PLKKJMFEJAA) < (1))
                {
                    auStack_350_1 = this_07[0];
                    iVar3 = auStack_350_1.mItemObj.mCount;
                }
                pGVar9 = this_03.gameObject;
                pSVar14 = auStack_350_2.mNameDesStr;
                break;
        }
        UtilityClass.SetActiveSafe(pGVar9, true);
        pTVar8 = this.LOOBBJGDEEF.Find("Background/Label_Contents");
        this_04 = pTVar8.GetComponent<UILabel>();
        if ((iVar3) < (2))
        {
            pTVar10 = TableManager.Instance;
            pSVar13 = pTVar10.GetDescription("reward_popup_txt2");
            pSVar14 = UtilityClass.StrFormat(pSVar13, pSVar14);
        }
        else
        {
            pTVar10 = TableManager.Instance;
            pSVar13 = pTVar10.GetDescription("reward_popup_txt1");
            pSVar14 = UtilityClass.StrFormat_1(pSVar13, pSVar14, iVar3);
        }
        this_04.text = pSVar14;
        if ((this.LOOBBJGDEEF) != (null))
        {
            this_05 = this.LOOBBJGDEEF.GetComponent<UIPlayTween>();
            if ((this_05) != (null))
            {
                GKMEFHBPPKM = this_05.onFinished;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    if (onFinish != null) onFinish.Invoke();
                });
                this_05.Play(true);
                return;
            }
        }
        return;
    }
}