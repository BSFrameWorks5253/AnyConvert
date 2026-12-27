using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → MKA.</summary>
public sealed class TtaToMkaLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to MKA";
}
