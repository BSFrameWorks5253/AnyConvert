using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → ICNS.</summary>
public sealed class CurToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to ICNS";
}
