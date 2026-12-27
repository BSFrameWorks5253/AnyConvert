using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → AAC.</summary>
public sealed class TtaToAacLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to AAC";
}
