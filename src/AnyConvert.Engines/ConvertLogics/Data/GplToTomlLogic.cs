using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → TOML.</summary>
public sealed class GplToTomlLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to TOML";
}
