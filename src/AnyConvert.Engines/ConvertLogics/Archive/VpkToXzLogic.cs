using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → XZ.</summary>
public sealed class VpkToXzLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to XZ";
}
