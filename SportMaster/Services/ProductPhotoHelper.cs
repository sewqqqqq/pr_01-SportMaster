using System.IO;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SportMaster.Services;

public static class ProductPhotoHelper
{
    public static ImageSource? LoadPhoto(byte[]? photoBytes)
    {
        if (photoBytes is null || photoBytes.Length == 0)
        {
            return null;
        }

        var fileName = Encoding.Unicode.GetString(photoBytes).TrimEnd('\0', ' ');
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Images", fileName),
            Path.Combine(AppContext.BaseDirectory, fileName)
        };

        foreach (var path in candidates)
        {
            if (!File.Exists(path))
            {
                var directory = Path.GetDirectoryName(path);
                var nameWithoutExtension = Path.GetFileNameWithoutExtension(path);

                if (directory is null || string.IsNullOrWhiteSpace(nameWithoutExtension))
                {
                    continue;
                }

                var extensions = new[] { ".jpg", ".jpeg", ".png", ".bmp" };
                var fallbackPath = extensions
                    .Select(ext => Path.Combine(directory, nameWithoutExtension + ext))
                    .FirstOrDefault(File.Exists);

                if (fallbackPath is null)
                {
                    continue;
                }

                return CreateBitmap(fallbackPath);
            }

            return CreateBitmap(path);
        }

        return null;
    }

    private static BitmapImage CreateBitmap(string path)
    {
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.UriSource = new Uri(path, UriKind.Absolute);
        image.EndInit();
        image.Freeze();
        return image;
    }
}
