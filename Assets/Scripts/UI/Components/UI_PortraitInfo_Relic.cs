using UnityEngine;
using static GameDefine;

public class UI_PortraitInfo_Relic : MonoBehaviour
{
    private UISprite ELBIEHFFNCN;
    private GameObject[] BPBCGCCPDHF;
    private UISprite ADPGKHJFOIO;
    private UISprite KHMNBGHIMDF;

    public void Init()
    {
        Transform pTVar1;
        UISprite pUVar2;
        GameObject[] pGVar3;
        string n;
        GameObject pGVar4;
        int uVar7;
        int iStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("SetIcon");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.ELBIEHFFNCN = pUVar2;
        pGVar3 = new GameObject[3];
        this.BPBCGCCPDHF = pGVar3;
        uVar7 = 0;
        while (true)
        {
            if ((pGVar3.Length) <= (uVar7))
            {
                break;
            }
            pGVar3 = this.BPBCGCCPDHF;
            pTVar1 = this.transform;
            iStack_64 = (uVar7) + (1);
            n = UtilityClass.StrFormat("Enchant/{0}", iStack_64.ToString());
            pTVar1 = pTVar1.Find(n);
            pGVar4 = pTVar1.gameObject;
            pGVar3[uVar7] = pGVar4;
            pGVar3 = this.BPBCGCCPDHF;
            uVar7 = (uVar7) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait/Back");
        if ((pTVar1) != (null))
        {
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar2;
            return;
        }
    }

    public void SetData(EquipmentObj DKEENLDPPDI, bool EPLLLKGOCIE)
    {
        int iVar1;
        TableManager this_00;
        string LNENGBAHBKI;
        UISprite this_01;
        GameObject[] pGVar3;
        GameObject BGPFPBHEKJL;
        int uVar4;
        int[] pIVar5;
        EquipmentMainStr GStack_120;
        EquipmentMainStr GStack_b8;

        this_00 = TableManager.Instance;
        GStack_b8 = this_00.GetEquipmentMainTable(DKEENLDPPDI.mID);
        GStack_120 = GStack_b8;
        this.SetData_1(GStack_120, false);
        pIVar5 = DKEENLDPPDI.mSub_opt_value_list;
        this_01 = this.KHMNBGHIMDF;
        LNENGBAHBKI = UIUtilityClass.GetSpriteName_EquipBackground(pIVar5.Length);
        this_01.spriteName = LNENGBAHBKI;
        uVar4 = 0;
        while (true)
        {
            if ((this.BPBCGCCPDHF.Length) <= (uVar4))
            {
                return;
            }
            pGVar3 = this.BPBCGCCPDHF;
            if ((pGVar3.Length) <= (uVar4))
            {
                break;
            }
            BGPFPBHEKJL = pGVar3[uVar4];
            iVar1 = DKEENLDPPDI.mEnchantLevel;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (uVar4) < (iVar1));
            uVar4 = (uVar4) + (1);
        }
    }

    public void SetData_1(EquipmentMainStr FBHNKICLOLC, bool EPLLLKGOCIE)
    {
        string LNENGBAHBKI;
        UISprite pUVar2;

        pUVar2 = this.ELBIEHFFNCN;
        var bVar1 = FBHNKICLOLC.mSetType;
        UIUtilityClass.SetSprite_EquipSetOption(pUVar2, bVar1);
        pUVar2 = this.KHMNBGHIMDF;
        LNENGBAHBKI = UIUtilityClass.GetSpriteName_EquipBackground(-(1));
        pUVar2.spriteName = LNENGBAHBKI;
        UIUtilityClass.SetCommonRsc(this.ADPGKHJFOIO, FBHNKICLOLC.mResource);
        return;
    }

}