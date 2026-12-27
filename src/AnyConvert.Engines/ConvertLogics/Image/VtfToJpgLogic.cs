using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → JPG.</summary>
public sealed class VtfToJpgLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to JPG";
}
