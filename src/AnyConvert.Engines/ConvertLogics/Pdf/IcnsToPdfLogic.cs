using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ICNS → PDF.</summary>
public sealed class IcnsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ICNS to PDF";
}
