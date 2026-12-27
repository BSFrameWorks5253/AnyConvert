using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → Minecraft pack.</summary>
public sealed class McaddonToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to Minecraft pack";
}
