using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → TAR.</summary>
public sealed class VpkToTarLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to TAR";
}
