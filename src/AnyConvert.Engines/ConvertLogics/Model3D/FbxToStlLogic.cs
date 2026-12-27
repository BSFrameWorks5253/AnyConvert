using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for FBX → STL.</summary>
public sealed class FbxToStlLogic : ConversionPairLogicBase
{
    public override string From => "fbx";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "FBX to STL";
}
