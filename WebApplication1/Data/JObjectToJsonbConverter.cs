using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Newtonsoft.Json.Linq;



namespace SpreeXp.API.Data
{
    public class JObjectToJsonbConverter : ValueConverter<JObject, string>
    {
        public JObjectToJsonbConverter() : base(
            jobject => jobject == null ? null : jobject.ToString(),
            jsonString => string.IsNullOrEmpty(jsonString) ? null : JObject.Parse(jsonString))
        {
        }
    }
}


