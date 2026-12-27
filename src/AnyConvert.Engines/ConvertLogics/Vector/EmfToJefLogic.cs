using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EMF → JEF.</summary>
public sealed class EmfToJefLogic : ConversionPairLogicBase
{
    public override string From => "emf";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EMF to JEF";
}
