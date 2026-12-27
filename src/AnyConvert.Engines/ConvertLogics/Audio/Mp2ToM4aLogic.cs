using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → M4A.</summary>
public sealed class Mp2ToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to M4A";
}
