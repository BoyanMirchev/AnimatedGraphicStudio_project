using System;
using System.IO;

namespace AnimatedGraphicStudio
{
    //     Боян Ангелов Мирчев
    //         F113037

    
    /// Централизирани пътища за файлове на приложението.
    /// Избягва „магически“ низове, разхвърляни из кода.
    
    public static class AppPaths
    {
        public static string SettingsFile =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.xml");
    }
}