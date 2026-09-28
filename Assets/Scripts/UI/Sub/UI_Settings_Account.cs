using hive;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static hive.AuthV4;

[CanBack]
public class UI_Settings_Account : BaseSubUI
{
    private Dictionary<AuthV4.ProviderType, IDPObject> ODNLKDKBCIA;

    private class IDPObject
    {
        private GameObject PKINAHBMCLA;
        private GameObject CEAKCLDANCE;
        private GameObject DCBHMGNABJK;
    }

    public void Init()
    {
        bool bVar1;
        bool bVar2;
        ProviderType AVar3;
        int iVar4;
        IDPObject pUVar6;

        HiveV4Info.UpdatePlayer();
        var auStack_b8 = this.ODNLKDKBCIA.GetEnumerator();
        var pDStack_80 = auStack_b8;
        while (true)
        {
            var uVar5 = pDStack_80.MoveNext();
            if (!uVar5)
            {
                pDStack_80.Dispose();
                return;
            }
            var auStack_90 = pDStack_80.Current;
            AVar3 = auStack_90.Key;
            bVar1 = HiveV4Info.IsProvidedType(AVar3);
            bVar2 = HiveV4Info.IsIP_China;
            if (bVar2)
            {
                auStack_90 = pDStack_80.Current;
                iVar4 = (int)auStack_90.Key;
                if ((iVar4) == (2))
                {
                    auStack_90 = pDStack_80.Current;
                    pUVar6 = auStack_90.Value;
                    pUVar6.SetActive(true, true);
                }
                else
                {
                    auStack_90 = pDStack_80.Current;
                    pUVar6 = auStack_90.Value;
                    pUVar6.SetActive(bVar1, false);
                }
            }
            else
            {
                auStack_90 = pDStack_80.Current;
                pUVar6 = auStack_90.Value;
                pUVar6.SetActive(bVar1, false);
            }
            auStack_90 = pDStack_80.Current;
            pUVar6 = auStack_90.Value;
            auStack_90 = pDStack_80.Current;
            AVar3 = auStack_90.Key;
            bVar1 = HiveV4Info.IsConnected(AVar3);
            if ((pUVar6) == (null))
            {
                break;
            }
            pUVar6.UpdateState(bVar1);
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager pTVar2;
        string pSVar3;
        UIButton pUVar4;
        IDPObject pUVar5;
        List<EventDelegate> GKMEFHBPPKM;
        Dictionary<ProviderType, IDPObject> pDVar8;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Title/Label_Title");
        this_00 = pTVar1.GetComponent<UILabel>();
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("server_msg0020");
        this_00.text = pSVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Btn_Exit");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar4.onClick;
        EventDelegate.Set(GKMEFHBPPKM, UI_Settings_Account_c__Awake_b__2_0);
        pTVar1 = this.LOOBBJGDEEF.Find("Grid");
        pDVar8 = this.ODNLKDKBCIA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("game_option_008");
        pUVar5 = new(pTVar1, "Hive", pSVar3, UI_Settings_Account__Awake_b__2_1);
        pDVar8[ProviderType.HIVE] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("title0009");
        pUVar5 = new(pTVar1, "Facebook", pSVar3, UI_Settings_Account__Awake_b__2_2);
        pDVar8[ProviderType.FACEBOOK] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("title0011");
        pUVar5 = new(pTVar1, "Google", pSVar3, UI_Settings_Account__Awake_b__2_3);
        pDVar8[ProviderType.GOOGLE] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("title0010");
        pUVar5 = new(pTVar1, "IOS", pSVar3, UI_Settings_Account__Awake_b__2_4);
        pDVar8[ProviderType.APPLE] = pUVar5;
        pDVar8 = this.ODNLKDKBCIA;
        pUVar5 = new(pTVar1, "Apple", "Sign in with Apple", UI_Settings_Account__Awake_b__2_5);
        pDVar8[ProviderType.SIGNIN_APPLE] = pUVar5;
        return;
    }

    public UI_Settings_Account()
    {
        Dictionary<ProviderType, IDPObject> this_00;

        this_00 = new();
        this.ODNLKDKBCIA = this_00;
        return;
    }
}