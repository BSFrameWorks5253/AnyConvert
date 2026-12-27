using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → Valve Texture (VTF).</summary>
public sealed class WebpToVtfLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to Valve Texture (VTF)";
}
