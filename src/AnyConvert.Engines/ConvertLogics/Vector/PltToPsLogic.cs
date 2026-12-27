using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → PS.</summary>
public sealed class PltToPsLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to PS";
}
