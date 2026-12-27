using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for QOI → PDF.</summary>
public sealed class QoiToPdfLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "QOI to PDF";
}
