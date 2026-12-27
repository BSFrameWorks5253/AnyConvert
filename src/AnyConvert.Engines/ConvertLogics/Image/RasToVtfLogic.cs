using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → Valve Texture (VTF).</summary>
public sealed class RasToVtfLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to Valve Texture (VTF)";
}
