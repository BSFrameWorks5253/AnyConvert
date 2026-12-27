using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → HEIC.</summary>
public sealed class QoiToHeicLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to HEIC";
}
