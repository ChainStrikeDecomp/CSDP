using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Result_Sub_RepeatBattle : MonoBehaviour
{
    private UIToggle MOKNJOMKKFL; // 0x18
    private GameDefine.EBATTLE_RESULT_TYPE JOEPFJACBNN; // 0x20

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UIToggle pUVar3;
        GameInfo pGVar4;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar5;
        Callback this_02;
        GameObject this_03;
        List<EventDelegate> GKMEFHBPPKM;
        ChapterStr GStack_148;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_CheckBox/Toggle_Check");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.MOKNJOMKKFL = pUVar3;
        pGVar4 = GameInfo.Instance;
        GStack_148 = pGVar4.CurrentChapter;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_CheckBox/Label_Repeat");
        this_00 = pTVar2.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("battleready0064");
        this_00.text = LNENGBAHBKI;
        pUVar3 = this.MOKNJOMKKFL;
        bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.REPEAT_BATTLE);
        if (bVar1)
        {
            bVar1 = UIUtilityClass.IsValidRepeatStage();
        }
        else
        {
            bVar1 = false;
        }
        pUVar3.value = bVar1;
        pUVar5 = this.MOKNJOMKKFL.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, UI_Result_Sub_RepeatBattle__Awake_b__2_0);
        if ((GStack_148.mBattle_repeat) < (1))
        {
            this_03 = this.gameObject;
            bVar1 = false;
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            var GStack_148_1 = pGVar4.CurrentStage;
            if ((GStack_148_1.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
            {
                pGVar4 = GameInfo.Instance;
                GStack_148 = pGVar4.CurrentChapter;
                if ((GStack_148.mType) != ChapterType.Event)
                {
                    pGVar4 = GameInfo.Instance;
                    GStack_148 = pGVar4.CurrentChapter;
                    if ((GStack_148.mType) != ChapterType.Awaken_Material)
                    {
                        this_03 = this.gameObject;
                        bVar1 = false;
                        this_03.SetActive(bVar1);
                        return;
                    }
                }
            }
            this_03 = this.gameObject;
            bVar1 = true;
        }
        this_03.SetActive(bVar1);
        return;
    }
}