using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SRT → MicroDVD.</summary>
public sealed class SrtToSubLogic : ConversionPairLogicBase
{
    public override string From => "srt";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SRT to MicroDVD";
}
