using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → Valve Texture (VTF).</summary>
public sealed class JpgToVtfLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to Valve Texture (VTF)";
}
