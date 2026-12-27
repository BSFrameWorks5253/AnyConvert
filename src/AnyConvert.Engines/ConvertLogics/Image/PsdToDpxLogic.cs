using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → DPX.</summary>
public sealed class PsdToDpxLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to DPX";
}
