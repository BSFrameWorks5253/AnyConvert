using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSIX / AppX (Windows app package) → Garry's Mod addon (GMA).</summary>
public sealed class MsixToGmaLogic : ConversionPairLogicBase
{
    public override string From => "msix";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSIX / AppX (Windows app package) to Garry's Mod addon (GMA)";
}
