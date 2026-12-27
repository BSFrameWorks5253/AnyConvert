using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → DOTX.</summary>
public sealed class WpdToDotxLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to DOTX";
}
