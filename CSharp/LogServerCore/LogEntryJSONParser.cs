using JSON;

namespace LogServer
{
    public class LogEntryIdentifierJsonParser : IJsonParser<long>
    {
        private static readonly LogEntryIdentifierJsonParser _Instance = new LogEntryIdentifierJsonParser();
        public static LogEntryIdentifierJsonParser Instance { get { return _Instance; } }
        public long Deserialize(string jsonString)
        {
            if (jsonString == null || jsonString.Length < 1) return 0;
            return long.Parse(jsonString);
        }

        public string Serialize(long item, bool prettify = false)
        {
            return item.ToString();
        }
    }
}
