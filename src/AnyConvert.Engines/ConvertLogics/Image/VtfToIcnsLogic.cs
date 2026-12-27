using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → ICNS.</summary>
public sealed class VtfToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to ICNS";
}
