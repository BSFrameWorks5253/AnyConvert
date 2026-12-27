using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → WMA.</summary>
public sealed class TtaToWmaLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to WMA";
}
