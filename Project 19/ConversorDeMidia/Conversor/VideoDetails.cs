using System.Collections.Generic;

namespace TvPlayerVideoConverter.Conversor
{
    public class Stream
    {
        public int width { get; set; }
        public int height { get; set; }
        public string r_frame_rate { get; set; }
        public string duration { get; set; }
        public bool containsAudio { get; set; }
        public string bit_rate { get; set; }
        public List<Side_data_list> side_data_list { get; set; }

        private static double kbps_Limit = 1000;

        public string VerifyExistsAudio(bool audio)
        {
            if(audio)
            {
                return "Sim";
            }

            return "Não";
        }

        public string GetFormattedBitrate(string bitsPerSecond)
        {
            if (bitsPerSecond != null)
            {
                long parsedBits = long.Parse(bitsPerSecond);
                double mbps = parsedBits / 1000000.0;
                return $"{mbps:F2} Mbps";
            }

            return "Não definido";
        }
    }

    public class Format
    {
        public string filename { get; set; }
        public string size { get; set; }

        private static double KB_Limit = 1024;

        public string GetFormattedSize(string bytes)
        {
            long parsedBytesStringToLong = long.Parse(bytes);
            double value = parsedBytesStringToLong;

            double MB_Limit = KB_Limit * 1024;
            double GB_Limit = MB_Limit * 1024;
            double TB_Limit = GB_Limit * 1024;

            if (value < KB_Limit)
            {
                return value.ToString("F2") + " B";
            }

            if (value < MB_Limit)
            {
                value = ConvertToKB(parsedBytesStringToLong);
                return value.ToString("F2") + " KB";
            }

            if (value < GB_Limit)
            {
                value = ConvertToMB(parsedBytesStringToLong);
                return value.ToString("F2") + " MB";
            }

            if (value < TB_Limit)
            {
                value = ConvertToGB(parsedBytesStringToLong);
                return value.ToString("F2") + " GB";
            }

            return "";
        }

        private static double ConvertToKB(long bytes)
        {
            return bytes / KB_Limit;
        }

        private static double ConvertToMB(long bytes)
        {
            return ConvertToKB(bytes) / KB_Limit;
        }

        private static double ConvertToGB(long bytes)
        {
            return ConvertToMB(bytes) / KB_Limit;
        }
    }

    public class Side_data_list
    {
        public string side_data_type { get; set; }
        public int rotation { get; set; }
    }

    public class RootObject
    {
        public List<Stream> streams { get; set; }
        public Format format { get; set; }
    }
}
