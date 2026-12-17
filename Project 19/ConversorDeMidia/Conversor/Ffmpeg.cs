using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace TvPlayerVideoConverter.Conversor
{
    public class Ffmpeg : IConverterInterface
    {
        private readonly Ffprobe ffprobe;

        public Ffmpeg(Ffprobe _ffprobe) {
            ffprobe = _ffprobe;
        } 

        public RootObject GetDetailsVideo(FileInfo fileInfo)
        {
            string response = ffprobe.ArgumentForGetDetails(fileInfo);

            JsonNode jsonNode = JsonNode.Parse(response);

            if (jsonNode["format"] is JsonObject formatObject)
            {
                formatObject.Remove("tags");
            }

            string cleanedResponse = jsonNode.ToJsonString();

            RootObject rootObject = JsonSerializer.Deserialize<RootObject>(cleanedResponse);

            if (rootObject.streams[0].width == 0 && rootObject.streams.ElementAtOrDefault(1) != null)
            {
                rootObject.streams[0].width = rootObject.streams[1].width;
            }

            if (rootObject.streams[0].height == 0 && rootObject.streams.ElementAtOrDefault(1) != null)
            {
                rootObject.streams[0].height = rootObject.streams[1].height;
            }

            if (rootObject.streams[0].bit_rate == "0" && rootObject.streams.ElementAtOrDefault(1) != null && !string.IsNullOrEmpty(rootObject.streams[1].bit_rate) && int.Parse(rootObject.streams[1].bit_rate) > int.Parse(rootObject.streams[0].bit_rate))
            {
                rootObject.streams[0].bit_rate = rootObject.streams[1].bit_rate;
            }

            if (rootObject.streams[0].r_frame_rate == "0/0" && rootObject.streams.ElementAtOrDefault(1) != null && !string.IsNullOrEmpty(rootObject.streams[1].r_frame_rate))
            {
                rootObject.streams[0].r_frame_rate = rootObject.streams[1].r_frame_rate;
            }

            if (rootObject.streams[0].duration == "0" && rootObject.streams.ElementAtOrDefault(1) != null && !string.IsNullOrEmpty(rootObject.streams[1].duration) && rootObject.streams[1].duration != "0")
            {
                rootObject.streams[0].duration = rootObject.streams[1].duration;
            }

            if (string.IsNullOrEmpty(rootObject.streams[0].containsAudio.ToString()) && rootObject.streams.ElementAtOrDefault(1) != null && !string.IsNullOrEmpty(rootObject.streams[1].containsAudio.ToString()))
            {
                rootObject.streams[0].containsAudio = rootObject.streams[1].containsAudio;
            }

            rootObject.streams[0].containsAudio = response.Contains("audio");

            return rootObject;
        }

        public Process ConvertVideo(string arguments)
        {
            var process = new Process();
            ConfigureProcess(process, arguments);
            
            return process;
        }

        public Process ConfigureProcess(Process process, string arguments)
        {
            process.StartInfo.FileName = "ffmpeg.exe";
            process.StartInfo.Arguments = arguments;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            return process;
        }

        public Process StartProcess(Process process)
        {
            process.Start();
            return process;
        }

        public async Task WaitConvert(Process process)
        {
            process.WaitForExit();
        }
    }
}
