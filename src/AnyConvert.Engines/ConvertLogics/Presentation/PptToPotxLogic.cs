using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPT → POTX.</summary>
public sealed class PptToPotxLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPT to POTX";
}
