/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a paid asset (CodeStage's anti-cheat) so the class here is a placeholder
 * without full functionality to facilitate decomps.
 */
public class ObscuredInt
{
    private int value;

    public ObscuredInt(int value)
    {
        this.value = value;
    }

    public static implicit operator ObscuredInt(int source) => new(source);
    public static implicit operator int(ObscuredInt source) => source.value;

    public static ObscuredInt operator ++(ObscuredInt source)
    {
        return new(source.value + 1);
    }

    public static ObscuredInt operator --(ObscuredInt source)
    {
        return new(source.value - 1);
    }
}