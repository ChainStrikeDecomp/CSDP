public class CheckUITabType : ICheckUITabType
{
    public int mIType;

    public CheckUITabType(int OMFLOJFMKNO)
    {
        this.mIType = OMFLOJFMKNO;
        return;
    }


    public int GetTabType()
    {
        return this.mIType;
    }

    public void SetTabType(int OMFLOJFMKNO)
    {
        throw new System.NotImplementedException();
    }
}