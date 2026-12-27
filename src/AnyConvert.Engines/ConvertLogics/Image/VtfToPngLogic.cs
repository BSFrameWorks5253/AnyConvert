using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → PNG.</summary>
public sealed class VtfToPngLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to PNG";
}
