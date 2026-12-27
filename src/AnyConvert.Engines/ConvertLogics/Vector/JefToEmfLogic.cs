using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for JEF → EMF.</summary>
public sealed class JefToEmfLogic : ConversionPairLogicBase
{
    public override string From => "jef";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "JEF to EMF";
}
