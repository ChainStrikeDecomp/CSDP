public class UI_Indicator : BaseSubUI
{
    public new void Awake()
    {
        UIManager this_00;

        base.Awake();
        this_00 = UIManager.Instance;
        this_00.DontBack = true;
        return;
    }

    public void OnDisable()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DontBack = false;
        return;
    }
}