using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → TAR.BZ2.</summary>
public sealed class LzmaToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to TAR.BZ2";
}
