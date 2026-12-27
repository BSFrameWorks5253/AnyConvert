using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for TOML → XML.</summary>
public sealed class TomlToXmlLogic : ConversionPairLogicBase
{
    public override string From => "toml";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "TOML to XML";
}
