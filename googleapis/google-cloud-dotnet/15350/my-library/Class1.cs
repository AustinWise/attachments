using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System;

namespace my_library
{
    public static class JsonStuff
    {
        public static async Task<int> AddJsonIntArray(string json)
        {
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
            int ret = 0;
            await foreach (int i in JsonSerializer.DeserializeAsyncEnumerable<int>(stream))
            {
                ret += i;
            }
            return ret;
        }

        public static IAsyncEnumerable<int> GetIntsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
