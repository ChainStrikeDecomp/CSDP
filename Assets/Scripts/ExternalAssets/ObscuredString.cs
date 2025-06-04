/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a paid asset (CodeStage's anti-cheat) so the class here is a placeholder
 * without full functionality to facilitate decomps.
 */
public class ObscuredString
{
    private string value = "";

    public ObscuredString(string value)
    {
        this.value = value;
    }

    public static implicit operator ObscuredString(string source) => new(source);
    public static implicit operator string(ObscuredString source) => source.value;
}