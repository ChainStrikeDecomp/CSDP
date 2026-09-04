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

    public void OnEventPress()
    {
        bool bVar1;
        string LNENGBAHBKI;
        UILabel pUVar2;
        Object x;

        bVar1 = string.IsNullOrEmpty(this.mDescriptionID);
        if (!(bVar1))
        {
            pUVar2 = this.mTipLabel;
            bVar1 = pUVar2 != null;
            if (bVar1)
            {
                pUVar2 = this.mTipLabel;
                LNENGBAHBKI = Helper.GetDescription(this.mDescriptionID);
                pUVar2.text = LNENGBAHBKI;
            }
        }
        x = this.mTipObject;
        bVar1 = x != null;
        if (bVar1)
        {
            this.mTipObject.SetActive(true);
        }
        bVar1 = string.IsNullOrEmpty(this.mSoundTableID);
        if (bVar1)
        {
            return;
        }
        SoundHelper.Play(this.mSoundTableID, 0.0f);
        return;
    }


    public void OnEventRelease()
    {
        bool bVar1;
        Object x;

        x = this.mTipObject;
        bVar1 = x != null;
        if (bVar1)
        {
            this.mTipObject.SetActive(false);
            return;
        }
        return;
    }

}