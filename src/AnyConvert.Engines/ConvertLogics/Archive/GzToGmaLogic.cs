using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → Garry's Mod addon (GMA).</summary>
public sealed class GzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to Garry's Mod addon (GMA)";
}
