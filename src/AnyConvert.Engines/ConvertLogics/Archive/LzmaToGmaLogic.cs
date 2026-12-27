using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → Garry's Mod addon (GMA).</summary>
public sealed class LzmaToGmaLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to Garry's Mod addon (GMA)";
}
