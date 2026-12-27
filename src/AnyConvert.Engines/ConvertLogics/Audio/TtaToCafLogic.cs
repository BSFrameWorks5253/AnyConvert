using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → CAF.</summary>
public sealed class TtaToCafLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to CAF";
}
