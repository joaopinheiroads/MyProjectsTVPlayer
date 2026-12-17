using System.Diagnostics;

namespace TvPlayerVideoConverter.Conversor
{
    internal interface IConverterInterface
    {
        Process ConvertVideo(string arguments);
        Process ConfigureProcess(Process process, string arguments);
        Process StartProcess(Process process);
    }
}
