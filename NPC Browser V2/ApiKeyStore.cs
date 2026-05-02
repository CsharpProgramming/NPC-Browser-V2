namespace NPC_Browser_V2
{
    public static class ApiKeyStore
    {
        private static readonly string _path =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                         "NPC_Browser", "settings.txt");

        public static string Key { get; set; } = "";

        public static void Load()
        {
            try
            {
                if (File.Exists(_path))
                    Key = File.ReadAllText(_path).Trim();
            }
            catch { }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
                File.WriteAllText(_path, Key);
            }
            catch { }
        }
    }
}