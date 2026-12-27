using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Garry's Mod addon (GMA) → Minecraft pack.</summary>
public sealed class GmaToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "gma";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Garry's Mod addon (GMA) to Minecraft pack";
}
