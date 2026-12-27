using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EPS → EMF.</summary>
public sealed class EpsToEmfLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EPS to EMF";
}
