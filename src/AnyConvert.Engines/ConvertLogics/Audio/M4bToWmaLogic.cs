using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4B → WMA.</summary>
public sealed class M4bToWmaLogic : ConversionPairLogicBase
{
    public override string From => "m4b";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4B to WMA";
}
