using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → Garry's Mod addon (GMA).</summary>
public sealed class TzstToGmaLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to Garry's Mod addon (GMA)";
}
