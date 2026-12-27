using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → PCX.</summary>
public sealed class DpxToPcxLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to PCX";
}
