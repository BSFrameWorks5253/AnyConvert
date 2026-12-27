using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → GZ.</summary>
public sealed class LzmaToGzLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to GZ";
}
