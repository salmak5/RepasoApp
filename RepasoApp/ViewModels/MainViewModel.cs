using System.Dynamic;
using System.Threading.Tasks;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RepasoApp.Data;
using RepasoApp.Models;
using RepasoApp.Services;

namespace RepasoApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private string _greeting = "Welcome to Avalonia!";
    [ObservableProperty] private string imageURL;
    [ObservableProperty] private AvaloniaList<Usuario> listaUsuarios=new();

    private APIService apiService { get;set;} =new APIService();

    [RelayCommand]
    public async Task CreatProductoAsync()
    {
        var p = new ProductModel()
        {
            Ref = "123546",
            Diametro = 12.3m,
            Peso = 10.6m,
            Color ="Amarillo",
            
        };
        await apiService.CrearProducto(p);
    }

    [RelayCommand]
    public async Task ObtenerProductosAsync()
    {
        var listaProductos = await apiService.ObtenerProductos();
    }
    [RelayCommand]
    public async void ObtenerUsuariosAsync()
    {
        ListaUsuarios = await new DBService().ObtenerUsuarios();
    }

    [RelayCommand]
    public async Task LoginUsuariosAsync(Usuario user)
    {
        var authservice = new GoogleAuthService();
        var usuario = await authservice.LoginAsync(user);
    }
   
   
        

    [RelayCommand]
    public async Task RegisterUser()
    { 
        var authservice = new GoogleAuthService();
       Usuario usuario = await authservice.LoginAsync(new Usuario());
       //  ImageURL = usuario.imageURL;


    }
}