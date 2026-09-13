using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_Char_Info_Btn_Collection_Effect : MonoBehaviour
{
    private List<GameObject> FOBADKCLOFK;
    private UIButton JODOPMJLKDP;
    private Transform CENMLGDHMHM;
    private readonly int HCKCCJMAMLD;
    public DelegateEvent mEvent;

    public delegate void DelegateEvent();

    public UI_Char_Info_Btn_Collection_Effect()
    {
        HCKCCJMAMLD = 5;
    }

    public void Awake()
    {
        int iVar1;
        List<GameObject> pLVar2;
        Transform pTVar3;
        UIButton pUVar4;
        string n;
        GameObject pDVar5;
        GameObject this_01;
        int index;
        int iStack_64;

        pLVar2 = new();
        this.FOBADKCLOFK = pLVar2;
        pTVar3 = this.transform;
        pUVar4 = pTVar3.GetComponent<UIButton>();
        this.JODOPMJLKDP = pUVar4;
        EventDelegate.Set(pUVar4.onClick, CollectionEffectClick);
        if ((0) < (this.HCKCCJMAMLD))
        {
            index = 0;
            do
            {
                pLVar2 = this.FOBADKCLOFK;
                pTVar3 = this.transform;
                iVar1 = (index) + (1);
                iStack_64 = iVar1;
                n = UtilityClass.StrFormat("Icon0{0}", iStack_64.ToString());
                pTVar3 = pTVar3.Find(n);
                pDVar5 = pTVar3.gameObject;
                pLVar2.Add(pDVar5);
                pDVar5 = this.FOBADKCLOFK[index];
                this_01 = pDVar5.gameObject;
                this_01.SetActive(false);
                index = iVar1;
            } while ((iVar1) < (this.HCKCCJMAMLD));
        }
        return;
    }

    public void CollectionEffectClick()
    {
        if ((this.mEvent) != (null))
        {
            this.mEvent.Invoke();
            return;
        }
        return;
    }

    public void MedalShow(int GEKMACMCMKK)
    {
        int iVar1;
        GameObject this_00;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.FOBADKCLOFK.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.FOBADKCLOFK[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.SetActive(((GEKMACMCMKK) + (-(1))) == (index));
            index = (index) + (1);
        }
    }
}