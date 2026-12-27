using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → DDS.</summary>
public sealed class WbmpToDdsLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to DDS";
}
