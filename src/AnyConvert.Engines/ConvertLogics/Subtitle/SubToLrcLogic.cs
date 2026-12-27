using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for MicroDVD → LRC.</summary>
public sealed class SubToLrcLogic : ConversionPairLogicBase
{
    public override string From => "sub";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "MicroDVD to LRC";
}
