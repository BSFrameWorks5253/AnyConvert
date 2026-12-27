using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → Valve Texture (VTF).</summary>
public sealed class TiffToVtfLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to Valve Texture (VTF)";
}
