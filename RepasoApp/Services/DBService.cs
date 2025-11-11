using System.Threading.Tasks;
using Avalonia.Collections;
using Microsoft.EntityFrameworkCore;
using RepasoApp.Data;

namespace RepasoApp.Services;

public class DBService
{
    //Metodo asíncrono que retorna o devuelve una lista de usuarios
    //Retorna un Task por que las operaciones dentro del método
    //se ejecuta de forma asíncronica
    public async Task<AvaloniaList<Usuario>> ObtenerUsuarios()
    {
        //Crea la instancia del contexto de la base  de datos y asegura su correcta liberacion de forma asíncrona
        await using var db = new AppDbContext();
        //Comprobamos si la base de datos existe .si no existe ,la crea,
        //Esta llamada no bloquea el hilo principal
        // awaitt indica que ademas se debe esperar a realizar la llamada para continuar con el resto del metodo
        await db.Database.EnsureCreatedAsync();
        
        //Ejecuta la consulta a la base de datos de forma asíncrona
        //Retorna en forma de Lista<Usuario>

        var lista = await db.Usuarios.ToListAsync();
        
        //Crea y devuelve un objeto tipo AvaloniaList a partir de la lista
        return  new AvaloniaList<Usuario>(lista);

    }
}