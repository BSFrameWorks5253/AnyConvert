using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPT → POTM.</summary>
public sealed class PptToPotmLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPT to POTM";
}
