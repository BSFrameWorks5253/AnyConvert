using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → PSD.</summary>
public sealed class DpxToPsdLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to PSD";
}
