using System.Text.Json;
using System.Text;

namespace Application.Helpers;

public static class SerializationHelper
{
    public static string ObjectToBase64(object obj)
    {
        // Paso 1: Serializar el objeto a JSON
        string jsonString = JsonSerializer.Serialize(obj);

        // Paso 2: Convertir el JSON a un array de bytes
        byte[] byteArray = Encoding.UTF8.GetBytes(jsonString);

        // Paso 3: Codificar el array de bytes a Base64
        return Convert.ToBase64String(byteArray);
    }
}
