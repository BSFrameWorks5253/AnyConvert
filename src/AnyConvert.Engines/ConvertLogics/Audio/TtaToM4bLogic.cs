using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → M4B.</summary>
public sealed class TtaToM4bLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to M4B";
}
