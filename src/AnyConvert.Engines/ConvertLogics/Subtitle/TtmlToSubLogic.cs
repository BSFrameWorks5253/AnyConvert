using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for TTML → MicroDVD.</summary>
public sealed class TtmlToSubLogic : ConversionPairLogicBase
{
    public override string From => "ttml";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "TTML to MicroDVD";
}
