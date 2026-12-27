using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Cad;

/// <summary>Conversion logic script for G-code → DWG.</summary>
public sealed class GcodeToDwgLogic : ConversionPairLogicBase
{
    public override string From => "gcode";
    public override string To => "dwg";
    public override FormatCategory Category => FormatCategory.Cad;
    public override string DisplayName => "G-code to DWG";
}
