using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → Minecraft world template.</summary>
public sealed class VpkToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to Minecraft world template";
}
