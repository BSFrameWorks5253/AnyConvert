using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → Garry's Mod addon (GMA).</summary>
public sealed class CabToGmaLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to Garry's Mod addon (GMA)";
}
