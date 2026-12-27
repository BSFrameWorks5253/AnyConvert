using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → ZIP.</summary>
public sealed class ApksToZipLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to ZIP";
}
