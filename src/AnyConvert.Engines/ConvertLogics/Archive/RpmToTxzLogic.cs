using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → TAR.XZ.</summary>
public sealed class RpmToTxzLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to TAR.XZ";
}
