using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → Valve Texture (VTF).</summary>
public sealed class AvifToVtfLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to Valve Texture (VTF)";
}
