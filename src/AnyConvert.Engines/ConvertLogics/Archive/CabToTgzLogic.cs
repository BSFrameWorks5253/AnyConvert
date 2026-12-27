using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → TAR.GZ.</summary>
public sealed class CabToTgzLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to TAR.GZ";
}
