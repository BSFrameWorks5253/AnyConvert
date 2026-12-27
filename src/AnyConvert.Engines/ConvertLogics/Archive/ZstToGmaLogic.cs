using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → Garry's Mod addon (GMA).</summary>
public sealed class ZstToGmaLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to Garry's Mod addon (GMA)";
}
