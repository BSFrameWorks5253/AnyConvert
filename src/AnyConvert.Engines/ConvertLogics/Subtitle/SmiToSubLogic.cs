using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SAMI → MicroDVD.</summary>
public sealed class SmiToSubLogic : ConversionPairLogicBase
{
    public override string From => "smi";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SAMI to MicroDVD";
}
