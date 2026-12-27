using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → GPL (GIMP palette).</summary>
public sealed class PlistToGplLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to GPL (GIMP palette)";
}
