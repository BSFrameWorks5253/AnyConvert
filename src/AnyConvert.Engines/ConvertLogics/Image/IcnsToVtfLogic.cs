using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → Valve Texture (VTF).</summary>
public sealed class IcnsToVtfLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to Valve Texture (VTF)";
}
