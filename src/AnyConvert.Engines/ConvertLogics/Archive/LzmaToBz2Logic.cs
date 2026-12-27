using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → BZ2.</summary>
public sealed class LzmaToBz2Logic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to BZ2";
}
