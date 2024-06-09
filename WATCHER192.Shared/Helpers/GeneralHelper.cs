using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Shared.Helpers
{
    public static class GeneralHelper
    {
        /// <summary>
        /// Convert a string representing bytes to a float representing GB
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static float ConvertByteToGB(string bytes)
        {
            double valueInGBDouble = Math.Round(Convert.ToDouble(bytes) / Math.Pow(1024, 3), 2);
            float valueInGB = (float)valueInGBDouble;

            return valueInGB;
        }
    }
}
