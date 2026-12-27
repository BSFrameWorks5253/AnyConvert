using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → AAC.</summary>
public sealed class QtaToAacLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to AAC";
}
