using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → 7Z.</summary>
public sealed class ApksToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to 7Z";
}
