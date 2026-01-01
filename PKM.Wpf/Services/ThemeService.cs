using System;
using System.Windows;

namespace PKM.Wpf.Services
{
    public static class ThemeService
    {
        private static ResourceDictionary? currentTheme;

        public static void SetTheme(string themeName)
        {
            var app = Application.Current;
            if (app == null) return;

            var newTheme = new ResourceDictionary
            {
                Source = new Uri($"/Themes/{themeName}Theme.xaml", UriKind.Relative)
            };

            if (currentTheme != null)
                app.Resources.MergedDictionaries.Remove(currentTheme);

            app.Resources.MergedDictionaries.Add(newTheme);
            currentTheme = newTheme;
        }
    }
}
