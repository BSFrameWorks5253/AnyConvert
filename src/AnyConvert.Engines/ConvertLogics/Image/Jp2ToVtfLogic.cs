using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG 2000 → Valve Texture (VTF).</summary>
public sealed class Jp2ToVtfLogic : ConversionPairLogicBase
{
    public override string From => "jp2";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG 2000 to Valve Texture (VTF)";
}
