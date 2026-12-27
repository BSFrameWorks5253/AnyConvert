using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → ZIP.</summary>
public sealed class TzToZipLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to ZIP";
}
