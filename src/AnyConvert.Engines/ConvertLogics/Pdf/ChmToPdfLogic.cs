using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CHM → PDF.</summary>
public sealed class ChmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CHM to PDF";
}
