using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → PSD.</summary>
public sealed class QoiToPsdLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to PSD";
}
