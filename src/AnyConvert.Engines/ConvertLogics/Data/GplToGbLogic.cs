using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → GenBank.</summary>
public sealed class GplToGbLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to GenBank";
}
