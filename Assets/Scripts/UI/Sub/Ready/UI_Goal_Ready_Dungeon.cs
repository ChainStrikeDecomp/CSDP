using System;
using UnityEngine;

public class UI_Goal_Ready_Dungeon : BaseSubUI
{
    private Data[] DHCIFAOFEFL;
    private Info JHKHEGDLCAG;
    private GameObject KHANLAKGJMP;

    public struct Data
    {
        public UILabel mLbIng;
        public UILabel mLbClear;
        public UILabel mLbFail;
        public GameObject mGo;
    }

    public struct Info
    {
        public UILabel mLbInfo;
        public UISprite mSpRange;
    }

    public void Init()
    {
        Data[] pUVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UILabel pUVar4;
        UISprite pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UITable[] pUVar8;
        UITable pUVar10;
        uint uVar11;
        uint uStack_64;

        pUVar1 = new Data[2];
        this.DHCIFAOFEFL = pUVar1;
        uVar11 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar11))
            {
                this.JHKHEGDLCAG.mLbInfo = null;
                this.JHKHEGDLCAG.mSpRange = null;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Info");
                pGVar3 = pTVar2.gameObject;
                this.KHANLAKGJMP = pGVar3;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Info/Info0/Label");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                this.JHKHEGDLCAG.mLbInfo = pUVar4;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Info/Info0/Label/Mark");
                pUVar5 = pTVar2.GetComponent<UISprite>();
                this.JHKHEGDLCAG.mSpRange = pUVar5;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Goal/Label_Goal");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("battleresult_0025");
                pUVar4.text = pSVar7;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Info/Label_Info");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("battleready0037");
                pUVar4.text = pSVar7;
                this.Refresh(false);
                pUVar8 = this.GetComponentsInChildren<UITable>();
                uVar11 = 0;
                while (true)
                {
                    if ((pUVar8.Length) <= (uVar11))
                    {
                        return;
                    }
                    pUVar10 = pUVar8[uVar11];
                    if ((pUVar10) == (null))
                    {
                        break;
                    }
                    pUVar10.Reposition();
                    uVar11 = (uVar11) + (1);
                }
            }
            pUVar1 = this.DHCIFAOFEFL;
            pTVar2 = this.transform;
            uStack_64 = uVar11;
            pSVar7 = UtilityClass.StrFormat("Parent/Grid/Goal/Goal{0}", uStack_64.ToString());
            pTVar2 = pTVar2.Find(pSVar7);
            pGVar3 = pTVar2.gameObject;
            pUVar1[uVar11].mGo = pGVar3;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar11].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Ing");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar11].mLbIng = pUVar4;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar11].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Clear");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            if ((pUVar1.Length) <= (uVar11))
            {
                break;
            }
            pUVar1[uVar11].mLbClear = pUVar4;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar11].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Fail");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar11].mLbFail = pUVar4;
            pUVar1 = this.DHCIFAOFEFL;
            uVar11 = (uVar11) + (1);
        }
    }

    private void Refresh(bool NOPIEHJJNJD)
    {
        throw new NotImplementedException();
    }

    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    internal void SetInfoData()
    {
        throw new NotImplementedException();
    }
}