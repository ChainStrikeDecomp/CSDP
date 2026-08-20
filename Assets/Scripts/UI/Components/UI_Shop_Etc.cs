using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Shop_Etc : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UIScrollView IHNKHGMGELB;
    private UITable ODAMIKCNFEE;
    private UI_Shop_NormalSlot HJKAGCCIABM;
    private List<UI_Shop_NormalSlot> ADDKAAINAKP;
    private List<GameDefine.ShopStr> HLPNNJFFNAJ;
    private Action<GameDefine.ShopStr> CFBEMLFHCDL;
    public UI_Shop_Talk mTalk;
    private bool DEALLOODDFN;
    private GameObject NELPNOHAGDB;

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UIScrollView pUVar3;
        UITable pUVar4;
        GameObject pGVar5;
        UI_Shop_NormalSlot this_00;
        UI_Shop_Talk pUVar6;
        string n;

        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Scroll View");
        pUVar3 = pTVar2.GetComponent<UIScrollView>();
        this.IHNKHGMGELB = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Scroll View/Table");
        pUVar4 = pTVar2.GetComponent<UITable>();
        this.ODAMIKCNFEE = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Scroll View/Slot");
        pGVar5 = pTVar2.gameObject;
        if ((pGVar5) != (null))
        {
            this_00 = pGVar5.AddComponent<UI_Shop_NormalSlot>();
            this.HJKAGCCIABM = this_00;
            pGVar5 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pTVar2 = this.JJMOAMBLDHO.Find("Group_Character");
            pGVar5 = pTVar2.gameObject;
            if ((pGVar5) != (null))
            {
                pUVar6 = pGVar5.AddComponent<UI_Shop_Talk>();
                this.mTalk = pUVar6;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Btn_Chat");
                bVar1 = pTVar2 != null;
                pTVar2 = this.transform;
                n = "UI_Shop_Guild_Battle_Btn_Chat";
                if (bVar1)
                {
                    n = "Btn_Chat";
                }
                pTVar2 = pTVar2.Find(n);
                this.ChatSetting(pTVar2);
                return;
            }
        }
    }

    private void ChatSetting(Transform pTVar2)
    {
        throw new NotImplementedException();
    }

    public void Set(List<ShopStr> CLPCNOCINAL, Action<ShopStr> KECDAHMHGMD, bool GFIPEAAINFG)
    {
        throw new NotImplementedException();
    }

    public void Start()
    {
        IEnumerator routine;
        ChatManager this_00;

        routine = this.FirstPosition();
        this.StartCoroutine(routine);
        this_00 = ChatManager.Instance;
        this_00.SubscribeWhisper(this.NELPNOHAGDB);
        return;
    }

    private IEnumerator FirstPosition()
    {
        throw new NotImplementedException();
    }

    public UI_Shop_Etc()
    {
        List<UI_Shop_NormalSlot> this_00;

        this_00 = new();
        this.ADDKAAINAKP = this_00;
        return;
    }

}