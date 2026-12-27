using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → ICO.</summary>
public sealed class PsbToIcoLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to ICO";
}
