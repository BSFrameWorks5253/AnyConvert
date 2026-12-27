using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → GPL (GIMP palette).</summary>
public sealed class FcpxmlToGplLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to GPL (GIMP palette)";
}
