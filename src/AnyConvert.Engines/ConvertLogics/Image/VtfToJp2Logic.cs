using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → JPEG 2000.</summary>
public sealed class VtfToJp2Logic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to JPEG 2000";
}
