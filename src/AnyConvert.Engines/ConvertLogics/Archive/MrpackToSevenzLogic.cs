using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → 7Z.</summary>
public sealed class MrpackToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to 7Z";
}
