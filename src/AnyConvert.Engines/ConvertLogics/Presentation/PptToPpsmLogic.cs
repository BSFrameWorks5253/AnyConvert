using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPT → PPSM.</summary>
public sealed class PptToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPT to PPSM";
}
