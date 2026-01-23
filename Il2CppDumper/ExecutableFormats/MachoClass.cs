namespace Il2CppDumper;

public class MachoSection
{
    public uint addr;
    public uint flags;
    public uint offset;
    public string sectname;
    public uint size;
}

public class MachoSection64Bit
{
    public ulong addr;
    public uint flags;
    public ulong offset;
    public string sectname;
    public ulong size;
}

public class Fat
{
    public uint magic;
    public uint offset;
    public uint size;
}
