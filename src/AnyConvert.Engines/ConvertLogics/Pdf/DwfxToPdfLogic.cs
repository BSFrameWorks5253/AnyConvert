using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DWFx → PDF.</summary>
public sealed class DwfxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DWFx to PDF";
}
