using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fachada {
    internal class VideoConverter {
        public static string ConvertVideo(string arch, TipoVideo tipo) {
            if (tipo == TipoVideo.AudioMixer)
                return AudioMixerTV.Convertir(arch);
            else if (tipo == TipoVideo.VideoFile)
                return VideoFileTV.ConvierteAVF(arch, "2.0");
            else if (tipo == TipoVideo.BitrateReader)
                return BitrateReaderTV.ConvertirBitrate(arch, 320);
            else if (tipo == TipoVideo.CodecFactory)
                return CodecFactoryTV.Convertir(arch, "H.264");
            return "";
        }
    }
}
