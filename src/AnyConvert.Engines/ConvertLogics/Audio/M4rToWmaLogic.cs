using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → WMA.</summary>
public sealed class M4rToWmaLogic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to WMA";
}
