using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → TOML.</summary>
public sealed class ScelToTomlLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to TOML";
}
