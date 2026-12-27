using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → TAR.BZ2.</summary>
public sealed class VpkToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to TAR.BZ2";
}
