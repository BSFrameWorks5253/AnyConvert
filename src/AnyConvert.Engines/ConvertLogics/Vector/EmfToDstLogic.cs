using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EMF → DST.</summary>
public sealed class EmfToDstLogic : ConversionPairLogicBase
{
    public override string From => "emf";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EMF to DST";
}
