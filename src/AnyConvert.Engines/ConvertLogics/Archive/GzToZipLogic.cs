using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → ZIP.</summary>
public sealed class GzToZipLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to ZIP";
}
