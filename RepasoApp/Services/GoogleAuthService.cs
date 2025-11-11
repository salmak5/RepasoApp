using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Duende.IdentityModel.Jwk;
using Duende.IdentityModel.OidcClient;
using RepasoApp.Data;
using RepasoApp.Utils;

namespace RepasoApp.Services;

public class GoogleAuthService
{
    public async Task<Usuario> LoginAsync(Usuario user)
    {
        //var database = new AppDbContext();
        //database.Database.EnsureCreated();
        //database.Dispose();

        using (var ddbb = new AppDbContext())
            ddbb.Database.EnsureCreated();

        var cliente = await CreateClient();

        if (!string.IsNullOrEmpty(user.RefreshToken))
        {
            var refreshResult = await cliente.RefreshTokenAsync(user.RefreshToken);
            if (!refreshResult.IsError)
            {
                Console.WriteLine("Sesion restaurada");
                //Hay que actualizar el token de refresco
                
                return user;
            }
            Console.WriteLine("No se pudo comprobar el token, se pedirá login nuevamente");
            
        }

        var result = await cliente.LoginAsync();
        if (result.IsError)
        {
            Console.WriteLine("ERROR AL REGISTRAR USUARIO");
        }



        {
            var googlesub = result.User.FindFirst("sub")?.Value;
            var email = result.User.FindFirst("email")?.Value;
            var imagen = result.User.FindFirst("image")?.Value;
            var nombre = result.User.FindFirst("nombre")?.Value;
            Console.WriteLine(googlesub + "" + email + "" + imagen + "" + nombre);
            var db = new AppDbContext();
            var usuario = db.Usuarios.FirstOrDefault(u => u.GoogleSub == googlesub);
            if (usuario == null)
            {
                usuario = new Usuario()
                {
                    GoogleSub = googlesub,
                    Email = email,
                    Nombre = nombre,
                    ImageUrl = imagen,
                    RefreshToken = result.RefreshToken
                };
                db.Usuarios.Add(usuario);
                await db.SaveChangesAsync();

                Console.WriteLine("USUARIO REGISTRADO CON ÉXITO");
            }
            else
            {
                Console.WriteLine("EL USUARIO YA EXISTE");
            }

            db.Dispose();
            return usuario;

        }
    }



public async Task<OidcClient> CreateClient()
    {
        using var http = new HttpClient();
        var keySet = await http.GetStringAsync("https://www.googleapis.com/oauth2/v3/certs");
        var jwks = new JsonWebKeySet(keySet);

        var options = new OidcClientOptions
        {
            Authority = "https://accounts.google.com",
            ClientId = "40215187865-l7vr0lqlbakuc47vfo1j05sjve9qqe45.apps.googleusercontent.com",
            ClientSecret = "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",
            Scope = "openid profile email",
            RedirectUri = "http://127.0.0.1:7890/",
            Browser = new SystemBrowser(7890),
            ProviderInformation = new ProviderInformation
            {
                AuthorizeEndpoint = "https://accounts.google.com/o/oauth2/v2/auth",
                TokenEndpoint = "https://oauth2.googleapis.com/token",
                UserInfoEndpoint = "https://openidconnect.googleapis.com/v1/userinfo",
                IssuerName = "https://accounts.google.com",
                KeySet = jwks
            }
        };

        return new OidcClient(options);
    }
}