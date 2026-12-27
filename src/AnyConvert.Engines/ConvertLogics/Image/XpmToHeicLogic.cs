using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → HEIC.</summary>
public sealed class XpmToHeicLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to HEIC";
}
