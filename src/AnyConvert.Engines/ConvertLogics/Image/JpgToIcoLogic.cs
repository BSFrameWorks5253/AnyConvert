using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → ICO.</summary>
public sealed class JpgToIcoLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to ICO";
}
