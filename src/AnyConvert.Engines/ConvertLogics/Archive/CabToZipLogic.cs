using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → ZIP.</summary>
public sealed class CabToZipLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to ZIP";
}
