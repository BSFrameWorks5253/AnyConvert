using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → PS.</summary>
public sealed class OdgToPsLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to PS";
}
