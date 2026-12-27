using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → Garry's Mod addon (GMA).</summary>
public sealed class MrpackToGmaLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to Garry's Mod addon (GMA)";
}
