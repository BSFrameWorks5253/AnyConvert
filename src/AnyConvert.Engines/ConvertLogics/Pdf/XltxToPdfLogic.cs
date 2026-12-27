using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XLTX → PDF.</summary>
public sealed class XltxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xltx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XLTX to PDF";
}
