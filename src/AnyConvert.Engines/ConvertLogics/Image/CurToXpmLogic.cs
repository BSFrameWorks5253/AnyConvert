using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → XPM.</summary>
public sealed class CurToXpmLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to XPM";
}
