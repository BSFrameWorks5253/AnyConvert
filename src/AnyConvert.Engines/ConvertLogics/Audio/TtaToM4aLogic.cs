using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → M4A.</summary>
public sealed class TtaToM4aLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to M4A";
}
