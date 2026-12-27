using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → PSB.</summary>
public sealed class PngToPsbLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to PSB";
}
