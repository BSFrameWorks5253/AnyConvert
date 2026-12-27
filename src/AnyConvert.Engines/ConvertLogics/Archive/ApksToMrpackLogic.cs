using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → Modrinth modpack.</summary>
public sealed class ApksToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to Modrinth modpack";
}
