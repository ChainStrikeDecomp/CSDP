using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class Base_UI_Ready : BaseSubUI
{
    protected UI_UPGridReuse OKANNJAGFLH;
    protected GameDefine.CharacterObj[] FKMGCHPHCGI;
    protected UI_Ready_LeaderSlot HAJCHLCHPKB;
    protected UI_Ready_LeaderSlot CCKAMELLDDF;
    protected UILabel LBPNDNABHID;
    protected UILabel GADFFFOFAKA;
    protected bool CEJDHGKAMBK;
    protected UILabel KCEEOHCFJBA;
    protected UISprite GEEGEJJPFEB;
    protected GameDefine.CharacterObj FNFGNLGLPEC;
    protected UISprite ELOEDJOJBCH;
    protected UIToggle GPOHJPHOOCH;
    protected UIToggle ANMNHMMGMOJ;
    private WaitForSeconds NMCHHCHCDLJ;
    private Coroutine LKNPJICBPJF;
    private GameDefine.CharacterObj _HNBGDMOLAPN_k__BackingField;
    private GameDefine.CharacterObj _JLMABHJKALN_k__BackingField;

    public enum eTEAM
    {
        _1 = 0,
        _2 = 1
    }

    public void Start()
    {
        GameInfo pGVar1;
        ChapterStr GStack_1b0;
        ChapterStr GStack_128_1;
        StageStr GStack_128;

        pGVar1 = GameInfo.Instance;
        GStack_128 = pGVar1.CurrentStage;
        SoundHelper.Play(GStack_128.mSoundBattleReady, 0.0f);
        pGVar1 = GameInfo.Instance;
        GStack_1b0 = pGVar1.CurrentChapter;
        if ((GStack_1b0.mType) != ChapterType.Cronous)
        {
            pGVar1 = GameInfo.Instance;
            GStack_128_1 = pGVar1.CurrentChapter;
            if ((GStack_128_1.mType) != ChapterType.PVP)
            {
                pGVar1 = GameInfo.Instance;
                pGVar1.InitRepeatBattle();
            }
        }
        return;
    }

    public Base_UI_Ready()
    {
        WaitForSeconds this_00;

        this_00 = new(1.0f);
        this.NMCHHCHCDLJ = this_00;
    }

    public virtual void SetLeader(GameDefine.CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }

    public virtual void SetLeader(GameDefine.CharacterObj EANLOPNHBIE, eTEAM FDIGAHNJJNK)
    {
        throw new NotImplementedException();
    }

    public virtual UI_Ready_Arrangement_Slot_MyCharacter GetArrangedSlot(GameDefine.CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }

    public virtual void ClearSeletedChar()
    {
        throw new NotImplementedException();
    }

    protected virtual void SetCharList(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        throw new NotImplementedException();
    }

    protected virtual void ShowPlayerInfo(GameDefine.CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }

    protected virtual bool IsValidStart(List<GameDefine.CharacterObj> IAJBENMNGCK, bool JLKOEHCCOLN = true)
    {
        throw new NotImplementedException();
    }

    protected virtual bool GuildWarIsValidStart(List<GameDefine.CharacterObj> IAJBENMNGCK)
    {
        throw new NotImplementedException();
    }

    protected virtual void ClickListSlot(GameDefine.CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }

    protected virtual void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        throw new NotImplementedException();
    }
}