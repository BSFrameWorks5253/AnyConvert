using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → Minecraft pack.</summary>
public sealed class VpkToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to Minecraft pack";
}
