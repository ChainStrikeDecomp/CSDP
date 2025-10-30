using System.Collections.Generic;
using static EventDelegate;
using UnityEngine;
using static GameDefine.StoryTableStr;
using static GameDefine;
using System.Linq;

public class Message : BaseStoryUI
{
    private UIButton JKEIBKOIJJM;
    private UILabel DDNLDGNMECP;
    private UILabel LJGPIBIDCMC;
    private Dictionary<Story.Enum.Position, UISprite> MBNNNAGFODB;

    public override void Prepare()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIEventTrigger pUVar3;
        UILabel pUVar4;
        UIButton pUVar6;
        TableManager this_00;
        string LNENGBAHBKI;
        Dictionary<Story.Enum.Position, UISprite> pDVar8;

        pTVar1 = this.TrRoot;
        pTVar1 = pTVar1.Find("Message");
        pGVar2 = pTVar1.gameObject;
        this.GoBase = pGVar2;
        pGVar2 = this.GoBase;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("DialogBox");
        pUVar3 = pTVar1.GetComponent<UIEventTrigger>();
        pGVar2 = this.GoBase;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("DialogBox/Text");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.DDNLDGNMECP = pUVar4;
        pGVar2 = this.GoBase;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("DialogBox/Name");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar4;
        EventDelegate.Set(pUVar3.onClick, () =>
        {
            Next();
        });
        pGVar2 = this.GoBase;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("Button_Skip");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        this.JKEIBKOIJJM = pUVar6;
        EventDelegate.Set(pUVar6.onClick, () =>
        {
            Skip();
        });
        pGVar2 = this.GoBase;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("Button_Skip/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("common0065");
        pUVar4.text = LNENGBAHBKI;
        pDVar8 = this.MBNNNAGFODB;
        pGVar2 = this.GoBase;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("Left/Portrait_Left");
        var pUVar3_spr = pTVar1.GetComponent<UISprite>();
        pDVar8[Story.Enum.Position.LEFT] = pUVar3_spr;
        pDVar8 = this.MBNNNAGFODB;
        pGVar2 = this.GoBase;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("Right/Portrait_Right");
        pUVar3_spr = pTVar1.GetComponent<UISprite>();
        pDVar8[Story.Enum.Position.RIGHT] = pUVar3_spr;
        return;
    }

    public override void Show(StoryTableStr HHHAAPFAKPI)
    {
        bool bVar2;
        bool bVar3;
        Story.Enum.Position uVar4;
        int BNIBFABJFMI;
        bool uVar5;
        UISprite AFGHGGHIJIN;
        TableManager pTVar7;
        GameObject BGPFPBHEKJL;
        long lVar8;
        long lVar9;
        Narrator[] pGVar10;
        string pSVar11;
        Color CVar13;
        Dictionary<Story.Enum.Position, UISprite>.Enumerator pDStack_198;
        Dictionary<Story.Enum.Position, UISprite>.Enumerator pDStack_b0;
        StoryRscTableStr GStack_110;
        StoryRscTableStr GStack_f0;
        CharRscTableStr pDStack_198_char;

        pDStack_198 = this.MBNNNAGFODB.GetEnumerator();
        pDStack_b0 = pDStack_198;
        while (true)
        {
            uVar5 = pDStack_b0.MoveNext();
            if (!uVar5)
            {
                break;
            }
            var auVar12 = pDStack_b0.Current;
            var auStack_d0 = auVar12;
            AFGHGGHIJIN = auStack_d0.Value;
            pGVar10 = HHHAAPFAKPI.mNarrators;
            auVar12 = pDStack_b0.Current;
            auStack_d0 = auVar12;
            uVar4 = auStack_d0.Key;
            var uStack_c0 = pGVar10[(int)uVar4];
            bVar2 = Inlined.FUN_01b28c08(uStack_c0);
            pSVar11 = uStack_c0.mRscName;
            if (bVar2)
            {
                bVar3 = Story.Manager.IsAwaken(pSVar11);
                pSVar11 = uStack_c0.mRscName;
                if (bVar3)
                {
                    GStack_110 = Story.Manager.GetRsc(pSVar11);
                    pSVar11 = GStack_110.mAwakenCharRscID;
                }
                else
                {
                    GStack_f0 = Story.Manager.GetRsc(pSVar11);
                    pSVar11 = GStack_f0.mNormalCharRscID;
                }
                pTVar7 = TableManager.Instance;
                BNIBFABJFMI = pTVar7.GetCharacterResourceTabelID(pSVar11);
                if ((BNIBFABJFMI) != (0))
                {
                    pTVar7 = TableManager.Instance;
                    pDStack_198_char = pTVar7.GetCharResourceTable(BNIBFABJFMI);
                    pSVar11 = pDStack_198_char.mPortraitIngame;
                    UIUtilityClass.SetSprite(pSVar11, AFGHGGHIJIN);
                    AFGHGGHIJIN.MakePixelPerfect();
                }
                pGVar10 = HHHAAPFAKPI.mNarrators;
                auVar12 = pDStack_b0.Current;
                auStack_d0 = auVar12;
                uVar4 = auStack_d0.Key;
                if ((pGVar10[(int)uVar4].mState) == Story.Enum.NarratorState.Dark)
                {
                    CVar13 = Color.gray;
                    AFGHGGHIJIN.color = CVar13;
                }
                else
                {
                    CVar13 = Color.white;
                    AFGHGGHIJIN.color = CVar13;
                }
            }
            BGPFPBHEKJL = AFGHGGHIJIN.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar2);
        }
        pDStack_b0.Dispose();
        lVar9 = -(1);
        lVar8 = 0;
        while (true)
        {
            pGVar10 = HHHAAPFAKPI.mNarrators;
            if (pGVar10[lVar8].mState == Story.Enum.NarratorState.Normal)
            {
                break;
            }
            lVar9 = (lVar9) + (1);
            lVar8 = (lVar8) + 1;
            if ((1) < (lVar9))
            {
                this.LJGPIBIDCMC.text = HHHAAPFAKPI.mName;
                this.DDNLDGNMECP.text = HHHAAPFAKPI.mText;
                SoundHelper.Play(HHHAAPFAKPI.mVoiceSoundTableID, 0.0f);
                return;
            }
        }
        this.LJGPIBIDCMC.pivot = (UIWidget.Pivot)(lVar9 + 4);
        this.LJGPIBIDCMC.text = HHHAAPFAKPI.mName;
        this.DDNLDGNMECP.text = HHHAAPFAKPI.mText;
        SoundHelper.Play(HHHAAPFAKPI.mVoiceSoundTableID, 0.0f);
        return;
    }

    public Message() : base()
    {
        Dictionary<Story.Enum.Position, UISprite> this_00;

        this_00 = new();
        this.MBNNNAGFODB = this_00;
        return;
    }
}