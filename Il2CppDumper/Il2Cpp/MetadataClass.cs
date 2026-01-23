using AssemblyIndex = int;
using ImageIndex = int;
using StringIndex = uint;
using StringLiteralIndex = int;
using FieldIndex = int;
using MethodIndex = int;
using GenericParameterIndex = int;
using GenericParameterConstraintIndex = short;
using CustomAttributeIndex = int;
using EventIndex = int;
using PropertyIndex = int;
using NestedTypeIndex = int;
using InterfacesIndex = int;
using VTableIndex = int;
using DefaultValueDataIndex = int;

namespace Il2CppDumper;

public class Il2CppGlobalMetadataHeader
{
    [Version(Min = 38)] public Il2CppSectionMetadata assemblies;

    [Version(Max = 35)] public int assembliesOffset; // Il2CppAssemblyDefinition

    [Version(Max = 35)] public int assembliesSize;

    [Version(Min = 38)] public Il2CppSectionMetadata attributeData;

    [Version(Min = 29, Max = 35)] public int attributeDataOffset;

    [Version(Min = 29, Max = 35)] public int attributeDataRangeOffset;

    [Version(Min = 38)] public Il2CppSectionMetadata attributeDataRanges;

    [Version(Min = 29, Max = 35)] public int attributeDataRangeSize;

    [Version(Min = 29, Max = 35)] public int attributeDataSize;

    [Version(Min = 21, Max = 27.2)] public int attributesInfoCount;

    [Version(Min = 21, Max = 27.2)] public int attributesInfoOffset; // Il2CppCustomAttributeTypeRange

    [Version(Min = 21, Max = 27.2)] public int attributeTypesCount;

    [Version(Min = 21, Max = 27.2)] public int attributeTypesOffset; // TypeIndex

    [Version(Min = 38)] public Il2CppSectionMetadata events;

    [Version(Max = 35)] public int eventsOffset; // Il2CppEventDefinition

    [Version(Max = 35)] public int eventsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata exportedTypeDefinitions;

    [Version(Min = 24, Max = 35)] public int exportedTypeDefinitionsOffset; // TypeDefinitionIndex

    [Version(Min = 24, Max = 35)] public int exportedTypeDefinitionsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata fieldAndParameterDefaultValueData;

    [Version(Max = 35)] public int fieldAndParameterDefaultValueDataOffset; // int8_t

    [Version(Max = 35)] public int fieldAndParameterDefaultValueDataSize;

    [Version(Min = 38)] public Il2CppSectionMetadata fieldDefaultValues;

    [Version(Max = 35)] public int fieldDefaultValuesOffset; // Il2CppFieldDefaultValue

    [Version(Max = 35)] public int fieldDefaultValuesSize;

    [Version(Min = 38)] public Il2CppSectionMetadata fieldMarshaledSizes;

    [Version(Max = 35)] public int fieldMarshaledSizesOffset; // Il2CppFieldMarshaledSize

    [Version(Max = 35)] public int fieldMarshaledSizesSize;

    [Version(Min = 38)] public Il2CppSectionMetadata fieldRefs;

    [Version(Min = 19, Max = 35)] public int fieldRefsOffset; // Il2CppFieldRef

    [Version(Min = 19, Max = 35)] public int fieldRefsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata fields;

    [Version(Max = 35)] public int fieldsOffset; // Il2CppFieldDefinition

    [Version(Max = 35)] public int fieldsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata genericContainers;

    [Version(Max = 35)] public int genericContainersOffset; // Il2CppGenericContainer

    [Version(Max = 35)] public int genericContainersSize;

    [Version(Min = 38)] public Il2CppSectionMetadata genericParameterConstraints;

    [Version(Max = 35)] public int genericParameterConstraintsOffset; // TypeIndex

    [Version(Max = 35)] public int genericParameterConstraintsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata genericParameters;

    [Version(Max = 35)] public int genericParametersOffset; // Il2CppGenericParameter

    [Version(Max = 35)] public int genericParametersSize;

    [Version(Min = 38)] public Il2CppSectionMetadata images;

    [Version(Max = 35)] public int imagesOffset; // Il2CppImageDefinition

    [Version(Max = 35)] public int imagesSize;

    [Version(Min = 38)] public Il2CppSectionMetadata interfaceOffsets;

    [Version(Max = 35)] public int interfaceOffsetsOffset; // Il2CppInterfaceOffsetPair

    [Version(Max = 35)] public int interfaceOffsetsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata interfaces;

    [Version(Max = 35)] public int interfacesOffset; // TypeIndex

    [Version(Max = 35)] public int interfacesSize;

    [Version(Min = 19, Max = 24.5)] public int metadataUsageListsCount;

    [Version(Min = 19, Max = 24.5)] public int metadataUsageListsOffset; // Il2CppMetadataUsageList

    [Version(Min = 19, Max = 24.5)] public int metadataUsagePairsCount;

    [Version(Min = 19, Max = 24.5)] public int metadataUsagePairsOffset; // Il2CppMetadataUsagePair

    [Version(Min = 38)] public Il2CppSectionMetadata methods;

    [Version(Max = 35)] public int methodsOffset; // Il2CppMethodDefinition

    [Version(Max = 35)] public int methodsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata nestedTypes;

    [Version(Max = 35)] public int nestedTypesOffset; // TypeDefinitionIndex

    [Version(Max = 35)] public int nestedTypesSize;

    [Version(Min = 38)] public Il2CppSectionMetadata parameterDefaultValues;

    [Version(Max = 35)] public int parameterDefaultValuesOffset; // Il2CppParameterDefaultValue

    [Version(Max = 35)] public int parameterDefaultValuesSize;

    [Version(Min = 38)] public Il2CppSectionMetadata parameters;

    [Version(Max = 35)] public int parametersOffset; // Il2CppParameterDefinition

    [Version(Max = 35)] public int parametersSize;

    [Version(Min = 38)] public Il2CppSectionMetadata properties;

    [Version(Max = 35)] public int propertiesOffset; // Il2CppPropertyDefinition

    [Version(Max = 35)] public int propertiesSize;

    [Version(Min = 38)] public Il2CppSectionMetadata referencedAssemblies;

    [Version(Min = 20, Max = 35)] public int referencedAssembliesOffset; // int32_t

    [Version(Min = 20, Max = 35)] public int referencedAssembliesSize;

    [Version(Max = 24.1)] public int rgctxEntriesCount;

    [Version(Max = 24.1)] public int rgctxEntriesOffset; // Il2CppRGCTXDefinition

    public uint sanity;

    [Version(Min = 38)] public Il2CppSectionMetadata stringLiteralData;

    [Version(Max = 35)] public int stringLiteralDataOffset;

    [Version(Max = 35)] public int stringLiteralDataSize;

    [Version(Max = 35)] public int stringLiteralOffset; // string data for managed code

    // - v38

    [Version(Min = 38)] public Il2CppSectionMetadata stringLiterals;

    [Version(Max = 35)] public int stringLiteralSize;

    [Version(Max = 35)] public int stringOffset; // string data for metadata

    [Version(Min = 38)] public Il2CppSectionMetadata strings;

    [Version(Max = 35)] public int stringSize;

    [Version(Min = 38)] public Il2CppSectionMetadata typeDefinitions;

    [Version(Max = 35)] public int typeDefinitionsOffset; // Il2CppTypeDefinition

    [Version(Max = 35)] public int typeDefinitionsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata unresolvedIndirectCallParameterRanges;

    [Version(Min = 38)] public Il2CppSectionMetadata unresolvedIndirectCallParameterTypes;

    [Version(Min = 22, Max = 35)] public int unresolvedVirtualCallParameterRangesOffset; // Il2CppRange

    [Version(Min = 22, Max = 35)] public int unresolvedVirtualCallParameterRangesSize;

    [Version(Min = 22, Max = 35)] public int unresolvedVirtualCallParameterTypesOffset; // TypeIndex

    [Version(Min = 22, Max = 35)] public int unresolvedVirtualCallParameterTypesSize;

    public int version;

    [Version(Min = 38)] public Il2CppSectionMetadata vtableMethods;

    [Version(Max = 35)] public int vtableMethodsOffset; // EncodedMethodIndex

    [Version(Max = 35)] public int vtableMethodsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata windowsRuntimeStrings;

    [Version(Min = 27, Max = 35)] public int windowsRuntimeStringsOffset; // const char*

    [Version(Min = 27, Max = 35)] public int windowsRuntimeStringsSize;

    [Version(Min = 38)] public Il2CppSectionMetadata windowsRuntimeTypeNames;

    [Version(Min = 23, Max = 35)] public int windowsRuntimeTypeNamesOffset; // Il2CppWindowsRuntimeTypeNamePair

    [Version(Min = 23, Max = 35)] public int windowsRuntimeTypeNamesSize;
}

public struct Il2CppSectionMetadata
{
    public int offset;

    public int size;

    public int count;
}

public class Il2CppAssemblyDefinition
{
    public Il2CppAssemblyNameDefinition aname;

    [Version(Max = 24)] public int customAttributeIndex;

    public ImageIndex imageIndex;

    [Version(Max = 15.0)] public Il2CppAssemblyNameDefinition legacyAname;

    [Version(Min = 38.0)] public uint moduleToken;

    [Version(Min = 20)] public int referencedAssemblyCount;

    [Version(Min = 20)] public int referencedAssemblyStart;

    [Version(Min = 24.1)] public uint token;
}

public class Il2CppAssemblyNameDefinition
{
    [Version(Max = 15.0)] [ArrayLength(Length = 8)]
    public byte[] _legacyPublicKeyToken;

    public int build;
    public StringIndex cultureIndex;

    public uint flags;

    public uint hash_alg;
    public int hash_len;

    [Version(Max = 24.3)] public int hashValueIndex;

    public int major;
    public int minor;
    public StringIndex nameIndex;

    [ArrayLength(Length = 8)] public byte[] public_key_token;

    public StringIndex publicKeyIndex;
    public int revision;
}

public class Il2CppImageDefinition
{
    public AssemblyIndex assemblyIndex;

    [Version(Min = 24.1)] public uint customAttributeCount;

    [Version(Min = 24.1)] public CustomAttributeIndex customAttributeStart;

    public MethodIndex entryPointIndex;

    [Version(Min = 24)] public uint exportedTypeCount;

    [Version(Min = 24)] public TypeDefinitionIndex exportedTypeStart;

    public StringIndex nameIndex;

    [Version(Min = 19)] public uint token;

    public uint typeCount;

    public TypeDefinitionIndex typeStart;

    public bool IsValid
    {
        get => nameIndex != 0;
    }
}

public class Il2CppTypeDefinition
{
    public Il2CppTypeDefinitionBitfield bitfield;

    [Version(Max = 24.5)] public TypeIndex byrefTypeIndex;

    public TypeIndex byvalTypeIndex;

    [Version(Min = 21, Max = 22)] public int ccwFunctionIndex;

    [Version(Max = 24)] public int customAttributeIndex;

    public TypeIndex declaringTypeIndex;

    [Version(Max = 22)] public int delegateWrapperFromManagedToNativeIndex;

    [Version(Max = 31)] public TypeIndex elementTypeIndex; // we can probably remove this one. Only used for enums

    public ushort event_count;
    public EventIndex eventStart;
    public ushort field_count;

    public FieldIndex fieldStart;

    public uint flags;

    public GenericContainerIndex genericContainerIndex;

    [Version(Min = 21, Max = 22)] public int guidIndex;

    public ushort interface_offsets_count;
    public InterfacesIndex interfaceOffsetsStart;
    public ushort interfaces_count;
    public InterfacesIndex interfacesStart;

    [Version(Max = 22)] public int marshalingFunctionsIndex;

    public ushort method_count;
    public MethodIndex methodStart;
    public StringIndex nameIndex;
    public StringIndex namespaceIndex;
    public ushort nested_type_count;
    public NestedTypeIndex nestedTypesStart;
    public TypeIndex parentIndex;
    public ushort property_count;
    public PropertyIndex propertyStart;

    [Version(Max = 24.1)] public int rgctxCount;

    [Version(Max = 24.1)] public int rgctxStartIndex;

    [Version(Min = 19)] public uint token;

    public ushort vtable_count;
    public VTableIndex vtableStart;
}

public struct Il2CppTypeDefinitionBitfield
{
    public uint _value;

    public bool ValueType
    {
        get => ((_value >> 0) & 1) == 1;
    }

    public bool EnumType
    {
        get => ((_value >> 1) & 1) == 1;
    }

    public bool HasFinalize
    {
        get => ((_value >> 2) & 1) == 1;
    }

    public bool HasCctor
    {
        get => ((_value >> 3) & 1) == 1;
    }

    public bool IsBlittable
    {
        get => ((_value >> 4) & 1) == 1;
    }

    public bool IsImportOrWindowsRuntime
    {
        get => ((_value >> 5) & 1) == 1;
    }

    public PackingSize PackingSize
    {
        get => (PackingSize)((_value >> 6) & 0b1111);
    }

    public bool DefaultPackingSize
    {
        get => ((_value >> 10) & 1) == 1;
    }

    public bool DefaultClassSize
    {
        get => ((_value >> 11) & 1) == 1;
    }

    public PackingSize ClassSize
    {
        get => (PackingSize)((_value >> 12) & 0b1111);
    }

    public bool IsByRefLike
    {
        get => ((_value >> 13) & 1) == 1;
    }
}

public enum PackingSize
{
    Zero,
    One,
    Two,
    Four,
    Eight,
    Sixteen,
    ThirtyTwo,
    SixtyFour,
    OneHundredTwentyEight
}

public class Il2CppMethodDefinition
{
    [Version(Max = 24)] public int customAttributeIndex;

    [Version(Min = 16)] public TypeDefinitionIndex declaringType;

    [Version(Max = 24.1)] public int delegateWrapperIndex;

    public ushort flags;

    public GenericContainerIndex genericContainerIndex;
    public ushort iflags;

    [Version(Max = 24.1)] public int invokerIndex;

    [Version(Max = 24.1)] public int methodIndex;

    public StringIndex nameIndex;
    public ushort parameterCount;

    public ParameterIndex parameterStart;

    [Version(Min = 31)] public int returnParameterToken;

    public TypeIndex returnType;

    [Version(Max = 24.1)] public int rgctxCount;

    [Version(Max = 24.1)] public int rgctxStartIndex;

    public ushort slot;

    public uint token;

    public bool IsValid
    {
        get => nameIndex != 0;
    }
}

public class Il2CppParameterDefinition
{
    [Version(Max = 24)] public int customAttributeIndex;

    public StringIndex nameIndex;
    public uint token;

    public TypeIndex typeIndex;

    public bool IsValid
    {
        get => nameIndex != 0;
    }
}

public class Il2CppFieldDefinition
{
    [Version(Max = 24)] public int customAttributeIndex;

    public StringIndex nameIndex;

    [Version(Min = 19)] public uint token;

    public TypeIndex typeIndex;

    public bool IsValid
    {
        get => nameIndex != 0;
    }
}

public struct Il2CppFieldDefaultValue
{
    public FieldIndex fieldIndex;
    public TypeIndex typeIndex;
    public DefaultValueDataIndex dataIndex;
}

public class Il2CppPropertyDefinition
{
    public uint attrs;

    [Version(Max = 24)] public int customAttributeIndex;

    public MethodIndex get;
    public StringIndex nameIndex;
    public MethodIndex set;

    [Version(Min = 19)] public uint token;

    public bool IsValid
    {
        get => nameIndex != 0;
    }
}

public struct Il2CppCustomAttributeTypeRange
{
    [Version(Min = 24.1)] public uint token;

    public int start;
    public int count;
}

public struct Il2CppMetadataUsageList
{
    public int start;
    public int count;
}

public struct Il2CppMetadataUsagePair
{
    public uint destinationIndex;
    public uint encodedSourceIndex;
}

public struct Il2CppStringLiteral
{
    [Version(Max = 31)] public uint length;
    public StringLiteralIndex dataIndex;
}

public struct Il2CppParameterDefaultValue
{
    public ParameterIndex parameterIndex;
    public TypeIndex typeIndex;
    public DefaultValueDataIndex dataIndex;
}

public class Il2CppEventDefinition
{
    public MethodIndex add;

    [Version(Max = 24)] public int customAttributeIndex;

    public StringIndex nameIndex;
    public MethodIndex raise;
    public MethodIndex remove;

    [Version(Min = 19)] public uint token;

    public TypeIndex typeIndex;

    public bool IsValid
    {
        get => nameIndex != 0;
    }
}

public class Il2CppGenericContainer
{
    /* Our type parameters. */
    public GenericParameterIndex genericParameterStart;

    /* If true, we're a generic method, otherwise a generic type definition. */
    public int is_method;

    /* index of the generic type definition or the generic method definition corresponding to this container */
    public int ownerIndex; // either index into Il2CppClass metadata array or Il2CppMethodDefinition array
    public int type_argc;
}

public struct Il2CppFieldRef
{
    public TypeIndex typeIndex;
    public FieldIndex fieldIndex; // local offset into type fields
}

public class Il2CppGenericParameter
{
    public short constraintsCount;
    public GenericParameterConstraintIndex constraintsStart;
    public ushort flags;
    public StringIndex nameIndex;
    public ushort num;
    public GenericContainerIndex ownerIndex; /* Type or method this parameter was defined in. */
}

public enum Il2CppRGCTXDataType
{
    IL2CPP_RGCTX_DATA_INVALID,
    IL2CPP_RGCTX_DATA_TYPE,
    IL2CPP_RGCTX_DATA_CLASS,
    IL2CPP_RGCTX_DATA_METHOD,
    IL2CPP_RGCTX_DATA_ARRAY,
    IL2CPP_RGCTX_DATA_CONSTRAINED
}

public struct Il2CppRGCTXDefinitionData
{
    public int rgctxDataDummy;

    public int methodIndex
    {
        get => rgctxDataDummy;
    }

    public int typeIndex
    {
        get => rgctxDataDummy;
    }
}

public class Il2CppRGCTXDefinition
{
    [Version(Min = 27.2)] public ulong _data;

    [Version(Max = 27.1)] public Il2CppRGCTXDefinitionData data;

    [Version(Min = 29)] public ulong type_post29;

    [Version(Max = 27.1)] public int type_pre29;

    public Il2CppRGCTXDataType type
    {
        get => type_post29 == 0 ? (Il2CppRGCTXDataType)type_pre29 : (Il2CppRGCTXDataType)type_post29;
    }
}

public enum Il2CppMetadataUsage
{
    kIl2CppMetadataUsageInvalid,
    kIl2CppMetadataUsageTypeInfo,
    kIl2CppMetadataUsageIl2CppType,
    kIl2CppMetadataUsageMethodDef,
    kIl2CppMetadataUsageFieldInfo,
    kIl2CppMetadataUsageStringLiteral,
    kIl2CppMetadataUsageMethodRef
}

public struct Il2CppCustomAttributeDataRange
{
    public uint token;
    public uint startOffset;
}

public enum IndexType
{
    Type,
    TypeDefinition,
    GenericContainer,
    Parameter
}

public enum IndexSize
{
    Byte = 1,
    UShort = 2,
    Int = 4,
    Default = Int
}

public interface IIl2CppIndex
{
    static IndexType Type { get; }
    static abstract IndexSize Size { get; set; }
    int Value { get; }

    void Read(BinaryStream stream);
}

public struct TypeIndex(int value) : IIl2CppIndex
{
    public static IndexSize Size { get; set; } = IndexSize.Default;
    public int Value { get; private set; } = value;

    public void Read(BinaryStream stream)
    {
        Value = stream.ReadIndex<TypeIndex>();
    }

    public static implicit operator int(TypeIndex idx)
    {
        return idx.Value;
    }

    public static implicit operator TypeIndex(int idx)
    {
        return new TypeIndex(idx);
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}

public struct TypeDefinitionIndex(int value) : IIl2CppIndex
{
    public static IndexSize Size { get; set; } = IndexSize.Default;
    public int Value { get; private set; } = value;

    public void Read(BinaryStream stream)
    {
        Value = stream.ReadIndex<TypeDefinitionIndex>();
    }

    public static implicit operator int(TypeDefinitionIndex idx)
    {
        return idx.Value;
    }

    public static implicit operator TypeDefinitionIndex(int idx)
    {
        return new TypeDefinitionIndex(idx);
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}

public struct GenericContainerIndex(int value) : IIl2CppIndex
{
    public static IndexSize Size { get; set; } = IndexSize.Default;
    public int Value { get; private set; } = value;

    public void Read(BinaryStream stream)
    {
        Value = stream.ReadIndex<GenericContainerIndex>();
    }

    public static implicit operator int(GenericContainerIndex idx)
    {
        return idx.Value;
    }

    public static implicit operator GenericContainerIndex(int idx)
    {
        return new GenericContainerIndex(idx);
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}

public struct ParameterIndex(int value) : IIl2CppIndex
{
    public static IndexSize Size { get; set; } = IndexSize.Default;
    public int Value { get; private set; } = value;

    public void Read(BinaryStream stream)
    {
        Value = stream.ReadIndex<ParameterIndex>();
    }

    public static implicit operator int(ParameterIndex idx)
    {
        return idx.Value;
    }

    public static implicit operator ParameterIndex(int idx)
    {
        return new ParameterIndex(idx);
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}
