using UnityEngine;

public class UI_Screen_Flash : BaseSubUI
{
    private UISprite CKNDHLGGLNC;
    private TweenAlpha GGNLNENJHKN;

    public void Init()
    {
        Transform pTVar1;
        UISprite pUVar2;
        TweenAlpha pTVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("sprScreenFlash");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.CKNDHLGGLNC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("sprScreenFlash");
        pTVar3 = pTVar1.GetComponent<TweenAlpha>();
        this.GGNLNENJHKN = pTVar3;
        return;
    }

}