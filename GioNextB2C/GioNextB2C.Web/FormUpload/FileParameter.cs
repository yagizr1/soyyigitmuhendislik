namespace FormUpload
{
    internal class FileParameter
    {
        private byte[] data;
        private string dateiname;
        private string v;

        public FileParameter(byte[] data, string dateiname, string v)
        {
            this.data = data;
            this.dateiname = dateiname;
            this.v = v;
        }
    }
}
