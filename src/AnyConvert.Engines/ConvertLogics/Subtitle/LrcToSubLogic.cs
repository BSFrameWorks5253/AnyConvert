using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for LRC → MicroDVD.</summary>
public sealed class LrcToSubLogic : ConversionPairLogicBase
{
    public override string From => "lrc";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "LRC to MicroDVD";
}
