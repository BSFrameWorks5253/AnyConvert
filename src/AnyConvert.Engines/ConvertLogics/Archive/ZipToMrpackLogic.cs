using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → Modrinth modpack.</summary>
public sealed class ZipToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to Modrinth modpack";
}
