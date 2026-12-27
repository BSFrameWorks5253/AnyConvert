using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPT → PPTM.</summary>
public sealed class PptToPptmLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPT to PPTM";
}
