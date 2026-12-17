using System.Diagnostics;
using System.IO;

namespace TvPlayerVideoConverter.Conversor
{
    public class Ffprobe : IConverterInterface
    {
        public string ArgumentForGetDetails(FileInfo fileInfo)
        {
            var arguments = string.Format(@"-v quiet -print_format json -show_format -show_streams -show_frames -read_intervals %+#1 ""{0}"" ", fileInfo.FullName);
            return ExecuteFFProbe(arguments);
        }

        public string ExecuteFFProbe(string arguments)
        {
            using (var process = new Process())
            {
                ConfigureProcess(process, arguments);
                StartProcess(process);

                string processOutPut = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                return processOutPut;
            }
        }

        public Process ConfigureProcess(Process process, string arguments)
        {
            process.StartInfo.FileName = "ffprobe.exe";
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

        #region not-implements
        public Process ConvertVideo(string arguments)
        {
            throw new System.NotImplementedException();
        }
        #endregion
    }
}
