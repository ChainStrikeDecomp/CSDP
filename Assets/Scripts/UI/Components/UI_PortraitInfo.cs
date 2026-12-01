using System;
using UnityEngine;
using static GameDefine;

public class UI_PortraitInfo : MonoBehaviour
{
    private UISprite CFKLGCLNNGO;
    private UISprite JBEBMNLOEAA;
    private UILabel JNOCGLGJCKH;
    private UILabel FKDEIMEOOBL;
    private UISprite[] MCAHEPGLOOO;
    private GameObject BOJEDACNLGE;

    public void Init()
    {
        bool bVar1;
        Transform pTVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        UISprite[] pUVar5;
        string n;
        GameObject pGVar8;
        uint uVar9;
        uint local_64;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Portrait");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Moverange");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pUVar3 = pTVar2.GetComponent<UISprite>();
            this.JBEBMNLOEAA = pUVar3;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Level");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.JNOCGLGJCKH = pUVar4;
        }
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Inchant");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pUVar4 = pTVar2.GetComponent<UILabel>();
                this.FKDEIMEOOBL = pUVar4;
            }
            pUVar5 = new UISprite[6];
            this.MCAHEPGLOOO = pUVar5;
            uVar9 = 0;
            while (true)
            {
                if ((pUVar5.Length) <= (uVar9))
                {
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Frame_Legends");
                    bVar1 = pTVar2 == null;
                    if (bVar1)
                    {
                        pTVar2 = this.transform;
                        pTVar2 = pTVar2.Find("Frame_Legend");
                    }
                    bVar1 = pTVar2 != null;
                    if (bVar1)
                    {
                        pGVar8 = pTVar2.gameObject;
                        this.BOJEDACNLGE = pGVar8;
                        pGVar8 = pGVar8.gameObject;
                        UtilityClass.SetActiveSafe(pGVar8, false);
                    }
                    return;
                }
                pUVar5 = this.MCAHEPGLOOO;
                pTVar2 = this.transform;
                local_64 = uVar9;
                n = UtilityClass.StrFormat("GradeGroup/Grade{0}", local_64);
                pTVar2 = pTVar2.Find(n);
                pUVar3 = pTVar2.GetComponent<UISprite>();
                if ((pUVar5) == (null))
                {
                    break;
                }
                pUVar5[uVar9] = pUVar3;
                pUVar5 = this.MCAHEPGLOOO;
                uVar9 = (uVar9) + (1);
            }
        }
    }

    public void SetData_1(CharacterTableStr DMKNENCCNBM, EPARTY_TYPE KEKGGPKAPND, int ABHFMFJJJKM = 1, EquipmentCostumeStr CDFDNGMFLDD = default)
    {
        byte bVar1;
        bool bVar3;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        GameObject pGVar4;
        TableManager this_00;
        string pSVar5;
        UISprite[] pUVar7;
        UILabel pUVar8;
        UnityEngine.Object pOVar9;
        UISprite pUVar10;
        uint uVar11;
        EquipmentCostumeStr local_120;
        int local_64;
        CharRscTableStr auStack_f0 = new();

        local_64 = ABHFMFJJJKM;
        pOVar9 = this.BOJEDACNLGE;
        bVar3 = pOVar9 != null;
        if (bVar3)
        {
            pGVar4 = this.BOJEDACNLGE.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
        }
        local_120 = CDFDNGMFLDD;
        Inlined.FUN_01a25648(ref auStack_f0, DMKNENCCNBM, local_120);
        pUVar10 = this.CFKLGCLNNGO;
        UIUtilityClass.SetSprite(auStack_f0.mPortraitSprite, pUVar10);
        pUVar10 = this.JBEBMNLOEAA;
        bVar3 = pUVar10 != null;
        if (bVar3)
        {
            this_00 = TableManager.Instance;
            OMFLOJFMKNO = this_00.GetAttackRangeType(DMKNENCCNBM.mAttackRangeTableID);
            pGVar4 = this.JBEBMNLOEAA.gameObject;
            if (OMFLOJFMKNO == ECHAR_ATTACK_RANGE_TYPE.NONE)
            {
                UtilityClass.SetActiveSafe(pGVar4, false);
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar4, true);
                pUVar10 = this.JBEBMNLOEAA;
                pSVar5 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, KEKGGPKAPND, false);
                pUVar10.spriteName = pSVar5;
            }
        }
        uVar11 = 0;
        while (true)
        {
            if ((this.MCAHEPGLOOO.Length) <= (uVar11))
            {
                pUVar8 = this.JNOCGLGJCKH;
                bVar3 = pUVar8 != null;
                if (bVar3)
                {
                    pUVar8 = this.JNOCGLGJCKH;
                    pSVar5 = Inlined.FUN_024e61d4(local_64);
                    pUVar8.text = pSVar5;
                }
                pUVar8 = this.FKDEIMEOOBL;
                bVar3 = pUVar8 != null;
                if (bVar3)
                {
                    pGVar4 = this.FKDEIMEOOBL.gameObject;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                }
                pOVar9 = this.BOJEDACNLGE;
                bVar3 = pOVar9 != null;
                if ((bVar3) && ((DMKNENCCNBM.mLegendType) != (0)))
                {
                    pGVar4 = this.BOJEDACNLGE.gameObject;
                    UtilityClass.SetActiveSafe(pGVar4, true);
                }
                return;
            }
            pUVar7 = this.MCAHEPGLOOO;
            if ((pUVar7.Length) <= (uVar11))
            {
                break;
            }
            pUVar10 = pUVar7[uVar11];
            bVar3 = DMKNENCCNBM.mIsAwaken;
            if (((DMKNENCCNBM.mLegendType) == (0)) || ((bVar3) == (false)))
            {
                pSVar5 = UIUtilityClass.GetSpriteName_Grade((bVar3) != (false));
            }
            else
            {
                pSVar5 = UIUtilityClass.GetSpriteName_GradeLegend(true);
            }
            pUVar10.spriteName = pSVar5;
            pUVar7 = this.MCAHEPGLOOO;
            pGVar4 = pUVar7[uVar11].gameObject;
            bVar1 = DMKNENCCNBM.mGrade;
            UtilityClass.SetActiveSafe(pGVar4, (uVar11) < (bVar1));
            uVar11 = (uVar11) + (1);
        }
    }

    public void SetData(CharacterObj EANLOPNHBIE, EPARTY_TYPE KEKGGPKAPND, Action CLMJEMIFADL = null)
    {
        bool bVar2;
        GameObject pGVar3;
        TableManager this_00;
        UserInfo this_01;
        string pSVar4;
        UILabel pUVar5;
        UnityEngine.Object pOVar6;
        EquipmentCostumeStr local_2f0 = new();
        NexusObj GStack_200;
        CharacterTableStr local_1d0;

        pOVar6 = this.BOJEDACNLGE;
        bVar2 = pOVar6 != null;
        if (bVar2)
        {
            pGVar3 = this.BOJEDACNLGE.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
        }
        if ((EANLOPNHBIE.mChar_type) == EPvPCharacterType.CHARACTER)
        {
            this_00 = TableManager.Instance;
            GStack_200.mId = EANLOPNHBIE.mID;
        }
        else
        {
            this_00 = TableManager.Instance;
            this_01 = UserInfo.Instance;
            GStack_200 = this_01.mNexusObj;
        }
        local_1d0 = this_00.GetCharacterTable(GStack_200.mId);
        var local_1d0_1 = Inlined.FUN_01a25344(EANLOPNHBIE);
        var auStack_2c0 = local_1d0;
        local_2f0.mInsertTime = local_1d0_1.mInsertTime;
        this.SetData_1(auStack_2c0, KEKGGPKAPND, 1, local_2f0);
        pUVar5 = this.JNOCGLGJCKH;
        bVar2 = pUVar5 != null;
        if (bVar2)
        {
            pUVar5 = this.JNOCGLGJCKH;
            pSVar4 = Inlined.FUN_024e61d4(EANLOPNHBIE.mLevel);
            pUVar5.text = pSVar4;
        }
        pUVar5 = this.FKDEIMEOOBL;
        bVar2 = pUVar5 != null;
        if (bVar2)
        {
            pUVar5 = this.FKDEIMEOOBL;
            pSVar4 = UtilityClass.StrFormat("+{0}", EANLOPNHBIE.mEnchant_level);
            pUVar5.text = pSVar4;
            pGVar3 = this.FKDEIMEOOBL.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (EANLOPNHBIE.mEnchant_level) != (0));
        }
        pOVar6 = this.BOJEDACNLGE;
        bVar2 = pOVar6 != null;
        if (bVar2)
        {
            pGVar3 = this.BOJEDACNLGE.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (local_1d0.mLegendType) != (0));
        }
        if (((CLMJEMIFADL) != (null)) && ((local_1d0.mLegendType) != (0)))
        {
            CLMJEMIFADL.Invoke();
        }
        return;
    }

    public void SetEnabledLevel(bool IPLGELEFECC)
    {
        bool bVar1;
        UILabel x;

        x = this.JNOCGLGJCKH;
        bVar1 = x != null;
        if (bVar1)
        {
            this.JNOCGLGJCKH.enabled = IPLGELEFECC;
            return;
        }
        return;
    }

    public void SetData_2(CharacterTableStr DMKNENCCNBM, EPARTY_TYPE KEKGGPKAPND, int ABHFMFJJJKM, int CMMCNGCOKCP)
    {
        EquipmentCostumeStr uStack_78 = new();
        Inlined.FUN_01a2538c(ref uStack_78);
        uStack_78.mTableID = CMMCNGCOKCP;
        var GStack_130 = DMKNENCCNBM;
        var auStack_160 = uStack_78;
        this.SetData_1(GStack_130, KEKGGPKAPND, ABHFMFJJJKM, auStack_160);
        return;
    }
}