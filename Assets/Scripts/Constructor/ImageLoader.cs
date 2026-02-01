using System;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Constructor
{
    public class ImageLoader
    {
        private string LoadImagePath()
        {
            var gamebinPath = File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "gamebin.json"));
            var obj = JObject.Parse(gamebinPath);
            return obj["DatabaseImagesPath"]!.ToString();
        }
        
        public Sprite LoadImage(string databaseName)
        {
            var path = Path.Combine(this.LoadImagePath(), databaseName + "_schema.png");
            if (!File.Exists(path))
                return null;
            
            var array = File.ReadAllBytes(path);
            if (array.Length == 0)
                return null;
            
            var texture2D = new Texture2D(2, 2);
            texture2D.LoadImage(array);
            return Sprite.Create(
                texture2D,
                new Rect(0f, 0f, texture2D.width, texture2D.height),
                new Vector2(0.5f, 0.5f));
        }
    }
}