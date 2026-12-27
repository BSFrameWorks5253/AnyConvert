using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → CAF.</summary>
public sealed class QtaToCafLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to CAF";
}
