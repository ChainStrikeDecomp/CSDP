using UnityEngine;
using static GameDefine;

public class UI_PortraitInfo_Equip : MonoBehaviour
{
    private UISprite ELBIEHFFNCN;
    private UILabel PDEIGAGHPCD;
    private UISprite[] MCAHEPGLOOO;
    private UISprite ADPGKHJFOIO;
    private UISprite KHMNBGHIMDF;
    private Transform BMKFAAKBNII;
    private Transform ADKLOJEGLPM;
    private Transform IHDNLGODEHB;
    private Transform GALLOGLCGEO;
    private GameObject FGJMAIIAEPM;

    public void Init()
    {
        bool bVar1;
        Transform pTVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        UISprite[] pUVar5;
        string n;
        GameObject pGVar8;
        uint uVar10;
        uint local_64;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("SetIcon");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.ELBIEHFFNCN = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Inchant");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.PDEIGAGHPCD = pUVar4;
        }
        pUVar5 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar5;
        uVar10 = 0;
        while (true)
        {
            if ((pUVar5.Length) <= (uVar10))
            {
                break;
            }
            pUVar5 = this.MCAHEPGLOOO;
            pTVar2 = this.transform;
            local_64 = uVar10;
            n = UtilityClass.StrFormat("GradeGroup/Grade{0}", local_64.ToString());
            pTVar2 = pTVar2.Find(n);
            pUVar3 = pTVar2.GetComponent<UISprite>();
            pUVar5[uVar10] = pUVar3;
            pUVar5 = this.MCAHEPGLOOO;
            uVar10 = (uVar10) + (1);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Portrait");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Portrait/Back");
        if ((pTVar2) != (null))
        {
            pUVar3 = pTVar2.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Portrait/Item_Lock");
            this.BMKFAAKBNII = pTVar2;
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pGVar8 = this.BMKFAAKBNII.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Disassemble");
            this.IHDNLGODEHB = pTVar2;
            this.SetDismantled(false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Sell");
            this.ADKLOJEGLPM = pTVar2;
            this.SetSold(false);
            pTVar2 = this.transform;
            if ((pTVar2) != (null))
            {
                pTVar2 = pTVar2.Find("Portrait/Item_Option");
                this.GALLOGLCGEO = pTVar2;
                this.SetOption(false);
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Icon_WorldBoss");
                bVar1 = pTVar2 != null;
                if (bVar1)
                {
                    pGVar8 = pTVar2.gameObject;
                    this.FGJMAIIAEPM = pGVar8;
                    pGVar8 = pTVar2.gameObject;
                    pGVar8.SetActive(false);
                }
                return;
            }
        }
    }

    public void SetDismantled(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject this_00;
        Transform x;

        x = this.IHDNLGODEHB;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = this.IHDNLGODEHB.gameObject;
        this_00.SetActive(HMJKFJGNEOP);
        return;
    }

    public void SetOption(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject this_00;
        Transform x;

        x = this.GALLOGLCGEO;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = this.GALLOGLCGEO.gameObject;
        this_00.SetActive(HMJKFJGNEOP);
        return;
    }

    public void SetSold(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject this_00;
        Transform x;

        x = this.ADKLOJEGLPM;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = this.ADKLOJEGLPM.gameObject;
        this_00.SetActive(HMJKFJGNEOP);
        return;
    }

    public void SetData_1(GameDefine.EquipmentMainStr FBHNKICLOLC, bool EPLLLKGOCIE)
    {
        GameDefine.EEQUIPMENT_SET_TYPE bVar1;
        bool bVar2;
        GameObject pGVar3;
        string LNENGBAHBKI;
        UILabel x;
        UISprite[] pUVar5;
        UISprite pUVar6;
        Object x_00;
        uint uVar7;

        this.Show(true);
        x = this.PDEIGAGHPCD;
        bVar2 = x != null;
        if (bVar2)
        {
            pGVar3 = this.PDEIGAGHPCD.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
        }
        uVar7 = 0;
        while (true)
        {
            if ((this.MCAHEPGLOOO.Length) <= (uVar7))
            {
                break;
            }
            pUVar5 = this.MCAHEPGLOOO;
            pGVar3 = pUVar5[uVar7].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            uVar7 = (uVar7) + (1);
        }
        if (((FBHNKICLOLC.mSlot) != GameDefine.EEQUIPMENT_SLOT.SET_STONE) && ((0) < (FBHNKICLOLC.mGrade)))
        {
            uVar7 = 0;
            do
            {
                if ((uVar7) < (this.MCAHEPGLOOO.Length))
                {
                    pUVar5 = this.MCAHEPGLOOO;
                    pGVar3 = pUVar5[uVar7].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                }
                uVar7 = (uVar7) + (1);
            } while ((uVar7) < (FBHNKICLOLC.mGrade));
        }
        pUVar6 = this.ELBIEHFFNCN;
        bVar1 = FBHNKICLOLC.mSetType;
        UIUtilityClass.SetSprite_EquipSetOption(pUVar6, bVar1);
        pUVar6 = this.KHMNBGHIMDF;
        LNENGBAHBKI = UIUtilityClass.GetSpriteName_EquipBackground(-1);
        pUVar6.spriteName = LNENGBAHBKI;
        UIUtilityClass.SetCommonRsc(this.ADPGKHJFOIO, FBHNKICLOLC.mResource);
        x_00 = this.FGJMAIIAEPM;
        bVar2 = x_00 != null;
        if (bVar2)
        {
            this.FGJMAIIAEPM.SetActive((FBHNKICLOLC.mIsWorldBoss) != (false));
            return;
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

    public void SetData(EquipmentObj DKEENLDPPDI, bool EPLLLKGOCIE)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        string pSVar5;
        GameObject pGVar6;
        UISprite pUVar9;
        UILabel pUVar10;
        UISprite[] pUVar11;
        Object x;
        int[] pIVar12;
        int uVar13;
        EquipmentObj GStack_1c8;
        int local_17c;
        EquipmentObj GStack_178;
        EquipmentMainStr GStack_130;
        EquipmentMainStr GStack_c8;

        this.Show(true);
        pTVar4 = TableManager.Instance;
        GStack_c8 = pTVar4.GetEquipmentMainTable(DKEENLDPPDI.mID);
        GStack_130 = GStack_c8;
        this.SetData_1(GStack_130, false);
        pIVar12 = DKEENLDPPDI.mSub_opt_value_list;
        pUVar9 = this.KHMNBGHIMDF;
        pSVar5 = UIUtilityClass.GetSpriteName_EquipBackground(pIVar12.Length);
        pUVar9.spriteName = pSVar5;
        pUVar10 = this.PDEIGAGHPCD;
        bVar2 = pUVar10 != null;
        if (bVar2)
        {
            pUVar10 = this.PDEIGAGHPCD;
            GStack_178 = DKEENLDPPDI;
            local_17c = UIUtilityClass.GetEquipEnchant(GStack_178);
            pSVar5 = UtilityClass.StrFormat("+{0}", local_17c);
            pUVar10.text = pSVar5;
            pGVar6 = this.PDEIGAGHPCD.gameObject;
            GStack_1c8 = DKEENLDPPDI;
            iVar3 = UIUtilityClass.GetEquipEnchant(GStack_1c8);
            UtilityClass.SetActiveSafe(pGVar6, (iVar3) != (0));
        }
        uVar13 = 0;
        while (true)
        {
            if ((this.MCAHEPGLOOO.Length) <= (uVar13))
            {
                var uVar13_1 = DKEENLDPPDI.mMain_opt_type;
                this.SetOption(uVar13_1 == EEQUIPMENT_STAT_TYPE.ATTACK_RATE || uVar13_1 == EEQUIPMENT_STAT_TYPE.DEFENSE_RATE || uVar13_1 == EEQUIPMENT_STAT_TYPE.HP_RATE);
                x = this.FGJMAIIAEPM;
                bVar2 = x != null;
                if (bVar2)
                {
                    pGVar6 = this.FGJMAIIAEPM;
                    pTVar4 = TableManager.Instance;
                    GStack_c8 = pTVar4.GetEquipmentMainTable(DKEENLDPPDI.mID);
                    pGVar6.SetActive((GStack_c8.mIsWorldBoss) != (false));
                }
                return;
            }
            pUVar11 = this.MCAHEPGLOOO;
            if ((pUVar11.Length) <= (uVar13))
            {
                break;
            }
            pUVar9 = pUVar11[uVar13];
            iVar1 = DKEENLDPPDI.mEnchantLevel;
            pSVar5 = UIUtilityClass.GetSpriteName_Grade((iVar1) == (0x10));
            pUVar9.spriteName = pSVar5;
            uVar13 = (uVar13) + (1);
        }
    }

    public void LockItem(bool FBLHDFJALGJ)
    {
        bool bVar2;
        TableManager this_00;
        GameObject BGPFPBHEKJL;
        Transform x;

        x = this.BMKFAAKBNII;
        bVar2 = x != null;
        if (!(bVar2))
        {
            return;
        }
        this_00 = TableManager.Instance;
        if ((this_00) != (null))
        {
            bVar2 = this_00.IsBlockedFunctionControl("309006");
            if ((this.BMKFAAKBNII) != (null))
            {
                BGPFPBHEKJL = this.BMKFAAKBNII.gameObject;
                if (bVar2)
                {
                    FBLHDFJALGJ = false;
                }
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, FBLHDFJALGJ);
                return;
            }
        }
    }
}