using MethodIndex = int;
using GenericInstIndex = int;
using GenericMethodIndex = int;

namespace Il2CppDumper;

public class Il2CppCodeRegistration
{
    [Version(Min = 21, Max = 22)] public ulong ccwMarshalingFunctions;

    [Version(Min = 21, Max = 22)] public ulong ccwMarshalingFunctionsCount;

    [Version(Min = 24.2)] public ulong codeGenModules;

    [Version(Min = 24.2)] public ulong codeGenModulesCount;

    [Version(Max = 24.5)] public ulong customAttributeCount;

    [Version(Max = 24.5)] public ulong customAttributeGenerators;

    [Version(Max = 22)] public ulong delegateWrappersFromManagedToNative;

    [Version(Max = 22)] public ulong delegateWrappersFromManagedToNativeCount;

    [Version(Min = 24.5, Max = 24.5)] [Version(Min = 27.1)]
    public ulong genericAdjustorThunks;

    public ulong genericMethodPointers;

    public ulong genericMethodPointersCount;

    [Version(Min = 21, Max = 22)] public ulong guidCount;

    [Version(Min = 21, Max = 22)] public ulong guids; // Il2CppGuid

    [Version(Min = 23)] public ulong interopData;

    [Version(Min = 23)] public ulong interopDataCount;

    public ulong invokerPointers;

    public ulong invokerPointersCount;

    [Version(Max = 22)] public ulong marshalingFunctions;

    [Version(Max = 22)] public ulong marshalingFunctionsCount;

    [Version(Max = 24.1)] public ulong methodPointers;

    [Version(Max = 24.1)] public ulong methodPointersCount;

    public ulong reversePInvokeWrapperCount;

    public ulong reversePInvokeWrappers;

    [Version(Min = 29.1)] public ulong unresolvedInstanceCallPointers;

    [Version(Min = 29.1)] public ulong unresolvedStaticCallPointers;

    [Version(Min = 22)] public ulong unresolvedVirtualCallCount; //29.1 unresolvedIndirectCallCount;

    [Version(Min = 22)] public ulong unresolvedVirtualCallPointers;

    [Version(Min = 24.3)] public ulong windowsRuntimeFactoryCount;

    [Version(Min = 24.3)] public ulong windowsRuntimeFactoryTable;
}

public class Il2CppMetadataRegistration
{
    public ulong fieldOffsets;

    public long fieldOffsetsCount;

    public ulong genericClasses;
    public long genericClassesCount;
    public ulong genericInsts;

    public long genericInstsCount;
    public ulong genericMethodTable;
    public long genericMethodTableCount;

    [Version(Min = 19)] public ulong metadataUsages;

    [Version(Min = 19)] public ulong metadataUsagesCount;

    [Version(Max = 16)] public ulong methodReferences;

    [Version(Max = 16)] public long methodReferencesCount;

    public ulong methodSpecs;
    public long methodSpecsCount;
    public ulong typeDefinitionsSizes;

    public long typeDefinitionsSizesCount;
    public ulong types;
    public long typesCount;
}

public enum Il2CppTypeEnum
{
    IL2CPP_TYPE_END = 0x00, /* End of List */
    IL2CPP_TYPE_VOID = 0x01,
    IL2CPP_TYPE_BOOLEAN = 0x02,
    IL2CPP_TYPE_CHAR = 0x03,
    IL2CPP_TYPE_I1 = 0x04,
    IL2CPP_TYPE_U1 = 0x05,
    IL2CPP_TYPE_I2 = 0x06,
    IL2CPP_TYPE_U2 = 0x07,
    IL2CPP_TYPE_I4 = 0x08,
    IL2CPP_TYPE_U4 = 0x09,
    IL2CPP_TYPE_I8 = 0x0a,
    IL2CPP_TYPE_U8 = 0x0b,
    IL2CPP_TYPE_R4 = 0x0c,
    IL2CPP_TYPE_R8 = 0x0d,
    IL2CPP_TYPE_STRING = 0x0e,
    IL2CPP_TYPE_PTR = 0x0f, /* arg: <type> token */
    IL2CPP_TYPE_BYREF = 0x10, /* arg: <type> token */
    IL2CPP_TYPE_VALUETYPE = 0x11, /* arg: <type> token */
    IL2CPP_TYPE_CLASS = 0x12, /* arg: <type> token */

    IL2CPP_TYPE_VAR =
        0x13, /* Generic parameter in a generic type definition, represented as number (compressed unsigned integer) number */
    IL2CPP_TYPE_ARRAY = 0x14, /* type, rank, boundsCount, bound1, loCount, lo1 */
    IL2CPP_TYPE_GENERICINST = 0x15, /* <type> <type-arg-count> <type-1> \x{2026} <type-n> */
    IL2CPP_TYPE_TYPEDBYREF = 0x16,
    IL2CPP_TYPE_I = 0x18,
    IL2CPP_TYPE_U = 0x19,
    IL2CPP_TYPE_FNPTR = 0x1b, /* arg: full method signature */
    IL2CPP_TYPE_OBJECT = 0x1c,
    IL2CPP_TYPE_SZARRAY = 0x1d, /* 0-based one-dim-array */

    IL2CPP_TYPE_MVAR =
        0x1e, /* Generic parameter in a generic method definition, represented as number (compressed unsigned integer)  */
    IL2CPP_TYPE_CMOD_REQD = 0x1f, /* arg: typedef or typeref token */
    IL2CPP_TYPE_CMOD_OPT = 0x20, /* optional arg: typedef or typref token */
    IL2CPP_TYPE_INTERNAL = 0x21, /* CLR internal type */

    IL2CPP_TYPE_MODIFIER = 0x40, /* Or with the following types */
    IL2CPP_TYPE_SENTINEL = 0x41, /* Sentinel for varargs method signature */
    IL2CPP_TYPE_PINNED = 0x45, /* Local var that points to pinned object */

    IL2CPP_TYPE_ENUM = 0x55, /* an enumeration */
    IL2CPP_TYPE_IL2CPP_TYPE_INDEX = 0xff /* an index into IL2CPP type metadata table */
}

public class Il2CppType
{
    public uint bits;
    public ulong datapoint;
    public Union data { get; set; }
    public uint attrs { get; set; }
    public Il2CppTypeEnum type { get; set; }
    public uint num_mods { get; set; }
    public uint byref { get; set; }
    public uint pinned { get; set; }
    public uint valuetype { get; set; }

    public void Init(double version)
    {
        attrs = bits & 0xffff;
        type = (Il2CppTypeEnum)((bits >> 16) & 0xff);
        if (version >= 27.2)
        {
            num_mods = (bits >> 24) & 0x1f;
            byref = (bits >> 29) & 1;
            pinned = (bits >> 30) & 1;
            valuetype = bits >> 31;
        }
        else
        {
            num_mods = (bits >> 24) & 0x3f;
            byref = (bits >> 30) & 1;
            pinned = bits >> 31;
        }

        data = new Union { dummy = datapoint };
    }

    public class Union
    {
        public ulong dummy;

        /// <summary>
        ///     for VALUETYPE and CLASS
        /// </summary>
        public long klassIndex
        {
            get => (long)dummy;
        }

        /// <summary>
        ///     for VALUETYPE and CLASS at runtime
        /// </summary>
        public ulong typeHandle
        {
            get => dummy;
        }

        /// <summary>
        ///     for PTR and SZARRAY
        /// </summary>
        public ulong type
        {
            get => dummy;
        }

        /// <summary>
        ///     for ARRAY
        /// </summary>
        public ulong array
        {
            get => dummy;
        }

        /// <summary>
        ///     for VAR and MVAR
        /// </summary>
        public long genericParameterIndex
        {
            get => (long)dummy;
        }

        /// <summary>
        ///     for VAR and MVAR at runtime
        /// </summary>
        public ulong genericParameterHandle
        {
            get => dummy;
        }

        /// <summary>
        ///     for GENERICINST
        /// </summary>
        public ulong generic_class
        {
            get => dummy;
        }
    }
}

public class Il2CppGenericClass
{
    public ulong cached_class; /* if present, the Il2CppClass corresponding to the instantiation.  */

    public Il2CppGenericContext
        context; /* a context that contains the type instantiation doesn't contain any method instantiation */

    [Version(Min = 27)] public ulong type; /* the generic type definition */

    [Version(Max = 24.5)] public long typeDefinitionIndex; /* the generic type definition */
}

public class Il2CppGenericContext
{
    /* The instantiation corresponding to the class generic parameters */
    public ulong class_inst;

    /* The instantiation corresponding to the method generic parameters */
    public ulong method_inst;
}

public class Il2CppGenericInst
{
    public long type_argc;
    public ulong type_argv;

    public bool Valid
    {
        get => type_argc > 0;
    }
}

public class Il2CppArrayType
{
    public ulong etype;
    public ulong lobounds;
    public byte numlobounds;
    public byte numsizes;
    public byte rank;

    public ulong sizes;
}

public class Il2CppGenericMethodFunctionsDefinitions
{
    public GenericMethodIndex genericMethodIndex;
    public Il2CppGenericMethodIndices indices;
}

public class Il2CppGenericMethodIndices
{
    [Version(Min = 24.5, Max = 24.5)] [Version(Min = 27.1)]
    public MethodIndex adjustorThunk;

    public MethodIndex invokerIndex;
    public MethodIndex methodIndex;
}

public class Il2CppMethodSpec
{
    public GenericInstIndex classIndexIndex;
    public MethodIndex methodDefinitionIndex;
    public GenericInstIndex methodIndexIndex;
}

public class Il2CppCodeGenModule
{
    [Version(Min = 24.5, Max = 24.5)] [Version(Min = 27.1)]
    public long adjustorThunkCount;

    [Version(Min = 24.5, Max = 24.5)] [Version(Min = 27.1)]
    public ulong adjustorThunks;

    [Version(Min = 27)] public ulong codeRegistaration; // Per-assembly mode only

    [Version(Min = 27, Max = 27.2)] public ulong customAttributeCacheGenerator;

    public ulong debuggerMetadata;
    public ulong invokerIndices;

    [Version(Min = 27)] public ulong metadataRegistration; // Per-assembly mode only

    public long methodPointerCount;
    public ulong methodPointers;

    [Version(Min = 27)] public ulong moduleInitializer;

    public ulong moduleName;

    public ulong reversePInvokeWrapperCount;
    public ulong reversePInvokeWrapperIndices;
    public ulong rgctxRanges;

    public long rgctxRangesCount;
    public ulong rgctxs;
    public long rgctxsCount;

    [Version(Min = 27)] public ulong staticConstructorTypeIndices;
}

public class Il2CppRange
{
    public int length;
    public int start;
}

public class Il2CppTokenRangePair
{
    public Il2CppRange range;
    public uint token;
}
