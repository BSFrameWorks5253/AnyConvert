using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → TAR.GZ.</summary>
public sealed class RpmToTgzLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to TAR.GZ";
}
