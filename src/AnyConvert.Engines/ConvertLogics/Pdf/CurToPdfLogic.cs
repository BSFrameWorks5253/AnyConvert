using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CUR → PDF.</summary>
public sealed class CurToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CUR to PDF";
}
