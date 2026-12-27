using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → M4A.</summary>
public sealed class TakToM4aLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to M4A";
}
