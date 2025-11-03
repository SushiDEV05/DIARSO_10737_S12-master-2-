using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fachada
{
    internal class BitrateReaderTV
    {
        public static string Leer(string arch)
        {
            return $"BitrateReader: Leyendo bitrate de '{arch}'";
        }
        public static string ConvertirBitrate(string arch, int bitrate)
        {
            return $"BitrateReader: Convirtiendo '{arch}' a {bitrate}kbps";
        }
    }
}
