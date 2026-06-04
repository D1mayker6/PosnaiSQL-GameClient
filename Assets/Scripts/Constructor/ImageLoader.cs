using UnityEngine;

public static class ImageLoader
{
    public static Sprite LoadImageFromBase64(string base64String)
    {
        if (string.IsNullOrEmpty(base64String) || base64String == "NULL")
            return null;

        try
        {
            byte[] imageData = System.Convert.FromBase64String(base64String);

            if (imageData.Length == 0)
            {
                Debug.LogWarning("Base64 данные пусты!");
                return null;
            }

            var texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture2D.LoadImage(imageData);

            return Sprite.Create(
                texture2D,
                new Rect(0f, 0f, texture2D.width, texture2D.height),
                new Vector2(0.5f, 0.5f));
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Ошибка при загрузке изображения из Base64: {ex.Message}");
            return null;
        }
    }
}