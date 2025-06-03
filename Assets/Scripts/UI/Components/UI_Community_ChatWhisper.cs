using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Community_ChatWhisper : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject LPMAADBCPKP;
    private UIButton EJPIDOFKEIE;
    private GameObject ALBHCNEABFB;
    private GameObject EIHBECNPLHF;
    private GameObject KPFHEEEBINB;
    private UIButton KCLMBHFLNLC;
    private UILabel LJGPIBIDCMC;
    private UILabel GKNMHLPDKNA;
    private UIToggle HHBEMNDIJPH;
    private UIToggle ODFMKJAIDLP;
    private UI_UPGridReuse OKANNJAGFLH;
    private GameObject GDNDEKDPGNB;
    private GameObject PEMLEINJLAI;
    public long mSelectedUserId;
    private ListType JPDLBCHGGGP;
    private List<GameDefine.FriendObj> FEEGLJLGLFF;
    private List<GameDefine.GuildUserObj> GANAOGOPDML;
    private List<TCPDefine.UserChatInfo> EDNPEMIGIOP;
    private Coroutine MOIDCEPDKEN;
    private bool DOPLMABDCBJ;
    private IWhisperBadge LJGADIFBIHK;
    private WaitForSeconds LPGJJHFFAJF;
    private WaitForSeconds MEFOJKMOAPI;

    private class WhisperSlot : MonoBehaviour
    {
        private UIButton GEEBCHFPLPA;
        private GameObject IOLAGFKKJHB;
        private GameObject EIHBECNPLHF;
        private GameObject AKLLBIPCLKL;
        private GameObject DCBHMGNABJK;
        private UILabel JNOCGLGJCKH;
        private UILabel LJGPIBIDCMC;
        private UISprite BIFBPKFIGOL;
        private bool BBFJAHPHKLF;

        private void Awake()
        {
            throw new NotImplementedException();
        }
    }

    public enum ListType
    {
        Friend = 0,
        Guild = 1
    }

    private void Awake()
    {
        throw new NotImplementedException();
    }

    internal void Init()
    {
        throw new NotImplementedException();
    }

    public UI_Community_ChatWhisper()
    {
        List<FriendObj> this_00;
        List<GuildUserObj> this_01;
        WaitForSeconds pWVar1;

        this_00 = new();
        this.FEEGLJLGLFF = this_00;
        this_01 = new();
        this.GANAOGOPDML = this_01;
        pWVar1 = new(1.0f);
        this.LPGJJHFFAJF = pWVar1;
        pWVar1 = new(0.8f);
        this.MEFOJKMOAPI = pWVar1;
    }
}