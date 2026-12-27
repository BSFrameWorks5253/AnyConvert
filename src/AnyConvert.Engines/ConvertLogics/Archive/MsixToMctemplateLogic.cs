using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSIX / AppX (Windows app package) → Minecraft world template.</summary>
public sealed class MsixToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "msix";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSIX / AppX (Windows app package) to Minecraft world template";
}
