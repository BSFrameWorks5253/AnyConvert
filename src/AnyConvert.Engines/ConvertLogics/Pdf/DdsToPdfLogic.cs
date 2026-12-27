using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DDS → PDF.</summary>
public sealed class DdsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DDS to PDF";
}
