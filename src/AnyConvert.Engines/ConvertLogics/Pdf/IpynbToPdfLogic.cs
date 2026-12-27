using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Jupyter → PDF.</summary>
public sealed class IpynbToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ipynb";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Jupyter to PDF";
}
