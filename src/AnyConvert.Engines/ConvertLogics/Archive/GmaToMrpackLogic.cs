using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Garry's Mod addon (GMA) → Modrinth modpack.</summary>
public sealed class GmaToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "gma";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Garry's Mod addon (GMA) to Modrinth modpack";
}
