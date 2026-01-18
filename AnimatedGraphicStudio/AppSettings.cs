using System;
using System.IO;
using System.Xml.Serialization;

namespace AnimatedGraphicStudio
{
    
     //   Приложения с графичен интерфейс  / Сериализация / Многоезичност / Графика
    

    
    /// Модел за потребителски настройки.
    /// Съдържа минимален набор данни, които се пазят между стартиранията на приложението чрез XML сериализация.
    
    [Serializable]
    public class AppSettings
    {
        /// Култура на интерфейса (например "bg-BG" или "en-US").
        public string UiCulture { get; set; } = "bg-BG";

        /// Последно заредено изображение от диска.
        public string LastImagePath { get; set; } = string.Empty;

        /// Флаг дали анимацията да е активна.
        public bool IsAnimationEnabled { get; set; } = true;

        /// Скорост на анимация (милисекунди). По-ниско = по-бързо.
        public int AnimationIntervalMs { get; set; } = 33; // ~30 fps

        
        /// Сериализира текущите настройки в XML файл.
        
        public void Save(string path)
        {
            try
            {
                var dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
                var serializer = new XmlSerializer(typeof(AppSettings));
                serializer.Serialize(fs, this);
            }
            catch
            {
                // В учебен проект е ОК да не гърмиш приложението заради настройки.
                // Реално приложение би логвало грешката.
            }
        }

        
        /// Десериализира настройки от XML файл.
        /// Ако файлът липсва/е повреден – връща настройки по подразбиране.
        
        public static AppSettings Load(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return new AppSettings();

                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                var serializer = new XmlSerializer(typeof(AppSettings));

                var obj = serializer.Deserialize(fs) as AppSettings;
                return obj ?? new AppSettings();
            }
            catch
            {
                // Ако XML файлът е повреден или нечетим
                return new AppSettings();
            }
        }
    }
}
            