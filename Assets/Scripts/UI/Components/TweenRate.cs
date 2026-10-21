using UnityEngine;

public class TweenRate : UITweener
{
    public float from;
    public float to;
    private float OLLNDFPADCP;

    public float value { get => OLLNDFPADCP; }

    public TweenRate()
    {
        this.from = 1.0f;
        this.to = 1.0f;
        return;
    }

    public static TweenRate Begin(GameObject KPABBBGBLAP, float CDMHAMIHDAI, float JGFEFMGJIAI)
    {
        TweenRate this_00;

        this_00 = UITweener.Begin<TweenRate>(KPABBBGBLAP, CDMHAMIHDAI, 0.0f);
        if ((this_00) != (null))
        {
            this_00.from = this_00.OLLNDFPADCP;
            this_00.to = JGFEFMGJIAI;
            if ((CDMHAMIHDAI) <= (0.0))
            {
                this_00.Sample(1.0f, true);
                this_00.enabled = false;
            }
        }
        return this_00;
    }

    protected override void OnUpdate(float GIAGEKFOHKK, bool LBDNPKENLHJ)
    {
        float fVar1;
        float a;

        a = this.from;
        fVar1 = this.to;
        fVar1 = Mathf.Lerp(a, fVar1, GIAGEKFOHKK);
        this.OLLNDFPADCP = fVar1;
        return;
    }

    public override void SetEndToCurrentValue()
    {
        this.to = this.OLLNDFPADCP;
        return;
    }

    public override void SetStartToCurrentValue()
    {
        this.from = this.OLLNDFPADCP;
        return;
    }
}