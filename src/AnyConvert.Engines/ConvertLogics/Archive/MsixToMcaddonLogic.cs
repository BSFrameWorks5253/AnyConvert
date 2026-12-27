using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSIX / AppX (Windows app package) → Minecraft add-on.</summary>
public sealed class MsixToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "msix";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSIX / AppX (Windows app package) to Minecraft add-on";
}
