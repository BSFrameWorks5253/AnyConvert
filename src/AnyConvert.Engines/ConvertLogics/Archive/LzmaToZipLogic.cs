using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → ZIP.</summary>
public sealed class LzmaToZipLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to ZIP";
}
