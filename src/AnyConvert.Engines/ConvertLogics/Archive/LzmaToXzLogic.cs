using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → XZ.</summary>
public sealed class LzmaToXzLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to XZ";
}
