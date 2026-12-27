using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → PNG.</summary>
public sealed class AsepriteToPngLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to PNG";
}
