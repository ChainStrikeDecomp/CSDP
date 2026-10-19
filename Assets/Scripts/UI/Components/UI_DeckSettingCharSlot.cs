using UnityEngine;
using static GameDefine;

public class UI_DeckSettingCharSlot : MonoBehaviour
{
    private UI_PortraitInfo PGEGLPOPJAN;
    private GameObject BPNGIPFCEJA;
    private GameObject IAILGAGFNHE;
    private GameObject BOJEDACNLGE;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_PortraitInfo this_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Common_CharacterInfo");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_PortraitInfo>();
        this.PGEGLPOPJAN = this_00;
        this_00.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Frame_Legend");
        pGVar2 = pTVar1.gameObject;
        this.BOJEDACNLGE = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.PGEGLPOPJAN.transform;
        pTVar1 = pTVar1.Find("Leader");
        pGVar2 = pTVar1.gameObject;
        this.BPNGIPFCEJA = pGVar2;
        pTVar1 = pGVar2.transform;
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.PGEGLPOPJAN.transform;
        pTVar1 = pTVar1.Find("Unchoose");
        pGVar2 = pTVar1.gameObject;
        this.IAILGAGFNHE = pGVar2;
        return;
    }

    public void SetDate(BattleDeckObj BBGGMJFDACA, UI_Ready_Deck_List.eDECK_TYPE KGHHIFABKDJ)
    {
        bool value;
        UserInfo pUVar2;
        GuildWarManager pAVar3;
        WorldBossAttackManager this_01;
        GameObject pGVar4;
        UI_PortraitInfo this_02;
        int uVar5;
        CharacterObj auStack_a0;

        if ((BBGGMJFDACA.mType) == EPvPCharacterType.NEXUS)
        {
            pUVar2 = UserInfo.Instance;
            var GStack_250_00 = pUVar2.mNexusObj;
            var GStack_200 = GStack_250_00;
            var auStack_1d0 = UtilityClass.ChangeToCharObj(GStack_200);
            uVar5 = auStack_1d0.mGuildBattleDie;
            auStack_a0 = auStack_1d0;
        }
        else
        {
            pUVar2 = UserInfo.Instance;
            var auStack_1d0 = pUVar2.GetCharObj(BBGGMJFDACA.mCharUID);
            uVar5 = auStack_1d0.mGuildBattleDie;
            auStack_a0 = auStack_1d0;
        }
        pGVar4 = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(pGVar4, false);
        this_02 = this.PGEGLPOPJAN;
        var GStack_250 = auStack_a0;
        var auStack_310 = GStack_250;
        this_02.SetData(auStack_310, EPARTY_TYPE.USER, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.BOJEDACNLGE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        this.BPNGIPFCEJA.SetActive((BBGGMJFDACA.mIsLeader) != (false));
        if ((KGHHIFABKDJ) == (UI_Ready_Deck_List.eDECK_TYPE.WORLD_BOSS_ATTACK))
        {
            pGVar4 = this.IAILGAGFNHE;
            this_01 = WorldBossAttackManager.Instance;
            GStack_250 = auStack_a0;
            var auStack_3d0 = GStack_250;
            value = this_01.isBanChar(auStack_3d0);
        }
        else
        {
            if ((KGHHIFABKDJ) != (UI_Ready_Deck_List.eDECK_TYPE.GUILD_WAR_GOD))
            {
                pGVar4 = this.gameObject;
                pGVar4.SetActive(true);
                return;
            }
            pAVar3 = GuildWarManager.Instance;
            pGVar4 = this.IAILGAGFNHE;
            if (pAVar3.mPractice == false)
            {
                value = uVar5 == 2 || uVar5 == 3;
            }
            else
            {
                value = false;
            }
        }
        pGVar4.SetActive(value);
        pGVar4 = this.gameObject;
        pGVar4.SetActive(true);
        return;
    }

    public void Empty()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }


}