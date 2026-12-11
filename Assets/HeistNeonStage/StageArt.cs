using UnityEngine;
using System.Collections.Generic;
public static class StageArt
{
    static readonly Dictionary<string,Sprite> cache=new Dictionary<string,Sprite>();
    public static Sprite Get(string key){
        if(cache.TryGetValue(key,out Sprite stored)&&stored)return stored;
        var file=Resources.Load<TextAsset>("HeistStageArt/"+key);
        if(!file){Debug.LogError("Heist artwork missing: "+key);return null;}
        var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
        if(!ImageConversion.LoadImage(texture,file.bytes,true)){Object.Destroy(texture);return null;}
        var image=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
        image.name=key;cache[key]=image;return image;
    }
}
