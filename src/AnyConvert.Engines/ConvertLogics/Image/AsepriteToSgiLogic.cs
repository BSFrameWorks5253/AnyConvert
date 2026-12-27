using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → SGI.</summary>
public sealed class AsepriteToSgiLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to SGI";
}
