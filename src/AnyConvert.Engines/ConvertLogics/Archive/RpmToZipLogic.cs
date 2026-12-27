using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → ZIP.</summary>
public sealed class RpmToZipLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to ZIP";
}
