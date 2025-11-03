using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fachada
{
    internal class CodecFactoryTV
    {
        public static string CrearCodec(string tipoCodec)
        {
            return $"CodecFactory: Creando codec tipo '{tipoCodec}'";
        }
        public static string Convertir(string arch, string codecDestino)
        {
            return $"CodecFactory: Convirtiendo '{arch}' a codec {codecDestino}";
        }
    }
}
