using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → WMA.</summary>
public sealed class SpxToWmaLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to WMA";
}
