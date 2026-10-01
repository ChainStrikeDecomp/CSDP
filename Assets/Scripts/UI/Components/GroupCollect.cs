using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class GroupCollect : MonoBehaviour
{
    private UILabel KDDHIPEDJEI;
    private UILabel HJOOALJDKKC;
    private UILabel NPGOAOGDAHN;
    private UILabel GOMBECAKCHC;
    private GameObject JPOKOKHHONC;
    private GameObject NCCBPKAPMNN;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Default");
        pGVar2 = pTVar1.gameObject;
        this.JPOKOKHHONC = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Active");
        pGVar2 = pTVar1.gameObject;
        this.NCCBPKAPMNN = pGVar2;
        pTVar1 = this.JPOKOKHHONC.transform;
        pTVar1 = pTVar1.Find("Label_Main");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.KDDHIPEDJEI = pUVar3;
        pTVar1 = this.JPOKOKHHONC.transform;
        pTVar1 = pTVar1.Find("Label_Sub");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NPGOAOGDAHN = pUVar3;
        pTVar1 = this.NCCBPKAPMNN.transform;
        pTVar1 = pTVar1.Find("Label_Main");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HJOOALJDKKC = pUVar3;
        pTVar1 = this.NCCBPKAPMNN.transform;
        pTVar1 = pTVar1.Find("Label_Sub");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GOMBECAKCHC = pUVar3;
        this.NCCBPKAPMNN.SetActive(false);
        return;
    }

    public void ChangeMainLabel(int GEKMACMCMKK)
    {
        TableManager this_00;
        string pSVar1;
        UILabel pUVar2;
        int iStack_34;

        pUVar2 = this.KDDHIPEDJEI;
        this_00 = TableManager.Instance;
        iStack_34 = GEKMACMCMKK;
        pSVar1 = UtilityClass.StrFormat("collection_set_{0}", iStack_34);
        pSVar1 = this_00.GetDescription(pSVar1);
        pUVar2.text = pSVar1;
        pUVar2 = this.HJOOALJDKKC;
        pSVar1 = this.KDDHIPEDJEI.text;
        pUVar2.text = pSVar1;
        return;
    }

    public void ChangeActive(bool POCNBNHDDBG)
    {
        this.JPOKOKHHONC.SetActive(!POCNBNHDDBG);
        this.NCCBPKAPMNN.SetActive(POCNBNHDDBG);
        return;
    }

    public void ChangeSubLabel(ECHARACTER_STAT_TYPE LEOJJGELECE, ECHARACTER_STAT_TYPE HFGKJGGEGHD, int GEKMACMCMKK)
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar4;
        string ppSVar5;
        UILabel pUVar6;

        pTVar2 = TableManager.Instance;
        var auStack_78 = pTVar2.GetCollectionEffectTableInfo_1(LEOJJGELECE, HFGKJGGEGHD);
        iVar1 = auStack_78.mValueList[(GEKMACMCMKK) + (-(1))];
        switch (HFGKJGGEGHD)
        {
            case ECHARACTER_STAT_TYPE.HP:
                ppSVar5 = "collection_set_6";
                break;
            case ECHARACTER_STAT_TYPE.ATTACK:
                ppSVar5 = "collection_set_7";
                break;
            case ECHARACTER_STAT_TYPE.DEFENSE:
                ppSVar5 = "collection_set_8";
                break;
            case ECHARACTER_STAT_TYPE.SUPPORT:
                ppSVar5 = "collection_set_9";
                break;
            default:
                ppSVar5 = UtilityClass.StrFormat("collection_set_", (int)LEOJJGELECE + 5);
                break;
        }
        pSVar4 = ppSVar5;
        pUVar6 = this.NPGOAOGDAHN;
        pTVar2 = TableManager.Instance;
        pSVar4 = pTVar2.GetDescription(pSVar4);
        pSVar4 = UtilityClass.StrFormat(pSVar4, iVar1);
        pUVar6.text = pSVar4;
        pUVar6 = this.GOMBECAKCHC;
        pSVar4 = this.NPGOAOGDAHN.text;
        if ((pUVar6) != (null))
        {
            pUVar6.text = pSVar4;
            return;
        }
    }

    public void DefaultSubLabel(string HHEHJIFAAEB, int GJFGDJHLAGM)
    {
        TableManager this_00;
        string pSVar1;
        UILabel pUVar2;
        int iStack_34;

        pUVar2 = this.NPGOAOGDAHN;
        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription(HHEHJIFAAEB);
        iStack_34 = GJFGDJHLAGM;
        pSVar1 = UtilityClass.StrFormat(pSVar1, iStack_34);
        pUVar2.text = pSVar1;
        pUVar2 = this.GOMBECAKCHC;
        pSVar1 = this.NPGOAOGDAHN.text;
        pUVar2.text = pSVar1;
        return;
    }
}