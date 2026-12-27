using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Access database (Jet 4) → GPL (GIMP palette).</summary>
public sealed class MdbToGplLogic : ConversionPairLogicBase
{
    public override string From => "mdb";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Access database (Jet 4) to GPL (GIMP palette)";
}
