using Kino;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_Guild_Battle_Background : BaseSubUI
{
    private Transform AKOBCDMEAMO;
    private List<Transform> PMGGDAGFLHM;
    private Transform MHODMGJDEJN;
    private Transform CKNAIDOBCGC;
    public GuildBattleLobbyBackGroundData HKHKBIJKFJP;
    private Bloom ECEFEMFHPML;
    private CameraMoveInfo GNBCMPNLEGA;
    private int CEHJAJHCAKN;
    public TweenRate mTween;
    private UI_Guild_Battle_Background_Boss JEFOELEJJFP;
    private List<UI_Guild_Battle_Background_Stone> GPNHKAFDNDD;
    private int CLGJOHOCCKK;
    public EMode GGGJBGHGDBM;
    private Camera _PIKJLFBMLMD_k__BackingField;
    private UI_Guild_Battle_Ready_Defence IAPFBNGFJDN;
    private GameObject BIPLOMPDMLB;

    public enum EMode
    {
        Friend = 0,
        Enemy = 1
    }

    public struct CameraMoveInfo
    {
        public bool isPlay;
        public float playRate;
        public int from;
        public int to;
    }

    public override void Awake()
    {
        Transform pTVar2;
        GameObject this_00;
        Transform pUVar3;
        TweenRate pTVar4;
        UIManager pUVar5;
        UI_Guild_Battle_Ready_Defence pUVar6;
        float fVar12;
        Vector3 VVar13;
        Vector3 VVar14;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("RootUI/GuildBattleUserAreaForTutorial");
        this_00 = pTVar2.gameObject;
        this.BIPLOMPDMLB = this_00;
        this_00.SetActive(false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D");
        pUVar3 = pTVar2.GetComponent<Transform>();
        VVar13 = pUVar3.lossyScale;
        VVar14 = Vector3.one;
        fVar12 = (1.0f) / (VVar13.x);
        VVar13.y = fVar12;
        VVar13.x = fVar12;
        VVar13.z = fVar12;
        pUVar3.localScale = VVar13;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Prop/SlotBoss");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.CKNAIDOBCGC = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Prop/SlotBackground");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.MHODMGJDEJN = pUVar3;
        this.PMGGDAGFLHM.Clear();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Camera/CameraBackground");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.AKOBCDMEAMO = pUVar3;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Camera");
        var pUVar3_00 = pTVar2.GetComponent<Camera>();
        this._PIKJLFBMLMD_k__BackingField = pUVar3_00;
        var pUVar3_01 = pUVar3.GetComponent<Bloom>();
        this.ECEFEMFHPML = pUVar3_01;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Camera/Slot1");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.PMGGDAGFLHM.Add(pUVar3);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Camera/Slot2");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.PMGGDAGFLHM.Add(pUVar3);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Camera/Slot3");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.PMGGDAGFLHM.Add(pUVar3);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Camera/Slot4");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.PMGGDAGFLHM.Add(pUVar3);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Camera/Slot5");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.PMGGDAGFLHM.Add(pUVar3);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root3D/Group_Camera/Slot6");
        pUVar3 = pTVar2.GetComponent<Transform>();
        this.PMGGDAGFLHM.Add(pUVar3);
        pTVar2 = this.transform;
        pTVar4 = pTVar2.GetComponent<TweenRate>();
        this.mTween = pTVar4;
        pTVar2 = this.transform;
        var pUVar3_02 = pTVar2.GetComponent<GuildBattleLobbyBackGroundData>();
        this.HKHKBIJKFJP = pUVar3_02;
        pUVar5 = UIManager.Instance;
        pUVar6 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Ready_Defence) as UI_Guild_Battle_Ready_Defence;
        this.IAPFBNGFJDN = pUVar6;
        pUVar5 = UIManager.Instance;
        if ((pUVar5) != (null))
        {
            pUVar5.SetFovForMoreRatio(this._PIKJLFBMLMD_k__BackingField);
            return;
        }
    }

    public void Update()
    {
        int HAGFAIEIKJN;
        Transform this_00;
        Transform this_01;
        List<Transform> this_02;
        Transform pTVar1;
        float fVar2;
        Vector3 VVar3;
        Vector3 b;
        Quaternion QVar4;
        Quaternion b_00;

        if ((this.GNBCMPNLEGA.isPlay) == (false))
        {
            return;
        }
        fVar2 = this.mTween.value;
        this_02 = this.PMGGDAGFLHM;
        this.GNBCMPNLEGA.playRate = fVar2;
        this_00 = this_02[this.GNBCMPNLEGA.from];
        this_01 = this.PMGGDAGFLHM[this.GNBCMPNLEGA.to];
        pTVar1 = this.AKOBCDMEAMO;
        VVar3 = this_00.position;
        b = this_01.position;
        fVar2 = this.GNBCMPNLEGA.playRate;
        VVar3 = Vector3.Lerp(VVar3, b, fVar2);
        pTVar1.position = VVar3;
        pTVar1 = this.AKOBCDMEAMO;
        QVar4 = this_00.rotation;
        b_00 = this_01.rotation;
        fVar2 = this.GNBCMPNLEGA.playRate;
        QVar4 = Quaternion.Lerp(QVar4, b_00, fVar2);
        pTVar1.rotation = QVar4;
        HAGFAIEIKJN = this.GNBCMPNLEGA.to;
        if ((this.CLGJOHOCCKK) != (HAGFAIEIKJN))
        {
            fVar2 = this.GNBCMPNLEGA.playRate;
            if ((fVar2) < (0.5))
            {
                goto LAB_0192748c;
            }
            this.ResetStone(HAGFAIEIKJN, false);
            SoundHelper.Play("se_ui_guild_02", 0.0f);
        }
        fVar2 = this.GNBCMPNLEGA.playRate;
    LAB_0192748c:
        if ((fVar2) < (1.0))
        {
            return;
        }
        this.GNBCMPNLEGA.playRate = 1.0f;
        this.GNBCMPNLEGA.isPlay = false;
        this.CEHJAJHCAKN = this.GNBCMPNLEGA.to;
        this.OnMoveEnd();
        return;
    }

    private void OnMoveEnd()
    {
        throw new NotImplementedException();
    }

    private void ResetStone(int hAGFAIEIKJN, bool v)
    {
        throw new NotImplementedException();
    }

    internal void ShowFriend()
    {
        throw new NotImplementedException();
    }

    internal void ShowEnemy()
    {
        throw new NotImplementedException();
    }

    internal void PlayVFXTutorial(bool v)
    {
        throw new NotImplementedException();
    }

    public UI_Guild_Battle_Background()
    {
        List<Transform> this_00;
        List<UI_Guild_Battle_Background_Stone> this_01;

        this_00 = new();
        this.PMGGDAGFLHM = this_00;
        this_01 = new();
        this.GPNHKAFDNDD = this_01;
        return;
    }
}