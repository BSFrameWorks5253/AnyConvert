using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → WBMP.</summary>
public sealed class CurToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to WBMP";
}
