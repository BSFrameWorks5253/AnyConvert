using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → Minecraft add-on.</summary>
public sealed class SevenzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to Minecraft add-on";
}
