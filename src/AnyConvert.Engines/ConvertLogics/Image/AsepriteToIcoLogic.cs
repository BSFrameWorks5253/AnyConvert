using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → ICO.</summary>
public sealed class AsepriteToIcoLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to ICO";
}
