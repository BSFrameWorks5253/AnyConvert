using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → Valve Texture (VTF).</summary>
public sealed class OraToVtfLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to Valve Texture (VTF)";
}
