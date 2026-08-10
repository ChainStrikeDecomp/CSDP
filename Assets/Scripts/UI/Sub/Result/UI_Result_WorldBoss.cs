using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CanBack]
public class UI_Result_WorldBoss : Base_UI_Result // TypeDefIndex: 7937
{
    // Fields
    private WaitForSeconds LHEIJMEHAKN; // 0x88
    private bool EEOBOJLICMO; // 0x90

    // Nested types
    public class Slot : MonoBehaviour // TypeDefIndex: 7938
    {
    }

    public struct Data // TypeDefIndex: 7939
    {
        // Fields
        public string mName; // 0x00
        public int mRank; // 0x08
        public long mBest_damage; // 0x10
    }

    public new void Awake()
    {
        Transform pTVar1;
        UIScrollView this_00;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_List/Scroll View");
        this_00 = pTVar1.GetComponent<UIScrollView>();
        this_00.ResetPosition();
        return;
    }


    public void Init(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        UIManager pUVar3;
        IEnumerator routine;
        Transform pTVar4;
        GameInfo this_00;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameObject pGVar5;
        WorldBossAttackManager pAVar6;

        SoundHelper.StopAll();
        pUVar3 = UIManager.Instance;
        bVar1 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        if (bVar1)
        {
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        }
        SoundHelper.Play("bg_battle_win", 0.0f);
        this.SetButtons();
        this.SetChars();
        this.SetReward(GDCDAPAAKAG);
        this.SetRank(GDCDAPAAKAG);
        this.SetInfo(GDCDAPAAKAG);
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Root/Group_WorldBoss_Score/Label_Info");
        bVar1 = pTVar4 != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = GameInfo.Instance;
        GVar2 = this_00.GetStageType();
        if (GVar2 == GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            this_01 = pTVar4.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            LNENGBAHBKI = this_02.GetDescription("worldboss_attack_0029");
            this_01.text = LNENGBAHBKI;
            pGVar5 = pTVar4.gameObject;
            pAVar6 = WorldBossAttackManager.Instance;
            pGVar5.SetActive(pAVar6.mSynchronizationMessage);
            pGVar5 = pTVar4.gameObject;
            bVar1 = true;
        }
        else
        {
            pGVar5 = pTVar4.gameObject;
            bVar1 = false;
        }
        pGVar5.SetActive(bVar1);
        return;
    }

    private IEnumerator StartEffect()
    {
        throw new NotImplementedException();
    }

    private void SetInfo(Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    private void SetRank(Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    private void SetReward(Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    private void SetChars()
    {
        throw new NotImplementedException();
    }

    private void SetButtons()
    {
        throw new NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        GameInfo this_00;
        NetworkManager this_01;
        HttpData BMNGCPCMGPJ;
        Action<Dictionary<string, object>> this_02;
        
        bVar2 = this.CanUseBackFunction;
        if ((!(bVar2)) || ((this.EEOBOJLICMO) != (false)))
        {
            return;
        }
        this.EEOBOJLICMO = true;
        this_00 = GameInfo.Instance;
        GVar3 = this_00.GetStageType();
        if (GVar3 == GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            this_01 = NetworkManager.Instance;
            BMNGCPCMGPJ = new HttpData_GetWorldBossAttackMain();
            this_01.SendPacket(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
            {
                WorldBossAttackManager pAVar1;

                this.EEOBOJLICMO = false;
                pAVar1 = WorldBossAttackManager.Instance;
                pAVar1.mDicWorldBossAttackMainRecv = KPKFOPLHEJN;
                pAVar1 = WorldBossAttackManager.Instance;
                pAVar1.mVisit = false;
                base.ClickDungeon();
                return;
            }, true);
            return;
        }
        else
        {
            this_01 = NetworkManager.Instance;
            BMNGCPCMGPJ = new HttpData_GetWorldBossMain();
            this_01.SendPacket(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
            {
                WorldBossManager pAVar1;

                this.EEOBOJLICMO = false;
                pAVar1 = WorldBossManager.Instance;
                pAVar1.mDicWorldBossMainRecv = KPKFOPLHEJN;
                pAVar1 = WorldBossManager.Instance;
                pAVar1.mVisit = false;
                base.ClickDungeon();
                return;
            }, true);
            return;
        }
    }


    public UI_Result_WorldBoss() : base()
    {
        WaitForSeconds this_00;

        this_00 = new(2.0f);
        this.LHEIJMEHAKN = this_00;
        return;
    }

}