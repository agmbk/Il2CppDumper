using System;

namespace Il2CppDumper;

public class DosHeader
{
    public ushort Cblp;
    public ushort Cp;
    public ushort Cparhdr;
    public ushort Crlc;
    public ushort Cs;
    public ushort Csum;
    public ushort Ip;
    public uint Lfanew;
    public ushort Lfarlc;
    public ushort Magic;
    public ushort Maxalloc;
    public ushort Minalloc;
    public ushort Oemid;
    public ushort Oeminfo;
    public ushort Ovno;

    [ArrayLength(Length = 4)] public ushort[] Res;

    [ArrayLength(Length = 10)] public ushort[] Res2;

    public ushort Sp;
    public ushort Ss;
}

public class FileHeader
{
    public ushort Characteristics;
    public ushort Machine;
    public ushort NumberOfSections;
    public uint NumberOfSymbols;
    public uint PointerToSymbolTable;
    public ushort SizeOfOptionalHeader;
    public uint TimeDateStamp;
}

public class OptionalHeader
{
    public uint AddressOfEntryPoint;
    public uint BaseOfCode;
    public uint BaseOfData;
    public uint CheckSum;
    public ushort DllCharacteristics;
    public uint FileAlignment;
    public uint ImageBase;
    public uint LoaderFlags;
    public ushort Magic;
    public ushort MajorImageVersion;
    public byte MajorLinkerVersion;
    public ushort MajorOperatingSystemVersion;
    public ushort MajorSubsystemVersion;
    public ushort MinorImageVersion;
    public byte MinorLinkerVersion;
    public ushort MinorOperatingSystemVersion;
    public ushort MinorSubsystemVersion;
    public uint NumberOfRvaAndSizes;
    public uint SectionAlignment;
    public uint SizeOfCode;
    public uint SizeOfHeaders;
    public uint SizeOfHeapCommit;
    public uint SizeOfHeapReserve;
    public uint SizeOfImage;
    public uint SizeOfInitializedData;
    public uint SizeOfStackCommit;
    public uint SizeOfStackReserve;
    public uint SizeOfUninitializedData;
    public ushort Subsystem;

    public uint Win32VersionValue;
    //public DataDirectory[] DataDirectory;
}

public class OptionalHeader64
{
    public uint AddressOfEntryPoint;
    public uint BaseOfCode;
    public uint CheckSum;
    public ushort DllCharacteristics;
    public uint FileAlignment;
    public ulong ImageBase;
    public uint LoaderFlags;
    public ushort Magic;
    public ushort MajorImageVersion;
    public byte MajorLinkerVersion;
    public ushort MajorOperatingSystemVersion;
    public ushort MajorSubsystemVersion;
    public ushort MinorImageVersion;
    public byte MinorLinkerVersion;
    public ushort MinorOperatingSystemVersion;
    public ushort MinorSubsystemVersion;
    public uint NumberOfRvaAndSizes;
    public uint SectionAlignment;
    public uint SizeOfCode;
    public uint SizeOfHeaders;
    public ulong SizeOfHeapCommit;
    public ulong SizeOfHeapReserve;
    public uint SizeOfImage;
    public uint SizeOfInitializedData;
    public ulong SizeOfStackCommit;
    public ulong SizeOfStackReserve;
    public uint SizeOfUninitializedData;
    public ushort Subsystem;

    public uint Win32VersionValue;
    //public DataDirectory[] DataDirectory;
}

/*public class DataDirectory
{
    public uint VirtualAddress;
    public uint Size;
}*/

public class SectionHeader
{
    public uint Characteristics;

    [ArrayLength(Length = 8)] public byte[] Name;

    public ushort NumberOfLinenumbers;
    public ushort NumberOfRelocations;
    public uint PointerToLinenumbers;
    public uint PointerToRawData;
    public uint PointerToRelocations;
    public uint SizeOfRawData;
    public uint VirtualAddress;
    public uint VirtualSize;
}

[Flags]
public enum SectionCharacteristics : uint
{
    IMAGE_SCN_MEM_EXECUTE = 0x20000000,
    IMAGE_SCN_MEM_READ = 0x40000000,
    IMAGE_SCN_MEM_WRITE = 0x80000000
}
