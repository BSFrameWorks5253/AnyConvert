using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → BZ2.</summary>
public sealed class LzToBz2Logic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to BZ2";
}
