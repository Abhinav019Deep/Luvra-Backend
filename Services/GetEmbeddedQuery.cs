using System.Reflection;

namespace Luvra.Services
{
    public class GetEmbeddedQuery
    {
        private const string ResourcePath = "Luvra.Queries.";
        public static string GetSql(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var filepath = ResourcePath + resourceName;
            using (Stream stream = assembly.GetManifestResourceStream(filepath))
            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
