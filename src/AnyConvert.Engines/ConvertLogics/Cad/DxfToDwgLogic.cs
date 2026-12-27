using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Cad;

/// <summary>Conversion logic script for DXF → DWG.</summary>
public sealed class DxfToDwgLogic : ConversionPairLogicBase
{
    public override string From => "dxf";
    public override string To => "dwg";
    public override FormatCategory Category => FormatCategory.Cad;
    public override string DisplayName => "DXF to DWG";
}
