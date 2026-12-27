using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4A → WMA.</summary>
public sealed class M4aToWmaLogic : ConversionPairLogicBase
{
    public override string From => "m4a";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4A to WMA";
}
