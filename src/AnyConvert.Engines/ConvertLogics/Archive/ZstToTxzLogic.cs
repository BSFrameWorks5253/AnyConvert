using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → TAR.XZ.</summary>
public sealed class ZstToTxzLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to TAR.XZ";
}
