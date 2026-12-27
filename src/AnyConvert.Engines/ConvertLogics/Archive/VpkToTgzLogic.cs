using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → TAR.GZ.</summary>
public sealed class VpkToTgzLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to TAR.GZ";
}
