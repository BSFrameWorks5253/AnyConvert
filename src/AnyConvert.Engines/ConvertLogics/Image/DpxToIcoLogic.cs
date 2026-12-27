using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → ICO.</summary>
public sealed class DpxToIcoLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to ICO";
}
