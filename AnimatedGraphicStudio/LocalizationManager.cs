using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using System.ComponentModel;

namespace AnimatedGraphicStudio
{

    
    /// Отговаря за смяната на езика по време на работа.
    /// Прилага ресурси към форма и контроли.
    
    public static class LocalizationManager
    {
        public static void SetCulture(string cultureName)
        {
            var ci = new CultureInfo(cultureName);

            Thread.CurrentThread.CurrentUICulture = ci;
            Thread.CurrentThread.CurrentCulture = ci;
        }

        public static void ApplyResourcesRecursively(Form form)
        {
            var res = new ComponentResourceManager(form.GetType());

            // Форма
            res.ApplyResources(form, "$this");

            // Контроли вложени
            ApplyToControlTree(res, form);

            // Меню/меню-елементи, не са control и трябва да са отделно
            if (form.MainMenuStrip != null)
            {
                res.ApplyResources(form.MainMenuStrip, form.MainMenuStrip.Name);
                foreach (ToolStripItem item in form.MainMenuStrip.Items)
                    ApplyToToolStripItem(res, item);
            }
        }

        private static void ApplyToControlTree(ComponentResourceManager res, Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                res.ApplyResources(c, c.Name);
                if (c.HasChildren)
                    ApplyToControlTree(res, c);
            }
        }

        private static void ApplyToToolStripItem(ComponentResourceManager res, ToolStripItem item)
        {
            res.ApplyResources(item, item.Name);

            if (item is ToolStripMenuItem menuItem)
            {
                foreach (ToolStripItem child in menuItem.DropDownItems)
                    ApplyToToolStripItem(res, child);
            }
        }
    }
}