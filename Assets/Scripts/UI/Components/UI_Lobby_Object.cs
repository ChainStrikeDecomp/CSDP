using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Lobby_Object : MonoBehaviour
{
    public List<GameObject> mListVisitShow;
    public List<GameObject> mListVisitHide;

    public UI_Lobby_Object()
    {
        List<GameObject> pLVar1;

        pLVar1 = new();
        this.mListVisitShow = pLVar1;
        pLVar1 = new();
        this.mListVisitHide = pLVar1;
    }

    internal void DoVisit()
    {
        throw new NotImplementedException();
    }
}