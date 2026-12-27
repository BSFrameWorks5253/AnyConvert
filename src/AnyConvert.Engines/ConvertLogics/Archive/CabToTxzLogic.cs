using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → TAR.XZ.</summary>
public sealed class CabToTxzLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to TAR.XZ";
}
