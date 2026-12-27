using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for KRC → MicroDVD.</summary>
public sealed class KrcToSubLogic : ConversionPairLogicBase
{
    public override string From => "krc";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "KRC to MicroDVD";
}
