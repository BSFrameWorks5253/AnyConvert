using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → ICO.</summary>
public sealed class SgiToIcoLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to ICO";
}
