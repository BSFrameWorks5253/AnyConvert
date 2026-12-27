using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → Garry's Mod addon (GMA).</summary>
public sealed class VpkToGmaLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to Garry's Mod addon (GMA)";
}
