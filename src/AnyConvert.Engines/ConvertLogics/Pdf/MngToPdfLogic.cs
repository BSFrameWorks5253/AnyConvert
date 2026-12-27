using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for MNG → PDF.</summary>
public sealed class MngToPdfLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "MNG to PDF";
}
