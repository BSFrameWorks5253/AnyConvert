using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → GZ.</summary>
public sealed class RpmToGzLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to GZ";
}
