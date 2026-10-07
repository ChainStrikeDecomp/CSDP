using UnityEngine;

public class TweenDepth : UITweener
{
    [SerializeField]
    public int depth_from;
    [SerializeField]
    public int depth_to;
    private UIWidget GBIFMPCAFEG;

    public int value { get => cachedWidget.depth; set => cachedWidget.depth = value; }
    public UIWidget cachedWidget
    {
        get
        {
            var pUVar2 = GBIFMPCAFEG;
            if (pUVar2 == null)
            {
                pUVar2 = this.transform.GetComponent<UIWidget>();
                GBIFMPCAFEG = pUVar2;
            }
            return GBIFMPCAFEG;
        }
    }

    public TweenDepth()
    {
        this.depth_from = 1;
        this.depth_to = 1;
        return;
    }

    protected override void OnUpdate(float GIAGEKFOHKK, bool LBDNPKENLHJ)
    {
        int iVar1;
        int iVar2;
        float fVar3;
        iVar1 = this.depth_from;
        iVar2 = this.depth_to;
        fVar3 = Mathf.Lerp(iVar1, iVar2, GIAGEKFOHKK);
        this.value = (int)fVar3;
        return;
    }

    public static TweenDepth Begin(GameObject KPABBBGBLAP, float CDMHAMIHDAI, int MPFFGBMJENO)
    {
        TweenDepth this_00;

        this_00 = UITweener.Begin<TweenDepth>(KPABBBGBLAP, CDMHAMIHDAI, 0.0f);
        this_00.value = this_00.depth_from;
        this_00.depth_to = MPFFGBMJENO;
        if ((CDMHAMIHDAI) <= (0.0f))
        {
            this_00.Sample(1.0f, true);
            this_00.enabled = false;
        }
        return this_00;
    }

}