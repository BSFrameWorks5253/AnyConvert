using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → 7Z.</summary>
public sealed class VpkToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to 7Z";
}
