using System.Collections.Generic;
using System;
using UnityEngine;
using static EventDelegate;
using System.Linq;

public class UI_Ready_Arrangement_Slot_Enemy : MonoBehaviour
{
    public GameDefine.CharacterPlacementTableStr EnemyTable;
    private Vector2 _LDFJLLMAGKE_k__BackingField;
    private UILabel JNOCGLGJCKH;
    private UISprite JBEBMNLOEAA;
    private List<UISprite> MCAHEPGLOOO;
    private UISprite CFKLGCLNNGO;
    private GameObject PCOGMOHJNCL;
    private UILabel PDEIGAGHPCD;
    private bool CJOODFKECHI;
    private Action<int, Vector2, GameDefine.EDIRECTION> GGDKKKEJLNG;
    private GameObject KLILFDIPAHP;
    private bool PEPKIBHAJFO;
    private GameObject FMIGHDHKNDB;
    private GameObject FHFELOKIFPL;
    private WaitForSeconds HHCNOOGABGG;
    private bool AEBLGJOPHCP;
    private GameObject DACMHDIKLMA;
    private GameObject NBCHCEKHCNA;
    private TweenColor JJMIGCDLDIC;
    private TweenAlpha[] JDNFNKALGKL;

    public UI_Ready_Arrangement_Slot_Enemy()
    {
        WaitForSeconds this_00;

        this.PEPKIBHAJFO = true;
        this_00 = new(0.3f);
        this.HHCNOOGABGG = this_00;
        this.AEBLGJOPHCP = true;
    }

    public void Init(Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        GameObject pGVar5;
        List<UISprite> pLVar6;
        string n;
        UISprite pUVar7;
        int iVar10;
        int iStack_74;

        this._LDFJLLMAGKE_k__BackingField.x = POPOPJDMDDO.x;
        this._LDFJLLMAGKE_k__BackingField.y = POPOPJDMDDO.y;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Level");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Moverange");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.JBEBMNLOEAA = pUVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("InAttackRange");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar5 = pTVar2.gameObject;
            this.PCOGMOHJNCL = pGVar5;
        }
        pLVar6 = new();
        this.MCAHEPGLOOO = pLVar6;
        iVar10 = 0;
        do
        {
            iStack_74 = iVar10;
            n = UtilityClass.StrFormat("Common_CharacterInfo/GradeGroup/Grade{0}", iStack_74.ToString());
            pLVar6 = this.MCAHEPGLOOO;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find(n);
            pUVar7 = pTVar2.GetComponent<UISprite>();
            pLVar6.Add(pUVar7);
            iVar10 = (iVar10) + (1);
        } while ((iVar10) != (6));
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Portrait");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar4;
        pTVar2 = this.transform;
        var pUVar7_et = pTVar2.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar7_et.onPress, UI_Ready_Arrangement_Slot_Enemy_DoPress);
        EventDelegate.Set(pUVar7_et.onRelease, UI_Ready_Arrangement_Slot_Enemy_DoRelease);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Boss");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar5 = pTVar2.gameObject;
            this.KLILFDIPAHP = pGVar5;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo");
        pGVar5 = pTVar2.gameObject;
        this.FMIGHDHKNDB = pGVar5;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Secret");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar5 = pTVar2.gameObject;
            this.FHFELOKIFPL = pGVar5;
            UtilityClass.SetActiveSafe(pGVar5, false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Inchant");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.PDEIGAGHPCD = pUVar3;
        }
        this.InitChainSkill();
        return;
    }

}