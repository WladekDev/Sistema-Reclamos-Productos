using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BLL
{
    public static class IdiomaManager
    {
        public static void CambiarIdioma(string cultura)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultura);
            Thread.CurrentThread.CurrentCulture = new CultureInfo(cultura);
        }

        public static ResourceManager recursos = CrearResourceManager();

        private static ResourceManager CrearResourceManager()
        {
            const string expectedBaseName = "WindowsFormsApp1.Properties.Resources";

            var entry = Assembly.GetEntryAssembly();
            if (entry != null)
            {
                if (entry.GetManifestResourceNames().Any(n => n.Equals(expectedBaseName + ".resources", StringComparison.OrdinalIgnoreCase)))
                    return new ResourceManager(expectedBaseName, entry);
            }

            const string possibleNameInBll = "UI.Properties.Resources";
            var current = typeof(IdiomaManager).Assembly;
            if (current.GetManifestResourceNames().Any(n => n.Equals(possibleNameInBll + ".resources", StringComparison.OrdinalIgnoreCase)))
                return new ResourceManager(possibleNameInBll, current);

            return new ResourceManager(expectedBaseName, entry ?? current);
        }

    }
}
