using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → Valve Texture (VTF).</summary>
public sealed class HdrToVtfLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to Valve Texture (VTF)";
}
