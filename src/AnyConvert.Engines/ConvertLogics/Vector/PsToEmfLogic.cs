using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PS → EMF.</summary>
public sealed class PsToEmfLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PS to EMF";
}
