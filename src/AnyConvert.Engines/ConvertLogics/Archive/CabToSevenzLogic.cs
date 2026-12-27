using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → 7Z.</summary>
public sealed class CabToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to 7Z";
}
