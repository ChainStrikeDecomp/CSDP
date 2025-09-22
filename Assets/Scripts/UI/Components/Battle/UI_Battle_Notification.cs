using UnityEngine;

public class UI_Battle_Notification : MonoBehaviour
{
    private UILabel DDNLDGNMECP;
    private TweenAlpha CJFHKOCHLFA;
    private WaitForSeconds GDOFDFHKIGE;

    public enum eDESCRIPTION
    {
        NONE = 0,
        REVIVAL = 1,
        NON_REVIVAL = 2,
        ATTACK = 3,
        NON_MOVE = 4
    }

    public UI_Battle_Notification()
    {
        GDOFDFHKIGE = new(2.0f);
    }

    public void Init()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TweenAlpha pTVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Sprite/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.DDNLDGNMECP = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Sprite");
        pTVar3 = pTVar1.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar3;
        return;
    }

}