using CMS.Core.Interfaces.Features;
using Newtonsoft.Json;

namespace CMS.Web.Helper
{
    public class NewtonsoftService : INewtonsoft
    {
        public string SerializeObject(object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        public T DeserializeObject<T>(string json)
        {
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}
