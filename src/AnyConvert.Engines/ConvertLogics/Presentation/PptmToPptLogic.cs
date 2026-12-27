using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTM → PPT.</summary>
public sealed class PptmToPptLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTM to PPT";
}
