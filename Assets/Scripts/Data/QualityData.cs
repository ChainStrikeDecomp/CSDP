using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class QualityData : MonoBehaviour
{
    private static List<QualityData> GEDMMKKCMHL;
    public List<GameObject> hideChildsWhenLowGraphicQuality;

    public void OnEnable()
    {
        bool bVar1;
        List<QualityData> this_00;
        List<QualityData> this_01;

        this_00 = QualityData.GEDMMKKCMHL;
        bVar1 = this_00.Contains(this);
        if (bVar1)
        {
            return;
        }
        this_01 = QualityData.GEDMMKKCMHL;
        this_01.Add(this);
        return;
    }

    public void OnDisable()
    {
        bool bVar1;
        List<QualityData> pLVar2;

        pLVar2 = QualityData.GEDMMKKCMHL;
        bVar1 = pLVar2.Contains(this);
        if (!(bVar1))
        {
            return;
        }
        pLVar2 = QualityData.GEDMMKKCMHL;
        pLVar2.Remove(this);
        return;
    }

    public void Awake()
    {
        this.Init(GameDefine.EGRAPHIC_QUALITY_TYPE.NONE);
        return;
    }

    public void Init(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM = GameDefine.EGRAPHIC_QUALITY_TYPE.NONE)
    {
        if (EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.LOW)
        {
            EODEHPPLFGM = (EGRAPHIC_QUALITY_TYPE)LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        }
        if ((EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.LOW) && ((this.hideChildsWhenLowGraphicQuality) != (null)))
        {
            foreach(var child in hideChildsWhenLowGraphicQuality)
            {
                child.SetActive(false);
            }
        }
        return;
    }

    public static void SetGraphicQuality(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        bool bVar1;
        int iVar2;
        QualityData pDVar3;
        int index;
        List<QualityData> pLVar4;

        index = 0;
        while (true)
        {
            pLVar4 = QualityData.GEDMMKKCMHL;
            iVar2 = pLVar4.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pLVar4 = QualityData.GEDMMKKCMHL;
            if ((pLVar4) == (null))
            {
                break;
            }
            pDVar3 = pLVar4[index];
            bVar1 = pDVar3 != null;
            if (bVar1)
            {
                pLVar4 = QualityData.GEDMMKKCMHL;
                pDVar3 = pLVar4[index];
                pDVar3.Init(EODEHPPLFGM);
            }
            index = (index) + (1);
        }
    }

    static QualityData()
    {
        GEDMMKKCMHL = new();
    }
}