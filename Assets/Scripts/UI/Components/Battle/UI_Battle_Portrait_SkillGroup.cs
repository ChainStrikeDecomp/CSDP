using System.Collections.Generic;
using UnityEngine;

public class UI_Battle_Portrait_SkillGroup : MonoBehaviour
{
    private UIGrid KNLGJKILICE;
    private List<SlotInfo> ADDKAAINAKP;
    private int IPDDFLPKDJB;

    public class SlotInfo
    {
        public Transform mTransform;
        public UISprite mImage;
        public UISprite mDimmed;
        public UILabel mLabelCooltime;
        public UISprite mSprCooltime;
        public int mSkillTableID;
        public int mCurCoolTime;
        public bool mIsDead;
    }
}