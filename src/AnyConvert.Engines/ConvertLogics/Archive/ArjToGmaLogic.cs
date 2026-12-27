using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → Garry's Mod addon (GMA).</summary>
public sealed class ArjToGmaLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to Garry's Mod addon (GMA)";
}
