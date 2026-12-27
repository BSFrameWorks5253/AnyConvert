using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → QOI.</summary>
public sealed class VtfToQoiLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to QOI";
}
