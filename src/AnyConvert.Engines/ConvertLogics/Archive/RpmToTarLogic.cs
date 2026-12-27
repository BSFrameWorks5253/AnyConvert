using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → TAR.</summary>
public sealed class RpmToTarLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to TAR";
}
