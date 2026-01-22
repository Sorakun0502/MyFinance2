using Supabase;
using System.Threading.Tasks;

namespace MyFinance.Repositories
{
    public static class SupaBaseHelper
    {
        private static Supabase.Client _client;

        private const string SUPABASE_URL = "https://kwcqjsulounnrkzovcot.supabase.co";
        private const string SUPABASE_ANON_KEY = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Imt3Y3Fqc3Vsb3VubnJrem92Y290Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3Njc3OTY1MTQsImV4cCI6MjA4MzM3MjUxNH0.YnUsM58l6x0bGZULwJCP9dTqPEw7Wk9TYKS-UsBSldc";

        public static async Task<Supabase.Client> GetClient()
        {
            if (_client == null)
            {
                var options = new SupabaseOptions
                {
                    AutoRefreshToken = false,
                    AutoConnectRealtime = false
                };

                _client = new Supabase.Client(SUPABASE_URL, SUPABASE_ANON_KEY, options);
                await _client.InitializeAsync();
            }

            return _client;
        }
    }
}
