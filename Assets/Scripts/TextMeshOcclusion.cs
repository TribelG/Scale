using UnityEngine;
[RequireComponent(typeof(TextMesh))]
public class TextMeshOcclusion : MonoBehaviour
{
    public Material depthMaterial;
    TextMesh text;
    Material instance;
    void Awake(){text=GetComponent<TextMesh>();if(!depthMaterial)return;instance=new Material(depthMaterial);GetComponent<Renderer>().sharedMaterial=instance;Font.textureRebuilt+=FontRebuilt;RefreshAtlas();}
    void FontRebuilt(Font font){if(text&&font==text.font)RefreshAtlas();}
    void RefreshAtlas(){if(instance&&text.font&&text.font.material)instance.mainTexture=text.font.material.mainTexture;}
    void OnDestroy(){Font.textureRebuilt-=FontRebuilt;if(instance)Destroy(instance);}
}
