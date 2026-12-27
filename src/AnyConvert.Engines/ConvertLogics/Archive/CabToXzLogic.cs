using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → XZ.</summary>
public sealed class CabToXzLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to XZ";
}
