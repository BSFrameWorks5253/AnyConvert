using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → Minecraft world.</summary>
public sealed class VpkToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to Minecraft world";
}
