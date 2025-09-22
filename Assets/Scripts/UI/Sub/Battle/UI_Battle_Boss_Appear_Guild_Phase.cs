using UnityEngine;

public class UI_Battle_Boss_Appear_Guild_Phase : BaseSubUI
{
    public void Init()
    {
        Transform pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Back/Text");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        return;
    }

}