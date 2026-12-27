using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → TAR.XZ.</summary>
public sealed class TzstToTxzLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to TAR.XZ";
}
