using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPT → PPSX.</summary>
public sealed class PptToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPT to PPSX";
}
