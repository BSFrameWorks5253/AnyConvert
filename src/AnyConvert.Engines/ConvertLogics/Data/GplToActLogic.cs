using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → ACT (Adobe Color Table).</summary>
public sealed class GplToActLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to ACT (Adobe Color Table)";
}
