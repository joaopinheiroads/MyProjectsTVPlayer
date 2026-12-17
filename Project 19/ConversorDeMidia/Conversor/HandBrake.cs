using System.Diagnostics;
using System.Threading.Tasks;

namespace TvPlayerVideoConverter.Conversor
{
    public class Handbrake : IConverterInterface
    {
        public Process ConvertVideo(string arguments)
        {
            var process = new Process();
            ConfigureProcess(process, arguments);

            return process;
        }

        public Process ConfigureProcess(Process process, string arguments)
        {
            process.StartInfo.FileName = "handbrake.exe";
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
