using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → WEBP.</summary>
public sealed class VtfToWebpLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to WEBP";
}
