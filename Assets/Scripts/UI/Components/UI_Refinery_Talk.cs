using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Refinery_Talk : MonoBehaviour
{
    private UILabel OCMPNJINJPO;
    private UI_Refinery.eSTATE LLADDCOAGMM;
    private readonly string[] DOKPMNNECCP;
    private readonly string[] FFCFCDJMLLM;
    private readonly string[] LFCBLMKMNFH;
    private readonly string[] OLFLOMBAKIN;

    public void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        UIButton pUVar3;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.OCMPNJINJPO = pUVar2;
        pUVar3 = this.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.SetTalk);
        return;
    }

    public UI_Refinery_Talk()
    {
        string[] pSVar1;

        pSVar1 = new string[3];
        pSVar1[0] = "refinery_npc_equipment_disassemble_01";
        pSVar1[1] = "refinery_npc_equipment_disassemble_02";
        pSVar1[2] = "refinery_npc_equipment_disassemble_03";
        this.DOKPMNNECCP = pSVar1;
        pSVar1 = new string[4];
        pSVar1[0] = "refinery_npc_relec_making_01";
        pSVar1[1] = "refinery_npc_relec_making_02";
        pSVar1[2] = "refinery_npc_relec_making_03";
        pSVar1[3] = "refinery_npc_relec_making_04";
        this.FFCFCDJMLLM = pSVar1;
        pSVar1 = new string[3];
        pSVar1[0] = "refinery_npc_directionstone_making_01";
        pSVar1[1] = "refinery_npc_directionstone_making_02";
        pSVar1[2] = "refinery_npc_directionstone_making_03";
        this.LFCBLMKMNFH = pSVar1;
        pSVar1 = new string[4];
        pSVar1[0] = "refinery_npc_equipment_making_01";
        pSVar1[1] = "refinery_npc_equipment_making_02";
        pSVar1[2] = "refinery_npc_equipment_making_03";
        pSVar1[3] = "refinery_npc_equipment_making_04";
        this.OLFLOMBAKIN = pSVar1;
        return;
    }

    public void SetData(UI_Refinery.eSTATE DJGCFHHJPLL)
    {
        this.LLADDCOAGMM = DJGCFHHJPLL;
        this.SetTalk();
        return;
    }

    public void SetTalk()
    {
        string LNENGBAHBKI;
        UILabel this_00;

        this_00 = this.OCMPNJINJPO;
        LNENGBAHBKI = this.GetTalk(this.LLADDCOAGMM);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public string GetTalk(UI_Refinery.eSTATE DJGCFHHJPLL)
    {
        bool bVar1;
        int uVar2;
        DescriptionTableStr GVar3;
        RandomClass this_00;
        TableManager this_01;
        string pSVar5;
        string[] pSVar6;
        string[] pSVar7;

        switch (DJGCFHHJPLL)
        {
            case UI_Refinery.eSTATE.DISMANTLE:
                pSVar6 = this.DOKPMNNECCP;
                this_00 = RandomClass.Instance;
                pSVar7 = this.DOKPMNNECCP;
                break;
            case UI_Refinery.eSTATE.DIRECTION:
                pSVar6 = this.LFCBLMKMNFH;
                this_00 = RandomClass.Instance;
                pSVar7 = this.LFCBLMKMNFH;
                break;
            case UI_Refinery.eSTATE.EQUIP:
                pSVar6 = this.OLFLOMBAKIN;
                this_00 = RandomClass.Instance;
                pSVar7 = this.OLFLOMBAKIN;
                break;
            case UI_Refinery.eSTATE.RELIC:
                pSVar6 = this.FFCFCDJMLLM;
                this_00 = RandomClass.Instance;
                pSVar7 = this.FFCFCDJMLLM;
                break;
            default:
                return string.Empty;
        }
        uVar2 = this_00.Random_BaseInt(0, pSVar7.Length, false);
        if ((pSVar6) != (null))
        {
            pSVar5 = pSVar6[uVar2];
            this_01 = TableManager.Instance;
            bVar1 = string.IsNullOrEmpty(pSVar5);
            if (bVar1)
            {
                GVar3.mText = String.Empty;
            }
            else
            {
                bVar1 = this_01.OPGEHBMFCID.ContainsKey(pSVar5);
                if (!(bVar1))
                {
                    pSVar5 = this_01.GetDescription_Local(pSVar5);
                    return pSVar5;
                }
                GVar3 = this_01.OPGEHBMFCID[pSVar5];
            }
            return GVar3.mText;
        }
        return string.Empty;
    }
}