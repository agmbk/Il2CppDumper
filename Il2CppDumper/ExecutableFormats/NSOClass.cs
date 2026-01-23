namespace Il2CppDumper;

public class NSOHeader
{
    public NSORelativeExtent APIInfo;

    public NSOSegmentHeader BssSegment;
    public uint BssSize;
    public uint DataCompressedSize;
    public byte[] DataHash;
    public NSOSegmentHeader DataSegment;
    public byte[] DigestBuildID;
    public NSORelativeExtent DynStr;
    public NSORelativeExtent DynSym;
    public uint Flags;
    public uint Magic;
    public uint ModuleFileSize;
    public uint ModuleOffset;
    public byte[] Padding;
    public uint Reserved;
    public uint RoDataCompressedSize;
    public byte[] RoDataHash;
    public NSOSegmentHeader RoDataSegment;
    public uint TextCompressedSize;
    public byte[] TextHash;
    public NSOSegmentHeader TextSegment;
    public uint Version;
}

public class NSOSegmentHeader
{
    public uint DecompressedSize;
    public uint FileOffset;
    public uint MemoryOffset;
}

public class NSORelativeExtent
{
    public uint RegionRoDataOffset;
    public uint RegionSize;
}
