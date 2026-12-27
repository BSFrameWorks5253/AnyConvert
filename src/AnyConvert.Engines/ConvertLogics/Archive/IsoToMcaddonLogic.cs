using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → Minecraft add-on.</summary>
public sealed class IsoToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to Minecraft add-on";
}
