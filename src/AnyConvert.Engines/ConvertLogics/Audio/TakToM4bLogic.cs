using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → M4B.</summary>
public sealed class TakToM4bLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to M4B";
}
