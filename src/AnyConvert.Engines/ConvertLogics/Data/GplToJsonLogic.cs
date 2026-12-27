using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → JSON.</summary>
public sealed class GplToJsonLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to JSON";
}
