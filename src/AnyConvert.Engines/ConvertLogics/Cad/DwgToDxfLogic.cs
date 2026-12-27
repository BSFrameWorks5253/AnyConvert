using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Cad;

/// <summary>Conversion logic script for DWG → DXF.</summary>
public sealed class DwgToDxfLogic : ConversionPairLogicBase
{
    public override string From => "dwg";
    public override string To => "dxf";
    public override FormatCategory Category => FormatCategory.Cad;
    public override string DisplayName => "DWG to DXF";
}
