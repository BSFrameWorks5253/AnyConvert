using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → Valve Texture (VTF).</summary>
public sealed class CalToVtfLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to Valve Texture (VTF)";
}
