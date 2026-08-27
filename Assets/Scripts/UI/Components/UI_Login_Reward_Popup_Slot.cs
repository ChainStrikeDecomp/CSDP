using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Login_Reward_Popup_Slot : MonoBehaviour
{
    private GameObject OJFPNBAGCOA;
    private GameObject PNPEILMBDCD;
    private GameObject LLAKNFLMDGF;

    public void Init(GameObject HEMAGPLPDLG, LoginRewardStr HHHAAPFAKPI, int FNHBBCMLLLI)
    {
        int iVar2;
        byte bVar3;
        bool bVar4;
        int iVar5;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        Transform pTVar6;
        Transform pTVar7;
        GameObject pGVar8;
        UILabel pUVar9;
        string pSVar10;
        TableManager pTVar11;
        List<RewardTableStr> this_00;
        UILabel this_01;
        UISprite pUVar12;
        UIGrid this_02;
        UISprite[] plVar13;
        UISprite pUVar14;
        int lVar15;
        UISprite this_03;
        UISprite DECODEPLDBM;
        UIAtlas LNENGBAHBKI;
        uint uVar17;
        int auStack_238_i;

        var uStack_70 = HHHAAPFAKPI;
        pTVar6 = HEMAGPLPDLG.transform;
        pTVar7 = pTVar6.Find("Get_Item_Img");
        pGVar8 = pTVar7.gameObject;
        this.OJFPNBAGCOA = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar7 = pTVar6.Find("Group_Today_GetFx");
        pGVar8 = pTVar7.gameObject;
        this.PNPEILMBDCD = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar7 = pTVar6.Find("Item/Light");
        pGVar8 = pTVar7.gameObject;
        this.LLAKNFLMDGF = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar7 = pTVar6.Find("Label_Num_Day");
        pUVar9 = pTVar7.GetComponent<UILabel>();
        pSVar10 = Inlined.FUN_024e61d4(uStack_70.mID);
        pUVar9.text = pSVar10;
        pTVar7 = pTVar6.Find("Item/BlueLight");
        pGVar8 = pTVar7.gameObject;
        iVar2 = 0;
        if ((FNHBBCMLLLI) != (0))
        {
            iVar2 = (uStack_70.mID) / (FNHBBCMLLLI);
        }
        UtilityClass.SetActiveSafe(pGVar8, (uStack_70.mID) == ((iVar2) * (FNHBBCMLLLI)));
        pTVar11 = TableManager.Instance;
        this_00 = pTVar11.GetRewardTable(uStack_70.mRewardID);
        if (((this_00) != (null)) && 0 < this_00.Count)
        {
            var auStack_238 = this_00[0];
            var uStack_a0 = auStack_238;
            pSVar10 = Inlined.FUN_024e61d4(uStack_a0.mReward_value);
            pTVar7 = pTVar6.Find("Label_Num_Gold");
            pUVar9 = pTVar7.GetComponent<UILabel>();
            pTVar7 = pTVar6.Find("Label_Num_Item");
            this_01 = pTVar7.GetComponent<UILabel>();
            pUVar9.text = String.Empty;
            this_01.text = String.Empty;
            var auStack_2c0 = this_00[0];
            pUVar9 = this_01;
            pUVar9.text = pSVar10;
            pTVar7 = pTVar6.Find("Item");
            pUVar12 = pTVar7.GetComponent<UISprite>();
            pTVar7 = pTVar6.Find("GradeGroup");
            this_02 = pTVar7.GetComponent<UIGrid>();
            plVar13 = new UISprite[6];
            pTVar7 = pTVar6.Find("GradeGroup/Grade0");
            pUVar14 = pTVar7.GetComponent<UISprite>();
            plVar13[0] = pUVar14;
            pTVar7 = pTVar6.Find("GradeGroup/Grade1");
            pUVar14 = pTVar7.GetComponent<UISprite>();
            plVar13[1] = pUVar14;
            pTVar7 = pTVar6.Find("GradeGroup/Grade2");
            pUVar14 = pTVar7.GetComponent<UISprite>();
            plVar13[2] = pUVar14;
            pTVar7 = pTVar6.Find("GradeGroup/Grade3");
            pUVar14 = pTVar7.GetComponent<UISprite>();
            plVar13[3] = pUVar14;
            pTVar7 = pTVar6.Find("GradeGroup/Grade4");
            pUVar14 = pTVar7.GetComponent<UISprite>();
            plVar13[4] = pUVar14;
            pTVar7 = pTVar6.Find("GradeGroup/Grade5");
            pUVar14 = pTVar7.GetComponent<UISprite>();
            plVar13[5] = pUVar14;
            pTVar7 = pTVar6.Find("Moverange");
            this_03 = pTVar7.GetComponent<UISprite>();
            pTVar7 = pTVar6.Find("SetIcon");
            DECODEPLDBM = pTVar7.GetComponent<UISprite>();
            pTVar6 = pTVar6.Find("Back");
            pUVar14 = pTVar6.GetComponent<UISprite>();
            auStack_238 = this_00[0];
            if ((auStack_238.mType) == EGAME_GOODS_TYPE.CHAR)
            {
                pGVar8 = this_02.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pGVar8 = this_03.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pGVar8 = DECODEPLDBM.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
                pGVar8 = pUVar14.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
                pTVar11 = TableManager.Instance;
                var auStack_180 = this_00[0];
                var auStack_238_1 = pTVar11.GetCharacterTable(auStack_180.mRewardID);
                var GStack_158 = auStack_238_1;
                pTVar11 = TableManager.Instance;
                iVar5 = Inlined.FUN_01a25718(GStack_158);
                var auStack_2c0_1 = pTVar11.GetCharResourceTable(iVar5);
                UIUtilityClass.SetSprite(auStack_2c0_1.mPortraitSprite, pUVar12);
                pTVar11 = TableManager.Instance;
                OMFLOJFMKNO = pTVar11.GetAttackRangeType(GStack_158.mAttackRangeTableID);
                pSVar10 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
                pGVar8 = this_03.gameObject;
                bVar4 = pSVar10.Equals(String.Empty);
                UtilityClass.SetActiveSafe(pGVar8, !bVar4);
                this_03.spriteName = pSVar10;
                lVar15 = plVar13.Length;
                if ((0) < (lVar15))
                {
                    uVar17 = 0;
                    do
                    {
                        bVar4 = GStack_158.mIsAwaken;
                        pUVar12 = plVar13[(uVar17) + (4)];
                        pSVar10 = UIUtilityClass.GetSpriteName_Grade((bVar4) != (false));
                        pUVar12.spriteName = pSVar10;
                        pUVar12 = plVar13[(uVar17) + (4)];
                        pGVar8 = pUVar12.gameObject;
                        bVar3 = GStack_158.mGrade;
                        UtilityClass.SetActiveSafe(pGVar8, (uVar17) < (bVar3));
                        lVar15 = plVar13.Length;
                        uVar17 = (uVar17) + (1);
                    } while ((uVar17) < (lVar15));
                }
            }
            else
            {
                auStack_238 = this_00[0];
                if ((auStack_238.mType) != EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    auStack_238 = this_00[0];
                    pGVar8 = this_02.gameObject;
                    if (auStack_238.mType == EGAME_GOODS_TYPE.ITEM)
                    {
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        pGVar8 = this_03.gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        pGVar8 = DECODEPLDBM.gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        pGVar8 = pUVar14.gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        pTVar11 = TableManager.Instance;
                        auStack_2c0 = this_00[0];
                        auStack_238_i = pTVar11.GetItemInfo(auStack_2c0.mRewardID).mCommonRscTableId;
                    }
                    else
                    {
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        pGVar8 = this_03.gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        pGVar8 = DECODEPLDBM.gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        pGVar8 = pUVar14.gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, false);
                        pTVar11 = TableManager.Instance;
                        auStack_2c0 = this_00[0];
                        auStack_238_i = pTVar11.GetGoodsTable(auStack_2c0.mType).mResourceID;
                    }
                    pTVar11 = TableManager.Instance;
                    var auStack_180 = pTVar11.GetCommonRscInfo(auStack_238_i);
                    LNENGBAHBKI = UIUtilityClass.LoadAtlas(auStack_180.mRsc1);
                    if ((pUVar12) != (null))
                    {
                        pUVar12.atlas = LNENGBAHBKI;
                        pUVar12.spriteName = auStack_180.mRsc1_Sprite;
                        return;
                    }
                }
                pGVar8 = this_02.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pGVar8 = this_03.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
                pGVar8 = DECODEPLDBM.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pGVar8 = pUVar14.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pTVar11 = TableManager.Instance;
                auStack_2c0 = this_00[0];
                var auStack_238_2 = pTVar11.GetEquipmentMainTable(auStack_2c0.mRewardID);
                UIUtilityClass.SetCommonRsc(pUVar12, auStack_238_2.mResource);
                UIUtilityClass.SetSprite_EquipSetOption(DECODEPLDBM, auStack_238_2.mSetType);
                pGVar8 = pUVar14.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
                lVar15 = plVar13.Length;
                if ((0) < (lVar15))
                {
                    uVar17 = 0;
                    do
                    {
                        pGVar8 = plVar13[uVar17].gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, (uVar17) < (auStack_238_2.mGrade));
                        lVar15 = plVar13.Length;
                        uVar17 = (uVar17) + (1);
                    } while ((uVar17) < (lVar15));
                }
            }
            this_02.Reposition();
        }
        return;
    }

    public void Acquired(bool CAPAENMKHNI)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.OJFPNBAGCOA;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, CAPAENMKHNI);
        return;
    }

    public void Focusing()
    {
        var BGPFPBHEKJL = this.PNPEILMBDCD;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        return;
    }

    public void ShowAcquire(Action EGKMHCDECKE)
    {
        bool bVar1;
        UITweener this_01;
        GameObject BGPFPBHEKJL;
        List<EventDelegate> GKMEFHBPPKM;
        
        BGPFPBHEKJL = this.LLAKNFLMDGF;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_01 = this.LLAKNFLMDGF.GetComponent<TweenScale>();
        bVar1 = this_01 != null;
        if (bVar1)
        {
            GKMEFHBPPKM = this_01.onFinished;
            // EGKMHCDECKE
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                GameObject BGPFPBHEKJL;

                BGPFPBHEKJL = this.PNPEILMBDCD;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                if (EGKMHCDECKE != (null))
                {
                    EGKMHCDECKE.Invoke();
                    return;
                }
                return;
            });
            this_01.ResetToBeginning();
            this_01.PlayForward();
            return;
        }
        return;
    }
}