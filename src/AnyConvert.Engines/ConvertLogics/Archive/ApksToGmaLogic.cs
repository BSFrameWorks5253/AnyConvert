using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → Garry's Mod addon (GMA).</summary>
public sealed class ApksToGmaLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to Garry's Mod addon (GMA)";
}
