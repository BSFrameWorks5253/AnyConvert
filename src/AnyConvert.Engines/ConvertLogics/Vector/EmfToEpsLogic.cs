using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EMF → EPS.</summary>
public sealed class EmfToEpsLogic : ConversionPairLogicBase
{
    public override string From => "emf";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EMF to EPS";
}
