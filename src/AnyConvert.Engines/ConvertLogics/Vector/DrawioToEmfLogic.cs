using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → EMF.</summary>
public sealed class DrawioToEmfLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to EMF";
}
