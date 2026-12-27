using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XPM → PDF.</summary>
public sealed class XpmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XPM to PDF";
}
