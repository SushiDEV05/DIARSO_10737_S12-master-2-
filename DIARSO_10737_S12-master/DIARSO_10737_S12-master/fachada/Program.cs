// See https://aka.ms/new-console-template for more information
using fachada;

Console.WriteLine("Hello, World!");
/*
string archConv = AudioMixerTV.Convertir("saassa");
Console.WriteLine(archConv);

archConv = VideoFileTV.ConvierteAVF("asassa", "2");
Console.WriteLine(archConv);
*/

string result = VideoConverter.ConvertVideo("audio.mp3", TipoVideo.AudioMixer);
Console.WriteLine(result);

result = VideoConverter.ConvertVideo("video.avi", TipoVideo.VideoFile);
Console.WriteLine(result);

result = VideoConverter.ConvertVideo("archivo.mp4", TipoVideo.BitrateReader);
Console.WriteLine(result);

result = VideoConverter.ConvertVideo("pelicula.mkv", TipoVideo.CodecFactory);
Console.WriteLine(result);
