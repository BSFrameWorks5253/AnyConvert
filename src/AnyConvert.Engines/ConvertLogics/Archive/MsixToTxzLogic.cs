using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSIX / AppX (Windows app package) → TAR.XZ.</summary>
public sealed class MsixToTxzLogic : ConversionPairLogicBase
{
    public override string From => "msix";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSIX / AppX (Windows app package) to TAR.XZ";
}
