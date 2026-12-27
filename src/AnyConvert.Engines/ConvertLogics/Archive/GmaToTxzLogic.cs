using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Garry's Mod addon (GMA) → TAR.XZ.</summary>
public sealed class GmaToTxzLogic : ConversionPairLogicBase
{
    public override string From => "gma";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Garry's Mod addon (GMA) to TAR.XZ";
}
