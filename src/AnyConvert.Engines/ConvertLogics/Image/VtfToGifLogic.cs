using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → GIF.</summary>
public sealed class VtfToGifLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to GIF";
}
