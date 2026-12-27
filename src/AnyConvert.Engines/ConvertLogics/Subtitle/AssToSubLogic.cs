using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for ASS → MicroDVD.</summary>
public sealed class AssToSubLogic : ConversionPairLogicBase
{
    public override string From => "ass";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "ASS to MicroDVD";
}
