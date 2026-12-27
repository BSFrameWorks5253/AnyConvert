using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → Garry's Mod addon (GMA).</summary>
public sealed class RpmToGmaLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to Garry's Mod addon (GMA)";
}
