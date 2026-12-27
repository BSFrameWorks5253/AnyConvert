using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Cad;

/// <summary>Conversion logic script for G-code → DXF.</summary>
public sealed class GcodeToDxfLogic : ConversionPairLogicBase
{
    public override string From => "gcode";
    public override string To => "dxf";
    public override FormatCategory Category => FormatCategory.Cad;
    public override string DisplayName => "G-code to DXF";
}
