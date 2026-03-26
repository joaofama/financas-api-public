using Base.CrossCutting.Shared.Profile;
using Base.Domain.Interfaces.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;

namespace Base.Infrastructure.Storage
{
    public class LocalUsuarioFotoStorage : IUsuarioFotoStorage
    {
        private readonly IWebHostEnvironment _env;
        private readonly ProfilePicturesOptions _options;

        public LocalUsuarioFotoStorage(
            IWebHostEnvironment env,
            IOptions<ProfilePicturesOptions> options)
        {
            _env = env;
            _options = options.Value;
        }

        public async Task<string> SalvarAsync(
            Guid usuarioUuid,
            Stream conteudo,
            string extensao)
        {
            // ============================
            // 1️⃣ Validar extensão
            // ============================
            extensao = extensao.ToLowerInvariant();

            if (!_options.AllowedExtensions.Contains(extensao))
                throw new InvalidOperationException("Formato de imagem não permitido.");

            // ============================
            // 2️⃣ Caminho físico
            // ============================
            var pastaFisica = Path.Combine(
                _env.WebRootPath,
                _options.RelativePath
            );

            if (!Directory.Exists(pastaFisica))
                Directory.CreateDirectory(pastaFisica);

            // ============================
            // 3️⃣ Nome do arquivo
            // ============================
            var nomeArquivo = $"{usuarioUuid}{extensao}";
            var caminhoCompleto = Path.Combine(pastaFisica, nomeArquivo);

            // ============================
            // 4️⃣ Salvar arquivo
            // ============================
            await using var fileStream = new FileStream(
                caminhoCompleto,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None
            );

            await conteudo.CopyToAsync(fileStream);

            // ============================
            // 5️⃣ Retornar apenas o nome
            // ============================
            return nomeArquivo;
        }
    }
}
