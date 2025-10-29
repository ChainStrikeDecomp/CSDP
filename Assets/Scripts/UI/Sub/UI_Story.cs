using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Story : BaseSubUI
{
    private const int JFPNLDGAKHI = 315;
    private BaseStoryUI BIHLBHMCMDL;
    private UIPanel DIPAEFNKOJG;

    public int PanelDepth
    {
        get
        {
            if (DIPAEFNKOJG != null)
            {
                return DIPAEFNKOJG.depth;
            }
            return 315;
        }
    }

    public override void CustomBackFunction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        string AACDGMKJPIM;

        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("common_msg0026");
        AACDGMKJPIM = String.Empty;
        this_00.ShowYesNo_1(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, "common0011", "common0012", (IHDIMAPMCNH) =>
        {
            if (IHDIMAPMCNH != UI_MessageBox.Action.Yes) return;
            BIHLBHMCMDL.Skip();
        });
        return;
    }

    public void Run(Story.Enum.MainType OMFLOJFMKNO, List<StoryTableStr> NPCGMCIPLPE)
    {
        bool bVar1;
        GameObject this_00;
        Transform pTVar2;
        UIManager this_01;
        Story.Enum.MainType uVar3;
        BaseStoryUI pBVar5;
        UIPanel pUVar6;

        uVar3 = OMFLOJFMKNO;
        pBVar5 = null;
        if (((int)OMFLOJFMKNO) < 61)
        {
            if (!new Story.Enum.MainType[]
            {
                Story.Enum.MainType.GameEnter,
                Story.Enum.MainType.GameLeave,
                Story.Enum.MainType.RankCondition,
                Story.Enum.MainType.GameLeave_Small,
                Story.Enum.MainType.Round1_Leave,
                Story.Enum.MainType.Round2_Enter,
                Story.Enum.MainType.Round2_Leave,
                Story.Enum.MainType.Round3_Enter,
                Story.Enum.MainType.Book
            }.Contains(uVar3))
            {
                if (!new Story.Enum.MainType[]
                {
                    Story.Enum.MainType.Dialogue,
                    Story.Enum.MainType.GameLeave_Dialogue,
                    Story.Enum.MainType.Quest,
                    Story.Enum.MainType.ChapterStory
                }.Contains(uVar3))
                {
                    if ((uVar3) == Story.Enum.MainType.Prologue)
                    {
                        this_00 = this.gameObject;
                        pBVar5 = this_00.AddComponent<Prologue>();
                    }
                }
                else
                {
                    this_00 = this.gameObject;
                    pBVar5 = this_00.AddComponent<Dialogue>();
                }
            }
            else
            {
                this_00 = this.gameObject;
                pBVar5 = this_00.AddComponent<Message>();
            }
        }
        this.BIHLBHMCMDL = pBVar5;
        bVar1 = pBVar5 != null;
        if (!(bVar1))
        {
            this_01 = UIManager.Instance;
            this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Story);
            return;
        }
        pUVar6 = this.DIPAEFNKOJG;
        bVar1 = pUVar6 == null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pUVar6 = pTVar2.GetComponent<UIPanel>();
            this.DIPAEFNKOJG = pUVar6;
        }
        pBVar5 = this.BIHLBHMCMDL;
        pTVar2 = this.transform;
        pBVar5.Init(pTVar2, NPCGMCIPLPE);
        this.BIHLBHMCMDL.Run();
        return;
    }
}