using UnityEngine;

public class UI_Battle_SpellInfo : MonoBehaviour
{
    private UILabel IJNGANLJIPE;
    private TweenAlpha CJFHKOCHLFA;
    private readonly int OGEHMFJEOAK;

    public void OnDisable()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.CJFHKOCHLFA.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public UI_Battle_SpellInfo()
    {
        OGEHMFJEOAK = 60653;
    }

    public void Init()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TweenAlpha this_00;
        GameObject BGPFPBHEKJL;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Spells info/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.IJNGANLJIPE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Spells info");
        this_00 = pTVar1.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = this_00;
        this_00.enabled = false;
        BGPFPBHEKJL = this.CJFHKOCHLFA.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

}