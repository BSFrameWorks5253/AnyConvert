using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → GZ.</summary>
public sealed class CabToGzLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to GZ";
}
