namespace CMS.Core.Interfaces.Features
{
    public interface INewtonsoft
    {
        string SerializeObject(object obj);
        T DeserializeObject<T>(string json);
    }
}
