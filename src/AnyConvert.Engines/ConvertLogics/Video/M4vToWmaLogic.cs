using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → WMA.</summary>
public sealed class M4vToWmaLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to WMA";
}
