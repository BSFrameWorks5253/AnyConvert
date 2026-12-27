using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSIX / AppX (Windows app package) → Minecraft pack.</summary>
public sealed class MsixToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "msix";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSIX / AppX (Windows app package) to Minecraft pack";
}
