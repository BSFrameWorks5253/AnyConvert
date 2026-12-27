using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → Minecraft add-on.</summary>
public sealed class ArjToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to Minecraft add-on";
}
