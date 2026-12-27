using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → TAR.XZ.</summary>
public sealed class VpkToTxzLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to TAR.XZ";
}
