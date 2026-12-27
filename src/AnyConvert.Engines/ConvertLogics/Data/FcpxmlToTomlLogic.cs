using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → TOML.</summary>
public sealed class FcpxmlToTomlLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "toml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to TOML";
}
