using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_WorldMap_ClearReward : MonoBehaviour
{
    private UISprite PHLKOKIHKLC;
    private UIProgressBar MBHCEFCIDOL;
    private UILabel JNJHONPEEPC;
    private GameObject JJBEGHDKADI;
    private UIButton PLMGLMGOCNB;
    private UILabel GFGAADFGLEE;
    private UIPlayTween DMEIKBMANDK;
    private UIToggle IFCAJIIDHPM;

    public void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UISprite pUVar5;
        UIProgressBar pUVar6;
        GameObject pGVar7;
        UIButton pUVar8;
        UIToggle this_00;
        List<EventDelegate> pLVar10;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Clear_Reward_Item/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("scenario_sclass_reward2");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Bar/Label_Reward");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("scenario_sclass_reward1");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Box_Event/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("scenario_sclass_reward1");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Clear_Reward_Icon/Background");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Gauge_Base/Guage");
        pUVar6 = pTVar1.GetComponent<UIProgressBar>();
        this.MBHCEFCIDOL = pUVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Gauge_Base/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.JNJHONPEEPC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Gauge_Base/Sprite");
        pGVar7 = pTVar1.gameObject;
        this.JJBEGHDKADI = pGVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Box_Event/Label_Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GFGAADFGLEE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Box_Event");
        var pUVar6_1 = pTVar1.GetComponent<UIPlayTween>();
        this.DMEIKBMANDK = pUVar6_1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Clear_Reward_Item");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        this.PLMGLMGOCNB = pUVar8;
        pLVar10 = pUVar8.onClick;
        EventDelegate.Set(pLVar10, this.ClickGet);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Clear_Reward_Icon");
        this_00 = pTVar1.GetComponent<UIToggle>();
        this.IFCAJIIDHPM = this_00;
        this_00.Set(false, true);
        pLVar10 = this.IFCAJIIDHPM.onChange;
        EventDelegate.Set(pLVar10, () =>
        {
            bool ELPCBILDDOO;

            ELPCBILDDOO = this.IFCAJIIDHPM.value;
            this.ClickTooltip(ELPCBILDDOO);
            return;
        });
        return;
    }

    public void ClickGet()
    {
        ComplexType GVar1;
        GameInfo this_01;
        NetworkManager this_02;
        HttpData_GetDungeonSRankReward BMNGCPCMGPJ;

        this_01 = GameInfo.Instance;
        GVar1 = this_01.CurrentComplex;
        this_02 = NetworkManager.Instance;
        BMNGCPCMGPJ = new(GVar1);
        this_02.SendPacket<HttpData_GetDungeonSRankReward>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
        {
            EGAME_GOODS_TYPE uVar1;
            int iVar3;
            List<object> this_00;
            GameInfo this_01;
            Dictionary<string, object> GDCDAPAAKAG;
            UserInfo pUVar4;
            List<RewardItemObj.Item> this_02;
            int index;
            RewardItemObj item;
            EquipmentObj GStack_360;
            CharacterObj GStack_318;
            ItemObj GStack_90;

            this_00 = KPKFOPLHEJN["reward_item_list"] as List<object>;
            this_01 = GameInfo.Instance;
            this_01.AddChapterSRank(GVar1);
            var method_00 = new List<RewardItemObj>();
            iVar3 = this_00.Count;
            if ((0) < (iVar3))
            {
                index = 0;
                do
                {
                    GDCDAPAAKAG = this_00[index] as Dictionary<string, object>;
                    item = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                    this_02 = item.mReward_item_obj_list;
                    method_00.Add(item);
                    uVar1 = item.mItemType;
                    if ((uVar1) == (EGAME_GOODS_TYPE.EQUIPMENT))
                    {
                        pUVar4 = UserInfo.Instance;
                        var auStack_198 = this_02[0];
                        GStack_360 = auStack_198.mEquipObj;
                        pUVar4.AddNewEquip(GStack_360);
                    }
                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                    {
                        pUVar4 = UserInfo.Instance;
                        var auStack_198 = this_02[0];
                        pUVar4.AddItemObj(auStack_198.mItemObj);
                    }
                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                    {
                        pUVar4 = UserInfo.Instance;
                        var auStack_198 = this_02[0];
                        var auStack_258 = auStack_198;
                        GStack_318 = auStack_258.mCharObj;
                        pUVar4.AddNewChar(GStack_318);
                    }
                    index = (index) + (1);
                    iVar3 = this_00.Count;
                } while ((index) < (iVar3));
            }
            this.ShowRewardPopup(method_00, 0);
            this.Refresh();
        }, true);
        return;
    }

    public void Refresh()
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        GameObject pGVar4;
        string LNENGBAHBKI;
        GameObject this_00;
        UISprite this_01;
        UIProgressBar this_02;
        UILabel this_03;
        UILabel this_04;
        UIToggle this_05;

        bVar1 = this.GotReward();
        if (bVar1)
        {
            pGVar4 = this.gameObject;
            bVar1 = false;
        }
        else
        {
            this_01 = this.PHLKOKIHKLC;
            this_01.spriteName = this.GetSpriteName();
            this_02 = this.MBHCEFCIDOL;
            uVar2 = this.GetSRankCount();
            iVar3 = this.GetNeedCount();
            this_02.value = (uVar2) / ((float)iVar3);
            this_03 = this.JNJHONPEEPC;
            this_03.text = this.GetProgressText();
            this_04 = this.GFGAADFGLEE;
            LNENGBAHBKI = this.GetTooltipText();
            this_04.text = LNENGBAHBKI;
            this_05 = this.IFCAJIIDHPM;
            this_05.value = false;
            pGVar4 = this.JJBEGHDKADI;
            uVar2 = this.GetNeedCount();
            iVar3 = this.GetSRankCount();
            pGVar4.SetActive((uVar2) <= (iVar3));
            this_00 = this.PLMGLMGOCNB.gameObject;
            uVar2 = this.GetNeedCount();
            iVar3 = this.GetSRankCount();
            this_00.SetActive((uVar2) <= (iVar3));
            pGVar4 = this.DMEIKBMANDK.gameObject;
            pGVar4.SetActive(false);
            pGVar4 = this.gameObject;
            bVar1 = true;
        }
        pGVar4.SetActive(bVar1);
        return;
    }

    public void ClickTooltip(bool ELPCBILDDOO)
    {
        GameObject pGVar1;
        bool ELPCBILDDOO_00;
        UIPlayTween this_00;
        pGVar1 = this.DMEIKBMANDK.gameObject;
        pGVar1.SetActive(true);
        this_00 = this.DMEIKBMANDK;
        if (ELPCBILDDOO)
        {
            pGVar1 = this_00.gameObject;
            pGVar1.SetActive(true);
            this_00 = this.DMEIKBMANDK;
            ELPCBILDDOO_00 = true;
        }
        else
        {
            ELPCBILDDOO_00 = false;
        }
        this_00.Play(ELPCBILDDOO_00);
        return;
    }

    public int GetNeedCount()
    {
        ComplexType LNIJFEPBLEF;
        TableManager this_00;
        GameInfo this_01;
        Scenario_SClass_Reward GStack_38;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        LNIJFEPBLEF = this_01.CurrentComplex;
        GStack_38 = this_00.GetScenarioSClassReward(LNIJFEPBLEF);
        return GStack_38.mCount;
    }

    public string GetProgressText()
    {
        int uVar1;
        int uVar2;
        string pSVar3;
        int iStack_28;
        int iStack_24;

        uVar1 = this.GetSRankCount();
        uVar2 = this.GetNeedCount();
        if ((uVar1) < (uVar2))
        {
            iStack_24 = this.GetSRankCount();
        }
        else
        {
            iStack_24 = this.GetNeedCount();
        }
        iStack_28 = this.GetNeedCount();
        pSVar3 = UtilityClass.StrFormat("{0}/{1}", iStack_24, iStack_28);
        return pSVar3;
    }

    public string GetSpriteName()
    {
        ComplexType GVar1;
        GameInfo this_00;
        string ppSVar2;

        this_00 = GameInfo.Instance;
        GVar1 = this_00.CurrentComplex;
        if (GVar1 == ComplexType.NORMAL)
        {
            ppSVar2 = "ui_stage_clear_normal";
        }
        else if (GVar1 == ComplexType.HARD)
        {
            ppSVar2 = "ui_stage_clear_hardl";
        }
        else if (GVar1 == ComplexType.HELL)
        {
            ppSVar2 = "ui_stage_clear_hell-02";
        }
        else
        {
            ppSVar2 = string.Empty;
        }
        return ppSVar2;
    }

    public int GetSRankCount()
    {
        ComplexType GVar1;
        int DKFIDMMMPEN;
        ComplexType GVar2;
        bool uVar3;
        TableManager pTVar4;
        ChapterStr[] pGVar5;
        GameInfo pGVar7;
        int iVar11;
        StageIndex AGIPMJPHLMJ;
        int uVar12;

        pTVar4 = TableManager.Instance;
        pGVar5 = pTVar4.GetChapters(GameDefine.ChapterType.NormalBattle);
        uVar12 = 0;
        iVar11 = 0;
        while (true)
        {
            if ((pGVar5.Length) <= (uVar12))
            {
                return iVar11;
            }
            GVar1 = pGVar5[uVar12].mGrade;
            pGVar7 = GameInfo.Instance;
            if ((pGVar7) == (null))
            {
                break;
            }
            GVar2 = pGVar7.CurrentComplex;
            if ((GVar1) == (GVar2))
            {
                AGIPMJPHLMJ = GameDefine.StageIndex.Stage1;
                do
                {
                    pTVar4 = TableManager.Instance;
                    var GStack_198 = pTVar4.GetStage(pGVar5[uVar12].mID, AGIPMJPHLMJ);
                    DKFIDMMMPEN = GStack_198.mID;
                    pGVar7 = GameInfo.Instance;
                    var auStack_1d0 = pGVar7.GetStageInProgress(DKFIDMMMPEN);
                    var pSStack_a0 = auStack_1d0;
                    uVar3 = pSStack_a0.mRank.Equals(BattleRank.S);
                    AGIPMJPHLMJ = (AGIPMJPHLMJ) + 1;
                    iVar11 = (iVar11) + ((uVar3) ? 1 : 0);
                } while ((AGIPMJPHLMJ) != (GameDefine.StageIndex.MAX));
            }
            uVar12 = (uVar12) + (1);
        }
        return 0;
    }

    public string GetTooltipText()
    {
        ComplexType GVar1;
        GameInfo this_00;
        TableManager this_01;
        string pSVar2;
        string ppSVar3;

        this_00 = GameInfo.Instance;
        GVar1 = this_00.CurrentComplex;
        if ((GVar1) == (GameDefine.ComplexType.HELL))
        {
            this_01 = TableManager.Instance;
            ppSVar3 = "scenario_sclass_reward4";
        }
        else if (GVar1 == GameDefine.ComplexType.HARD)
        {
            this_01 = TableManager.Instance;
            ppSVar3 = "scenario_sclass_reward3";
        }
        else
        {
            if ((GVar1) != (GameDefine.ComplexType.NORMAL))
            {
                return string.Empty;
            }
            this_01 = TableManager.Instance;
            ppSVar3 = "scenario_sclass_reward6";
        }
        pSVar2 = this_01.GetDescription(ppSVar3);
        return pSVar2;
    }

    public bool GotReward()
    {
        bool bVar1;
        ComplexType LNIJFEPBLEF;
        GameInfo this_00;
        GameInfo this_01;

        this_00 = GameInfo.Instance;
        this_01 = GameInfo.Instance;
        LNIJFEPBLEF = this_01.CurrentComplex;
        bVar1 = this_00.IsAcquire_ChapterSRank(LNIJFEPBLEF);
        return bVar1;
    }

    public void ShowRewardPopup(List<RewardItemObj> DOKENLMDLFF, int FGNBLEPEEJI)
    {
        int iVar2;
        UIManager this_01;
        UI_Popup_Reward this_02;
        TableManager pTVar3;
        string GAFAKDPMIEG;
        string JOPFAMBEBEI;
        List<RewardItemObj> this_04;
        RewardItemObj LDINNJBBFJJ;

        var nIndex = FGNBLEPEEJI;
        var rewardItemObjs = DOKENLMDLFF;
        iVar2 = DOKENLMDLFF.Count;
        if ((iVar2) <= (FGNBLEPEEJI))
        {
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
        pTVar3 = TableManager.Instance;
        GAFAKDPMIEG = pTVar3.GetDescription("scenario_sclass_reward2");
        pTVar3 = TableManager.Instance;
        JOPFAMBEBEI = pTVar3.GetDescription("scenario_sclass_reward5");
        this_04 = rewardItemObjs;
        LDINNJBBFJJ = this_04[nIndex];
        this_02.Init(GAFAKDPMIEG, JOPFAMBEBEI, LDINNJBBFJJ, () =>
        {
            this.ShowRewardPopup(rewardItemObjs, (nIndex) + (1));
            return;
        }, 0, string.Empty);
        this_02.Show(true, null);
        return;
    }

}