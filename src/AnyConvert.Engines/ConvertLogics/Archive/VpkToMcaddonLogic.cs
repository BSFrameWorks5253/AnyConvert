using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → Minecraft add-on.</summary>
public sealed class VpkToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to Minecraft add-on";
}
