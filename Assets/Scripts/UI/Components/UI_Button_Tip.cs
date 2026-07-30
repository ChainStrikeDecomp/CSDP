using System.Collections.Generic;
using UnityEngine;

public class UI_Button_Tip : MonoBehaviour
{
    public GameObject mTipObject;
    public UILabel mTipLabel;
    public string mDescriptionID;
    public string mSoundTableID;

    public void Awake()
    {
        Transform this_00;
        UIEventTrigger pUVar1;
        List<EventDelegate> pLVar3;

        this_00 = this.transform;
        pUVar1 = this_00.GetComponent<UIEventTrigger>();
        pLVar3 = pUVar1.onPress;
        EventDelegate.Add(pLVar3, OnEventPress);
        pLVar3 = pUVar1.onRelease;
        EventDelegate.Add(pLVar3, OnEventRelease);
        return;
    }

    private void OnEventPress()
    {

    }

    private void OnEventRelease()
    {

    }
}