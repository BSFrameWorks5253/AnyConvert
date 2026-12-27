using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EMF → ODG.</summary>
public sealed class EmfToOdgLogic : ConversionPairLogicBase
{
    public override string From => "emf";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EMF to ODG";
}
