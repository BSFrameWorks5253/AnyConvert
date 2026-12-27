using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → GenBank.</summary>
public sealed class FcpxmlToGbLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to GenBank";
}
