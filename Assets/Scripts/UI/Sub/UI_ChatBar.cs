using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;

public class UI_ChatBar : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UI_Community_Chat.ChatLabel AFDAEOEMOCO;
    private TweenAlpha CJFHKOCHLFA;
    private GameObject JNBBENINIGL;
    private UIPanel DIPAEFNKOJG;
    private UISprite MHGONPEKLOG;
    private List<UI_Community_Chat.ChatLabel> JNBHFCANBHK;

    internal void Init_1(Transform DMPCKJLPPBC, eCHAT_TYPE MIKGDGFOFFE)
    {
        throw new NotImplementedException();
    }

    public override void Awake()
    {
        int iVar1;
        List<UI_Community_Chat.ChatLabel> pLVar2;
        Transform pTVar3;
        GameObject pGVar4;
        UI_Community_Chat.ChatLabel pDVar5;
        UI_Community_Chat.ChatLabel this_00;
        TweenAlpha pTVar6;
        UIPanel pUVar7;
        int index;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        this.JJMOAMBLDHO = this.LOOBBJGDEEF;
        pLVar2 = new();
        this.JNBHFCANBHK = pLVar2;
        pTVar3 = this.JJMOAMBLDHO.Find("BarBg/TableItem");
        pGVar4 = pTVar3.gameObject;
        pDVar5 = pGVar4.AddComponent<UI_Community_Chat.ChatLabel>();
        pLVar2.Add(pDVar5);
        pLVar2 = this.JNBHFCANBHK;
        pTVar3 = this.JJMOAMBLDHO.Find("Atype/TableItem");
        pGVar4 = pTVar3.gameObject;
        pDVar5 = pGVar4.AddComponent<UI_Community_Chat.ChatLabel>();
        pLVar2.Add(pDVar5);
        pLVar2 = this.JNBHFCANBHK;
        pTVar3 = this.JJMOAMBLDHO.Find("Btype/TableItem");
        pGVar4 = pTVar3.gameObject;
        pDVar5 = pGVar4.AddComponent<UI_Community_Chat.ChatLabel>();
        pLVar2.Add(pDVar5);
        pLVar2 = this.JNBHFCANBHK;
        pTVar3 = this.JJMOAMBLDHO.Find("Ctype/TableItem");
        pGVar4 = pTVar3.gameObject;
        pDVar5 = pGVar4.AddComponent<UI_Community_Chat.ChatLabel>();
        pLVar2.Add(pDVar5);
        index = 0;
        while (true)
        {
            iVar1 = this.JNBHFCANBHK.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            this_00 = this.JNBHFCANBHK[index];
            this_00.Awake();
            index = (index) + (1);
        }
        pGVar4 = this.gameObject;
        this.JNBBENINIGL = pGVar4;
        pTVar6 = this.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar6;
        pUVar7 = this.JJMOAMBLDHO.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = pUVar7;
        GKMEFHBPPKM = this.CJFHKOCHLFA.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UtilityClass.SetActiveSafe(JNBBENINIGL, false);
            DIPAEFNKOJG.alpha = 1;
        });
        pGVar4 = this.JNBBENINIGL;
        UtilityClass.SetActiveSafe(pGVar4, false);
        return;
    }

    public enum eCHAT_TYPE
    {
        NONE = 0,
        TYPE_A = 1,
        TYPE_B = 2,
        TYPE_C = 3,
        MAX_COUNT = 4
    }

    public void Init(Transform DMPCKJLPPBC)
    {
        UI_Community_Chat.ChatLabel pUVar1;
        UI_Community_Chat.ChatLabel this_00;
        UISprite pUVar2;
        Transform pTVar3;
        Vector3 VVar4;

        this.JJMOAMBLDHO.parent = DMPCKJLPPBC;
        pTVar3 = this.JJMOAMBLDHO;
        VVar4 = Vector3.one;
        pTVar3.localScale = VVar4;
        pTVar3 = this.JJMOAMBLDHO;
        VVar4 = Vector3.one;
        pTVar3.localPosition = VVar4;
        this.JNBBENINIGL.SetActive(true);
        pUVar1 = this.JNBHFCANBHK[0];
        this.AFDAEOEMOCO = pUVar1;
        this_00 = this.JNBHFCANBHK[0];
        pTVar3 = this_00.transform;
        pTVar3 = pTVar3.parent;
        pTVar3 = pTVar3.Find("Bg");
        pUVar2 = pTVar3.GetComponent<UISprite>();
        this.MHGONPEKLOG = pUVar2;
        this.JNBBENINIGL.SetActive(false);
        return;
    }

    public void InitBattle(Transform DMPCKJLPPBC)
    {
        UI_Community_Chat.ChatLabel pUVar1;
        UI_Community_Chat.ChatLabel this_00;
        UISprite this_01;
        Transform pTVar2;
        Vector3 VVar3;

        this.JJMOAMBLDHO.parent = DMPCKJLPPBC;
        pTVar2 = this.JJMOAMBLDHO;
        VVar3 = Vector3.one;
        pTVar2.localScale = VVar3;
        pTVar2 = this.JJMOAMBLDHO;
        VVar3 = Vector3.one;
        pTVar2.localPosition = VVar3;
        pUVar1 = this.JNBHFCANBHK[0];
        this.AFDAEOEMOCO = pUVar1;
        this_00 = this.JNBHFCANBHK[0];
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.parent;
        pTVar2 = pTVar2.Find("Bg");
        this_01 = pTVar2.GetComponent<UISprite>();
        this.MHGONPEKLOG = this_01;
        this_01.width = 500;
        return;
    }

    internal void SetLeftAnchor(Transform MAEPMFDOBHG, eCHAT_TYPE OMFLOJFMKNO, int MJHECMLALEI = 1)
    {
        throw new NotImplementedException();
    }
}