using System.Net;
using System.Security.Cryptography;
//NOT USED FOR NOW
/*
using Jose;
using JWT;
using Microsoft.Extensions.DependencyInjection;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
*/
namespace SpreeXp.API.Utiliy
{
    /*
    public static class JwtManager
    {
        private static WebSession GetWebSession(string authenticationToken)
        {
            var tokenPart = authenticationToken.Split(' ');

            if (tokenPart.Length == 2
                && tokenPart[0] == "Bearer"
                && !string.IsNullOrEmpty(tokenPart[1]))
            {
                return DecodeSessionToken(tokenPart[1]);
            }
            else
            {
                return null;
            }
        }
        private static Jwk SecretKey =>
            new Jwk(
                crv: "P-256",
                x: ConfigHelper.GetAppSettings("JwtES256Key:x"),
                y: ConfigHelper.GetAppSettings("JwtES256Key:y"),
                d: ConfigHelper.GetAppSettings("JwtES256Key:d")
            );
        private static string Hs256SecretKey
        {
            get { return ConfigHelper.GetAppSettings("JwtSessionTokenSecretKey"); }
        }

        public static string EncodeString(string encodeString)
        {
            var encodeObject = new Dictionary<string, object>()
            {
                {"payload", encodeString}

            };
            return Jose.JWT.Encode(encodeObject, SecretKey, JwsAlgorithm.ES256);
        }

        public static Dictionary<string, object> DecodeString(string encodedString, bool backwardCompatible = false)
        {
            Dictionary<string, object> decodedString = null;
            var jsonPayload = String.Empty;
            try
            {
                jsonPayload = Jose.JWT.Decode(encodedString, SecretKey, JwsAlgorithm.ES256);
            }
            catch (JoseException)
            {
                if (backwardCompatible)
                    jsonPayload = JsonWebToken.Decode(encodedString, Hs256SecretKey, false);
            }
            catch (Exception)
            {
                // invalid jwttoken provided, hence returning null
                decodedString = null;
            }
            if (!string.IsNullOrEmpty(jsonPayload))
            {
                decodedString = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonPayload);
            }
            return decodedString;
        }

        public static WebSession DecodeSessionToken(string jwtToken)
        {
            WebSession session = null;

            try
            {
                var jsonPayload = Jose.JWT.Decode(jwtToken, SecretKey, JwsAlgorithm.ES256);

                if (!string.IsNullOrEmpty(jsonPayload))
                {
                    session = JsonConvert.DeserializeObject<WebSession>(jsonPayload);
                }
            }
            catch (Exception)
            {
                // invalid jwttoken provided, hence unaunthicating the request 
                session = null;
            }

            return session;
        }

    }

    public class WebSession
    {
        public int PersonId { get; set; }
        public DateTime ExpriyTime { get; set; }
    }
    */
}
