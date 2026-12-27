using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → JEF.</summary>
public sealed class DrawioToJefLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to JEF";
}
