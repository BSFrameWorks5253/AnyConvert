using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → BZ2.</summary>
public sealed class VpkToBz2Logic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to BZ2";
}
