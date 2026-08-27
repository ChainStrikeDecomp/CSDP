using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Login_Reward_Popup : BaseSubUI
{
    private UILabel PNECDFJGFPH;
    private UILabel GFPEABLIJKD;
    private UIGrid MENOGHPGLEG;
    private GameObject PPKDKONCJNG;
    private TweenScale NJKHJBCOFME;
    private Dictionary<int, UI_Login_Reward_Popup_Slot> EJBAGHNMAJE;
    private bool DPJFDGEHFIB;
    private static int _OOCFJIMNFLN_k__BackingField;

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        TweenScale pTVar3;
        GameObject pGVar4;
        UILabel pUVar5;
        Callback this_00;
        TableManager pTVar6;
        string pSVar7;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Grid");
        var pUVar2_1 = pTVar1.GetComponent<UIGrid>();
        this.MENOGHPGLEG = pUVar2_1;
        pTVar1 = this.LOOBBJGDEEF.Find("Background");
        pTVar3 = pTVar1.GetComponent<TweenScale>();
        this.NJKHJBCOFME = pTVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Grid/SlotBase");
        pGVar4 = pTVar1.gameObject;
        this.PPKDKONCJNG = pGVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Label_Get_Info");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.PNECDFJGFPH = pUVar5;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Label_Get_Info_Sub");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.GFPEABLIJKD = pUVar5;
        this.PNECDFJGFPH.text = String.Empty;
        this.GFPEABLIJKD.text = String.Empty;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Btn_Ok");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.OnButtonOK);
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Btn_Ok/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Title/Label_Title");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("login_reward_001");
        pUVar5.text = pSVar7;
        pGVar4 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        return;
    }

    public void Show(int KMJIGEAELGD, bool GEIPEPLAHAG)
    {
        bool bVar1;
        int iVar2;
        GameObject BGPFPBHEKJL;
        TableManager this_01;
        List<LoginRewardStr> this_02;
        Transform pTVar3;
        Transform value;
        UI_Login_Reward_Popup_Slot this_03;
        string ppSVar4;
        List<EventDelegate> GKMEFHBPPKM;
        int index;
        GameObject x;
        UIGrid pUVar6;
        Dictionary<int, UI_Login_Reward_Popup_Slot> this_05;
        GameObject pUVar7;
        LoginRewardStr GVar8;
        Vector3 VVar9;
        Quaternion value_00;

        this.DPJFDGEHFIB = GEIPEPLAHAG;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        if ((KMJIGEAELGD) == (0))
        {
            ppSVar4 = "[UI_Login_Reward_Popup] cached acquired id is zero!!";
        }
        else
        {
            x = this.PPKDKONCJNG;
            bVar1 = x == null;
            if (bVar1)
            {
                ppSVar4 = "[UI_Login_Reward_Popup] base slot(gameobject) is null!!";
            }
            else
            {
                this_01 = TableManager.Instance;
                this_02 = this_01.GetLoginRewardList();
                var rewards = this_02;
                if (((this_02) != (null)) && this_02.Count != 0)
                {
                    var table_index_by_acquired_id = 0;
                    index = 0;
                    while (true)
                    {
                        iVar2 = rewards.Count;
                        pUVar7 = this.PPKDKONCJNG;
                        if ((iVar2) <= (index))
                        {
                            UtilityClass.SetActiveSafe(pUVar7, false);
                            pUVar6 = this.MENOGHPGLEG;
                            pUVar6.Reposition();
                            bVar1 = (UI_Login_Reward_Popup._OOCFJIMNFLN_k__BackingField) == (KMJIGEAELGD);
                            var isManualOpen = bVar1;
                            if (!(bVar1))
                            {
                                _OOCFJIMNFLN_k__BackingField = KMJIGEAELGD;
                            }
                            GKMEFHBPPKM = this.NJKHJBCOFME.onFinished;
                            EventDelegate.Set(GKMEFHBPPKM, () =>
                            {
                                int KMJIGEAELGD;
                                LoginRewardStr HAJHMJOKJJH;

                                KMJIGEAELGD = UI_Login_Reward_Popup._OOCFJIMNFLN_k__BackingField;
                                HAJHMJOKJJH = rewards[table_index_by_acquired_id];
                                this.ShowAcquire(KMJIGEAELGD, HAJHMJOKJJH, (isManualOpen) != (false));
                                return;
                            });
                            return;
                        }
                        pUVar7 = GameObject.Instantiate<GameObject>(pUVar7);
                        pTVar3 = pUVar7.transform;
                        value = this.MENOGHPGLEG.transform;
                        pTVar3.parent = value;
                        pTVar3 = pUVar7.transform;
                        VVar9 = Vector3.one;
                        pTVar3.localScale = VVar9;
                        pTVar3 = pUVar7.transform;
                        VVar9 = Vector3.zero;
                        pTVar3.localPosition = VVar9;
                        pTVar3 = pUVar7.transform;
                        value_00 = Quaternion.identity;
                        pTVar3.localRotation = value_00;
                        this_03 = pUVar7.AddComponent<UI_Login_Reward_Popup_Slot>();
                        GVar8 = rewards[index];
                        this_03.Init(pUVar7, GVar8, this.MENOGHPGLEG.maxPerLine);
                        GVar8 = rewards[index];
                        if ((this_03) == (null))
                        {
                            break;
                        }
                        this_03.Acquired((GVar8.mID) < (KMJIGEAELGD));
                        this_05 = this.EJBAGHNMAJE;
                        GVar8 = rewards[index];
                        this_05[GVar8.mID] = this_03;
                        GVar8 = rewards[index];
                        if ((GVar8.mID) == (KMJIGEAELGD))
                        {
                            table_index_by_acquired_id = index;
                        }
                        index = (index) + (1);
                    }
                }
                ppSVar4 = "[UI_Login_Reward_Popup] rewards is null or count zero!!";
            }
        }
        LogClass.DebugLogError(ppSVar4, null);
        return;
    }


    public UI_Login_Reward_Popup()
    {
        Dictionary<int, UI_Login_Reward_Popup_Slot> this_00;

        this_00 = new();
        this.EJBAGHNMAJE = this_00;
        return;
    }

    public void OnButtonOK()
    {
        bool bVar2;
        int iVar3;
        UserInfo pPVar4;
        UserInfo this_00;
        UIManager pUVar5;
        TableManager pTVar6;
        UI_Popup_Update this_01;
        string OEFKFMBJIHA;

        if ((this.DPJFDGEHFIB) == (false))
        {
            pTVar6 = TableManager.Instance;
            bVar2 = pTVar6.IsNewApp();
            if (bVar2)
            {
                pUVar5 = UIManager.Instance;
                this_01 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Update) as UI_Popup_Update;
                pTVar6 = TableManager.Instance;
                OEFKFMBJIHA = pTVar6.GetFindNewPatchDesId();
                this_01.Init(OEFKFMBJIHA, null);
            }
        }
        else
        {
            pPVar4 = UserInfo.Instance;
            iVar3 = pPVar4.mSpecialAttendanceObjList.Count;
            if ((0) < (iVar3))
            {
                this_00 = UserInfo.Instance;
                bVar2 = this_00.IsAbleToGetSpecialLoginReward();
                if (bVar2)
                {
                    pUVar5 = UIManager.Instance;
                    pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Login_Special_Popup);
                }
            }
        }
        pUVar5 = UIManager.Instance;
        if ((pUVar5) != (null))
        {
            pUVar5.DeleteSubUI(UIManager.eSUB_UI.UI_Login_Reward_Popup);
            return;
        }
    }

    public void ShowAcquire(int KMJIGEAELGD, LoginRewardStr HAJHMJOKJJH, bool BIGHNHFECOJ)
    {
        bool bVar1;
        UI_Login_Reward_Popup_Slot pUVar2;

        var login_reward_info = HAJHMJOKJJH;
        bVar1 = this.EJBAGHNMAJE.ContainsKey(KMJIGEAELGD);
        if (!(bVar1))
        {
            LogClass.DebugLogError("[UI_Login_Reward_Popup] invalid key!!", null);
            return;
        }
        pUVar2 = this.EJBAGHNMAJE[KMJIGEAELGD];
        if (!(BIGHNHFECOJ))
        {
            pUVar2.ShowAcquire(() =>
            {
                this.SetText(login_reward_info);
                return;
            });
            return;
        }
        pUVar2.Acquired(true);
        pUVar2 = this.EJBAGHNMAJE[KMJIGEAELGD];
        pUVar2.Focusing();
        this.SetText(login_reward_info);
        return;
    }

    public void SetText(LoginRewardStr HAJHMJOKJJH)
    {
        TableManager pTVar2;
        List<RewardTableStr> this_00;
        string plVar3;
        CommonMessageBox this_01;
        string pSVar4;
        string IBCMBJBAJOD;
        object FJIFEIABLFE;
        UILabel pUVar6;

        pTVar2 = TableManager.Instance;
        this_00 = pTVar2.GetRewardTable(HAJHMJOKJJH.mRewardID);
        if (((this_00) == (null)) || this_00.Count < 1)
        {
            this_01 = CommonMessageBox.Instance;
            pSVar4 = UtilityClass.StrFormat("ë³´ì?? ID : {0}", HAJHMJOKJJH.mRewardID);
            this_01.ShowDebug("ì?¼ì?¼ ë³´ì?? ì??ì?´í?? ì ?ë³´ë¥¼ ì°¾ì?? ì?? ì??ì?µë??ë?¤.", pSVar4);
        }
        else
        {
            var auStack_a8 = this_00[0];
            var uStack_80 = auStack_a8;
            if ((auStack_a8.mType) == EGAME_GOODS_TYPE.GOLD)
            {
                plVar3 = Inlined.FUN_024e6208(uStack_80.mReward_value, "N0");
            }
            else
            {
                plVar3 = Inlined.FUN_024e61d4(uStack_80.mReward_value);
            }
            pUVar6 = this.PNECDFJGFPH;
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription("login_reward_002");
            pTVar2 = TableManager.Instance;
            IBCMBJBAJOD = pTVar2.GetDescription(HAJHMJOKJJH.mGoodsNameDescID);
            FJIFEIABLFE = plVar3.ToString();
            pSVar4 = UtilityClass.StrFormat(pSVar4, HAJHMJOKJJH.mID, IBCMBJBAJOD, FJIFEIABLFE);
            pUVar6.text = pSVar4;
            pUVar6 = this.GFPEABLIJKD;
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription("login_reward_003");
            pUVar6.text = pSVar4;
        }
        return;
    }
}