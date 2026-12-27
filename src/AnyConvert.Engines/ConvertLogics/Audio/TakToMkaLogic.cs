using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → MKA.</summary>
public sealed class TakToMkaLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to MKA";
}
