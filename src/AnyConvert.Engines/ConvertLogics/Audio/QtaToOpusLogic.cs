using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → OPUS.</summary>
public sealed class QtaToOpusLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to OPUS";
}
