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

    public void DoVisit()
    {
        int iVar1;
        GameObject pDVar2;
        int iVar3;

        iVar3 = 0;
        while (true)
        {
            iVar1 = this.mListVisitShow.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            pDVar2 = this.mListVisitShow[iVar3];
            UtilityClass.SetActiveSafe(pDVar2, true);
            iVar3 = (iVar3) + (1);
        }
        iVar3 = 0;
        while (true)
        {
            iVar1 = this.mListVisitHide.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            pDVar2 = this.mListVisitHide[iVar3];
            UtilityClass.SetActiveSafe(pDVar2, false);
            iVar3 = (iVar3) + (1);
        }
        return;
    }

}