using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DocBook → PDF.</summary>
public sealed class DbkToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DocBook to PDF";
}
