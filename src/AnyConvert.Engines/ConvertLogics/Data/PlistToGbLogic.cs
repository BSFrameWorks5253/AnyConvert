using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → GenBank.</summary>
public sealed class PlistToGbLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to GenBank";
}
