namespace Base.Api.Requests.Usuarios
{
    public class UploadFotoPerfilRequest
    {
        public IFormFile Foto { get; set; } = null!;
    }
}
