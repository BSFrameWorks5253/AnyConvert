using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → 7Z.</summary>
public sealed class LzmaToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to 7Z";
}
