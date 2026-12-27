using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → ZIP.</summary>
public sealed class MrpackToZipLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to ZIP";
}
