using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → DOTM.</summary>
public sealed class WpdToDotmLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to DOTM";
}
