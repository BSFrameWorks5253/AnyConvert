using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → Valve Texture (VTF).</summary>
public sealed class AsepriteToVtfLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to Valve Texture (VTF)";
}
