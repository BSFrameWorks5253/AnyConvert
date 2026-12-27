using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for MicroDVD → SRT.</summary>
public sealed class SubToSrtLogic : ConversionPairLogicBase
{
    public override string From => "sub";
    public override string To => "srt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "MicroDVD to SRT";
}
