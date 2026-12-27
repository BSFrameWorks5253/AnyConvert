using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for FBX → glTF.</summary>
public sealed class FbxToGltfLogic : ConversionPairLogicBase
{
    public override string From => "fbx";
    public override string To => "gltf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "FBX to glTF";
}
