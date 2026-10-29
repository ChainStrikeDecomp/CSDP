using Patch;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using static GameDefine;
using static MediaPlayerCtrl;

#if CSDP_NEW_MOVIE_TEXTURE
[CanBack]
public class UI_Video : BaseSubUI
{
    private int HOEBGKOHCJD;
    private int GPALPMBAOHK;
    private UIButton LPLCCMEDHPI;
    private GameObject AFPCJENLKBL;
    private UILabel JJFCAHBCOFO;
    private TweenAlpha GPMKINFCEPO;
    private UILabel DFFBJPFIEDJ;
    private UIEventTrigger CDLODBBCECN;
    private float ODMDKKGAJGM;
    private float FMEDNIFHDEK;
    private List<GameDefine.Caption> BKMEDOFGGHA;

    private VideoPlayer videoPlayer;
    private Action CHJCNIEENHB;

    public override void CustomBackFunction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        string AACDGMKJPIM;

        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("common_msg0028");
        AACDGMKJPIM = String.Empty;
        this_00.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (NMBLPJMLCOC) =>
        {
            if ((NMBLPJMLCOC) == (UI_MessageBox.Action.Yes))
            {
                this.OnVideoEnd(null);
                return;
            }
            return;
        });
        return;
    }

    public void Update() => UpdateCaption();
    public void UpdateCaption()
    {
        int iVar1;
        Vector3 value;
        Vector3 value_00;
        string pSVar2;
        int iVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        Transform pTVar4;
        Transform pTVar5;
        int index;
        List<Caption> this_01;
        UILabel pUVar6;
        float fVar7;
        float fVar8;
        float fVar9;
        Vector3 VVar10;
        Vector3 other;
        Caption GStack_d8;

        if ((0.0f) <= (this.ODMDKKGAJGM))
        {
            iVar3 = this.BKMEDOFGGHA.Count;
            if ((0) < (iVar3))
            {
                fVar9 = this.ODMDKKGAJGM;
                fVar7 = Time.unscaledDeltaTime;
                index = 0;
                this.ODMDKKGAJGM = (fVar9) + ((fVar7) * (this.FMEDNIFHDEK));
                while (true)
                {
                    iVar3 = this.BKMEDOFGGHA.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    GStack_d8 = this.BKMEDOFGGHA[index];
                    fVar7 = GStack_d8.mSyncStart;
                    pSVar2 = GStack_d8.mID;
                    if ((GStack_d8.mCaptionState) == (0))
                    {
                        if (((this.ODMDKKGAJGM) * (1000.0f)) <= (GStack_d8.mSyncStart))
                        {
                            index = (index) + (1);
                            continue;
                        }
                        pUVar6 = this.JJFCAHBCOFO;
                        this_00 = TableManager.Instance;
                        LNENGBAHBKI = this_00.GetDescription(GStack_d8.mDescription);
                        pUVar6.text = LNENGBAHBKI;
                        this.JJFCAHBCOFO.fontSize = GStack_d8.mSize;
                        SoundHelper.Play(GStack_d8.mVoiceSoundTableID, 0.0f);
                        if ((GStack_d8.mVerticalAlign) == EVERICAL_ALIGN.VERICAL_BOTTOM)
                        {
                            pTVar4 = this.AFPCJENLKBL.transform;
                            pTVar5 = this.AFPCJENLKBL.transform;
                            VVar10 = pTVar5.localPosition;
                            fVar9 = VVar10.x;
                            fVar8 = ((this.GPALPMBAOHK) * (-(0.5f))) + (160.0f);
                            GStack_d8.mSyncStart = 0;
                            GStack_d8.mID = null;
                            VVar10.y = fVar8;
                            VVar10.x = fVar9;
                            VVar10.z = -(2.0f);
                            value = VVar10;
                            pTVar4.localPosition = value;
                        }
                        else
                        {
                            if ((GStack_d8.mVerticalAlign) == EVERICAL_ALIGN.VERICAL_CENTER)
                            {
                                pTVar4 = this.AFPCJENLKBL.transform;
                                pTVar5 = this.AFPCJENLKBL.transform;
                                VVar10 = pTVar5.localPosition;
                                fVar9 = VVar10.x;
                                fVar8 = 0.0f;
                                GStack_d8.mSyncStart = 0;
                                GStack_d8.mID = null;
                                VVar10.y = fVar8;
                                VVar10.x = fVar9;
                                VVar10.z = -(2.0f);
                                value = VVar10;
                                pTVar4.localPosition = value;
                            } 
                            else if ((GStack_d8.mVerticalAlign) == EVERICAL_ALIGN.VERICAL_TOP)
                            {
                                pTVar4 = this.AFPCJENLKBL.transform;
                                pTVar5 = this.AFPCJENLKBL.transform;
                                VVar10 = pTVar5.localPosition;
                                fVar9 = VVar10.x;
                                fVar8 = ((this.GPALPMBAOHK) * (0.5f)) + (-(80.0f));
                                GStack_d8.mSyncStart = 0;
                                GStack_d8.mID = null;
                                VVar10.y = fVar8;
                                VVar10.x = fVar9;
                                VVar10.z = -(2.0f);
                                value = VVar10;
                                pTVar4.localPosition = value;
                            }
                        }
                        if ((GStack_d8.mHorizontalAlign) == EHORIZONTAL_ALIGN.HORIZONTAL_RIGHT)
                        {
                            pTVar4 = this.AFPCJENLKBL.transform;
                            pUVar6 = this.JJFCAHBCOFO;
                            iVar1 = this.HOEBGKOHCJD;
                            fVar9 = pUVar6.localSize.x;
                            pTVar5 = this.AFPCJENLKBL.transform;
                            VVar10 = pTVar5.localPosition;
                            fVar8 = VVar10.y;
                            fVar9 = (((iVar1) * (0.5f)) - ((fVar9) * (0.5f))) + (-(30.0f));
                            GStack_d8.mSyncStart = 0;
                            GStack_d8.mID = null;
                            other.y = fVar8;
                            other.x = fVar9;
                            other.z = -(2.0f);
                            value_00 = other;
                            pTVar4.localPosition = value_00;
                        }
                        else
                        {
                            if ((GStack_d8.mHorizontalAlign) == EHORIZONTAL_ALIGN.HORIZONTAL_CENTER)
                            {
                                pTVar4 = this.AFPCJENLKBL.transform;
                                pTVar5 = this.AFPCJENLKBL.transform;
                                VVar10 = pTVar5.localPosition;
                                fVar8 = VVar10.y;
                                fVar9 = 0.0f;
                                GStack_d8.mSyncStart = 0;
                                GStack_d8.mID = null;
                                other.y = fVar8;
                                other.x = fVar9;
                                other.z = -(2.0f);
                                value_00 = other;
                                pTVar4.localPosition = value_00;
                            }
                            else if ((GStack_d8.mHorizontalAlign) == EHORIZONTAL_ALIGN.HORIZONTAL_LEFT)
                            {
                                pTVar4 = this.AFPCJENLKBL.transform;
                                pUVar6 = this.JJFCAHBCOFO;
                                iVar1 = this.HOEBGKOHCJD;
                                fVar9 = pUVar6.localSize.x;
                                pTVar5 = this.AFPCJENLKBL.transform;
                                VVar10 = pTVar5.localPosition;
                                fVar8 = VVar10.y;
                                fVar9 = (((fVar9) * (0.5f)) - ((iVar1) * (0.5f))) + (30.0f);
                                GStack_d8.mSyncStart = 0;
                                GStack_d8.mID = null;
                                other.y = fVar8;
                                other.x = fVar9;
                                other.z = -(2.0f);
                                value_00 = other;
                                pTVar4.localPosition = value_00;
                            }
                        }
                        this.GPMKINFCEPO.PlayForward();
                        this_01 = this.BKMEDOFGGHA;
                        GStack_d8.mCaptionState = ECAPTION_STATE.PLAYING;
                        GStack_d8.mID = pSVar2;
                        GStack_d8.mSyncStart = (int)fVar7;
                        this_01[index] = GStack_d8;
                    }
                    else if ((GStack_d8.mCaptionState == ECAPTION_STATE.PLAYING) && ((float)GStack_d8.mSyncEnd < this.ODMDKKGAJGM * 1000.0f))
                    {
                        this.GPMKINFCEPO.PlayReverse();
                        this_01 = this.BKMEDOFGGHA;
                        GStack_d8.mCaptionState = ECAPTION_STATE.END;
                        GStack_d8.mID = pSVar2;
                        GStack_d8.mSyncStart = (int)fVar7;
                        this_01[index] = GStack_d8;
                    }
                    index = (index) + (1);
                }
            }
        }
        return;
    }

    public override void Awake()
    {
        List<GameDefine.Caption> this_00;
        Transform pTVar1;
        UIButton this_01;
        GameObject pGVar2;
        UILabel pUVar4;
        TableManager this_02;
        string LNENGBAHBKI;
        TweenAlpha this_03;
        UIEventTrigger pUVar5;
        List<EventDelegate> pLVar6;

        base.Awake();
        this.ODMDKKGAJGM = -(1.0f);
        this_00 = new();
        this.BKMEDOFGGHA = this_00;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip");
        this_01 = pTVar1.GetComponent<UIButton>();
        this.LPLCCMEDHPI = this_01;
        pGVar2 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pLVar6 = this.LPLCCMEDHPI.onClick;
        EventDelegate.Set(pLVar6, CustomBackFunction);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("common0065");
        pUVar4.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Caption");
        pGVar2 = pTVar1.gameObject;
        this.AFPCJENLKBL = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Caption/Label_Caption");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.JJFCAHBCOFO = pUVar4;
        UtilityClass.SetActiveSafe(this.AFPCJENLKBL, false);
        pTVar1 = this.JJFCAHBCOFO.transform;
        this_03 = pTVar1.GetComponent<TweenAlpha>();
        this.GPMKINFCEPO = this_03;
        this_03.enabled = false;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Time");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = pUVar4;
        pGVar2 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.FMEDNIFHDEK = 1.0f;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip_Whole");
        pUVar5 = pTVar1.GetComponent<UIEventTrigger>();
        this.CDLODBBCECN = pUVar5;
        pLVar6 = pUVar5.onPress;
        EventDelegate.Set(pLVar6, SetSpeedFast);
        pLVar6 = this.CDLODBBCECN.onRelease;
        EventDelegate.Set(pLVar6, SetSpeedNormal);
        return;
    }

    public void SetSpeedFast()
    {
        this.FMEDNIFHDEK = 3.0f;
        videoPlayer.playbackSpeed = 3.0f;
        SoundHelper.SetMuteFx(true);
    }

    public void SetSpeedNormal()
    {
        this.FMEDNIFHDEK = 1.0f;
        videoPlayer.playbackSpeed = 1.0f;
        SoundHelper.SetMuteFx(false);
        return;
    }

    public void PlayVideo(string NODFIHIECAB, string AIAGJMGMGMO, bool EINDPMKDGNN, int OEFDDLGOHAN, int BFDDPJMMLPO, Action OEBHHOOFGCO)
    {
        Vector3 value;
        Vector3 value_00;
        bool bVar2;
        int iVar3;
        string pSVar4;
        string pSVar5;
        GameObject pGVar6;
        Transform pTVar8;
        TableManager this_00;
        List<GameDefine.Caption> this_01;
        CommonMessageBox pCVar12;
        int index;
        GameDefine.Caption local_120;
        Scene local_b8;
        Vector3 local_b0;

#if UNITY_STANDALONE_LINUX
        NODFIHIECAB = NODFIHIECAB.Replace(".mp4", ".webm");
#endif

        pSVar5 = string.Empty;
        bVar2 = NODFIHIECAB.Contains("://");
        if (!bVar2)
        {
            pSVar5 = NODFIHIECAB;
            if (EditorGameOption.IsLoadCdn)
            {
                local_b8 = SceneManager.GetActiveScene();
                pSVar4 = local_b8.name;
                bVar2 = pSVar4 != "Logo";
                if (bVar2)
                {
                    pSVar5 = Application.persistentDataPath;
                    pSVar4 = Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                    pSVar4 = UtilityClass.StrFormat("{0}/{1}/{2}", pSVar5, pSVar4, NODFIHIECAB);
                    pSVar5 = Application.persistentDataPath;
#if CSDP_EXTEND_URLS
                    pSVar5 = XFileManager.GetStreamingAssetsPath(NODFIHIECAB);
#elif UNITY_EDITOR
                    pSVar5 = UtilityClass.StrFormat("file://{0}/{1}/{2}", pSVar5, Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME, NODFIHIECAB);
#else
                    pSVar5 = UtilityClass.StrFormat("file:///{0}/{1}/{2}", pSVar5, Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME, NODFIHIECAB);
#endif
                    bVar2 = System.IO.File.Exists(pSVar4);
                    if (!bVar2)
                    {
                        pSVar5 = XFileManager.GetStreamingAssetsPath(NODFIHIECAB);
                        if (!XFileManager.IsExistStreamingAsset(NODFIHIECAB))
                        {
                            pCVar12 = CommonMessageBox.Instance;
                            pSVar4 = "ReStart";
                            pSVar5 = "Not exist Movie File";
                            if ((pCVar12) != (null))
                            {
                                pCVar12 = pCVar12.ShowOk(pSVar5, NODFIHIECAB, pSVar4, (HAIGDEJKPGC) =>
                                {
                                    UPSceneManager this_00;

                                    if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                                    {
                                        return;
                                    }
                                    this_00 = UPSceneManager.Instance;
                                    this_00.GameStart(true);
                                    return;
                                });
                                if ((pCVar12) != (null))
                                {
                                    pCVar12.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        pSVar4 = string.Concat("strVideoName ", NODFIHIECAB, " / strUrl ", pSVar5);
        Debug.Log(pSVar4);
        this.ODMDKKGAJGM = -1.0f;
        this.HOEBGKOHCJD = OEFDDLGOHAN;
        this.GPALPMBAOHK = BFDDPJMMLPO;
        SoundHelper.StopAll();
        pGVar6 = this.gameObject;
        var pMVar7 = pGVar6.GetComponentInChildren<VideoPlayer>();
        this.videoPlayer = pMVar7;
        pTVar8 = pMVar7.transform;
        local_b0 = new(OEFDDLGOHAN, BFDDPJMMLPO);
        value = local_b0;
        pTVar8.localScale = value;
        this.videoPlayer.url = pSVar5;
        this.BKMEDOFGGHA.Clear();
        bVar2 = string.IsNullOrEmpty(AIAGJMGMGMO);
        if (!(bVar2))
        {
            this_00 = TableManager.Instance;
            this_01 = this_00.GetCaptionDictionary(AIAGJMGMGMO);
            this.BKMEDOFGGHA = this_01;
            index = 0;
            while (true)
            {
                iVar3 = this_01.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                local_120 = this.BKMEDOFGGHA[index];
                local_120.mID = local_120.mVoiceSoundTableID;
                local_120.mCaptionState = GameDefine.ECAPTION_STATE.NONE;
                this.BKMEDOFGGHA[index] = local_120;
                this_01 = this.BKMEDOFGGHA;
                index = (index) + (1);
            }
            pGVar6 = this.AFPCJENLKBL.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pTVar8 = this.AFPCJENLKBL.transform;
            local_b0 = new(0, (BFDDPJMMLPO * -0.5f) + 70.0f, -2);
            value_00 = local_b0;
            pTVar8.localPosition = value_00;
            this.JJFCAHBCOFO.text = string.Empty;
        }
        pGVar6 = this.LPLCCMEDHPI.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, EINDPMKDGNN);
        pGVar6 = this.CDLODBBCECN.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, EINDPMKDGNN);
        pMVar7 = this.videoPlayer;
        pMVar7.prepareCompleted += OnVideoPlay;
        pMVar7 = this.videoPlayer;
        pMVar7.loopPointReached += OnVideoEnd;
        this.CHJCNIEENHB = OEBHHOOFGCO;
        this.videoPlayer.Prepare();
        return;
    }

    public void OnVideoEnd(VideoPlayer source)
    {
        bool bVar1;
        CommonMessageBox this_00;
        VideoPlayer x;

        SoundHelper.StopAll();
        SoundHelper.SetMuteFx(false);
        SoundHelper.SetMuteBg(false);

        x = this.videoPlayer;
        bVar1 = x != null;
        if (bVar1)
        {
            this.videoPlayer.Stop();
        }
        this_00 = CommonMessageBox.Instance;
        this_00.Hide();
        this.CHJCNIEENHB.Invoke();
        return;
    }

    public void OnVideoPlay(VideoPlayer source)
    {
        int iVar1;
        Vector3 value;
        int iVar2;
        int iVar3;
        Transform this_00;
        float fVolume;
        Vector3 uStack_50;

        this.ODMDKKGAJGM = 0.0f;
        fVolume = LocalPlayerData.GetFloat(LocalPlayerData.Type.VOLUME_BG);
        this.videoPlayer.SetDirectAudioVolume(0, fVolume);
        iVar1 = this.GPALPMBAOHK;
        iVar2 = (int)this.videoPlayer.height;
        iVar3 = (int)this.videoPlayer.width;
        iVar2 = Mathf.CeilToInt((((float)iVar1) / ((float)iVar2)) * ((float)iVar3));
        this.HOEBGKOHCJD = iVar2;
        this_00 = this.videoPlayer.transform;
        uStack_50 = new(this.HOEBGKOHCJD, this.GPALPMBAOHK);
        value = uStack_50;
        this_00.localScale = value;
        videoPlayer.Play();
        return;
    }

    public void PlaySummonVideo(string NODFIHIECAB, Action CAMALMEBDKJ)
    {
        Vector3 value;
        bool bVar1;
        string pSVar2;
        GameObject pGVar3;
        VideoPlayer pMVar4;
        Transform this_00;
        CommonMessageBox pCVar8;
        string pSVar10;

#if UNITY_STANDALONE_LINUX
        NODFIHIECAB = NODFIHIECAB.Replace(".mp4", ".webm");
#endif

        pSVar2 = string.Empty;
        bVar1 = NODFIHIECAB.Contains("://");
        if ((!(bVar1)))
        {
            pSVar2 = NODFIHIECAB;
            if (EditorGameOption.IsLoadCdn)
            {
                pSVar2 = Application.persistentDataPath;
                pSVar10 = Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                pSVar2 = UtilityClass.StrFormat("{0}/{1}/{2}", pSVar2, pSVar10, NODFIHIECAB);
                pSVar10 = Application.persistentDataPath;
#if CSDP_EXTEND_URLS
                pSVar10 = XFileManager.GetStreamingAssetsPath(NODFIHIECAB);
#elif UNITY_EDITOR
                pSVar10 = UtilityClass.StrFormat("file://{0}/{1}/{2}", pSVar10, Path.DOWNLOAD_ARCHIVE_FOLDER_NAME, NODFIHIECAB);
#else
                pSVar10 = UtilityClass.StrFormat("file:///{0}/{1}/{2}", pSVar10, Path.DOWNLOAD_ARCHIVE_FOLDER_NAME, NODFIHIECAB);
#endif
                bVar1 = System.IO.File.Exists(pSVar2);
                pSVar2 = pSVar10;
                if ((!(bVar1)) && !XFileManager.IsExistStreamingAsset(NODFIHIECAB))
                {
                    pSVar2 = UtilityClass.StrFormat("Not exist Movie File: {0}", pSVar10);
                    LogClass.DebugLogWarning(pSVar2, null);
                    pCVar8 = CommonMessageBox.Instance;
                    pSVar10 = "ReStart";
                    pSVar2 = "Not exist Movie File";
                    if ((pCVar8) != (null))
                    {
                        pCVar8 = pCVar8.ShowOk(pSVar2, NODFIHIECAB, pSVar10, (HAIGDEJKPGC) =>
                        {
                            UPSceneManager this_00;
                            if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                            {
                                return;
                            }
                            this_00 = UPSceneManager.Instance;
                            this_00.GameStart(true);
                            return;
                        });
                        if ((pCVar8) != (null))
                        {
                            pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                            return;
                        }
                    }
                }
            }
        }
        pGVar3 = this.gameObject;
        pMVar4 = pGVar3.GetComponentInChildren<VideoPlayer>();
        this.videoPlayer = pMVar4;
        this_00 = pMVar4.transform;
        value = Vector3.zero;
        this_00.localScale = value;
        this.videoPlayer.url = pSVar2;
        pGVar3 = this.LPLCCMEDHPI.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        if ((this.CDLODBBCECN) != (null))
        {
            pGVar3 = this.CDLODBBCECN.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            if ((CAMALMEBDKJ) != (null))
            {
                pMVar4 = this.videoPlayer;
                pMVar4.prepareCompleted += (_) => CAMALMEBDKJ.Invoke();
            }
            pMVar4 = this.videoPlayer;
            pMVar4.loopPointReached += OnSummonVideoEnd;
            return;
        }
    }

    public void OnSummonVideoEnd(VideoPlayer source)
    {
        Vector3 value;
        bool bVar1;
        Transform this_00;
        VideoPlayer x;

        x = this.videoPlayer;
        bVar1 = x != null;
        if (bVar1)
        {
            this_00 = this.videoPlayer.transform;
            var uStack_30 = Vector3.zero;
            value = uStack_30;
            this_00.localScale = value;
            this.videoPlayer.Stop();
        }
        return;
    }

    public void OnSummonVideoPlay(int OEFDDLGOHAN, int BFDDPJMMLPO)
    {
        this.HOEBGKOHCJD = OEFDDLGOHAN;
        this.GPALPMBAOHK = BFDDPJMMLPO;
        this.OnVideoPlay(null);
        return;
    }
}
#else
[CanBack]
public class UI_Video : BaseSubUI
{
    private MediaPlayerCtrl EOHIOMCEHJK;
    private MediaPlayerCtrl.VideoEnd CHJCNIEENHB;
    private int HOEBGKOHCJD;
    private int GPALPMBAOHK;
    private UIButton LPLCCMEDHPI;
    private GameObject AFPCJENLKBL;
    private UILabel JJFCAHBCOFO;
    private TweenAlpha GPMKINFCEPO;
    private UILabel DFFBJPFIEDJ;
    private UIEventTrigger CDLODBBCECN;
    private float ODMDKKGAJGM;
    private float FMEDNIFHDEK;
    private List<GameDefine.Caption> BKMEDOFGGHA;

    public override void CustomBackFunction()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        string AACDGMKJPIM;

        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("common_msg0028");
        AACDGMKJPIM = String.Empty;
        this_00.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (NMBLPJMLCOC) =>
        {
            if ((NMBLPJMLCOC) == (UI_MessageBox.Action.Yes))
            {
                this.OnVideoEnd();
                return;
            }
            return;
        });
        return;
    }


    public void Update() => UpdateCaption();

    public void UpdateCaption()
    {
        int iVar1;
        Vector3 value;
        Vector3 value_00;
        string pSVar2;
        int iVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        Transform pTVar4;
        Transform pTVar5;
        int index;
        List<Caption> this_01;
        UILabel pUVar6;
        float fVar7;
        float fVar8;
        float fVar9;
        Vector3 VVar10;
        Vector3 other;
        Caption GStack_d8;

        if ((0.0f) <= (this.ODMDKKGAJGM))
        {
            iVar3 = this.BKMEDOFGGHA.Count;
            if ((0) < (iVar3))
            {
                fVar9 = this.ODMDKKGAJGM;
                fVar7 = Time.unscaledDeltaTime;
                index = 0;
                this.ODMDKKGAJGM = (fVar9) + ((fVar7) * (this.FMEDNIFHDEK));
                while (true)
                {
                    iVar3 = this.BKMEDOFGGHA.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    GStack_d8 = this.BKMEDOFGGHA[index];
                    fVar7 = GStack_d8.mSyncStart;
                    pSVar2 = GStack_d8.mID;
                    if ((GStack_d8.mCaptionState) == (0))
                    {
                        if (((this.ODMDKKGAJGM) * (1000.0f)) <= (GStack_d8.mSyncStart))
                        {
                            index = (index) + (1);
                            continue;
                        }
                        pUVar6 = this.JJFCAHBCOFO;
                        this_00 = TableManager.Instance;
                        LNENGBAHBKI = this_00.GetDescription(GStack_d8.mDescription);
                        pUVar6.text = LNENGBAHBKI;
                        this.JJFCAHBCOFO.fontSize = GStack_d8.mSize;
                        SoundHelper.Play(GStack_d8.mVoiceSoundTableID, 0.0f);
                        if ((GStack_d8.mVerticalAlign) == EVERICAL_ALIGN.VERICAL_BOTTOM)
                        {
                            pTVar4 = this.AFPCJENLKBL.transform;
                            pTVar5 = this.AFPCJENLKBL.transform;
                            VVar10 = pTVar5.localPosition;
                            fVar9 = VVar10.x;
                            fVar8 = ((this.GPALPMBAOHK) * (-(0.5f))) + (160.0f);
                            GStack_d8.mSyncStart = 0;
                            GStack_d8.mID = null;
                            VVar10.y = fVar8;
                            VVar10.x = fVar9;
                            VVar10.z = -(2.0f);
                            value = VVar10;
                            pTVar4.localPosition = value;
                        }
                        else
                        {
                            if ((GStack_d8.mVerticalAlign) == EVERICAL_ALIGN.VERICAL_CENTER)
                            {
                                pTVar4 = this.AFPCJENLKBL.transform;
                                pTVar5 = this.AFPCJENLKBL.transform;
                                VVar10 = pTVar5.localPosition;
                                fVar9 = VVar10.x;
                                fVar8 = 0.0f;
                                GStack_d8.mSyncStart = 0;
                                GStack_d8.mID = null;
                                VVar10.y = fVar8;
                                VVar10.x = fVar9;
                                VVar10.z = -(2.0f);
                                value = VVar10;
                                pTVar4.localPosition = value;
                            } 
                            else if ((GStack_d8.mVerticalAlign) == EVERICAL_ALIGN.VERICAL_TOP)
                            {
                                pTVar4 = this.AFPCJENLKBL.transform;
                                pTVar5 = this.AFPCJENLKBL.transform;
                                VVar10 = pTVar5.localPosition;
                                fVar9 = VVar10.x;
                                fVar8 = ((this.GPALPMBAOHK) * (0.5f)) + (-(80.0f));
                                GStack_d8.mSyncStart = 0;
                                GStack_d8.mID = null;
                                VVar10.y = fVar8;
                                VVar10.x = fVar9;
                                VVar10.z = -(2.0f);
                                value = VVar10;
                                pTVar4.localPosition = value;
                            }
                        }
                        if ((GStack_d8.mHorizontalAlign) == EHORIZONTAL_ALIGN.HORIZONTAL_RIGHT)
                        {
                            pTVar4 = this.AFPCJENLKBL.transform;
                            pUVar6 = this.JJFCAHBCOFO;
                            iVar1 = this.HOEBGKOHCJD;
                            fVar9 = pUVar6.localSize.x;
                            pTVar5 = this.AFPCJENLKBL.transform;
                            VVar10 = pTVar5.localPosition;
                            fVar8 = VVar10.y;
                            fVar9 = (((iVar1) * (0.5f)) - ((fVar9) * (0.5f))) + (-(30.0f));
                            GStack_d8.mSyncStart = 0;
                            GStack_d8.mID = null;
                            other.y = fVar8;
                            other.x = fVar9;
                            other.z = -(2.0f);
                            value_00 = other;
                            pTVar4.localPosition = value_00;
                        }
                        else
                        {
                            if ((GStack_d8.mHorizontalAlign) == EHORIZONTAL_ALIGN.HORIZONTAL_CENTER)
                            {
                                pTVar4 = this.AFPCJENLKBL.transform;
                                pTVar5 = this.AFPCJENLKBL.transform;
                                VVar10 = pTVar5.localPosition;
                                fVar8 = VVar10.y;
                                fVar9 = 0.0f;
                                GStack_d8.mSyncStart = 0;
                                GStack_d8.mID = null;
                                other.y = fVar8;
                                other.x = fVar9;
                                other.z = -(2.0f);
                                value_00 = other;
                                pTVar4.localPosition = value_00;
                            }
                            else if ((GStack_d8.mHorizontalAlign) == EHORIZONTAL_ALIGN.HORIZONTAL_LEFT)
                            {
                                pTVar4 = this.AFPCJENLKBL.transform;
                                pUVar6 = this.JJFCAHBCOFO;
                                iVar1 = this.HOEBGKOHCJD;
                                fVar9 = pUVar6.localSize.x;
                                pTVar5 = this.AFPCJENLKBL.transform;
                                VVar10 = pTVar5.localPosition;
                                fVar8 = VVar10.y;
                                fVar9 = (((fVar9) * (0.5f)) - ((iVar1) * (0.5f))) + (30.0f);
                                GStack_d8.mSyncStart = 0;
                                GStack_d8.mID = null;
                                other.y = fVar8;
                                other.x = fVar9;
                                other.z = -(2.0f);
                                value_00 = other;
                                pTVar4.localPosition = value_00;
                            }
                        }
                        this.GPMKINFCEPO.PlayForward();
                        this_01 = this.BKMEDOFGGHA;
                        GStack_d8.mCaptionState = ECAPTION_STATE.PLAYING;
                        GStack_d8.mID = pSVar2;
                        GStack_d8.mSyncStart = (int)fVar7;
                        this_01[index] = GStack_d8;
                    }
                    else if ((GStack_d8.mCaptionState == ECAPTION_STATE.PLAYING) && ((float)GStack_d8.mSyncEnd < this.ODMDKKGAJGM * 1000.0f))
                    {
                        this.GPMKINFCEPO.PlayReverse();
                        this_01 = this.BKMEDOFGGHA;
                        GStack_d8.mCaptionState = ECAPTION_STATE.END;
                        GStack_d8.mID = pSVar2;
                        GStack_d8.mSyncStart = (int)fVar7;
                        this_01[index] = GStack_d8;
                    }
                    index = (index) + (1);
                }
            }
        }
        return;
    }


    public override void Awake()
    {
        List<GameDefine.Caption> this_00;
        Transform pTVar1;
        UIButton this_01;
        GameObject pGVar2;
        UILabel pUVar4;
        TableManager this_02;
        string LNENGBAHBKI;
        TweenAlpha this_03;
        UIEventTrigger pUVar5;
        List<EventDelegate> pLVar6;

        base.Awake();
        this.ODMDKKGAJGM = -(1.0f);
        this_00 = new();
        this.BKMEDOFGGHA = this_00;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip");
        this_01 = pTVar1.GetComponent<UIButton>();
        this.LPLCCMEDHPI = this_01;
        pGVar2 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pLVar6 = this.LPLCCMEDHPI.onClick;
        EventDelegate.Set(pLVar6, CustomBackFunction);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("common0065");
        pUVar4.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Caption");
        pGVar2 = pTVar1.gameObject;
        this.AFPCJENLKBL = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Caption/Label_Caption");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.JJFCAHBCOFO = pUVar4;
        UtilityClass.SetActiveSafe(this.AFPCJENLKBL, false);
        pTVar1 = this.JJFCAHBCOFO.transform;
        this_03 = pTVar1.GetComponent<TweenAlpha>();
        this.GPMKINFCEPO = this_03;
        this_03.enabled = false;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Time");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = pUVar4;
        pGVar2 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.FMEDNIFHDEK = 1.0f;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Skip/Button_Skip_Whole");
        pUVar5 = pTVar1.GetComponent<UIEventTrigger>();
        this.CDLODBBCECN = pUVar5;
        pLVar6 = pUVar5.onPress;
        EventDelegate.Set(pLVar6, SetSpeedFast);
        pLVar6 = this.CDLODBBCECN.onRelease;
        EventDelegate.Set(pLVar6, SetSpeedNormal);
        return;
    }

    public void SetSpeedFast()
    {
        EOHIOMCEHJK.SetSpeed(3);
        SoundHelper.SetMuteFx(true);
    }

    public void SetSpeedNormal()
    {
        this.FMEDNIFHDEK = 1.0f;
        this.EOHIOMCEHJK.SetSpeed(1.0f);
        SoundHelper.SetMuteFx(false);
        return;
    }

    public void PlayVideo(string NODFIHIECAB, string AIAGJMGMGMO, bool EINDPMKDGNN, int OEFDDLGOHAN, int BFDDPJMMLPO, VideoEnd OEBHHOOFGCO)
    {
        Vector3 value;
        Vector3 value_00;
        bool bVar2;
        int iVar3;
        string pSVar4;
        string pSVar5;
        GameObject pGVar6;
        MediaPlayerCtrl pMVar7;
        Transform pTVar8;
        VideoFirstFrameReady pMVar9;
        VideoEnd pMVar11;
        TableManager this_00;
        List<GameDefine.Caption> this_01;
        CommonMessageBox pCVar12;
        VideoFirstFrameReady a;
        VideoEnd a_00;
        int index;
        GameDefine.Caption local_120;
        Scene local_b8;
        Vector3 local_b0;

        pSVar5 = string.Empty;
        bVar2 = NODFIHIECAB.Contains("://");
        if (!bVar2)
        {
            pSVar5 = NODFIHIECAB;
            if (EditorGameOption.IsLoadCdn)
            {
                local_b8 = SceneManager.GetActiveScene();
                pSVar4 = local_b8.name;
                bVar2 = pSVar4 != "Logo";
                if (bVar2)
                {
                    pSVar5 = Application.persistentDataPath;
                    pSVar4 = Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                    pSVar4 = UtilityClass.StrFormat("{0}/{1}/{2}", pSVar5, pSVar4, NODFIHIECAB);
                    pSVar5 = Application.persistentDataPath;
#if CSDP_EXTEND_URLS
                    pSVar5 = NODFIHIECAB;
#elif UNITY_EDITOR
                    pSVar5 = UtilityClass.StrFormat("file://{0}/{1}/{2}", pSVar5, Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME, NODFIHIECAB);
#else
                    pSVar5 = UtilityClass.StrFormat("file:///{0}/{1}/{2}", pSVar5, Patch.Path.DOWNLOAD_ARCHIVE_FOLDER_NAME, NODFIHIECAB);
#endif
                    bVar2 = System.IO.File.Exists(pSVar4);
                    if (!bVar2)
                    {
                        pSVar5 = NODFIHIECAB;
                        if (!XFileManager.IsExistStreamingAsset(NODFIHIECAB))
                        {
                            pCVar12 = CommonMessageBox.Instance;
                            pSVar4 = "ReStart";
                            pSVar5 = "Not exist Movie File";
                            if ((pCVar12) != (null))
                            {
                                pCVar12 = pCVar12.ShowOk(pSVar5, NODFIHIECAB, pSVar4, (HAIGDEJKPGC) =>
                                {
                                    UPSceneManager this_00;

                                    if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                                    {
                                        return;
                                    }
                                    this_00 = UPSceneManager.Instance;
                                    this_00.GameStart(true);
                                    return;
                                });
                                if ((pCVar12) != (null))
                                {
                                    pCVar12.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        pSVar4 = string.Concat("strVideoName ", NODFIHIECAB, " / strUrl ", pSVar5);
        Debug.Log(pSVar4);
        this.ODMDKKGAJGM = -1.0f;
        this.HOEBGKOHCJD = OEFDDLGOHAN;
        this.GPALPMBAOHK = BFDDPJMMLPO;
        SoundHelper.StopAll();
        pGVar6 = this.gameObject;
        pMVar7 = pGVar6.GetComponentInChildren<MediaPlayerCtrl>();
        this.EOHIOMCEHJK = pMVar7;
        pTVar8 = pMVar7.transform;
        local_b0 = new(OEFDDLGOHAN, BFDDPJMMLPO);
        value = local_b0;
        pTVar8.localScale = value;
        this.EOHIOMCEHJK.Load(pSVar5);
        this.BKMEDOFGGHA.Clear();
        bVar2 = string.IsNullOrEmpty(AIAGJMGMGMO);
        if (!(bVar2))
        {
            this_00 = TableManager.Instance;
            this_01 = this_00.GetCaptionDictionary(AIAGJMGMGMO);
            this.BKMEDOFGGHA = this_01;
            index = 0;
            while (true)
            {
                iVar3 = this_01.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                local_120 = this.BKMEDOFGGHA[index];
                local_120.mID = local_120.mVoiceSoundTableID;
                local_120.mCaptionState = GameDefine.ECAPTION_STATE.NONE;
                this.BKMEDOFGGHA[index] = local_120;
                this_01 = this.BKMEDOFGGHA;
                index = (index) + (1);
            }
            pGVar6 = this.AFPCJENLKBL.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pTVar8 = this.AFPCJENLKBL.transform;
            local_b0 = new(0, (BFDDPJMMLPO * -0.5f) + 70.0f, -2);
            value_00 = local_b0;
            pTVar8.localPosition = value_00;
            this.JJFCAHBCOFO.text = string.Empty;
        }
        pGVar6 = this.LPLCCMEDHPI.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, EINDPMKDGNN);
        pGVar6 = this.CDLODBBCECN.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, EINDPMKDGNN);
        pMVar7 = this.EOHIOMCEHJK;
        a = pMVar7.OnVideoFirstFrameReady;
        pMVar9 = (VideoFirstFrameReady) Delegate.Combine(a, (VideoFirstFrameReady) OnVideoPlay);
        pMVar7.OnVideoFirstFrameReady = pMVar9;
        pMVar7 = this.EOHIOMCEHJK;
        a_00 = pMVar7.OnEnd;
        pMVar11 = (VideoEnd) Delegate.Combine(a_00, (VideoEnd) OnVideoEnd);
        pMVar7.OnEnd = pMVar11;
        pMVar11 = (VideoEnd) Delegate.Combine(this.CHJCNIEENHB, OEBHHOOFGCO);
        this.CHJCNIEENHB = pMVar11;
        return;
    }

    public void OnVideoEnd()
    {
        bool bVar1;
        CommonMessageBox this_00;
        MediaPlayerCtrl x;

        SoundHelper.StopAll();
        SoundHelper.SetMuteFx(false);
        SoundHelper.SetMuteBg(false);
        x = this.EOHIOMCEHJK;
        bVar1 = x != null;
        if (bVar1)
        {
            this.EOHIOMCEHJK.UnLoad();
        }
        this_00 = CommonMessageBox.Instance;
        this_00.Hide();
        this.CHJCNIEENHB.Invoke();
        return;
    }

    public void OnVideoPlay()
    {
        int iVar1;
        Vector3 value;
        int iVar2;
        int iVar3;
        Transform this_00;
        float fVolume;
        Vector3 uStack_50;

        this.ODMDKKGAJGM = 0.0f;
        fVolume = LocalPlayerData.GetFloat(LocalPlayerData.Type.VOLUME_BG);
        this.EOHIOMCEHJK.SetVolume(fVolume);
        iVar1 = this.GPALPMBAOHK;
        iVar2 = this.EOHIOMCEHJK.GetVideoHeight();
        iVar3 = this.EOHIOMCEHJK.GetVideoWidth();
        iVar2 = Mathf.CeilToInt((((float)iVar1) / ((float)iVar2)) * ((float)iVar3));
        this.HOEBGKOHCJD = iVar2;
        this_00 = this.EOHIOMCEHJK.transform;
        uStack_50 = new(this.HOEBGKOHCJD, this.GPALPMBAOHK);
        value = uStack_50;
        this_00.localScale = value;
        return;
    }

    public void PlaySummonVideo(string NODFIHIECAB, VideoFirstFrameReady CAMALMEBDKJ)
    {
        Vector3 value;
        bool bVar1;
        string pSVar2;
        GameObject pGVar3;
        MediaPlayerCtrl pMVar4;
        Transform this_00;
        VideoEnd pMVar7;
        CommonMessageBox pCVar8;
        VideoEnd a;
        string pSVar10;

        pSVar2 = string.Empty;
        bVar1 = NODFIHIECAB.Contains("://");
        if ((!(bVar1)))
        {
            pSVar2 = NODFIHIECAB;
            if (EditorGameOption.IsLoadCdn)
            {
                pSVar2 = Application.persistentDataPath;
                pSVar10 = Path.DOWNLOAD_ARCHIVE_FOLDER_NAME;
                pSVar2 = UtilityClass.StrFormat("{0}/{1}/{2}", pSVar2, pSVar10, NODFIHIECAB);
                pSVar10 = Application.persistentDataPath;
#if CSDP_EXTEND_URLS
                pSVar10 = NODFIHIECAB;
#elif UNITY_EDITOR
                pSVar10 = UtilityClass.StrFormat("file://{0}/{1}/{2}", pSVar10, Path.DOWNLOAD_ARCHIVE_FOLDER_NAME, NODFIHIECAB);
#else
                pSVar10 = UtilityClass.StrFormat("file:///{0}/{1}/{2}", pSVar10, Path.DOWNLOAD_ARCHIVE_FOLDER_NAME, NODFIHIECAB);
#endif
                bVar1 = System.IO.File.Exists(pSVar2);
                pSVar2 = pSVar10;
                if ((!(bVar1)) && !XFileManager.IsExistStreamingAsset(NODFIHIECAB))
                {
                    pSVar2 = UtilityClass.StrFormat("Not exist Movie File: {0}", pSVar10);
                    LogClass.DebugLogWarning(pSVar2, null);
                    pCVar8 = CommonMessageBox.Instance;
                    pSVar10 = "ReStart";
                    pSVar2 = "Not exist Movie File";
                    if ((pCVar8) != (null))
                    {
                        pCVar8 = pCVar8.ShowOk(pSVar2, NODFIHIECAB, pSVar10, (HAIGDEJKPGC) =>
                        {
                            UPSceneManager this_00;
                            if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                            {
                                return;
                            }
                            this_00 = UPSceneManager.Instance;
                            this_00.GameStart(true);
                            return;
                        });
                        if ((pCVar8) != (null))
                        {
                            pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                            return;
                        }
                    }
                }
            }
        }
        pGVar3 = this.gameObject;
        pMVar4 = pGVar3.GetComponentInChildren<MediaPlayerCtrl>();
        this.EOHIOMCEHJK = pMVar4;
        this_00 = pMVar4.transform;
        value = Vector3.zero;
        this_00.localScale = value;
        this.EOHIOMCEHJK.Load(pSVar2);
        pGVar3 = this.LPLCCMEDHPI.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        if ((this.CDLODBBCECN) != (null))
        {
            pGVar3 = this.CDLODBBCECN.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            if ((CAMALMEBDKJ) != (null))
            {
                pMVar4 = this.EOHIOMCEHJK;
                pMVar4.OnVideoFirstFrameReady = (VideoFirstFrameReady)Delegate.Combine(pMVar4.OnVideoFirstFrameReady, CAMALMEBDKJ);
            }
            pMVar4 = this.EOHIOMCEHJK;
            a = pMVar4.OnEnd;
            pMVar7 = (VideoEnd) Delegate.Combine(a, (VideoEnd)this.OnSummonVideoEnd);
            pMVar4.OnEnd = pMVar7;
            return;
        }
    }

    public void OnSummonVideoEnd()
    {
        Vector3 value;
        bool bVar1;
        Transform this_00;
        MediaPlayerCtrl x;

        x = this.EOHIOMCEHJK;
        bVar1 = x != null;
        if (bVar1)
        {
            this_00 = this.EOHIOMCEHJK.transform;
            var uStack_30 = Vector3.zero;
            value = uStack_30;
            this_00.localScale = value;
            this.EOHIOMCEHJK.UnLoad();
        }
        return;
    }

    public void OnSummonVideoPlay(int OEFDDLGOHAN, int BFDDPJMMLPO)
    {
        this.HOEBGKOHCJD = OEFDDLGOHAN;
        this.GPALPMBAOHK = BFDDPJMMLPO;
        this.OnVideoPlay();
        return;
    }
}
#endif