using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → HEIC.</summary>
public sealed class WbmpToHeicLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to HEIC";
}
