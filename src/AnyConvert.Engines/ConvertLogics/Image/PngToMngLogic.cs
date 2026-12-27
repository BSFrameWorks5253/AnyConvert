using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → MNG.</summary>
public sealed class PngToMngLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to MNG";
}
