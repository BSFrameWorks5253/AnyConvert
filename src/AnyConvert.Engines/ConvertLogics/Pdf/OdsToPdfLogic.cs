using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ODS → PDF.</summary>
public sealed class OdsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ods";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ODS to PDF";
}
