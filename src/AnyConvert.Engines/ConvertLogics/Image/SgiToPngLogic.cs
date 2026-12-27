using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → PNG.</summary>
public sealed class SgiToPngLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to PNG";
}
