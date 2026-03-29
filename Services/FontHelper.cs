using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace TeleprompterApp.Services
{
    public static class FontHelper
    {

        /// <summary>
        /// Gets and returns a list of all available fonts. To be used for dynamically setting font to use in application.
        /// </summary>
        /// <returns></returns>
        public static string GetListOfFonts()
        {
            StringBuilder fontList = new StringBuilder();

            foreach (var f in Fonts.SystemFontFamilies)
            {
                fontList.Append($"{f}\n");
            }
            return fontList.ToString();
        }
    }
}
