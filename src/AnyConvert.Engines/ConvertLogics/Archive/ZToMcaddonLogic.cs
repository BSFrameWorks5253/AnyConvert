using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → Minecraft add-on.</summary>
public sealed class ZToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to Minecraft add-on";
}
